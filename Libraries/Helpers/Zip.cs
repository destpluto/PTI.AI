using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;


namespace PTD.Helpers
{
    public class Zip
    {
        public static void UnzipFile(string sourceFile, String targetFolder)
        {
            UnzipFile(sourceFile, targetFolder, "");
        }

        public static void UnzipFile(string sourceFile, string targetFolder, String password)
        {
            string sevenZipArgs = "x -y \"" + sourceFile + "\"" + " -o\"" + targetFolder + "\"";

            Console.WriteLine("Executing: " + PTD.Variables.SevenZipCmd + " " + sevenZipArgs);
            System.Diagnostics.Process process = new System.Diagnostics.Process();
            System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
            startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
            startInfo.FileName = PTD.Variables.SevenZipCmd;
            startInfo.Arguments = sevenZipArgs;
            process.StartInfo = startInfo;
            try
            {
                process.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

