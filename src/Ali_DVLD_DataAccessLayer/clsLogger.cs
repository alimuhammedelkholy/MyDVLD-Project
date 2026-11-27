using System;
using System.IO;

namespace Ali_DVLD_DataAccess
{
    public static class clsLogger
    {
        // تحديد مسار الملف (سيتم إنشاؤه في نفس مجلد تشغيل البرنامج)
        private static string _filePath = "Log.txt";

        public static void LogException(string message)
        {
            try
            {
                // استخدام StreamWriter مع خاصية append: true للإضافة على الملف الحالي
                using (StreamWriter writer = new StreamWriter(_filePath, true))
                {
                    writer.WriteLine("--------------------------------------------------");
                    writer.WriteLine("Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    writer.WriteLine("Message: " + message);
                    writer.WriteLine("--------------------------------------------------");
                }
            }
            catch (Exception)
            {
                // في حال فشل الكتابة في الملف (مثلاً بسبب الصلاحيات)
            }
        }
    }
}