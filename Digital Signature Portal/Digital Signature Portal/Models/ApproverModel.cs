using Dapper;
using KDTVN_Shared.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using Digital_Signature_Portal.Models;


namespace Digital_Signature_Portal.Models
{
    public class ApproverModel
    {
        public string Name { get; set; }
        public string Position { get; set; }
    }
}
