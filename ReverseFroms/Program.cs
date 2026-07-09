using System;
using SAPbouiCOM;


namespace ReverseFroms
{
   
    class Program
    {
        public static SAPbouiCOM.Application SBO_Application;
        static Menu oMenu = new Menu();

        static SalesEmployee salesEmployee = new SalesEmployee();

        static void Main(string[] args)
        {

            //if (args.Length == 0)
            //{
            //    System.Windows.Forms.MessageBox.Show(
            //        "Program harus dijalankan dari SAP Business One.");
            //    return;
            //}

            SboGuiApi guiApi = new SboGuiApi();

            guiApi.Connect(args[0]);

            SBO_Application = guiApi.GetApplication(-1);

            SBO_Application.AppEvent += SBO_Application_AppEvent;

            SBO_Application.MenuEvent += oMenu.SBO_Application_MenuEvent;

            SBO_Application.ItemEvent += salesEmployee.ItemEvent;

            System.Windows.Forms.Application.Run();
        }

        static void SBO_Application_AppEvent(BoAppEventTypes EventType)
        {
            if (EventType == BoAppEventTypes.aet_ShutDown)
            {
                System.Windows.Forms.Application.Exit();
            }
        }
    }

}
