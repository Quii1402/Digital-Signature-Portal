using Microsoft.AspNetCore.Mvc;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Geom;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Colors;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf.Annot;

namespace Digital_Signature_Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SignatureAPIController : ControllerBase
    {
        private readonly ILogger<SignatureAPIController> _logger;

        public SignatureAPIController(ILogger<SignatureAPIController> logger)
        {
            _logger = logger;
        }

        #region Verify Signature
        [HttpPost("verify")]
        public IActionResult VerifySignature(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Chưa chọn file.");

                if (file.Length > 10 * 1024 * 1024) // Limit to 10MB
                    return BadRequest("File quá lớn. Vui lòng chọn file dưới 10MB.");

                if (file.ContentType != "application/pdf")
                    return BadRequest("Vui lòng chọn file PDF hợp lệ.");

                using var stream = file.OpenReadStream();
                var result = CheckPdfSignature(stream);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xác minh chữ ký PDF");
                return StatusCode(500, "Lỗi khi xử lý file: " + ex.Message);
            }
        }

        public static object CheckPdfSignature(Stream pdfStream)
        {
            try
            {
                using var pdfReader = new PdfReader(pdfStream);
                using var pdfDoc = new PdfDocument(pdfReader);

                var signatures = new List<object>();
                for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                {
                    var page = pdfDoc.GetPage(i);

                    // Check log lines
                    var strategy = new LocationTextExtractionStrategy();
                    var processor = new PdfCanvasProcessor(strategy);
                    processor.ProcessPageContent(page);
                    string pageText = strategy.GetResultantText();

                    var logLines = pageText.Split('\n')
                        .Where(line => line.Trim().StartsWith("Ngày"))
                        .Select(line => ParseLogLine(line))
                        .Where(sig => sig.HasValue)
                        .ToList();

                    foreach (var sig in logLines)
                    {
                        signatures.Add(new
                        {
                            SignerName = sig.Value.Name,
                            SigningTime = sig.Value.Date.ToString("u"),
                            Location = "Không xác định",
                            TvnCode = sig.Value.TvnCode,
                            IsSignatureValid = true,
                            AreCertificatesValid = true,
                            Page = i,
                            Type = "LogLine"
                        });
                    }

                    // Check stamp annotations
                    var annotations = page.GetAnnotations();
                    foreach (var annot in annotations)
                    {
                        if (annot.GetName()?.GetValue() == "DigitalStamp")
                        {
                            var contents = annot.GetContents()?.GetValue();
                            var parts = contents?.Split(", ") ?? new string[0];
                            if (parts.Length == 3)
                            {
                                signatures.Add(new
                                {
                                    SignerName = parts[0].Replace("Stamp: ", ""),
                                    SigningTime = parts[1],
                                    Location = "Không xác định",
                                    TvnCode = parts[2],
                                    IsSignatureValid = true,
                                    AreCertificatesValid = true,
                                    Page = i,
                                    Type = "Stamp"
                                });
                            }
                        }
                    }
                }

                if (!signatures.Any())
                {
                    return new
                    {
                        Valid = false,
                        Message = "Không tìm thấy chữ ký hoặc con dấu trong PDF."
                    };
                }

                return new
                {
                    Valid = true,
                    Signatures = signatures
                };
            }
            catch (Exception ex)
            {
                return new
                {
                    Valid = false,
                    Message = $"Lỗi khi kiểm tra chữ ký: {ex.Message}"
                };
            }
        }

        private static (string Name, DateTime Date, string TvnCode)? ParseLogLine(string line)
        {
            try
            {
                if (!line.StartsWith("Ngày")) return null;

                var parts = line.Split(new[] { ": ", " - " }, StringSplitOptions.None);
                if (parts.Length < 3) return null;

                string dateStr = parts[0].Replace("Ngày ", "").Trim();
                string name = parts[1].Trim();
                string tvnCode = parts[2].Trim();

                if (DateTime.TryParseExact(dateStr, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var date))
                {
                    return (name, date, tvnCode);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region Sign PDF
        [HttpPost("sign")]
        public async Task<IActionResult> SignPdf(
            [FromForm] IFormFile pdfFile,
            [FromForm] string signerName,
            [FromForm] string signDate,
            [FromForm] string tvnCode,
            [FromForm] string useStamp,
            [FromForm] int? stampPage,
            [FromForm] double? stampX,
            [FromForm] double? stampY,
            [FromForm] double? stampDiameter,
            [FromForm] string stampName,
            [FromForm] string stampDate,
            [FromForm] string? tvnCodeStamp)
        {
            if (pdfFile == null)
                return BadRequest("Thiếu file PDF.");

            if (pdfFile.Length > 10 * 1024 * 1024) // Limit to 10MB
                return BadRequest("File quá lớn. Vui lòng chọn file dưới 10MB.");

            if (pdfFile.ContentType != "application/pdf")
                return BadRequest("Vui lòng chọn file PDF hợp lệ.");

            if (string.IsNullOrWhiteSpace(signerName) || string.IsNullOrWhiteSpace(signDate) || string.IsNullOrWhiteSpace(tvnCode))
                return BadRequest("Thiếu thông tin: Họ tên, ngày ký, hoặc mã TVN.");

            bool shouldUseStamp = string.Equals(useStamp, "true", StringComparison.OrdinalIgnoreCase);
            if (shouldUseStamp && (!stampPage.HasValue || !stampX.HasValue || !stampY.HasValue || !stampDiameter.HasValue || string.IsNullOrWhiteSpace(tvnCodeStamp)))
                return BadRequest("Thiếu thông tin con dấu: trang, tọa độ, kích thước, hoặc tvnCodeStamp.");

            if (!DateTime.TryParseExact(signDate, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
                return BadRequest("Định dạng ngày ký không hợp lệ. Vui lòng sử dụng yyyy-MM-dd.");

            using var pdfMs = new MemoryStream();
            await pdfFile.CopyToAsync(pdfMs);

            try
            {
                var signedPdf = SignPdfDocument(
                    pdfMs, signerName, signDate, tvnCode,
                    shouldUseStamp, stampPage, stampX, stampY, stampDiameter,
                    stampName, stampDate, tvnCodeStamp
                );

                return File(signedPdf, "application/pdf", $"signed_document_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi ký PDF");
                return StatusCode(500, $"Lỗi khi ký PDF: {ex.Message}");
            }
        }

        private byte[] SignPdfDocument(
            Stream pdfStream,
            string signerName,
            string signDate,
            string tvnCode,
            bool useStamp,
            int? stampPage,
            double? stampX,
            double? stampY,
            double? stampDiameter,
            string stampName,
            string stampDate,
            string tvnCodeStamp)
        {
            pdfStream.Position = 0;

            using var output = new MemoryStream();
            var reader = new PdfReader(pdfStream);
            var pdfDoc = new PdfDocument(reader, new PdfWriter(output));

            PdfFont font;
            try
            {
                font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Không thể tải font Helvetica, sử dụng font mặc định: " + ex.Message);
                font = PdfFontFactory.CreateFont(StandardFonts.TIMES_BOLD);
            }

            // Add log line to the last page
            try
            {
                int lastPageNum = pdfDoc.GetNumberOfPages();
                var page = pdfDoc.GetPage(lastPageNum);

                float margin = 40;
                float fontSize = 10;
                float lineHeight = fontSize + 4;

                var strategy = new LocationTextExtractionStrategy();
                var processor = new PdfCanvasProcessor(strategy);
                processor.ProcessPageContent(page);
                string existingText = strategy.GetResultantText();

                int existingLogLines = existingText.Split('\n')
                    .Count(l => l.Trim().StartsWith("Ngày"));

                float yPosition = margin + (existingLogLines * lineHeight);
                string logLine = $"Ngày {signDate}: {signerName} - {tvnCode}";

                var canvas = new PdfCanvas(page);
                var modelCanvas = new Canvas(canvas, page.GetPageSize(), false);
                modelCanvas.ShowTextAligned(
                    new Paragraph(logLine).SetFont(font).SetFontSize(fontSize),
                    margin,
                    yPosition,
                    TextAlignment.LEFT
                );
                modelCanvas.Close();
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Không thể ghi log vào PDF: " + ex.Message);
            }

            // Add stamp if requested
            if (useStamp && stampPage.HasValue && stampX.HasValue && stampY.HasValue && stampDiameter.HasValue)
            {
                int pageNum = Math.Max(1, Math.Min(stampPage.Value, pdfDoc.GetNumberOfPages()));
                var page = pdfDoc.GetPage(pageNum);
                var pdfCanvas = new PdfCanvas(page);
                var layoutCanvas = new Canvas(pdfCanvas, page.GetPageSize(), false);

                float d = (float)stampDiameter.Value;
                float x = (float)stampX.Value;
                float y = (float)stampY.Value;
                float centerX = x + d / 2f;
                float centerY = y + d / 2f;
                float radius = d / 2f;

                pdfCanvas.SetLineWidth(Math.Max(1f, d * 0.02f));
                pdfCanvas.SetStrokeColor(new DeviceRgb(230, 0, 0));
                pdfCanvas.Circle(centerX, centerY, radius);
                pdfCanvas.Stroke();

                float lineInset = radius * 0.85f;
                float lineY1 = centerY + d * 0.12f;
                float lineY2 = centerY - d * 0.12f;
                pdfCanvas.MoveTo(centerX - lineInset, lineY1);
                pdfCanvas.LineTo(centerX + lineInset, lineY1);
                pdfCanvas.MoveTo(centerX - lineInset, lineY2);
                pdfCanvas.LineTo(centerX + lineInset, lineY2);
                pdfCanvas.Stroke();

                float textSizeMain = Math.Max(8f, d * 0.20f);
                float textSizeSub = Math.Max(6f, d * 0.16f);

                string nameText = string.IsNullOrWhiteSpace(stampName) ? signerName : stampName;
                string dateText = string.IsNullOrWhiteSpace(stampDate) ? signDate : stampDate;
                string tvnCodeText = string.IsNullOrWhiteSpace(tvnCodeStamp) ? tvnCode ?? "" : tvnCodeStamp;

                layoutCanvas.ShowTextAligned(
                    new Paragraph(nameText).SetFont(font).SetFontSize(textSizeSub).SetFontColor(ColorConstants.RED),
                    centerX, centerY + d * 0.23f, TextAlignment.CENTER
                );
                layoutCanvas.ShowTextAligned(
                    new Paragraph(dateText).SetFont(font).SetFontSize(textSizeMain).SetBold().SetFontColor(ColorConstants.RED),
                    centerX, centerY, TextAlignment.CENTER
                );
                layoutCanvas.ShowTextAligned(
                    new Paragraph(tvnCodeText).SetFont(font).SetFontSize(textSizeSub).SetFontColor(ColorConstants.RED),
                    centerX, centerY - d * 0.25f, TextAlignment.CENTER
                );

                // Add annotation for stamp
                var annot = new PdfTextAnnotation(new Rectangle(x, y, d, d));
                annot.SetContents(new PdfString($"Stamp: {nameText}, {dateText}, {tvnCodeText}"));
                annot.SetName(new PdfString("DigitalStamp"));
                page.AddAnnotation(annot);

                layoutCanvas.Close();
            }

            pdfDoc.Close();
            return output.ToArray();
        }
        #endregion
    }
}