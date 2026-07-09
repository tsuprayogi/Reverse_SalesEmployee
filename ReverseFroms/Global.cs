using SAPbobsCOM;
using System;


namespace ReverseFroms
{
    public static class CompanyService
    {
        private static Company _company;

        public static Company GetCompany()
        {
            if (_company == null || !_company.Connected)
            {
                _company = (Company)Program.SBO_Application.Company.GetDICompany();

                if (_company == null || !_company.Connected)
                {
                    throw new Exception("Failed to get DI Company.");
                }
            }

            return _company;
        }

        public static void Disconnect()
        {
            if (_company != null && _company.Connected)
            {
                _company.Disconnect();
            }

            _company = null;
        }
    }

}
