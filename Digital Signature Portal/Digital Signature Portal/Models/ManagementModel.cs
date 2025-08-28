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
    public class ManagementModel
    {

        public string? name_table { get; set; }

        public float? plan { get; set; }

        public float? closed { get; set; }

        public float? prepare { get; set; }

        public float? cont_to { get; set; }

        public float? receipt { get; set; }

        public string create_by { get; set; }
        public DateTime? create_at { get; set; }
        //Get

        public List<ManagementModel> GetManagementModel(ManagementModel input)
        {

            List<ManagementModel> result = new List<ManagementModel>();
            DynamicParameters dParam = new DynamicParameters();
            dParam.Add("@name_table", input.name_table);
            dParam.Add("@plan", input.plan);
            dParam.Add("@closed", input.closed);
            dParam.Add("@prepare", input.prepare);
            dParam.Add("@cont_to", input.cont_to);
            dParam.Add("@receipt", input.receipt);

            result = new SQLHelper(DBConnection.KDTVN_PACKING_PROGRESS).ExecProcedureData<ManagementModel>("[dbo].[get_cont]", dParam).ToList();

            return result;
        }

        //Insert Device
        public QueryResult InsertPackingModel(ManagementModel input)
        {
            DynamicParameters dParam = new DynamicParameters();
            dParam.Add("@name_table", input.name_table);
            dParam.Add("@plan", input.plan);
            dParam.Add("@closed", input.closed);
            dParam.Add("@prepare", input.prepare);
            dParam.Add("@cont_to", input.cont_to);
            dParam.Add("@receipt", input.receipt);
            dParam.Add("@create_by", input.create_by);



            var result = new SQLHelper(DBConnection.KDTVN_PACKING_PROGRESS).ExecProcedureDataQueryResult("[dbo].[insert_packing]", dParam);

            return result;

        }
    }
}
