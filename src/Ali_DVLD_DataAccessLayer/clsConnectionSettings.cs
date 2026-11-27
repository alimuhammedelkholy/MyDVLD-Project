using System;
using System.Configuration;

namespace Ali_DVLD_DataAccess
{
    static class clsConnectionSettings
    {
        public static string ConnectionString = ConfigurationManager.ConnectionStrings["MyDbConnection"].ConnectionString;
    }
}
