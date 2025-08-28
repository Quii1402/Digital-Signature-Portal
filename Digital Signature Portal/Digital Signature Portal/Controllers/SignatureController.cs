using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using iText.Kernel.Pdf;
using iText.Signatures;
using iText.Kernel.Geom;
using System.Threading.Tasks;
using System.Security;
using iText.Commons.Bouncycastle.Cert;
using Org.BouncyCastle.Asn1.Pkcs;
using System.Text;
using Org.BouncyCastle.Crypto.Parameters;
using iText.Bouncycastle.Cert;
using iText.Bouncycastle.Crypto;
using iText.Commons.Bouncycastle.Crypto;
using System.Security.Cryptography;
using iText.Commons.Utils;
using iText.Bouncycastle.X509;
using BaseProject.Controllers;
using iText.Kernel.Exceptions;
using iText.IO.Source;



namespace Digital_Signature_Portal.Controllers
{
    public class SignatureController : BaseController<SignatureController>
    {
        private readonly ILogger<SignatureController> _logger;

        public SignatureController(ILogger<SignatureController> logger)
        {
            _logger = logger;
        }
        public IActionResult Index()
        {
            return View();
        }

    }
}