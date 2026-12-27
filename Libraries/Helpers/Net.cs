using System;
using System.Collections.Generic;
using System.Net;
using System.IO;


namespace PTD.Helpers
{
    public class FTP
    {
        NetworkCredential _credentials = new NetworkCredential("user", "mypassword");
        String _url = PTD.Variables.FTPSite;
        //DownloadFtpDirectory(url, credentials, @"C:\target\directory");

        public FTP(NetworkCredential credentials)
        {
            _credentials = credentials;
        }

        public List<String> GetFileList()
        {
            return GetFileList(_url, _credentials);
        }

        public List<String> GetFileList(String url, NetworkCredential credentials)
        {
            List<String> fileList = new List<String>();
            FtpWebRequest listRequest = (FtpWebRequest)WebRequest.Create(url);
            listRequest.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            listRequest.Credentials = credentials;
            using (FtpWebResponse listResponse = (FtpWebResponse)listRequest.GetResponse())
            using (Stream listStream = listResponse.GetResponseStream())
            using (StreamReader listReader = new StreamReader(listStream))
            {
                while (!listReader.EndOfStream)
                {
                    fileList.Add(listReader.ReadLine());
                }
            }
            return fileList;
        }

        public bool GetFile(String url, NetworkCredential credential, String localPath)
        {
            bool gotFile = false;

            return gotFile;
        }

        public void DownloadFtpDirectory(string url, NetworkCredential credentials, string localPath)
        {
            FtpWebRequest listRequest = (FtpWebRequest)WebRequest.Create(url);
            listRequest.Method = WebRequestMethods.Ftp.ListDirectory; //ListDirectoryDetails;
            listRequest.Credentials = credentials;

            List<string> lines = new List<string>();

            using (FtpWebResponse listResponse = (FtpWebResponse)listRequest.GetResponse())
            using (Stream listStream = listResponse.GetResponseStream())
            using (StreamReader listReader = new StreamReader(listStream))
            {
                while (!listReader.EndOfStream)
                {
                    lines.Add(listReader.ReadLine());
                }
            }

            foreach (string line in lines)
            {
                string[] tokens = line.Split(new[] { ' ' }, 9, StringSplitOptions.RemoveEmptyEntries);
                //string name = tokens[8];
                string permissions = tokens[0];

                string name = line;
                string localFilePath = Path.Combine(localPath, name);
                string fileUrl = url + name;
                bool isRecursive = false;
                if (isRecursive) //permissions[0] == 'd')
                {
                    if (!Directory.Exists(localFilePath))
                    {
                        Directory.CreateDirectory(localFilePath);
                    }
                    DownloadFtpDirectory(fileUrl + "/", credentials, localFilePath);
                }
                else
                {
                    try
                    {
                        FtpWebRequest downloadRequest = (FtpWebRequest)WebRequest.Create(fileUrl);
                        downloadRequest.Method = WebRequestMethods.Ftp.DownloadFile;
                        downloadRequest.Credentials = credentials;

                        using (FtpWebResponse downloadResponse = (FtpWebResponse)downloadRequest.GetResponse())
                        using (Stream sourceStream = downloadResponse.GetResponseStream())
                        using (Stream targetStream = File.Create(localFilePath))
                        {
                            byte[] buffer = new byte[10240];
                            int read;
                            while ((read = sourceStream.Read(buffer, 0, buffer.Length)) > 0)
                                targetStream.Write(buffer, 0, read);
                        }
                    }
                    catch { }
                }
            }
        }
    }
    public class Web
    {
        String _url;
        public void GetBinaryFile(string url)
        {

        }

    }
}
