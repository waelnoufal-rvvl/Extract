using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extract_1
{
    class most5lscst
    {
        public static void Initialize()
        {
            CreateHeaderUDT();
            CreateLinesUDT();
            CreateUDO();
        }
        private static void CreateHeaderUDT()
        {
            var uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

            if (uTable.GetByKey("EXTRACTORS_HDR"))
            {
                Program.app.SetStatusBarMessage("Table @EXTRACT1_HDR already exists.", BoMessageTime.bmt_Short, false);
                Release(uTable);
                return;
            }

            uTable.TableName = "EXTRACTORS_HDR";
            uTable.TableDescription = "Extract Form Header";
            uTable.TableType = BoUTBTableType.bott_Document;   // ✅ مهم: Document عشان يبقى هيدر

            if (uTable.Add() != 0)
                LogError("creating table @EXTRACT1_HDR");

            Release(uTable);

            string[,] fields = {

                { "ContractorCode", "Alpha", "20" },

        { "ContractorName", "Alpha", "100" },
        { "WorkType", "Alpha", "50" },
        { "ContractDate", "Date", "" },
        { "ContractCode", "Alpha", "20" },

        { "ContractValue", "Price", "" },
        { "PeriodFrom", "Date", "" },
        { "PeriodTo", "Date", "" },
        { "ContractType", "Alpha", "20" },

        { "Sector", "Alpha", "50" },
        { "ExtractType", "Alpha", "50" },
        { "ProjectName", "Alpha", "100" },

        { "QuotationNum", "Numeric", "10" },
        { "ProjectNo", "Numeric", "10" },
        { "Region", "Alpha", "50" },
        { "UnitNum", "Alpha", "20" },
        {"Totalextractvalue","Price", "" },
        {"TotalBusinsessValue","Price", "" }

    };

            AddFields("@EXTRACTORS_HDR", fields);
        }

        // ---------------- Lines UDT ----------------
        private static void CreateLinesUDT()
        {

            var uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

            if (uTable.GetByKey("EXTRACTORS_LINES"))
            {
                Program.app.SetStatusBarMessage("Table @EXTRACT2_LINES already exists.", BoMessageTime.bmt_Short, false);
                Release(uTable);
                return;
            }

            uTable.TableName = "EXTRACTORS_LINES";
            uTable.TableDescription = "Extract Form Lines";
            uTable.TableType = BoUTBTableType.bott_DocumentLines;  // ✅ مهم: DocumentLines عشان يبقى تفاصيل مرتبطة بالهيدر

            if (uTable.Add() != 0)
                LogError("creating table @EXTRACT2_LINES");

            Release(uTable);

            string[,] fields = {
                { "ContractCode", "Alpha", "20" },
        { "ItemCode", "Alpha", "20" },
        { "Description", "Alpha", "100" },
        { "Quantity", "Price", "" },
        { "Price", "Price", "" },
        { "LineTotal", "Price", "" },
        {"ProgressPersent","Percent", "" },
        {"RemainingQty","Qty","" },
                {"PrevousQty","Qty",""},
                {"PresentQty","Qty",""},
                {"totalQty","Qty",""},
                {"Note", "Alpha", "100"}




    };

            AddFields("@EXTRACTORS_LINES", fields);
        }

        private static void CreateUDO()
        {
            var oUserObjectMD = (UserObjectsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserObjectsMD);

            if (oUserObjectMD.GetByKey("UDO_EXTRACTORS"))
            {
                Program.app.SetStatusBarMessage("UDO UDO_EXTRACT already exists.", BoMessageTime.bmt_Short, false);
                Release(oUserObjectMD);
                return;
            }

            oUserObjectMD.Code = "UDO_EXTRACTORS";
            oUserObjectMD.Name = "Extract Form";
            oUserObjectMD.TableName = "EXTRACTORS_HDR";
            oUserObjectMD.ObjectType = BoUDOObjType.boud_Document;

            // Enable default features
            oUserObjectMD.CanCreateDefaultForm = BoYesNoEnum.tYES;
            oUserObjectMD.CanCancel = BoYesNoEnum.tYES;
            oUserObjectMD.CanClose = BoYesNoEnum.tYES;
            oUserObjectMD.CanDelete = BoYesNoEnum.tYES;
            oUserObjectMD.CanFind = BoYesNoEnum.tYES;
            oUserObjectMD.CanLog = BoYesNoEnum.tNO;
            oUserObjectMD.CanYearTransfer = BoYesNoEnum.tNO;
            oUserObjectMD.ManageSeries = BoYesNoEnum.tYES;
                oUserObjectMD.FindColumns.ColumnAlias = "U_ContractCode";
                oUserObjectMD.FindColumns.Add();
                
            // Link Lines table
            oUserObjectMD.ChildTables.TableName = "EXTRACTORS_LINES";

            if (oUserObjectMD.Add() != 0)
                LogError("creating UDO UDO_EXTRACT");

            Release(oUserObjectMD);
           
            


            
        }

        // ---------------- Add UDF Helper ----------------
        private static void AddFields(string tableName, string[,] fields)
        {
            for (int i = 0; i < fields.GetLength(0); i++)
            {
                UserFieldsMD uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);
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

                    case "Quantity":
                    case "Qty":
                        uField.Type = BoFieldTypes.db_Float;
                        uField.SubType = BoFldSubTypes.st_Quantity;
                        break;
                     case "float":
                        
                        uField.Type = BoFieldTypes.db_Float;
                        break;
                }



                if (uField.Add() != 0)
                    LogError($"adding UDF {fields[i, 0]} to {tableName}");

                Release(uField);
            }
        }

        // ---------------- Utilities ----------------
        private static void LogError(string action)
        {
            Program.company.GetLastError(out int code, out string msg);
            Program.app.SetStatusBarMessage($"Error {action}: {msg}", SAPbouiCOM.BoMessageTime.bmt_Short, true);
        }

        private static void Release(object comObj)
        {
            System.Runtime.InteropServices.Marshal.ReleaseComObject(comObj);
        }
    }
}
