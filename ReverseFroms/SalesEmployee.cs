using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReverseFroms
{
    class SalesEmployee
    {
        public void ItemEvent(
           string FormUID,
           ref SAPbouiCOM.ItemEvent pVal,
           out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (!pVal.BeforeAction)
                    return;

                if (pVal.EventType != SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED)
                    return;

                if (pVal.ItemUID != "1")
                    return;

                SAPbouiCOM.Form oForm =
                    Program.SBO_Application.Forms.Item(FormUID);

                // hanya Marketing Document
                if (!Helper.MarketingTables.ContainsKey(oForm.TypeEx))
                    return;

                var docInfo = Helper.MarketingTables[oForm.TypeEx];

                HandleSalesEmployee(
                    oForm,
                    docInfo.TableName,
                    docInfo.EmployeeField);
            }
            catch (Exception ex)
            {
                Program.SBO_Application.MessageBox(ex.Message);
            }
        }


        private void HandleSalesEmployee(
        SAPbouiCOM.Form oForm,
        string tableName,
        string employeeField)
        {
            try
            {
                var ds = oForm.DataSources.DBDataSources.Item(tableName);

                string employeeName =
                    ds.GetValue(employeeField, 0).Trim();

                if (string.IsNullOrWhiteSpace(employeeName))
                    return;

                int slpCode = Helper.GetSalesCode(employeeName);

                if (slpCode <= 0)
                {
                    Program.SBO_Application.MessageBox(
                        $"Employee tidak ditemukan : {employeeName}");
                    return;
                }

                SAPbouiCOM.ComboBox cboSales =
                    (SAPbouiCOM.ComboBox)oForm.Items.Item("20").Specific;

                cboSales.Active = true;
                System.Threading.Thread.Sleep(100);

                cboSales.Select(
                    slpCode.ToString(),
                    SAPbouiCOM.BoSearchKey.psk_ByValue);

                System.Threading.Thread.Sleep(100);
                cboSales.Active = false;
            }
            catch (Exception ex)
            {
                Program.SBO_Application.MessageBox(
                    "HandleSalesEmployee Error : " + ex.Message);
            }
        }

    }
}
