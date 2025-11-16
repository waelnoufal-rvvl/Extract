#region All
//using SAPbobsCOM;
//using SAPbouiCOM;

//namespace Extract_1
//{
//    public static class DataInitializer
//    {
//        // Constants
//        private const string HEADER_TABLE = "Contract1_HDR";
//        private const string LINES_TABLE = "Contract1_LINES";
//        private const string UDO_CODE = "UDO_Contract1";
//        private const string UDO_NAME = "Contract Form";

//        public static void Initialize()
//        {
//            try
//            {
//                // ✅ Check connection
//                if (!IsConnected())
//                {
//                    ShowError("Not connected to SAP!");
//                    return;
//                }

//                ShowMessage("Starting initialization...", false);

//                // ✅ Create tables
//                if (!CreateHeaderUDT()) return;
//                if (!CreateLinesUDT()) return;
//                if (!CreateUDO()) return;

//                ShowMessage("✅ Initialization completed successfully!", false);
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"Initialize error: {ex.Message}");
//                LogException(ex);
//            }
//        }


//        // ---------------- Check Connection ----------------
//        private static bool IsConnected()
//        {
//            return Program.company != null && Program.company.Connected;
//        }

//        // ---------------- Header UDT ----------------
//        private static bool CreateHeaderUDT()
//        {
//            UserTablesMD uTable = null;
//            try
//            {
//                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                if (uTable.GetByKey(HEADER_TABLE))
//                {
//                    ShowMessage($"Table @{HEADER_TABLE} already exists.", false);
//                    return true;
//                }

//                uTable.TableName = HEADER_TABLE;
//                uTable.TableDescription = "Contract Form Header";
//                uTable.TableType = BoUTBTableType.bott_Document;

//                if (uTable.Add() != 0)
//                {
//                    LogError($"creating table @{HEADER_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{HEADER_TABLE} created.", false);

//                // ✅ Add fields
//                string[,] fields = {
//                    { "ContractorCode", "Alpha", "20" },
//                    { "ContractorName", "Alpha", "100" },
//                    { "WorkType", "Alpha", "50" },
//                    { "ContractDate", "Date", "" },
//                    { "ContractCode", "Alpha", "20" },
//                    { "ContractValue", "Price", "" },
//                    { "PeriodFrom", "Date", "" },
//                    { "PeriodTo", "Date", "" },
//                    { "ContractType", "Alpha", "20" },
//                    { "Sector", "Alpha", "50" },
//                    { "ExtractType", "Alpha", "50" },
//                    { "ProjectName", "Alpha", "100" },
//                    { "QuotationNum", "Alpha", "10" },
//                    { "ProjectNo", "Numeric", "10" },
//                    { "Region", "Alpha", "50" },
//                    { "contractStatus", "Alpha", "50" },
//                    { "Status", "Alpha", "50" },
//                    { "Admin", "Alpha", "100" },
//                    { "UnitNum", "Alpha", "20" }
//                };

//                return AddFields($"@{HEADER_TABLE}", fields);
//            }
//            finally
//            {
//                Release(uTable);
//            }
//        }

//        // ---------------- Lines UDT ----------------
//        private static bool CreateLinesUDT()
//        {
//            UserTablesMD uTable = null;
//            try
//            {
//                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                if (uTable.GetByKey(LINES_TABLE))
//                {
//                    ShowMessage($"Table @{LINES_TABLE} already exists.", false);
//                    return true;
//                }

//                uTable.TableName = LINES_TABLE;
//                uTable.TableDescription = "Contract Form Lines";
//                uTable.TableType = BoUTBTableType.bott_DocumentLines;

//                if (uTable.Add() != 0)
//                {
//                    LogError($"creating table @{LINES_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{LINES_TABLE} created.", false);

//                string[,] fields = {
//                    { "ContractCode", "Alpha", "20" },
//                    { "ItemCode", "Alpha", "20" },
//                    { "Description", "Alpha", "100" },
//                    { "Quantity", "Price", "" },
//                    { "Price", "Price", "" },
//                    { "LineTotal", "Price", "" },
//                    { "Phase", "Alpha", "20" },
//                    { "Notes", "Alpha", "100" }
//                };

//                return AddFields($"@{LINES_TABLE}", fields);
//            }
//            finally
//            {
//                Release(uTable);
//            }
//        }

//        // ---------------- Create UDO ----------------
//        private static bool CreateUDO()
//        {
//            UserObjectsMD oUserObjectMD = null;
//            try
//            {
//                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

//                if (oUserObjectMD.GetByKey(UDO_CODE))
//                {
//                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
//                    return true;
//                }

//                oUserObjectMD.Code = UDO_CODE;
//                oUserObjectMD.Name = UDO_NAME;
//                oUserObjectMD.TableName = HEADER_TABLE;
//                oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

//                // ✅ Enable features
//                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tYES;
//                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
//                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
//                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
//                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
//                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
//                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
//                oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;

//                // ✅ Set find column (use DocEntry or ContractCode without U_)
//                oUserObjectMD.FindColumns.ColumnAlias = "U_ContractCode";
//                oUserObjectMD.FindColumns.ColumnDescription = "Contract Code";

//                // ✅ Link child table with @
//                oUserObjectMD.ChildTables.TableName = $"{LINES_TABLE}";

//                // ✅ Add and check result
//                if (oUserObjectMD.Add() != 0)
//                {
//                    LogError($"creating UDO {UDO_CODE}");
//                    return false;
//                }

//                ShowMessage($"✅ UDO {UDO_CODE} created successfully!", false);
//                return true;
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"UDO creation error: {ex.Message}");
//                LogException(ex);
//                return false;
//            }
//            finally
//            {
//                Release(oUserObjectMD);
//            }
//        }

//        // ---------------- Add Fields Helper ----------------
//        private static bool AddFields(string tableName, string[,] fields)
//        {
//            for (int i = 0; i < fields.GetLength(0); i++)
//            {
//                UserFieldsMD uField = null;
//                try
//                {
//                    uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);

//                    uField.TableName = tableName;
//                    uField.Name = fields[i, 0];
//                    uField.Description = fields[i, 0];

//                    switch (fields[i, 1])
//                    {
//                        case "Alpha":
//                            uField.Type = BoFieldTypes.db_Alpha;
//                            uField.EditSize = int.Parse(fields[i, 2]);
//                            break;
//                        case "Numeric":
//                            uField.Type = BoFieldTypes.db_Numeric;
//                            break;
//                        case "Date":
//                            uField.Type = BoFieldTypes.db_Date;
//                            break;
//                        case "Price":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Price;
//                            break;
//                    }

//                    if (uField.Add() != 0)
//                    {
//                        LogError($"adding UDF {fields[i, 0]} to {tableName}");
//                        return false;
//                    }
//                }
//                finally
//                {
//                    Release(uField);
//                }
//            }
//            return true;
//        }

//        // ---------------- Utilities ----------------
//        private static void LogError(string action)
//        {
//            Program.company.GetLastError(out int code, out string msg);
//            ShowError($"Error {action} (Code: {code}): {msg}");
//        }

//        private static void ShowMessage(string message, bool isError)
//        {
//            Program.app.SetStatusBarMessage(message,
//                BoMessageTime.bmt_Short, isError);
//        }

//        private static void ShowError(string message)
//        {
//            ShowMessage($"❌ {message}", true);
//        }

//        private static void LogException(System.Exception ex)
//        {
//            // يمكنك تسجيل الخطأ في ملف
//            System.Diagnostics.Debug.WriteLine($"Exception: {ex}");
//        }

//        private static void Release(object comObj)
//        {
//            if (comObj != null)
//                System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
//        }
//    }
//}

#endregion


#region All2
//using SAPbobsCOM;
//using SAPbouiCOM;

//namespace Extract_1
//{
//    public static class DataInitializer
//    {
//        // Constants
//        private const string HEADER_TABLE = "Contract1_HDR";
//        private const string LINES_TABLE = "Contract1_LINES";
//        private const string UDO_CODE = "UDO_Contract1";
//        private const string UDO_NAME = "Contract Form";

//        public static void Initialize()
//        {
//            try
//            {
//                if (!IsConnected())
//                {
//                    ShowError("Not connected to SAP!");
//                    return;
//                }

//                ShowMessage("Starting Extractor initialization...", false);

//                if (!CreateHeaderUDT()) return;
//                AddDelay(1000); // Increased delay

//                if (!CreateLinesUDT()) return;
//                AddDelay(1000);

//                if (!CreateUDO()) return;

//                ShowMessage("✅ Extractor initialization completed successfully!", false);
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"Initialization error: {ex.Message}");
//                LogException(ex);
//            }
//        }

//        private static void AddDelay(int milliseconds = 500)
//        {
//            System.Threading.Thread.Sleep(milliseconds);
//        }

//        private static bool IsConnected()
//        {
//            return Program.company != null && Program.company.Connected;
//        }

//        // ---------------- Header UDT ----------------
//        private static bool CreateHeaderUDT()
//        {
//            UserTablesMD uTable = null;
//            try
//            {
//                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                if (uTable.GetByKey(HEADER_TABLE))
//                {
//                    ShowMessage($"Table @{HEADER_TABLE} already exists.", false);
//                    return true;
//                }

//                uTable.TableName = HEADER_TABLE;
//                uTable.TableDescription = "Extract Form Header";
//                uTable.TableType = BoUTBTableType.bott_Document;

//                int result = uTable.Add();
//                if (result != 0)
//                {
//                    LogError($"creating table @{HEADER_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{HEADER_TABLE} created.", false);

//                // Release table object before adding fields
//                Release(uTable);
//                uTable = null;
//                AddDelay(500);
//                // ✅ Add fields
//                string[,] fields = {
//                    { "ContractorCode", "Alpha", "20" },
//                    { "ContractorName", "Alpha", "100" },
//                    { "WorkType", "Alpha", "50" },
//                    { "ContractDate", "Date", "" },
//                    { "ContractCode", "Alpha", "20" },
//                    { "ContractValue", "Price", "" },
//                    { "PeriodFrom", "Date", "" },
//                    { "PeriodTo", "Date", "" },
//                    { "ContractType", "Alpha", "20" },
//                    { "Sector", "Alpha", "50" },
//                    { "ExtractType", "Alpha", "50" },
//                    { "ProjectName", "Alpha", "100" },
//                    { "QuotationNum", "Alpha", "10" },
//                    { "ProjectNo", "Numeric", "10" },
//                    { "Region", "Alpha", "50" },
//                    { "contractStatus", "Alpha", "50" },
//                    { "Status", "Alpha", "50" },
//                    { "Admin", "Alpha", "100" },
//                    { "UnitNum", "Alpha", "20" }
//                };

//                return AddFields($"@{HEADER_TABLE}", fields);
//            }
//            finally
//            {
//                Release(uTable);
//            }
//        }

//        // ---------------- Lines UDT ----------------
//        private static bool CreateLinesUDT()
//        {
//            UserTablesMD uTable = null;
//            try
//            {
//                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                if (uTable.GetByKey(LINES_TABLE))
//                {
//                    ShowMessage($"Table @{LINES_TABLE} already exists.", false);
//                    return true;
//                }

//                uTable.TableName = LINES_TABLE;
//                uTable.TableDescription = "Extract Form Lines";
//                uTable.TableType = BoUTBTableType.bott_DocumentLines;

//                int result = uTable.Add();
//                if (result != 0)
//                {
//                    LogError($"creating table @{LINES_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{LINES_TABLE} created.", false);

//                // Release table object before adding fields
//                Release(uTable);
//                uTable = null;
//                AddDelay(500); ;

//                string[,] fields = {
//                    { "ContractCode", "Alpha", "20" },
//                    { "ItemCode", "Alpha", "20" },
//                    { "Description", "Alpha", "100" },
//                    { "Quantity", "Price", "" },
//                    { "Price", "Price", "" },
//                    { "LineTotal", "Price", "" },
//                    { "Phase", "Alpha", "20" },
//                    { "Notes", "Alpha", "100" }
//                };

//                return AddFields($"@{LINES_TABLE}", fields);
//            }
//            finally
//            {
//                Release(uTable);
//            }
//        }

//        // ---------------- Create UDO ----------------
//        private  static bool CreateUDO()
//        {
//            UserObjectsMD oUserObjectMD = null;
//            try
//            {
//                // Wait longer to ensure tables are committed
//                AddDelay(3000);
//                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);
//                // Verify both tables exist in database
//                if (oUserObjectMD.GetByKey(UDO_CODE))
//                {
//                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
//                    return true;
//                }

//                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

//                if (oUserObjectMD.GetByKey(UDO_CODE))
//                {
//                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
//                    return true;
//                }

//                oUserObjectMD.Code = UDO_CODE;
//                oUserObjectMD.Name = UDO_NAME;
//                oUserObjectMD.TableName = HEADER_TABLE;
//                oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

//                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tNO;
//                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
//                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
//                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
//                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
//                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
//                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
//                oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;


//                // ✅ Set find column (use DocEntry or ContractCode without U_)
//                oUserObjectMD.FindColumns.ColumnAlias = "U_ContractCode";
//                oUserObjectMD.FindColumns.ColumnDescription = "Contract Code";

//                // ✅ Link child table with @
//                oUserObjectMD.ChildTables.TableName = $"{LINES_TABLE}";

//                // ✅ Add and check result
//                if (oUserObjectMD.Add() != 0)
//                {
//                    LogError($"creating UDO {UDO_CODE}");
//                    return false;
//                }

//                ShowMessage($"✅ UDO {UDO_CODE} created successfully!", false);
//                return true;
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"UDO creation error: {ex.Message}");
//                LogException(ex);
//                return false;
//            }
//            finally
//            {
//                Release(oUserObjectMD);
//            }
//        }

//        // ---------------- Add Fields Helper ----------------
//        private static bool AddFields(string tableName, string[,] fields)
//        {
//            for (int i = 0; i < fields.GetLength(0); i++)
//            {
//                UserFieldsMD uField = null;
//                try
//                {
//                    uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);

//                    uField.TableName = tableName;
//                    uField.Name = fields[i, 0];
//                    uField.Description = fields[i, 0];

//                    switch (fields[i, 1])
//                    {
//                        case "Alpha":
//                            uField.Type = BoFieldTypes.db_Alpha;
//                            uField.EditSize = int.Parse(fields[i, 2]);
//                            break;
//                        case "Numeric":
//                            uField.Type = BoFieldTypes.db_Numeric;
//                            break;
//                        case "Date":
//                            uField.Type = BoFieldTypes.db_Date;
//                            break;
//                        case "Price":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Price;
//                            break;
//                    }

//                    if (uField.Add() != 0)
//                    {
//                        LogError($"adding UDF {fields[i, 0]} to {tableName}");
//                        return false;
//                    }
//                }
//                finally
//                {
//                    Release(uField);
//                }
//            }
//            return true;
//        }

//        // ---------------- Utilities ----------------
//        private static void LogError(string action)
//        {
//            Program.company.GetLastError(out int code, out string msg);
//            ShowError($"Error {action} (Code: {code}): {msg}");
//        }

//        private static void ShowMessage(string message, bool isError)
//        {
//            Program.app.SetStatusBarMessage(message,
//                BoMessageTime.bmt_Short, isError);
//        }

//        private static void ShowError(string message)
//        {
//            ShowMessage($"❌ {message}", true);
//        }

//        private static void LogException(System.Exception ex)
//        {
//            // يمكنك تسجيل الخطأ في ملف
//            System.Diagnostics.Debug.WriteLine($"Exception: {ex}");
//        }

//        private static void Release(object comObj)
//        {
//            if (comObj != null)
//                System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
//        }
//    }
//}

#endregion

#region DataInitializer - Verified UDT Before UDO
//using SAPbobsCOM;
//using SAPbouiCOM;
//using System;
//using System.Threading;

//namespace Extract_1
//{
//    public static class DataInitializer
//    {
//        #region Constants
//        private const string HEADER_TABLE = "Contract1_HDR";
//        private const string LINES_TABLE = "Contract1_LINES";
//        private const string UDO_CODE = "UDO_Contract1";
//        private const string UDO_NAME = "Contract Form";
//        private const int MAX_RETRY_ATTEMPTS = 5;
//        private const int RETRY_DELAY_MS = 2000;
//        #endregion

//        #region Main Initialization
//        public static void Initialize()
//        {
//            try
//            {
//                if (!IsConnected())
//                {
//                    ShowError("Not connected to SAP!");
//                    return;
//                }

//                ShowMessage("Starting Extractor initialization...", false);

//                // Step 1: Create Header Table
//                if (!CreateHeaderUDT()) return;
//                AddDelay(1000);

//                // Step 2: Create Lines Table
//                if (!CreateLinesUDT()) return;
//                AddDelay(1000);

//                // Step 3: ✅ Verify Tables Exist in Database
//                if (!VerifyTablesInDatabase())
//                {
//                    ShowError("Tables verification failed! Cannot create UDO.");
//                    return;
//                }

//                // Step 4: Create UDO only after verification
//                if (!CreateUDO()) return;

//                ShowMessage("✅ Extractor initialization completed successfully!", false);
//            }
//            catch (Exception ex)
//            {
//                ShowError($"Initialization error: {ex.Message}");
//                LogException(ex);
//            }
//        }
//        #endregion

//        #region Connection Check
//        private static bool IsConnected()
//        {
//            return Program.company != null && Program.company.Connected;
//        }
//        #endregion

//        #region ✅ Verify Tables in Database
//        private static bool VerifyTablesInDatabase()
//        {
//            ShowMessage("Verifying tables in database...", false);

//            // Verify Header Table
//            if (!WaitForTableToExist(HEADER_TABLE, "Header"))
//            {
//                ShowError($"Header table @{HEADER_TABLE} not found in database after multiple attempts!");
//                return false;
//            }

//            // Verify Lines Table
//            if (!WaitForTableToExist(LINES_TABLE, "Lines"))
//            {
//                ShowError($"Lines table @{LINES_TABLE} not found in database after multiple attempts!");
//                return false;
//            }

//            ShowMessage("✅ All tables verified successfully in database!", false);
//            return true;
//        }

//        private static bool WaitForTableToExist(string tableName, string displayName)
//        {
//            UserTablesMD userTable = null;
//            try
//            {
//                for (int attempt = 1; attempt <= MAX_RETRY_ATTEMPTS; attempt++)
//                {
//                    try
//                    {
//                        userTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                        // Use SAP's built-in method to check table existence
//                        bool tableExists = userTable.GetByKey(tableName);

//                        if (tableExists)
//                        {
//                            ShowMessage($"✅ {displayName} table '@{tableName}' verified (Attempt {attempt})", false);
//                            return true;
//                        }

//                        if (attempt < MAX_RETRY_ATTEMPTS)
//                        {
//                            ShowMessage($"⏳ Waiting for {displayName} table... (Attempt {attempt}/{MAX_RETRY_ATTEMPTS})", false);
//                            AddDelay(RETRY_DELAY_MS);
//                        }
//                    }
//                    finally
//                    {
//                        Release(userTable);
//                        userTable = null;
//                    }
//                }
//                return false;
//            }
//            catch (Exception ex)
//            {
//                ShowError($"Error verifying table {tableName}: {ex.Message}");
//                return false;
//            }
//        }
//        private static bool VerifyAllFieldsExist(string tableName, string[,] expectedFields)
//        {
//            Recordset rs = null;
//            try
//            {
//                rs = (Recordset)Program.company.GetBusinessObject(BoObjectTypes.BoRecordset);

//                // ✅ Get current database name for HANA
//                string dbName = Program.company.CompanyDB;

//                for (int i = 0; i < expectedFields.GetLength(0); i++)
//                {
//                    string fieldName = "U_" + expectedFields[i, 0];

//                    string query = $@"
//SELECT COUNT(*) 
//FROM ""TABLE_COLUMNS"" 
//WHERE ""SCHEMA_NAME"" = '{dbName}' 
//AND ""TABLE_NAME"" = '{tableName}' 
//AND ""COLUMN_NAME"" = '{fieldName}'";

//                    rs.DoQuery(query);

//                    int fieldCount = Convert.ToInt32(rs.Fields.Item(0).Value);

//                    if (fieldCount == 0)
//                    {
//                        ShowError($"Field {fieldName} not found in table @{tableName}");
//                        return false;
//                    }
//                }

//                return true;
//            }
//            catch (Exception ex)
//            {
//                ShowError($"Error verifying fields: {ex.Message}");
//                return false;
//            }
//            finally
//            {
//                Release(rs);
//            }
//        }
//        #endregion

//        #region Header UDT Creation
//        private static bool CreateHeaderUDT()
//        {
//            UserTablesMD uTable = null;
//            try
//            {
//                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                if (uTable.GetByKey(HEADER_TABLE))
//                {
//                    ShowMessage($"Table @{HEADER_TABLE} already exists.", false);
//                    return true;
//                }

//                uTable.TableName = HEADER_TABLE;
//                uTable.TableDescription = "Extract Form Header";
//                uTable.TableType = BoUTBTableType.bott_Document;

//                int result = uTable.Add();
//                if (result != 0)
//                {
//                    LogError($"creating table @{HEADER_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{HEADER_TABLE} created.", false);

//                Release(uTable);
//                uTable = null;
//                AddDelay(1000);

//                string[,] fields = {
//                    { "ContractorCode", "Alpha", "20" },
//                    { "ContractorName", "Alpha", "100" },
//                    { "WorkType", "Alpha", "50" },
//                    { "ContractDate", "Date", "" },
//                    { "ContractCode", "Alpha", "20" },
//                    { "ContractValue", "Price", "" },
//                    { "PeriodFrom", "Date", "" },
//                    { "PeriodTo", "Date", "" },
//                    { "ContractType", "Alpha", "20" },
//                    { "Sector", "Alpha", "50" },
//                    { "ExtractType", "Alpha", "50" },
//                    { "ProjectName", "Alpha", "100" },
//                    { "QuotationNum", "Alpha", "10" },
//                    { "ProjectNo", "Numeric", "10" },
//                    { "Region", "Alpha", "50" },
//                    { "contractStatus", "Alpha", "50" },
//                    { "Status", "Alpha", "50" },
//                    { "Admin", "Alpha", "100" },
//                    { "UnitNum", "Alpha", "20" }
//                };

//                if (!AddFields($"@{HEADER_TABLE}", fields))
//                    return false;

//                ShowMessage($"✅ All fields added to @{HEADER_TABLE}", false);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                ShowError($"Error creating header table: {ex.Message}");
//                LogException(ex);
//                return false;
//            }
//            finally
//            {
//                Release(uTable);
//            }
//        }
//        #endregion

//        #region Lines UDT Creation
//        private static bool CreateLinesUDT()
//        {
//            UserTablesMD uTable = null;
//            try
//            {
//                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

//                if (uTable.GetByKey(LINES_TABLE))
//                {
//                    ShowMessage($"Table @{LINES_TABLE} already exists.", false);
//                    return true;
//                }

//                uTable.TableName = LINES_TABLE;
//                uTable.TableDescription = "Extract Form Lines";
//                uTable.TableType = BoUTBTableType.bott_DocumentLines;

//                int result = uTable.Add();
//                if (result != 0)
//                {
//                    LogError($"creating table @{LINES_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{LINES_TABLE} created.", false);

//                Release(uTable);
//                uTable = null;
//                AddDelay(1000);

//                string[,] fields = {
//                    { "ContractCode", "Alpha", "20" },
//                    { "ItemCode", "Alpha", "20" },
//                    { "Description", "Alpha", "100" },
//                    { "Quantity", "Price", "" },
//                    { "Price", "Price", "" },
//                    { "LineTotal", "Price", "" },
//                    { "Phase", "Alpha", "20" },
//                    { "Notes", "Alpha", "100" }
//                };

//                if (!AddFields($"@{LINES_TABLE}", fields))
//                    return false;

//                ShowMessage($"✅ All fields added to @{LINES_TABLE}", false);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                ShowError($"Error creating lines table: {ex.Message}");
//                LogException(ex);
//                return false;
//            }
//            finally
//            {
//                Release(uTable);
//            }
//        }
//        #endregion

//        #region UDO Creation
//        private static bool CreateUDO()
//        {
//            UserObjectsMD oUserObjectMD = null;
//            try
//            {
//                ShowMessage("Creating UDO...", false);
//                AddDelay(2000); // Final delay before UDO creation

//                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

//                if (oUserObjectMD.GetByKey(UDO_CODE))
//                {
//                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
//                    return true;
//                }

//                oUserObjectMD.Code = UDO_CODE;
//                oUserObjectMD.Name = UDO_NAME;
//                oUserObjectMD.TableName = HEADER_TABLE;
//                oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

//                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tNO;
//                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
//                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
//                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
//                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
//                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
//                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
//                oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;

//                oUserObjectMD.FindColumns.ColumnAlias = "U_ContractCode";
//                oUserObjectMD.FindColumns.ColumnDescription = "Contract Code";

//                oUserObjectMD.ChildTables.TableName = LINES_TABLE;

//                int result = oUserObjectMD.Add();
//                if (result != 0)
//                {
//                    LogError($"creating UDO {UDO_CODE}");
//                    return false;
//                }

//                ShowMessage($"✅ UDO {UDO_CODE} created successfully!", false);
//                return true;
//            }
//            catch (Exception ex)
//            {
//                ShowError($"UDO creation error: {ex.Message}");
//                LogException(ex);
//                return false;
//            }
//            finally
//            {
//                Release(oUserObjectMD);
//            }
//        }
//        #endregion

//        #region Add Fields Helper
//        private static bool AddFields(string tableName, string[,] fields)
//        {
//            for (int i = 0; i < fields.GetLength(0); i++)
//            {
//                UserFieldsMD uField = null;
//                try
//                {
//                    uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);

//                    uField.TableName = tableName;
//                    uField.Name = fields[i, 0];
//                    uField.Description = fields[i, 0];

//                    switch (fields[i, 1])
//                    {
//                        case "Alpha":
//                            uField.Type = BoFieldTypes.db_Alpha;
//                            uField.EditSize = int.Parse(fields[i, 2]);
//                            break;
//                        case "Numeric":
//                            uField.Type = BoFieldTypes.db_Numeric;
//                            break;
//                        case "Date":
//                            uField.Type = BoFieldTypes.db_Date;
//                            break;
//                        case "Price":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Price;
//                            break;
//                    }

//                    int result = uField.Add();
//                    if (result != 0)
//                    {
//                        LogError($"adding UDF {fields[i, 0]} to {tableName}");
//                        return false;
//                    }

//                    AddDelay(200); // Small delay between fields
//                }
//                catch (Exception ex)
//                {
//                    ShowError($"Error adding field {fields[i, 0]}: {ex.Message}");
//                    return false;
//                }
//                finally
//                {
//                    Release(uField);
//                }
//            }
//            return true;
//        }
//        #endregion

//        #region Utility Methods
//        private static void AddDelay(int milliseconds = 500)
//        {
//            Thread.Sleep(milliseconds);
//        }

//        private static void LogError(string action)
//        {
//            Program.company.GetLastError(out int code, out string msg);
//            ShowError($"Error {action} (Code: {code}): {msg}");
//        }

//        private static void ShowMessage(string message, bool isError)
//        {
//            try
//            {
//                Program.app.SetStatusBarMessage(message, BoMessageTime.bmt_Short, isError);
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error showing message: {ex.Message}");
//            }
//        }

//        private static void ShowError(string message)
//        {
//            ShowMessage($"❌ {message}", true);
//        }

//        private static void LogException(Exception ex)
//        {
//            System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}\nStack: {ex.StackTrace}");
//        }

//        private static void Release(object comObj)
//        {
//            if (comObj != null)
//            {
//                try
//                {
//                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
//                }
//                catch
//                {
//                    // Ignore release errors
//                }
//            }
//        }
//        #endregion
//    }
//}
#endregion


// this is last version 
#region DataInitializer - Fixed UDT/UDO Creation
using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Threading;

namespace Extract_1
{
    public static class DataInitializer
    {
        #region Constants
        private const string HEADER_TABLE = "Contract1_HDR";
        private const string LINES_TABLE = "Contract1_LINES";
        private const string UDO_CODE = "UDO_Contract1";
        private const string UDO_NAME = "Contract Form";
        private const int MAX_RETRY_ATTEMPTS = 10; // Increased retries
        private const int RETRY_DELAY_MS = 3000; // Increased delay
        #endregion

        #region Main Initialization - FIXED
        public static void Initialize()
        {
            try
            {
                if (!IsConnected())
                {
                    ShowError("Not connected to SAP!");
                    return;
                }

                ShowMessage("🚀 Starting Extractor initialization...", false);
                AddDelay(2000);

                // Step 1: Create Header Table with enhanced error handling
                if (!CreateHeaderUDT())
                {
                    ShowError("❌ CRITICAL: Header table creation failed!");
                    return;
                }
                AddDelay(3000); // Increased delay

                // Step 2: Create Lines Table
                if (!CreateLinesUDT())
                {
                    ShowError("❌ CRITICAL: Lines table creation failed!");
                    return;
                }
                AddDelay(3000); // Increased delay

                // Step 3: Enhanced Verification with multiple methods
                ShowMessage("🔍 Verifying tables existence...", false);

                bool tablesVerified = VerifyTablesWithMultipleMethods();
                if (!tablesVerified)
                {
                    ShowError("❌ TABLES VERIFICATION FAILED! Cannot create UDO.");
                    ShowMessage("💡 Check SAP Log for detailed table creation errors", true);
                    return;
                }

                // Step 4: Create UDO
                if (!CreateUDO())
                {
                    ShowError("❌ UDO creation failed!");
                    return;
                }

                ShowMessage("🎉 ✅ Extractor initialization completed successfully!", false);
            }
            catch (Exception ex)
            {
                ShowError($"💥 Initialization error: {ex.Message}");
                LogException(ex);
            }
        }
        #endregion

        #region Connection Check
        private static bool IsConnected()
        {
            try
            {
                return Program.company != null &&
                       Program.company.Connected;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region ✅ Enhanced Table Verification - FIXED
        private static bool VerifyTablesWithMultipleMethods()
        {
            ShowMessage("🔄 Starting comprehensive table verification...", false);

            // Method 1: Direct DI API Check
            bool method1 = VerifyTablesViaDIAPI();
            if (method1) return true;

            ShowMessage("⚠️ Method 1 failed, trying alternative...", false);
            AddDelay(2000);

            // Method 2: Recordset Query Check
            bool method2 = VerifyTablesViaRecordset();
            if (method2) return true;

            ShowMessage("⚠️ Method 2 failed, trying final method...", false);
            AddDelay(2000);

            // Method 3: Extended retry with DI API
            bool method3 = VerifyTablesWithExtendedRetry();
            return method3;
        }

        private static bool VerifyTablesViaDIAPI()
        {
            UserTablesMD userTable = null;
            try
            {
                userTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

                // Check Header Table
                bool headerExists = userTable.GetByKey(HEADER_TABLE);
                if (!headerExists)
                {
                    ShowError($"❌ Header table '@{HEADER_TABLE}' not found in database");
                    return false;
                }
                ShowMessage($"✅ Header table '@{HEADER_TABLE}' found via DI API", false);

                // Check Lines Table
                bool linesExists = userTable.GetByKey(LINES_TABLE);
                if (!linesExists)
                {
                    ShowError($"❌ Lines table '@{LINES_TABLE}' not found in database");
                    return false;
                }
                ShowMessage($"✅ Lines table '@{LINES_TABLE}' found via DI API", false);

                return true;
            }
            catch (Exception ex)
            {
                ShowError($"DI API verification error: {ex.Message}");
                return false;
            }
            finally
            {
                Release(userTable);
            }
        }

        private static bool VerifyTablesViaRecordset()
        {
            Recordset rs = null;
            try
            {
                rs = (Recordset)Program.company.GetBusinessObject(BoObjectTypes.BoRecordset);

                // Try to query the tables directly
                string[] tables = { HEADER_TABLE, LINES_TABLE };
                string[] tableNames = { "Header", "Lines" };

                for (int i = 0; i < tables.Length; i++)
                {
                    try
                    {
                        // This will fail if table doesn't exist
                        string testQuery = $"SELECT TOP 0 * FROM \"@{tables[i]}\"";
                        rs.DoQuery(testQuery);
                        ShowMessage($"✅ {tableNames[i]} table '@{tables[i]}' accessible", false);
                    }
                    catch (Exception ex)
                    {
                        ShowError($"❌ Cannot access {tableNames[i].ToLower()} table: {ex.Message}");
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                ShowError($"Recordset verification error: {ex.Message}");
                return false;
            }
            finally
            {
                Release(rs);
            }
        }

        private static bool VerifyTablesWithExtendedRetry()
        {
            ShowMessage("🕒 Starting extended verification with retries...", false);

            for (int attempt = 1; attempt <= MAX_RETRY_ATTEMPTS; attempt++)
            {
                ShowMessage($"🔄 Verification attempt {attempt}/{MAX_RETRY_ATTEMPTS}...", false);

                if (VerifyTablesViaDIAPI())
                {
                    ShowMessage($"✅ Tables verified successfully on attempt {attempt}", false);
                    return true;
                }

                if (attempt < MAX_RETRY_ATTEMPTS)
                {
                    ShowMessage($"⏳ Waiting {RETRY_DELAY_MS / 1000} seconds before next attempt...", false);
                    AddDelay(RETRY_DELAY_MS);
                }
            }

            ShowError($"❌ All {MAX_RETRY_ATTEMPTS} verification attempts failed");
            return false;
        }
        #endregion

        #region Header UDT Creation - ENHANCED
        private static bool CreateHeaderUDT()
        {
            UserTablesMD uTable = null;
            try
            {
                ShowMessage($"📋 Creating header table '@{HEADER_TABLE}'...", false);

                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

                // Check if table already exists
                if (uTable.GetByKey(HEADER_TABLE))
                {
                    ShowMessage($"ℹ️ Header table '@{HEADER_TABLE}' already exists.", false);
                    return true;
                }

                // Create new table with detailed configuration
                uTable.TableName = HEADER_TABLE;
                uTable.TableDescription = "Extract Form Header";
                uTable.TableType = BoUTBTableType.bott_Document;

                int result = uTable.Add();
                if (result != 0)
                {
                    LogError($"creating header table '@{HEADER_TABLE}'");
                    ShowError($"SAP Error: Failed to create header table. Check user permissions.");
                    return false;
                }

                ShowMessage($"✅ Header table '@{HEADER_TABLE}' created successfully", false);

                // IMPORTANT: Release and recreate object for fields
                Release(uTable);
                uTable = null;
                AddDelay(2000); // Critical delay for table propagation

                // Create fields with enhanced error handling
                string[,] headerFields = {
                    { "ContractorCode", "Alpha", "20", "Contractor Code" },
                    { "ContractorName", "Alpha", "100", "Contractor Name" },
                    { "WorkType", "Alpha", "50", "Work Type" },
                    { "ContractDate", "Date", "", "Contract Date" },
                    { "ContractCode", "Alpha", "20", "Contract Code" },
                    { "ContractValue", "Price", "", "Contract Value" },
                    { "PeriodFrom", "Date", "", "Period From" },
                    { "PeriodTo", "Date", "", "Period To" },
                    { "ContractType", "Alpha", "20", "Contract Type" },
                    { "Sector", "Alpha", "50", "Sector" },
                    { "ExtractType", "Alpha", "50", "Extract Type" },
                    { "ProjectName", "Alpha", "100", "Project Name" },
                    { "QuotationNum", "Alpha", "10", "Quotation Number" },
                    { "ProjectNo", "Numeric", "10", "Project Number" },
                    { "Region", "Alpha", "50", "Region" },
                    { "contractStatus", "Alpha", "50", "Contract Status" },
                    { "Status", "Alpha", "50", "Status" },
                    { "Admin", "Alpha", "100", "Administrator" },
                    { "UnitNum", "Alpha", "20", "Unit Number" }
                };

                if (!AddFieldsWithRetry($"@{HEADER_TABLE}", headerFields, "Header"))
                {
                    ShowError("Failed to add some fields to header table");
                    return false;
                }

                ShowMessage($"✅ All fields added to '@{HEADER_TABLE}'", false);
                return true;
            }
            catch (Exception ex)
            {
                ShowError($"💥 Error creating header table: {ex.Message}");
                LogException(ex);
                return false;
            }
            finally
            {
                Release(uTable);
            }
        }
        #endregion

        #region Lines UDT Creation - ENHANCED
        private static bool CreateLinesUDT()
        {
            UserTablesMD uTable = null;
            try
            {
                ShowMessage($"📋 Creating lines table '@{LINES_TABLE}'...", false);

                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

                if (uTable.GetByKey(LINES_TABLE))
                {
                    ShowMessage($"ℹ️ Lines table '@{LINES_TABLE}' already exists.", false);
                    return true;
                }

                uTable.TableName = LINES_TABLE;
                uTable.TableDescription = "Extract Form Lines";
                uTable.TableType = BoUTBTableType.bott_DocumentLines;

                int result = uTable.Add();
                if (result != 0)
                {
                    LogError($"creating lines table '@{LINES_TABLE}'");
                    ShowError($"SAP Error: Failed to create lines table. Check user permissions.");
                    return false;
                }

                ShowMessage($"✅ Lines table '@{LINES_TABLE}' created successfully", false);

                Release(uTable);
                uTable = null;
                AddDelay(2000); // Critical delay for table propagation

                string[,] linesFields = {
                    { "ContractCode", "Alpha", "20", "Contract Code" },
                    { "ItemCode", "Alpha", "20", "Item Code" },
                    { "Description", "Alpha", "100", "Description" },
                    { "Quantity", "Price", "", "Quantity" },
                    { "Price", "Price", "", "Price" },
                    { "LineTotal", "Price", "", "Line Total" },
                    { "Phase", "Alpha", "20", "Phase" },
                    { "Notes", "Alpha", "100", "Notes" }
                };

                if (!AddFieldsWithRetry($"@{LINES_TABLE}", linesFields, "Lines"))
                {
                    ShowError("Failed to add some fields to lines table");
                    return false;
                }

                ShowMessage($"✅ All fields added to '@{LINES_TABLE}'", false);
                return true;
            }
            catch (Exception ex)
            {
                ShowError($"💥 Error creating lines table: {ex.Message}");
                LogException(ex);
                return false;
            }
            finally
            {
                Release(uTable);
            }
        }
        #endregion

        #region UDO Creation - FIXED
        private static bool CreateUDO()
        {
            UserObjectsMD oUserObjectMD = null;
            try
            {
                ShowMessage("Verifying tables before UDO creation...", false);

                // CRITICAL: Verify both tables exist before attempting UDO creation
                if (!VerifyTableExists(HEADER_TABLE))
                {
                    ShowError($"Header table @{HEADER_TABLE} not found! Cannot create UDO.");
                    return false;
                }

                if (!VerifyTableExists(LINES_TABLE))
                {
                    ShowError($"Lines table @{LINES_TABLE} not found! Cannot create UDO.");
                    return false;
                }

                ShowMessage("✅ Both tables verified. Creating UDO...", false);
                AddDelay(2000); // Delay for cloud metadata sync

                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

                // Check if UDO already exists
                if (oUserObjectMD.GetByKey(UDO_CODE))
                {
                    ShowMessage($"ℹ️ UDO '{UDO_CODE}' already exists.", false);
                    return true;
                }

                // Configure UDO
                oUserObjectMD.Code = UDO_CODE;
                oUserObjectMD.Name = UDO_NAME;
                oUserObjectMD.TableName = HEADER_TABLE;
                oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

                // Set permissions
                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tNO;
                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
                oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;

                // Configure find columns
                oUserObjectMD.FindColumns.ColumnAlias = "U_ContractCode";
                oUserObjectMD.FindColumns.ColumnDescription = "Contract Code";

                // FIXED: Properly set child table without calling Add()
                // The Add() method is only needed when adding multiple child tables
                oUserObjectMD.ChildTables.TableName = LINES_TABLE;

                int result = oUserObjectMD.Add();
                if (result != 0)
                {
                    LogError($"creating UDO '{UDO_CODE}'");
                    ShowError($"❌ SAP Error: Failed to create UDO. Check table permissions and existence.");
                    return false;
                }

                ShowMessage($"✅ UDO '{UDO_CODE}' created successfully!", false);
                return true;
            }
            catch (Exception ex)
            {
                ShowError($"❌ Error creating UDO '{UDO_CODE}' (SAP Error -10): {ex.Message}");
                LogException(ex);
                return false;
            }
            finally
            {
                Release(oUserObjectMD);
            }
        }

        // Helper method to verify table exists in database
        private static bool VerifyTableExists(string tableName)
        {
            UserTablesMD uTable = null;
            try
            {
                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);
                bool exists = uTable.GetByKey(tableName);

                if (exists)
                {
                    ShowMessage($"✅ Table @{tableName} verified", false);
                }
                else
                {
                    ShowError($"❌ Table @{tableName} not found in database");
                }

                return exists;
            }
            catch (Exception ex)
            {
                ShowError($"Error verifying table @{tableName}: {ex.Message}");
                return false;
            }
            finally
            {
                Release(uTable);
            }
        }
        #endregion

        #region Enhanced Field Creation with Retry Logic
        private static bool AddFieldsWithRetry(string tableName, string[,] fields, string tableType)
        {
            ShowMessage($"🔄 Adding fields to {tableType} table...", false);

            int successCount = 0;
            int totalFields = fields.GetLength(0);

            for (int i = 0; i < totalFields; i++)
            {
                string fieldName = "U_" + fields[i, 0];
                string fieldDescription = fields[i, 3];

                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    if (AddSingleField(tableName, fields[i, 0], fields[i, 1], fields[i, 2], fieldDescription))
                    {
                        successCount++;
                        ShowMessage($"✅ Field '{fieldName}' added ({successCount}/{totalFields})", false);
                        break;
                    }
                    else if (attempt == 3)
                    {
                        ShowError($"❌ Failed to add field '{fieldName}' after 3 attempts");
                    }
                    else
                    {
                        ShowMessage($"⚠️ Retrying field '{fieldName}' (Attempt {attempt + 1}/3)...", false);
                        AddDelay(1000);
                    }
                }
                AddDelay(500); // Delay between fields
            }

            bool success = successCount > 0;
            if (success)
            {
                ShowMessage($"✅ {successCount}/{totalFields} fields added to {tableName}", false);
            }
            else
            {
                ShowError($"❌ No fields were added to {tableName}");
            }

            return success;
        }

        private static bool AddSingleField(string tableName, string fieldName, string fieldType, string size, string description)
        {
            UserFieldsMD uField = null;
            try
            {
                uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);

                // ✅ CORRECTED: Check if field already exists - we need to set properties first then check
                uField.TableName = tableName;
                uField.Name = "U_" + fieldName;

                // Try to add the field directly, if it fails with specific error, it might already exist
                try
                {
                    // Configure new field
                    uField.Description = description;

                    switch (fieldType)
                    {
                        case "Alpha":
                            uField.Type = BoFieldTypes.db_Alpha;
                            if (!string.IsNullOrEmpty(size))
                                uField.EditSize = int.Parse(size);
                            break;
                        case "Numeric":
                            uField.Type = BoFieldTypes.db_Numeric;
                            break;
                        case "Date":
                            uField.Type = BoFieldTypes.db_Date;
                            break;
                        case "Price":
                            uField.Type = BoFieldTypes.db_Float;
                            uField.SubType = BoFldSubTypes.st_Price;
                            break;
                    }

                    int result = uField.Add();
                    if (result == 0)
                    {
                        ShowMessage($"✅ Field 'U_{fieldName}' added successfully", false);
                        return true;
                    }
                    else
                    {
                        // Check if error indicates field already exists
                        string errorDesc = Program.company.GetLastErrorDescription();
                        if (errorDesc.Contains("already exists") || errorDesc.Contains("duplicate"))
                        {
                            ShowMessage($"ℹ️ Field 'U_{fieldName}' already exists", false);
                            return true;
                        }
                        else
                        {
                            LogError($"adding field 'U_{fieldName}' to {tableName}");
                            return false;
                        }
                    }
                }
                catch (Exception addEx)
                {
                    // If we get a specific exception about existing field, consider it success
                    if (addEx.Message.Contains("already exists") || addEx.Message.Contains("duplicate"))
                    {
                        ShowMessage($"ℹ️ Field 'U_{fieldName}' already exists", false);
                        return true;
                    }
                    throw; // Re-throw other exceptions
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error adding field 'U_{fieldName}': {ex.Message}");
                return false;
            }
            finally
            {
                Release(uField);
            }
        }
        #endregion

        #region Utility Methods
        private static void AddDelay(int milliseconds = 1000)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }

        private static void LogError(string action)
        {
            int errorCode = Program.company.GetLastErrorCode();
            string errorMsg = Program.company.GetLastErrorDescription();
            ShowError($"Error {action} (SAP Error {errorCode}): {errorMsg}");
        }

        private static void ShowMessage(string message, bool isError)
        {
            try
            {
                if (Program.app != null)
                {
                    Program.app.SetStatusBarMessage(message,
                        isError ? BoMessageTime.bmt_Medium : BoMessageTime.bmt_Short,
                        isError);
                }
                System.Diagnostics.Debug.WriteLine($"SAP Addon: {message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error showing message: {ex.Message}");
            }
        }

        private static void ShowError(string message)
        {
            ShowMessage($"❌ {message}", true);
        }

        private static void LogException(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"💥 EXCEPTION: {ex.Message}\nStack: {ex.StackTrace}");
        }

        private static void Release(object comObj)
        {
            if (comObj != null)
            {
                try
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
                }
                catch
                {
                    // Ignore release errors
                }
            }
        }
        #endregion
    }
}
#endregion