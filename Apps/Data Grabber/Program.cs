using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

using PTD.Helpers;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Data.SqlClient;
using System.Diagnostics;
//using static System.Net.WebRequestMethods;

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
            string[] args = Environment.GetCommandLineArgs();
            //string action = "download";
            string action = "load";
            //string action = "all";
            //string action = "process";
            if (args.Length > 1)
            {
                action = args[1];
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
                    appRun.ProcStagedData();//appRun.LoadData();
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

            creds = new System.Net.NetworkCredential("veropv", "Ver87Po54!");
            //This will give us the full name path of the executable file:
            //i.e. C:\Program Files\MyApplication\MyApplication.exe
            string strExeFilePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            //This will strip just the working path name:
            //C:\Program Files\MyApplication
            currDirectory = System.IO.Path.GetDirectoryName(strExeFilePath);
            workDir = PTD.Variables.RemoteBCPFolder; //currDirectory + "\\work";
            downloadDir = currDirectory + "\\download";
            processedDir = downloadDir + "\\processed";
            holdDir = downloadDir + "\\hold";

            DirectoriesCreated = true;
            try
            {
                if (!Directory.Exists(workDir))
                    Directory.CreateDirectory(workDir);
            }
            catch
            {
                DirectoriesCreated = false;
            }


            try
            {
                if (!Directory.Exists(downloadDir))
                    Directory.CreateDirectory(downloadDir);
            }
            catch
            {
                DirectoriesCreated = false;
            }

            try
            {
                if (!Directory.Exists(processedDir))
                    Directory.CreateDirectory(processedDir);
            }
            catch
            {
                DirectoriesCreated = false;
            }
            try
            {
                if (!Directory.Exists(holdDir))
                    Directory.CreateDirectory(holdDir);
            }
            catch
            {
                DirectoriesCreated = false;
            }
        }

        public void DownloadData()
        {
            Console.WriteLine("Cleaning Old Files");
            ////UNCOMMENT ////clearDownload();
            DirectoryInfo holdFiles = new DirectoryInfo(holdDir);
            foreach (FileInfo zipfile in holdFiles.GetFiles())
                File.Delete(zipfile.FullName);
            List<Township> townships = new List<Township>();
            Console.WriteLine("Beginning Download");
            try
            {

                FTP getFiles = new FTP(creds);
                townships = Township.GetTownshipList();
                ////UNCOMMENT ////
                getFiles.DownloadFtpDirectory(PTD.Variables.FTPSite, creds, downloadDir);
            }
            catch (Exception ftpEx)
            {
                Console.WriteLine("Error FTPing Files: " + ftpEx.Message);
            }
            DirectoryInfo basedi = new DirectoryInfo(downloadDir);
            try
            {
                //Let's lowercase the filenames for consistency
                foreach (FileInfo zipfile in basedi.GetFiles())
                    if (zipfile.Name != zipfile.Name.ToLower() && zipfile.Extension.ToLower() == ".zip")
                        File.Move(zipfile.FullName, zipfile.FullName.ToLower());

                Console.WriteLine("Download Complete");
            }
            catch (Exception downloadEx)
            {
                Console.WriteLine("Error Downloading Files: " + downloadEx.Message);
            }

            foreach (FileInfo zipfile in basedi.GetFiles())
            {
                string md5Donwload = MD5Util.MD5hashFile(zipfile.FullName);
                string md5Processed = MD5Util.MD5hashFile(processedDir + "\\" + zipfile.Name);
                if (md5Donwload == md5Processed || zipfile.FullName.EndsWith("_old.zip"))
                    FileSystem.TimedDelete(zipfile.FullName, 120);
            }

            foreach (FileInfo zipfile in basedi.GetFiles())
            {
                try { File.Copy(zipfile.FullName, holdDir + "\\" + zipfile.Name); }
                catch { }
            }

        }

        private void clearDownload()
        {
            DirectoryInfo basedi = new DirectoryInfo(downloadDir);
            foreach (FileInfo zipfile in basedi.GetFiles())
                if (zipfile.Extension.ToLower() == ".zip")
                    FileSystem.TimedDelete(zipfile.FullName);
        }
        public void LoadData()
        {
            LoadData(false);
        }

        public void LoadData(bool doLoadOnly)
        {
            Console.WriteLine("Cleaning Tables");
            cleanTables();



            List<Township> townships = Township.GetTownshipList();
            foreach (Township township in townships)
            {
                if (township.TownshipID < 100)//(township.TownshipID >= 38)
                    processTownship(township, doLoadOnly);
            }
            DirectoryInfo myFiles = new DirectoryInfo(holdDir);

            foreach (FileInfo zipfile in myFiles.GetFiles())
            {
                FileSystem.TimedDelete(processedDir + "\\" + zipfile.Name, 120);
                File.Move(zipfile.FullName, processedDir + "\\" + zipfile.Name);
            }
            myFiles = new DirectoryInfo(downloadDir);
            foreach (FileInfo zipfile in myFiles.GetFiles())
                if (zipfile.Name.ToLower().EndsWith(".zip"))
                    FileSystem.TimedDelete(zipfile.FullName, 120);
            Console.WriteLine("Moved Hold Files");
        }

        private void processTownship(Township township)
        {
            processTownship(township, false);
        }
        /// <summary>
        /// Handler for Each Township
        /// </summary>
        private void processTownship(Township township, bool doLoadOnly)
        {
            string tempOutFolder = @"D:\ccao\work\";
            workDir = tempOutFolder;
            PTD.Helpers.Utilities.DeleteDirectoryContents(workDir);
            //TODO: Check If File Needs Processed;

            // set variables
            string zipFileName = downloadDir + "\\" + "nltwn" + Convert.ToString(township.TownshipID) + ".zip";

            string md5Sum = "";
            string outBulkTempHeader = tempOutFolder + "bulkHeader.tsv";
            string outBulkTempDetail = tempOutFolder + "bulkDetail.tsv";
            string outBulkCopyHeader = PTD.Variables.RemoteBCPFolder + "\\bulkHeader.tsv";
            string outBulkCopyDetail = PTD.Variables.RemoteBCPFolder + "\\bulkDetail.tsv";

            if (File.Exists(outBulkTempHeader))
                File.Delete(outBulkTempHeader);
            if (File.Exists(outBulkTempDetail))
                File.Delete(outBulkTempDetail);

            // If no file, no work
            if (!File.Exists(zipFileName))
                return;
            // Get MD5 log and compare to database
            DAOLTownship town = (DAOLTownship)DAOLTownship.SelectOne(township.TownshipID);
            // Compute the zip's hash now that we know the file exists, then compare against the DB record
            md5Sum = PTD.Helpers.MD5Util.MD5hashFile(zipFileName);
            if (town != null && town.Md5sum == md5Sum)
                return;


            // check directories
            if (!Directory.Exists((workDir)))
                Directory.CreateDirectory((workDir));

            // Check Unzip Folder for files and empty 
            DirectoryInfo dii = new DirectoryInfo(workDir);

            foreach (FileInfo file in dii.GetFiles())
                PTD.Helpers.FileSystem.TimedDelete(file.FullName);// file.Delete();

            // Unzip .zip file
            Console.WriteLine(("Unzipping " + zipFileName));
            Zip.UnzipFile(zipFileName, workDir);
            //Data Source=DBSERVER;Initial Catalog=proptaxappeal;User ID=propertytaxdata;Password=Pr0pC00k!@ss21;Connect Timeout=90;Max Pool Size=5000;
            // Look first for txt/csv file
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

            foreach (DirectoryInfo dir in dirs)
            {
                if (!dir.Name.Contains("2022"))
                    dii = dir;
            }

            ExcelFile ef;
            ExcelWorksheet ws;

            foreach (FileInfo file in dii.GetFiles())
            {
                if (file.Name.ToLower().EndsWith("txt") || file.Name.ToLower().EndsWith("csv"))
                {
                    if (file.Name.ToLower().StartsWith("nltwnh"))
                        headerText = file.FullName;
                    if (file.Name.ToLower().StartsWith("nltwnd"))
                        detailText = file.FullName;
                }

                if (file.Name.ToLower().EndsWith("xls") || file.Name.ToLower().EndsWith("xlsx"))
                {
                    if (file.Name.ToLower().StartsWith("nltwnh"))
                    {
                        PTD.Helpers.Excel.ConvertExcel(file.FullName, file.FullName + ".csv");
                        headerExcel = file.FullName + ".csv";

                    }

                    if (file.Name.ToLower().StartsWith("nltwnd"))
                    {
                        PTD.Helpers.Excel.ConvertExcel(file.FullName, file.FullName + ".csv");
                        detailExcel = file.FullName + ".csv";
                    }
                }
            }

            // Open File bulk insert (change excel to csv) //and loop each line

            /* */
            // Repeat for Details
            Console.WriteLine("Processing Details Text");
            #region Detail Text

            if (!String.IsNullOrEmpty(detailText))
            {

            }

            #endregion
            /* */
            // Look for excel (xls/xlsx file)
            Console.WriteLine("Processing Header Excel");
            #region Header Excel

            /* */
            if (!String.IsNullOrEmpty(headerExcel))
            {
            }

            /* */
            #endregion
            Console.WriteLine("Processing Details Excel");
            // Repeat for Details

            #region Detail Excel

            /*
            if (!String.IsNullOrEmpty(detailExcel))
            {
                ef = ExcelFile.Load(detailExcel);
                ws = ef.Worksheets[0];
                using (StreamWriter appendFile = new StreamWriter(outBulkTempDetail, true))
                {
                    appendFile.NewLine = "\n";
                    foreach (ExcelRow row in ws.Rows)
                    {
                        string insLine = "A-HD\t"; //  ,[RecType]
                        insLine += row.Cells[1].Value.ToString() + "\t";
                        insLine += getCellValue(row.Cells[2]) + "\t"; // ,[PIN]
                        insLine += getCellValue(row.Cells[2]) + "\t"; // ,[PIN]
                        insLine += getCellValue(row.Cells[3]) + "\t"; // ,[DT_MLT_CD]
                        insLine += getCellValue(row.Cells[4]) + "\t"; // [DT_TP]
                        insLine += getCellValue(row.Cells[5]) + "\t"; // ,[DT_CD]
                        insLine += getCellValue(row.Cells[6]) + "\t"; // ,[DT_DC]
                        insLine += getCellValue(row.Cells[7]) + "\t"; // ,[DT_UNIT_MEASURE]
                        insLine += getCellValue(row.Cells[8]) + "\t"; // ,[DT_CLASS]
                        insLine += getCellValue(row.Cells[9]) + "\t"; // ,[DT_CDU]
                        insLine += getCellValue(row.Cells[10]) + "\t"; // ,[DT_FT_FT_AR]
                        insLine += getCellValue(row.Cells[11]) + "\t"; // ,[DT_DEPTH]
                        insLine += getCellValue(row.Cells[12]) + "\t"; // ,[DT_UNIT_PRICE]
                        insLine += getCellValue(row.Cells[13]) + "\t"; // ,[DT_DEPTH_FAC]
                        insLine += getCellValue(row.Cells[14]) + "\t"; // ,[DT_CNR_FAC]
                        insLine += getCellValue(row.Cells[15]) + "\t"; // ,[DT_EXCNR_FAC]
                        insLine += getCellValue(row.Cells[16]) + "\t"; // ,[DT_REPRO_COST]
                        insLine += getCellValue(row.Cells[17]) + "\t"; // ,[DT_YEAR]
                        insLine += getCellValue(row.Cells[18]) + "\t"; // ,[DT_AGE]
                        insLine += getCellValue(row.Cells[19]) + "\t"; // ,[DT_EI_LVL]
                        insLine += getCellValue(row.Cells[20]) + "\t"; // ,[DT_PER_ASS]
                        insLine += getCellValue(row.Cells[21]) + "\t"; // ,[DT_REL_PAR]
                        insLine += getCellValue(row.Cells[22]) + "\t"; // ,[DT_TOT_VAL]
                        insLine += getCellValue(row.Cells[23]) + "\t"; // ,[DT_KEY_PIN]
                        insLine += getCellValue(row.Cells[24]) + "\t"; // [DT_SC]
                        insLine += getCellValue(row.Cells[25]) + "\t"; // [DT_ASS_VAL_DET]
                        insLine += getCellValue(row.Cells[26]) + "\t"; // ,[DT_MARKET]
                        insLine += getCellValue(row.Cells[27]); // ,[DT_TOWN]
                        appendFile.WriteLine(insLine);
                        //appendLineToFile(outBulkCopyHeader, insLine);
                    }
                }
            }
            */
            #endregion
            if (town == null)
                return;

            #region Get Dataset Logic            
            Dictionary<string, DataTable> importDataSet = getDataTables((int)town.TownshipId, headerExcel, detailExcel);
            performBulkInsert(importDataSet["header"], PTD.Variables.ConnectionString, "[pti_load].[dbo].[CCAOHeader_EXCEL_BCP]");
            performBulkInsert(importDataSet["detail"], PTD.Variables.ConnectionString, "[pti_load].[dbo].[CCAODetail_EXCEL_BCP]");
            #endregion
            /*
            outBulkCopyHeader = outBulkCopyHeader.Replace("bulkHeader", "NLTWNH" + Convert.ToString(township.TownshipID) + ".xlsx");
            outBulkCopyDetail = outBulkCopyDetail.Replace("bulkDetail", "NLTWND" + Convert.ToString(township.TownshipID) + ".xlsx");

            // move temp to stage
            File.Copy(outBulkTempHeader, outBulkCopyHeader, true);
            File.Copy(outBulkTempDetail, outBulkCopyDetail, true);

            if (File.Exists(outBulkCopyHeader))
                File.Delete(outBulkCopyHeader);
            if (File.Exists(outBulkCopyDetail))
                File.Delete(outBulkCopyDetail);

            File.Copy(outBulkTempHeader, outBulkCopyHeader, true);
            File.Copy(outBulkTempDetail, outBulkCopyDetail, true);


            // Run bulk insert statement
            Console.WriteLine("Inserting Header");
            bulkInsert("NLTWNH" + Convert.ToString(township.TownshipID) + ".xlsx.tsv", true);
            Console.WriteLine("Inserting Details");
            bulkInsert("NLTWND" + Convert.ToString(township.TownshipID) + ".xlsx.tsv", false);

            // TODO: populate data - Can be done after the first iteration is done

            // clean out work directory
            DirectoryInfo di = new DirectoryInfo(workDir);
            foreach (FileInfo file in di.GetFiles())
                FileSystem.TimedDelete(file.FullName);

            di = new DirectoryInfo(@"P:\work");
            foreach (FileInfo file in di.GetFiles())
                FileSystem.TimedDelete(file.FullName);
            //record MD5 to Database
            town.Md5sum = md5Sum;
            //town.Update();

            if (!doLoadOnly)
            {
                ProcStage();
            }
            */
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
                    bulkCopy.BatchSize = 100000; // Adjust for your needs
                    bulkCopy.BulkCopyTimeout = 0; // No timeout
                    bulkCopy.EnableStreaming = true; // Crucial for performance with large datasets.

                    //foreach (DataColumn sc in dataTable.Columns)
                    //{
                    //    Console.WriteLine(sc.ColumnName);
                    //}

                    // Map columns (crucial for performance and to avoid errors)
                    foreach (DataColumn sourceColumn in dataTable.Columns)
                    {
                        try
                        {
                            bulkCopy.ColumnMappings.Add(sourceColumn.ColumnName, sourceColumn.ColumnName);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error mapping column {sourceColumn.ColumnName}: {ex.Message}");
                            throw; // Rethrow exception after logging.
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

                        // Detailed error logging (SQL Server error numbers)
                        foreach (SqlError error in ex.Errors)
                        {
                            Console.WriteLine($"  Error Number: {error.Number}, Message: {error.Message}, LineNumber: {error.LineNumber}, Source: {error.Source}");
                        }
                        throw; // Rethrow exception after logging.

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"General Bulk Copy Error: {ex.Message}");
                        throw; // Rethrow exception after logging.
                    }

                }
            }
        }
        private string getCellValue(ExcelCell cell)
        {
            string retVal = "";
            if (cell != null && cell.Value != null && cell.Value.ToString() != null)
                retVal = cell.Value.ToString();
            if (retVal.Length >= 200)
                retVal = retVal.Substring(0, 199);
            return retVal;
        }

        public void ProcStagedData()
        {
            String sql = "sp_importdata";// "[sp_loadexceldata]";
            Console.WriteLine("Executing sp_importdata");
            PTD.Helpers.Database.ExecuteNonQuery(sql);

        }

        private Dictionary<string, DataTable> getDataTables(int town, string headerFile, string detailFile)
        {
            Dictionary<string, DataTable> importDataSets = new Dictionary<string, DataTable>();

            ExcelFile ef = new ExcelFile();
            ExcelWorksheet ws = ef.Worksheets.Add("SalesData");
            string findPIN = "";
            bool found = false;
            ArrayList csv;
            string strLineText;
            int i = 0;



            //createHeaderRow(ws);                        

            DataSet insertDataSet = new DataSet();
            insertDataSet.Locale = CultureInfo.InvariantCulture;
            DataTable insertDataTable = insertDataSet.Tables.Add("HeaderData");
            #region DataTable column definition

            DataColumn dc = insertDataTable.Columns.Add("REC_TYPE", typeof(string));
            insertDataTable.Columns.Add("PIN", typeof(string));
            insertDataTable.Columns.Add("OVACLS", typeof(string));
            insertDataTable.Columns.Add("CLASS_DECRIPTION", typeof(string));
            insertDataTable.Columns.Add("CURRENT_LAND", typeof(string));
            insertDataTable.Columns.Add("CURRENT_BUILDING", typeof(string));
            insertDataTable.Columns.Add("CURRENT_TOTAL", typeof(string));
            dc = insertDataTable.Columns.Add("FST_PRI_LND", typeof(string));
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
            #endregion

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
                        if (!String.IsNullOrEmpty(findPIN) && FormatSqlNullableNumericObject(csv[1]).ToString().Contains(findPIN))
                            found = true;
                    }
                    catch { }
                    try
                    {

                        insertDataRow = insertDataTable.NewRow();

                        insertDataRow["REC_TYPE"] = FormatSqlTextObject(csv[0]); //RecType
                        insertDataRow["PIN"] = FormatSqlTextObject(csv[1]); //PIN
                        if (insertDataRow["PIN"].ToString().Contains("27314010"))
                            found = true;
                        if (formatString(csv[1]) == "05273140100000")
                            found = true;
                        insertDataRow["OVAcls"] = FormatSqlTextObject(csv[2]);// FormatSqlTextObject(csv[2]);
                        if (csv[2].ToString() == "EX" || csv[2].ToString() == "RR" || insertDataRow["OVAcls"] == DBNull.Value)
                            insertDataRow["OVACLS"] = 0;

                        insertDataRow["CLASS_DECRIPTION"] = FormatSqlTextObject(csv[3]);
                        insertDataRow["CURRENT_LAND"] = FormatSqlTextObject(csv[4]);
                        insertDataRow["CURRENT_BUILDING"] = FormatSqlTextObject(csv[5]);
                        insertDataRow["CURRENT_TOTAL"] = FormatSqlTextObject(csv[6]);
                        insertDataRow["FST_PRI_LND"] = FormatSqlTextObject(csv[8]);
                        insertDataRow["FST_PRI_BLD"] = FormatSqlTextObject(csv[9]);
                        int priorTotal = 0;
                        try { priorTotal += Convert.ToInt32(csv[8]); } catch { };
                        try { priorTotal += Convert.ToInt32(csv[9]); } catch { };
                        try { insertDataRow["FST_PRI_TOTAL"] = Convert.ToString(priorTotal); }
                        catch { insertDataRow["FST_PRI_TOTAL"] = "0"; }

                        insertDataRow["SND_PRI_LND"] = FormatSqlTextObject(csv[11]); //pprior land
                        insertDataRow["SND_PRI_BLD"] = FormatSqlTextObject(csv[12]); //pprior imp
                        insertDataRow["SND_PRI_TOTAL"] = FormatSqlTextObject(csv[13]); //pprior total
                        insertDataRow["SND_PRI_YR"] = FormatSqlTextObject(csv[14]); //pprior year
                        insertDataRow["TOWN"] = FormatSqlTextObject(csv[15]); //town
                        insertDataRow["VOLUME"] = FormatSqlTextObject(csv[16]); // Volume
                        insertDataRow["LOC"] = null;//FormatSqlTextObject(csv[17]);
                        insertDataRow["TAX_CODE"] = FormatSqlTextObject(csv[18]);
                        insertDataRow["NEIGHBORHOOD"] = FormatSqlTextObject(csv[19]);
                        insertDataRow["LANDMARK"] = FormatSqlTextObject(csv[20]);
                        insertDataRow["MULTI_INDICATOR"] = FormatSqlTextObject(csv[21]);
                        insertDataRow["PRORATE_INDICATOR"] = FormatSqlTextObject(csv[22]);
                        insertDataRow["BOARD_INDICATOR"] = FormatSqlTextObject(csv[23]);
                        insertDataRow["PARTIAL_INDICATOR"] = FormatSqlTextObject(csv[24]);
                        insertDataRow["USER10"] = FormatSqlTextObject(csv[25]);
                        insertDataRow["PASS_INDICATOR"] = FormatSqlTextObject(csv[26]);
                        insertDataRow["PASS_YEAR"] = FormatSqlTextObject(csv[27]);
                        insertDataRow["DIV_YEAR"] = FormatSqlTextObject(csv[28]);
                        insertDataRow["DIV_TRANS"] = FormatSqlTextObject(csv[29]);
                        insertDataRow["DIV_INDICATOR"] = FormatSqlTextObject(csv[30]);
                        insertDataRow["DIV_NO"] = FormatSqlTextObject(csv[31]);
                        insertDataRow["OPEN_SPACE_IND"] = FormatSqlTextObject(csv[32]);
                        insertDataRow["UNIQUE_INDICATOR"] = FormatSqlTextObject(csv[33]); //
                        insertDataRow["HOUSENO"] = FormatSqlTextObject(csv[34]); // BROKEN???
                        insertDataRow["DIR"] = FormatSqlTextObject(csv[35]); // House Number
                        insertDataRow["STREET"] = FormatSqlTextObject(csv[36]);
                        insertDataRow["SUFFIX"] = FormatSqlTextObject(csv[37]);
                        insertDataRow["APT"] = FormatSqlTextObject(csv[38]);
                        insertDataRow["CITY"] = FormatSqlTextObject(csv[39]);
                        insertDataRow["RES_TYPE"] = FormatSqlTextObject(csv[40]);
                        insertDataRow["BLDG_USE"] = FormatSqlTextObject(csv[41]);
                        insertDataRow["APT_DESC"] = FormatSqlTextObject(csv[42]);
                        insertDataRow["COMM_UNITS"] = FormatSqlTextObject(csv[43]);
                        insertDataRow["EXT_DESC"] = FormatSqlTextObject(csv[44]);
                        insertDataRow["FULL_BATH"] = FormatSqlTextObject(csv[45]);
                        insertDataRow["HALF_BATH"] = FormatSqlTextObject(csv[46]);
                        insertDataRow["BSMT_DESC"] = FormatSqlTextObject(csv[47]);
                        insertDataRow["ATTIC_DESC"] = FormatSqlTextObject(csv[48]);
                        insertDataRow["AC"] = FormatSqlTextObject(csv[49]);
                        insertDataRow["FIREPLACE"] = FormatSqlTextObject(csv[50]);
                        insertDataRow["GAR_DESC"] = FormatSqlTextObject(csv[51]);
                        insertDataRow["AGE"] = FormatSqlTextObject(csv[52]);
                        insertDataRow["BUILDING_SQ_FT"] = FormatSqlTextObject(csv[53]);
                        insertDataRow["LAND_SQ_FT"] = FormatSqlTextObject(csv[54]);
                        insertDataRow["BLDG_SF"] = FormatSqlTextObject(csv[55]);
                        insertDataRow["UNITS_TOT"] = FormatSqlTextObject(csv[56]);
                        insertDataRow["MULTI_SALE"] = FormatSqlTextObject(csv[57]);// FormatSqlTextObject(csv[2]);
                        insertDataRow["DEED_TYPE"] = FormatSqlTextObject(csv[58]); //"NULL, "; //Deed_type
                        insertDataRow["SALE_DATE"] = FormatSqlTextObject(csv[59]);
                        insertDataRow["SALE_AMOUNT"] = FormatSqlTextObject(csv[60]);
                        insertDataRow["APPCNT"] = FormatSqlTextObject(csv[61]);

                        insertDataRow["APPEAL_A"] = FormatSqlTextObject(csv[62]); // FormatSqlTextObject(csv[62]); //APPEAL A
                        insertDataRow["APPEAL_A_STATUS"] = FormatSqlTextObject(csv[63]);
                        insertDataRow["APPEAL_A_RESULT"] = FormatSqlTextObject(csv[64]);
                        insertDataRow["APPEAL_A_REASON"] = FormatSqlTextObject(csv[65]);
                        insertDataRow["APPEAL_A_PIN_RESULT"] = FormatSqlTextObject(csv[66]);
                        insertDataRow["APPEAL_A_PROPAV"] = FormatSqlTextObject(csv[67]);
                        insertDataRow["APPEAL_A_CURRAV"] = FormatSqlTextObject(csv[68]);
                        insertDataRow["APPEAL_A_RESLTDATE"] = FormatSqlTextObject(csv[69]); //"NULL,";

                        insertDataRow["APPEAL_B"] = FormatSqlTextObject(csv[70]); //CHECKPOINT 1 
                        insertDataRow["APPEAL_B_STATUS"] = FormatSqlTextObject(csv[71]);
                        insertDataRow["APPEAL_B_RESULT"] = FormatSqlTextObject(csv[72]);
                        insertDataRow["APPEAL_B_REASON"] = FormatSqlTextObject(csv[73]);
                        insertDataRow["APPEAL_B_PIN_RESULT"] = FormatSqlTextObject(csv[74]);
                        insertDataRow["APPEAL_B_PROPAV"] = FormatSqlTextObject(csv[75]);
                        insertDataRow["APPEAL_B_CURRAV"] = FormatSqlTextObject(csv[76]);
                        insertDataRow["APPEAL_B_RESLTDATE"] = FormatSqlTextObject(csv[77]);

                        insertDataRow["APPEAL_C"] = FormatSqlTextObject(csv[78]);
                        insertDataRow["APPEAL_C_STATUS"] = FormatSqlTextObject(csv[79]);
                        insertDataRow["APPEAL_C_RESULT"] = FormatSqlTextObject(csv[80]); // GOOD THROUGH HERE
                        insertDataRow["APPEAL_C_REASON"] = FormatSqlTextObject(csv[81]); //CHECKPOINT 2
                        insertDataRow["APPEAL_C_PIN_RESULT"] = FormatSqlTextObject(csv[82]);
                        insertDataRow["APPEAL_C_PROPAV"] = FormatSqlTextObject(csv[83]);
                        insertDataRow["APPEAL_C_CURRAV"] = FormatSqlTextObject(csv[84]);
                        insertDataRow["APPEAL_C_RESLTDATE"] = FormatSqlTextObject(csv[85]);

                        insertDataRow["APPEAL_D"] = FormatSqlTextObject(csv[86]);
                        insertDataRow["APPEAL_D_STATUS"] = FormatSqlTextObject(csv[87]);
                        insertDataRow["APPEAL_D_RESULT"] = FormatSqlTextObject(csv[88]);
                        insertDataRow["APPEAL_D_REASON"] = FormatSqlTextObject(csv[89]);
                        insertDataRow["APPEAL_D_PIN_RESULT"] = FormatSqlTextObject(csv[90]);
                        insertDataRow["APPEAL_D_PROPAV"] = FormatSqlTextObject(csv[91]);
                        insertDataRow["APPEAL_D_CURRAV"] = FormatSqlTextObject(csv[92]);
                        insertDataRow["APPEAL_D_RESLTDATE"] = FormatSqlTextObject(csv[93]);

                        insertDataRow["HOSTAT"] = FormatSqlTextObject(csv[94]);
                        insertDataRow["HSSTAT"] = FormatSqlTextObject(csv[95]);
                        insertDataRow["RECDATE"] = FormatSqlTextObject(csv[96]);
                        insertDataRow["YR01"] = FormatSqlTextObject(csv[97]);
                        insertDataRow["YR01STAT"] = FormatSqlTextObject(csv[98]);
                        insertDataRow["YR01STAT2"] = FormatSqlTextObject(csv[99]);
                        insertDataRow["YR01HOEAV"] = FormatSqlTextObject(csv[100]);
                        insertDataRow["YR01HSEAV"] = FormatSqlTextObject(csv[101]);
                        insertDataRow["YR01FRZ"] = FormatSqlTextObject(csv[102]);
                        insertDataRow["YR02"] = FormatSqlTextObject(csv[103]);
                        insertDataRow["YR02STAT"] = FormatSqlTextObject(csv[104]);
                        insertDataRow["YR02STAT2"] = FormatSqlTextObject(csv[105]);
                        insertDataRow["YR02HOEAV"] = FormatSqlTextObject(csv[106]);
                        insertDataRow["YR02HSEAV"] = FormatSqlTextObject(csv[107]);
                        insertDataRow["YR02FRZ"] = FormatSqlTextObject(csv[108]);
                        insertDataRow["YR03"] = FormatSqlTextObject(csv[109]);
                        insertDataRow["YR03STAT"] = FormatSqlTextObject(csv[110]);
                        insertDataRow["YR03STAT2"] = FormatSqlTextObject(csv[111]);
                        insertDataRow["YR03HOEAV"] = FormatSqlTextObject(csv[112]);
                        insertDataRow["YR03HSEAV"] = FormatSqlTextObject(csv[113]);
                        insertDataRow["YR03FRZ"] = FormatSqlTextObject(csv[114]);
                        insertDataRow["YR04"] = FormatSqlTextObject(csv[115]);
                        insertDataRow["YR04STAT"] = FormatSqlTextObject(csv[116]);
                        insertDataRow["YR04STAT2"] = FormatSqlTextObject(csv[117]);
                        insertDataRow["YR04HOEAV"] = FormatSqlTextObject(csv[118]);
                        insertDataRow["YR04HSEAV"] = FormatSqlTextObject(csv[119]);
                        insertDataRow["YR04FRZ"] = FormatSqlTextObject(csv[120]);
                        insertDataRow["YR01YR"] = FormatSqlTextObject(csv[121]);
                        insertDataRow["YR01COFE"] = FormatSqlTextObject(csv[122]);
                        insertDataRow["YR01TYPE"] = FormatSqlTextObject(csv[123]);
                        insertDataRow["YR01REASON"] = FormatSqlTextObject(csv[124]);
                        insertDataRow["YR01CESTAT"] = FormatSqlTextObject(csv[125]);
                        insertDataRow["YR02YR"] = FormatSqlTextObject(csv[126]);
                        insertDataRow["YR02COFE"] = FormatSqlTextObject(csv[127]);
                        insertDataRow["YR02TYPE"] = FormatSqlTextObject(csv[128]);
                        insertDataRow["YR02REASON"] = FormatSqlTextObject(csv[129]);
                        insertDataRow["YR02CESTAT"] = FormatSqlTextObject(csv[130]);
                        insertDataRow["YR03YR"] = FormatSqlTextObject(csv[131]);
                        insertDataRow["YR03COFE"] = FormatSqlTextObject(csv[132]);
                        insertDataRow["YR03TYPE"] = FormatSqlTextObject(csv[133]);
                        insertDataRow["YR03REASON"] = FormatSqlTextObject(csv[134]);
                        insertDataRow["YR03CESTAT"] = FormatSqlTextObject(csv[135]);
                        insertDataRow["YR04COEYR"] = FormatSqlTextObject(csv[136]);
                        insertDataRow["YR04COFE"] = FormatSqlTextObject(csv[137]);
                        insertDataRow["YR04TYPE"] = FormatSqlTextObject(csv[138]);
                        insertDataRow["YR04REASON"] = FormatSqlTextObject(csv[139]);
                        insertDataRow["YR04CESTAT"] = FormatSqlTextObject(csv[140]);

                        insertDataTable.Rows.Add(insertDataRow);
                    }
                    catch (Exception ex)
                    {
                        string errMsg = ex.Message + Environment.NewLine + qry;
                        Console.WriteLine("Header Build Error: " + ex.Message + Environment.NewLine + qry, true);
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

            #region Details DataTable
            #region DataTable column definition
            //[RecType],[PIN],[DT_MLT_CD],[DT_TP],[DT_CD],[DT_DC],[DT_UNIT_MEASURE],[DT_CLASS],[DT_CDU],[DT_FT_FT_AR],[DT_DEPTH],[DT_UNIT_PRICE],[DT_DEPTH_FAC],[DT_CNR_FAC],[DT_EXCNR_FAC],[DT_REPRO_COST],[DT_YEAR],[DT_AGE],[DT_EI_LVL],[DT_PER_ASS],[DT_REL_PAR],[DT_TOT_VAL],[DT_KEY_PIN],[DT_SC],[DT_ASS_VAL_DET],[DT_MARKET],[DT_TOWN]
            insertDataTable.Columns.Add("REC_TYPE", typeof(string));
            insertDataTable.Columns.Add("DT_PIN", typeof(Double));
            insertDataTable.Columns.Add("DT_MLT_CD", typeof(int));
            //insertDataTable.Columns.Add("DT_TP", typeof(int));
            insertDataTable.Columns.Add("DT_CD", typeof(string));
            //insertDataTable.Columns.Add("DT_DC", typeof(int));
            insertDataTable.Columns.Add("DT_UNIT_MEASURE", typeof(string));
            insertDataTable.Columns.Add("DT_CLASS", typeof(string));
            insertDataTable.Columns.Add("DT_CDU", typeof(string));
            insertDataTable.Columns.Add("DT_FT_FT_AR", typeof(int));
            //insertDataTable.Columns.Add("DT_DEPTH", typeof(int));
            insertDataTable.Columns.Add("DT_UNIT_PRICE", typeof(int));
            //insertDataTable.Columns.Add("DT_DEPTH_FAC", typeof(int));
            //insertDataTable.Columns.Add("DT_CNR_FAC", typeof(int));
            //insertDataTable.Columns.Add("DT_EXCNR_FAC", typeof(int));
            //insertDataTable.Columns.Add("DT_REPRO_COST", typeof(Double));
            insertDataTable.Columns.Add("DT_YEAR", typeof(int));
            insertDataTable.Columns.Add("DT_AGE", typeof(Double));
            insertDataTable.Columns.Add("DT_EI_LVL", typeof(int));
            //insertDataTable.Columns.Add("DT_PER_ASS", typeof(int));
            insertDataTable.Columns.Add("DT_REL_PAR", typeof(Double));
            insertDataTable.Columns.Add("DT_TOT_VAL", typeof(Double));
            insertDataTable.Columns.Add("DT_KEY_PIN", typeof(Double));
            //insertDataTable.Columns.Add("DT_SC", typeof(string));
            insertDataTable.Columns.Add("DT_ASSD_VAL_DET", typeof(int));
            insertDataTable.Columns.Add("DT_MARKET", typeof(int));
            insertDataTable.Columns.Add("DT_TOWN", typeof(int));
            #endregion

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

                        insertDataRow["REC_TYPE"] = FormatSqlTextObject(csv[0]);
                        insertDataRow["DT_PIN"] = FormatSqlNullableNumericObject(csv[1]);
                        insertDataRow["DT_MLT_CD"] = FormatSqlNullableNumericObject(csv[2]);
                        insertDataRow["DT_CD"] = FormatSqlNullableNumericObject(csv[3]);
                        insertDataRow["DT_UNIT_MEASURE"] = FormatSqlTextObject(csv[4]);
                        insertDataRow["DT_CLASS"] = FormatSqlNullableNumericObject(csv[5]);
                        insertDataRow["DT_CDU"] = FormatSqlTextObject(csv[6]);
                        ////insertDataRow["DT_ALTERNATE_CDU"] = FormatSqlTextObject(csv[7]);
                        insertDataRow["DT_FT_FT_AR"] = FormatSqlNullableNumericObject(csv[8]);
                        insertDataRow["DT_UNIT_PRICE"] = FormatSqlNullableNumericObject(csv[9]);
                        ////insertDataRow["DT_NET_MARKET_VALUE"] = FormatSqlNullableNumericObject(csv[10]);
                        insertDataRow["DT_YEAR"] = FormatSqlNullableNumericObject(csv[11]);
                        insertDataRow["DT_AGE"] = FormatSqlNullableNumericObject(csv[12]);
                        insertDataRow["DT_EI_LVL"] = FormatSqlNullableNumericObject(csv[13]);
                        ////insertDataRow["DT_PER_ASSD"] = FormatSqlNullableNumericObject(csv[14]);
                        insertDataRow["DT_REL_PAR"] = FormatSqlNullableNumericObject(csv[15]);
                        insertDataRow["DT_TOT_VAL"] = FormatSqlNullableNumericObject(csv[16]);
                        insertDataRow["DT_KEY_PIN"] = FormatSqlNullableNumericObject(csv[17]);
                        ////insertDataRow["DT_ASSD_VAL_DET"] = FormatSqlNullableNumericObject(csv[18]);
                        //insertDataRow["DT_REPRO_COST"] = FormatSqlNullableNumericObject(csv[19]);
                        insertDataRow["DT_MARKET"] = FormatSqlNullableNumericObject(csv[19]);
                        insertDataRow["DT_TOWN"] = FormatSqlNullableNumericObject(csv[20]);
                        ////insertDataRow["DT_EXEMPT_PCT"] = FormatSqlNullableNumericObject(csv[21]);
                        ////insertDataRow["DT_INCENTIVE_START_YR"] = FormatSqlNullableNumericObject(csv[22]);

                        //insertDataRow["DT_SC"] = DBNull.Value;
                        //insertDataRow["DT_ASSD_VAL_DET"] = DBNull.Value;
                        //insertDataRow["DT_MARKET"] = DBNull.Value;
                        //insertDataRow["DT_TOWN"] = DBNull.Value;

                        //if (csv.Count > 23)
                        //    insertDataRow["DT_SC"] = FormatSqlNullableNumericObject(csv[23]); //typeof(string));
                        if (csv.Count > 24)
                            insertDataRow["DT_ASSD_VAL_DET"] = FormatSqlNullableNumericObject(csv[24]); //typeof(int));
                        if (csv.Count > 25)
                            insertDataRow["DT_MARKET"] = FormatSqlNullableNumericObject(csv[25]); //typeof(int));
                        if (csv.Count > 26)
                            insertDataRow["DT_TOWN"] = FormatSqlNullableNumericObject(csv[26]); //typeof(int));

                        insertDataTable.Rows.Add(insertDataRow);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    i++;
                }
                importDataSets["detail"] = insertDataTable;
                #endregion
            }
            return importDataSets;
        }
        private object FormatSqlNullableNumericObject(object obj)
        {
            obj = obj.ToString().Trim();
            int resInt;
            Double resDouble;
            if (int.TryParse(obj.ToString(), out resInt))
                return resInt;
            if (Double.TryParse(obj.ToString(), out resDouble))
                return resDouble;

            if (Convert.ToString(obj).ToLower() == "false" || Convert.ToString(obj).ToLower() == "f" || Convert.ToString(obj).ToLower() == "no" || Convert.ToString(obj).ToLower() == "n")
                return 0;

            if (Convert.ToString(obj).ToLower() == "true" || Convert.ToString(obj).ToLower() == "t" || Convert.ToString(obj).ToLower() == "yes" || Convert.ToString(obj).ToLower() == "y")
                return 1;

            if (obj.ToString().ToUpper() == "N/A")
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
        /// <summary>
        /// Bulk Insert text file. Tab delimited.  1 record per row
        /// </summary>
        /// <param name="isHeader"></param>
        private void bulkInsert(string fileName, bool isHeader)
        {
            string insTable = "[pti_load].[dbo].[CCAODetail_EXCEL_BCP]";
            if (isHeader)
                insTable = "[pti_load].[dbo].[CCAOHeader_EXCEL_BCP]";
            //string bcpFile = PTD.Variables.LocalBCPFolder + "\\" + fileName.Replace(PTD.Variables.RemoteBCPFolder,"");
            string bcpFile = PTD.Variables.LocalBCPFolder + "\\" + fileName;
            string qry = "BULK INSERT " + insTable + Environment.NewLine +
            "FROM '" + bcpFile + "'" + Environment.NewLine +
            "WITH (FIRSTROW=2," + Environment.NewLine +
            "FIELDTERMINATOR = '\\t'," + Environment.NewLine +
            "ROWTERMINATOR='\\n'," + Environment.NewLine +
            "BATCHSIZE=100000," + Environment.NewLine +
            "MAXERRORS=10" + Environment.NewLine +
            ")";
            PTD.Helpers.Database.ExecuteNonQuery(qry);
            return;
        }

        private void cleanTables()
        {
            string qry = "DELETE FROM pti_load.dbo.CCAOHeader_EXCEL_BCP";
            PTD.Helpers.Database.ExecuteNonQuery(qry);
            qry = "DELETE FROM pti_load.dbo.CCAODetail_EXCEL_BCP";
            PTD.Helpers.Database.ExecuteNonQuery(qry);
            //PTD.Helpers.Database.ExecuteNonQuery("DELETE FROM [dbo].[CCAOHeader_BULKINSERT]");
            //PTD.Helpers.Database.ExecuteNonQuery("DELETE FROM [dbo].[CCAODetail_BULKINSERT]");
        }
    }
}