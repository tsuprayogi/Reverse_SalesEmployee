using SAPbouiCOM;
using System;


namespace ReverseFroms
{
    class SalesEmployee
    {

        // Header Department UDF
        private const string HEADER_DEPARTMENT_UID = "U_T2_Department";

        // Matrix Marketing Document
        private const string MATRIX_UID = "38";

        // Department Column di Matrix 
        private const string DEPARTMENT_COLUMN_UID = "2004";

        private const string TYPE_PO_UMUM = "Umum";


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

                string typePO = GetTypePO(oForm, docInfo);

                if (string.Equals(typePO, TYPE_PO_UMUM, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                HandleDepartmentChange(oForm);



            }
            catch (Exception ex)
            {
                Program.SBO_Application.MessageBox(ex.Message);
            }
        }

        
        private string GetTypePO(SAPbouiCOM.Form oForm, 
            Helper.MarketingDocumentInfo docInfo)
        {
            try
            { if (string.IsNullOrWhiteSpace(docInfo.TypePOField))
                {
                    return "";
                }

                var ds = oForm.DataSources .DBDataSources .Item(docInfo.TableName);
               
                // Ambil nilai UDF Header 
                  
                    string typePO = ds.GetValue( docInfo.TypePOField, 0).Trim();
                return typePO;

            }
            catch (Exception ex)
            {
                Program.SBO_Application.MessageBox( "GetTypePO Error : " + ex.Message);
                return "";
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

       

        private void HandleDepartmentChange(
         SAPbouiCOM.Form oForm)
        {
            try
            {
                
                // 1. HEADER DEPARTMENT
                SAPbouiCOM.Item oHeaderItem;

                try
                {
                    oHeaderItem =
                        oForm.Items.Item(
                            HEADER_DEPARTMENT_UID);
                }
                catch
                {
                    // Form tidak mempunyai Header Department
                    return;
                }
                
                // 2. AMBIL VALUE HEADER DEPARTMENT                
                string department = "";

                try
                {
                    SAPbouiCOM.EditText oHeaderDepartment =
                        (SAPbouiCOM.EditText)
                        oHeaderItem.Specific;

                    department =
                        oHeaderDepartment.Value.Trim();
                }
                catch (Exception ex)
                {
                    Program.SBO_Application.MessageBox(
                        $"Form {oForm.TypeEx} : " +
                        $"Header Department bukan EditText.\n\n" +
                        ex.Message);

                    return;
                }
               
                // Jika Department kosong              
                if (string.IsNullOrWhiteSpace(department))
                    return;

                // 3. MATRIX 38
                SAPbouiCOM.Matrix oMatrix;

                try
                {
                    oMatrix =
                        (SAPbouiCOM.Matrix)
                        oForm.Items.Item(MATRIX_UID).Specific;
                }
                catch
                {
                    Program.SBO_Application.MessageBox(
                        $"Form {oForm.TypeEx} : " +
                        "Matrix 38 tidak ditemukan.");

                    return;
                }
                
                // 4. COLUMN 2004                
                SAPbouiCOM.Column oDepartmentColumn;

                try
                {
                    oDepartmentColumn =
                        oMatrix.Columns.Item(
                            DEPARTMENT_COLUMN_UID);
                }
                catch
                {
                    Program.SBO_Application.MessageBox(
                        $"Form {oForm.TypeEx} : " +
                        "Column 2004 tidak ditemukan.");

                    return;
                }
                
                // 5. JUMLAH ROW               
                int rowCount =
                    oMatrix.VisualRowCount;


                if (rowCount <= 0)
                    return;

               // Program.SBO_Application.MessageBox($"Total Row Count : {rowCount}");
               
                // 6. UPDATE SETIAP ROW                             
                for (int row = 1;
                     row <= rowCount - 1;
                     row++)
                {
                    try
                    {
                        SAPbouiCOM.Cell oCell =
                            oDepartmentColumn
                                .Cells
                                .Item(row);


                        object oSpecific =
                            oCell.Specific;

                        
                        // CASE 1
                        // Department = EditText                       
                        if (oSpecific is SAPbouiCOM.EditText)
                        {
                            SAPbouiCOM.EditText oDepartment =
                                (SAPbouiCOM.EditText)oSpecific;


                            oDepartment.Value =
                                department;
                        }
                        
                        // CASE 2
                        // Department = ComboBox                       
                        else if (oSpecific is SAPbouiCOM.ComboBox)
                        {
                            SAPbouiCOM.ComboBox oDepartment =
                                (SAPbouiCOM.ComboBox)oSpecific;


                            oDepartment.Select(
                                department,
                                SAPbouiCOM.BoSearchKey.psk_ByValue);
                        }
                       
                        // CASE 3
                        // Tidak dikenal
                        else
                        {
                            Program.SBO_Application.MessageBox(
                                $"Form {oForm.TypeEx}, " +
                                $"Row {row}, Column {DEPARTMENT_COLUMN_UID} " +
                                "memiliki tipe control yang tidak didukung.");

                            continue;
                        }
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Program.SBO_Application.MessageBox(
                    "HandleDepartmentChange Error : " +
                    ex.Message);
            }
        }
       
    }
}
