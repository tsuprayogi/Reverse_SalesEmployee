using System;
using System.Threading;
using SAPbouiCOM;

namespace ReverseFroms
{
    class Menu
    {
        public void SBO_Application_MenuEvent(ref MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (pVal.BeforeAction)
                    return;

                if (pVal.MenuUID != "5966")
                    return;

                Form oMainForm = Program.SBO_Application.Forms.ActiveForm;

                if (oMainForm.TypeEx != "940")
                    return;

                bool success = SetReverseCheckbox(oMainForm);

                // Jika tidak ada di form utama, cari di UDF Form
                if (!success)
                {
                    Form oUdfForm = null;

                    for (int i = 0; i < Program.SBO_Application.Forms.Count; i++)
                    {
                        Form frm = Program.SBO_Application.Forms.Item(i);

                        if (frm.TypeEx == "-940" && frm.Visible)
                        {
                            oUdfForm = frm;
                            break;
                        }
                    }

                    if (oUdfForm != null)
                    {
                        success = SetReverseCheckbox(oUdfForm);
                    }
                }

                if (!success)
                {
                    Program.SBO_Application.SetStatusBarMessage(
                        "Field U_T2_REVERSE tidak ditemukan.",
                        BoMessageTime.bmt_Short,
                        true);
                }
            }
            catch (Exception ex)
            {
                Program.SBO_Application.MessageBox(ex.Message);
            }
        }

        private bool SetReverseCheckbox(Form oForm)
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    Item item = oForm.Items.Item("U_T2_REVERSE");

                    if (item != null)
                    {
                        item.Enabled = true;

                        CheckBox chk = (CheckBox)item.Specific;
                        chk.Checked = true;

                        item.Enabled = false;

                        return true;
                    }
                }
                catch
                {
                    Thread.Sleep(200);
                }
            }

            return false;
        }
    }

}
