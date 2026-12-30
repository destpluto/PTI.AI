using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using NHibernate;
using PTD.ORM;

using PTD.Helpers;

namespace CCAO_Data_Load
{
    class Program
    {
        static void Main(string[] args)
        {
            Processor appRun = new Processor();
            DoProcess(appRun);
            Console.WriteLine("Process Complete");
        }

        public static void DoProcess(Processor appRun)
        {
            string[] cmdArgs = Environment.GetCommandLineArgs();
            string action = "load";
            if (cmdArgs.Length > 1)
            {
                action = cmdArgs[1];
            }
            switch (action)
            {
                case "download":
                    appRun.DownloadData();
                    break;
                case "load":
                    appRun.LoadData(true);
                    break;
                case "process":
                    appRun.ProcStagedData();
                    break;
                case "all":
                    appRun.DownloadData();
                    appRun.LoadData();
                    appRun.ProcStagedData();
                    break;
                case "clean":
                    break;
            }
        }
    }
    class Processor
    {
        private string currDirectory;
        private string workDir;
        private string holdDir;
        private string downloadDir;
        private string processedDir;
        private System.Net.NetworkCredential creds;
        public bool DirectoriesCreated;

        public Processor()
        {
            creds = new System.Net.NetworkCredential(
                Environment.GetEnvironmentVariable("FTP_USER") ?? "veropv",
                Environment.GetEnvironmentVariable("FTP_PASS") ?? "Ver87Po54!");

            string strExeFilePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            currDirectory = System.IO.Path.GetDirectoryName(strExeFilePath);
            workDir = PTD.Variables.RemoteBCPFolder;
            downloadDir = System.IO.Path.Combine(currDirectory, "download");
            processedDir = System.IO.Path.Combine(downloadDir, "processed");
            holdDir = System.IO.Path.Combine(downloadDir, "hold");

            DirectoriesCreated = true;
            DirectoriesCreated &= EnsureDirectory(workDir);
            DirectoriesCreated &= EnsureDirectory(downloadDir);
            DirectoriesCreated &= EnsureDirectory(processedDir);
            DirectoriesCreated &= EnsureDirectory(holdDir);
        }

        private bool EnsureDirectory(string path)
        {
            try
            {
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating directory {0}: {1}", path, ex.Message);
                return false;
            }
        }

        public void DownloadData()
        {
            Console.WriteLine("Cleaning Old Files");
            DirectoryInfo holdFiles = new DirectoryInfo(holdDir);
            if (holdFiles.Exists)
            {
                foreach (FileInfo zipfile in holdFiles.GetFiles())
                {
                    try { File.Delete(zipfile.FullName); }
                    catch (Exception ex) { Console.WriteLine("Error deleting hold file {0}: {1}", zipfile.FullName, ex.Message); }
                }
            }

            List<LTownship> townships = new List<LTownship>();
            Console.WriteLine("Beginning Download");
            try
            {
                FTP getFiles = new FTP(creds);
                townships = GetTownships();
                getFiles.DownloadFtpDirectory(PTD.Variables.FTPSite, creds, downloadDir);
            }
            catch (Exception ftpEx)
            {
                Console.WriteLine("Error FTPing Files: " + ftpEx.Message);
            }

            DirectoryInfo basedi = new DirectoryInfo(downloadDir);
            if (basedi.Exists)
            {
                try
                {
                    foreach (FileInfo zipfile in basedi.GetFiles())
                    {
                        if (zipfile.Name != zipfile.Name.ToLower() && zipfile.Extension.ToLower() == ".zip")
                        {
                            string lower = zipfile.FullName.ToLower();
                            if (!File.Exists(lower))
                                File.Move(zipfile.FullName, lower);
                        }
                    }
                    Console.WriteLine("Download Complete");
                }
                catch (Exception downloadEx)
                {
                    Console.WriteLine("Error Downloading Files: " + downloadEx.Message);
                }

                foreach (FileInfo zipfile in basedi.GetFiles())
                {
                    string md5Donwload = MD5Util.MD5hashFile(zipfile.FullName);
                    string processedPath = System.IO.Path.Combine(processedDir, zipfile.Name);
                    string md5Processed = File.Exists(processedPath) ? MD5Util.MD5hashFile(processedPath) : "";
                    if (md5Donwload == md5Processed || zipfile.FullName.EndsWith("_old.zip"))
                        FileSystem.TimedDelete(zipfile.FullName, 120);
                }

                foreach (FileInfo zipfile in basedi.GetFiles())
                {
                    try
                    {
                        string dest = System.IO.Path.Combine(holdDir, zipfile.Name);
                        if (File.Exists(dest))
                            File.Delete(dest);
                        File.Copy(zipfile.FullName, dest);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error copying {0} to hold: {1}", zipfile.FullName, ex.Message);
                    }
                }
            }
        }

        public void LoadData()
        {
            LoadData(false);
        }

        public void LoadData(bool doLoadOnly)
        {
            Console.WriteLine("Cleaning Tables");
            cleanTables();

            List<LTownship> townships = GetTownships();
            foreach (LTownship township in townships)
            {
                if (township.TownshipId < 100)
                    processTownship(township, doLoadOnly);
            }

            DirectoryInfo myFiles = new DirectoryInfo(holdDir);
            if (myFiles.Exists)
            {
                foreach (FileInfo zipfile in myFiles.GetFiles())
                {
                    string dest = System.IO.Path.Combine(processedDir, zipfile.Name);
                    FileSystem.TimedDelete(dest, 120);
                    try
                    {
                        if (File.Exists(dest))
                            File.Delete(dest);
                        File.Move(zipfile.FullName, dest);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error moving {0} to {1}: {2}", zipfile.FullName, dest, ex.Message);
                    }
                }
            }

            myFiles = new DirectoryInfo(downloadDir);
            if (myFiles.Exists)
            {
                foreach (FileInfo zipfile in myFiles.GetFiles())
                {
                    if (zipfile.Name.ToLower().EndsWith(".zip"))
                        FileSystem.TimedDelete(zipfile.FullName, 120);
                }
            }
            Console.WriteLine("Moved Hold Files");

            if (!doLoadOnly)
                ProcStagedData();
        }

        private void processTownship(LTownship township)
        {
            processTownship(township, false);
        }

        private void processTownship(LTownship township, bool doLoadOnly)
        {
            string tempOutFolder = Environment.GetEnvironmentVariable("CCAO_WORK_FOLDER") ?? @"D:\ccao\work\";
            workDir = tempOutFolder;
            PTD.Helpers.Utilities.DeleteDirectoryContents(workDir);

            string zipFileName = System.IO.Path.Combine(downloadDir, "nltwn" + Convert.ToString(township.TownshipId) + ".zip");

            string md5Sum = "";
            string outBulkTempHeader = System.IO.Path.Combine(tempOutFolder, "bulkHeader.tsv");
            string outBulkTempDetail = System.IO.Path.Combine(tempOutFolder, "bulkDetail.tsv");
            string outBulkCopyHeader = System.IO.Path.Combine(PTD.Variables.RemoteBCPFolder, "bulkHeader.tsv");
            string outBulkCopyDetail = System.IO.Path.Combine(PTD.Variables.RemoteBCPFolder, "bulkDetail.tsv");

            if (File.Exists(outBulkTempHeader))
                File.Delete(outBulkTempHeader);
            if (File.Exists(outBulkTempDetail))
                File.Delete(outBulkTempDetail);

            if (!File.Exists(zipFileName))
                return;

            LTownship town;
            using (var session = NHibernateHelper.OpenSession())
            {
                town = session.Get<LTownship>(township.TownshipId);
            }
            md5Sum = PTD.Helpers.MD5Util.MD5hashFile(zipFileName);
            if (town != null && town.Md5sum == md5Sum)
                return;

            if (!Directory.Exists(workDir))
                Directory.CreateDirectory(workDir);

            DirectoryInfo dii = new DirectoryInfo(workDir);
            foreach (FileInfo file in dii.GetFiles())
                PTD.Helpers.FileSystem.TimedDelete(file.FullName);

            Console.WriteLine("Unzipping " + zipFileName);
            Zip.UnzipFile(zipFileName, workDir);

            string headerText = "";
            string detailText = "";
            string headerExcel = "";
            string detailExcel = "";

            dii = new DirectoryInfo(workDir);
            bool unzipped = false;
            int tries = 0;
            while (!unzipped)
            {
                int i = dii.GetFiles().Length;
                if (i > 0)
                    unzipped = true;
                if (tries > 5)
                    unzipped = true;
                tries++;
                if (!unzipped)
                    System.Threading.Thread.Sleep(20 * 1000);
            }

            var dirs = dii.EnumerateDirectories("*");
            DirectoryInfo selectedDir = dii;
            foreach (DirectoryInfo dir in dirs)
            {
                if (!dir.Name.Contains("2022"))
                    selectedDir = dir;
            }
            dii = selectedDir;

            foreach (FileInfo file in dii.GetFiles())
            {
                string lowerName = file.Name.ToLower();
                if (lowerName.EndsWith("txt") || lowerName.EndsWith("csv"))
                {
                    if (lowerName.StartsWith("nltwnh"))
                        headerText = file.FullName;
                    if (lowerName.StartsWith("nltwnd"))
                        detailText = file.FullName;
                }

                if (lowerName.EndsWith("xls") || lowerName.EndsWith("xlsx"))
                {
                    if (lowerName.StartsWith("nltwnh"))
                    {
                        PTD.Helpers.Excel.ConvertExcel(file.FullName, file.FullName + ".csv");
                        headerExcel = file.FullName + ".csv";
                    }

                    if (lowerName.StartsWith("nltwnd"))
                    {
                        PTD.Helpers.Excel.ConvertExcel(file.FullName, file.FullName + ".csv");
                        detailExcel = file.FullName + ".csv";
                    }
                }
            }

            Console.WriteLine("Processing Details Text");
            if (!String.IsNullOrEmpty(detailText))
            {
            }

            Console.WriteLine("Processing Header Excel");
            if (!String.IsNullOrEmpty(headerExcel))
            {
            }

            Console.WriteLine("Processing Details Excel");

            if (town == null)
                return;

            Dictionary<string, DataTable> importDataSet = getDataTables((int)town.TownshipId, headerExcel, detailExcel);
            performBulkInsert(importDataSet["header"], PTD.Variables.ConnectionString, "[pti_load].[dbo].[CCAOHeader_EXCEL_BCP]");
            performBulkInsert(importDataSet["detail"], PTD.Variables.ConnectionString, "[pti_load].[dbo].[CCAODetail_EXCEL_BCP]");

            ProcStagedData();
        }

        public static void performBulkInsert(DataTable dataTable, string connectionString, string tableName)
        {
            if (dataTable == null || dataTable.Rows.Count == 0)
            {
                Console.WriteLine("DataTable is empty or null. No bulk insert performed.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.DestinationTableName = tableName;
                    bulkCopy.BatchSize = 100000;
                    bulkCopy.BulkCopyTimeout = 300;
                    bulkCopy.EnableStreaming = true;

                    foreach (DataColumn sourceColumn in dataTable.Columns)
                    {
                        try
                        {
                            bulkCopy.ColumnMappings.Add(sourceColumn.ColumnName, sourceColumn.ColumnName);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error mapping column {sourceColumn.ColumnName}: {ex.Message}");
                            throw;
                        }
                    }

                    try
                    {
                        Stopwatch stopwatch = Stopwatch.StartNew();
                        bulkCopy.WriteToServer(dataTable);
                        stopwatch.Stop();
                        Console.WriteLine($"Bulk insert completed in {stopwatch.ElapsedMilliseconds} ms.");
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"SQL Bulk Copy Error: {ex.Message}");
                        foreach (SqlError error in ex.Errors)
                        {
                            Console.WriteLine($"  Error Number: {error.Number}, Message: {error.Message}, LineNumber: {error.LineNumber}, Source: {error.Source}");
                        }
                        throw;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"General Bulk Copy Error: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        private static object SafeCsv(ArrayList csv, int index)
        {
            if (csv == null || index < 0 || csv.Count <= index)
                return null;
            return csv[index];
        }

        private string getCellValue(object cell)
        {
            string retVal = "";
            if (cell != null)
                retVal = cell.ToString();
            if (retVal.Length >= 200)
                retVal = retVal.Substring(0, 199);
            return retVal;
        }

        public void ProcStagedData()
        {
            String sql = "sp_importdata";
            Console.WriteLine("Executing sp_importdata");
            ExecuteNonQuery(sql);
        }

        private Dictionary<string, DataTable> getDataTables(int town, string headerFile, string detailFile)
        {
            Dictionary<string, DataTable> importDataSets = new Dictionary<string, DataTable>();

            string findPIN = "";
            bool found = false;
            ArrayList csv;
            string strLineText;
            int i = 0;

            DataSet insertDataSet = new DataSet();
            insertDataSet.Locale = CultureInfo.InvariantCulture;
            DataTable insertDataTable = insertDataSet.Tables.Add("HeaderData");

            insertDataTable.Columns.Add("REC_TYPE", typeof(string));
            insertDataTable.Columns.Add("PIN", typeof(string));
            insertDataTable.Columns.Add("OVACLS", typeof(string));
            insertDataTable.Columns.Add("CLASS_DECRIPTION", typeof(string));
            insertDataTable.Columns.Add("CURRENT_LAND", typeof(string));
            insertDataTable.Columns.Add("CURRENT_BUILDING", typeof(string));
            insertDataTable.Columns.Add("CURRENT_TOTAL", typeof(string));
            DataColumn dc = insertDataTable.Columns.Add("FST_PRI_LND", typeof(string));
            dc.AllowDBNull = true;
            insertDataTable.Columns.Add("FST_PRI_BLD", typeof(string));
            insertDataTable.Columns.Add("FST_PRI_TOTAL", typeof(string));
            insertDataTable.Columns.Add("SND_PRI_LND", typeof(string));
            insertDataTable.Columns.Add("SND_PRI_BLD", typeof(string));
            insertDataTable.Columns.Add("SND_PRI_TOTAL", typeof(string));
            insertDataTable.Columns.Add("SND_PRI_YR", typeof(string));
            insertDataTable.Columns.Add("TOWN", typeof(string));
            insertDataTable.Columns.Add("VOLUME", typeof(string));
            insertDataTable.Columns.Add("LOC", typeof(string));
            insertDataTable.Columns.Add("TAX_CODE", typeof(string));
            insertDataTable.Columns.Add("NEIGHBORHOOD", typeof(string));
            insertDataTable.Columns.Add("LANDMARK", typeof(string));
            dc = insertDataTable.Columns.Add("MULTI_INDICATOR", typeof(string));
            dc.AllowDBNull = true;
            insertDataTable.Columns.Add("PRORATE_INDICATOR", typeof(string));
            insertDataTable.Columns.Add("BOARD_INDICATOR", typeof(string));
            insertDataTable.Columns.Add("PARTIAL_INDICATOR", typeof(string));
            insertDataTable.Columns.Add("USER10", typeof(string));
            insertDataTable.Columns.Add("PASS_INDICATOR", typeof(string));
            insertDataTable.Columns.Add("PASS_YEAR", typeof(string));
            insertDataTable.Columns.Add("DIV_YEAR", typeof(string));
            insertDataTable.Columns.Add("DIV_TRANS", typeof(string));
            insertDataTable.Columns.Add("DIV_INDICATOR", typeof(string));
            insertDataTable.Columns.Add("DIV_NO", typeof(string));
            insertDataTable.Columns.Add("OPEN_SPACE_IND", typeof(string));
            insertDataTable.Columns.Add("UNIQUE_INDICATOR", typeof(string));
            insertDataTable.Columns.Add("HOUSENO", typeof(string));
            insertDataTable.Columns.Add("DIR", typeof(string));
            insertDataTable.Columns.Add("STREET", typeof(string));
            insertDataTable.Columns.Add("SUFFIX", typeof(string));
            insertDataTable.Columns.Add("APT", typeof(string));
            insertDataTable.Columns.Add("CITY", typeof(string));
            insertDataTable.Columns.Add("RES_TYPE", typeof(string));
            insertDataTable.Columns.Add("BLDG_USE", typeof(string));
            insertDataTable.Columns.Add("APT_DESC", typeof(string));
            insertDataTable.Columns.Add("COMM_UNITS", typeof(string));
            insertDataTable.Columns.Add("EXT_DESC", typeof(string));
            insertDataTable.Columns.Add("FULL_BATH", typeof(string));
            insertDataTable.Columns.Add("HALF_BATH", typeof(string));
            insertDataTable.Columns.Add("BSMT_DESC", typeof(string));
            insertDataTable.Columns.Add("ATTIC_DESC", typeof(string));
            insertDataTable.Columns.Add("AC", typeof(string));
            insertDataTable.Columns.Add("FIREPLACE", typeof(string));
            insertDataTable.Columns.Add("GAR_DESC", typeof(string));
            insertDataTable.Columns.Add("AGE", typeof(string));
            insertDataTable.Columns.Add("BUILDING_SQ_FT", typeof(string));
            insertDataTable.Columns.Add("LAND_SQ_FT", typeof(string));
            insertDataTable.Columns.Add("BLDG_SF", typeof(string));
            insertDataTable.Columns.Add("UNITS_TOT", typeof(string));
            insertDataTable.Columns.Add("MULTI_SALE", typeof(string));
            insertDataTable.Columns.Add("DEED_TYPE", typeof(string));
            insertDataTable.Columns.Add("SALE_DATE", typeof(string));
            insertDataTable.Columns.Add("SALE_AMOUNT", typeof(string));
            insertDataTable.Columns.Add("APPCNT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_STATUS", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_REASON", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_PIN_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_PROPAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_CURRAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_A_RESLTDATE", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_STATUS", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_REASON", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_PIN_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_PROPAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_CURRAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_B_RESLTDATE", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_STATUS", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_REASON", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_PIN_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_PROPAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_CURRAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_C_RESLTDATE", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_STATUS", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_REASON", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_PIN_RESULT", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_PROPAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_CURRAV", typeof(string));
            insertDataTable.Columns.Add("APPEAL_D_RESLTDATE", typeof(string));
            insertDataTable.Columns.Add("HOSTAT", typeof(string));
            insertDataTable.Columns.Add("HSSTAT", typeof(string));
            insertDataTable.Columns.Add("RECDATE", typeof(string));
            insertDataTable.Columns.Add("YR01", typeof(string));
            insertDataTable.Columns.Add("YR01STAT", typeof(string));
            insertDataTable.Columns.Add("YR01STAT2", typeof(string));
            insertDataTable.Columns.Add("YR01HOEAV", typeof(string));
            insertDataTable.Columns.Add("YR01HSEAV", typeof(string));
            insertDataTable.Columns.Add("YR01FRZ", typeof(string));
            insertDataTable.Columns.Add("YR02", typeof(string));
            insertDataTable.Columns.Add("YR02STAT", typeof(string));
            insertDataTable.Columns.Add("YR02STAT2", typeof(string));
            insertDataTable.Columns.Add("YR02HOEAV", typeof(string));
            insertDataTable.Columns.Add("YR02HSEAV", typeof(string));
            insertDataTable.Columns.Add("YR02FRZ", typeof(string));
            insertDataTable.Columns.Add("YR03", typeof(string));
            insertDataTable.Columns.Add("YR03STAT", typeof(string));
            insertDataTable.Columns.Add("YR03STAT2", typeof(string));
            insertDataTable.Columns.Add("YR03HOEAV", typeof(string));
            insertDataTable.Columns.Add("YR03HSEAV", typeof(string));
            insertDataTable.Columns.Add("YR03FRZ", typeof(string));
            insertDataTable.Columns.Add("YR04", typeof(string));
            insertDataTable.Columns.Add("YR04STAT", typeof(string));
            insertDataTable.Columns.Add("YR04STAT2", typeof(string));
            insertDataTable.Columns.Add("YR04HOEAV", typeof(string));
            insertDataTable.Columns.Add("YR04HSEAV", typeof(string));
            insertDataTable.Columns.Add("YR04FRZ", typeof(string));
            insertDataTable.Columns.Add("YR01YR", typeof(string));
            insertDataTable.Columns.Add("YR01COFE", typeof(string));
            insertDataTable.Columns.Add("YR01TYPE", typeof(string));
            insertDataTable.Columns.Add("YR01REASON", typeof(string));
            insertDataTable.Columns.Add("YR01CESTAT", typeof(string));
            insertDataTable.Columns.Add("YR02YR", typeof(string));
            insertDataTable.Columns.Add("YR02COFE", typeof(string));
            insertDataTable.Columns.Add("YR02TYPE", typeof(string));
            insertDataTable.Columns.Add("YR02REASON", typeof(string));
            insertDataTable.Columns.Add("YR02CESTAT", typeof(string));
            insertDataTable.Columns.Add("YR03YR", typeof(string));
            insertDataTable.Columns.Add("YR03COFE", typeof(string));
            insertDataTable.Columns.Add("YR03TYPE", typeof(string));
            insertDataTable.Columns.Add("YR03REASON", typeof(string));
            insertDataTable.Columns.Add("YR03CESTAT", typeof(string));
            insertDataTable.Columns.Add("YR04COEYR", typeof(string));
            insertDataTable.Columns.Add("YR04COFE", typeof(string));
            insertDataTable.Columns.Add("YR04TYPE", typeof(string));
            insertDataTable.Columns.Add("YR04REASON", typeof(string));
            insertDataTable.Columns.Add("YR04CESTAT", typeof(string));

            DataRow insertDataRow;
            using (StreamReader objReader = new StreamReader(headerFile))
            {
                DateTime procTime = DateTime.Now;
                TimeSpan executionTime;
                while ((strLineText = objReader.ReadLine()) != null)
                {
                    string qry = "";
                    procTime = DateTime.Now;
                    if (strLineText.ToLower().Contains("ovacls"))
                        continue;
                    csv = CRWSoftware.Utils.CSVUtil.CSVParser(strLineText);

                    ArrayList csvCheck = csv;
                    try
                    {
                        if (!String.IsNullOrEmpty(findPIN) && FormatSqlNullableNumericObject(SafeCsv(csv, 1)).ToString().Contains(findPIN))
                            found = true;
                    }
                    catch { }
                    try
                    {
                        insertDataRow = insertDataTable.NewRow();

                        insertDataRow["REC_TYPE"] = FormatSqlTextObject(SafeCsv(csv, 0));
                        insertDataRow["PIN"] = FormatSqlTextObject(SafeCsv(csv, 1));
                        if (insertDataRow["PIN"].ToString().Contains("27314010"))
                            found = true;
                        if (formatString(SafeCsv(csv, 1)) == "05273140100000")
                            found = true;
                        insertDataRow["OVACLS"] = FormatSqlTextObject(SafeCsv(csv, 2));
                        string ovaCls = formatString(SafeCsv(csv, 2));
                        if (ovaCls == "EX" || ovaCls == "RR")
                            insertDataRow["OVACLS"] = "0";

                        insertDataRow["CLASS_DECRIPTION"] = FormatSqlTextObject(SafeCsv(csv, 3));
                        insertDataRow["CURRENT_LAND"] = FormatSqlTextObject(SafeCsv(csv, 4));
                        insertDataRow["CURRENT_BUILDING"] = FormatSqlTextObject(SafeCsv(csv, 5));
                        insertDataRow["CURRENT_TOTAL"] = FormatSqlTextObject(SafeCsv(csv, 6));
                        insertDataRow["FST_PRI_LND"] = FormatSqlTextObject(SafeCsv(csv, 8));
                        insertDataRow["FST_PRI_BLD"] = FormatSqlTextObject(SafeCsv(csv, 9));
                        int priorTotal = 0;
                        try { priorTotal += Convert.ToInt32(formatString(SafeCsv(csv, 8))); } catch { };
                        try { priorTotal += Convert.ToInt32(formatString(SafeCsv(csv, 9))); } catch { };
                        try { insertDataRow["FST_PRI_TOTAL"] = Convert.ToString(priorTotal); }
                        catch { insertDataRow["FST_PRI_TOTAL"] = "0"; }

                        insertDataRow["SND_PRI_LND"] = FormatSqlTextObject(SafeCsv(csv, 11));
                        insertDataRow["SND_PRI_BLD"] = FormatSqlTextObject(SafeCsv(csv, 12));
                        insertDataRow["SND_PRI_TOTAL"] = FormatSqlTextObject(SafeCsv(csv, 13));
                        insertDataRow["SND_PRI_YR"] = FormatSqlTextObject(SafeCsv(csv, 14));
                        insertDataRow["TOWN"] = FormatSqlTextObject(SafeCsv(csv, 15));
                        insertDataRow["VOLUME"] = FormatSqlTextObject(SafeCsv(csv, 16));
                        insertDataRow["LOC"] = null;
                        insertDataRow["TAX_CODE"] = FormatSqlTextObject(SafeCsv(csv, 18));
                        insertDataRow["NEIGHBORHOOD"] = FormatSqlTextObject(SafeCsv(csv, 19));
                        insertDataRow["LANDMARK"] = FormatSqlTextObject(SafeCsv(csv, 20));
                        insertDataRow["MULTI_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 21));
                        insertDataRow["PRORATE_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 22));
                        insertDataRow["BOARD_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 23));
                        insertDataRow["PARTIAL_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 24));
                        insertDataRow["USER10"] = FormatSqlTextObject(SafeCsv(csv, 25));
                        insertDataRow["PASS_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 26));
                        insertDataRow["PASS_YEAR"] = FormatSqlTextObject(SafeCsv(csv, 27));
                        insertDataRow["DIV_YEAR"] = FormatSqlTextObject(SafeCsv(csv, 28));
                        insertDataRow["DIV_TRANS"] = FormatSqlTextObject(SafeCsv(csv, 29));
                        insertDataRow["DIV_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 30));
                        insertDataRow["DIV_NO"] = FormatSqlTextObject(SafeCsv(csv, 31));
                        insertDataRow["OPEN_SPACE_IND"] = FormatSqlTextObject(SafeCsv(csv, 32));
                        insertDataRow["UNIQUE_INDICATOR"] = FormatSqlTextObject(SafeCsv(csv, 33));
                        insertDataRow["HOUSENO"] = FormatSqlTextObject(SafeCsv(csv, 34));
                        insertDataRow["DIR"] = FormatSqlTextObject(SafeCsv(csv, 35));
                        insertDataRow["STREET"] = FormatSqlTextObject(SafeCsv(csv, 36));
                        insertDataRow["SUFFIX"] = FormatSqlTextObject(SafeCsv(csv, 37));
                        insertDataRow["APT"] = FormatSqlTextObject(SafeCsv(csv, 38));
                        insertDataRow["CITY"] = FormatSqlTextObject(SafeCsv(csv, 39));
                        insertDataRow["RES_TYPE"] = FormatSqlTextObject(SafeCsv(csv, 40));
                        insertDataRow["BLDG_USE"] = FormatSqlTextObject(SafeCsv(csv, 41));
                        insertDataRow["APT_DESC"] = FormatSqlTextObject(SafeCsv(csv, 42));
                        insertDataRow["COMM_UNITS"] = FormatSqlTextObject(SafeCsv(csv, 43));
                        insertDataRow["EXT_DESC"] = FormatSqlTextObject(SafeCsv(csv, 44));
                        insertDataRow["FULL_BATH"] = FormatSqlTextObject(SafeCsv(csv, 45));
                        insertDataRow["HALF_BATH"] = FormatSqlTextObject(SafeCsv(csv, 46));
                        insertDataRow["BSMT_DESC"] = FormatSqlTextObject(SafeCsv(csv, 47));
                        insertDataRow["ATTIC_DESC"] = FormatSqlTextObject(SafeCsv(csv, 48));
                        insertDataRow["AC"] = FormatSqlTextObject(SafeCsv(csv, 49));
                        insertDataRow["FIREPLACE"] = FormatSqlTextObject(SafeCsv(csv, 50));
                        insertDataRow["GAR_DESC"] = FormatSqlTextObject(SafeCsv(csv, 51));
                        insertDataRow["AGE"] = FormatSqlTextObject(SafeCsv(csv, 52));
                        insertDataRow["BUILDING_SQ_FT"] = FormatSqlTextObject(SafeCsv(csv, 53));
                        insertDataRow["LAND_SQ_FT"] = FormatSqlTextObject(SafeCsv(csv, 54));
                        insertDataRow["BLDG_SF"] = FormatSqlTextObject(SafeCsv(csv, 55));
                        insertDataRow["UNITS_TOT"] = FormatSqlTextObject(SafeCsv(csv, 56));
                        insertDataRow["MULTI_SALE"] = FormatSqlTextObject(SafeCsv(csv, 57));
                        insertDataRow["DEED_TYPE"] = FormatSqlTextObject(SafeCsv(csv, 58));
                        insertDataRow["SALE_DATE"] = FormatSqlTextObject(SafeCsv(csv, 59));
                        insertDataRow["SALE_AMOUNT"] = FormatSqlTextObject(SafeCsv(csv, 60));
                        insertDataRow["APPCNT"] = FormatSqlTextObject(SafeCsv(csv, 61));

                        insertDataRow["APPEAL_A"] = FormatSqlTextObject(SafeCsv(csv, 62));
                        insertDataRow["APPEAL_A_STATUS"] = FormatSqlTextObject(SafeCsv(csv, 63));
                        insertDataRow["APPEAL_A_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 64));
                        insertDataRow["APPEAL_A_REASON"] = FormatSqlTextObject(SafeCsv(csv, 65));
                        insertDataRow["APPEAL_A_PIN_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 66));
                        insertDataRow["APPEAL_A_PROPAV"] = FormatSqlTextObject(SafeCsv(csv, 67));
                        insertDataRow["APPEAL_A_CURRAV"] = FormatSqlTextObject(SafeCsv(csv, 68));
                        insertDataRow["APPEAL_A_RESLTDATE"] = FormatSqlTextObject(SafeCsv(csv, 69));

                        insertDataRow["APPEAL_B"] = FormatSqlTextObject(SafeCsv(csv, 70));
                        insertDataRow["APPEAL_B_STATUS"] = FormatSqlTextObject(SafeCsv(csv, 71));
                        insertDataRow["APPEAL_B_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 72));
                        insertDataRow["APPEAL_B_REASON"] = FormatSqlTextObject(SafeCsv(csv, 73));
                        insertDataRow["APPEAL_B_PIN_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 74));
                        insertDataRow["APPEAL_B_PROPAV"] = FormatSqlTextObject(SafeCsv(csv, 75));
                        insertDataRow["APPEAL_B_CURRAV"] = FormatSqlTextObject(SafeCsv(csv, 76));
                        insertDataRow["APPEAL_B_RESLTDATE"] = FormatSqlTextObject(SafeCsv(csv, 77));

                        insertDataRow["APPEAL_C"] = FormatSqlTextObject(SafeCsv(csv, 78));
                        insertDataRow["APPEAL_C_STATUS"] = FormatSqlTextObject(SafeCsv(csv, 79));
                        insertDataRow["APPEAL_C_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 80));
                        insertDataRow["APPEAL_C_REASON"] = FormatSqlTextObject(SafeCsv(csv, 81));
                        insertDataRow["APPEAL_C_PIN_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 82));
                        insertDataRow["APPEAL_C_PROPAV"] = FormatSqlTextObject(SafeCsv(csv, 83));
                        insertDataRow["APPEAL_C_CURRAV"] = FormatSqlTextObject(SafeCsv(csv, 84));
                        insertDataRow["APPEAL_C_RESLTDATE"] = FormatSqlTextObject(SafeCsv(csv, 85));

                        insertDataRow["APPEAL_D"] = FormatSqlTextObject(SafeCsv(csv, 86));
                        insertDataRow["APPEAL_D_STATUS"] = FormatSqlTextObject(SafeCsv(csv, 87));
                        insertDataRow["APPEAL_D_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 88));
                        insertDataRow["APPEAL_D_REASON"] = FormatSqlTextObject(SafeCsv(csv, 89));
                        insertDataRow["APPEAL_D_PIN_RESULT"] = FormatSqlTextObject(SafeCsv(csv, 90));
                        insertDataRow["APPEAL_D_PROPAV"] = FormatSqlTextObject(SafeCsv(csv, 91));
                        insertDataRow["APPEAL_D_CURRAV"] = FormatSqlTextObject(SafeCsv(csv, 92));
                        insertDataRow["APPEAL_D_RESLTDATE"] = FormatSqlTextObject(SafeCsv(csv, 93));

                        insertDataRow["HOSTAT"] = FormatSqlTextObject(SafeCsv(csv, 94));
                        insertDataRow["HSSTAT"] = FormatSqlTextObject(SafeCsv(csv, 95));
                        insertDataRow["RECDATE"] = FormatSqlTextObject(SafeCsv(csv, 96));
                        insertDataRow["YR01"] = FormatSqlTextObject(SafeCsv(csv, 97));
                        insertDataRow["YR01STAT"] = FormatSqlTextObject(SafeCsv(csv, 98));
                        insertDataRow["YR01STAT2"] = FormatSqlTextObject(SafeCsv(csv, 99));
                        insertDataRow["YR01HOEAV"] = FormatSqlTextObject(SafeCsv(csv, 100));
                        insertDataRow["YR01HSEAV"] = FormatSqlTextObject(SafeCsv(csv, 101));
                        insertDataRow["YR01FRZ"] = FormatSqlTextObject(SafeCsv(csv, 102));
                        insertDataRow["YR02"] = FormatSqlTextObject(SafeCsv(csv, 103));
                        insertDataRow["YR02STAT"] = FormatSqlTextObject(SafeCsv(csv, 104));
                        insertDataRow["YR02STAT2"] = FormatSqlTextObject(SafeCsv(csv, 105));
                        insertDataRow["YR02HOEAV"] = FormatSqlTextObject(SafeCsv(csv, 106));
                        insertDataRow["YR02HSEAV"] = FormatSqlTextObject(SafeCsv(csv, 107));
                        insertDataRow["YR02FRZ"] = FormatSqlTextObject(SafeCsv(csv, 108));
                        insertDataRow["YR03"] = FormatSqlTextObject(SafeCsv(csv, 109));
                        insertDataRow["YR03STAT"] = FormatSqlTextObject(SafeCsv(csv, 110));
                        insertDataRow["YR03STAT2"] = FormatSqlTextObject(SafeCsv(csv, 111));
                        insertDataRow["YR03HOEAV"] = FormatSqlTextObject(SafeCsv(csv, 112));
                        insertDataRow["YR03HSEAV"] = FormatSqlTextObject(SafeCsv(csv, 113));
                        insertDataRow["YR03FRZ"] = FormatSqlTextObject(SafeCsv(csv, 114));
                        insertDataRow["YR04"] = FormatSqlTextObject(SafeCsv(csv, 115));
                        insertDataRow["YR04STAT"] = FormatSqlTextObject(SafeCsv(csv, 116));
                        insertDataRow["YR04STAT2"] = FormatSqlTextObject(SafeCsv(csv, 117));
                        insertDataRow["YR04HOEAV"] = FormatSqlTextObject(SafeCsv(csv, 118));
                        insertDataRow["YR04HSEAV"] = FormatSqlTextObject(SafeCsv(csv, 119));
                        insertDataRow["YR04FRZ"] = FormatSqlTextObject(SafeCsv(csv, 120));
                        insertDataRow["YR01YR"] = FormatSqlTextObject(SafeCsv(csv, 121));
                        insertDataRow["YR01COFE"] = FormatSqlTextObject(SafeCsv(csv, 122));
                        insertDataRow["YR01TYPE"] = FormatSqlTextObject(SafeCsv(csv, 123));
                        insertDataRow["YR01REASON"] = FormatSqlTextObject(SafeCsv(csv, 124));
                        insertDataRow["YR01CESTAT"] = FormatSqlTextObject(SafeCsv(csv, 125));
                        insertDataRow["YR02YR"] = FormatSqlTextObject(SafeCsv(csv, 126));
                        insertDataRow["YR02COFE"] = FormatSqlTextObject(SafeCsv(csv, 127));
                        insertDataRow["YR02TYPE"] = FormatSqlTextObject(SafeCsv(csv, 128));
                        insertDataRow["YR02REASON"] = FormatSqlTextObject(SafeCsv(csv, 129));
                        insertDataRow["YR02CESTAT"] = FormatSqlTextObject(SafeCsv(csv, 130));
                        insertDataRow["YR03YR"] = FormatSqlTextObject(SafeCsv(csv, 131));
                        insertDataRow["YR03COFE"] = FormatSqlTextObject(SafeCsv(csv, 132));
                        insertDataRow["YR03TYPE"] = FormatSqlTextObject(SafeCsv(csv, 133));
                        insertDataRow["YR03REASON"] = FormatSqlTextObject(SafeCsv(csv, 134));
                        insertDataRow["YR03CESTAT"] = FormatSqlTextObject(SafeCsv(csv, 135));
                        insertDataRow["YR04COEYR"] = FormatSqlTextObject(SafeCsv(csv, 136));
                        insertDataRow["YR04COFE"] = FormatSqlTextObject(SafeCsv(csv, 137));
                        insertDataRow["YR04TYPE"] = FormatSqlTextObject(SafeCsv(csv, 138));
                        insertDataRow["YR04REASON"] = FormatSqlTextObject(SafeCsv(csv, 139));
                        insertDataRow["YR04CESTAT"] = FormatSqlTextObject(SafeCsv(csv, 140));

                        insertDataTable.Rows.Add(insertDataRow);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Header Build Error: " + ex.Message + Environment.NewLine + qry);
                        continue;
                    }
                    if (i % 1000 == 0)
                        Console.WriteLine(town + ": Processed " + Convert.ToString(i) + " Records");
                    i++;
                }
            }

            importDataSets["header"] = insertDataTable;

            insertDataSet = new DataSet();
            insertDataSet.Locale = CultureInfo.InvariantCulture;
            insertDataTable = insertDataSet.Tables.Add("DetailData");

            insertDataTable.Columns.Add("REC_TYPE", typeof(string));
            insertDataTable.Columns.Add("DT_PIN", typeof(Double));
            insertDataTable.Columns.Add("DT_MLT_CD", typeof(int));
            insertDataTable.Columns.Add("DT_CD", typeof(string));
            insertDataTable.Columns.Add("DT_UNIT_MEASURE", typeof(string));
            insertDataTable.Columns.Add("DT_CLASS", typeof(string));
            insertDataTable.Columns.Add("DT_CDU", typeof(string));
            insertDataTable.Columns.Add("DT_FT_FT_AR", typeof(int));
            insertDataTable.Columns.Add("DT_UNIT_PRICE", typeof(int));
            insertDataTable.Columns.Add("DT_YEAR", typeof(int));
            insertDataTable.Columns.Add("DT_AGE", typeof(Double));
            insertDataTable.Columns.Add("DT_EI_LVL", typeof(int));
            insertDataTable.Columns.Add("DT_REL_PAR", typeof(Double));
            insertDataTable.Columns.Add("DT_TOT_VAL", typeof(Double));
            insertDataTable.Columns.Add("DT_KEY_PIN", typeof(Double));
            insertDataTable.Columns.Add("DT_ASSD_VAL_DET", typeof(int));
            insertDataTable.Columns.Add("DT_MARKET", typeof(int));
            insertDataTable.Columns.Add("DT_TOWN", typeof(int));

            i = 0;
            using (StreamReader objReader = new StreamReader(detailFile))
            {
                while ((strLineText = objReader.ReadLine()) != null)
                {
                    csv = CRWSoftware.Utils.CSVUtil.CSVParser(strLineText);
                    if (strLineText.Contains("DT_MLT_CD"))
                        continue;
                    insertDataRow = insertDataTable.NewRow();
                    try
                    {
                        insertDataRow["REC_TYPE"] = FormatSqlTextObject(SafeCsv(csv, 0));
                        insertDataRow["DT_PIN"] = FormatSqlNullableNumericObject(SafeCsv(csv, 1));
                        insertDataRow["DT_MLT_CD"] = FormatSqlNullableNumericObject(SafeCsv(csv, 2));
                        insertDataRow["DT_CD"] = FormatSqlTextObject(SafeCsv(csv, 3));
                        insertDataRow["DT_UNIT_MEASURE"] = FormatSqlTextObject(SafeCsv(csv, 4));
                        insertDataRow["DT_CLASS"] = FormatSqlTextObject(SafeCsv(csv, 5));
                        insertDataRow["DT_CDU"] = FormatSqlTextObject(SafeCsv(csv, 6));
                        insertDataRow["DT_FT_FT_AR"] = FormatSqlNullableNumericObject(SafeCsv(csv, 8));
                        insertDataRow["DT_UNIT_PRICE"] = FormatSqlNullableNumericObject(SafeCsv(csv, 9));
                        insertDataRow["DT_YEAR"] = FormatSqlNullableNumericObject(SafeCsv(csv, 11));
                        insertDataRow["DT_AGE"] = FormatSqlNullableNumericObject(SafeCsv(csv, 12));
                        insertDataRow["DT_EI_LVL"] = FormatSqlNullableNumericObject(SafeCsv(csv, 13));
                        insertDataRow["DT_REL_PAR"] = FormatSqlNullableNumericObject(SafeCsv(csv, 15));
                        insertDataRow["DT_TOT_VAL"] = FormatSqlNullableNumericObject(SafeCsv(csv, 16));
                        insertDataRow["DT_KEY_PIN"] = FormatSqlNullableNumericObject(SafeCsv(csv, 17));
                        insertDataRow["DT_MARKET"] = FormatSqlNullableNumericObject(SafeCsv(csv, 19));
                        insertDataRow["DT_TOWN"] = FormatSqlNullableNumericObject(SafeCsv(csv, 20));

                        if (csv.Count > 24)
                            insertDataRow["DT_ASSD_VAL_DET"] = FormatSqlNullableNumericObject(SafeCsv(csv, 24));
                        if (csv.Count > 25)
                            insertDataRow["DT_MARKET"] = FormatSqlNullableNumericObject(SafeCsv(csv, 25));
                        if (csv.Count > 26)
                            insertDataRow["DT_TOWN"] = FormatSqlNullableNumericObject(SafeCsv(csv, 26));

                        insertDataTable.Rows.Add(insertDataRow);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Detail Build Error: " + ex.Message);
                    }
                    i++;
                }
                importDataSets["detail"] = insertDataTable;
            }
            return importDataSets;
        }

        private object FormatSqlNullableNumericObject(object obj)
        {
            if (obj == null)
                return DBNull.Value;
            string s = obj.ToString().Trim();
            int resInt;
            Double resDouble;
            if (int.TryParse(s, out resInt))
                return resInt;
            if (Double.TryParse(s, out resDouble))
                return resDouble;

            string lower = s.ToLower();
            if (lower == "false" || lower == "f" || lower == "no" || lower == "n")
                return 0;

            if (lower == "true" || lower == "t" || lower == "yes" || lower == "y")
                return 1;

            if (s.ToUpper() == "N/A")
                return DBNull.Value;

            return DBNull.Value;
        }

        public object FormatDBDateObject(object obj)
        {
            string strFormat = Convert.ToString(obj);
            if (strFormat.Contains("00/00/0000"))
                return DBNull.Value;
            try
            {
                return Convert.ToDateTime(strFormat);
            }
            catch { return DBNull.Value; }
        }

        private string FormatSqlTextObject(object obj)
        {
            return formatString(obj);
        }

        private string formatString(object obj)
        {
            if (obj == null)
                return "";
            return obj.ToString();
        }

        private void appendLineToFile(string fileName, string outText)
        {
            using (StreamWriter appendFile = new StreamWriter(fileName, true))
            {
                appendFile.WriteLine(outText);
            }
        }

        private List<LTownship> GetTownships()
        {
            using var session = NHibernateHelper.OpenSession();
            return session.Query<LTownship>().ToList();
        }

        private void cleanTables()
        {
            string qry = "DELETE FROM pti_load.dbo.CCAOHeader_EXCEL_BCP";
            ExecuteNonQuery(qry);
            qry = "DELETE FROM pti_load.dbo.CCAODetail_EXCEL_BCP";
            ExecuteNonQuery(qry);
        }

        private void ExecuteNonQuery(string query)
        {
            using (var connection = new SqlConnection(PTD.Variables.ConnectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.CommandTimeout = 3600;
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
