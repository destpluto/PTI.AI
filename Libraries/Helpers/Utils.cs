using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Security.Cryptography;


namespace PTD.Helpers
{
    public class FileSystem
    {
        /// <summary>
        /// Deletes a file, pausing to let any locks release (default 10 seconds)
        /// </summary>
        /// <param name="fileName">Absolute Path of File to be deleted</param>
        /// <returns>File Exists Status</returns>
        public static bool TimedDelete(string fileName)
        {
            return TimedDelete(fileName, 30);
        }
        /// <summary>
        /// Deletes a file, pausing to let any locks release
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="timeoutSeconds"></param>
        /// <returns></returns>
        public static bool TimedDelete(string fileName, int timeoutSeconds)
        {
            if (File.Exists(fileName))
            {
                try
                {
                    File.Delete(fileName);
                    return true;
                }
                catch { }
            }
            else
                return true;
            bool doneDeleting = false;
            int seconds = 1;
            while (!doneDeleting)
            {
                System.Threading.Thread.Sleep(seconds * 1000);
                try
                {
                    File.Delete(fileName);
                    return true;
                }
                catch { }
                seconds++;
                if (seconds > timeoutSeconds)
                    doneDeleting = true;

            }

            if (File.Exists(fileName))
                return false;
            else
                return true;
        }
    }
    public class Utilities
    {
        internal static readonly char[] chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();


        public static void DeleteDirectoryContents(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
        }

        public static void DeleteDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                //Delete all files from the Directory
                foreach (string file in Directory.GetFiles(path))
                {
                    File.Delete(file);
                }
                //Delete all child Directories
                foreach (string directory in Directory.GetDirectories(path))
                {
                    DeleteDirectory(directory);
                }
                //Delete a Directory
                Directory.Delete(path);
            }
        }



        public static string GetPinDirectory(string pin)
        {
            string urlPath = PTD.Helpers.Site.GetAppPath("www.proptaxdata.com");
            string relDir = "\\files\\" + Convert.ToString(Utilities.IntegerOnly(pin));
            string fPath = urlPath + relDir + "\\";
            if (!Directory.Exists(fPath))
                Directory.CreateDirectory(fPath);

            return FilePathHelper.GetRelPath(relDir, urlPath) + "/";
        }

        public string GetFileSize(string fileName)
        {
            string measureSize = "";
            string measureUnit = "bytes";

            FilePathHelper fh = new FilePathHelper(fileName, "");
            string fPath = fh.AbsolutePath; //System.Web.HttpRequest .MapPath(FileName);
            if (!File.Exists(fPath))
                return "";
            FileInfo fi = new FileInfo(fPath);
            long fSize = fi.Length;
            bool isDone = false;
            int unitMark = 0;
            long workSize = fSize;
            while (!isDone)
            {
                if (workSize < 1024)
                {
                    measureSize = Convert.ToString(workSize);
                    isDone = true;
                }
                else
                {
                    workSize = workSize / 1024;
                    unitMark++;
                    switch (unitMark)
                    {
                        case 1: // kb
                            measureUnit = "KB";
                            break;
                        case 2: //mb
                            measureUnit = "MB";
                            break;
                        case 3: //gb
                            measureUnit = "GB";
                            measureSize = Convert.ToString(workSize);
                            isDone = true;
                            break;
                    }
                }
            }
            string retString = measureSize + " " + measureUnit;
            if (string.IsNullOrEmpty(retString))
            {
                retString = "unknown size";
            }
            return retString;
        }

        public static string GetExtension(string fileName)
        {
            string[] fileSplit = fileName.Split((new[] { '.' }));
            try
            {
                return fileSplit[fileSplit.Length - 1];
            }
            catch { }

            return "";
        }
        public static string GenRandomString(int length)
        {
            byte[] data = new byte[4 * length];
            using (RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider())
            {
                crypto.GetBytes(data);
            }
            StringBuilder result = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                var rnd = BitConverter.ToUInt32(data, i * 4);
                var idx = rnd % chars.Length;
                result.Append(chars[idx]);
            }
            return result.ToString();
        }
        public static string FormatDate(string dateString)
        {
            try { return FormatDate(DateTime.Parse(dateString)); } catch { return ""; }
        }
        public static string FormatDate(DateTime? dateString)
        {
            return FormatDate(dateString, false);
        }
        public static string FormatDate(DateTime? displayDate, bool includeTime)
        {
            return FormatDate(displayDate, includeTime, false);
        }
        public static string FormatDate(DateTime? displayDate, bool includeTime, bool leftPad)
        {
            if (displayDate == null)
                return "";
            string dateString = "";
            if (leftPad)
                dateString = String.Format("{0:M/d/yy}", displayDate);
            else
                dateString = String.Format("{0:MM/dd/yy}", displayDate);
            if (includeTime)
                dateString += " " + String.Format("{0:t}", displayDate);

            return dateString;
        }
        public static string GetLongMonthName(int monthNumber)
        {
            if (monthNumber < 1 || monthNumber > 12)
                return "";
            switch (monthNumber)
            {
                case 1:
                    return "January";
                case 2:
                    return "February";
                case 3:
                    return "March";
                case 4:
                    return "April";
                case 5:
                    return "May";
                case 6:
                    return "June";
                case 7:
                    return "July";
                case 8:
                    return "August";
                case 9:
                    return "September";
                case 10:
                    return "October";
                case 11:
                    return "November";
                case 12:
                    return "December";
            }
            return "";
        }
        public static string GetShortMonthName(string monthNumber)
        {
            try
            {
                return GetShortMonthName(Int32.Parse(monthNumber));
            }
            catch { return ""; }
        }
        public static string GetShortMonthName(int monthNumber)
        {
            if (monthNumber < 1 || monthNumber > 12)
                return "";
            return Utilities.GetLongMonthName(monthNumber).Substring(0, 3);
        }

        #region Convert Strings (as objects) to various formats
        public static int? FormatInteger(object number)
        {
            try
            {
                return (int)Int32.Parse(Convert.ToString(number));
            }
            catch { return null; }
        }
        public static long? FormatLong(object number)
        {
            try
            {
                return (long)Int64.Parse(Convert.ToString(number));
            }
            catch { return null; }
        }
        public static float? FormatFloat(object number)
        {
            try
            {
                return (float)Single.Parse(Convert.ToString(number));
            }
            catch { return null; }
        }
        public static byte? FormatByte(object number)
        {
            try { return (byte)Byte.Parse(Convert.ToString(number)); } catch { return null; }
        }
        public static bool? FormatBool(object boolval)
        {
            return FormatBool(boolval, false);
        }
        public static bool? FormatBool(object boolval, bool emptyIsNull)
        {
            try
            {
                switch ((Convert.ToString(boolval).ToLower()).Trim())
                {
                    case "1":
                    case "t":
                    case "true":
                    case "y":
                    case "yes":
                        return true;
                    case "0":
                    case "f":
                    case "false":
                    case "n":
                    case "no":
                        return false;
                }
            }
            catch { }
            if (emptyIsNull)
                return null;
            else
                return false;
        }
        private static object FormatNumeric(object number, bool returnFloat)
        {
            if (returnFloat)
                try { return Double.Parse(Convert.ToString(number)); } catch { return ""; }
            else
                try { return Int32.Parse(Convert.ToString(number)); } catch { return ""; }
        }

        public static string IntegerOnly(object objCheck)
        {
            string strCheck = Convert.ToString((objCheck));
            string retString = new String(strCheck.Where(Char.IsDigit).ToArray());
            return retString;
        }
        public static string ConvertUnicode(string toConvert)
        {
            // Convert Unicode to Bytes
            byte[] uni = Encoding.Unicode.GetBytes(toConvert);

            // Convert to ASCII
            string Ascii = Encoding.ASCII.GetString(uni);
            return Ascii;
        }
        public static string FormatStringAsXml(string tag, string value)
        {
            tag = tag.Trim();
            if (!String.IsNullOrEmpty(value))
            {
                return "<" + tag + ">" + value.Trim() + "</" + tag + ">";
            }
            else
            {
                return "<" + tag + " />";
            }
        }

        public static string FormatPIN(object pin)
        {
            return FormatPIN(pin, false);
        }
        public static string FormatPIN(object pin, bool useDashes)
        {
            string fmtVal = IntegerOnly(pin);
            if (fmtVal.Length == 13 || fmtVal.Length == 9)
                fmtVal = "0" + fmtVal;
            if (fmtVal.Length == 10)
                fmtVal += "0000";
            if (useDashes && fmtVal.Length == 14)
            {
                try
                {
                    string first = fmtVal.Substring(0, 2);
                    string second = fmtVal.Substring(2, 2);
                    string third = fmtVal.Substring(4, 3);
                    string fourth = fmtVal.Substring(7, 3);
                    string fifth = fmtVal.Substring(10, 4);
                    fmtVal = first + "-" + second + "-" + third + "-" + fourth + "-" + fifth;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }
            return fmtVal;
        }

        public static string GetUniqueFilename(string absFilePath)
        {
            if (String.IsNullOrEmpty(absFilePath))
                return absFilePath;

            string ext = GetExtension(absFilePath);
            string baseName = absFilePath.Substring(0, absFilePath.Length - ext.Length - 1);

            if (!File.Exists(absFilePath))
                return absFilePath;
            int i = 0;
            while (File.Exists(absFilePath))
            {
                try { absFilePath = baseName + "_" + Convert.ToString(i) + "." + ext; } catch { }
                i++;
            }
            return absFilePath;
        }
        #endregion


    }

    public class Encryption
    {
        /// <summary>
        /// Encrypts a given password and returns the encrypted data
        /// as a base64 string.
        /// </summary>
        /// <param name="plainText">An unencrypted string that needs
        /// to be secured.</param>
        /// <returns>A base64 encoded string that represents the encrypted
        /// binary data.
        /// </returns>
        /// <remarks>This solution is not really secure as we are
        /// keeping strings in memory. If runtime protection is essential,
        /// <see cref="SecureString"/> should be used.</remarks>
        /// <exception cref="ArgumentNullException">If <paramref name="plainText"/>
        /// is a null reference.</exception>
        public static string EncryptString(string plainText)
        {
            if (plainText == null) throw new ArgumentNullException("plainText");

            //encrypt data
            var data = Encoding.Unicode.GetBytes(plainText);
            byte[] encrypted = ProtectedData.Protect(data, null, DataProtectionScope.LocalMachine);
            
            //return as base64 string
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// Decrypts a given string.
        /// </summary>
        /// <param name="cipher">A base64 encoded string that was created
        /// through the <see cref="Encrypt(string)"/> or
        /// <see cref="Encrypt(SecureString)"/> extension methods.</param>
        /// <returns>The decrypted string.</returns>
        /// <remarks>Keep in mind that the decrypted string remains in memory
        /// and makes your application vulnerable per se. If runtime protection
        /// is essential, <see cref="SecureString"/> should be used.</remarks>
        /// <exception cref="ArgumentNullException">If <paramref name="cipher"/>
        /// is a null reference.</exception>
        public static string DecryptString(string cipher)
        {
            if (cipher == null) throw new ArgumentNullException("cipher");

            //parse base64 string
            byte[] data = Convert.FromBase64String(cipher);

            //decrypt data
            byte[] decrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.LocalMachine);
            return Encoding.Unicode.GetString(decrypted);
        }
    }

    public class FilePathHelper
    {
        private string _relPath;
        private string _absPath;
        private bool _fileExists;
        private FileInfo _fileInfo;

        public string RelativePath { get { return _relPath; } }
        public string AbsolutePath { get { return _absPath; } }
        public bool FileExist { get { return _fileExists; } }
        public FileInfo FileInfo { get { return _fileInfo; } }
        public FilePathHelper()
        {
            _relPath = "";
            _absPath = "";
            _fileExists = false;
        }

        public FilePathHelper(string relPath, string absPath)
        {
            _fileExists = false;
            _relPath = relPath;
            _absPath = absPath;
            if (File.Exists(absPath))
                _fileExists = true;
            try
            {
                _fileInfo = new FileInfo(absPath);
            }
            catch { _fileInfo = null; }
        }
        public static string GetRelPath(string absFilePath, string serverRootPath)
        {
            string outPath = "";
            outPath = absFilePath.Replace(serverRootPath, "");
            outPath = outPath.Replace("\\\\", "\\");
            if (!outPath.StartsWith("/"))
                outPath = "/" + outPath;
            return outPath;
        }

        public static FilePathHelper GetFileInfo(string filePath)
        {
            if (String.IsNullOrEmpty(filePath))
                return new FilePathHelper();

            string urlPath = PTD.Helpers.Site.GetAppPath("www.proptaxdata.com");

            string relPath = filePath;
            string absPath = "";

            if (filePath.Contains(":\\"))
            {
                absPath = filePath;
                relPath = filePath.Replace(urlPath, "").Replace("\\", "/");
            }
            relPath = relPath.Replace("//", "/");
            try { absPath = urlPath + relPath.Replace("/", "\\"); } catch (Exception ex) { }
            try { absPath = absPath.Replace("\\\\", "\\"); } catch (Exception ex) { }
            return new FilePathHelper(relPath, absPath);
        }
    }
    public class UniqueFile
    {
        //TODO: rewrite as unique
        private FilePathHelper _uniqueFile;
        private string _fileName;
        public FilePathHelper UniqueFileName { get { return _uniqueFile; } }



        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }

        public UniqueFile(string fileName)
        {
            _fileName = fileName;
            _uniqueFile = GetUniqueFile(fileName);
        }


        public static FilePathHelper GetUniqueFile(string pin, string baseFileName)
        {
            string filePath = Utilities.GetPinDirectory(pin);
            if (!filePath.EndsWith("/"))
                filePath += "/";
            filePath += baseFileName;
            return GetUniqueFile(filePath);
        }

        public static FilePathHelper GetUniqueFile(string filePath)
        {
            FilePathHelper myFile = FilePathHelper.GetFileInfo((filePath));
            if (!File.Exists(myFile.AbsolutePath))
                return myFile;
            FileInfo fi = new FileInfo(myFile.AbsolutePath);
            string baseFile = myFile.FileInfo.Name; //fi.Name;

            bool fileExists = true;
            int i = 1;
            while (fileExists)
            {
                string newFile = fi.DirectoryName + "/" + Convert.ToString(i) + "_" + baseFile;
                if (!File.Exists(newFile))
                    return FilePathHelper.GetFileInfo(newFile);
                i++;

            }
            return myFile;
        }
    }

    public class MathHelpers
    {
        private Double _variance;
        private Double _mean;
        private Double _median;
        private Double _stdDeviation;

        public Double Variance { get { return _variance; } }
        public Double Mean { get { return _mean; } }
        public Double Median { get { return _median; } }
        public Double StdDeviation { get { return _stdDeviation; } }

        public MathHelpers() { }

        public MathHelpers(Double[] nums)
        {
            _mean = GetMean(nums);
            _variance = GetVariance(nums);
            _stdDeviation = GetStandardDeviation(_variance);
        }
        public Double GetVariance(Double[] nums)
        {
            if (nums.Length > 1)
            {
                // Get the average of the values
                Double avg = GetMean(nums);
                // Now figure out how far each point is from the mean
                // So we subtract from the number the average
                // Then raise it to the power of 2
                Double sumOfSquares = 0.0;

                foreach (Double num in nums)
                {
                    sumOfSquares += System.Math.Pow((num - avg), 2.0);
                }

                // Finally divide it by n - 1 (for standard deviation variance)
                // Or use length without subtracting one ( for population standard deviation variance)
                return sumOfSquares / (Double)(nums.Length - 1);
            }
            else { return 0.0; }
        }

        // Square root the variance to get the standard deviation
        public Double GetStandardDeviation(Double variance)
        {
            return System.Math.Sqrt(variance);
        }
        // Get the average of our values in the array
        public Double GetMean(Double[] nums)
        {
            Double sum = 0;
            if (nums.Length > 1)
            {
                // Sum up the values
                foreach (Double num in nums)
                {
                    sum += num;
                }
                // Divide by the number of values
                return sum / (Double)nums.Length;
            }
            else
            {
                try { return (Double)nums[0]; } catch { return 0.0; }
            }
        }

        public static Double MetersToMiles(Double meters)
        {
            return meters * 0.000621371192;
        }

        public static Double MilesToMeters(Double miles)
        {
            return miles * 1609.344;
        }
    }
}