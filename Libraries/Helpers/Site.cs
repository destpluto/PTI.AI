using System;
using System.Collections.Generic;
using System.IO;


namespace PTD.Helpers
{
    /// <summary>
    /// Summary description for Site
    /// </summary>
    public class Site
    {
        private static string siteMapPath = @"C:\inetpub\sites.txt";
        public static string ApiKey = PTD.Variables.ApiKey;
        public Site()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static string GetAppPath(string site)
        {
            if (!File.Exists(siteMapPath))
                return "";
            var lines = File.ReadLines(siteMapPath);
            foreach (var line in lines)
            {
                if (String.IsNullOrEmpty(line))
                    continue;

                string[] split = line.Split('=');
                if (split[0].ToLower() == site.ToLower())
                    return split[1];
            }
            return "";
        }

        public static bool SetAppPath(string site, string path)
        {
            string tempFile = siteMapPath + ".new";
            if (!String.IsNullOrEmpty(GetAppPath(site)))
            {

                var lines = File.ReadLines(siteMapPath);
                foreach (var line in lines)
                {
                    string[] split = line.Split('=');
                    if (split[0].ToLower() == site.ToLower() && split[1].ToLower() == path.ToLower())
                        return true;

                    if (split[0].ToLower() != site.ToLower())
                        File.AppendAllText(tempFile, line + Environment.NewLine);
                }
            }
            File.AppendAllText(tempFile, site + "=" + path + Environment.NewLine);

            File.Delete(siteMapPath);
            File.Move(tempFile, siteMapPath);
            return true;
        }
    }
}