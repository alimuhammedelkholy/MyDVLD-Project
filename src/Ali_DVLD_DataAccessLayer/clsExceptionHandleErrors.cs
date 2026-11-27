using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ali_DVLD_DataAccessLayer
{
    public class clsExceptionHandleErrors
    {
        public static void HandlingTheException(Exception ex)
        {
            string SourceName = "MyDVLD Final Project";

            if (!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
                // Console.WriteLine("Event source created");
            }
            EventLog.WriteEntry(SourceName, ex.Message, EventLogEntryType.Error);
        }
    }
}
