#region All 1
//using SAPbobsCOM;
//using SAPbouiCOM;
//using System.Diagnostics;

//namespace Extract_1
//{
//    public static class most5lscs
//    {
//        private const string HEADER_TABLE = "EXTRACTOR_HDR";
//        private const string LINES_TABLE = "EXTRACTOR_LINES";
//        private const string UDO_CODE = "UDO_EXTRACTOR";
//        private const string UDO_NAME = "Extract Form";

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
//                if (!CreateLinesUDT()) return;
//                if (!CreateUDO()) return;

//                ShowMessage("✅ Extractor initialization completed successfully!", false);
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"Initialization error: {ex.Message}");
//                LogException(ex);
//            }
//        }

//        // ---------------- Connection Check ----------------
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

//                if (uTable.Add() != 0)
//                {
//                    LogError($"creating table @{HEADER_TABLE}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{HEADER_TABLE} created.", false);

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
//                    { "QuotationNum", "Numeric", "10" },
//                    { "ProjectNo", "Numeric", "10" },
//                    { "Region", "Alpha", "50" },
//                    { "UnitNum", "Alpha", "20" },
//                    { "ExtractDiscount", "Price", "" },
//                    { "Pure", "Price", "" },
//                    { "WorkInsuresDiscount", "Price", "" },
//                    { "Insures", "Price", "" },
//                    { "DepositDiscount", "Price", "" },
//                    { "Others", "Price", "" },
//                    { "Taxes", "Price", "" },
//                    { "DetcationPrevuosDeposit", "Price", "" },
//                    { "TotalSettlement", "Price", "" },
//                    { "PurePaymentCertficate", "Price", "" },
//                    { "TotalPurePaymentCertficate", "Price", "" },
//                    { "ExtractDiscPers", "Price", "" },
//                    { "PurePers", "Price", "" },
//                    { "WorkInsDiscPers", "Price", "" },
//                    { "InsuresPersent", "Price", "" },
//                    { "DepositDiscPers", "Price", "" },
//                    { "TaxesPers", "Price", "" },
//                    { "PrevDepositPers", "Price", "" },
//                    { "Totalextractvalue", "Price", "" }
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
//                    { "ProgressPersent", "Percent", "" },
//                    { "PrevousQty", "Qty", "" },
//                    { "PresentQty", "Qty", "" },
//                    { "RemainingQty", "Qty", "" },
//                    { "totalQty", "Qty", "" },
//                    { "Phase", "Alpha", "20" },
//                    { "Note", "Alpha", "100" }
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

//                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tYES;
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
//                        case "Percent":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Percentage;
//                            break;
//                        case "Qty":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Quantity;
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

//        // ---------------- Utility Methods ----------------
//        private static void LogError(string action)
//        {
//            Program.company.GetLastError(out int code, out string msg);
//            ShowError($"Error {action} (Code: {code}): {msg}");
//        }

//        private static void ShowMessage(string message, bool isError)
//        {
//            Program.app.SetStatusBarMessage(message, BoMessageTime.bmt_Short, isError);
//        }

//        private static void ShowError(string message)
//        {
//            ShowMessage($"❌ {message}", true);
//        }

//        private static void LogException(System.Exception ex)
//        {
//            Debug.WriteLine($"Exception: {ex}");
//        }

//        private static void Release(object comObj)
//        {
//            if (comObj != null)
//                System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
//        }
//    }
//}

#endregion



#region All
//using SAPbobsCOM;
//using SAPbouiCOM;
//using System.Diagnostics;

//namespace Extract_1
//{
//    public static class most5lscs
//    {
//        private const string HEADER_TABLE = "EXTRACTOR_HDR";
//        private const string LINES_TABLE = "EXTRACTOR_LINES";
//        private const string UDO_CODE = "UDO_EXTRACTOR";
//        private const string UDO_NAME = "Extract Form";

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

//                // ⬇️ تأخير بين العمليات
//                if (!CreateHeaderUDT()) return;
//                AddDelay();

//                if (!CreateLinesUDT()) return;
//                AddDelay();

//                if (!CreateUDO()) return;

//                ShowMessage("✅ Extractor initialization completed successfully!", false);
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"Initialization error: {ex.Message}");
//                LogException(ex);
//            }
//        }

//        private static void AddDelay()
//        {
//            System.Threading.Thread.Sleep(500);
//        }

//        // ---------------- Connection Check ----------------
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
//                    ShowError($"Table creation failed with code: {result}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{HEADER_TABLE} created.", false);

//                // ✅ أسماء مختصرة ضمن 20 حرف
//                string[,] fields = {
//                    { "ContrCode", "Alpha", "20" },           // ContractorCode
//                    { "ContrName", "Alpha", "100" },          // ContractorName
//                    { "WorkType", "Alpha", "50" },
//                    { "ContrDate", "Date", "" },              // ContractDate
//                    { "ContrNo", "Alpha", "20" },             // ContractCode
//                    { "ContrValue", "Price", "" },            // ContractValue
//                    { "PerFrom", "Date", "" },                // PeriodFrom
//                    { "PerTo", "Date", "" },                  // PeriodTo
//                    { "ContrType", "Alpha", "20" },           // ContractType
//                    { "Sector", "Alpha", "50" },
//                    { "ExtType", "Alpha", "50" },             // ExtractType
//                    { "ProjName", "Alpha", "100" },           // ProjectName
//                    { "QuoteNum", "Numeric", "10" },          // QuotationNum
//                    { "ProjNo", "Numeric", "10" },            // ProjectNo
//                    { "Region", "Alpha", "50" },
//                    { "UnitNo", "Alpha", "20" },              // UnitNum
//                    { "ExtDisc", "Price", "" },               // ExtractDiscount
//                    { "Pure", "Price", "" },
//                    { "WorkInsDisc", "Price", "" },           // WorkInsuresDiscount
//                    { "Insures", "Price", "" },
//                    { "DepositDisc", "Price", "" },           // DepositDiscount
//                    { "Others", "Price", "" },
//                    { "Taxes", "Price", "" },
//                    { "PrevDep", "Price", "" },               // DetcationPrevuosDeposit
//                    { "TotalSet", "Price", "" },              // TotalSettlement
//                    { "PurePay", "Price", "" },               // PurePaymentCertficate
//                    { "TotalPure", "Price", "" },             // TotalPurePaymentCertficate
//                    { "ExtDiscP", "Price", "" },              // ExtractDiscPers
//                    { "PurePer", "Price", "" },               // PurePers
//                    { "WorkDiscP", "Price", "" },             // WorkInsDiscPers
//                    { "InsurePer", "Price", "" },             // InsuresPersent
//                    { "DepDiscP", "Price", "" },              // DepositDiscPers
//                    { "TaxPer", "Price", "" },                // TaxesPers
//                    { "PrevDepP", "Price", "" },              // PrevDepositPers
//                    { "TotalExt", "Price", "" }               // Totalextractvalue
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
//                    ShowError($"Table creation failed with code: {result}");
//                    return false;
//                }

//                ShowMessage($"✅ Table @{LINES_TABLE} created.", false);

//                string[,] fields = {
//                    { "ContrCode", "Alpha", "20" },           // ContractCode
//                    { "ItemCode", "Alpha", "20" },
//                    { "Desc", "Alpha", "100" },               // Description
//                    { "Qty", "Price", "" },                   // Quantity
//                    { "Price", "Price", "" },
//                    { "LineTotal", "Price", "" },
//                    { "Progress", "Percent", "" },            // ProgressPersent
//                    { "PrevQty", "Qty", "" },                 // PrevousQty
//                    { "PresQty", "Qty", "" },                 // PresentQty
//                    { "RemQty", "Qty", "" },                  // RemainingQty
//                    { "TotalQty", "Qty", "" },                // totalQty
//                    { "Phase", "Alpha", "20" },
//                    { "Note", "Alpha", "100" }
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
//                AddDelay();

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

//                // ⬇️ إعدادات مبسطة
//                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tNO;
//                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
//                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
//                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
//                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
//                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
//                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
//                oUserObjectMD.ManageSeries = BoYesNoEnum.tNO;

//                // ⬇️ Child table فقط
//                oUserObjectMD.ChildTables.TableName = LINES_TABLE;

//                int result = oUserObjectMD.Add();

//                if (result != 0)
//                {
//                    LogError($"creating UDO {UDO_CODE}");
//                    ShowError($"UDO creation failed with code: {result}");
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
//                        case "Percent":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Percentage;
//                            break;
//                        case "Qty":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Quantity;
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


//        // ---------------- Utility Methods ----------------
//        private static void LogError(string action)
//        {
//            Program.company.GetLastError(out int code, out string msg);
//            ShowError($"Error {action} (Code: {code}): {msg}");
//        }

//        private static void ShowMessage(string message, bool isError)
//        {
//            Program.app.SetStatusBarMessage(message, BoMessageTime.bmt_Short, isError);
//        }

//        private static void ShowError(string message)
//        {
//            ShowMessage($"❌ {message}", true);
//        }

//        private static void LogException(System.Exception ex)
//        {
//            Debug.WriteLine($"Exception: {ex}");
//        }

//        private static void Release(object comObj)
//        {
//            if (comObj != null)
//                System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
//        }
//    }
//}

#endregion

#region Last 
using SAPbobsCOM;
using SAPbouiCOM;
using System.Diagnostics;

namespace Extract_1
{
    public static class most5lscs
    {
        private const string HEADER_TABLE = "EXTRACTOR_HDR";
        private const string LINES_TABLE = "EXTRACTOR_LINES";
        private const string UDO_CODE = "UDO_EXTRACTOR";
        private const string UDO_NAME = "Extract Form";

        public static void Initialize()
        {
            try
            {
                if (!IsConnected())
                {
                    ShowError("Not connected to SAP!");
                    return;
                }

                ShowMessage("Starting Extractor initialization...", false);

                if (!CreateHeaderUDT()) return;
                AddDelay(1000); // Increased delay

                if (!CreateLinesUDT()) return;
                AddDelay(1000);

                if (!CreateUDO()) return;

                ShowMessage("✅ Extractor initialization completed successfully!", false);
            }
            catch (System.Exception ex)
            {
                ShowError($"Initialization error: {ex.Message}");
                LogException(ex);
            }
        }

        private static void AddDelay(int milliseconds = 500)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }

        private static bool IsConnected()
        {
            return Program.company != null && Program.company.Connected;
        }

        // ---------------- Header UDT ----------------
        private static bool CreateHeaderUDT()
        {
            UserTablesMD uTable = null;
            try
            {
                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

                if (uTable.GetByKey(HEADER_TABLE))
                {
                    ShowMessage($"Table @{HEADER_TABLE} already exists.", false);
                    return true;
                }

                uTable.TableName = HEADER_TABLE;
                uTable.TableDescription = "Extract Form Header";
                uTable.TableType = BoUTBTableType.bott_Document;

                int result = uTable.Add();
                if (result != 0)
                {
                    LogError($"creating table @{HEADER_TABLE}");
                    return false;
                }

                ShowMessage($"✅ Table @{HEADER_TABLE} created.", false);

                // Release table object before adding fields
                Release(uTable);
                uTable = null;
                AddDelay(500);

                string[,] fields = {
                    { "ContrCode", "Alpha", "20" },
                    { "ContrName", "Alpha", "100" },
                    { "WorkType", "Alpha", "50" },
                    { "ContrDate", "Date", "" },
                    { "ContrNo", "Alpha", "20" },
                    { "ContrValue", "Price", "" },
                    { "PerFrom", "Date", "" },
                    { "PerTo", "Date", "" },
                    { "ContrType", "Alpha", "20" },
                    { "Sector", "Alpha", "50" },
                    { "ExtType", "Alpha", "50" },
                    { "ProjName", "Alpha", "100" },
                    { "QuoteNum", "Numeric", "10" },
                    { "ProjNo", "Numeric", "10" },
                    { "Region", "Alpha", "50" },
                    { "UnitNo", "Alpha", "20" },
                    { "ExtDisc", "Price", "" },
                    { "Pure", "Price", "" },
                    { "WorkInsDisc", "Price", "" },
                    { "Insures", "Price", "" },
                    { "DepositDisc", "Price", "" },
                    { "Others", "Price", "" },
                    { "Taxes", "Price", "" },
                    { "PrevDep", "Price", "" },
                    { "TotalSet", "Price", "" },
                    { "PurePay", "Price", "" },
                    { "TotalPure", "Price", "" },
                    { "ExtDiscP", "Price", "" },
                    { "PurePer", "Price", "" },
                    { "WorkDiscP", "Price", "" },
                    { "InsurePer", "Price", "" },
                    { "DepDiscP", "Price", "" },
                    { "TaxPer", "Price", "" },
                    { "PrevDepP", "Price", "" },
                    { "TotalExt", "Price", "" }
                };

                return AddFields($"@{HEADER_TABLE}", fields);
            }
            finally
            {
                Release(uTable);
            }
        }

        // ---------------- Lines UDT ----------------
        private static bool CreateLinesUDT()
        {
            UserTablesMD uTable = null;
            try
            {
                uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

                if (uTable.GetByKey(LINES_TABLE))
                {
                    ShowMessage($"Table @{LINES_TABLE} already exists.", false);
                    return true;
                }

                uTable.TableName = LINES_TABLE;
                uTable.TableDescription = "Extract Form Lines";
                uTable.TableType = BoUTBTableType.bott_DocumentLines;

                int result = uTable.Add();
                if (result != 0)
                {
                    LogError($"creating table @{LINES_TABLE}");
                    return false;
                }

                ShowMessage($"✅ Table @{LINES_TABLE} created.", false);

                // Release table object before adding fields
                Release(uTable);
                uTable = null;
                AddDelay(500);

                string[,] fields = {
                    { "ContrCode", "Alpha", "20" },
                    { "ItemCode", "Alpha", "20" },
                    { "Desc", "Alpha", "100" },
                    { "Qty", "Price", "" },
                    { "Price", "Price", "" },
                    { "LineTotal", "Price", "" },
                    { "Progress", "Percent", "" },
                    { "PrevQty", "Qty", "" },
                    { "PresQty", "Qty", "" },
                    { "RemQty", "Qty", "" },
                    { "TotalQty", "Qty", "" },
                    { "Phase", "Alpha", "20" },
                    { "Note", "Alpha", "100" }
                };

                return AddFields($"@{LINES_TABLE}", fields);
            }
            finally
            {
                Release(uTable);
            }
        }

        // ---------------- Create UDO ----------------
        //private static bool CreateUDO()
        //{
        //    UserObjectsMD oUserObjectMD = null;
        //    try
        //    {
        //        AddDelay(1000);

        //        oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

        //        if (oUserObjectMD.GetByKey(UDO_CODE))
        //        {
        //            ShowMessage($"UDO {UDO_CODE} already exists.", false);
        //            return true;
        //        }

        //        oUserObjectMD.Code = UDO_CODE;
        //        oUserObjectMD.Name = UDO_NAME;
        //        oUserObjectMD.TableName = HEADER_TABLE;
        //        oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

        //        oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tNO;
        //        oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
        //        oUserObjectMD.CanClose = BoYesNoEnum.tYES;
        //        oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
        //        oUserObjectMD.CanFind = BoYesNoEnum.tYES;
        //        oUserObjectMD.CanLog = BoYesNoEnum.tNO;
        //        oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
        //        oUserObjectMD.ManageSeries = BoYesNoEnum.tNO;

        //        oUserObjectMD.ChildTables.TableName = LINES_TABLE;
        //        oUserObjectMD.ChildTables.Add();

        //        int result = oUserObjectMD.Add();

        //        if (result != 0)
        //        {
        //            LogError($"creating UDO {UDO_CODE}");
        //            return false;
        //        }

        //        ShowMessage($"✅ UDO {UDO_CODE} created successfully!", false);
        //        return true;
        //    }
        //    catch (System.Exception ex)
        //    {
        //        ShowError($"UDO creation error: {ex.Message}");
        //        LogException(ex);
        //        return false;
        //    }
        //    finally
        //    {
        //        Release(oUserObjectMD);
        //    }
        //}
        private static bool CreateUDO()
        {
            UserObjectsMD oUserObjectMD = null;
            try
            {
                // Wait longer to ensure tables are committed
                AddDelay(3000);
                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);
                // Verify both tables exist in database
                if (oUserObjectMD.GetByKey(UDO_CODE))
                {
                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
                    return true;
                }

                oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

                if (oUserObjectMD.GetByKey(UDO_CODE))
                {
                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
                    return true;
                }

                oUserObjectMD.Code = UDO_CODE;
                oUserObjectMD.Name = UDO_NAME;
                oUserObjectMD.TableName = HEADER_TABLE;
                oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tNO;
                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
                oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;

                // Add child table
                oUserObjectMD.ChildTables.TableName = LINES_TABLE;

                int result = oUserObjectMD.Add();

                if (result != 0)
                {
                    LogError($"creating UDO {UDO_CODE}");
                    return false;
                }

                ShowMessage($"✅ UDO {UDO_CODE} created successfully!", false);
                return true;
            }
            catch (System.Exception ex)
            {
                ShowError($"UDO creation error: {ex.Message}");
                LogException(ex);
                return false;
            }
            finally
            {
                Release(oUserObjectMD);
            }
        }

        // Add this verification method


        // ---------------- Add Fields Helper ----------------
        private static bool AddFields(string tableName, string[,] fields)
        {
            for (int i = 0; i < fields.GetLength(0); i++)
            {
                UserFieldsMD uField = null;
                try
                {
                    // Small delay before each field
                    if (i > 0) AddDelay(100);

                    // Check if field already exists
                    if (FieldExists(tableName, fields[i, 0]))
                    {
                        ShowMessage($"Field U_{fields[i, 0]} already exists in {tableName}", false);
                        continue;
                    }

                    uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);
                    uField.TableName = tableName;
                    uField.Name = fields[i, 0];
                    uField.Description = fields[i, 0];

                    switch (fields[i, 1])
                    {
                        case "Alpha":
                            uField.Type = BoFieldTypes.db_Alpha;
                            uField.EditSize = int.Parse(fields[i, 2]);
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
                        case "Percent":
                            uField.Type = BoFieldTypes.db_Float;
                            uField.SubType = BoFldSubTypes.st_Percentage;
                            break;
                        case "Qty":
                            uField.Type = BoFieldTypes.db_Float;
                            uField.SubType = BoFldSubTypes.st_Quantity;
                            break;
                    }

                    int result = uField.Add();
                    if (result != 0)
                    {
                        Program.company.GetLastError(out int errCode, out string errMsg);
                        // Check if error is "already exists"
                        if (errMsg.Contains("already exists") || errMsg.Contains("duplicate"))
                        {
                            ShowMessage($"Field U_{fields[i, 0]} already exists (ignored)", false);
                            continue;
                        }
                        else
                        {
                            LogError($"adding UDF {fields[i, 0]} to {tableName}");
                            return false;
                        }
                    }

                    // Immediately release after successful add
                    Release(uField);
                    uField = null;
                }
                catch (System.Exception ex)
                {
                    ShowError($"Error adding field {fields[i, 0]}: {ex.Message}");
                    LogException(ex);
                    return false;
                }
                finally
                {
                    // Ensure release even if exception occurred
                    if (uField != null)
                    {
                        Release(uField);
                    }
                }
            }
            return true;
        }

        // Check if field exists in table
        private static bool FieldExists(string tableName, string fieldName)
        {
            Recordset rs = null;
            try
            {
                rs = (Recordset)Program.company.GetBusinessObject(BoObjectTypes.BoRecordset);
                string query = $"SELECT COUNT(*) FROM CUFD WHERE \"TableID\" = '{tableName}' AND \"AliasID\" = '{fieldName}'";
                rs.DoQuery(query);

                if (!rs.EoF)
                {
                    int count = System.Convert.ToInt32(rs.Fields.Item(0).Value);
                    return count > 0;
                }
                return false;
            }
            catch
            {
                return false;
            }
            finally
            {
                Release(rs);
            }
        }

        // ---------------- Utility Methods ----------------
        private static void LogError(string action)
        {
            Program.company.GetLastError(out int code, out string msg);
            ShowError($"Error {action} (Code: {code}): {msg}");
        }

        private static void ShowMessage(string message, bool isError)
        {
            Program.app.SetStatusBarMessage(message, BoMessageTime.bmt_Short, isError);
        }

        private static void ShowError(string message)
        {
            ShowMessage($"❌ {message}", true);
        }

        private static void LogException(System.Exception ex)
        {
            Debug.WriteLine($"Exception: {ex}");
        }

        private static void Release(object comObj)
        {
            if (comObj != null)
            {
                try
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
                }
                catch { }
            }
        }
    }
}

#endregion

#region Last 2
//using SAPbobsCOM;
//using SAPbouiCOM;
//using System.Diagnostics;

//namespace Extract_1
//{
//    public static class most5lscs
//    {
//        private const string HEADER_TABLE = "EXTRACTOR_HDR";
//        private const string LINES_TABLE = "EXTRACTOR_LINES";
//        private const string UDO_CODE = "UDO_EXTRACTOR";
//        private const string UDO_NAME = "Extract Form";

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

//                // ✅ Create Header Table
//                if (!CreateHeaderUDT()) return;

//                // ✅ Wait and verify Header Table is committed
//                if (!WaitForTableCommit(HEADER_TABLE, 5))
//                {
//                    ShowError($"Table @{HEADER_TABLE} not committed to database");
//                    return;
//                }

//                // ✅ Create Lines Table
//                if (!CreateLinesUDT()) return;

//                // ✅ Wait and verify Lines Table is committed
//                if (!WaitForTableCommit(LINES_TABLE, 5))
//                {
//                    ShowError($"Table @{LINES_TABLE} not committed to database");
//                    return;
//                }

//                // ✅ Create UDO
//                if (!CreateUDO()) return;

//                ShowMessage("✅ Extractor initialization completed successfully!", false);
//            }
//            catch (System.Exception ex)
//            {
//                ShowError($"Initialization error: {ex.Message}");
//                LogException(ex);
//            }
//        }

//        /// <summary>
//        /// Wait for table to be committed to SQL Server database
//        /// This solves race condition issues on servers
//        /// </summary>
//        private static bool WaitForTableCommit(string tableName, int maxAttempts = 10)
//        {
//            Recordset rs = null;

//            for (int attempt = 1; attempt <= maxAttempts; attempt++)
//            {
//                try
//                {
//                    rs = (Recordset)Program.company.GetBusinessObject(BoObjectTypes.BoRecordset);

//                    // Check if table exists in CUFD (User Field Definitions)
//                    string sql = $@"SELECT COUNT(*) AS Cnt FROM CUFD WHERE TableID = '@{tableName}'";
//                    rs.DoQuery(sql);

//                    if (!rs.EoF)
//                    {
//                        int count = System.Convert.ToInt32(rs.Fields.Item("Cnt").Value);
//                        if (count > 0)
//                        {
//                            LogMessage($"✅ Table @{tableName} verified in database (attempt {attempt})");
//                            return true;
//                        }
//                    }

//                    LogMessage($"⏳ Waiting for table @{tableName} to commit (attempt {attempt}/{maxAttempts})...");
//                    System.Threading.Thread.Sleep(500);
//                }
//                catch (System.Exception ex)
//                {
//                    LogMessage($"⚠️ Error checking table @{tableName}: {ex.Message}");
//                }
//                finally
//                {
//                    if (rs != null)
//                    {
//                        System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
//                        rs = null;
//                    }
//                }
//            }

//            return false;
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

//                string[,] fields = {
//                    { "ContrCode", "Alpha", "20" },
//                    { "ContrName", "Alpha", "100" },
//                    { "WorkType", "Alpha", "50" },
//                    { "ContrDate", "Date", "" },
//                    { "ContrNo", "Alpha", "20" },
//                    { "ContrValue", "Price", "" },
//                    { "PerFrom", "Date", "" },
//                    { "PerTo", "Date", "" },
//                    { "ContrType", "Alpha", "20" },
//                    { "Sector", "Alpha", "50" },
//                    { "ExtType", "Alpha", "50" },
//                    { "ProjName", "Alpha", "100" },
//                    { "QuoteNum", "Numeric", "10" },
//                    { "ProjNo", "Numeric", "10" },
//                    { "Region", "Alpha", "50" },
//                    { "UnitNo", "Alpha", "20" },
//                    { "ExtDisc", "Price", "" },
//                    { "Pure", "Price", "" },
//                    { "WorkInsDisc", "Price", "" },
//                    { "Insures", "Price", "" },
//                    { "DepositDisc", "Price", "" },
//                    { "Others", "Price", "" },
//                    { "Taxes", "Price", "" },
//                    { "PrevDep", "Price", "" },
//                    { "TotalSet", "Price", "" },
//                    { "PurePay", "Price", "" },
//                    { "TotalPure", "Price", "" },
//                    { "ExtDiscP", "Price", "" },
//                    { "PurePer", "Price", "" },
//                    { "WorkDiscP", "Price", "" },
//                    { "InsurePer", "Price", "" },
//                    { "DepDiscP", "Price", "" },
//                    { "TaxPer", "Price", "" },
//                    { "PrevDepP", "Price", "" },
//                    { "TotalExt", "Price", "" }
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

//                string[,] fields = {
//                    { "ContrCode", "Alpha", "20" },
//                    { "ItemCode", "Alpha", "20" },
//                    { "Desc", "Alpha", "100" },
//                    { "Qty", "Price", "" },
//                    { "Price", "Price", "" },
//                    { "LineTotal", "Price", "" },
//                    { "Progress", "Percent", "" },
//                    { "PrevQty", "Qty", "" },
//                    { "PresQty", "Qty", "" },
//                    { "RemQty", "Qty", "" },
//                    { "TotalQty", "Qty", "" },
//                    { "Phase", "Alpha", "20" },
//                    { "Note", "Alpha", "100" }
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

//                // Check if UDO already exists
//                if (oUserObjectMD.GetByKey(UDO_CODE))
//                {
//                    ShowMessage($"UDO {UDO_CODE} already exists.", false);
//                    return true;
//                }

//                // Configure UDO properties
//                oUserObjectMD.Code = UDO_CODE;
//                oUserObjectMD.Name = UDO_NAME;
//                oUserObjectMD.TableName = HEADER_TABLE;
//                oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

//                // Set capabilities - Match DataInitializer EXACTLY
//                oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tYES;
//                oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
//                oUserObjectMD.CanClose = BoYesNoEnum.tYES;
//                oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
//                oUserObjectMD.CanFind = BoYesNoEnum.tYES;
//                oUserObjectMD.CanLog = BoYesNoEnum.tNO;
//                oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
//                oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;

//                // Configure find columns
//                oUserObjectMD.FindColumns.ColumnAlias = "U_ContrCode";
//                oUserObjectMD.FindColumns.ColumnDescription = "Contract Code";

//                // Add child table - WITHOUT @ prefix
//                oUserObjectMD.ChildTables.TableName = LINES_TABLE;
//                oUserObjectMD.ChildTables.Add();

//                // Attempt to create UDO
//                int result = oUserObjectMD.Add();

//                if (result != 0)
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
//                        case "Percent":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Percentage;
//                            break;
//                        case "Qty":
//                            uField.Type = BoFieldTypes.db_Float;
//                            uField.SubType = BoFldSubTypes.st_Quantity;
//                            break;
//                    }

//                    int result = uField.Add();
//                    if (result != 0)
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

//        // ---------------- Utility Methods ----------------
//        private static void LogError(string action)
//        {
//            Program.company.GetLastError(out int code, out string msg);
//            ShowError($"Error {action} (Code: {code}): {msg}");
//            LogMessage($"ERROR: {action} - Code: {code}, Message: {msg}");
//        }

//        private static void ShowMessage(string message, bool isError)
//        {
//            Program.app.SetStatusBarMessage(message, BoMessageTime.bmt_Short, isError);
//        }

//        private static void ShowError(string message)
//        {
//            ShowMessage($"❌ {message}", true);
//        }

//        private static void LogMessage(string message)
//        {
//            Debug.WriteLine($"[{System.DateTime.Now:HH:mm:ss}] {message}");
//        }

//        private static void LogException(System.Exception ex)
//        {
//            Debug.WriteLine($"Exception: {ex}");
//        }

//        private static void Release(object comObj)
//        {
//            if (comObj != null)
//            {
//                try
//                {
//                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
//                }
//                catch { }
//            }
//        }
//    }
//}

#endregion

