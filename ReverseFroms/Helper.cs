using SAPbobsCOM;
using System;
using System.Collections.Generic;


namespace ReverseFroms
{
    public class Helper
    {
        public class MarketingDocumentInfo
        {
            public string TableName { get; set; }
            public string EmployeeField { get; set; }
            public string TypePOField { get; set; }
        }

        public static int GetSalesCode(string salesName)
        {
            if (string.IsNullOrWhiteSpace(salesName))
                return -1;

            Company company = CompanyService.GetCompany();

            Recordset rs =
                (Recordset)company.GetBusinessObject(
                    BoObjectTypes.BoRecordset);

            salesName = salesName.Replace("'", "''");

            rs.DoQuery($@"
                SELECT TOP 1 ""SlpCode""
                FROM ""OSLP""
                WHERE ""SlpName"" = '{salesName}'");

            if (rs.EoF)
                return -1;

            int slpCode = Convert.ToInt32(rs.Fields.Item("SlpCode").Value);

            System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);

            return slpCode;
        }

        public static readonly Dictionary<string, MarketingDocumentInfo> MarketingTables =
        new Dictionary<string, MarketingDocumentInfo>()
          {
            // Sales
            { "139", new MarketingDocumentInfo {
                TableName = "ORDR",
                EmployeeField = "U_T2_Sales_Employee"
            }},

            { "140", new MarketingDocumentInfo {
                TableName = "ODLN",
                EmployeeField = "U_T2_Sales_Employee"
            }},

            { "133", new MarketingDocumentInfo {
                TableName = "OINV",
                EmployeeField = "U_T2_Sales_Employee"
            }},

            { "179", new MarketingDocumentInfo {
                TableName = "ORIN",
                EmployeeField = "U_T2_Sales_Employee"
            }},

            { "180", new MarketingDocumentInfo {
                TableName = "ORDN",
                EmployeeField = "U_T2_Sales_Employee"
            }},

            { "65300", new MarketingDocumentInfo {
                TableName = "ODPI",
                EmployeeField = "U_T2_Sales_Employee"
            }},

            { "234234567", new MarketingDocumentInfo {
                TableName = "ORRR",
                EmployeeField = "U_T2_Sales_Employee"
            }},


            // Purchasing
            { "142", new MarketingDocumentInfo {
                TableName = "OPOR",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }},

            { "143", new MarketingDocumentInfo {
                TableName = "OPDN",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }},

            { "141", new MarketingDocumentInfo {
                TableName = "OPCH",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }},

            { "182", new MarketingDocumentInfo {
                TableName = "ORPD",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }},

            { "65301", new MarketingDocumentInfo {
                TableName = "ODPO",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }},

            { "234234568", new MarketingDocumentInfo {
                TableName = "OPRR",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }},

            { "181", new MarketingDocumentInfo {
                TableName = "ORPC",
                EmployeeField = "U_T2_Buyer",
                TypePOField = "U_T2_TypePO"
            }}
          };
    }
}
