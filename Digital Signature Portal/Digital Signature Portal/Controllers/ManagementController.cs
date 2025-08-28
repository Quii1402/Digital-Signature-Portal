using BaseProject.Controllers;
using Digital_Signature_Portal.Models;
using KDTVN_Shared.Helper;
using KDTVN_Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using Newtonsoft.Json;
using System.Data;
using System.Diagnostics;
using System.Text.RegularExpressions;



namespace Digital_Signature_Portal.Controllers
{
    public class ManagementController : BaseController<ManagementController>
    {
        private readonly ILogger<ManagementController> _logger;
        public ManagementController(ILogger<ManagementController> logger)
        {
            _logger = logger;
        }
        ManagementModel dm = new ManagementModel();
        public IActionResult Index()
        {
            return View();
        }

        //Get 
        [HttpPost]
        public IActionResult GetManagement(ManagementModel input)
        {
            var result = dm.GetManagementModel(input);
            return Json(result);
        }

        //Insert
        [HttpPost]
        public IActionResult InsertPacking(ManagementModel input)
        {
            QueryResult qr = new QueryResult();
            input.create_by = SignInAccount.username;
            qr = new ManagementModel().InsertPackingModel(input);
            return new ObjectResult(new { type = qr.Code == 1 ? "success" : "error", message = qr.Msg });
        }



    }
}
