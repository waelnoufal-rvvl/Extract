using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SAPbobsCOM;

namespace Extract_1
{
    class setuptables
    {
        public static class data
        {
            public static void Initialize()
            {
                CreateSimpleUDT("CONTRACT_TYPE", "نوع العقد");
                CreateSimpleUDT("EXTRACT_TYPE", "نوع المستخلص");
                CreateSimpleUDT("SECTORS", "القطاعات");
                CreateSimpleUDT("PHASES", "المراحل");

                // إضافة صف أولي تجريبي
              
            }

            private static void CreateSimpleUDT(string tableName, string tableDesc)
            {
                UserTablesMD uTable = (UserTablesMD)Program.company.GetBusinessObject(BoObjectTypes.oUserTables);

                if (!uTable.GetByKey(tableName))
                {
                    uTable.TableName = tableName;
                    uTable.TableDescription = tableDesc;
                    uTable.TableType = BoUTBTableType.bott_NoObject;

                    if (uTable.Add() != 0)
                        LogError($"creating table @{tableName}");
                }
                Release(uTable);

                // --------- Add Fields ----------
                string[,] fields = {
                { "CodeNum", "Numeric", "" },
                { "TypeName", "Alpha", "100" }
            };

                for (int i = 0; i < fields.GetLength(0); i++)
                {
                    UserFieldsMD uField = (UserFieldsMD)Program.company.GetBusinessObject(BoObjectTypes.oUserFields);
                    uField.TableName = "@" + tableName;
                    uField.Name = fields[i, 0];
                    uField.Description = fields[i, 0];

                    switch (fields[i, 1])
                    {
                        case "Alpha":
                            uField.Type = BoFieldTypes.db_Alpha;
                            uField.EditSize = int.Parse(fields[i, 2] == "" ? "50" : fields[i, 2]);
                            break;
                        case "Numeric":
                            uField.Type = BoFieldTypes.db_Numeric;
                            break;
                    }

                    if (uField.Add() != 0)
                    {
                        Program.company.GetLastError(out int code, out string msg);
                        if (!msg.Contains("already exists"))
                            LogError($"adding UDF {fields[i, 0]} to {tableName}");
                    }

                    Release(uField);
                }
            }

            // ---------- Insert Row Incremental ----------
            public static void InsertIncrementalRow(string tableName, string nameValue)
            {
                try
                {
                    SAPbobsCOM.Company company = (SAPbobsCOM.Company)Program.app.Company.GetDICompany();
                    SAPbobsCOM.UserTable userTable = company.UserTables.Item(tableName);

                    // جيب أكبر رقم موجود
                    string query = $"SELECT MAX(CAST(\"Code\" AS INTEGER)) FROM \"@{tableName}\"";
                    SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    rs.DoQuery(query);

                    int nextCode = 1;
                    if (!rs.EoF && rs.Fields.Item(0).Value != null && rs.Fields.Item(0).Value.ToString() != "")
                    {
                        nextCode = Convert.ToInt32(rs.Fields.Item(0).Value) + 1;
                    }

                    // جهّز الصف الجديد
                    userTable.Code = nextCode.ToString();
                    userTable.Name = nameValue; // هنا الـ Name هو النص اللي بيدخله اليوزر
                    userTable.UserFields.Fields.Item("U_CodeNum").Value = nextCode;
                    userTable.UserFields.Fields.Item("U_TypeName").Value = nameValue;

                    int addResult = userTable.Add();

                    if (addResult != 0)
                    {
                        company.GetLastError(out int errCode, out string errMsg);
                        Program.app.StatusBar.SetText($"Error {errCode}: {errMsg}", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                    }
                    else
                    {
                        Program.app.StatusBar.SetText("Row inserted successfully.", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                    }
                }
                catch (Exception ex)
                {
                    Program.app.StatusBar.SetText($"Exception: {ex.Message}", SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                }
            }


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
}
