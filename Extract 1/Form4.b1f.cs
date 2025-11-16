using SAPbouiCOM;
using SAPbouiCOM.Framework;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;



namespace Extract_1
{
    [FormAttribute("Extract_1.Form4", "Form4.b1f")]
    class Form4 : UserFormBase
    {
        public Form4()
        {


        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            //                         اسم المقاول
            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_4").Specific));
            this.EditText2 = ((SAPbouiCOM.EditText)(this.GetItem("Item_5").Specific));
            //                        نوع العمل
            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_6").Specific));
            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("Item_7").Specific));
            //                       كود العقد
            this.StaticText4 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_8").Specific));
            this.EditText4 = ((SAPbouiCOM.EditText)(this.GetItem("Item_9").Specific));
            this.EditText4.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText6_ChooseFromListAfter);
            //                      تاريخ العقد
            this.StaticText5 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_10").Specific));
            this.EditText5 = ((SAPbouiCOM.EditText)(this.GetItem("Item_11").Specific));
            //                     رقم المستخلص
            this.StaticText6 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_12").Specific));
            this.ComboBox0 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_13").Specific));
            //                    من
            this.StaticText7 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_14").Specific));
            this.EditText7 = ((SAPbouiCOM.EditText)(this.GetItem("Item_15").Specific));
            //                   الي
            this.StaticText8 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_16").Specific));
            this.EditText8 = ((SAPbouiCOM.EditText)(this.GetItem("Item_17").Specific));
            //                  المنطقة
            this.StaticText9 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_18").Specific));
            this.EditText9 = ((SAPbouiCOM.EditText)(this.GetItem("Item_19").Specific));
            //                 رقم الوحدة
            this.StaticText10 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_20").Specific));
            this.EditText10 = ((SAPbouiCOM.EditText)(this.GetItem("Item_21").Specific));
            //                كود المقاول
            this.StaticText11 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_22").Specific));
            this.EditText11 = ((SAPbouiCOM.EditText)(this.GetItem("Item_23").Specific));
            //               نوع العقد
            this.StaticText13 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_26").Specific));
            this.EditText13 = ((SAPbouiCOM.EditText)(this.GetItem("Item_27").Specific));
            //              رقم المشروع
            this.StaticText14 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_28").Specific));
            this.EditText14 = ((SAPbouiCOM.EditText)(this.GetItem("Item_29").Specific));
            //             القطاع
            this.StaticText15 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_30").Specific));
            this.EditText15 = ((SAPbouiCOM.EditText)(this.GetItem("Item_31").Specific));
            //            نوع المستخلص
            this.StaticText16 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_32").Specific));
            this.EditText16 = ((SAPbouiCOM.EditText)(this.GetItem("Item_33").Specific));
            //             اسم المشروع
            this.StaticText17 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_34").Specific));
            this.EditText17 = ((SAPbouiCOM.EditText)(this.GetItem("Item_35").Specific));
            //          اجمالي قيمة الاعمال
            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_3").Specific));
            //         اجمالي المستخلص السابق 
            this.StaticText12 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_24").Specific));
            this.EditText12 = ((SAPbouiCOM.EditText)(this.GetItem("Item_25").Specific));
            //          صافي المستخلص الحالي
            this.StaticText18 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_37").Specific));
            this.EditText18 = ((SAPbouiCOM.EditText)(this.GetItem("Item_38").Specific));
            this.Matrix0 = ((SAPbouiCOM.Matrix)(this.GetItem("Item_36").Specific));
            //     h
            this.StaticText20 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_0").Specific));
            this.EditText20 = ((SAPbouiCOM.EditText)(this.GetItem("Item_1").Specific));
            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("Item_39").Specific));
            this.Button0.ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(this.Button0_ClickBefore);
            this.OnCustomInitialize();

        }
        //private Dictionary<string, (int Left, int Top, int Width, int Height)> originalPositions;
        //private int baseFormWidth;
        //private int baseFormHeight;
        //private string currentFormUID;

        //public void InitFormResizeHandling(SAPbouiCOM.Form oForm)
        //{
        //    currentFormUID = oForm.UniqueID;

        //    // نخزن المقاسات الأساسية
        //    baseFormWidth = oForm.Width;
        //    baseFormHeight = oForm.Height;
        //    originalPositions = new Dictionary<string, (int, int, int, int)>();

        //    foreach (SAPbouiCOM.Item item in oForm.Items)
        //    {
        //        originalPositions[item.UniqueID] = (item.Left, item.Top, item.Width, item.Height);
        //    }

        //    // 🔗 ربط Event Resize
        //    Program.app.ItemEvent += App_ItemEvents;
        //}

        //private void App_ItemEvents(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        //{
        //    BubbleEvent = true;

        //    try
        //    {
        //        if (FormUID == currentFormUID && pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_RESIZE && !pVal.BeforeAction)
        //        {
        //            SAPbouiCOM.Form oForm = Program.app.Forms.Item(FormUID);
        //            ResizeForm(oForm);
        //        }
        //    }
        //    catch { }
        //}

        //private void ResizeForm(SAPbouiCOM.Form oForm)
        //{
        //    double xRatio = (double)oForm.Width / baseFormWidth;
        //    double yRatio = (double)oForm.Height / baseFormHeight;

        //    foreach (SAPbouiCOM.Item item in oForm.Items)
        //    {
        //        if (originalPositions.ContainsKey(item.UniqueID))
        //        {
        //            var orig = originalPositions[item.UniqueID];

        //            item.Left = (int)(orig.Left * xRatio);
        //            item.Top = (int)(orig.Top * yRatio);
        //            item.Width = (int)(orig.Width * xRatio);
        //            item.Height = (int)(orig.Height * yRatio);
        //        }
        //    }
        //}
        void resize_statictext(string item_id)
        {
            var item = this.UIAPIRawForm.Items.Item(item_id);
            
            if (item.Type == SAPbouiCOM.BoFormItemTypes.it_STATIC)
            {
                // زوّد الارتفاع شوية عشان الحروف تظهر كاملة
                item.Height = 18;
            }
        }
        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>

        private void App_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                // الشرط: نفس الفورم + الماتريكس + العمود PresQty + بعد خروج المستخدم من الخلية
                if (pVal.FormUID == this.UIAPIRawForm.UniqueID &&
                    pVal.ItemUID == "Item_36" &&          // الماتريكس
                    pVal.ColUID == "Col_5" &&             // عمود PresQty
                    pVal.EventType == SAPbouiCOM.BoEventTypes.et_LOST_FOCUS &&
                    pVal.BeforeAction == false)
                {
                    SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)this.UIAPIRawForm.Items.Item("Item_36").Specific;
                    int row = pVal.Row;
                    double total = 0.0;
                    // القيم
                    double prevQty = GetCellDouble(oMatrix, "Col_4", row); // PrevQty
                    double presQty = GetCellDouble(oMatrix, "Col_5", row); // PresQty
                    double qty = GetCellDouble(oMatrix, "Col_1", row);
                    double remQty= GetCellDouble(oMatrix, "Col_10", row);
                    // الحساب
                    double totalQty = prevQty + presQty;
                     remQty = remQty - ( presQty) ;
                    double percent = 1 - (remQty -  presQty) / remQty;

                    // تعديل عمود TotalQty (Col_7)
                    SetCell(oMatrix, "Col_6", row, totalQty);
                    SetCell(oMatrix, "Col_3", row, percent);
                    SetCell(oMatrix, "Col_10", row, remQty);

                    // (اختياري) LineTotal = PresQty × Price (Col_8)
                    double price = GetCellDouble(oMatrix, "Col_2", row);
                    double lineTotal = presQty * price;
                    SetCell(oMatrix, "Col_7", row, lineTotal);

                    for (int i = 1; i <= oMatrix.RowCount; i++)
                    {
                        total += GetCellDouble(oMatrix, "Col_7", i);
                    }
                    EditText18.Value = total.ToString();
                    total = 0.0;
                }
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("❌ Error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }

        }

        private static double GetCellDouble(SAPbouiCOM.Matrix m, string colId, int row)
        {
            var ed = (SAPbouiCOM.EditText)m.Columns.Item(colId).Cells.Item(row).Specific;
            double.TryParse(ed.Value, out double d);
            return d;
        }

        private static void SetCell(SAPbouiCOM.Matrix m, string colId, int row, double val)
        {
            var ed = (SAPbouiCOM.EditText)m.Columns.Item(colId).Cells.Item(row).Specific;
            ed.Value = val.ToString("0.00");
        }

        private static bool ColumnExists(SAPbouiCOM.Matrix m, string colId)
        {
            try { var _ = m.Columns.Item(colId); return true; }
            catch { return false; }
        }

        private bool CFLExists(ChooseFromListCollection cfls, string id)
        {
            try { var x = cfls.Item(id); return true; }
            catch { return false; }
        }
        private void OnCustomInitialize()
        {
            Program.app.ItemEvent += App_ItemEvent;

            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

            // Loop to adjust static items (your existing logic)
            foreach (SAPbouiCOM.Item item in oForm.Items)
            {
                if (item.Type == SAPbouiCOM.BoFormItemTypes.it_STATIC)
                {
                    item.Height = 22; // زيادة الارتفاع عشان النص يظهر كامل
                }
            }

            foreach (SAPbouiCOM.Item item in oForm.Items)
            {
                if (item.Type == SAPbouiCOM.BoFormItemTypes.it_EDIT)
                {
                    // زوّد الارتفاع شوية عشان الحروف تظهر كاملة
                    item.Height = 22;
                }
            }

            // --- Create CFL Safely ---
            ChooseFromListCollection oCFLs = oForm.ChooseFromLists;
            ChooseFromListCreationParams oCFLCreationParams =
                (ChooseFromListCreationParams)Program.app.CreateObject(
                    BoCreatableObjectType.cot_ChooseFromListCreationParams);

            oCFLCreationParams.MultiSelection = false;
            oCFLCreationParams.ObjectType = "UDO_EXTRACTOR";   // ✅ Use UDO code, not @Table
            oCFLCreationParams.UniqueID = "CFL_EXTRACT_HDR";

            // Only add if not exists
            if (!CFLExists(oCFLs, "CFL_EXTRACT_HDR"))
            {
                oCFLs.Add(oCFLCreationParams);
            }

            // Link to EditText
            SAPbouiCOM.EditText oEdit = (SAPbouiCOM.EditText)oForm.Items.Item("Item_9").Specific;
            oEdit.ChooseFromListUID = "CFL_EXTRACT_HDR";
            oEdit.ChooseFromListAlias = "U_ContractCode";   // ✅ Must exist in UDO

            // must exist in @EXTRACT2_HDR
            this.ComboBox0 = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_13").Specific;
            this.ComboBox0.ComboSelectAfter += ComboBox0_ComboSelectAfter;
        }



        private SAPbouiCOM.StaticText StaticText2;
        private SAPbouiCOM.EditText EditText2;
        private SAPbouiCOM.StaticText StaticText3;
        private SAPbouiCOM.EditText EditText3;
        private SAPbouiCOM.StaticText StaticText4;
        private SAPbouiCOM.EditText EditText4;
        private SAPbouiCOM.StaticText StaticText5;
        private SAPbouiCOM.EditText EditText5;
        private SAPbouiCOM.StaticText StaticText6;
        private SAPbouiCOM.StaticText StaticText7;
        private SAPbouiCOM.EditText EditText7;
        private SAPbouiCOM.StaticText StaticText8;
        private SAPbouiCOM.EditText EditText8;
        private SAPbouiCOM.StaticText StaticText9;
        private SAPbouiCOM.EditText EditText9;
        private SAPbouiCOM.StaticText StaticText10;
        private SAPbouiCOM.EditText EditText10;
        private SAPbouiCOM.StaticText StaticText11;
        private SAPbouiCOM.EditText EditText11;
        private SAPbouiCOM.StaticText StaticText13;
        private SAPbouiCOM.EditText EditText13;
        private SAPbouiCOM.StaticText StaticText14;
        private SAPbouiCOM.EditText EditText14;
        private SAPbouiCOM.StaticText StaticText15;
        private SAPbouiCOM.EditText EditText15;
        private SAPbouiCOM.StaticText StaticText16;
        private SAPbouiCOM.EditText EditText16;
        private SAPbouiCOM.StaticText StaticText17;
        private SAPbouiCOM.EditText EditText17;
        private SAPbouiCOM.Matrix Matrix0;
        private SAPbouiCOM.StaticText StaticText1;
        private SAPbouiCOM.EditText EditText1;
        private SAPbouiCOM.StaticText StaticText12;
        private SAPbouiCOM.EditText EditText12;
        private SAPbouiCOM.StaticText StaticText18;
        private SAPbouiCOM.EditText EditText18;

        //public void OnInitializeFormEvents()
        //{
            

        //}

        private void EditText6_ChooseFromListAfter(object sboObject, SBOItemEventArg pVal)
        {
            var cfl = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
            if (cfl.SelectedObjects == null) return;
            
            SAPbouiCOM.DataTable dt = cfl.SelectedObjects;
            if (dt.Rows.Count == 0) return;
            
            string contractCode = dt.GetValue("U_ContractCode", 0).ToString();
            ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_9").Specific).Value = contractCode;
            try
            {
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_23").Specific).Value =
                dt.GetValue("U_ContractorCode", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_5").Specific).Value =
                    dt.GetValue("U_ContractorName", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_7").Specific).Value =
                    dt.GetValue("U_WorkType", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_11").Specific).Value =
                    Convert.ToDateTime(dt.GetValue("U_ContractDate", 0)).ToString("yyyyMMdd");
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_35").Specific).Value =
                    dt.GetValue("U_ContractValue", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_15").Specific).Value =
                    Convert.ToDateTime(dt.GetValue("U_PeriodFrom", 0)).ToString("yyyyMMdd");
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_17").Specific).Value =
                    Convert.ToDateTime(dt.GetValue("U_PeriodTo", 0)).ToString("yyyyMMdd");
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_27").Specific).Value =
                    dt.GetValue("U_ContractType", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_1").Specific).Value =
                    dt.GetValue("U_Sector", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_31").Specific).Value =
                    dt.GetValue("U_ExtractType", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_33").Specific).Value =
                    dt.GetValue("U_ProjectName", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_29").Specific).Value =
                    dt.GetValue("U_ProjectNo", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_19").Specific).Value =
                    dt.GetValue("U_Region", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_21").Specific).Value =
                    dt.GetValue("U_UnitNum", 0).ToString();
                ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_25").Specific).Value =
                    dt.GetValue("U_Totalextractvalue", 0).ToString();

            }
            catch (Exception ex)
            {

                Program.app.StatusBar.SetText("ok " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_None);
                return;
            }
            // ✅ باقي الهيدر
            
            // 🟢 Fill ComboBox with QNums related to this contract
            SAPbouiCOM.ComboBox oCombo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_13").Specific;
            for (int i = oCombo.ValidValues.Count - 1; i >= 0; i--)
                oCombo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

            SAPbobsCOM.Recordset rsQ =
                (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            string sqlQ = $@"
        SELECT DISTINCT H.""U_QuotationNum""
        FROM ""@EXTRACTORS_HDR"" H
        WHERE H.""U_ContractCode"" = '{contractCode}'
        ORDER BY H.""U_QuotationNum"" ";
            rsQ.DoQuery(sqlQ);

            while (!rsQ.EoF)
            {
                string qNum = rsQ.Fields.Item("U_QuotationNum").Value.ToString();
                if (!string.IsNullOrEmpty(qNum))

                    oCombo.ValidValues.Add(qNum, qNum);

                rsQ.MoveNext();
            }

            // 🟢 لما المستخدم يختار QNum → نملى الماتريكس
            oCombo.Select(0, SAPbouiCOM.BoSearchKey.psk_Index); // اختيار أول QNum تلقائيًا
            FillMatrix(contractCode, oCombo.Selected.Value);

        }

        // ⬇️ Function لملء الماتريكس
        private void FillMatrix(string contractCode, string qNum)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)this.UIAPIRawForm.Items.Item("Item_36").Specific;
            oMatrix.Clear();

            SAPbobsCOM.Recordset rs =
                (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

            string sql = $@"
        SELECT  
            L.""LineId"",  
            L.""U_ItemCode"",  
            L.""U_Description"",  
            L.""U_Quantity"",  
            L.""U_Price"",  
            L.""U_LineTotal"",  
            L.""U_ProgressPersent"",  
            L.""U_PrevousQty"",  
            L.""U_PresentQty"",  
            L.""U_totalQty"",  
            L.""U_RemainingQty"",  
            L.""U_Note"",
            H.""U_Totalextractvalue""
        FROM ""@EXTRACTORS_LINES"" L
        INNER JOIN ""@EXTRACTORS_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
        WHERE H.""U_ContractCode"" = '{contractCode}'
          AND H.""U_QuotationNum"" = '{qNum}'
        ORDER BY L.""LineId"" ";

            rs.DoQuery(sql);
            
            ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_25").Specific).Value =
                        rs.Fields.Item("U_Totalextractvalue").Value.ToString();
            int row = 1;
            while (!rs.EoF)
            {
                oMatrix.AddRow();

                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_Description").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_Quantity").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_Price").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_PresentQty").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_6").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_totalQty").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_ItemCode").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value =
                    rs.Fields.Item("U_RemainingQty").Value.ToString();

                row++;
                rs.MoveNext();
            }
            oMatrix.AutoResizeColumns();
        }

        private StaticText StaticText20;
        private EditText EditText20;
        private Button Button0;

        public static void SaveExtract(Form oForm)
        {
            SAPbouiCOM.ComboBox comboBox = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_13").Specific;
            try
            {
                // Get Company Service
                CompanyService oCmpSrv = Program.company.GetCompanyService();
                GeneralService oGeneralService = oCmpSrv.GetGeneralService("UDO_EXTRACTORS");
                GeneralData oGeneralData = (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);
                
                // ---------------- Header من EditText ----------------
                // ---------------- Header من EditText ----------------
                string contractorCode = ((EditText)oForm.Items.Item("Item_23").Specific).Value.Trim(); // كود المقاول
                string contractorName = ((EditText)oForm.Items.Item("Item_5").Specific).Value.Trim();  // اسم المقاول
                string workType = ((EditText)oForm.Items.Item("Item_27").Specific).Value.Trim();  // نوع العمل
                string contractDate = ((EditText)oForm.Items.Item("Item_11").Specific).Value.Trim();  // تاريخ العقد
                string contractCode = ((EditText)oForm.Items.Item("Item_9").Specific).Value.Trim();  // كود العقد
                string contractValue = ((EditText)oForm.Items.Item("Item_35").Specific).Value.Trim(); // قيمة العقد
                string periodFrom = ((EditText)oForm.Items.Item("Item_15").Specific).Value.Trim(); // من
                string periodTo = ((EditText)oForm.Items.Item("Item_17").Specific).Value.Trim(); // إلى
                string projectName = ((EditText)oForm.Items.Item("Item_33").Specific).Value.Trim(); // اسم المشروع
                string extractType = ((EditText)oForm.Items.Item("Item_31").Specific).Value.Trim(); // نوع المستخلص
                string total = ((EditText)oForm.Items.Item("Item_25").Specific).Value.Trim();

                // الحقول اللي ناقصة
                string contractType = ((EditText)oForm.Items.Item("Item_7").Specific).Value.Trim(); // نوع العقد
                string sector = ((EditText)oForm.Items.Item("Item_1").Specific).Value.Trim(); // القطاع
                string quotationNum = comboBox.Selected.Value==null?"": comboBox.Selected.Value; // رقم العرض
                string projectNo = ((EditText)oForm.Items.Item("Item_29").Specific).Value.Trim(); // رقم المشروع
                string region = ((EditText)oForm.Items.Item("Item_19").Specific).Value.Trim(); // المنطقة
                string unitNum = ((EditText)oForm.Items.Item("Item_21").Specific).Value.Trim(); // رقم الوحدة
                
                oGeneralData.SetProperty("U_ContractorCode", contractorCode);
                oGeneralData.SetProperty("U_ContractorName", contractorName);
                oGeneralData.SetProperty("U_ContractorName", contractorName);
                oGeneralData.SetProperty("U_WorkType", workType);

                // التواريخ: لو عايز تسجلها كـ DateTime
                // Contractor Code (Text)
                oGeneralData.SetProperty("U_ContractorCode", contractorCode);

                // Contract Value (Numeric)
                if (!string.IsNullOrWhiteSpace(contractValue))
                    oGeneralData.SetProperty("U_ContractValue", ParseDouble(contractValue));
                // Contract Value (Numeric)
                if (!string.IsNullOrWhiteSpace(total))
                    oGeneralData.SetProperty("U_Totalextractvalue", ParseDouble(total));

                // Contract Date (Date)
                if (!string.IsNullOrWhiteSpace(contractDate))
                {
                    DateTime dt = DateTime.ParseExact(contractDate, "yyyyMMdd", null);
                    oGeneralData.SetProperty("U_ContractDate", dt);
                }

                // Period From (Date)
                if (!string.IsNullOrWhiteSpace(periodFrom))
                {
                    DateTime dtFrom = DateTime.ParseExact(periodFrom, "yyyyMMdd", null);
                    oGeneralData.SetProperty("U_PeriodFrom", dtFrom);
                }

                // Period To (Date)
                if (!string.IsNullOrWhiteSpace(periodTo))
                {
                    DateTime dtTo = DateTime.ParseExact(periodTo, "yyyyMMdd", null);
                    oGeneralData.SetProperty("U_PeriodTo", dtTo);
                }



                oGeneralData.SetProperty("U_ContractCode", contractCode);
                oGeneralData.SetProperty("U_ProjectName", projectName);
                oGeneralData.SetProperty("U_ExtractType", extractType);

                // الحقول اللي ناقصة
                oGeneralData.SetProperty("U_ContractType", contractType);
                oGeneralData.SetProperty("U_Sector", sector);
                int q = 0;
                int.TryParse(quotationNum, out q);
                q = q + 1;
                oGeneralData.SetProperty("U_QuotationNum", q);

                int p = 0;
                int.TryParse(projectNo, out p);

                oGeneralData.SetProperty("U_ProjectNo", p);
                oGeneralData.SetProperty("U_Region", region);
                oGeneralData.SetProperty("U_UnitNum", unitNum);


                // ---------------- Lines من Matrix ----------------
                Matrix oMatrix = (Matrix)oForm.Items.Item("Item_36").Specific; // الماتريكس
                GeneralDataCollection oChildren = oGeneralData.Child("EXTRACTORS_LINES");

                double totalExtractValue = ParseDouble(total);

                for (int i = 1; i <= oMatrix.RowCount; i++)
                {
                    string itemCode = ((EditText)oMatrix.Columns.Item("Col_9").Cells.Item(i).Specific).Value.Trim(); // كود البند
                    if (string.IsNullOrWhiteSpace(itemCode))
                        continue;

                    string desc = ((EditText)oMatrix.Columns.Item("Col_0").Cells.Item(i).Specific).Value.Trim(); // الوصف
                    double qty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_1").Cells.Item(i).Specific).Value); // الكمية
                    double price = ParseDouble(((EditText)oMatrix.Columns.Item("Col_2").Cells.Item(i).Specific).Value); // السعر

                    // لو عندك أعمدة تانية زي نسبة إنجاز / كمية سابقة / حالية ضيفهم هنا بنفس الطريقة
                    double prevQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_4").Cells.Item(i).Specific).Value);
                    double presQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_5").Cells.Item(i).Specific).Value); ;
                    double percent = ParseDouble(((EditText)oMatrix.Columns.Item("Col_3").Cells.Item(i).Specific).Value); // مؤقتاً 100% لو مفيش عمود

                    // الحسابات
                    double lineTotal = ParseDouble(((EditText)oMatrix.Columns.Item("Col_7").Cells.Item(i).Specific).Value);

                    double totalQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_6").Cells.Item(i).Specific).Value);
                    double remQty= ParseDouble(((EditText)oMatrix.Columns.Item("Col_10").Cells.Item(i).Specific).Value);
                    totalExtractValue += lineTotal;
                    

                    GeneralData oChild = oChildren.Add();
                    oChild.SetProperty("U_ItemCode", itemCode);
                    oChild.SetProperty("U_Description", desc);
                    oChild.SetProperty("U_Quantity", qty);
                    oChild.SetProperty("U_Price", price);
                    oChild.SetProperty("U_ProgressPersent", percent);
                    oChild.SetProperty("U_ContractCode", contractCode);
                    oChild.SetProperty("U_RemainingQty", remQty);
                    oChild.SetProperty("U_PrevousQty", prevQty);
                    oChild.SetProperty("U_PresentQty", presQty);
                    oChild.SetProperty("U_totalQty", totalQty);
                    oChild.SetProperty("U_LineTotal", lineTotal);
                   
                }

                // إجمالي المستخلص
                oGeneralData.SetProperty("U_Totalextractvalue", totalExtractValue);

                // ---------------- Save ----------------
                oGeneralService.Add(oGeneralData);
                bool exists = false;
                foreach (SAPbouiCOM.ValidValue val in comboBox.ValidValues)
                {
                    if (val.Value == q.ToString()) { exists = true; break; }
                }
                if (!exists) comboBox.ValidValues.Add(q.ToString(), q.ToString());
                comboBox.Select(q.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);

                // 🟢 4. Reload Matrix for this ContractCode + newQNum
                

                Program.app.StatusBar.SetText($"✅ تم الحفظ، وتم إضافة مستخلص رقم {q}",
                    BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Success);
                


                Program.app.StatusBar.SetText("✅ تم الحفظ بنجاح", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("❌ خطأ في الحفظ: " + ex.Message, BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Error);
            }
        }

        private static double ParseDouble(string value)
        {
            double.TryParse(value, out double result);
            return result;
        }






        private void Button0_ClickBefore(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);

                // استدعاء كود الحفظ اللي عملناه
                SaveExtract(oForm);

            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("خطأ في زرار Save: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);

                BubbleEvent = false; // يمنع الاستمرار لو في Error
            }
        }
        private void ComboBox0_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                SAPbouiCOM.ComboBox oCombo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_13").Specific;
                if (oCombo.Selected == null) return;
                string contractCode = ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_9").Specific).Value;
                string qNum = this.ComboBox0.Selected == null ? "" : this.ComboBox0.Selected.Value;
                SAPbobsCOM.Recordset rsPrev =
               (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                int currentQNum = int.Parse(oCombo.Selected.Value);
                int prevQNum = currentQNum > 1 ? currentQNum - 1 : 0;
                
                string sqlPrev = $@"
    SELECT TOP 1 *
    FROM ""@EXTRACTOR_HDR""
    WHERE ""U_ContractCode"" = '{contractCode}'
      AND ""U_QuotationNum"" = {prevQNum}";
                rsPrev.DoQuery(sqlPrev);

                if (!rsPrev.EoF)
                {
                    // مثال: حط القيمة في EditText للعرض
                    ((SAPbouiCOM.EditText)this.UIAPIRawForm.Items.Item("Item_25").Specific).Value =
                        rsPrev.Fields.Item("U_Totalextractvalue").Value.ToString();

                    Program.app.StatusBar.SetText($"✅ Found previous QNum {prevQNum} for contract {contractCode}",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                }
                else
                {
                    Program.app.StatusBar.SetText($"⚠️ No previous extract found for QNum {prevQNum}",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                }


                if (!string.IsNullOrEmpty(contractCode) && !string.IsNullOrEmpty(qNum))
                {

                    FillMatrix(contractCode, qNum);
                }
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("❌ Combo Error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }

        private ComboBox ComboBox0;





        //private void Form_ResizeAfter(SBOItemEventArg pVal)
        //{
        //    int baseFormWidth;
        //    int baseFormHeight;
        //    SAPbouiCOM.Form oForm = (Form)this.UIAPIRawForm;
        //    baseFormHeight = oForm.Height;
        //    baseFormWidth = oForm.Width;


        //    Button0.Item.Top = baseFormHeight - (Button0.Item.Height + 100);
        //}
    }
}
