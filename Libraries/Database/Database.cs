using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Dynamic;

namespace PTD.Helpers
{
    public class Database
    {
        public enum TablesType
        {
            Base = 0
            , Load = 1
            , LoadString = 2
        }

        //string bulkInsert = "BULK INSERT TABLENAME FROM 'FILEPATH'";
        private static String _connectionString = PTD.Variables.ConnectionString;
        public static String LoadSQLHeader(string fileName, int townshipID)
        {
            return bulkLoadData(fileName, "CCAOHeader_BULKINSERT", townshipID);
        }
        public static String LoadSQLDetails(string fileName, int townshipID)
        {
            return bulkLoadData(fileName, "CCAODetail_BULKINSERT", townshipID);
        }

        private static String bulkLoadData(string filename, string tablename, int townshipID)
        {
            string loadStatus = "";
            try
            {
                //System.Data.DataTable table = Com.StellmanGreene.CSVReader.CSVReader.ReadCSVFile(filename, true);
                //Let' change this to Sylvan.Data.Csv
                var dr = Sylvan.Data.Csv.CsvDataReader.Create(filename);
                System.Data.DataTable table = new System.Data.DataTable();
                table.Load(dr);
                
                SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    SqlBulkCopy copy = new SqlBulkCopy(conn, SqlBulkCopyOptions.KeepIdentity, transaction);
                    copy.DestinationTableName = tablename;
                    copy.WriteToServer(table);
                    transaction.Commit();
                    // check do we need to move from _BULKINSERT to non?                    
                    //loadStatus = "Successfully Processed Township " + Convert.ToString(townshipID);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    loadStatus = "Error Processing Township: " + ex.Message;
                }
                finally
                {
                    conn.Close();
                }
            }
            catch
            {

            }
            return loadStatus;
        }

        public static void RecreateAllLoadTables()
        {
            RecreateTables(TablesType.LoadString);
            RecreateTables(TablesType.Load);
            RecreateTables(TablesType.Base);
        }
        public static void RecreateTables(Database.TablesType tableType)
        {
            SqlConnection conn = new SqlConnection(_connectionString);

            string qry = "";
            switch (tableType)
            {
                case TablesType.Base:
                    qry = "IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCAODetail]') AND type in (N'U'))" + Environment.NewLine +
                          "DROP TABLE [dbo].[CCAODetail]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "CREATE TABLE [dbo].[CCAODetail](" + Environment.NewLine;
                    qry += "	[detail_id] [int] IDENTITY(1,1) NOT NULL," + Environment.NewLine;
                    qry += "	[RecType] [nvarchar](4) NULL," + Environment.NewLine;
                    qry += "	[PIN] [float] NOT NULL," + Environment.NewLine;
                    qry += "	[DT_MLT_CD] [int] NOT NULL," + Environment.NewLine;
                    qry += "	[DT_TP] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_CD] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_DC] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_UNIT_MEASURE] [nvarchar](2) NULL," + Environment.NewLine;
                    qry += "	[DT_CLASS] [nvarchar](3) NULL," + Environment.NewLine;
                    qry += "	[DT_CDU] [nvarchar](2) NULL," + Environment.NewLine;
                    qry += "	[DT_FT_FT_AR] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_DEPTH] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_UNIT_PRICE] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_DEPTH_FAC] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_CNR_FAC] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_EXCNR_FAC] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_REPRO_COST] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_YEAR] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_AGE] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_EI_LVL] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_PER_ASS] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_REL_PAR] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_TOT_VAL] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_KEY_PIN] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_SC] [nvarchar](1) NULL," + Environment.NewLine;
                    qry += "	[DT_ASS_VAL_DET] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_MARKET] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_TOWN] [float] NULL," + Environment.NewLine;
                    qry += " CONSTRAINT [PK_CCAODetail] PRIMARY KEY CLUSTERED " + Environment.NewLine;
                    qry += "(" + Environment.NewLine;
                    qry += "	[detail_id] ASC" + Environment.NewLine;
                    qry += ")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]" + Environment.NewLine;
                    qry += ") ON [PRIMARY]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCAOHeader]') AND type in (N'U'))" + Environment.NewLine;
                    qry += "DROP TABLE [dbo].[CCAOHeader]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "CREATE TABLE [dbo].[CCAOHeader](" + Environment.NewLine;
                    qry += "	[RecType] [nvarchar](4) NULL," + Environment.NewLine;
                    qry += "	[PIN] [float] NOT NULL," + Environment.NewLine;
                    qry += "	[OVAcls] [float] NULL," + Environment.NewLine;
                    qry += "	[Class_Description] [nvarchar](150) NULL," + Environment.NewLine;
                    qry += "	[Current_Land] [float] NULL," + Environment.NewLine;
                    qry += "	[Current_Building] [float] NULL," + Environment.NewLine;
                    qry += "	[Current_Total] [float] NULL," + Environment.NewLine;
                    qry += "	[Prior_Land] [float] NULL," + Environment.NewLine;
                    qry += "	[Prior_Building] [float] NULL," + Environment.NewLine;
                    qry += "	[Prior_Total] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Land] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Building] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Total] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Town] [float] NULL," + Environment.NewLine;
                    qry += "	[Volume] [float] NULL," + Environment.NewLine;
                    qry += "	[Loc] [nvarchar](5) NULL," + Environment.NewLine;
                    qry += "	[Tax_Code] [float] NULL," + Environment.NewLine;
                    qry += "	[Neighborhood] [float] NULL," + Environment.NewLine;
                    qry += "	[Landmark] [float] NULL," + Environment.NewLine;
                    qry += "	[Multi_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Prorate_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Board_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Partial_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Home_Imp_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Pass_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Pass_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Div_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Div_Trans] [nvarchar](1) NULL," + Environment.NewLine;
                    qry += "	[Div_Indicator] [int] NULL," + Environment.NewLine;
                    qry += "	[Div_No] [float] NULL," + Environment.NewLine;
                    qry += "	[Open_Space_Ind] [int] NULL," + Environment.NewLine;
                    qry += "	[Unique_Indicator] [int] NULL," + Environment.NewLine;
                    qry += "	[Houseno] [float] NULL," + Environment.NewLine;
                    qry += "	[Dir] [nvarchar](2) NULL," + Environment.NewLine;
                    qry += "	[Street] [nvarchar](22) NULL," + Environment.NewLine;
                    qry += "	[Suffix] [nvarchar](4) NULL," + Environment.NewLine;
                    qry += "	[Apt] [nvarchar](5) NULL," + Environment.NewLine;
                    qry += "	[City] [nvarchar](28) NULL," + Environment.NewLine;
                    qry += "	[Res_Type] [nvarchar](25) NULL," + Environment.NewLine;
                    qry += "	[Bldg_Use] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Apt_Desc] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Comm_Units] [nvarchar](1) NULL," + Environment.NewLine;
                    qry += "	[Ext_Desc] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Full_Bath] [float] NULL," + Environment.NewLine;
                    qry += "	[Half_Bath] [float] NULL," + Environment.NewLine;
                    qry += "	[Bsmt_Desc] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Attic_Desc] [nvarchar](25) NULL," + Environment.NewLine;
                    qry += "	[Ac] [float] NULL," + Environment.NewLine;
                    qry += "	[Fireplace] [float] NULL," + Environment.NewLine;
                    qry += "	[Gar_Desc] [nvarchar](20) NULL," + Environment.NewLine;
                    qry += "	[Age] [float] NULL," + Environment.NewLine;
                    qry += "	[Building_Sq_Ft] [float] NULL," + Environment.NewLine;
                    qry += "	[Land_Sq_Ft] [float] NULL," + Environment.NewLine;
                    qry += "	[Bldg_Sf] [nvarchar](50) NULL," + Environment.NewLine;
                    qry += "	[Units_Tot] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Multi_Sale] [float] NULL," + Environment.NewLine;
                    qry += "	[Deed_Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Sale_Date] [varchar](30) NULL," + Environment.NewLine;
                    qry += "	[Sale_Amount] [float] NULL," + Environment.NewLine;
                    qry += "	[AppCnt] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Hostat] [float] NULL," + Environment.NewLine;
                    qry += "	[Hsstat] [float] NULL," + Environment.NewLine;
                    qry += "	[Recdate] [varchar](30) NULL," + Environment.NewLine;
                    qry += "	[Yr01] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01stat] [int] NULL," + Environment.NewLine;
                    qry += "	[Yr01stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02stat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03] [float] NULL," + Environment.NewLine;
                    qry += "	[Yyr03stat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04stat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01CEStat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02CEStat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03CEStat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04CEStat] [float] NULL," + Environment.NewLine;
                    qry += " CONSTRAINT [PK_CCAOHeader] PRIMARY KEY CLUSTERED " + Environment.NewLine;
                    qry += "(" + Environment.NewLine;
                    qry += "	[PIN] ASC" + Environment.NewLine;
                    qry += ")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]" + Environment.NewLine;
                    qry += ") ON [PRIMARY]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);
                    break;
                case TablesType.Load:
                    qry = "";
                    qry += "IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCAODetail_LOAD]') AND type in (N'U'))" + Environment.NewLine;
                    qry += "DROP TABLE [dbo].[CCAODetail_LOAD]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "CREATE TABLE [dbo].[CCAODetail_LOAD](" + Environment.NewLine;
                    qry += "	[RecType] [nvarchar](4) NULL," + Environment.NewLine;
                    qry += "	[PIN] [float] NOT NULL," + Environment.NewLine;
                    qry += "	[DT_MLT_CD] [int] NOT NULL," + Environment.NewLine;
                    qry += "	[DT_TP] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_CD] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_DC] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_UNIT_MEASURE] [nvarchar](2) NULL," + Environment.NewLine;
                    qry += "	[DT_CLASS] [nvarchar](3) NULL," + Environment.NewLine;
                    qry += "	[DT_CDU] [nvarchar](2) NULL," + Environment.NewLine;
                    qry += "	[DT_FT_FT_AR] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_DEPTH] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_UNIT_PRICE] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_DEPTH_FAC] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_CNR_FAC] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_EXCNR_FAC] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_REPRO_COST] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_YEAR] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_AGE] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_EI_LVL] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_PER_ASS] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_REL_PAR] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_TOT_VAL] [int] NULL," + Environment.NewLine;
                    qry += "	[DT_KEY_PIN] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_SC] [nvarchar](1) NULL," + Environment.NewLine;
                    qry += "	[DT_ASS_VAL_DET] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_MARKET] [float] NULL," + Environment.NewLine;
                    qry += "	[DT_TOWN] [float] NULL" + Environment.NewLine;
                    qry += ") ON [PRIMARY]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCAOHeader_LOAD]') AND type in (N'U'))" + Environment.NewLine;
                    qry += "DROP TABLE [dbo].[CCAOHeader_LOAD]" + Environment.NewLine;

                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "CREATE TABLE [dbo].[CCAOHeader_LOAD](" + Environment.NewLine;
                    qry += "	[RecType] [nvarchar](4) NULL," + Environment.NewLine;
                    qry += "	[PIN] [float] NOT NULL," + Environment.NewLine;
                    qry += "	[OVAcls] [float] NULL," + Environment.NewLine;
                    qry += "	[Class_Description] [nvarchar](150) NULL," + Environment.NewLine;
                    qry += "	[Current_Land] [float] NULL," + Environment.NewLine;
                    qry += "	[Current_Building] [float] NULL," + Environment.NewLine;
                    qry += "	[Current_Total] [float] NULL," + Environment.NewLine;
                    qry += "	[Prior_Land] [float] NULL," + Environment.NewLine;
                    qry += "	[Prior_Building] [float] NULL," + Environment.NewLine;
                    qry += "	[Prior_Total] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Land] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Building] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Total] [float] NULL," + Environment.NewLine;
                    qry += "	[Pprior_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Town] [float] NULL," + Environment.NewLine;
                    qry += "	[Volume] [float] NULL," + Environment.NewLine;
                    qry += "	[Loc] [nvarchar](5) NULL," + Environment.NewLine;
                    qry += "	[Tax_Code] [float] NULL," + Environment.NewLine;
                    qry += "	[Neighborhood] [float] NULL," + Environment.NewLine;
                    qry += "	[Landmark] [float] NULL," + Environment.NewLine;
                    qry += "	[Multi_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Prorate_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Board_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Partial_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Home_Imp_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Pass_Indicator] [float] NULL," + Environment.NewLine;
                    qry += "	[Pass_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Div_Year] [float] NULL," + Environment.NewLine;
                    qry += "	[Div_Trans] [nvarchar](1) NULL," + Environment.NewLine;
                    qry += "	[Div_Indicator] [nvarchar](20) NULL," + Environment.NewLine;
                    qry += "	[Div_No] [float] NULL," + Environment.NewLine;
                    qry += "	[Open_Space_Ind] [int] NULL," + Environment.NewLine;
                    qry += "	[Unique_Indicator] [int] NULL," + Environment.NewLine;
                    qry += "	[Houseno] [float] NULL," + Environment.NewLine;
                    qry += "	[Dir] [nvarchar](2) NULL," + Environment.NewLine;
                    qry += "	[Street] [nvarchar](22) NULL," + Environment.NewLine;
                    qry += "	[Suffix] [nvarchar](4) NULL," + Environment.NewLine;
                    qry += "	[Apt] [nvarchar](5) NULL," + Environment.NewLine;
                    qry += "	[City] [nvarchar](28) NULL," + Environment.NewLine;
                    qry += "	[Res_Type] [nvarchar](25) NULL," + Environment.NewLine;
                    qry += "	[Bldg_Use] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Apt_Desc] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Comm_Units] [nvarchar](1) NULL," + Environment.NewLine;
                    qry += "	[Ext_Desc] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Full_Bath] [float] NULL," + Environment.NewLine;
                    qry += "	[Half_Bath] [float] NULL," + Environment.NewLine;
                    qry += "	[Bsmt_Desc] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Attic_Desc] [nvarchar](25) NULL," + Environment.NewLine;
                    qry += "	[Ac] [float] NULL," + Environment.NewLine;
                    qry += "	[Fireplace] [float] NULL," + Environment.NewLine;
                    qry += "	[Gar_Desc] [nvarchar](20) NULL," + Environment.NewLine;
                    qry += "	[Age] [float] NULL," + Environment.NewLine;
                    qry += "	[Building_Sq_Ft] [float] NULL," + Environment.NewLine;
                    qry += "	[Land_Sq_Ft] [float] NULL," + Environment.NewLine;
                    qry += "	[Bldg_Sf] [nvarchar](50) NULL," + Environment.NewLine;
                    qry += "	[Units_Tot] [nvarchar](15) NULL," + Environment.NewLine;
                    qry += "	[Multi_Sale] [float] NULL," + Environment.NewLine;
                    qry += "	[Deed_Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Sale_Date] [varchar](30) NULL," + Environment.NewLine;
                    qry += "	[Sale_Amount] [float] NULL," + Environment.NewLine;
                    qry += "	[AppCnt] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Status] [nvarchar](35) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Pin_Result] [nvarchar](30) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_PropAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_CurrAv] [float] NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_ResltDate] [nvarchar](10) NULL," + Environment.NewLine;
                    qry += "	[Hostat] [float] NULL," + Environment.NewLine;
                    qry += "	[Hsstat] [float] NULL," + Environment.NewLine;
                    qry += "	[Recdate] [varchar](30) NULL," + Environment.NewLine;
                    qry += "	[Yr01] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01stat] [int] NULL," + Environment.NewLine;
                    qry += "	[Yr01stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02stat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03] [float] NULL," + Environment.NewLine;
                    qry += "	[Yyr03stat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04stat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04stat2] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04hoeav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04hseav] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04frz] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr01CEStat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr02CEStat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr03CEStat] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04Yr] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04CofE] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04Type] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04Reason] [float] NULL," + Environment.NewLine;
                    qry += "	[Yr04CEStat] [float] NULL," + Environment.NewLine;
                    qry += " CONSTRAINT [PK_CCAOHeader_LOAD] PRIMARY KEY CLUSTERED " + Environment.NewLine;
                    qry += "(" + Environment.NewLine;
                    qry += "	[PIN] ASC" + Environment.NewLine;
                    qry += ")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]" + Environment.NewLine;
                    qry += ") ON [PRIMARY]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);
                    break;
                case TablesType.LoadString:
                    qry = "";
                    qry += "IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCAODetail_LOADSTRINGS]') AND type in (N'U'))" + Environment.NewLine;
                    qry += "DROP TABLE [dbo].[CCAODetail_LOADSTRINGS]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "CREATE TABLE [dbo].[CCAODetail_LOADSTRINGS](" + Environment.NewLine;
                    qry += "	[RecType] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[PIN] [nvarchar](250) NOT NULL," + Environment.NewLine;
                    qry += "	[DT_MLT_CD] [nvarchar](250) NOT NULL," + Environment.NewLine;
                    qry += "	[DT_TP] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_CD] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_DC] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_UNIT_MEASURE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_CLASS] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_CDU] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_FT_FT_AR] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_DEPTH] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_UNIT_PRICE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_DEPTH_FAC] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_CNR_FAC] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_EXCNR_FAC] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_REPRO_COST] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_YEAR] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_AGE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_EI_LVL] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_PER_ASS] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_REL_PAR] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_TOT_VAL] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_KEY_PIN] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_SC] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_ASS_VAL_DET] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_MARKET] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[DT_TOWN] [nvarchar](250) NULL" + Environment.NewLine;
                    qry += ") ON [PRIMARY]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CCAOHeader_LOADSTRINGS]') AND type in (N'U'))" + Environment.NewLine;
                    qry += "DROP TABLE [dbo].[CCAOHeader_LOADSTRINGS]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);

                    qry = "";
                    qry += "CREATE TABLE [dbo].[CCAOHeader_LOADSTRINGS](" + Environment.NewLine;
                    qry += "	[RecType] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[PIN] [nvarchar](250) NOT NULL," + Environment.NewLine;
                    qry += "	[OVAcls] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Class_Description] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Current_Land] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Current_Building] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Current_Total] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Prior_Land] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Prior_Building] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Prior_Total] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Pprior_Land] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Pprior_Building] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Pprior_Total] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Pprior_Year] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Town] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Volume] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Loc] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Tax_Code] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Neighborhood] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Landmark] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Multi_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Prorate_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Board_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Partial_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Home_Imp_Year] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Pass_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Pass_Year] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Div_Year] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Div_Trans] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Div_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Div_No] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Open_Space_Ind] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Unique_Indicator] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Houseno] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Dir] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Street] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Suffix] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Apt] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[City] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Res_Type] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Bldg_Use] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Apt_Desc] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Comm_Units] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Ext_Desc] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Full_Bath] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Half_Bath] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Bsmt_Desc] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Attic_Desc] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Ac] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Fireplace] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Gar_Desc] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Age] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Building_Sq_Ft] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Land_Sq_Ft] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Bldg_Sf] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Units_Tot] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Multi_Sale] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Deed_Type] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Sale_Date] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Sale_Amount] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[AppCnt] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Status] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_Pin_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_PropAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_CurrAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_A_ResltDate] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Status] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_Pin_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_PropAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_CurrAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_B_ResltDate] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Status] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_Pin_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_PropAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_CurrAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_C_ResltDate] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Status] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_Pin_Result] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_PropAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_CurrAv] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Appeal_D_ResltDate] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Hostat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Hsstat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Recdate] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01stat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01stat2] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01hoeav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01hseav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01frz] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02stat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02stat2] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02hoeav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02hseav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02frz] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yyr03stat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03stat2] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03hoeav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03hseav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03frz] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04stat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04stat2] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04hoeav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04hseav] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04frz] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01Yr] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01CofE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01Type] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr01CEStat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02Yr] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02CofE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02Type] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr02CEStat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03Yr] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03CofE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03Type] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr03CEStat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04Yr] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04CofE] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04Type] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04Reason] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += "	[Yr04CEStat] [nvarchar](250) NULL," + Environment.NewLine;
                    qry += " CONSTRAINT [PK_CCAOHeader_LOADSTRING] PRIMARY KEY CLUSTERED " + Environment.NewLine;
                    qry += "(" + Environment.NewLine;
                    qry += "	[PIN] ASC" + Environment.NewLine;
                    qry += ")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]" + Environment.NewLine;
                    qry += ") ON [PRIMARY]" + Environment.NewLine;
                    Database.ExecuteNonQuery(qry, conn);
                    break;
            }
            conn.Close();
            conn.Dispose();
        }

        public static string ExecuteNonQuery(string query)
        {
            return ExecuteNonQuery(query, _connectionString);
        }

        public static string ExecuteNonQuery(string query, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        command.CommandTimeout = 3600;
                        command.ExecuteNonQuery();
                        return "1"; // Success
                    }
                    catch (SqlException sqlEx)
                    {
                        Console.WriteLine("SQL Error: " + sqlEx.Message);
                        return sqlEx.Message;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        return ex.Message;
                    }
                }
            }
        }
        public static string ExecuteNonQuery(string query, SqlConnection connection)
        {
            SqlCommand sqlcmd = new SqlCommand(query, connection);
            try
            {
                if (connection.State != System.Data.ConnectionState.Open)
                {
                    sqlcmd.Connection.Close();
                    sqlcmd.Connection.Open();
                }
                sqlcmd.CommandTimeout = 3600;
                sqlcmd.ExecuteNonQuery();
            }
            catch (SqlException sqlEx)
            {
                Console.WriteLine("Error Executing Query: " + sqlEx);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Executing Query (Other):" + ex.Message);
                return ex.Message;
            }
            finally { sqlcmd.Dispose(); }
            return "1";
        }

        public List<dynamic> GetDataSetDictionary(string query)
        {
            return GetDataSetDictionary(query, _connectionString);
        }
        public List<dynamic> GetDataSetDictionary(string query, string connectionString)
        {
            return DataSetHelper.ConvertDataSetToDynamicDictionary(GetDataSet(query, connectionString));
        }
        public DataSet GetDataSet(string query)
        {
            return GetDataSet(query, PTD.Variables.ConnectionString);
        }

        public DataSet GetDataSet(string query, string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.CommandTimeout = 600;
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataSet = new DataSet();
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataSet);
                        }
                        catch (SqlException sqlEx)
                        {
                            Console.WriteLine("SQL Error: " + sqlEx.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        return dataSet;
                    }
                }
            }
        }
        private SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(PTD.Variables.ConnectionString);
            return conn;
        }

        public static DataTable GetDataTable(string query)
        {
            string emptyResults = "SELECT '' AS [empty]";
            Database db = new Database();
            DataSet ds = db.GetDataSet(query);
            try
            {
                return ds.Tables[0];
            }
            catch
            {
                if (query != emptyResults)
                    return GetDataTable(emptyResults);
                else
                    return new DataTable();
            }
        }
        public static Dictionary<string, object> GetDict(DataTable dt)
        {
            return dt.AsEnumerable()
                .ToDictionary<DataRow, string, object>(row => row.Field<string>(0),
                    row => row.Field<object>(1));
        }
        public static string SetSqlString(string sqlString)
        {
            string retString = "";
            if (!String.IsNullOrEmpty(sqlString))
                retString = "'" + sqlString.Replace("'", "''") + "'";
            return retString;
        }
    }

    public class QueryResults
    {
        private string _query;
        private Variables[] _headers;
        private Variables[] _rows;


        private Database dbDatabase = new Database();

        public string Query { get { return _query; } set { _query = value; } }
        public Variables[] Headers { get { return _headers; } set { _headers = value; } }
        public Variables[] Rows { get { return _rows; } set { _rows = value; } }

        public QueryResults()
        {
            _query = "";
            _headers = new Variables[0];
            _rows = new Variables[0];
        }


        public QueryResults(string query)
        {
            _query = query;


        }

        private void popQuery()
        {
            _headers = new Variables[0];
            _rows = new Variables[0];
            DataSet data = dbDatabase.GetDataSet(_query);

        }


    }

    public class DataSetHelper
    {
        public static List<dynamic> ConvertDataSetToDynamicDictionary(DataSet dataSet)
        {
            var dynamicList = new List<dynamic>();

            foreach (DataTable table in dataSet.Tables)
            {
                foreach (DataRow row in table.Rows)
                {
                    dynamic expandoObject = new ExpandoObject();
                    var dictionary = (IDictionary<string, object>)expandoObject;

                    foreach (DataColumn column in table.Columns)
                    {
                        dictionary[column.ColumnName] = row[column];
                    }

                    dynamicList.Add(expandoObject);
                }
            }

            return dynamicList;
        }
    }
}
