using System;
using System.IO;

namespace PTD.Helpers
{
    public class Excel
    {
        // Plain-text formats (csv/txt/html/htm/xml) are copied through as-is;
        // binary formats (xls/xlsx/ods) are not supported without the removed library.
        public static bool ConvertExcel(string inFile, string outFile)
        {
            try
            {
                string extIn = PTD.Helpers.Utilities.GetExtension(inFile).ToLower();
                string extOut = PTD.Helpers.Utilities.GetExtension(outFile).ToLower();

                if (extIn == "csv" || extIn == "txt" || extIn == "xml" || extIn == "htm" || extIn == "html")
                {
                    string content = File.ReadAllText(inFile);
                    File.WriteAllText(outFile, content);
                    return true;
                }
            }
            catch { }

            return false;
        }
    }
}