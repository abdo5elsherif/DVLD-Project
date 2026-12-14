using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public static class clsEventViewer
    {
        public static void LogExepction(string Message , EventLogEntryType EntryType)
        {
            string SourceApp = "DVLD";

            try
            {
                if (!EventLog.SourceExists(SourceApp))
                {
                    EventLog.CreateEventSource(SourceApp, "Application");

                }
                EventLog.WriteEntry(SourceApp, Message, EntryType);

            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(SourceApp , ex.ToString(), EventLogEntryType.Error);
            }
        }
        public static string ComputeHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}
