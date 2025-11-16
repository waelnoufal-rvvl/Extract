// Before Change Tables Naes 
#region All
//using SAPbobsCOM;
//using SAPbouiCOM;
//using SAPbouiCOM.Framework;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using SAPbobsCOM;
//using SAPbouiCOM;

//namespace Extract_1
//{
//    [FormAttribute("Extract_1.Form3", "Form3.b1f")]
//    class Form3 : UserFormBase
//    {
//        public Form3()
//        {
//        }

//        /// <summary>
//        /// Initialize components. Called by framework after form created.
//        /// </summary>
//        public override void OnInitializeComponent()
//        {
//            //                                       اسم المقاول
//            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
//            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_3").Specific));
//            //                                      نوع العمل
//            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_4").Specific));
//            this.EditText2 = ((SAPbouiCOM.EditText)(this.GetItem("Item_5").Specific));
//            //                                     كود العقد
//            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_6").Specific));
//            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("Item_7").Specific));
//            this.EditText3.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText3_ChooseFromListAfter);
//            //                                    تاريخ العقد
//            this.StaticText4 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_8").Specific));
//            this.EditText4 = ((SAPbouiCOM.EditText)(this.GetItem("Item_9").Specific));
//            //                                  رقم المستخلص
//            this.StaticText5 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_10").Specific));
//            this.ComboBox4 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_41").Specific));
//            this.ComboBox4.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox4_ComboSelectAfter);
//            //                                 من
//            this.StaticText6 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_12").Specific));
//            this.EditText6 = ((SAPbouiCOM.EditText)(this.GetItem("Item_13").Specific));
//            //                                 الي
//            this.StaticText7 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_14").Specific));
//            this.EditText7 = ((SAPbouiCOM.EditText)(this.GetItem("Item_15").Specific));
//            //                               المنطقة
//            this.StaticText8 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_16").Specific));
//            this.EditText8 = ((SAPbouiCOM.EditText)(this.GetItem("Item_17").Specific));
//            //                              رقم الوحدة
//            this.StaticText9 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_18").Specific));
//            this.EditText9 = ((SAPbouiCOM.EditText)(this.GetItem("Item_19").Specific));
//            //                             كود المقاول
//            this.StaticText10 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_20").Specific));
//            this.EditText10 = ((SAPbouiCOM.EditText)(this.GetItem("Item_21").Specific));
//            //                            نوع العقد
//            this.StaticText11 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_22").Specific));
//            this.ComboBox1 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_38").Specific));
//            //                           رقم المشروع
//            this.StaticText12 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_24").Specific));
//            this.EditText12 = ((SAPbouiCOM.EditText)(this.GetItem("Item_25").Specific));
//            //                           القطاع
//            this.StaticText13 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_26").Specific));
//            this.ComboBox2 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_39").Specific));
//            //                         نوع المستخلص
//            this.StaticText14 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_28").Specific));
//            this.ComboBox3 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_40").Specific));
//            //                        اسم المشروع
//            this.StaticText15 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_30").Specific));
//            this.EditText15 = ((SAPbouiCOM.EditText)(this.GetItem("Item_31").Specific));
//            //                        قيمة العقد
//            this.StaticText16 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_32").Specific));
//            this.EditText16 = ((SAPbouiCOM.EditText)(this.GetItem("Item_33").Specific));
//            this.Matrix0 = ((SAPbouiCOM.Matrix)(this.GetItem("Item_34").Specific));
//            this.Matrix0.LostFocusAfter += new SAPbouiCOM._IMatrixEvents_LostFocusAfterEventHandler(this.Matrix0_LostFocusAfter);
//            //                    اجمالي قيمة المستخلص
//            this.EditText17 = ((SAPbouiCOM.EditText)(this.GetItem("Item_35").Specific));
//            this.StaticText17 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_36").Specific));
//            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("Item_0").Specific));
//            this.Button0.ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(this.Button0_ClickBefore);
//            //               حالة العقد 
//            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_1").Specific));
//            this.ComboBox0 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_37").Specific));
//            this.ComboBox0.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox0_ComboSelectAfter);
//            //               خصومات بالمستخلص
//            this.StaticText18 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_42").Specific));
//            this.EditText27 = ((SAPbouiCOM.EditText)(this.GetItem("Item_29").Specific));
//            this.EditText5 = ((SAPbouiCOM.EditText)(this.GetItem("Item_43").Specific));
//            //              الصافي
//            this.StaticText19 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_44").Specific));
//            this.EditText11 = ((SAPbouiCOM.EditText)(this.GetItem("Item_45").Specific));
//            this.EditText28 = ((SAPbouiCOM.EditText)(this.GetItem("Item_46").Specific));
//            //              خصم تأمين
//            this.StaticText22 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_50").Specific));
//            this.EditText19 = ((SAPbouiCOM.EditText)(this.GetItem("Item_51").Specific));
//            this.EditText29 = ((SAPbouiCOM.EditText)(this.GetItem("Item_47").Specific));
//            //              خصم الدفعة المقدمة
//            this.StaticText23 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_52").Specific));
//            this.EditText20 = ((SAPbouiCOM.EditText)(this.GetItem("Item_53").Specific));
//            this.EditText30 = ((SAPbouiCOM.EditText)(this.GetItem("Item_48").Specific));
//            //              ضريبة الخصم والأضافة
//            this.StaticText24 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_54").Specific));
//            this.EditText21 = ((SAPbouiCOM.EditText)(this.GetItem("Item_55").Specific));
//            this.EditText31 = ((SAPbouiCOM.EditText)(this.GetItem("Item_49").Specific));
//            //              اخري
//            this.StaticText25 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_56").Specific));
//            this.EditText32 = ((SAPbouiCOM.EditText)(this.GetItem("Item_66").Specific));
//            //             خصم عمالة غير منتظمة 
//            this.StaticText26 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_58").Specific));
//            this.EditText23 = ((SAPbouiCOM.EditText)(this.GetItem("Item_59").Specific));
//            this.EditText33 = ((SAPbouiCOM.EditText)(this.GetItem("Item_67").Specific));
//            //              خصم الدفعات السابقة
//            this.StaticText27 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_60").Specific));
//            this.EditText24 = ((SAPbouiCOM.EditText)(this.GetItem("Item_61").Specific));
//            this.EditText34 = ((SAPbouiCOM.EditText)(this.GetItem("Item_68").Specific));
//            //             اجاملي التسوية
//            this.EditText25 = ((SAPbouiCOM.EditText)(this.GetItem("Item_62").Specific));
//            this.StaticText28 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_63").Specific));
//            //             صافي المستخص
//            this.EditText26 = ((SAPbouiCOM.EditText)(this.GetItem("Item_64").Specific));
//            this.StaticText29 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_65").Specific));
//            //             المستخلصات السابقة
//            this.StaticText20 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_11").Specific));
//            this.EditText13 = ((SAPbouiCOM.EditText)(this.GetItem("Item_23").Specific));
//            this.EditText27.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText27_LostFocusAfter);
//            this.EditText28.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText28_LostFocusAfter);
//            this.EditText29.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText29_LostFocusAfter);
//            this.EditText30.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText30_LostFocusAfter);
//            this.EditText31.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText31_LostFocusAfter);
//            this.EditText32.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText32_LostFocusAfter);
//            this.EditText33.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText33_LostFocusAfter);
//            this.EditText34.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText34_LostFocusAfter);
//            this.OnCustomInitialize();

//        }
//        void resize_statictext(string item_id)
//        {
//            var item = this.UIAPIRawForm.Items.Item(item_id);

//            if (item.Type == SAPbouiCOM.BoFormItemTypes.it_STATIC)
//            {
//                // زوّد الارتفاع شوية عشان الحروف تظهر كاملة
//                item.Height = 18;
//            }
//        }
//        //private Dictionary<string, (int Left, int Top, int Width, int Height)> originalPositions;
//        //private int baseFormWidth;
//        //private int baseFormHeight;
//        //private string currentFormUID;

//        //public void InitFormResizeHandling(SAPbouiCOM.Form oForm)
//        //{
//        //    currentFormUID = oForm.UniqueID;

//        //    // نخزن المقاسات الأساسية
//        //    baseFormWidth = oForm.Width;
//        //    baseFormHeight = oForm.Height;
//        //    originalPositions = new Dictionary<string, (int, int, int, int)>();

//        //    foreach (SAPbouiCOM.Item item in oForm.Items)
//        //    {
//        //        originalPositions[item.UniqueID] = (item.Left, item.Top, item.Width, item.Height);
//        //    }

//        //    // 🔗 ربط Event Resize
//        //    Program.app.ItemEvent += App_ItemEvents;
//        //}

//        //private void App_ItemEvents(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
//        //{
//        //    BubbleEvent = true;

//        //    try
//        //    {
//        //        if (FormUID == currentFormUID && pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_RESIZE && !pVal.BeforeAction)
//        //        {
//        //            SAPbouiCOM.Form oForm = Program.app.Forms.Item(FormUID);
//        //            ResizeForm(oForm);
//        //        }
//        //    }
//        //    catch { }
//        //}

//        //private void ResizeForm(SAPbouiCOM.Form oForm)
//        //{
//        //    double xRatio = (double)oForm.Width / baseFormWidth;
//        //    double yRatio = (double)oForm.Height / baseFormHeight;

//        //    foreach (SAPbouiCOM.Item item in oForm.Items)
//        //    {
//        //        if (originalPositions.ContainsKey(item.UniqueID))
//        //        {
//        //            var orig = originalPositions[item.UniqueID];

//        //            item.Left = (int)(orig.Left * xRatio);
//        //            item.Top = (int)(orig.Top * yRatio);
//        //            item.Width = (int)(orig.Width * xRatio);
//        //            item.Height = (int)(orig.Height * yRatio);
//        //        }
//        //    }
//        //}
//        /// <summary>
//        /// Initialize form event. Called by framework before form creation.
//        /// </summary>
//        private void ClearAllFields(SAPbouiCOM.Form oForm)
//        {
//            try
//            {
//                oForm.Freeze(true); // علشان الأداء يكون أسرع ومفيش فلاش بالشاشة
//                ClearExtractCombo();
//                foreach (SAPbouiCOM.Item item in oForm.Items)
//                {
//                    // لو العنصر EditText → امسح القيمة
//                    if (item.Specific is SAPbouiCOM.EditText editText)
//                    {
//                        editText.Value = string.Empty;
//                    }
//                    // لو العنصر ComboBox → امسح الاختيار

//                }
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                oMatrix.Clear();
//                ClearExtractCombo();
//                SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
//                oForm.Items.Item("Item_37").Enabled = false;

//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
//                    "Error while clearing fields: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//            finally
//            {
//                oForm.Freeze(false);
//            }
//        }

//        public override void OnInitializeFormEvents()
//        {


//        }

//        private double CalcPercentByIDs(SAPbouiCOM.Form oForm, string percId, string resId, int clear = 1)
//        {
//            try
//            {
//                // جلب EditTexts
//                SAPbouiCOM.EditText edtNumber = (SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific; // رقم الأساس
//                SAPbouiCOM.EditText edtPercent = (SAPbouiCOM.EditText)oForm.Items.Item(percId).Specific;    // النسبة
//                SAPbouiCOM.EditText edtResult = (SAPbouiCOM.EditText)oForm.Items.Item(resId).Specific;      // الناتج الفردي
//                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific;   // الناتج المجمع (الإجمالي)

//                // تحويل القيم لأرقام
//                double number = string.IsNullOrEmpty(edtNumber.Value) ? 0 : Convert.ToDouble(edtNumber.Value);
//                double percent = string.IsNullOrEmpty(edtPercent.Value) ? 0 : Convert.ToDouble(edtPercent.Value);
//                double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
//                double result = (percent / 100) * number;
//                if (clear == 0)

//                {
//                    SAPbouiCOM.Form Form = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;

//                    result = 0;
//                    percent = 0;
//                    edtPercent.Value = percent.ToString("0.00");




//                }
//                // وضع الناتج في EditText الفردي

//                // حساب النسبة
//                edtResult.Value = result.ToString("0.00");

//                // تحديث الناتج المجمع (بإضافة النسبة الجديدة)
//                double newTotal = currentTotal + result;
//                edtTotal.Value = newTotal.ToString("0.00");

//                return result;
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in CalcPercentByIDs: " + ex.Message);
//                return 0;

//            }
//        }
//        private void AddValueToTotal(SAPbouiCOM.Form oForm, string valueItemId, string totalItemId, int clear = 1)
//        {
//            // الحصول على العناصر
//            SAPbouiCOM.EditText edtValue = (SAPbouiCOM.EditText)oForm.Items.Item(valueItemId).Specific;
//            SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item(totalItemId).Specific;

//            // تحويل القيم لأرقام
//            double newValue = string.IsNullOrEmpty(edtValue.Value) ? 0 : Convert.ToDouble(edtValue.Value);
//            double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);

//            // جمع القيمة الجديدة على الإجمالي
//            double newTotal = (currentTotal + newValue) * clear;

//            // تحديث EditText الإجمالي
//            edtTotal.Value = newTotal.ToString("0.00");

//            // استدعاء الدالة اللي بتعمل تحديث للإجمالي لو موجودة
//            UpdateTotal(oForm);
//        }

//        private void UpdateTotal(SAPbouiCOM.Form oForm, int clear = 1)
//        {
//            try
//            {
//                // جلب كل EditText يدويًا
//                double val43 = GetValue(oForm, "Item_43");
//                double val45 = GetValue(oForm, "Item_45");
//                double val51 = GetValue(oForm, "Item_51");
//                double val53 = GetValue(oForm, "Item_53");
//                double val55 = GetValue(oForm, "Item_55");
//                double val32 = GetValue(oForm, "Item_32");
//                double val59 = GetValue(oForm, "Item_59");
//                double val66 = GetValue(oForm, "Item_66");
//                double val68 = GetValue(oForm, "Item_68");

//                // إجمالي المجمع بدون Item_64 (لأنها تعتمد عليه)
//                double total = (val43 + val45 + val51 + val53 + val55 + val32 + val59 + val66 + val68) * clear;

//                // تحديث الإجمالي في Item_62
//                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific;

//                edtTotal.Value = total.ToString("0.00");
//                SAPbouiCOM.EditText edtNumber = (SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific;

//                // حساب Item_64 = Item_62 - Item_35
//                double val35 = GetValue(oForm, "Item_35");
//                if (clear == 0)

//                {
//                    val35 = 0 * val35;
//                    edtNumber.Value = val35.ToString("0.00");

//                }
//                double val64 = (val35 - total) * clear;

//                // تحديث Item_64
//                SAPbouiCOM.EditText edt64 = (SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific;
//                edt64.Value = val64.ToString("0.00");
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in UpdateTotal: " + ex.Message);
//            }
//        }

//        private double GetValue(SAPbouiCOM.Form oForm, string itemId)
//        {
//            try
//            {
//                SAPbouiCOM.EditText edt = (SAPbouiCOM.EditText)oForm.Items.Item(itemId).Specific;
//                return string.IsNullOrEmpty(edt.Value) ? 0 : Convert.ToDouble(edt.Value);
//            }
//            catch
//            {
//                return 0;
//            }
//        }

//        bool isUpdating = false;

//        private void App_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;

//            try
//            {
//                if (pVal.FormUID == this.UIAPIRawForm.UniqueID &&
//       pVal.ItemUID == "Item_34" &&
//       pVal.ColUID == "Col_6" &&
//       pVal.EventType == SAPbouiCOM.BoEventTypes.et_LOST_FOCUS &&
//       !pVal.BeforeAction
//       )  // 🧠 منع الحلقة
//                {



//                    SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

//                    SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                    int row = pVal.Row;

//                    // ✅ تجميد الواجهة قبل أي تعديل لتفادي الوميض والبطء
//                    oForm.Freeze(true);

//                    try
//                    {
//                        // القيم الأساسية
//                        double prevQty = GetCellDouble(oMatrix, "Col_5", row);
//                        double presQty = GetCellDouble(oMatrix, "Col_6", row);
//                        double qty = GetCellDouble(oMatrix, "Col_2", row);

//                        // الحسابات
//                        double totalQty = prevQty + presQty;
//                        double percent = (qty == 0) ? 0 : (presQty / qty);

//                        double remQty = GetCellDouble(oMatrix, "Col_10", row);
//                        remQty = (remQty == 0) ? qty - presQty : remQty - presQty;

//                        // تعديل القيم داخل الصف الحالي فقط
//                        SetCell(oMatrix, "Col_7", row, totalQty);
//                        SetCell(oMatrix, "Col_0", row, percent);
//                        SetCell(oMatrix, "Col_10", row, remQty);

//                        // حساب LineTotal للصف الحالي فقط
//                        double price = GetCellDouble(oMatrix, "Col_3", row);
//                        double oldLineTotal = GetCellDouble(oMatrix, "Col_8", row);
//                        double newLineTotal = presQty * price;
//                        SetCell(oMatrix, "Col_8", row, newLineTotal);

//                        // تحديث الإجمالي الكلي بدون loop
//                        double currentTotal = ParseDouble(EditText17.Value);
//                        double updatedTotals = currentTotal - oldLineTotal + newLineTotal;
//                        if (currentTotal == 0)
//                        {
//                            updatedTotals = newLineTotal;
//                        }
//                        EditText17.Value = updatedTotals.ToString("0.00");
//                        CalcPercentByIDs(oForm, "Item_29", "Item_43");
//                        CalcPercentByIDs(oForm, "Item_46", "Item_45");
//                        CalcPercentByIDs(oForm, "Item_68", "Item_61");
//                        CalcPercentByIDs(oForm, "Item_67", "Item_59");
//                        AddValueToTotal(oForm, "Item_66", "Item_62");
//                        CalcPercentByIDs(oForm, "Item_49", "Item_55");
//                        CalcPercentByIDs(oForm, "Item_47", "Item_51");
//                        CalcPercentByIDs(oForm, "Item_48", "Item_53");
//                        CalcPercentByIDs(oForm, "Item_47", "Item_51");

//                        UpdateTotal(oForm);
//                    }
//                    finally
//                    {
//                        // ✅ ضمان فك التجميد حتى لو حصل خطأ
//                        oForm.Freeze(false);
//                        isLoading = false;

//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("❌ Error: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }



//        private static double GetCellDouble(SAPbouiCOM.Matrix m, string colId, int row)
//        {
//            var ed = (SAPbouiCOM.EditText)m.Columns.Item(colId).Cells.Item(row).Specific;
//            double.TryParse(ed.Value, out double d);
//            return d;
//        }

//        private static void SetCell(SAPbouiCOM.Matrix m, string colId, int row, double val)
//        {
//            var ed = (SAPbouiCOM.EditText)m.Columns.Item(colId).Cells.Item(row).Specific;
//            ed.Value = val.ToString("0.00");
//        }

//        private static bool ColumnExists(SAPbouiCOM.Matrix m, string colId)
//        {
//            try { var _ = m.Columns.Item(colId); return true; }
//            catch { return false; }
//        }



//        private bool CFLExists(ChooseFromListCollection cfls, string id)
//        {
//            try { var x = cfls.Item(id); return true; }
//            catch { return false; }
//        }
//        public void FillAllCombos(SAPbouiCOM.Form oForm)
//        {
//            SAPbouiCOM.DataTable dtContract;
//            SAPbouiCOM.DataTable dtSector;
//            SAPbouiCOM.DataTable dtExtract;

//            SAPbouiCOM.DataTable dtStatus;


//            // ---------------- 1) نوع العقد ----------------
//            try { dtContract = oForm.DataSources.DataTables.Item("dtContract"); }
//            catch { dtContract = oForm.DataSources.DataTables.Add("dtContract"); }

//            dtContract.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");

//            SAPbouiCOM.ComboBox cmbContract = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific;

//            for (int i = cmbContract.ValidValues.Count - 1; i >= 0; i--)
//                cmbContract.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            for (int i = 0; i < dtContract.Rows.Count; i++)
//            {
//                string code = dtContract.GetValue("Code", i).ToString();
//                string name = dtContract.GetValue("Name", i).ToString();
//                cmbContract.ValidValues.Add(name, "");
//            }

//            // ---------------- 2) القطاع ----------------
//            try { dtSector = oForm.DataSources.DataTables.Item("dtSector"); }
//            catch { dtSector = oForm.DataSources.DataTables.Add("dtSector"); }

//            dtSector.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");

//            SAPbouiCOM.ComboBox cmbSector = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific;

//            for (int i = cmbSector.ValidValues.Count - 1; i >= 0; i--)
//                cmbSector.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            for (int i = 0; i < dtSector.Rows.Count; i++)
//            {
//                string code = dtSector.GetValue("Code", i).ToString();
//                string name = dtSector.GetValue("Name", i).ToString();
//                cmbSector.ValidValues.Add(name, "");
//            }

//            // ---------------- 3) نوع المستخلص ----------------
//            try { dtExtract = oForm.DataSources.DataTables.Item("dtExtract"); }
//            catch { dtExtract = oForm.DataSources.DataTables.Add("dtExtract"); }

//            dtExtract.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");

//            SAPbouiCOM.ComboBox cmbExtract = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;

//            for (int i = cmbExtract.ValidValues.Count - 1; i >= 0; i--)
//                cmbExtract.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            for (int i = 0; i < dtExtract.Rows.Count; i++)
//            {
//                string code = dtExtract.GetValue("Code", i).ToString();
//                string name = dtExtract.GetValue("Name", i).ToString();
//                cmbExtract.ValidValues.Add(name, "");
//            }

//            // ---------------- 4) حالة العقد ----------------

//            //----------------- 5 الحالة----------------
//            try { dtStatus = oForm.DataSources.DataTables.Item("dtContractStatus"); }
//            catch { dtStatus = oForm.DataSources.DataTables.Add("dtContractStatus"); }
//            dtStatus.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@PHASES""");
//            SAPbouiCOM.ComboBox cmbStatus = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;

//            for (int i = cmbStatus.ValidValues.Count - 1; i >= 0; i--)
//                cmbStatus.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//            cmbStatus.ValidValues.Add("all", "");
//            for (int i = 0; i < dtStatus.Rows.Count; i++)
//            {
//                string code = dtStatus.GetValue("Code", i).ToString();
//                string name = dtStatus.GetValue("Name", i).ToString();
//                cmbStatus.ValidValues.Add(name, "");
//            }

//            // ---------------- اختيار افتراضي ----------------
//            if (dtContract.Rows.Count > 0)
//                cmbContract.Select(dtContract.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//            if (dtSector.Rows.Count > 0)
//                cmbSector.Select(dtSector.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//            if (dtExtract.Rows.Count > 0)
//                cmbExtract.Select(dtExtract.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);


//        }





//        private void OnCustomInitialize()
//        {
//            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

//            try
//            {
//                // ✅ جمّد الشاشة مرة واحدة فقط (مش لازم nested Freeze)
//                oForm.Freeze(true);

//                // ✅ تعديل حجم الفورم
//                oForm.ClientHeight += 200;

//                // ✅ Loop لتعديل العناصر
//                foreach (SAPbouiCOM.Item item in oForm.Items)
//                {
//                    switch (item.Type)
//                    {
//                        case SAPbouiCOM.BoFormItemTypes.it_STATIC:
//                        case SAPbouiCOM.BoFormItemTypes.it_EDIT:
//                        case SAPbouiCOM.BoFormItemTypes.it_COMBO_BOX:
//                            item.Height = 22;
//                            break;
//                    }
//                }

//                // ✅ إنشاء CFL بأمان (يتأكد أنه مش موجود قبل الإضافة)
//                ChooseFromListCollection oCFLs = oForm.ChooseFromLists;
//                if (!CFLExists(oCFLs, "CFL_Contract_HDR"))
//                {
//                    ChooseFromListCreationParams oCFLCreationParams =
//                        (ChooseFromListCreationParams)Program.app.CreateObject(
//                            BoCreatableObjectType.cot_ChooseFromListCreationParams);

//                    oCFLCreationParams.MultiSelection = false;
//                    oCFLCreationParams.ObjectType = "UDO_Contract1";
//                    oCFLCreationParams.UniqueID = "CFL_Contract_HDR";
//                    oCFLs.Add(oCFLCreationParams);
//                }

//                // ✅ ربط الـ CFL مع EditText
//                SAPbouiCOM.EditText oEdit = (SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific;
//                oEdit.ChooseFromListUID = "CFL_Contract_HDR";
//                oEdit.ChooseFromListAlias = "U_ContractCode";

//                // ✅ تعبئة الكومبو بعد كل شيء
//                FillAllCombos(oForm);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText(
//                    "Error in OnCustomInitialize: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
//                );
//            }
//            finally
//            {
//                // ✅ فك التجميد مرة واحدة فقط في الآخر
//                oForm.Freeze(false);
//            }
//        }





//        private SAPbouiCOM.StaticText StaticText1;
//        private SAPbouiCOM.EditText EditText1;
//        private SAPbouiCOM.StaticText StaticText2;
//        private SAPbouiCOM.EditText EditText2;
//        private SAPbouiCOM.StaticText StaticText3;
//        private SAPbouiCOM.EditText EditText3;
//        private SAPbouiCOM.StaticText StaticText4;
//        private SAPbouiCOM.EditText EditText4;
//        private SAPbouiCOM.StaticText StaticText5;
//        private SAPbouiCOM.StaticText StaticText6;
//        private SAPbouiCOM.EditText EditText6;
//        private SAPbouiCOM.StaticText StaticText7;
//        private SAPbouiCOM.EditText EditText7;
//        private SAPbouiCOM.StaticText StaticText8;
//        private SAPbouiCOM.EditText EditText8;
//        private SAPbouiCOM.StaticText StaticText9;
//        private SAPbouiCOM.EditText EditText9;
//        private SAPbouiCOM.StaticText StaticText10;
//        private SAPbouiCOM.EditText EditText10;
//        private SAPbouiCOM.StaticText StaticText11;
//        private SAPbouiCOM.StaticText StaticText12;
//        private SAPbouiCOM.EditText EditText12;
//        private SAPbouiCOM.StaticText StaticText13;
//        private SAPbouiCOM.StaticText StaticText14;
//        private SAPbouiCOM.StaticText StaticText15;
//        private SAPbouiCOM.EditText EditText15;
//        private SAPbouiCOM.StaticText StaticText16;
//        private SAPbouiCOM.EditText EditText16;
//        private SAPbouiCOM.Matrix Matrix0;
//        private SAPbouiCOM.EditText EditText17;
//        private SAPbouiCOM.StaticText StaticText17;
//        private EditText EditText0;
//        private EditText EditText18;










//        // 🧹 ممكن كمان تفضي الـ Matrix لو عندك (اختياري)


//        // 💬 إشعار للمستخدم (اختياري)

//        private void ClearExtractValues(SAPbouiCOM.Form oForm)
//        {
//            // قائمة كل الـ Items اللي ممكن تتصفّر
//            string[] itemIds = new string[]
//            {
//        "Item_43","Item_45","Item_51","Item_53","Item_55",
//        "Item_66","Item_59","Item_61","Item_64",
//        "Item_29","Item_46","Item_47","Item_48","Item_49",
//        "Item_67","Item_35","Item_62","Item_68"
//            };

//            foreach (string id in itemIds)
//            {
//                try
//                {
//                    if (oForm.Items != null && oForm.Items.Item(id) != null)
//                    {
//                        var edit = (SAPbouiCOM.EditText)oForm.Items.Item(id).Specific;
//                        edit.Value = string.Empty;
//                    }
//                }
//                catch
//                {
//                    // تجاهل أي عنصر غير موجود على الفورم
//                    continue;
//                }
//            }

//            // 🧹 ممكن كمان تفضي الـ Matrix لو عندك (اختياري)


//            // 💬 إشعار للمستخدم (اختياري)
//            SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
//                "تم تصفير بيانات المستخلص بنجاح.",
//                SAPbouiCOM.BoMessageTime.bmt_Short,
//                SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
//        }

//        // ----------------------------------------------------------
//        // 📦 Function: بعد اختيار كود العقد من الـ CFL
//        // ----------------------------------------------------------


//        private bool isLoading = false;
//        private void EditText3_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form form = (SAPbouiCOM.Form)Program.app.Forms.Item(pVal.FormUID);

//            // ⚠️ المتغيرات المحلية لحفظ كل القيم المهمة
//            string contractCode = "";
//            string contractorCode = "";
//            string contractorName = "";
//            string workType = "";
//            string contractDate = "";
//            string contractValue = "";
//            string periodFrom = "";
//            string periodTo = "";
//            string contractType = "";
//            string sector = "";
//            string extractType = "";
//            string projectName = "";
//            string projectNo = "";
//            string region = "";
//            string unitNum = "";

//            try
//            {
//                var cfl = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
//                if (cfl.SelectedObjects == null || cfl.SelectedObjects.Rows.Count == 0) return;

//                SAPbouiCOM.DataTable dt = cfl.SelectedObjects;

//                ClearExtractCombo();
//                // ⚡ انسخ القيم المهمة فورًا من الـ DataTable المؤقتة إلى المتغيرات المحلية
//                contractCode = dt.GetValue("U_ContractCode", 0).ToString();
//                contractorCode = dt.GetValue("U_ContractorCode", 0).ToString();
//                contractorName = dt.GetValue("U_ContractorName", 0).ToString();
//                workType = dt.GetValue("U_WorkType", 0).ToString();
//                contractDate = Convert.ToDateTime(dt.GetValue("U_ContractDate", 0)).ToString("yyyyMMdd");
//                contractValue = dt.GetValue("U_ContractValue", 0).ToString();
//                periodFrom = Convert.ToDateTime(dt.GetValue("U_PeriodFrom", 0)).ToString("yyyyMMdd");
//                periodTo = Convert.ToDateTime(dt.GetValue("U_PeriodTo", 0)).ToString("yyyyMMdd");
//                contractType = dt.GetValue("U_ContractType", 0).ToString();
//                sector = dt.GetValue("U_Sector", 0).ToString();
//                extractType = dt.GetValue("U_ExtractType", 0).ToString();
//                projectName = dt.GetValue("U_ProjectName", 0).ToString();
//                projectNo = dt.GetValue("U_ProjectNo", 0).ToString();
//                region = dt.GetValue("U_Region", 0).ToString();
//                unitNum = dt.GetValue("U_UnitNum", 0).ToString();

//                isLoading = true;

//                // ✅ جمد الفورم لتجنب الوميض والـ glitch
//                form.Freeze(true);

//                // ✅ تصفير الحقول
//                ClearExtractValues(form);

//                // ✅ تعبئة بيانات الهيدر باستخدام المتغيرات المحلية
//                FillHeaderFields(
//                    form,
//                    contractCode,
//                    contractorCode,
//                    contractorName,
//                    workType,
//                    contractDate,
//                    contractValue,
//                    periodFrom,
//                    periodTo,
//                    contractType,
//                    sector,
//                    extractType,
//                    projectName,
//                    projectNo,
//                    region,
//                    unitNum
//                );

//                // ✅ تحقق من وجود مستخلصات مرتبطة بالعقد
//                bool hasExtract = CheckIfExtractExists(contractCode);

//                if (hasExtract)
//                {
//                    // 🔹 تعبئة المستخلصات واختيار آخر مستخلص
//                    string lastExtractDocNum = FillExtractCombo(contractCode);

//                    // 🔹 تعبئة الماتريكس باستخدام آخر مستخلص
//                    FillMatrixIfExtractExists(form, contractCode, lastExtractDocNum);
//                    LoadExtractValuesToForm(form, contractCode, lastExtractDocNum);
//                    SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)form.Items.Item("Item_37").Specific;
//                    form.Items.Item("Item_37").Enabled = true;
//                    btn.Select("all", SAPbouiCOM.BoSearchKey.psk_ByValue);
//                    SAPbouiCOM.ComboBox btn2 = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
//                    form.Items.Item("Item_41").Enabled = true;

//                    Program.app.SetStatusBarMessage(
//                        $"✔️ تم العثور على مستخلصات للعقد {contractCode} - آخر مستخلص رقم {lastExtractDocNum}",
//                        SAPbouiCOM.BoMessageTime.bmt_Short, false);
//                }
//                else
//                {
//                    // 🔹 لا توجد مستخلصات حالية، نبدأ من العقد الأصلي

//                    FillMatrix(form, contractCode);


//                    SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)form.Items.Item("Item_37").Specific;


//                    form.Items.Item("Item_37").Enabled = false;

//                    SAPbouiCOM.ComboBox btn2 = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;

//                    form.Items.Item("Item_41").Enabled = false;
//                    // ✅ قبل الإضافة، تأكد إن القيمة مش موجودة بالفعل
//                    SAPbouiCOM.Button btn3 = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
//                    form.Items.Item("Item_0").Enabled = true;

//                    Program.app.SetStatusBarMessage(
//                        $"ℹ️ لا توجد مستخلصات حالية للعقد {contractCode}",
//                        SAPbouiCOM.BoMessageTime.bmt_Short, false);
//                }
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//            finally
//            {
//                // ✅ افك التجميد دايمًا
//                form.Freeze(false);
//                isLoading = false;
//            }
//        }






//        // 🔹 فحص إذا كان DataTable يحتوي على عمود معين






//        // ----------------------------------------------------------
//        // 📋 تعبئة بيانات الهيدر
//        // ----------------------------------------------------------
//        private void FillHeaderFields(
//    SAPbouiCOM.Form form,
//    string contractCode,
//    string contractorCode,
//    string contractorName,
//    string workType,
//    string contractDate,
//    string contractValue,
//    string periodFrom,
//    string periodTo,
//    string contractType,
//    string sector,
//    string extractType,
//    string projectName,
//    string projectNo,
//    string region,
//    string unitNum)
//        {
//            try
//            {
//                // EditTexts
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific).Value = contractCode;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_21").Specific).Value = contractorCode;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_3").Specific).Value = contractorName;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_5").Specific).Value = workType;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_9").Specific).Value = contractDate;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_33").Specific).Value = contractValue;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_13").Specific).Value = periodFrom;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_15").Specific).Value = periodTo;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_31").Specific).Value = projectName;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_25").Specific).Value = projectNo;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_17").Specific).Value = region;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_19").Specific).Value = unitNum;

//                // ComboBoxes
//                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_38").Specific)
//                    .Select(contractType, SAPbouiCOM.BoSearchKey.psk_ByValue);

//                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_39").Specific)
//                    .Select(sector, SAPbouiCOM.BoSearchKey.psk_ByValue);

//                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_40").Specific)
//                    .Select(extractType, SAPbouiCOM.BoSearchKey.psk_ByValue);
//            }
//            catch
//            {
//                // تجاهل أي خطأ لو العناصر مش موجودة على الفورم
//            }
//        }


//        // ----------------------------------------------------------
//        // 📊 تعبئة الماتريكس من العقد
//        // ----------------------------------------------------------
//        private void FillMatrix(SAPbouiCOM.Form form, string docEntry)
//        {
//            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)form.Items.Item("Item_34").Specific;
//            oMatrix.Clear();

//            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery($@"
//    SELECT 
//        ""U_ItemCode"", 
//        ""U_Description"", 
//        ""U_Quantity"", 
//        ""U_Price"", 
//        ""U_Phase"", 
//        ""U_Notes""
//    FROM ""@CONTRACT1_LINES"" 
//    WHERE ""U_ContractCode"" = '{docEntry}'
//");


//            int row = 1;
//            while (!rs.EoF)
//            {
//                oMatrix.AddRow();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Description").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Quantity").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Notes").Value.ToString();
//                SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific;

//                // clear old values
//                for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
//                    cmbPhase.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//                SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                string sqlPhase = $@"SELECT ""Code"", ""Name"" FROM ""@PHASES"" ";
//                rsPhase.DoQuery(sqlPhase);

//                while (!rsPhase.EoF)
//                {
//                    string code = rsPhase.Fields.Item("Code").Value.ToString();
//                    string name = rsPhase.Fields.Item("Name").Value.ToString();
//                    cmbPhase.ValidValues.Add(name, "");
//                    rsPhase.MoveNext();
//                }

//                ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
//     .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);


//                row++;
//                rs.MoveNext();
//            }

//            oMatrix.AutoResizeColumns();
//        }

//        // ----------------------------------------------------------
//        // 🔎 تحقق من وجود مستخلصات
//        // ----------------------------------------------------------
//        private bool CheckIfExtractExists(string contractCode)
//        {
//            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery($@"SELECT COUNT(*) AS Cnt FROM ""@EXTRACTOR_HDR"" WHERE ""U_ContractCode"" = '{contractCode}'");
//            return Convert.ToInt32(rs.Fields.Item("Cnt").Value) > 0;
//        }

//        // ----------------------------------------------------------
//        // 🧾 تعبئة ComboBox برقم المستخلصات
//        // ----------------------------------------------------------
//        private string FillExtractCombo(string contractCode)
//        {
//            var combo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_41").Specific;

//            // 🔹 تفريغ القيم القديمة
//            for (int i = combo.ValidValues.Count - 1; i >= 0; i--)
//                combo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            // 🔹 إضافة خيار "عمل مستخلص جديد" أولاً
//            combo.ValidValues.Add("NEW", "عمل مستخلص جديد");

//            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery($@"
//        SELECT ""U_QuotationNum"" 
//        FROM ""@EXTRACTOR_HDR"" 
//        WHERE ""U_ContractCode"" = '{contractCode}' 
//        ORDER BY ""U_QuotationNum""
//    ");

//            string lastDocNum = null;

//            while (!rs.EoF)
//            {
//                string docNum = rs.Fields.Item("U_QuotationNum").Value.ToString();
//                combo.ValidValues.Add(docNum, docNum);
//                lastDocNum = docNum;
//                rs.MoveNext();
//            }

//            // 🔹 تحديد آخر مستخلص موجود تلقائيًا إذا وجد، وإلا تحديد "عمل مستخلص جديد"
//            if (!string.IsNullOrEmpty(lastDocNum))
//                combo.Select("NEW", SAPbouiCOM.BoSearchKey.psk_ByValue);
//            else
//                combo.Select("NEW", SAPbouiCOM.BoSearchKey.psk_ByValue);

//            return lastDocNum; // ✅ يرجع آخر رقم مستخلص لو حبيت تستخدمه لاحقًا
//        }


//        // ----------------------------------------------------------
//        // 🧹 تنظيف ComboBox لو مفيش مستخلصات
//        // ----------------------------------------------------------
//        private void ClearExtractCombo()
//        {
//            var combo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_41").Specific;
//            this.UIAPIRawForm.Update();
//            for (int i = combo.ValidValues.Count - 1; i >= 0; i--)
//                combo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//        }

//        // ----------------------------------------------------------
//        // 📦 تعبئة الماتريكس لو في مستخلص
//        // ----------------------------------------------------------
//        public static int GetLastExtractNumber(string contractCode)
//        {
//            int lastNum = 0;

//            try
//            {
//                // Create recordset
//                SAPbobsCOM.Recordset oRec = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                string sql = $@"
//            SELECT TOP 1 H.""U_QuotationNum""
//            FROM ""@EXTRACTOR_HDR"" H
//            WHERE H.""U_ContractCode"" = '{contractCode}'
//            ORDER BY CAST(H.""U_QuotationNum"" AS INT) DESC
//        ";

//                oRec.DoQuery(sql);

//                if (!oRec.EoF)
//                    lastNum = Convert.ToInt32(oRec.Fields.Item(0).Value);

//                System.Runtime.InteropServices.Marshal.ReleaseComObject(oRec);
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
//                    "Error getting last Extract Number: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }

//            return lastNum;
//        }

//        private void FillMatrixIfExtractExists(SAPbouiCOM.Form form, string contractCode, string extractDocNum, bool all = false)
//        {
//            try
//            {
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)form.Items.Item("Item_34").Specific;
//                oMatrix.Clear();

//                SAPbobsCOM.Recordset rs =
//                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                // لو اسم العمود مختلف، بدّله هنا مثلاً بـ U_ExtractNum

//                string sql = $@"
//        SELECT  
//            L.""LineId"",  
//            L.""U_ItemCode"",  
//            L.""U_Description"",  
//            L.""U_Quantity"",  
//            L.""U_Price"",  
//            L.""U_LineTotal"",  
//            L.""U_ProgressPersent"",  
//            L.""U_PrevousQty"",  
//            L.""U_PresentQty"",  
//            L.""U_Phase"",
//            L.""U_totalQty"",  
//            L.""U_RemainingQty"",  
//            L.""U_Note"",
//            H.""U_Totalextractvalue""
//        FROM ""@EXTRACTOR_LINES"" L
//        INNER JOIN ""@EXTRACTOR_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
//        WHERE H.""U_ContractCode"" = '{contractCode}'
//          AND H.""U_QuotationNum"" = '{extractDocNum}'
//        ORDER BY L.""LineId"" ";

//                rs.DoQuery(sql);

//                int row = 1;
//                while (!rs.EoF)
//                {
//                    oMatrix.AddRow();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Description").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Quantity").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(row).Specific).Value = rs.Fields.Item("U_PresentQty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value = rs.Fields.Item("U_RemainingQty").Value.ToString();
//                    if (all == true)
//                    {

//                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ProgressPersent").Value.ToString();
//                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(row).Specific).Value = rs.Fields.Item("U_totalQty").Value.ToString();
//                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(row).Specific).Value = rs.Fields.Item("U_LineTotal").Value.ToString();
//                    }
//                    SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific;
//                    for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
//                        cmbPhase.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//                    SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                    string sqlPhase = $@"SELECT ""Code"", ""Name"" FROM ""@PHASES"" ";
//                    rsPhase.DoQuery(sqlPhase);

//                    while (!rsPhase.EoF)
//                    {
//                        string code = rsPhase.Fields.Item("Code").Value.ToString();
//                        string name = rsPhase.Fields.Item("Name").Value.ToString();
//                        cmbPhase.ValidValues.Add(name, "");
//                        rsPhase.MoveNext();
//                    }
//                    ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
//     .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Note").Value.ToString();
//                    row++;
//                    rs.MoveNext();
//                }

//                oMatrix.AutoResizeColumns();
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error while filling extract matrix: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }


//        // ----------------------------------------------------------
//        // 🧹 Function: تنظيف ComboBox لو مفيش مستخلصات
//        // ----------------------------------------------------------

//        private Button Button0;




//        private static void LoadExtractValuesToForm(SAPbouiCOM.Form oForm, string contractCode, string extractNumber, bool all = false)
//        {
//            try
//            {
//                // 1️⃣ نجهز الكويري اللي تجيب المستخلص المطلوب
//                string sql = $@"
//            SELECT TOP 1 *
//            FROM ""@EXTRACTOR_HDR""
//            WHERE ""U_ContractCode"" = '{contractCode}'
//              AND ""U_QuotationNum"" = '{extractNumber}'";

//                SAPbobsCOM.Recordset oRec =
//                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//                oRec.DoQuery(sql);

//                // 2️⃣ لو فيه نتيجة
//                if (!oRec.EoF)
//                {
//                    if (all == true)
//                    {

//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_43").Specific).Value = oRec.Fields.Item("U_ExtractDiscount").Value.ToString(); // خصم
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_45").Specific).Value = oRec.Fields.Item("U_Pure").Value.ToString();             // صافي
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_51").Specific).Value = oRec.Fields.Item("U_WorkInsuresDiscount").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_53").Specific).Value = oRec.Fields.Item("U_Insures").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_55").Specific).Value = oRec.Fields.Item("U_DepositDiscount").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific).Value = oRec.Fields.Item("U_Others").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_59").Specific).Value = oRec.Fields.Item("U_Taxes").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_61").Specific).Value = oRec.Fields.Item("U_DetcationPrevuosDeposit").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific).Value = oRec.Fields.Item("U_TotalSettlement").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific).Value = oRec.Fields.Item("U_PurePaymentCertficate").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_29").Specific).Value = oRec.Fields.Item("U_ExtractDiscPers").Value.ToString(); // نسبة الخصم
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_46").Specific).Value = oRec.Fields.Item("U_PurePers").Value.ToString();        // نسبة الصافي
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_47").Specific).Value = oRec.Fields.Item("U_WorkInsDiscPers").Value.ToString(); // نسبة تأمين الأعمال
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_48").Specific).Value = oRec.Fields.Item("U_InsuresPersent").Value.ToString();  // نسبة التأمين
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_49").Specific).Value = oRec.Fields.Item("U_DepositDiscPers").Value.ToString(); // نسبة خصم العربون
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_67").Specific).Value = oRec.Fields.Item("U_TaxesPers").Value.ToString();       // نسبة الضرائب
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_68").Specific).Value = oRec.Fields.Item("U_PrevDepositPers").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific).Value = oRec.Fields.Item("U_Totalextractvalue").Value.ToString();
//                    }



//                    ((SAPbouiCOM.EditText)oForm.Items.Item("Item_23").Specific).Value = oRec.Fields.Item("U_TotalPurePaymentCertficate").Value.ToString();
//                    // نسبة العربون السابق

//                    Program.app.StatusBar.SetText(
//                        $"تم تحميل بيانات المستخلص {extractNumber} من العقد {contractCode} ✅",
//                        SAPbouiCOM.BoMessageTime.bmt_Short,
//                        SAPbouiCOM.BoStatusBarMessageType.smt_Success);
//                }
//                else
//                {
//                    Program.app.StatusBar.SetText(
//                        $"لم يتم العثور على مستخلص رقم {extractNumber} في العقد {contractCode} ⚠️",
//                        SAPbouiCOM.BoMessageTime.bmt_Short,
//                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
//                }
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText(
//                    $"خطأ أثناء تحميل بيانات المستخلص: {ex.Message}",
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }


//        public static void SaveExtract(SAPbouiCOM.Form oForm)
//        {
//            CompanyService oCmpSrv = null;
//            GeneralService oGeneralService = null;

//            try
//            {
//                if (!ValidateSaveData(oForm)) return;

//                oCmpSrv = Program.company.GetCompanyService();
//                oGeneralService = oCmpSrv.GetGeneralService("UDO_EXTRACTOR");
//                GeneralData oGeneralData = (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

//                // --- 2️⃣ Header Fields ---
//                string contractorCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_21").Specific).Value.Trim();
//                string contractorName = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_3").Specific).Value.Trim();
//                string workType = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_5").Specific).Value.Trim();
//                string contractDate = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_9").Specific).Value.Trim();
//                string contractCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();
//                string contractValue = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_33").Specific).Value.Trim();
//                string periodFrom = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_13").Specific).Value.Trim();
//                string periodTo = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_15").Specific).Value.Trim();
//                string projectName = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_31").Specific).Value.Trim();
//                string quotationNum = GetLastExtractNumber(contractCode).ToString();
//                string projectNo = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_25").Specific).Value.Trim();
//                string region = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_17").Specific).Value.Trim();
//                string unitNum = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_19").Specific).Value.Trim();

//                // ComboBoxes (get Value)
//                string contractType = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).Value;
//                string sector = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).Value;
//                string extractType = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).Value;

//                // بيانات المستخلص
//                string discount_payment = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_43").Specific).Value.Trim();
//                string pure = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_45").Specific).Value.Trim();
//                string insurework = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_51").Specific).Value.Trim();
//                string insure = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_53").Specific).Value.Trim();
//                string deposit = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_55").Specific).Value.Trim();
//                string taxes = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_59").Specific).Value.Trim();
//                string prevos = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_61").Specific).Value.Trim();
//                string settle = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific).Value.Trim();
//                string pure_payment = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific).Value.Trim();
//                string other = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific).Value.Trim();

//                double totalPurePaymentCertficate =
//                    double.TryParse(((SAPbouiCOM.EditText)oForm.Items.Item("Item_23").Specific).Value.Trim(), out double val1) ? val1 : 0;

//                // نسب الخصومات
//                string discount_paymentPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_29").Specific).Value.Trim();
//                string purePersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_46").Specific).Value.Trim();
//                string insureworkPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_47").Specific).Value.Trim();
//                string insurePersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_48").Specific).Value.Trim();
//                string depositPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_49").Specific).Value.Trim();
//                string taxesPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_67").Specific).Value.Trim();
//                string prevosPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_68").Specific).Value.Trim();

//                // 🧩 Assign values safely to UDO properties (Updated field names)
//                if (double.TryParse(discount_payment, out double v1))
//                    oGeneralData.SetProperty("U_ExtDisc", v1);  // ⬅️ كان U_ExtractDiscount

//                if (double.TryParse(pure, out double v2))
//                    oGeneralData.SetProperty("U_Pure", v2);

//                if (double.TryParse(insurework, out double v3))
//                    oGeneralData.SetProperty("U_WorkInsDisc", v3);  // ⬅️ كان U_WorkInsuresDiscount

//                if (double.TryParse(insure, out double v4))
//                    oGeneralData.SetProperty("U_Insures", v4);

//                if (double.TryParse(deposit, out double v5))
//                    oGeneralData.SetProperty("U_DepositDisc", v5);  // ⬅️ كان U_DepositDiscount

//                if (double.TryParse(other, out double v6))
//                    oGeneralData.SetProperty("U_Others", v6);

//                if (double.TryParse(taxes, out double v7))
//                    oGeneralData.SetProperty("U_Taxes", v7);

//                if (double.TryParse(prevos, out double v8))
//                    oGeneralData.SetProperty("U_PrevDep", v8);  // ⬅️ كان U_DetcationPrevuosDeposit

//                if (double.TryParse(settle, out double v9))
//                    oGeneralData.SetProperty("U_TotalSet", v9);  // ⬅️ كان U_TotalSettlement

//                if (double.TryParse(pure_payment, out double v10))
//                    oGeneralData.SetProperty("U_PurePay", v10);  // ⬅️ كان U_PurePaymentCertficate

//                if (double.TryParse(discount_paymentPersent, out double v11))
//                    oGeneralData.SetProperty("U_ExtDiscP", v11);  // ⬅️ كان U_ExtractDiscPers

//                if (double.TryParse(purePersent, out double v12))
//                    oGeneralData.SetProperty("U_PurePer", v12);  // ⬅️ كان U_PurePers

//                if (double.TryParse(insureworkPersent, out double v13))
//                    oGeneralData.SetProperty("U_WorkDiscP", v13);  // ⬅️ كان U_WorkInsDiscPers

//                if (double.TryParse(insurePersent, out double v14))
//                    oGeneralData.SetProperty("U_InsurePer", v14);  // ⬅️ كان U_InsuresPersent

//                if (double.TryParse(depositPersent, out double v15))
//                    oGeneralData.SetProperty("U_DepDiscP", v15);  // ⬅️ كان U_DepositDiscPers

//                if (double.TryParse(taxesPersent, out double v16))
//                    oGeneralData.SetProperty("U_TaxPer", v16);  // ⬅️ كان U_TaxesPers

//                if (double.TryParse(prevosPersent, out double v17))
//                    oGeneralData.SetProperty("U_PrevDepP", v17);  // ⬅️ كان U_PrevDepositPers

//                oGeneralData.SetProperty("U_TotalPure", totalPurePaymentCertficate + v10);  // ⬅️ كان U_TotalPurePaymentCertficate

//                // --- 3️⃣ Set Header Properties (Updated field names) ---
//                oGeneralData.SetProperty("U_ContrCode", contractorCode);  // ⬅️ كان U_ContractorCode
//                oGeneralData.SetProperty("U_ContrName", contractorName);  // ⬅️ كان U_ContractorName
//                oGeneralData.SetProperty("U_WorkType", workType);
//                oGeneralData.SetProperty("U_ContrNo", contractCode);  // ⬅️ كان U_ContractCode
//                oGeneralData.SetProperty("U_ProjName", projectName);  // ⬅️ كان U_ProjectName
//                oGeneralData.SetProperty("U_ContrType", contractType);  // ⬅️ كان U_ContractType
//                oGeneralData.SetProperty("U_Sector", sector);
//                oGeneralData.SetProperty("U_ExtType", extractType);  // ⬅️ كان U_ExtractType
//                oGeneralData.SetProperty("U_Region", region);
//                oGeneralData.SetProperty("U_UnitNo", unitNum);  // ⬅️ كان U_UnitNum

//                if (double.TryParse(contractValue, out double cValue))
//                    oGeneralData.SetProperty("U_ContrValue", cValue);  // ⬅️ كان U_ContractValue

//                int q = 0;
//                int.TryParse(quotationNum, out q);
//                q = q + 1;
//                oGeneralData.SetProperty("U_QuoteNum", q);  // ⬅️ كان U_QuotationNum

//                if (int.TryParse(projectNo, out int pNo))
//                    oGeneralData.SetProperty("U_ProjNo", pNo);  // ⬅️ كان U_ProjectNo

//                if (DateTime.TryParseExact(contractDate, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime cd))
//                    oGeneralData.SetProperty("U_ContrDate", cd);  // ⬅️ كان U_ContractDate

//                if (DateTime.TryParseExact(periodFrom, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pf))
//                    oGeneralData.SetProperty("U_PerFrom", pf);  // ⬅️ كان U_PeriodFrom

//                if (DateTime.TryParseExact(periodTo, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pt))
//                    oGeneralData.SetProperty("U_PerTo", pt);  // ⬅️ كان U_PeriodTo

//                // --- 4️⃣ Matrix Lines (Updated field names) ---
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                GeneralDataCollection oChildren = oGeneralData.Child("EXTRACTOR_LINES");

//                double totalExtractValue = 0.0;

//                for (int i = 1; i <= oMatrix.RowCount; i++)
//                {
//                    string itemCode = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(i).Specific).Value.Trim();
//                    if (string.IsNullOrWhiteSpace(itemCode)) continue;

//                    string desc = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(i).Specific).Value.Trim();
//                    string note = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(i).Specific).Value.Trim();
//                    double qty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(i).Specific).Value);
//                    double price = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(i).Specific).Value);
//                    double presQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_6").Cells.Item(i).Specific).Value);

//                    double prevQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_5").Cells.Item(i).Specific).Value);
//                    double percent = ParseDouble(((EditText)oMatrix.Columns.Item("Col_0").Cells.Item(i).Specific).Value);

//                    // الحسابات
//                    double lineTotal = ParseDouble(((EditText)oMatrix.Columns.Item("Col_8").Cells.Item(i).Specific).Value);
//                    double totalQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_7").Cells.Item(i).Specific).Value);
//                    double remQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_10").Cells.Item(i).Specific).Value);

//                    totalExtractValue += lineTotal;

//                    var phaseCombo = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(i).Specific;
//                    string phase = phaseCombo.Selected?.Value ?? "";

//                    GeneralData oChild = oChildren.Add();
//                    oChild.SetProperty("U_ContrCode", contractCode);  // ⬅️ كان U_ContractCode
//                    oChild.SetProperty("U_ItemCode", itemCode);
//                    oChild.SetProperty("U_Desc", desc);  // ⬅️ كان U_Description
//                    oChild.SetProperty("U_Qty", qty);  // ⬅️ كان U_Quantity
//                    oChild.SetProperty("U_Price", price);
//                    oChild.SetProperty("U_PresQty", presQty);  // ⬅️ كان U_PresentQty
//                    oChild.SetProperty("U_PrevQty", prevQty);  // ⬅️ كان U_PrevousQty
//                    oChild.SetProperty("U_Progress", percent);  // ⬅️ كان U_ProgressPersent
//                    oChild.SetProperty("U_LineTotal", lineTotal);
//                    oChild.SetProperty("U_TotalQty", totalQty);  // ⬅️ كان U_totalQty
//                    oChild.SetProperty("U_RemQty", remQty);  // ⬅️ كان U_RemainingQty
//                    oChild.SetProperty("U_Phase", phase);
//                    oChild.SetProperty("U_Note", note);
//                }

//                oGeneralData.SetProperty("U_TotalExt", totalExtractValue);  // ⬅️ كان U_Totalextractvalue
//                ((SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific).Value = totalExtractValue.ToString();

//                // --- 5️⃣ Save ---
//                oGeneralService.Add(oGeneralData);

//                Program.app.StatusBar.SetText("✅ تم الحفظ بنجاح", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Success);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("❌ خطأ في الحفظ: " + ex.Message, BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Error);
//                LogError("SaveExtract", ex);
//            }
//            finally
//            {
//                SafeReleaseCOMObject(oGeneralService);
//                SafeReleaseCOMObject(oCmpSrv);
//            }
//        }

//        // Helper method for validation
//        private static bool ValidateSaveData(SAPbouiCOM.Form oForm)
//        {
//            try
//            {
//                string contractCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();
//                if (string.IsNullOrWhiteSpace(contractCode))
//                {
//                    Program.app.StatusBar.SetText("❗ كود العقد مطلوب", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Warning);
//                    return false;
//                }
//                return true;
//            }
//            catch
//            {
//                return false;
//            }
//        }

//        // Helper method for logging
//        private static void LogError(string methodName, Exception ex)
//        {
//            // Add your logging implementation here
//            System.Diagnostics.Debug.WriteLine($"Error in {methodName}: {ex.Message}");
//        }

//        // Helper method to release COM objects
//        private static void SafeReleaseCOMObject(object comObject)
//        {
//            try
//            {
//                if (comObject != null)
//                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObject);
//            }
//            catch
//            {
//                // Ignore release errors
//            }
//        }

//        // Helper function for parsing doubles

//        // Helper function


//        private static double ParseDouble(string value)
//        {
//            double.TryParse(value, out double result);
//            return result;
//        }


//        public static void SaveExtract2(Form oForm)
//        {
//            try
//            {
//                // Get Company Service
//                CompanyService oCmpSrv = Program.company.GetCompanyService();
//                GeneralService oGeneralService = oCmpSrv.GetGeneralService("UDO_EXTRACTORS");
//                GeneralData oGeneralData = (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

//                // ---------------- Header من EditText ----------------
//                // ---------------- Header من EditText ----------------
//                string contractorCode = ((EditText)oForm.Items.Item("Item_21").Specific).Value.Trim(); // كود المقاول
//                string contractorName = ((EditText)oForm.Items.Item("Item_3").Specific).Value.Trim();  // اسم المقاول
//                string workType = ((EditText)oForm.Items.Item("Item_5").Specific).Value.Trim();  // نوع العمل
//                string contractDate = ((EditText)oForm.Items.Item("Item_9").Specific).Value.Trim();  // تاريخ العقد
//                string contractCode = ((EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();  // كود العقد
//                string contractValue = ((EditText)oForm.Items.Item("Item_33").Specific).Value.Trim(); // قيمة العقد
//                string periodFrom = ((EditText)oForm.Items.Item("Item_13").Specific).Value.Trim(); // من
//                string periodTo = ((EditText)oForm.Items.Item("Item_15").Specific).Value.Trim(); // إلى
//                string projectName = ((EditText)oForm.Items.Item("Item_31").Specific).Value.Trim(); // اسم المشروع
//                string extractType = ((EditText)oForm.Items.Item("Item_29").Specific).Value.Trim(); // نوع المستخلص

//                // الحقول اللي ناقصة
//                string contractType = ((EditText)oForm.Items.Item("Item_23").Specific).Value.Trim(); // نوع العقد
//                string sector = ((EditText)oForm.Items.Item("Item_27").Specific).Value.Trim(); // القطاع
//                string quotationNum = ((EditText)oForm.Items.Item("Item_11").Specific).Value.Trim(); // رقم العرض
//                string projectNo = ((EditText)oForm.Items.Item("Item_25").Specific).Value.Trim(); // رقم المشروع
//                string region = ((EditText)oForm.Items.Item("Item_17").Specific).Value.Trim(); // المنطقة
//                string unitNum = ((EditText)oForm.Items.Item("Item_19").Specific).Value.Trim(); // رقم الوحدة

//                // Set properties in Header UDO
//                oGeneralData.SetProperty("U_ContractorCode", contractorCode);
//                oGeneralData.SetProperty("U_ContractorName", contractorName);
//                oGeneralData.SetProperty("U_ContractorName", contractorName);
//                oGeneralData.SetProperty("U_WorkType", workType);

//                // التواريخ: لو عايز تسجلها كـ DateTime
//                // Contractor Code (Text)
//                oGeneralData.SetProperty("U_ContractorCode", contractorCode);

//                // Contract Value (Numeric)
//                if (!string.IsNullOrWhiteSpace(contractValue))
//                    oGeneralData.SetProperty("U_ContractValue", ParseDouble(contractValue));


//                // Contract Date (Date)
//                if (!string.IsNullOrWhiteSpace(contractDate))
//                {
//                    DateTime dt = DateTime.ParseExact(contractDate, "yyyyMMdd", null);
//                    oGeneralData.SetProperty("U_ContractDate", dt);
//                }

//                // Period From (Date)
//                if (!string.IsNullOrWhiteSpace(periodFrom))
//                {
//                    DateTime dtFrom = DateTime.ParseExact(periodFrom, "yyyyMMdd", null);
//                    oGeneralData.SetProperty("U_PeriodFrom", dtFrom);
//                }

//                // Period To (Date)
//                if (!string.IsNullOrWhiteSpace(periodTo))
//                {
//                    DateTime dtTo = DateTime.ParseExact(periodTo, "yyyyMMdd", null);
//                    oGeneralData.SetProperty("U_PeriodTo", dtTo);
//                }



//                oGeneralData.SetProperty("U_ContractCode", contractCode);
//                oGeneralData.SetProperty("U_ProjectName", projectName);
//                oGeneralData.SetProperty("U_ExtractType", extractType);

//                // الحقول اللي ناقصة
//                oGeneralData.SetProperty("U_ContractType", contractType);
//                oGeneralData.SetProperty("U_Sector", sector);




//                oGeneralData.SetProperty("U_QuotationNum", 1);
//                int p = 0;
//                int.TryParse(projectNo, out p);
//                oGeneralData.SetProperty("U_ProjectNo", p);
//                oGeneralData.SetProperty("U_Region", region);
//                oGeneralData.SetProperty("U_UnitNum", unitNum);


//                // ---------------- Lines من Matrix ----------------
//                Matrix oMatrix = (Matrix)oForm.Items.Item("Item_34").Specific; // الماتريكس
//                GeneralDataCollection oChildren = oGeneralData.Child("EXTRACTORS_LINES");

//                double totalExtractValue = 0.0;

//                for (int i = 1; i <= oMatrix.RowCount; i++)
//                {
//                    string itemCode = ((EditText)oMatrix.Columns.Item("Col_1").Cells.Item(i).Specific).Value.Trim(); // كود البند
//                    if (string.IsNullOrWhiteSpace(itemCode))
//                        continue;

//                    string desc = ((EditText)oMatrix.Columns.Item("Col_4").Cells.Item(i).Specific).Value.Trim(); // الوصف
//                    double qty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_2").Cells.Item(i).Specific).Value); // الكمية
//                    double price = ParseDouble(((EditText)oMatrix.Columns.Item("Col_3").Cells.Item(i).Specific).Value); // السعر

//                    // لو عندك أعمدة تانية زي نسبة إنجاز / كمية سابقة / حالية ضيفهم هنا بنفس الطريقة
//                    double prevQty = 0;
//                    double presQty = ParseDouble(((EditText)oMatrix.Columns.Item("Col_6").Cells.Item(i).Specific).Value); ;
//                    double percent = (qty - presQty) / qty; // مؤقتاً 100% لو مفيش عمود

//                    // الحسابات
//                    double lineTotal = presQty * price;

//                    double totalQty = qty - (presQty + prevQty);
//                    totalExtractValue += lineTotal;
//                    double remQty = qty - presQty;

//                    GeneralData oChild = oChildren.Add();
//                    oChild.SetProperty("U_ItemCode", itemCode);
//                    oChild.SetProperty("U_Description", desc);
//                    oChild.SetProperty("U_Quantity", qty);
//                    oChild.SetProperty("U_Price", price);
//                    oChild.SetProperty("U_ProgressPersent", percent);
//                    oChild.SetProperty("U_PrevousQty", prevQty);
//                    oChild.SetProperty("U_PresentQty", presQty);
//                    oChild.SetProperty("U_totalQty", totalQty);
//                    oChild.SetProperty("U_LineTotal", lineTotal);
//                    oChild.SetProperty("U_RemainingQty", remQty);
//                    oChild.SetProperty("U_ContractCode", contractCode);
//                    oChild.SetProperty("U_Note", contractCode);
//                    oChild.SetProperty("U_Phase", contractCode);
//                }

//                // إجمالي المستخلص
//                oGeneralData.SetProperty("U_Totalextractvalue", totalExtractValue);
//                ;

//                // ---------------- Save ----------------
//                oGeneralService.Add(oGeneralData);
//                ((EditText)oForm.Items.Item("Item_35").Specific).Value = totalExtractValue.ToString();

//                Program.app.StatusBar.SetText("✅ تم الحفظ بنجاح", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Success);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("❌ خطأ في الحفظ: " + ex.Message, BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Error);
//            }
//        }




//        private void Button0_ClickBefore(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;
//            isLoading = true;

//            SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);
//            oForm.Freeze(true);
//            try
//            {

//                // استدعاء كود الحفظ اللي عملناه
//                SaveExtract(oForm);
//                ClearAllFields(oForm);

//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("خطأ في زرار Save: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);

//                BubbleEvent = false; // يمنع الاستمرار لو في Error
//            }
//            finally { oForm.Freeze(false); }

//        }

//        private void Form_ResizeAfter(SBOItemEventArg pVal)
//        {
//            int baseFormWidth;
//            int baseFormHeight;
//            SAPbouiCOM.Form oForm = (Form)this.UIAPIRawForm;
//            baseFormHeight = oForm.Height;
//            baseFormWidth = oForm.Width;


//            Button0.Item.Top = baseFormHeight - (Button0.Item.Height + 50);

//        }

//        private StaticText StaticText0;
//        private ComboBox ComboBox0;
//        private ComboBox ComboBox1;
//        private ComboBox ComboBox2;
//        private ComboBox ComboBox3;
//        private ComboBox ComboBox4;
//        private StaticText StaticText18;
//        private EditText EditText5;
//        private StaticText StaticText19;
//        private EditText EditText11;
//        private StaticText StaticText22;
//        private EditText EditText19;
//        private StaticText StaticText23;
//        private EditText EditText20;
//        private StaticText StaticText24;
//        private EditText EditText21;
//        private StaticText StaticText25;
//        private StaticText StaticText26;
//        private EditText EditText23;
//        private StaticText StaticText27;
//        private EditText EditText24;
//        private EditText EditText25;
//        private StaticText StaticText28;
//        private EditText EditText26;
//        private StaticText StaticText29;
//        private StaticText StaticText20;
//        private EditText EditText13;
//        private EditText EditText27;
//        private EditText EditText28;
//        private EditText EditText29;
//        private EditText EditText30;
//        private EditText EditText31;
//        private EditText EditText32;
//        private EditText EditText33;
//        private EditText EditText34;

//        private void ComboBox4_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            isLoading = true;

//            SAPbouiCOM.Form form = Program.app.Forms.Item(pVal.FormUID);

//            try
//            {

//                SAPbouiCOM.ComboBox combo = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
//                SAPbouiCOM.EditText edtContractCode = (SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific;
//                string contractCode = edtContractCode.Value;

//                // 🔹 جلب DocEntry لو محتاجه (اختياري)
//                SAPbouiCOM.EditText edtDocEntry = (SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific;
//                string docEntry = edtDocEntry.Value;

//                // 🔹 جلب المستخلص المختار
//                string selectedExtract = combo.Selected == null ? "" : combo.Selected.Value;
//                if (string.IsNullOrEmpty(selectedExtract))
//                {
//                    Program.app.SetStatusBarMessage("⚠️ لم يتم اختيار مستخلص.", SAPbouiCOM.BoMessageTime.bmt_Short, false);
//                    return;
//                }
//                form.Freeze(true);
//                if (selectedExtract == "NEW")
//                {
//                    selectedExtract = GetLastExtractNumber(contractCode).ToString();
//                    FillMatrixIfExtractExists(form, contractCode, selectedExtract);
//                    LoadExtractValuesToForm(form, contractCode, selectedExtract);
//                    ClearExtractValues(form);


//                    SAPbouiCOM.Button btn = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
//                    form.Items.Item("Item_0").Enabled = true;

//                }
//                else
//                {
//                    FillMatrixIfExtractExists(form, docEntry, selectedExtract, true);
//                    LoadExtractValuesToForm(form, contractCode, selectedExtract, true);
//                    SAPbouiCOM.Button btn = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
//                    form.Items.Item("Item_0").Enabled = false;
//                }
//                // 🔹 جلب كود العقد من الحقل المربوط (افترض أنه في EditText اسمه Item_3)

//                // 🔹 تعبئة الماتريكس بناءً على المستخلص المختار

//                Program.app.SetStatusBarMessage($"📋 تم تحميل بيانات المستخلص رقم {selectedExtract} بنجاح.", SAPbouiCOM.BoMessageTime.bmt_Short, false);

//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//            finally { form.Freeze(false); }
//        }

//        private void ComboBox0_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            try
//            {
//                if (!pVal.ActionSuccess) return;

//                SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);
//                SAPbouiCOM.ComboBox combo = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
//                string selectedPhase = combo.Selected.Value;
//                SAPbouiCOM.ComboBox combo2 = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_41").Specific;
//                if (combo2.Selected.Value == null)
//                {
//                    Program.app.StatusBar.SetText("لا يوجد مستخلص ",
//              SAPbouiCOM.BoMessageTime.bmt_Short,
//              SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//                    return;
//                }
//                string selectedPq = combo2.Selected.Value;

//                // العقد الحالي
//                SAPbouiCOM.EditText edtContract = (SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific;
//                string contractCode = edtContract.Value;
//                selectedPq = GetLastExtractNumber(contractCode).ToString();
//                if (combo.Value == "all")
//                {
//                    FillMatrixIfExtractExists(oForm, contractCode, selectedPq);

//                    LoadExtractValuesToForm(oForm, contractCode, selectedPq);

//                }
//                else
//                {

//                    FillMatrixWithPhase(oForm, contractCode, selectedPhase, selectedPq);
//                }
//            }
//            catch
//            {
//                Program.app.StatusBar.SetText("لا يوجد مستخلص ",
//               SAPbouiCOM.BoMessageTime.bmt_Short,
//               SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }
//        private void FillMatrixWithPhase(SAPbouiCOM.Form oForm, string contractCode, string selectedPhase, string selectedPq)
//        {
//            try
//            {
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                oMatrix.Clear();

//                SAPbobsCOM.Recordset rs =
//                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);


//                string sql = $@"
//        SELECT  
//            L.""LineId"",  
//            L.""U_ItemCode"",  
//            L.""U_Description"",  
//            L.""U_Quantity"",  
//            L.""U_Price"",  
//            L.""U_LineTotal"",  
//            L.""U_ProgressPersent"",  
//            L.""U_PrevousQty"",  
//            L.""U_PresentQty"",  
//            L.""U_Phase"",
//            L.""U_totalQty"",  
//            L.""U_RemainingQty"",  
//            L.""U_Note"",
//            H.""U_Totalextractvalue""
//        FROM ""@EXTRACTOR_LINES"" L
//        INNER JOIN ""@EXTRACTOR_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
//        WHERE H.""U_ContractCode"" = '{contractCode}'
//          AND H.""U_QuotationNum"" = '{selectedPq}'
//AND L.""U_Phase"" = '{selectedPhase}'
//        ORDER BY L.""LineId"" ";

//                rs.DoQuery(sql);

//                int row = 1;
//                while (!rs.EoF)
//                {
//                    oMatrix.AddRow();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Description").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Quantity").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(row).Specific).Value = rs.Fields.Item("U_LineTotal").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ProgressPersent").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(row).Specific).Value = rs.Fields.Item("U_PresentQty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value = rs.Fields.Item("U_RemainingQty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(row).Specific).Value = rs.Fields.Item("U_totalQty").Value.ToString();
//                    ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
//     .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Note").Value.ToString();
//                    row++;
//                    rs.MoveNext();
//                }

//                oMatrix.AutoResizeColumns();
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error while filling extract matrix: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }



//        private void EditText27_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;

//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_29", "Item_43");
//            UpdateTotal(oForm);// خصم
//        }

//        private void EditText28_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_46", "Item_45");
//            UpdateTotal(oForm);// صافي
//        }

//        private void EditText29_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_47", "Item_51");
//            UpdateTotal(oForm);// تأمينات أعمال
//        }

//        private void EditText30_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_48", "Item_53");
//            UpdateTotal(oForm);// تأمينات عامة
//        }

//        private void EditText31_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_49", "Item_55");
//            UpdateTotal(oForm);
//            // خصم العربون
//        }

//        private void EditText32_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;

//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;

//            SAPbouiCOM.EditText edtValue = null;
//            try
//            {
//                oForm = Program.app.Forms.Item(pVal.FormUID);

//                // ✅ تأكد إن العنصر موجود أصلاً
//                try
//                {
//                    edtValue = (SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific;
//                }
//                catch
//                {
//                    // لو الـ Item مش موجود، اخرج بهدوء
//                    return;
//                }

//                // ✅ لو القيمة فاضية أو الفورم لسه بيتحمل
//                if (string.IsNullOrWhiteSpace(edtValue.Value))
//                    return;


//                // 🔹 هنا تقدر تحط كودك الطبيعي زي CalcPercentByIDs أو غيره

//                AddValueToTotal(oForm, "Item_66", "Item_62");
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error in EditText32_LostFocusAfter: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }

//            // تحويل القيم لأرقام

//        }

//        private void EditText33_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_67", "Item_59"); // ضرائب // خصم دفعات سابقة
//            UpdateTotal(oForm);
//        }

//        private void EditText34_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            if (isLoading)
//                return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_68", "Item_61");
//            UpdateTotal(oForm);
//            // صافي شهادة الدفع
//        }

//        //private void Matrix0_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        //{

//        //    try
//        //    {
//        //        // تأكد إن العمود هو Col_6
//        //        if (pVal.ColUID != "Col_6")
//        //            return;

//        //        SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
//        //        SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//        //        int row = pVal.Row;



//        //        try
//        //        {
//        //            // 🧮 القيم الأساسية
//        //            double prevQty = GetCellDouble(oMatrix, "Col_5", row); // 
//        //            double presQty = GetCellDouble(oMatrix, "Col_6", row);
//        //            double qty = GetCellDouble(oMatrix, "Col_2", row);

//        //            // 🧠 الحسابات
//        //            double totalQty = prevQty + presQty;
//        //            double percent = (qty == 0) ? 0 : (presQty / qty);

//        //            double remQty = GetCellDouble(oMatrix, "Col_10", row);
//        //            remQty = (remQty == 0) ? qty - presQty : remQty - presQty;

//        //            // ✏️ تعديل القيم داخل الصف الحالي فقط
//        //            SetCell(oMatrix, "Col_7", row, totalQty);
//        //            SetCell(oMatrix, "Col_0", row, percent);
//        //            SetCell(oMatrix, "Col_10", row, remQty);

//        //            // 💵 حساب LineTotal للصف الحالي فقط
//        //            double price = GetCellDouble(oMatrix, "Col_3", row);
//        //            double oldLineTotal = GetCellDouble(oMatrix, "Col_8", row);
//        //            double newLineTotal = presQty * price;
//        //            SetCell(oMatrix, "Col_8", row, newLineTotal);

//        //            // 🧾 تحديث الإجمالي الكلي بدون loop
//        //            double currentTotal = ParseDouble(EditText17.Value);
//        //            double updatedTotals = currentTotal - oldLineTotal + newLineTotal;
//        //            if (currentTotal == 0)
//        //            {
//        //                updatedTotals = newLineTotal;
//        //            }
//        //            EditText17.Value = updatedTotals.ToString("0.00");

//        //            // 📊 حساب باقي النسب والقيم
//        //            CalcPercentByIDs(oForm, "Item_29", "Item_43");
//        //            CalcPercentByIDs(oForm, "Item_46", "Item_45");
//        //            CalcPercentByIDs(oForm, "Item_68", "Item_61");
//        //            CalcPercentByIDs(oForm, "Item_67", "Item_59");
//        //            AddValueToTotal(oForm, "Item_66", "Item_62");
//        //            CalcPercentByIDs(oForm, "Item_49", "Item_55");
//        //            CalcPercentByIDs(oForm, "Item_47", "Item_51");
//        //            CalcPercentByIDs(oForm, "Item_48", "Item_53");
//        //            CalcPercentByIDs(oForm, "Item_47", "Item_51");

//        //            UpdateTotal(oForm);
//        //        }
//        //        finally
//        //        {

//        //            isLoading = false;
//        //        }
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Program.app.StatusBar.SetText("❌ Error: " + ex.Message,
//        //            SAPbouiCOM.BoMessageTime.bmt_Short,
//        //            SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//        //    }
//        //}


//        private void Matrix0_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            try
//            {
//                if (pVal.ColUID != "Col_6") return;

//                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                int row = pVal.Row;

//                // 🧠 1️⃣ اقرأ كل البيانات من الماتريكس في متغيرات محلية
//                double prevQty = GetCellDouble(oMatrix, "Col_5", row);
//                double presQty = GetCellDouble(oMatrix, "Col_6", row);
//                double qty = GetCellDouble(oMatrix, "Col_2", row);
//                double remQty = GetCellDouble(oMatrix, "Col_10", row);
//                double price = GetCellDouble(oMatrix, "Col_3", row);
//                double oldLineTotal = GetCellDouble(oMatrix, "Col_8", row);
//                double currentTotal = ParseDouble(EditText17.Value);

//                // 🧮 2️⃣ احسب القيم الجديدة داخليًا (بدون أي UI)
//                double totalQty = prevQty + presQty;
//                double percent = (qty == 0) ? 0 : (presQty / qty);
//                double newRemQty = (remQty == 0) ? qty - presQty : remQty - presQty;
//                double newLineTotal = presQty * price;
//                double updatedTotals = (currentTotal == 0) ? newLineTotal : currentTotal - oldLineTotal + newLineTotal;

//                // 🧾 3️⃣ نفذ كل الحسابات الداخلية الخاصة بالنسب والتوتال
//                var calcResults = CalcAllPercentages(oForm);
//                // oForm.Freeze(true);
//                // 🧱 4️⃣ بعد ما تخلص كل الحسابات، حدّث القيم مرة واحدة في الـ UI
//                SetCell(oMatrix, "Col_7", row, totalQty);
//                SetCell(oMatrix, "Col_0", row, percent);
//                SetCell(oMatrix, "Col_10", row, newRemQty);
//                SetCell(oMatrix, "Col_8", row, newLineTotal);
//                EditText17.Value = updatedTotals.ToString("0.00");

//                // 🧩 5️⃣ طبّق نتائج النسب المحسوبة دفعة واحدة
//                ApplyCalculatedResults(oForm, calcResults);

//                // ✅ تحديث الإجمالي النهائي مرة واحدة
//                UpdateTotal(oForm);
//                //oForm.Freeze(false);
//                //oForm.Update();
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("❌ Error: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }
//        private Dictionary<string, double> CalcAllPercentages(SAPbouiCOM.Form oForm)
//        {
//            var results = new Dictionary<string, double>();

//            // احسب القيم كلها في RAM
//            results["43"] = CalcPercent(oForm, "Item_29", "Item_43");
//            results["45"] = CalcPercent(oForm, "Item_46", "Item_45");
//            results["61"] = CalcPercent(oForm, "Item_68", "Item_61");
//            results["59"] = CalcPercent(oForm, "Item_67", "Item_59");
//            results["62"] = AddValue(oForm, "Item_66", "Item_62");
//            results["55"] = CalcPercent(oForm, "Item_49", "Item_55");
//            results["51"] = CalcPercent(oForm, "Item_47", "Item_51");
//            results["53"] = CalcPercent(oForm, "Item_48", "Item_53");

//            return results;
//        }
//        private void ApplyCalculatedResults(SAPbouiCOM.Form oForm, Dictionary<string, double> results)
//        {

//            foreach (var kv in results)
//            {
//                string itemId = "Item_" + kv.Key;
//                if (oForm.Items.Item(itemId).Specific is SAPbouiCOM.EditText edt)
//                    edt.Value = kv.Value.ToString("0.00");
//            }

//        }
//        private double CalcPercent(SAPbouiCOM.Form oForm, string percId, string resId)
//        {
//            double number = GetValue(oForm, "Item_35");
//            double percent = GetValue(oForm, percId);
//            double result = (percent / 100) * number;
//            return result;
//        }

//        private double AddValue(SAPbouiCOM.Form oForm, string valueItemId, string totalItemId)
//        {
//            double value = GetValue(oForm, valueItemId);
//            double total = GetValue(oForm, totalItemId);
//            return total + value;
//        }


//    }
//}

#endregion



#region All 3
//using SAPbobsCOM;
//using SAPbouiCOM;
//using SAPbouiCOM.Framework;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Diagnostics;

//namespace Extract_1
//{
//    [FormAttribute("Extract_1.Form3", "Form3.b1f")]
//    class Form3 : UserFormBase
//    {
//        public Form3()
//        {
//        }

//        /// Initialize components. Called by framework after form created.
//        public override void OnInitializeComponent()
//        {
//            // اسم المقاول
//            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
//            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_3").Specific));
//            // نوع العمل
//            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_4").Specific));
//            this.EditText2 = ((SAPbouiCOM.EditText)(this.GetItem("Item_5").Specific));
//            // كود العقد
//            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_6").Specific));
//            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("Item_7").Specific));
//            this.EditText3.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText3_ChooseFromListAfter);
//            // تاريخ العقد
//            this.StaticText4 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_8").Specific));
//            this.EditText4 = ((SAPbouiCOM.EditText)(this.GetItem("Item_9").Specific));
//            // رقم المستخلص
//            this.StaticText5 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_10").Specific));
//            this.ComboBox4 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_41").Specific));
//            this.ComboBox4.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox4_ComboSelectAfter);
//            // من
//            this.StaticText6 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_12").Specific));
//            this.EditText6 = ((SAPbouiCOM.EditText)(this.GetItem("Item_13").Specific));
//            // الي
//            this.StaticText7 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_14").Specific));
//            this.EditText7 = ((SAPbouiCOM.EditText)(this.GetItem("Item_15").Specific));
//            // المنطقة
//            this.StaticText8 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_16").Specific));
//            this.EditText8 = ((SAPbouiCOM.EditText)(this.GetItem("Item_17").Specific));
//            // رقم الوحدة
//            this.StaticText9 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_18").Specific));
//            this.EditText9 = ((SAPbouiCOM.EditText)(this.GetItem("Item_19").Specific));
//            // كود المقاول
//            this.StaticText10 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_20").Specific));
//            this.EditText10 = ((SAPbouiCOM.EditText)(this.GetItem("Item_21").Specific));
//            // نوع العقد
//            this.StaticText11 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_22").Specific));
//            this.ComboBox1 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_38").Specific));
//            // رقم المشروع
//            this.StaticText12 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_24").Specific));
//            this.EditText12 = ((SAPbouiCOM.EditText)(this.GetItem("Item_25").Specific));
//            // القطاع
//            this.StaticText13 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_26").Specific));
//            this.ComboBox2 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_39").Specific));
//            // نوع المستخلص
//            this.StaticText14 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_28").Specific));
//            this.ComboBox3 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_40").Specific));
//            // اسم المشروع
//            this.StaticText15 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_30").Specific));
//            this.EditText15 = ((SAPbouiCOM.EditText)(this.GetItem("Item_31").Specific));
//            // قيمة العقد
//            this.StaticText16 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_32").Specific));
//            this.EditText16 = ((SAPbouiCOM.EditText)(this.GetItem("Item_33").Specific));
//            this.Matrix0 = ((SAPbouiCOM.Matrix)(this.GetItem("Item_34").Specific));
//            this.Matrix0.LostFocusAfter += new SAPbouiCOM._IMatrixEvents_LostFocusAfterEventHandler(this.Matrix0_LostFocusAfter);
//            // اجمالي قيمة المستخلص
//            this.EditText17 = ((SAPbouiCOM.EditText)(this.GetItem("Item_35").Specific));
//            this.StaticText17 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_36").Specific));
//            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("Item_0").Specific));
//            this.Button0.ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(this.Button0_ClickBefore);
//            // حالة العقد 
//            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_1").Specific));
//            this.ComboBox0 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_37").Specific));
//            this.ComboBox0.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox0_ComboSelectAfter);
//            // خصومات بالمستخلص
//            this.StaticText18 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_42").Specific));
//            this.EditText27 = ((SAPbouiCOM.EditText)(this.GetItem("Item_29").Specific));
//            this.EditText5 = ((SAPbouiCOM.EditText)(this.GetItem("Item_43").Specific));
//            // الصافي
//            this.StaticText19 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_44").Specific));
//            this.EditText11 = ((SAPbouiCOM.EditText)(this.GetItem("Item_45").Specific));
//            this.EditText28 = ((SAPbouiCOM.EditText)(this.GetItem("Item_46").Specific));
//            // خصم تأمين
//            this.StaticText22 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_50").Specific));
//            this.EditText19 = ((SAPbouiCOM.EditText)(this.GetItem("Item_51").Specific));
//            this.EditText29 = ((SAPbouiCOM.EditText)(this.GetItem("Item_47").Specific));
//            // خصم الدفعة المقدمة
//            this.StaticText23 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_52").Specific));
//            this.EditText20 = ((SAPbouiCOM.EditText)(this.GetItem("Item_53").Specific));
//            this.EditText30 = ((SAPbouiCOM.EditText)(this.GetItem("Item_48").Specific));
//            // ضريبة الخصم والأضافة
//            this.StaticText24 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_54").Specific));
//            this.EditText21 = ((SAPbouiCOM.EditText)(this.GetItem("Item_55").Specific));
//            this.EditText31 = ((SAPbouiCOM.EditText)(this.GetItem("Item_49").Specific));
//            // اخري
//            this.StaticText25 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_56").Specific));
//            this.EditText32 = ((SAPbouiCOM.EditText)(this.GetItem("Item_66").Specific));
//            // خصم عمالة غير منتظمة 
//            this.StaticText26 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_58").Specific));
//            this.EditText23 = ((SAPbouiCOM.EditText)(this.GetItem("Item_59").Specific));
//            this.EditText33 = ((SAPbouiCOM.EditText)(this.GetItem("Item_67").Specific));
//            // خصم الدفعات السابقة
//            this.StaticText27 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_60").Specific));
//            this.EditText24 = ((SAPbouiCOM.EditText)(this.GetItem("Item_61").Specific));
//            this.EditText34 = ((SAPbouiCOM.EditText)(this.GetItem("Item_68").Specific));
//            // اجاملي التسوية
//            this.EditText25 = ((SAPbouiCOM.EditText)(this.GetItem("Item_62").Specific));
//            this.StaticText28 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_63").Specific));
//            // صافي المستخلص
//            this.EditText26 = ((SAPbouiCOM.EditText)(this.GetItem("Item_64").Specific));
//            this.StaticText29 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_65").Specific));
//            // المستخلصات السابقة
//            this.StaticText20 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_11").Specific));
//            this.EditText13 = ((SAPbouiCOM.EditText)(this.GetItem("Item_23").Specific));
//            this.EditText27.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText27_LostFocusAfter);
//            this.EditText28.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText28_LostFocusAfter);
//            this.EditText29.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText29_LostFocusAfter);
//            this.EditText30.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText30_LostFocusAfter);
//            this.EditText31.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText31_LostFocusAfter);
//            this.EditText32.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText32_LostFocusAfter);
//            this.EditText33.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText33_LostFocusAfter);
//            this.EditText34.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText34_LostFocusAfter);
//            this.OnCustomInitialize();
//        }

//        private void OnCustomInitialize()
//        {
//            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

//            try
//            {
//                oForm.Freeze(true);
//                oForm.ClientHeight += 200;

//                foreach (SAPbouiCOM.Item item in oForm.Items)
//                {
//                    switch (item.Type)
//                    {
//                        case SAPbouiCOM.BoFormItemTypes.it_STATIC:
//                        case SAPbouiCOM.BoFormItemTypes.it_EDIT:
//                        case SAPbouiCOM.BoFormItemTypes.it_COMBO_BOX:
//                            item.Height = 22;
//                            break;
//                    }
//                }

//                ChooseFromListCollection oCFLs = oForm.ChooseFromLists;
//                if (!CFLExists(oCFLs, "CFL_Contract_HDR"))
//                {
//                    ChooseFromListCreationParams oCFLCreationParams =
//                        (ChooseFromListCreationParams)Program.app.CreateObject(
//                            BoCreatableObjectType.cot_ChooseFromListCreationParams);

//                    oCFLCreationParams.MultiSelection = false;
//                    oCFLCreationParams.ObjectType = "UDO_Contract1";
//                    oCFLCreationParams.UniqueID = "CFL_Contract_HDR";
//                    oCFLs.Add(oCFLCreationParams);
//                }

//                SAPbouiCOM.EditText oEdit = (SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific;
//                oEdit.ChooseFromListUID = "CFL_Contract_HDR";
//                oEdit.ChooseFromListAlias = "U_ContractCode";

//                FillAllCombos(oForm);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText(
//                    "Error in OnCustomInitialize: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
//                );
//            }
//            finally
//            {
//                oForm.Freeze(false);
//            }
//        }

//        public override void OnInitializeFormEvents()
//        {
//        }

//        #region Field Declarations
//        private SAPbouiCOM.StaticText StaticText1;
//        private SAPbouiCOM.EditText EditText1;
//        private SAPbouiCOM.StaticText StaticText2;
//        private SAPbouiCOM.EditText EditText2;
//        private SAPbouiCOM.StaticText StaticText3;
//        private SAPbouiCOM.EditText EditText3;
//        private SAPbouiCOM.StaticText StaticText4;
//        private SAPbouiCOM.EditText EditText4;
//        private SAPbouiCOM.StaticText StaticText5;
//        private SAPbouiCOM.StaticText StaticText6;
//        private SAPbouiCOM.EditText EditText6;
//        private SAPbouiCOM.StaticText StaticText7;
//        private SAPbouiCOM.EditText EditText7;
//        private SAPbouiCOM.StaticText StaticText8;
//        private SAPbouiCOM.EditText EditText8;
//        private SAPbouiCOM.StaticText StaticText9;
//        private SAPbouiCOM.EditText EditText9;
//        private SAPbouiCOM.StaticText StaticText10;
//        private SAPbouiCOM.EditText EditText10;
//        private SAPbouiCOM.StaticText StaticText11;
//        private SAPbouiCOM.StaticText StaticText12;
//        private SAPbouiCOM.EditText EditText12;
//        private SAPbouiCOM.StaticText StaticText13;
//        private SAPbouiCOM.StaticText StaticText14;
//        private SAPbouiCOM.StaticText StaticText15;
//        private SAPbouiCOM.EditText EditText15;
//        private SAPbouiCOM.StaticText StaticText16;
//        private SAPbouiCOM.EditText EditText16;
//        private SAPbouiCOM.Matrix Matrix0;
//        private SAPbouiCOM.EditText EditText17;
//        private SAPbouiCOM.StaticText StaticText17;
//        private SAPbouiCOM.Button Button0;
//        private SAPbouiCOM.StaticText StaticText0;
//        private SAPbouiCOM.ComboBox ComboBox0;
//        private SAPbouiCOM.ComboBox ComboBox1;
//        private SAPbouiCOM.ComboBox ComboBox2;
//        private SAPbouiCOM.ComboBox ComboBox3;
//        private SAPbouiCOM.ComboBox ComboBox4;
//        private SAPbouiCOM.StaticText StaticText18;
//        private SAPbouiCOM.EditText EditText5;
//        private SAPbouiCOM.StaticText StaticText19;
//        private SAPbouiCOM.EditText EditText11;
//        private SAPbouiCOM.StaticText StaticText22;
//        private SAPbouiCOM.EditText EditText19;
//        private SAPbouiCOM.StaticText StaticText23;
//        private SAPbouiCOM.EditText EditText20;
//        private SAPbouiCOM.StaticText StaticText24;
//        private SAPbouiCOM.EditText EditText21;
//        private SAPbouiCOM.StaticText StaticText25;
//        private SAPbouiCOM.StaticText StaticText26;
//        private SAPbouiCOM.EditText EditText23;
//        private SAPbouiCOM.StaticText StaticText27;
//        private SAPbouiCOM.EditText EditText24;
//        private SAPbouiCOM.EditText EditText25;
//        private SAPbouiCOM.StaticText StaticText28;
//        private SAPbouiCOM.EditText EditText26;
//        private SAPbouiCOM.StaticText StaticText29;
//        private SAPbouiCOM.StaticText StaticText20;
//        private SAPbouiCOM.EditText EditText13;
//        private SAPbouiCOM.EditText EditText27;
//        private SAPbouiCOM.EditText EditText28;
//        private SAPbouiCOM.EditText EditText29;
//        private SAPbouiCOM.EditText EditText30;
//        private SAPbouiCOM.EditText EditText31;
//        private SAPbouiCOM.EditText EditText32;
//        private SAPbouiCOM.EditText EditText33;
//        private SAPbouiCOM.EditText EditText34;
//        #endregion

//        #region Utility Methods
//        private bool CFLExists(ChooseFromListCollection cfls, string id)
//        {
//            try { var x = cfls.Item(id); return true; }
//            catch { return false; }
//        }

//        private static double ParseDouble(string value)
//        {
//            double.TryParse(value, out double result);
//            return result;
//        }

//        private static double GetCellDouble(SAPbouiCOM.Matrix m, string colId, int row)
//        {
//            var ed = (SAPbouiCOM.EditText)m.Columns.Item(colId).Cells.Item(row).Specific;
//            double.TryParse(ed.Value, out double d);
//            return d;
//        }

//        private static void SetCell(SAPbouiCOM.Matrix m, string colId, int row, double val)
//        {
//            var ed = (SAPbouiCOM.EditText)m.Columns.Item(colId).Cells.Item(row).Specific;
//            ed.Value = val.ToString("0.00");
//        }

//        private double GetValue(SAPbouiCOM.Form oForm, string itemId)
//        {
//            try
//            {
//                SAPbouiCOM.EditText edt = (SAPbouiCOM.EditText)oForm.Items.Item(itemId).Specific;
//                return string.IsNullOrEmpty(edt.Value) ? 0 : Convert.ToDouble(edt.Value);
//            }
//            catch
//            {
//                return 0;
//            }
//        }
//        #endregion

//        #region Form Operations
//        private void ClearAllFields(SAPbouiCOM.Form oForm)
//        {
//            try
//            {
//                oForm.Freeze(true);
//                ClearExtractCombo();

//                foreach (SAPbouiCOM.Item item in oForm.Items)
//                {
//                    if (item.Specific is SAPbouiCOM.EditText editText)
//                    {
//                        editText.Value = string.Empty;
//                    }
//                }

//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                oMatrix.Clear();

//                SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
//                oForm.Items.Item("Item_37").Enabled = false;
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
//                    "Error while clearing fields: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//            finally
//            {
//                oForm.Freeze(false);
//            }
//        }

//        private void ClearExtractValues(SAPbouiCOM.Form oForm)
//        {
//            string[] itemIds = new string[]
//            {
//                "Item_43","Item_45","Item_51","Item_53","Item_55",
//                "Item_66","Item_59","Item_61","Item_64",
//                "Item_29","Item_46","Item_47","Item_48","Item_49",
//                "Item_67","Item_35","Item_62","Item_68"
//            };

//            foreach (string id in itemIds)
//            {
//                try
//                {
//                    if (oForm.Items != null && oForm.Items.Item(id) != null)
//                    {
//                        var edit = (SAPbouiCOM.EditText)oForm.Items.Item(id).Specific;
//                        edit.Value = string.Empty;
//                    }
//                }
//                catch
//                {
//                    continue;
//                }
//            }

//            SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
//                "تم تصفير بيانات المستخلص بنجاح.",
//                SAPbouiCOM.BoMessageTime.bmt_Short,
//                SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
//        }
//        #endregion

//        #region Calculation Methods
//        private double CalcPercentByIDs(SAPbouiCOM.Form oForm, string percId, string resId, int clear = 1)
//        {
//            try
//            {
//                SAPbouiCOM.EditText edtNumber = (SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific;
//                SAPbouiCOM.EditText edtPercent = (SAPbouiCOM.EditText)oForm.Items.Item(percId).Specific;
//                SAPbouiCOM.EditText edtResult = (SAPbouiCOM.EditText)oForm.Items.Item(resId).Specific;
//                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific;

//                double number = string.IsNullOrEmpty(edtNumber.Value) ? 0 : Convert.ToDouble(edtNumber.Value);
//                double percent = string.IsNullOrEmpty(edtPercent.Value) ? 0 : Convert.ToDouble(edtPercent.Value);
//                double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
//                double result = (percent / 100) * number;

//                if (clear == 0)
//                {
//                    result = 0;
//                    percent = 0;
//                    edtPercent.Value = percent.ToString("0.00");
//                }

//                edtResult.Value = result.ToString("0.00");
//                double newTotal = currentTotal + result;
//                edtTotal.Value = newTotal.ToString("0.00");

//                return result;
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in CalcPercentByIDs: " + ex.Message);
//                return 0;
//            }
//        }

//        private void AddValueToTotal(SAPbouiCOM.Form oForm, string valueItemId, string totalItemId, int clear = 1)
//        {
//            SAPbouiCOM.EditText edtValue = (SAPbouiCOM.EditText)oForm.Items.Item(valueItemId).Specific;
//            SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item(totalItemId).Specific;

//            double newValue = string.IsNullOrEmpty(edtValue.Value) ? 0 : Convert.ToDouble(edtValue.Value);
//            double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
//            double newTotal = (currentTotal + newValue) * clear;

//            edtTotal.Value = newTotal.ToString("0.00");
//            UpdateTotal(oForm);
//        }

//        private void UpdateTotal(SAPbouiCOM.Form oForm, int clear = 1)
//        {
//            try
//            {
//                double val43 = GetValue(oForm, "Item_43");
//                double val45 = GetValue(oForm, "Item_45");
//                double val51 = GetValue(oForm, "Item_51");
//                double val53 = GetValue(oForm, "Item_53");
//                double val55 = GetValue(oForm, "Item_55");
//                double val32 = GetValue(oForm, "Item_32");
//                double val59 = GetValue(oForm, "Item_59");
//                double val66 = GetValue(oForm, "Item_66");
//                double val68 = GetValue(oForm, "Item_68");

//                double total = (val43 + val45 + val51 + val53 + val55 + val32 + val59 + val66 + val68) * clear;

//                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific;
//                edtTotal.Value = total.ToString("0.00");

//                SAPbouiCOM.EditText edtNumber = (SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific;
//                double val35 = GetValue(oForm, "Item_35");

//                if (clear == 0)
//                {
//                    val35 = 0 * val35;
//                    edtNumber.Value = val35.ToString("0.00");
//                }

//                double val64 = (val35 - total) * clear;
//                SAPbouiCOM.EditText edt64 = (SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific;
//                edt64.Value = val64.ToString("0.00");
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in UpdateTotal: " + ex.Message);
//            }
//        }

//        private Dictionary<string, double> CalcAllPercentages(SAPbouiCOM.Form oForm)
//        {
//            var results = new Dictionary<string, double>();
//            results["43"] = CalcPercent(oForm, "Item_29", "Item_43");
//            results["45"] = CalcPercent(oForm, "Item_46", "Item_45");
//            results["61"] = CalcPercent(oForm, "Item_68", "Item_61");
//            results["59"] = CalcPercent(oForm, "Item_67", "Item_59");
//            results["62"] = AddValue(oForm, "Item_66", "Item_62");
//            results["55"] = CalcPercent(oForm, "Item_49", "Item_55");
//            results["51"] = CalcPercent(oForm, "Item_47", "Item_51");
//            results["53"] = CalcPercent(oForm, "Item_48", "Item_53");
//            return results;
//        }

//        private double CalcPercent(SAPbouiCOM.Form oForm, string percId, string resId)
//        {
//            double number = GetValue(oForm, "Item_35");
//            double percent = GetValue(oForm, percId);
//            double result = (percent / 100) * number;
//            return result;
//        }

//        private double AddValue(SAPbouiCOM.Form oForm, string valueItemId, string totalItemId)
//        {
//            double value = GetValue(oForm, valueItemId);
//            double total = GetValue(oForm, totalItemId);
//            return total + value;
//        }

//        private void ApplyCalculatedResults(SAPbouiCOM.Form oForm, Dictionary<string, double> results)
//        {
//            foreach (var kv in results)
//            {
//                string itemId = "Item_" + kv.Key;
//                if (oForm.Items.Item(itemId).Specific is SAPbouiCOM.EditText edt)
//                    edt.Value = kv.Value.ToString("0.00");
//            }

//        }
//        #endregion

//        #region Combo Box Methods
//        //public void FillAllCombos(SAPbouiCOM.Form oForm)
//        //{
//        //    SAPbouiCOM.DataTable dtContract;
//        //    SAPbouiCOM.DataTable dtSector;
//        //    SAPbouiCOM.DataTable dtExtract;
//        //    SAPbouiCOM.DataTable dtStatus;

//        //    // نوع العقد
//        //    try { dtContract = oForm.DataSources.DataTables.Item("dtContract"); }
//        //    catch { dtContract = oForm.DataSources.DataTables.Add("dtContract"); }
//        //    dtContract.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");
//        //    SAPbouiCOM.ComboBox cmbContract = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific;
//        //    for (int i = cmbContract.ValidValues.Count - 1; i >= 0; i--)
//        //        cmbContract.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//        //    for (int i = 0; i < dtContract.Rows.Count; i++)
//        //    {
//        //        string name = dtContract.GetValue("Name", i).ToString();
//        //        cmbContract.ValidValues.Add(name, "");
//        //    }

//        //    // القطاع
//        //    try { dtSector = oForm.DataSources.DataTables.Item("dtSector"); }
//        //    catch { dtSector = oForm.DataSources.DataTables.Add("dtSector"); }
//        //    dtSector.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");
//        //    SAPbouiCOM.ComboBox cmbSector = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific;
//        //    for (int i = cmbSector.ValidValues.Count - 1; i >= 0; i--)
//        //        cmbSector.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//        //    for (int i = 0; i < dtSector.Rows.Count; i++)
//        //    {
//        //        string name = dtSector.GetValue("Name", i).ToString();
//        //        cmbSector.ValidValues.Add(name, "");
//        //    }

//        //    // نوع المستخلص
//        //    try { dtExtract = oForm.DataSources.DataTables.Item("dtExtract"); }
//        //    catch { dtExtract = oForm.DataSources.DataTables.Add("dtExtract"); }
//        //    dtExtract.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
//        //    SAPbouiCOM.ComboBox cmbExtract = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;
//        //    for (int i = cmbExtract.ValidValues.Count - 1; i >= 0; i--)
//        //        cmbExtract.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//        //    for (int i = 0; i < dtExtract.Rows.Count; i++)
//        //    {
//        //        string name = dtExtract.GetValue("Name", i).ToString();
//        //        cmbExtract.ValidValues.Add(name, "");
//        //    }

//        //    // حالة العقد
//        //    try { dtStatus = oForm.DataSources.DataTables.Item("dtContractStatus"); }
//        //    catch { dtStatus = oForm.DataSources.DataTables.Add("dtContractStatus"); }
//        //    dtStatus.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@PHASES""");
//        //    SAPbouiCOM.ComboBox cmbStatus = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
//        //    for (int i = cmbStatus.ValidValues.Count - 1; i >= 0; i--)
//        //        cmbStatus.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//        //    cmbStatus.ValidValues.Add("all", "");
//        //    for (int i = 0; i < dtStatus.Rows.Count; i++)
//        //    {
//        //        string name = dtStatus.GetValue("Name", i).ToString();
//        //        cmbStatus.ValidValues.Add(name, "");
//        //    }

//        //    // اختيار افتراضي
//        //    if (dtContract.Rows.Count > 0)
//        //        cmbContract.Select(dtContract.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//        //    if (dtSector.Rows.Count > 0)
//        //        cmbSector.Select(dtSector.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//        //    if (dtExtract.Rows.Count > 0)
//        //        cmbExtract.Select(dtExtract.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//        //}
//        public void FillAllCombos(SAPbouiCOM.Form oForm)
//        {
//            SAPbobsCOM.Recordset rs;
//            SAPbouiCOM.ComboBox cmb;

//            // ============ 1) نوع العقد ============
//            rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");

//            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific;
//            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            while (!rs.EoF)
//            {
//                string code = rs.Fields.Item("Code").Value.ToString();
//                string name = rs.Fields.Item("Name").Value.ToString();
//                cmb.ValidValues.Add(name, "");
//                rs.MoveNext();
//            }

//            // ============ 2) القطاع ============
//            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");
//            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific;
//            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            while (!rs.EoF)
//            {
//                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
//                rs.MoveNext();
//            }

//            // ============ 3) نوع المستخلص ============
//            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
//            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;
//            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            while (!rs.EoF)
//            {
//                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
//                rs.MoveNext();
//            }
//            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
//            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;
//            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            while (!rs.EoF)
//            {
//                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
//                rs.MoveNext();
//            }
//            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@PHASES""");
//            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
//            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            while (!rs.EoF)
//            {
//                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
//                rs.MoveNext();
//            }



//            // ============ اختيارات افتراضية ============
//            // مفيش Recordset.Rows.Count، فنقدر نستخدم Select(0) لو في عناصر
//            if (oForm.Items.Item("Item_38") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).ValidValues.Count > 0)
//                ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);

//            if (oForm.Items.Item("Item_39") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).ValidValues.Count > 0)
//                ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);

//            if (oForm.Items.Item("Item_40") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).ValidValues.Count > 0)
//                ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);
//        }


//        private string FillExtractCombo(string contractCode)
//        {
//            var combo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_41").Specific;
//            for (int i = combo.ValidValues.Count - 1; i >= 0; i--)
//                combo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//            combo.ValidValues.Add("NEW", "عمل مستخلص جديد");

//            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery($@"
//                SELECT ""U_QuoteNum"" 
//                FROM ""@EXTRACTOR_HDR"" 
//                WHERE ""U_ContrNo"" = '{contractCode}' 
//                ORDER BY ""U_QuoteNum""
//            ");

//            string lastDocNum = null;
//            while (!rs.EoF)
//            {
//                string docNum = rs.Fields.Item("U_QuoteNum").Value.ToString();
//                combo.ValidValues.Add(docNum, docNum);
//                lastDocNum = docNum;
//                rs.MoveNext();
//            }

//            if (!string.IsNullOrEmpty(lastDocNum))
//                combo.Select("NEW", SAPbouiCOM.BoSearchKey.psk_ByValue);
//            else
//                combo.Select("NEW", SAPbouiCOM.BoSearchKey.psk_ByValue);

//            return lastDocNum;
//        }

//        private void ClearExtractCombo()
//        {
//            var combo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_41").Specific;
//            this.UIAPIRawForm.Update();
//            for (int i = combo.ValidValues.Count - 1; i >= 0; i--)
//                combo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
//        }
//        #endregion

//        #region Data Loading Methods
//        private void FillHeaderFields(
//            SAPbouiCOM.Form form,
//            string contractCode,
//            string contractorCode,
//            string contractorName,
//            string workType,
//            string contractDate,
//            string contractValue,
//            string periodFrom,
//            string periodTo,
//            string contractType,
//            string sector,
//            string extractType,
//            string projectName,
//            string projectNo,
//            string region,
//            string unitNum)
//        {
//            try
//            {
//                // EditTexts
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific).Value = contractCode;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_21").Specific).Value = contractorCode;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_3").Specific).Value = contractorName;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_5").Specific).Value = workType;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_9").Specific).Value = contractDate;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_33").Specific).Value = contractValue;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_13").Specific).Value = periodFrom;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_15").Specific).Value = periodTo;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_31").Specific).Value = projectName;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_25").Specific).Value = projectNo;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_17").Specific).Value = region;
//                ((SAPbouiCOM.EditText)form.Items.Item("Item_19").Specific).Value = unitNum;

//                // ComboBoxes
//                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_38").Specific)
//                    .Select(contractType, SAPbouiCOM.BoSearchKey.psk_ByValue);
//                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_39").Specific)
//                    .Select(sector, SAPbouiCOM.BoSearchKey.psk_ByValue);
//                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_40").Specific)
//                    .Select(extractType, SAPbouiCOM.BoSearchKey.psk_ByValue);
//            }
//            catch
//            {
//            }
//        }

//        private void FillMatrix(SAPbouiCOM.Form form, string docEntry)
//        {
//            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)form.Items.Item("Item_34").Specific;
//            oMatrix.Clear();

//            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery($@"
//                SELECT 
//                    ""U_ItemCode"", 
//                    ""U_Description"", 
//                    ""U_Quantity"", 
//                    ""U_Price"", 
//                    ""U_Phase"", 
//                    ""U_Notes""
//                FROM ""@CONTRACT1_LINES"" 
//                WHERE ""U_ContractCode"" = '{docEntry}'
//            ");

//            int row = 1;
//            while (!rs.EoF)
//            {
//                oMatrix.AddRow();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Description").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Quantity").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
//                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Notes").Value.ToString();

//                SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific;
//                for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
//                    cmbPhase.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//                SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//                string sqlPhase = $@"SELECT ""Code"", ""Name"" FROM ""@PHASES"" ";
//                rsPhase.DoQuery(sqlPhase);

//                while (!rsPhase.EoF)
//                {
//                    string name = rsPhase.Fields.Item("Name").Value.ToString();
//                    cmbPhase.ValidValues.Add(name, "");
//                    rsPhase.MoveNext();
//                }

//                ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
//                    .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//                row++;
//                rs.MoveNext();
//            }

//            oMatrix.AutoResizeColumns();
//        }

//        private void FillMatrixIfExtractExists(SAPbouiCOM.Form form, string contractCode, string extractDocNum, bool all = false)
//        {
//            try
//            {
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)form.Items.Item("Item_34").Specific;
//                oMatrix.Clear();

//                SAPbobsCOM.Recordset rs =
//                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                string sql = $@"
//                    SELECT  
//                        L.""LineId"",  
//                        L.""U_ItemCode"",  
//                        L.""U_Desc"",  
//                        L.""U_Qty"",  
//                        L.""U_Price"",  
//                        L.""U_LineTotal"",  
//                        L.""U_Progress"",  
//                        L.""U_PrevQty"",  
//                        L.""U_PresQty"",  
//                        L.""U_Phase"",
//                        L.""U_TotalQty"",  
//                        L.""U_RemQty"",  
//                        L.""U_Note"",
//                        H.""U_TotalExt""
//                    FROM ""@EXTRACTOR_LINES"" L
//                    INNER JOIN ""@EXTRACTOR_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
//                    WHERE H.""U_ContrNo"" = '{contractCode}'
//                      AND H.""U_QuoteNum"" = '{extractDocNum}'
//                    ORDER BY L.""LineId"" ";

//                rs.DoQuery(sql);

//                int row = 1;
//                while (!rs.EoF)
//                {
//                    oMatrix.AddRow();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Desc").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Qty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(row).Specific).Value = rs.Fields.Item("U_PresQty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value = rs.Fields.Item("U_RemQty").Value.ToString();

//                    if (all == true)
//                    {
//                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Progress").Value.ToString();
//                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(row).Specific).Value = rs.Fields.Item("U_TotalQty").Value.ToString();
//                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(row).Specific).Value = rs.Fields.Item("U_LineTotal").Value.ToString();
//                    }

//                    SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific;
//                    for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
//                        cmbPhase.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//                    SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//                    string sqlPhase = $@"SELECT ""Code"", ""Name"" FROM ""@PHASES"" ";
//                    rsPhase.DoQuery(sqlPhase);

//                    while (!rsPhase.EoF)
//                    {
//                        string name = rsPhase.Fields.Item("Name").Value.ToString();
//                        cmbPhase.ValidValues.Add(name, "");
//                        rsPhase.MoveNext();
//                    }

//                    ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
//                        .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Note").Value.ToString();
//                    row++;
//                    rs.MoveNext();
//                }

//                oMatrix.AutoResizeColumns();
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error while filling extract matrix: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }

//        private void FillMatrixWithPhase(SAPbouiCOM.Form oForm, string contractCode, string selectedPhase, string selectedPq)
//        {
//            try
//            {
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                oMatrix.Clear();

//                SAPbobsCOM.Recordset rs =
//                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                string sql = $@"
//                    SELECT  
//                        L.""LineId"",  
//                        L.""U_ItemCode"",  
//                        L.""U_Desc"",  
//                        L.""U_Qty"",  
//                        L.""U_Price"",  
//                        L.""U_LineTotal"",  
//                        L.""U_Progress"",  
//                        L.""U_PrevQty"",  
//                        L.""U_PresQty"",  
//                        L.""U_Phase"",
//                        L.""U_TotalQty"",  
//                        L.""U_RemQty"",  
//                        L.""U_Note"",
//                        H.""U_TotalExt""
//                    FROM ""@EXTRACTOR_LINES"" L
//                    INNER JOIN ""@EXTRACTOR_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
//                    WHERE H.""U_ContrNo"" = '{contractCode}'
//                      AND H.""U_QuoteNum"" = '{selectedPq}'
//                      AND L.""U_Phase"" = '{selectedPhase}'
//                    ORDER BY L.""LineId"" ";

//                rs.DoQuery(sql);

//                int row = 1;
//                while (!rs.EoF)
//                {
//                    oMatrix.AddRow();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Desc").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Qty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(row).Specific).Value = rs.Fields.Item("U_LineTotal").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Progress").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(row).Specific).Value = rs.Fields.Item("U_PresQty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value = rs.Fields.Item("U_RemQty").Value.ToString();
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(row).Specific).Value = rs.Fields.Item("U_TotalQty").Value.ToString();
//                    ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
//                        .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
//                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Note").Value.ToString();
//                    row++;
//                    rs.MoveNext();
//                }

//                oMatrix.AutoResizeColumns();
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error while filling extract matrix: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }
//        #endregion

//        #region Data Validation Methods
//        private bool CheckIfExtractExists(string contractCode)
//        {
//            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//            rs.DoQuery($@"SELECT COUNT(*) AS Cnt FROM ""@EXTRACTOR_HDR"" WHERE ""U_ContrNo"" = '{contractCode}'");
//            return Convert.ToInt32(rs.Fields.Item("Cnt").Value) > 0;
//        }

//        public static int GetLastExtractNumber(string contractCode)
//        {
//            int lastNum = 0;
//            try
//            {
//                SAPbobsCOM.Recordset oRec = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//                string sql = $@"
//                    SELECT TOP 1 H.""U_QuoteNum""
//                    FROM ""@EXTRACTOR_HDR"" H
//                    WHERE H.""U_ContrNo"" = '{contractCode}'
//                    ORDER BY CAST(H.""U_QuoteNum"" AS INT) DESC
//                ";

//                oRec.DoQuery(sql);
//                if (!oRec.EoF)
//                    lastNum = Convert.ToInt32(oRec.Fields.Item(0).Value);

//                System.Runtime.InteropServices.Marshal.ReleaseComObject(oRec);
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
//                    "Error getting last Extract Number: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//            return lastNum;
//        }
//        #endregion

//        #region Save Methods
//        public static void SaveExtract(SAPbouiCOM.Form oForm)
//        {
//            CompanyService oCmpSrv = null;
//            GeneralService oGeneralService = null;

//            try
//            {
//                if (!ValidateSaveData(oForm)) return;

//                oCmpSrv = Program.company.GetCompanyService();
//                oGeneralService = oCmpSrv.GetGeneralService("UDO_EXTRACTOR");
//                GeneralData oGeneralData = (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

//                // Header Fields
//                string contractorCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_21").Specific).Value.Trim();
//                string contractorName = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_3").Specific).Value.Trim();
//                string workType = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_5").Specific).Value.Trim();
//                string contractDate = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_9").Specific).Value.Trim();
//                string contractCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();
//                string contractValue = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_33").Specific).Value.Trim();
//                string periodFrom = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_13").Specific).Value.Trim();
//                string periodTo = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_15").Specific).Value.Trim();
//                string projectName = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_31").Specific).Value.Trim();
//                string quotationNum = GetLastExtractNumber(contractCode).ToString();
//                string projectNo = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_25").Specific).Value.Trim();
//                string region = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_17").Specific).Value.Trim();
//                string unitNum = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_19").Specific).Value.Trim();

//                // ComboBoxes
//                string contractType = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).Value;
//                string sector = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).Value;
//                string extractType = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).Value;

//                // Extract values
//                string discount_payment = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_43").Specific).Value.Trim();
//                string pure = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_45").Specific).Value.Trim();
//                string insurework = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_51").Specific).Value.Trim();
//                string insure = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_53").Specific).Value.Trim();
//                string deposit = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_55").Specific).Value.Trim();
//                string taxes = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_59").Specific).Value.Trim();
//                string prevos = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_61").Specific).Value.Trim();
//                string settle = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific).Value.Trim();
//                string pure_payment = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific).Value.Trim();
//                string other = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific).Value.Trim();

//                double totalPurePaymentCertficate =
//                    double.TryParse(((SAPbouiCOM.EditText)oForm.Items.Item("Item_23").Specific).Value.Trim(), out double val1) ? val1 : 0;

//                // Percentage values
//                string discount_paymentPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_29").Specific).Value.Trim();
//                string purePersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_46").Specific).Value.Trim();
//                string insureworkPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_47").Specific).Value.Trim();
//                string insurePersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_48").Specific).Value.Trim();
//                string depositPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_49").Specific).Value.Trim();
//                string taxesPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_67").Specific).Value.Trim();
//                string prevosPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_68").Specific).Value.Trim();

//                // Set UDO properties with new field names
//                if (double.TryParse(discount_payment, out double v1))
//                    oGeneralData.SetProperty("U_ExtDisc", v1);

//                if (double.TryParse(pure, out double v2))
//                    oGeneralData.SetProperty("U_Pure", v2);

//                if (double.TryParse(insurework, out double v3))
//                    oGeneralData.SetProperty("U_WorkInsDisc", v3);

//                if (double.TryParse(insure, out double v4))
//                    oGeneralData.SetProperty("U_Insures", v4);

//                if (double.TryParse(deposit, out double v5))
//                    oGeneralData.SetProperty("U_DepositDisc", v5);

//                if (double.TryParse(other, out double v6))
//                    oGeneralData.SetProperty("U_Others", v6);

//                if (double.TryParse(taxes, out double v7))
//                    oGeneralData.SetProperty("U_Taxes", v7);

//                if (double.TryParse(prevos, out double v8))
//                    oGeneralData.SetProperty("U_PrevDep", v8);

//                if (double.TryParse(settle, out double v9))
//                    oGeneralData.SetProperty("U_TotalSet", v9);

//                if (double.TryParse(pure_payment, out double v10))
//                    oGeneralData.SetProperty("U_PurePay", v10);

//                if (double.TryParse(discount_paymentPersent, out double v11))
//                    oGeneralData.SetProperty("U_ExtDiscP", v11);

//                if (double.TryParse(purePersent, out double v12))
//                    oGeneralData.SetProperty("U_PurePer", v12);

//                if (double.TryParse(insureworkPersent, out double v13))
//                    oGeneralData.SetProperty("U_WorkDiscP", v13);

//                if (double.TryParse(insurePersent, out double v14))
//                    oGeneralData.SetProperty("U_InsurePer", v14);

//                if (double.TryParse(depositPersent, out double v15))
//                    oGeneralData.SetProperty("U_DepDiscP", v15);

//                if (double.TryParse(taxesPersent, out double v16))
//                    oGeneralData.SetProperty("U_TaxPer", v16);

//                if (double.TryParse(prevosPersent, out double v17))
//                    oGeneralData.SetProperty("U_PrevDepP", v17);

//                oGeneralData.SetProperty("U_TotalPure", totalPurePaymentCertficate + v10);

//                // Set Header Properties
//                oGeneralData.SetProperty("U_ContrCode", contractorCode);
//                oGeneralData.SetProperty("U_ContrName", contractorName);
//                oGeneralData.SetProperty("U_WorkType", workType);
//                oGeneralData.SetProperty("U_ContrNo", contractCode);
//                oGeneralData.SetProperty("U_ProjName", projectName);
//                oGeneralData.SetProperty("U_ContrType", contractType);
//                oGeneralData.SetProperty("U_Sector", sector);
//                oGeneralData.SetProperty("U_ExtType", extractType);
//                oGeneralData.SetProperty("U_Region", region);
//                oGeneralData.SetProperty("U_UnitNo", unitNum);

//                if (double.TryParse(contractValue, out double cValue))
//                    oGeneralData.SetProperty("U_ContrValue", cValue);

//                int q = 0;
//                int.TryParse(quotationNum, out q);
//                q = q + 1;
//                oGeneralData.SetProperty("U_QuoteNum", q);

//                if (int.TryParse(projectNo, out int pNo))
//                    oGeneralData.SetProperty("U_ProjNo", pNo);

//                if (DateTime.TryParseExact(contractDate, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime cd))
//                    oGeneralData.SetProperty("U_ContrDate", cd);

//                if (DateTime.TryParseExact(periodFrom, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pf))
//                    oGeneralData.SetProperty("U_PerFrom", pf);

//                if (DateTime.TryParseExact(periodTo, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pt))
//                    oGeneralData.SetProperty("U_PerTo", pt);

//                // Matrix Lines
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                GeneralDataCollection oChildren = oGeneralData.Child("EXTRACTOR_LINES");

//                double totalExtractValue = 0.0;

//                for (int i = 1; i <= oMatrix.RowCount; i++)
//                {
//                    string itemCode = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(i).Specific).Value.Trim();
//                    if (string.IsNullOrWhiteSpace(itemCode)) continue;

//                    string desc = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(i).Specific).Value.Trim();
//                    string note = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(i).Specific).Value.Trim();
//                    double qty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(i).Specific).Value);
//                    double price = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(i).Specific).Value);
//                    double presQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_6").Cells.Item(i).Specific).Value);

//                    double prevQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(i).Specific).Value);
//                    double percent = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(i).Specific).Value);

//                    double lineTotal = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(i).Specific).Value);
//                    double totalQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(i).Specific).Value);
//                    double remQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(i).Specific).Value);

//                    totalExtractValue += lineTotal;

//                    var phaseCombo = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(i).Specific;
//                    string phase = phaseCombo.Selected?.Value ?? "";

//                    GeneralData oChild = oChildren.Add();
//                    oChild.SetProperty("U_ContrCode", contractCode);
//                    oChild.SetProperty("U_ItemCode", itemCode);
//                    oChild.SetProperty("U_Desc", desc);
//                    oChild.SetProperty("U_Qty", qty);
//                    oChild.SetProperty("U_Price", price);
//                    oChild.SetProperty("U_PresQty", presQty);
//                    oChild.SetProperty("U_PrevQty", prevQty);
//                    oChild.SetProperty("U_Progress", percent);
//                    oChild.SetProperty("U_LineTotal", lineTotal);
//                    oChild.SetProperty("U_TotalQty", totalQty);
//                    oChild.SetProperty("U_RemQty", remQty);
//                    oChild.SetProperty("U_Phase", phase);
//                    oChild.SetProperty("U_Note", note);
//                }

//                oGeneralData.SetProperty("U_TotalExt", totalExtractValue);
//                ((SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific).Value = totalExtractValue.ToString();

//                // Save
//                oGeneralService.Add(oGeneralData);

//                Program.app.StatusBar.SetText("✅ تم الحفظ بنجاح", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Success);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("❌ خطأ في الحفظ: " + ex.Message, BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Error);
//                LogError("SaveExtract", ex);
//            }
//            finally
//            {
//                SafeReleaseCOMObject(oGeneralService);
//                SafeReleaseCOMObject(oCmpSrv);
//            }
//        }

//        private static bool ValidateSaveData(SAPbouiCOM.Form oForm)
//        {
//            try
//            {
//                string contractCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();
//                if (string.IsNullOrWhiteSpace(contractCode))
//                {
//                    Program.app.StatusBar.SetText("❗ كود العقد مطلوب", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Warning);
//                    return false;
//                }
//                return true;
//            }
//            catch
//            {
//                return false;
//            }
//        }

//        private static void LogError(string methodName, Exception ex)
//        {
//            Debug.WriteLine($"Error in {methodName}: {ex.Message}");
//        }

//        private static void SafeReleaseCOMObject(object comObject)
//        {
//            try
//            {
//                if (comObject != null)
//                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObject);
//            }
//            catch
//            {
//                // Ignore release errors
//            }
//        }
//        #endregion

//        #region Event Handlers
//        private bool isLoading = false;

//        private void EditText3_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form form = (SAPbouiCOM.Form)Program.app.Forms.Item(pVal.FormUID);

//            string contractCode = "";
//            string contractorCode = "";
//            string contractorName = "";
//            string workType = "";
//            string contractDate = "";
//            string contractValue = "";
//            string periodFrom = "";
//            string periodTo = "";
//            string contractType = "";
//            string sector = "";
//            string extractType = "";
//            string projectName = "";
//            string projectNo = "";
//            string region = "";
//            string unitNum = "";

//            try
//            {
//                var cfl = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
//                if (cfl.SelectedObjects == null || cfl.SelectedObjects.Rows.Count == 0) return;

//                SAPbouiCOM.DataTable dt = cfl.SelectedObjects;

//                ClearExtractCombo();

//                contractCode = dt.GetValue("U_ContractCode", 0).ToString();
//                contractorCode = dt.GetValue("U_ContractorCode", 0).ToString();
//                contractorName = dt.GetValue("U_ContractorName", 0).ToString();
//                workType = dt.GetValue("U_WorkType", 0).ToString();
//                contractDate = Convert.ToDateTime(dt.GetValue("U_ContractDate", 0)).ToString("yyyyMMdd");
//                contractValue = dt.GetValue("U_ContractValue", 0).ToString();
//                periodFrom = Convert.ToDateTime(dt.GetValue("U_PeriodFrom", 0)).ToString("yyyyMMdd");
//                periodTo = Convert.ToDateTime(dt.GetValue("U_PeriodTo", 0)).ToString("yyyyMMdd");
//                contractType = dt.GetValue("U_ContractType", 0).ToString();
//                sector = dt.GetValue("U_Sector", 0).ToString();
//                extractType = dt.GetValue("U_ExtractType", 0).ToString();
//                projectName = dt.GetValue("U_ProjectName", 0).ToString();
//                projectNo = dt.GetValue("U_ProjectNo", 0).ToString();
//                region = dt.GetValue("U_Region", 0).ToString();
//                unitNum = dt.GetValue("U_UnitNum", 0).ToString();

//                isLoading = true;
//                form.Freeze(true);
//                ClearExtractValues(form);

//                FillHeaderFields(
//                    form,
//                    contractCode,
//                    contractorCode,
//                    contractorName,
//                    workType,
//                    contractDate,
//                    contractValue,
//                    periodFrom,
//                    periodTo,
//                    contractType,
//                    sector,
//                    extractType,
//                    projectName,
//                    projectNo,
//                    region,
//                    unitNum
//                );

//                bool hasExtract = CheckIfExtractExists(contractCode);

//                if (hasExtract)
//                {
//                    string lastExtractDocNum = FillExtractCombo(contractCode);
//                    FillMatrixIfExtractExists(form, contractCode, lastExtractDocNum);
//                    LoadExtractValuesToForm(form, contractCode, lastExtractDocNum);
//                    SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)form.Items.Item("Item_37").Specific;
//                    form.Items.Item("Item_37").Enabled = true;
//                    btn.Select("all", SAPbouiCOM.BoSearchKey.psk_ByValue);
//                    SAPbouiCOM.ComboBox btn2 = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
//                    form.Items.Item("Item_41").Enabled = true;

//                    Program.app.SetStatusBarMessage(
//                        $"✔️ تم العثور على مستخلصات للعقد {contractCode} - آخر مستخلص رقم {lastExtractDocNum}",
//                        SAPbouiCOM.BoMessageTime.bmt_Short, false);
//                }
//                else
//                {
//                    FillMatrix(form, contractCode);
//                    SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)form.Items.Item("Item_37").Specific;
//                    form.Items.Item("Item_37").Enabled = false;
//                    SAPbouiCOM.ComboBox btn2 = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
//                    form.Items.Item("Item_41").Enabled = false;
//                    SAPbouiCOM.Button btn3 = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
//                    form.Items.Item("Item_0").Enabled = true;

//                    Program.app.SetStatusBarMessage(
//                        $"ℹ️ لا توجد مستخلصات حالية للعقد {contractCode}",
//                        SAPbouiCOM.BoMessageTime.bmt_Short, false);
//                }
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//            finally
//            {
//                form.Freeze(false);
//                isLoading = false;
//            }
//        }

//        private void ComboBox4_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            isLoading = true;
//            SAPbouiCOM.Form form = Program.app.Forms.Item(pVal.FormUID);

//            try
//            {
//                SAPbouiCOM.ComboBox combo = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
//                SAPbouiCOM.EditText edtContractCode = (SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific;
//                string contractCode = edtContractCode.Value;

//                string selectedExtract = combo.Selected == null ? "" : combo.Selected.Value;
//                if (string.IsNullOrEmpty(selectedExtract))
//                {
//                    Program.app.SetStatusBarMessage("⚠️ لم يتم اختيار مستخلص.", SAPbouiCOM.BoMessageTime.bmt_Short, false);
//                    return;
//                }

//                form.Freeze(true);
//                if (selectedExtract == "NEW")
//                {
//                    selectedExtract = GetLastExtractNumber(contractCode).ToString();
//                    FillMatrixIfExtractExists(form, contractCode, selectedExtract);
//                    LoadExtractValuesToForm(form, contractCode, selectedExtract);
//                    ClearExtractValues(form);
//                    SAPbouiCOM.Button btn = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
//                    form.Items.Item("Item_0").Enabled = true;
//                }
//                else
//                {
//                    FillMatrixIfExtractExists(form, contractCode, selectedExtract, true);
//                    LoadExtractValuesToForm(form, contractCode, selectedExtract, true);
//                    SAPbouiCOM.Button btn = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
//                    form.Items.Item("Item_0").Enabled = false;
//                }

//                Program.app.SetStatusBarMessage($"📋 تم تحميل بيانات المستخلص رقم {selectedExtract} بنجاح.", SAPbouiCOM.BoMessageTime.bmt_Short, false);
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("❌ Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//            finally { form.Freeze(false); }
//        }

//        private void ComboBox0_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            try
//            {
//                if (!pVal.ActionSuccess) return;

//                SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);
//                SAPbouiCOM.ComboBox combo = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
//                string selectedPhase = combo.Selected.Value;
//                SAPbouiCOM.ComboBox combo2 = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_41").Specific;

//                if (combo2.Selected.Value == null)
//                {
//                    Program.app.StatusBar.SetText("لا يوجد مستخلص ",
//                        SAPbouiCOM.BoMessageTime.bmt_Short,
//                        SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//                    return;
//                }

//                string selectedPq = combo2.Selected.Value;
//                SAPbouiCOM.EditText edtContract = (SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific;
//                string contractCode = edtContract.Value;
//                selectedPq = GetLastExtractNumber(contractCode).ToString();

//                if (combo.Value == "all")
//                {
//                    FillMatrixIfExtractExists(oForm, contractCode, selectedPq);
//                    LoadExtractValuesToForm(oForm, contractCode, selectedPq);
//                }
//                else
//                {
//                    FillMatrixWithPhase(oForm, contractCode, selectedPhase, selectedPq);
//                }
//            }
//            catch
//            {
//                Program.app.StatusBar.SetText("لا يوجد مستخلص ",
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }

//        private void Button0_ClickBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;
//            isLoading = true;
//            SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);
//            oForm.Freeze(true);

//            try
//            {
//                SaveExtract(oForm);
//                ClearAllFields(oForm);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("خطأ في زرار Save: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//                BubbleEvent = false;
//            }
//            finally { oForm.Freeze(false); }
//        }

//        private void Matrix0_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            try
//            { 
//                if (pVal.ColUID != "Col_6") return;

//                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
//                int row = pVal.Row;

//                double prevQty = GetCellDouble(oMatrix, "Col_5", row);
//                double presQty = GetCellDouble(oMatrix, "Col_6", row);
//                double qty = GetCellDouble(oMatrix, "Col_2", row);
//                double remQty = GetCellDouble(oMatrix, "Col_10", row);
//                double price = GetCellDouble(oMatrix, "Col_3", row);
//                double oldLineTotal = GetCellDouble(oMatrix, "Col_8", row);
//                double currentTotal = ParseDouble(EditText17.Value);

//                double totalQty = prevQty + presQty;
//                double percent = (qty == 0) ? 0 : (presQty / qty);
//                double newRemQty = (remQty == 0) ? qty - presQty : remQty - presQty;
//                double newLineTotal = presQty * price;
//                double updatedTotals = (currentTotal == 0) ? newLineTotal : currentTotal - oldLineTotal + newLineTotal;

//                var calcResults = CalcAllPercentages(oForm);

//                SetCell(oMatrix, "Col_7", row, totalQty);
//                SetCell(oMatrix, "Col_0", row, percent);
//                SetCell(oMatrix, "Col_10", row, newRemQty);
//                SetCell(oMatrix, "Col_8", row, newLineTotal);
//                EditText17.Value = updatedTotals.ToString("0.00");

//                ApplyCalculatedResults(oForm, calcResults);
//                UpdateTotal(oForm);
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText("❌ Error: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }

//        // Lost Focus Event Handlers
//        private void EditText27_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_29", "Item_43");
//            UpdateTotal(oForm);
//        }

//        private void EditText28_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_46", "Item_45");
//            UpdateTotal(oForm);
//        }

//        private void EditText29_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_47", "Item_51");
//            UpdateTotal(oForm);
//        }

//        private void EditText30_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_48", "Item_53");
//            UpdateTotal(oForm);
//        }

//        private void EditText31_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_49", "Item_55");
//            UpdateTotal(oForm);
//        }

//        private void EditText32_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            AddValueToTotal(oForm, "Item_66", "Item_62");
//        }

//        private void EditText33_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_67", "Item_59");
//            UpdateTotal(oForm);
//        }

//        private void EditText34_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            if (isLoading) return;
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_68", "Item_61");
//            UpdateTotal(oForm);
//        }
//        #endregion

//        #region Load Extract Values
//        private static void LoadExtractValuesToForm(SAPbouiCOM.Form oForm, string contractCode, string extractNumber, bool all = false)
//        {
//            try
//            {
//                string sql = $@"
//                    SELECT TOP 1 *
//                    FROM ""@EXTRACTOR_HDR""
//                    WHERE ""U_ContrNo"" = '{contractCode}'
//                      AND ""U_QuoteNum"" = '{extractNumber}'";

//                SAPbobsCOM.Recordset oRec =
//                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//                oRec.DoQuery(sql);

//                if (!oRec.EoF)
//                {
//                    if (all == true)
//                    {
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_43").Specific).Value = oRec.Fields.Item("U_ExtDisc").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_45").Specific).Value = oRec.Fields.Item("U_Pure").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_51").Specific).Value = oRec.Fields.Item("U_WorkInsDisc").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_53").Specific).Value = oRec.Fields.Item("U_Insures").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_55").Specific).Value = oRec.Fields.Item("U_DepositDisc").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific).Value = oRec.Fields.Item("U_Others").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_59").Specific).Value = oRec.Fields.Item("U_Taxes").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_61").Specific).Value = oRec.Fields.Item("U_PrevDep").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific).Value = oRec.Fields.Item("U_TotalSet").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific).Value = oRec.Fields.Item("U_PurePay").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_29").Specific).Value = oRec.Fields.Item("U_ExtDiscP").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_46").Specific).Value = oRec.Fields.Item("U_PurePer").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_47").Specific).Value = oRec.Fields.Item("U_WorkDiscP").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_48").Specific).Value = oRec.Fields.Item("U_InsurePer").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_49").Specific).Value = oRec.Fields.Item("U_DepDiscP").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_67").Specific).Value = oRec.Fields.Item("U_TaxPer").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_68").Specific).Value = oRec.Fields.Item("U_PrevDepP").Value.ToString();
//                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific).Value = oRec.Fields.Item("U_TotalExt").Value.ToString();
//                    }

//                    ((SAPbouiCOM.EditText)oForm.Items.Item("Item_23").Specific).Value = oRec.Fields.Item("U_TotalPure").Value.ToString();

//                    Program.app.StatusBar.SetText(
//                        $"تم تحميل بيانات المستخلص {extractNumber} من العقد {contractCode} ✅",
//                        SAPbouiCOM.BoMessageTime.bmt_Short,
//                        SAPbouiCOM.BoStatusBarMessageType.smt_Success);
//                }
//                else
//                {
//                    Program.app.StatusBar.SetText(
//                        $"لم يتم العثور على مستخلص رقم {extractNumber} في العقد {contractCode} ⚠️",
//                        SAPbouiCOM.BoMessageTime.bmt_Short,
//                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
//                }
//            }
//            catch (Exception ex)
//            {
//                Program.app.StatusBar.SetText(
//                    $"خطأ أثناء تحميل بيانات المستخلص: {ex.Message}",
//                    SAPbouiCOM.BoMessageTime.bmt_Short,
//                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
//            }
//        }
//        #endregion
//    }
//}
#endregion


// Last Code [true]
#region All 4
using SAPbobsCOM;
using SAPbouiCOM;
using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace Extract_1
{
    [FormAttribute("Extract_1.Form3", "Form3.b1f")]
    class Form3 : UserFormBase
    {
        public Form3()
        {
        }

        /// Initialize components. Called by framework after form created.
        public override void OnInitializeComponent()
        {
            // اسم المقاول
            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_3").Specific));
            // نوع العمل
            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_4").Specific));
            this.EditText2 = ((SAPbouiCOM.EditText)(this.GetItem("Item_5").Specific));
            // كود العقد
            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_6").Specific));
            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("Item_7").Specific));
            this.EditText3.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText3_ChooseFromListAfter);
            // تاريخ العقد
            this.StaticText4 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_8").Specific));
            this.EditText4 = ((SAPbouiCOM.EditText)(this.GetItem("Item_9").Specific));
            // رقم المستخلص
            this.StaticText5 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_10").Specific));
            this.ComboBox4 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_41").Specific));
            this.ComboBox4.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox4_ComboSelectAfter);
            // من
            this.StaticText6 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_12").Specific));
            this.EditText6 = ((SAPbouiCOM.EditText)(this.GetItem("Item_13").Specific));
            // الي
            this.StaticText7 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_14").Specific));
            this.EditText7 = ((SAPbouiCOM.EditText)(this.GetItem("Item_15").Specific));
            // المنطقة
            this.StaticText8 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_16").Specific));
            this.EditText8 = ((SAPbouiCOM.EditText)(this.GetItem("Item_17").Specific));
            // رقم الوحدة
            this.StaticText9 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_18").Specific));
            this.EditText9 = ((SAPbouiCOM.EditText)(this.GetItem("Item_19").Specific));
            // كود المقاول
            this.StaticText10 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_20").Specific));
            this.EditText10 = ((SAPbouiCOM.EditText)(this.GetItem("Item_21").Specific));
            // نوع العقد
            this.StaticText11 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_22").Specific));
            this.ComboBox1 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_38").Specific));
            // رقم المشروع
            this.StaticText12 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_24").Specific));
            this.EditText12 = ((SAPbouiCOM.EditText)(this.GetItem("Item_25").Specific));
            // القطاع
            this.StaticText13 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_26").Specific));
            this.ComboBox2 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_39").Specific));
            // نوع المستخلص
            this.StaticText14 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_28").Specific));
            this.ComboBox3 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_40").Specific));
            // اسم المشروع
            this.StaticText15 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_30").Specific));
            this.EditText15 = ((SAPbouiCOM.EditText)(this.GetItem("Item_31").Specific));
            // قيمة العقد
            this.StaticText16 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_32").Specific));
            this.EditText16 = ((SAPbouiCOM.EditText)(this.GetItem("Item_33").Specific));
            this.Matrix0 = ((SAPbouiCOM.Matrix)(this.GetItem("Item_34").Specific));
            this.Matrix0.LostFocusAfter += new SAPbouiCOM._IMatrixEvents_LostFocusAfterEventHandler(this.Matrix0_LostFocusAfter);
            // اجمالي قيمة المستخلص
            this.EditText17 = ((SAPbouiCOM.EditText)(this.GetItem("Item_35").Specific));
            this.StaticText17 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_36").Specific));
            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("Item_0").Specific));
            this.Button0.ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(this.Button0_ClickBefore);
            // حالة العقد 
            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_1").Specific));
            this.ComboBox0 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_37").Specific));
            this.ComboBox0.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox0_ComboSelectAfter);
            // خصومات بالمستخلص
            this.StaticText18 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_42").Specific));
            this.EditText27 = ((SAPbouiCOM.EditText)(this.GetItem("Item_29").Specific));
            this.EditText5 = ((SAPbouiCOM.EditText)(this.GetItem("Item_43").Specific));
            // الصافي
            this.StaticText19 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_44").Specific));
            this.EditText11 = ((SAPbouiCOM.EditText)(this.GetItem("Item_45").Specific));
            this.EditText28 = ((SAPbouiCOM.EditText)(this.GetItem("Item_46").Specific));
            // خصم تأمين
            this.StaticText22 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_50").Specific));
            this.EditText19 = ((SAPbouiCOM.EditText)(this.GetItem("Item_51").Specific));
            this.EditText29 = ((SAPbouiCOM.EditText)(this.GetItem("Item_47").Specific));
            // خصم الدفعة المقدمة
            this.StaticText23 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_52").Specific));
            this.EditText20 = ((SAPbouiCOM.EditText)(this.GetItem("Item_53").Specific));
            this.EditText30 = ((SAPbouiCOM.EditText)(this.GetItem("Item_48").Specific));
            // ضريبة الخصم والأضافة
            this.StaticText24 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_54").Specific));
            this.EditText21 = ((SAPbouiCOM.EditText)(this.GetItem("Item_55").Specific));
            this.EditText31 = ((SAPbouiCOM.EditText)(this.GetItem("Item_49").Specific));
            // اخري
            this.StaticText25 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_56").Specific));
            this.EditText32 = ((SAPbouiCOM.EditText)(this.GetItem("Item_66").Specific));
            // خصم عمالة غير منتظمة 
            this.StaticText26 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_58").Specific));
            this.EditText23 = ((SAPbouiCOM.EditText)(this.GetItem("Item_59").Specific));
            this.EditText33 = ((SAPbouiCOM.EditText)(this.GetItem("Item_67").Specific));
            // خصم الدفعات السابقة
            this.StaticText27 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_60").Specific));
            this.EditText24 = ((SAPbouiCOM.EditText)(this.GetItem("Item_61").Specific));
            this.EditText34 = ((SAPbouiCOM.EditText)(this.GetItem("Item_68").Specific));
            // اجاملي التسوية
            this.EditText25 = ((SAPbouiCOM.EditText)(this.GetItem("Item_62").Specific));
            this.StaticText28 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_63").Specific));
            // صافي المستخلص
            this.EditText26 = ((SAPbouiCOM.EditText)(this.GetItem("Item_64").Specific));
            this.StaticText29 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_65").Specific));
            // المستخلصات السابقة
            this.StaticText20 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_11").Specific));
            this.EditText13 = ((SAPbouiCOM.EditText)(this.GetItem("Item_23").Specific));
            this.EditText27.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText27_LostFocusAfter);
            this.EditText28.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText28_LostFocusAfter);
            this.EditText29.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText29_LostFocusAfter);
            this.EditText30.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText30_LostFocusAfter);
            this.EditText31.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText31_LostFocusAfter);
            this.EditText32.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText32_LostFocusAfter);
            this.EditText33.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText33_LostFocusAfter);
            this.EditText34.LostFocusAfter += new SAPbouiCOM._IEditTextEvents_LostFocusAfterEventHandler(this.EditText34_LostFocusAfter);
            this.OnCustomInitialize();
        }

        private void OnCustomInitialize()
        {
            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

            try
            {
                oForm.Freeze(true);
                oForm.ClientHeight += 200;

                foreach (SAPbouiCOM.Item item in oForm.Items)
                {
                    switch (item.Type)
                    {
                        case SAPbouiCOM.BoFormItemTypes.it_STATIC:
                        case SAPbouiCOM.BoFormItemTypes.it_EDIT:
                        case SAPbouiCOM.BoFormItemTypes.it_COMBO_BOX:
                            item.Height = 22;
                            break;
                    }
                }

                ChooseFromListCollection oCFLs = oForm.ChooseFromLists;
                if (!CFLExists(oCFLs, "CFL_Contract_HDR"))
                {
                    ChooseFromListCreationParams oCFLCreationParams =
                        (ChooseFromListCreationParams)Program.app.CreateObject(
                            BoCreatableObjectType.cot_ChooseFromListCreationParams);

                    oCFLCreationParams.MultiSelection = false;
                    oCFLCreationParams.ObjectType = "UDO_Contract1";
                    oCFLCreationParams.UniqueID = "CFL_Contract_HDR";
                    oCFLs.Add(oCFLCreationParams);
                }

                SAPbouiCOM.EditText oEdit = (SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific;
                oEdit.ChooseFromListUID = "CFL_Contract_HDR";
                oEdit.ChooseFromListAlias = "U_ContractCode";

                FillAllCombos(oForm);
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText(
                    "Error in OnCustomInitialize: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error
                );
            }
            finally
            {
                oForm.Freeze(false);
            }
        }

        public override void OnInitializeFormEvents()
        {
        }

        #region Field Declarations
        private SAPbouiCOM.StaticText StaticText1;
        private SAPbouiCOM.EditText EditText1;
        private SAPbouiCOM.StaticText StaticText2;
        private SAPbouiCOM.EditText EditText2;
        private SAPbouiCOM.StaticText StaticText3;
        private SAPbouiCOM.EditText EditText3;
        private SAPbouiCOM.StaticText StaticText4;
        private SAPbouiCOM.EditText EditText4;
        private SAPbouiCOM.StaticText StaticText5;
        private SAPbouiCOM.StaticText StaticText6;
        private SAPbouiCOM.EditText EditText6;
        private SAPbouiCOM.StaticText StaticText7;
        private SAPbouiCOM.EditText EditText7;
        private SAPbouiCOM.StaticText StaticText8;
        private SAPbouiCOM.EditText EditText8;
        private SAPbouiCOM.StaticText StaticText9;
        private SAPbouiCOM.EditText EditText9;
        private SAPbouiCOM.StaticText StaticText10;
        private SAPbouiCOM.EditText EditText10;
        private SAPbouiCOM.StaticText StaticText11;
        private SAPbouiCOM.StaticText StaticText12;
        private SAPbouiCOM.EditText EditText12;
        private SAPbouiCOM.StaticText StaticText13;
        private SAPbouiCOM.StaticText StaticText14;
        private SAPbouiCOM.StaticText StaticText15;
        private SAPbouiCOM.EditText EditText15;
        private SAPbouiCOM.StaticText StaticText16;
        private SAPbouiCOM.EditText EditText16;
        private SAPbouiCOM.Matrix Matrix0;
        private SAPbouiCOM.EditText EditText17;
        private SAPbouiCOM.StaticText StaticText17;
        private SAPbouiCOM.Button Button0;
        private SAPbouiCOM.StaticText StaticText0;
        private SAPbouiCOM.ComboBox ComboBox0;
        private SAPbouiCOM.ComboBox ComboBox1;
        private SAPbouiCOM.ComboBox ComboBox2;
        private SAPbouiCOM.ComboBox ComboBox3;
        private SAPbouiCOM.ComboBox ComboBox4;
        private SAPbouiCOM.StaticText StaticText18;
        private SAPbouiCOM.EditText EditText5;
        private SAPbouiCOM.StaticText StaticText19;
        private SAPbouiCOM.EditText EditText11;
        private SAPbouiCOM.StaticText StaticText22;
        private SAPbouiCOM.EditText EditText19;
        private SAPbouiCOM.StaticText StaticText23;
        private SAPbouiCOM.EditText EditText20;
        private SAPbouiCOM.StaticText StaticText24;
        private SAPbouiCOM.EditText EditText21;
        private SAPbouiCOM.StaticText StaticText25;
        private SAPbouiCOM.StaticText StaticText26;
        private SAPbouiCOM.EditText EditText23;
        private SAPbouiCOM.StaticText StaticText27;
        private SAPbouiCOM.EditText EditText24;
        private SAPbouiCOM.EditText EditText25;
        private SAPbouiCOM.StaticText StaticText28;
        private SAPbouiCOM.EditText EditText26;
        private SAPbouiCOM.StaticText StaticText29;
        private SAPbouiCOM.StaticText StaticText20;
        private SAPbouiCOM.EditText EditText13;
        private SAPbouiCOM.EditText EditText27;
        private SAPbouiCOM.EditText EditText28;
        private SAPbouiCOM.EditText EditText29;
        private SAPbouiCOM.EditText EditText30;
        private SAPbouiCOM.EditText EditText31;
        private SAPbouiCOM.EditText EditText32;
        private SAPbouiCOM.EditText EditText33;
        private SAPbouiCOM.EditText EditText34;
        #endregion

        #region Utility Methods
        private bool CFLExists(ChooseFromListCollection cfls, string id)
        {
            try { var x = cfls.Item(id); return true; }
            catch { return false; }
        }

        private static double ParseDouble(string value)
        {
            double.TryParse(value, out double result);
            return result;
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

        private double GetValue(SAPbouiCOM.Form oForm, string itemId)
        {
            try
            {
                SAPbouiCOM.EditText edt = (SAPbouiCOM.EditText)oForm.Items.Item(itemId).Specific;
                return string.IsNullOrEmpty(edt.Value) ? 0 : Convert.ToDouble(edt.Value);
            }
            catch
            {
                return 0;
            }
        }
        #endregion

        #region Form Operations
        private void ClearAllFields(SAPbouiCOM.Form oForm)
        {
            try
            {
                oForm.Freeze(true);
                ClearExtractCombo();

                foreach (SAPbouiCOM.Item item in oForm.Items)
                {
                    if (item.Specific is SAPbouiCOM.EditText editText)
                    {
                        editText.Value = string.Empty;
                    }
                }

                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
                oMatrix.Clear();

                SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
                oForm.Items.Item("Item_37").Enabled = false;
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Error while clearing fields: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            finally
            {
                oForm.Freeze(false);
            }
        }

        private void ClearExtractValues(SAPbouiCOM.Form oForm)
        {
            string[] itemIds = new string[]
            {
                "Item_43","Item_45","Item_51","Item_53","Item_55",
                "Item_66","Item_59","Item_61","Item_64",
                "Item_29","Item_46","Item_47","Item_48","Item_49",
                "Item_67","Item_35","Item_62","Item_68"
            };

            foreach (string id in itemIds)
            {
                try
                {
                    if (oForm.Items != null && oForm.Items.Item(id) != null)
                    {
                        var edit = (SAPbouiCOM.EditText)oForm.Items.Item(id).Specific;
                        edit.Value = string.Empty;
                    }
                }
                catch
                {
                    continue;
                }
            }

            SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                "تم تصفير بيانات المستخلص بنجاح.",
                SAPbouiCOM.BoMessageTime.bmt_Short,
                SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
        }
        #endregion

        #region Calculation Methods
        private double CalcPercentByIDs(SAPbouiCOM.Form oForm, string percId, string resId, int clear = 1)
        {
            try
            {
                SAPbouiCOM.EditText edtNumber = (SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific;
                SAPbouiCOM.EditText edtPercent = (SAPbouiCOM.EditText)oForm.Items.Item(percId).Specific;
                SAPbouiCOM.EditText edtResult = (SAPbouiCOM.EditText)oForm.Items.Item(resId).Specific;
                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific;

                double number = string.IsNullOrEmpty(edtNumber.Value) ? 0 : Convert.ToDouble(edtNumber.Value);
                double percent = string.IsNullOrEmpty(edtPercent.Value) ? 0 : Convert.ToDouble(edtPercent.Value);
                double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
                double result = (percent / 100) * number;

                if (clear == 0)
                {
                    result = 0;
                    percent = 0;
                    edtPercent.Value = percent.ToString("0.00");
                }

                edtResult.Value = result.ToString("0.00");
                double newTotal = currentTotal + result;
                edtTotal.Value = newTotal.ToString("0.00");

                return result;
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in CalcPercentByIDs: " + ex.Message);
                return 0;
            }
        }

        private void AddValueToTotal(SAPbouiCOM.Form oForm, string valueItemId, string totalItemId, int clear = 1)
        {
            SAPbouiCOM.EditText edtValue = (SAPbouiCOM.EditText)oForm.Items.Item(valueItemId).Specific;
            SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item(totalItemId).Specific;

            double newValue = string.IsNullOrEmpty(edtValue.Value) ? 0 : Convert.ToDouble(edtValue.Value);
            double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
            double newTotal = (currentTotal + newValue) * clear;

            edtTotal.Value = newTotal.ToString("0.00");
            UpdateTotal(oForm);
        }

        private void UpdateTotal(SAPbouiCOM.Form oForm, int clear = 1)
        {
            try
            {
                double val43 = GetValue(oForm, "Item_43");
                double val45 = GetValue(oForm, "Item_45");
                double val51 = GetValue(oForm, "Item_51");
                double val53 = GetValue(oForm, "Item_53");
                double val55 = GetValue(oForm, "Item_55");
                double val32 = GetValue(oForm, "Item_32");
                double val59 = GetValue(oForm, "Item_59");
                double val66 = GetValue(oForm, "Item_66");
                double val68 = GetValue(oForm, "Item_68");

                double total = (val43 + val45 + val51 + val53 + val55 + val32 + val59 + val66 + val68) * clear;

                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific;
                edtTotal.Value = total.ToString("0.00");

                SAPbouiCOM.EditText edtNumber = (SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific;
                double val35 = GetValue(oForm, "Item_35");

                if (clear == 0)
                {
                    val35 = 0 * val35;
                    edtNumber.Value = val35.ToString("0.00");
                }

                double val64 = (val35 - total) * clear;
                SAPbouiCOM.EditText edt64 = (SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific;
                edt64.Value = val64.ToString("0.00");
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in UpdateTotal: " + ex.Message);
            }
        }

        private Dictionary<string, double> CalcAllPercentages(SAPbouiCOM.Form oForm)
        {
            var results = new Dictionary<string, double>();
            results["43"] = CalcPercent(oForm, "Item_29", "Item_43");
            results["45"] = CalcPercent(oForm, "Item_46", "Item_45");
            results["61"] = CalcPercent(oForm, "Item_68", "Item_61");
            results["59"] = CalcPercent(oForm, "Item_67", "Item_59");
            results["62"] = AddValue(oForm, "Item_66", "Item_62");
            results["55"] = CalcPercent(oForm, "Item_49", "Item_55");
            results["51"] = CalcPercent(oForm, "Item_47", "Item_51");
            results["53"] = CalcPercent(oForm, "Item_48", "Item_53");
            return results;
        }

        private double CalcPercent(SAPbouiCOM.Form oForm, string percId, string resId)
        {
            double number = GetValue(oForm, "Item_35");
            double percent = GetValue(oForm, percId);
            double result = (percent / 100) * number;
            return result;
        }

        private double AddValue(SAPbouiCOM.Form oForm, string valueItemId, string totalItemId)
        {
            double value = GetValue(oForm, valueItemId);
            double total = GetValue(oForm, totalItemId);
            return total + value;
        }

        private void ApplyCalculatedResults(SAPbouiCOM.Form oForm, Dictionary<string, double> results)
        {

            foreach (var kv in results)
            {
                string itemId = "Item_" + kv.Key;
                if (oForm.Items.Item(itemId).Specific is SAPbouiCOM.EditText edt)
                    edt.Value = kv.Value.ToString("0.00");
            }
        }
        #endregion

        #region Combo Box Methods
        //public void FillAllCombos(SAPbouiCOM.Form oForm)
        //{
        //    SAPbouiCOM.DataTable dtContract;
        //    SAPbouiCOM.DataTable dtSector;
        //    SAPbouiCOM.DataTable dtExtract;
        //    SAPbouiCOM.DataTable dtStatus;

        //    // نوع العقد
        //    try { dtContract = oForm.DataSources.DataTables.Item("dtContract"); }
        //    catch { dtContract = oForm.DataSources.DataTables.Add("dtContract"); }
        //    dtContract.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");
        //    SAPbouiCOM.ComboBox cmbContract = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific;
        //    for (int i = cmbContract.ValidValues.Count - 1; i >= 0; i--)
        //        cmbContract.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
        //    for (int i = 0; i < dtContract.Rows.Count; i++)
        //    {
        //        string name = dtContract.GetValue("Name", i).ToString();
        //        cmbContract.ValidValues.Add(name, "");
        //    }

        //    // القطاع
        //    try { dtSector = oForm.DataSources.DataTables.Item("dtSector"); }
        //    catch { dtSector = oForm.DataSources.DataTables.Add("dtSector"); }
        //    dtSector.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");
        //    SAPbouiCOM.ComboBox cmbSector = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific;
        //    for (int i = cmbSector.ValidValues.Count - 1; i >= 0; i--)
        //        cmbSector.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
        //    for (int i = 0; i < dtSector.Rows.Count; i++)
        //    {
        //        string name = dtSector.GetValue("Name", i).ToString();
        //        cmbSector.ValidValues.Add(name, "");
        //    }

        //    // نوع المستخلص
        //    try { dtExtract = oForm.DataSources.DataTables.Item("dtExtract"); }
        //    catch { dtExtract = oForm.DataSources.DataTables.Add("dtExtract"); }
        //    dtExtract.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
        //    SAPbouiCOM.ComboBox cmbExtract = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;
        //    for (int i = cmbExtract.ValidValues.Count - 1; i >= 0; i--)
        //        cmbExtract.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
        //    for (int i = 0; i < dtExtract.Rows.Count; i++)
        //    {
        //        string name = dtExtract.GetValue("Name", i).ToString();
        //        cmbExtract.ValidValues.Add(name, "");
        //    }

        //    // حالة العقد
        //    try { dtStatus = oForm.DataSources.DataTables.Item("dtContractStatus"); }
        //    catch { dtStatus = oForm.DataSources.DataTables.Add("dtContractStatus"); }
        //    dtStatus.ExecuteQuery(@"SELECT ""Code"", ""Name"" FROM ""@PHASES""");
        //    SAPbouiCOM.ComboBox cmbStatus = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
        //    for (int i = cmbStatus.ValidValues.Count - 1; i >= 0; i--)
        //        cmbStatus.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
        //    cmbStatus.ValidValues.Add("all", "");
        //    for (int i = 0; i < dtStatus.Rows.Count; i++)
        //    {
        //        string name = dtStatus.GetValue("Name", i).ToString();
        //        cmbStatus.ValidValues.Add(name, "");
        //    }

        //    // اختيار افتراضي
        //    if (dtContract.Rows.Count > 0)
        //        cmbContract.Select(dtContract.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
        //    if (dtSector.Rows.Count > 0)
        //        cmbSector.Select(dtSector.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
        //    if (dtExtract.Rows.Count > 0)
        //        cmbExtract.Select(dtExtract.GetValue("Name", 0).ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
        //}
        public void FillAllCombos(SAPbouiCOM.Form oForm)
        {
            SAPbobsCOM.Recordset rs;
            SAPbouiCOM.ComboBox cmb;

            // ============ 1) نوع العقد ============
            rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");

            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific;
            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

            while (!rs.EoF)
            {
                string code = rs.Fields.Item("Code").Value.ToString();
                string name = rs.Fields.Item("Name").Value.ToString();
                cmb.ValidValues.Add(name, "");
                rs.MoveNext();
            }

            // ============ 2) القطاع ============
            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");
            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific;
            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

            while (!rs.EoF)
            {
                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
                rs.MoveNext();
            }

            // ============ 3) نوع المستخلص ============
            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;
            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

            while (!rs.EoF)
            {
                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
                rs.MoveNext();
            }
            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific;
            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);


            while (!rs.EoF)
            {
                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
                rs.MoveNext();
            }
            rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@PHASES""");
            cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
                cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
            cmb.ValidValues.Add("all", "");

            while (!rs.EoF)
            {
                cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
                rs.MoveNext();
            }



            // ============ اختيارات افتراضية ============
            // مفيش Recordset.Rows.Count، فنقدر نستخدم Select(0) لو في عناصر
            if (oForm.Items.Item("Item_38") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).ValidValues.Count > 0)
                ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);

            if (oForm.Items.Item("Item_39") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).ValidValues.Count > 0)
                ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);

            if (oForm.Items.Item("Item_40") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).ValidValues.Count > 0)
                ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);
        }


        private string FillExtractCombo(string contractCode)
        {
            var combo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_41").Specific;
            for (int i = combo.ValidValues.Count - 1; i >= 0; i--)
                combo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

            combo.ValidValues.Add("NEW", "عمل مستخلص جديد");

            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            rs.DoQuery($@"
                SELECT ""U_QuoteNum"" 
                FROM ""@EXTRACTOR_HDR"" 
                WHERE ""U_ContrNo"" = '{contractCode}' 
                ORDER BY ""U_QuoteNum""
            ");

            string lastDocNum = null;
            while (!rs.EoF)
            {
                string docNum = rs.Fields.Item("U_QuoteNum").Value.ToString();
                combo.ValidValues.Add(docNum, docNum);
                lastDocNum = docNum;
                rs.MoveNext();
            }

            if (!string.IsNullOrEmpty(lastDocNum))
                combo.Select("NEW", SAPbouiCOM.BoSearchKey.psk_ByValue);
            else
                combo.Select("NEW", SAPbouiCOM.BoSearchKey.psk_ByValue);

            return lastDocNum;
        }

        private void ClearExtractCombo()
        {
            var combo = (SAPbouiCOM.ComboBox)this.UIAPIRawForm.Items.Item("Item_41").Specific;
            this.UIAPIRawForm.Update();
            for (int i = combo.ValidValues.Count - 1; i >= 0; i--)
                combo.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);
        }
        #endregion

        #region Data Loading Methods
        private void FillHeaderFields(
            SAPbouiCOM.Form form,
            string contractCode,
            string contractorCode,
            string contractorName,
            string workType,
            string contractDate,
            string contractValue,
            string periodFrom,
            string periodTo,
            string contractType,
            string sector,
            string extractType,
            string projectName,
            string projectNo,
            string region,
            string unitNum)
        {
            try
            {
                // EditTexts
                ((SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific).Value = contractCode;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_21").Specific).Value = contractorCode;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_3").Specific).Value = contractorName;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_5").Specific).Value = workType;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_9").Specific).Value = contractDate;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_33").Specific).Value = contractValue;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_13").Specific).Value = periodFrom;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_15").Specific).Value = periodTo;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_31").Specific).Value = projectName;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_25").Specific).Value = projectNo;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_17").Specific).Value = region;
                ((SAPbouiCOM.EditText)form.Items.Item("Item_19").Specific).Value = unitNum;

                // ComboBoxes
                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_38").Specific)
                    .Select(contractType, SAPbouiCOM.BoSearchKey.psk_ByValue);
                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_39").Specific)
                    .Select(sector, SAPbouiCOM.BoSearchKey.psk_ByValue);
                ((SAPbouiCOM.ComboBox)form.Items.Item("Item_40").Specific)
                    .Select(extractType, SAPbouiCOM.BoSearchKey.psk_ByValue);
            }
            catch
            {
                // تجاهل أي خطأ لو العناصر مش موجودة على الفورم
            }
        }

        private void FillMatrix(SAPbouiCOM.Form form, string docEntry)
        {
            SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)form.Items.Item("Item_34").Specific;
            oMatrix.Clear();

            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            rs.DoQuery($@"
                SELECT 
                    ""U_ItemCode"", 
                    ""U_Description"", 
                    ""U_Quantity"", 
                    ""U_Price"", 
                    ""U_Phase"", 
                    ""U_Notes""
                FROM ""@CONTRACT1_LINES"" 
                WHERE ""U_ContractCode"" = '{docEntry}'
            ");

            int row = 1;
            while (!rs.EoF)
            {
                oMatrix.AddRow();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Description").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Quantity").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
                ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Notes").Value.ToString();

                SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific;
                for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
                    cmbPhase.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

                SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                string sqlPhase = $@"SELECT ""Code"", ""Name"" FROM ""@PHASES"" ";
                rsPhase.DoQuery(sqlPhase);

                while (!rsPhase.EoF)
                {
                    string name = rsPhase.Fields.Item("Name").Value.ToString();
                    cmbPhase.ValidValues.Add(name, "");
                    rsPhase.MoveNext();
                }

                ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
                    .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
                row++;
                rs.MoveNext();
            }

            oMatrix.AutoResizeColumns();
        }

        private void FillMatrixIfExtractExists(SAPbouiCOM.Form form, string contractCode, string extractDocNum, bool all = false)
        {
            try
            {
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)form.Items.Item("Item_34").Specific;
                oMatrix.Clear();

                SAPbobsCOM.Recordset rs =
                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                string sql = $@"
                    SELECT  
                        L.""LineId"",  
                        L.""U_ItemCode"",  
                        L.""U_Desc"",  
                        L.""U_Qty"",  
                        L.""U_Price"",  
                        L.""U_LineTotal"",  
                        L.""U_Progress"",  
                        L.""U_PrevQty"",  
                        L.""U_PresQty"",  
                        L.""U_Phase"",
                        L.""U_TotalQty"",  
                        L.""U_RemQty"",  
                        L.""U_Note"",
                        H.""U_TotalExt""
                    FROM ""@EXTRACTOR_LINES"" L
                    INNER JOIN ""@EXTRACTOR_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
                    WHERE H.""U_ContrNo"" = '{contractCode}'
                      AND H.""U_QuoteNum"" = '{extractDocNum}'
                    ORDER BY L.""LineId"" ";

                rs.DoQuery(sql);

                int row = 1;
                while (!rs.EoF)
                {
                    oMatrix.AddRow();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Desc").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Qty").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(row).Specific).Value = rs.Fields.Item("U_PresQty").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value = rs.Fields.Item("U_RemQty").Value.ToString();

                    if (all == true)
                    {
                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Progress").Value.ToString();
                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(row).Specific).Value = rs.Fields.Item("U_TotalQty").Value.ToString();
                        ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(row).Specific).Value = rs.Fields.Item("U_LineTotal").Value.ToString();
                    }

                    SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific;
                    for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
                        cmbPhase.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

                    SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                    string sqlPhase = $@"SELECT ""Code"", ""Name"" FROM ""@PHASES"" ";
                    rsPhase.DoQuery(sqlPhase);

                    while (!rsPhase.EoF)
                    {
                        string name = rsPhase.Fields.Item("Name").Value.ToString();
                        cmbPhase.ValidValues.Add(name, "");
                        rsPhase.MoveNext();
                    }

                    ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
                        .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Note").Value.ToString();
                    row++;
                    rs.MoveNext();
                }

                oMatrix.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                Program.app.SetStatusBarMessage("❌ Error while filling extract matrix: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
            }
        }

        private void FillMatrixWithPhase(SAPbouiCOM.Form oForm, string contractCode, string selectedPhase, string selectedPq)
        {
            try
            {
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
                oMatrix.Clear();

                SAPbobsCOM.Recordset rs =
                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                string sql = $@"
                    SELECT  
                        L.""LineId"",  
                        L.""U_ItemCode"",  
                        L.""U_Desc"",  
                        L.""U_Qty"",  
                        L.""U_Price"",  
                        L.""U_LineTotal"",  
                        L.""U_Progress"",  
                        L.""U_PrevQty"",  
                        L.""U_PresQty"",  
                        L.""U_Phase"",
                        L.""U_TotalQty"",  
                        L.""U_RemQty"",  
                        L.""U_Note"",
                        H.""U_TotalExt""
                    FROM ""@EXTRACTOR_LINES"" L
                    INNER JOIN ""@EXTRACTOR_HDR"" H ON L.""DocEntry"" = H.""DocEntry""
                    WHERE H.""U_ContrNo"" = '{contractCode}'
                      AND H.""U_QuoteNum"" = '{selectedPq}'
                      AND L.""U_Phase"" = '{selectedPhase}'
                    ORDER BY L.""LineId"" ";

                rs.DoQuery(sql);

                int row = 1;
                while (!rs.EoF)
                {
                    oMatrix.AddRow();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(row).Specific).Value = rs.Fields.Item("U_ItemCode").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Desc").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Qty").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Price").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(row).Specific).Value = rs.Fields.Item("U_LineTotal").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Progress").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(row).Specific).Value = rs.Fields.Item("U_PresQty").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(row).Specific).Value = rs.Fields.Item("U_RemQty").Value.ToString();
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(row).Specific).Value = rs.Fields.Item("U_TotalQty").Value.ToString();
                    ((SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(row).Specific)
                        .Select(rs.Fields.Item("U_Phase").Value.ToString(), SAPbouiCOM.BoSearchKey.psk_ByValue);
                    ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(row).Specific).Value = rs.Fields.Item("U_Note").Value.ToString();
                    row++;
                    rs.MoveNext();
                }

                oMatrix.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                Program.app.SetStatusBarMessage("❌ Error while filling extract matrix: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
            }
        }
        #endregion

        #region Data Validation Methods
        private bool CheckIfExtractExists(string contractCode)
        {
            SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
            rs.DoQuery($@"SELECT COUNT(*) AS Cnt FROM ""@EXTRACTOR_HDR"" WHERE ""U_ContrNo"" = '{contractCode}'");
            return Convert.ToInt32(rs.Fields.Item("Cnt").Value) > 0;
        }

        public static int GetLastExtractNumber(string contractCode)
        {
            int lastNum = 0;
            try
            {
                SAPbobsCOM.Recordset oRec = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                string sql = $@"
                    SELECT TOP 1 H.""U_QuoteNum""
                    FROM ""@EXTRACTOR_HDR"" H
                    WHERE H.""U_ContrNo"" = '{contractCode}'
                    ORDER BY CAST(H.""U_QuoteNum"" AS INT) DESC
                ";

                oRec.DoQuery(sql);
                if (!oRec.EoF)
                    lastNum = Convert.ToInt32(oRec.Fields.Item(0).Value);

                System.Runtime.InteropServices.Marshal.ReleaseComObject(oRec);
            }
            catch (Exception ex)
            {
                SAPbouiCOM.Framework.Application.SBO_Application.StatusBar.SetText(
                    "Error getting last Extract Number: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            return lastNum;
        }
        #endregion

        #region Save Methods
        public static void SaveExtract(SAPbouiCOM.Form oForm)
        {
            CompanyService oCmpSrv = null;
            GeneralService oGeneralService = null;

            try
            {
                if (!ValidateSaveData(oForm)) return;

                oCmpSrv = Program.company.GetCompanyService();
                oGeneralService = oCmpSrv.GetGeneralService("UDO_EXTRACTOR");
                GeneralData oGeneralData = (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

                // Header Fields
                string contractorCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_21").Specific).Value.Trim();
                string contractorName = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_3").Specific).Value.Trim();
                string workType = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_5").Specific).Value.Trim();
                string contractDate = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_9").Specific).Value.Trim();
                string contractCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();
                string contractValue = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_33").Specific).Value.Trim();
                string periodFrom = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_13").Specific).Value.Trim();
                string periodTo = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_15").Specific).Value.Trim();
                string projectName = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_31").Specific).Value.Trim();
                string quotationNum = GetLastExtractNumber(contractCode).ToString();
                string projectNo = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_25").Specific).Value.Trim();
                string region = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_17").Specific).Value.Trim();
                string unitNum = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_19").Specific).Value.Trim();

                // ComboBoxes
                string contractType = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_38").Specific).Value;
                string sector = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_39").Specific).Value;
                string extractType = ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_40").Specific).Value;

                // Extract values
                string discount_payment = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_43").Specific).Value.Trim();
                string pure = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_45").Specific).Value.Trim();
                string insurework = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_51").Specific).Value.Trim();
                string insure = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_53").Specific).Value.Trim();
                string deposit = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_55").Specific).Value.Trim();
                string taxes = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_59").Specific).Value.Trim();
                string prevos = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_61").Specific).Value.Trim();
                string settle = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific).Value.Trim();
                string pure_payment = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific).Value.Trim();
                string other = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific).Value.Trim();

                double totalPurePaymentCertficate =
                    double.TryParse(((SAPbouiCOM.EditText)oForm.Items.Item("Item_23").Specific).Value.Trim(), out double val1) ? val1 : 0;

                // Percentage values
                string discount_paymentPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_29").Specific).Value.Trim();
                string purePersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_46").Specific).Value.Trim();
                string insureworkPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_47").Specific).Value.Trim();
                string insurePersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_48").Specific).Value.Trim();
                string depositPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_49").Specific).Value.Trim();
                string taxesPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_67").Specific).Value.Trim();
                string prevosPersent = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_68").Specific).Value.Trim();

                // Set UDO properties with new field names
                if (double.TryParse(discount_payment, out double v1))
                    oGeneralData.SetProperty("U_ExtDisc", v1);

                if (double.TryParse(pure, out double v2))
                    oGeneralData.SetProperty("U_Pure", v2);

                if (double.TryParse(insurework, out double v3))
                    oGeneralData.SetProperty("U_WorkInsDisc", v3);

                if (double.TryParse(insure, out double v4))
                    oGeneralData.SetProperty("U_Insures", v4);

                if (double.TryParse(deposit, out double v5))
                    oGeneralData.SetProperty("U_DepositDisc", v5);

                if (double.TryParse(other, out double v6))
                    oGeneralData.SetProperty("U_Others", v6);

                if (double.TryParse(taxes, out double v7))
                    oGeneralData.SetProperty("U_Taxes", v7);

                if (double.TryParse(prevos, out double v8))
                    oGeneralData.SetProperty("U_PrevDep", v8);

                if (double.TryParse(settle, out double v9))
                    oGeneralData.SetProperty("U_TotalSet", v9);

                if (double.TryParse(pure_payment, out double v10))
                    oGeneralData.SetProperty("U_PurePay", v10);

                if (double.TryParse(discount_paymentPersent, out double v11))
                    oGeneralData.SetProperty("U_ExtDiscP", v11);

                if (double.TryParse(purePersent, out double v12))
                    oGeneralData.SetProperty("U_PurePer", v12);

                if (double.TryParse(insureworkPersent, out double v13))
                    oGeneralData.SetProperty("U_WorkDiscP", v13);

                if (double.TryParse(insurePersent, out double v14))
                    oGeneralData.SetProperty("U_InsurePer", v14);

                if (double.TryParse(depositPersent, out double v15))
                    oGeneralData.SetProperty("U_DepDiscP", v15);

                if (double.TryParse(taxesPersent, out double v16))
                    oGeneralData.SetProperty("U_TaxPer", v16);

                if (double.TryParse(prevosPersent, out double v17))
                    oGeneralData.SetProperty("U_PrevDepP", v17);

                oGeneralData.SetProperty("U_TotalPure", totalPurePaymentCertficate + v10);

                // Set Header Properties
                oGeneralData.SetProperty("U_ContrCode", contractorCode);
                oGeneralData.SetProperty("U_ContrName", contractorName);
                oGeneralData.SetProperty("U_WorkType", workType);
                oGeneralData.SetProperty("U_ContrNo", contractCode);
                oGeneralData.SetProperty("U_ProjName", projectName);
                oGeneralData.SetProperty("U_ContrType", contractType);
                oGeneralData.SetProperty("U_Sector", sector);
                oGeneralData.SetProperty("U_ExtType", extractType);
                oGeneralData.SetProperty("U_Region", region);
                oGeneralData.SetProperty("U_UnitNo", unitNum);

                if (double.TryParse(contractValue, out double cValue))
                    oGeneralData.SetProperty("U_ContrValue", cValue);

                int q = 0;
                int.TryParse(quotationNum, out q);
                q = q + 1;
                oGeneralData.SetProperty("U_QuoteNum", q);

                if (int.TryParse(projectNo, out int pNo))
                    oGeneralData.SetProperty("U_ProjNo", pNo);

                if (DateTime.TryParseExact(contractDate, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime cd))
                    oGeneralData.SetProperty("U_ContrDate", cd);

                if (DateTime.TryParseExact(periodFrom, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pf))
                    oGeneralData.SetProperty("U_PerFrom", pf);

                if (DateTime.TryParseExact(periodTo, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pt))
                    oGeneralData.SetProperty("U_PerTo", pt);

                // Matrix Lines
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
                GeneralDataCollection oChildren = oGeneralData.Child("EXTRACTOR_LINES");

                double totalExtractValue = 0.0;

                for (int i = 1; i <= oMatrix.RowCount; i++)
                {
                    string itemCode = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_1").Cells.Item(i).Specific).Value.Trim();
                    if (string.IsNullOrWhiteSpace(itemCode)) continue;

                    string desc = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_4").Cells.Item(i).Specific).Value.Trim();
                    string note = ((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_9").Cells.Item(i).Specific).Value.Trim();
                    double qty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_2").Cells.Item(i).Specific).Value);
                    double price = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_3").Cells.Item(i).Specific).Value);
                    double presQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_6").Cells.Item(i).Specific).Value);

                    double prevQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_5").Cells.Item(i).Specific).Value);
                    double percent = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_0").Cells.Item(i).Specific).Value);

                    double lineTotal = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_8").Cells.Item(i).Specific).Value);
                    double totalQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_7").Cells.Item(i).Specific).Value);
                    double remQty = ParseDouble(((SAPbouiCOM.EditText)oMatrix.Columns.Item("Col_10").Cells.Item(i).Specific).Value);

                    totalExtractValue += lineTotal;

                    var phaseCombo = (SAPbouiCOM.ComboBox)oMatrix.Columns.Item("Col_11").Cells.Item(i).Specific;
                    string phase = phaseCombo.Selected?.Value ?? "";

                    GeneralData oChild = oChildren.Add();
                    oChild.SetProperty("U_ContrCode", contractCode);
                    oChild.SetProperty("U_ItemCode", itemCode);
                    oChild.SetProperty("U_Desc", desc);
                    oChild.SetProperty("U_Qty", qty);
                    oChild.SetProperty("U_Price", price);
                    oChild.SetProperty("U_PresQty", presQty);
                    oChild.SetProperty("U_PrevQty", prevQty);
                    oChild.SetProperty("U_Progress", percent);
                    oChild.SetProperty("U_LineTotal", lineTotal);
                    oChild.SetProperty("U_TotalQty", totalQty);
                    oChild.SetProperty("U_RemQty", remQty);
                    oChild.SetProperty("U_Phase", phase);
                    oChild.SetProperty("U_Note", note);
                }

                oGeneralData.SetProperty("U_TotalExt", totalExtractValue);
                ((SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific).Value = totalExtractValue.ToString();

                // Save
                oGeneralService.Add(oGeneralData);

                Program.app.StatusBar.SetText("✅ تم الحفظ بنجاح", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Success);
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("❌ خطأ في الحفظ: " + ex.Message, BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Error);
                LogError("SaveExtract", ex);
            }
            finally
            {
                SafeReleaseCOMObject(oGeneralService);
                SafeReleaseCOMObject(oCmpSrv);
            }
        }

        private static bool ValidateSaveData(SAPbouiCOM.Form oForm)
        {
            try
            {
                string contractCode = ((SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific).Value.Trim();
                if (string.IsNullOrWhiteSpace(contractCode))
                {
                    Program.app.StatusBar.SetText("❗ كود العقد مطلوب", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Warning);
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void LogError(string methodName, Exception ex)
        {
            Debug.WriteLine($"Error in {methodName}: {ex.Message}");
        }

        private static void SafeReleaseCOMObject(object comObject)
        {
            try
            {
                if (comObject != null)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(comObject);
            }
            catch
            {
                // Ignore release errors
            }
        }
        #endregion

        #region Event Handlers
        private bool isLoading = false;

        private void EditText3_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            SAPbouiCOM.Form form = (SAPbouiCOM.Form)Program.app.Forms.Item(pVal.FormUID);

            string contractCode = "";
            string contractorCode = "";
            string contractorName = "";
            string workType = "";
            string contractDate = "";
            string contractValue = "";
            string periodFrom = "";
            string periodTo = "";
            string contractType = "";
            string sector = "";
            string extractType = "";
            string projectName = "";
            string projectNo = "";
            string region = "";
            string unitNum = "";

            try
            {
                var cfl = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
                if (cfl.SelectedObjects == null || cfl.SelectedObjects.Rows.Count == 0) return;

                SAPbouiCOM.DataTable dt = cfl.SelectedObjects;

                ClearExtractCombo();

                contractCode = dt.GetValue("U_ContractCode", 0).ToString();
                contractorCode = dt.GetValue("U_ContractorCode", 0).ToString();
                contractorName = dt.GetValue("U_ContractorName", 0).ToString();
                workType = dt.GetValue("U_WorkType", 0).ToString();
                contractDate = Convert.ToDateTime(dt.GetValue("U_ContractDate", 0)).ToString("yyyyMMdd");
                contractValue = dt.GetValue("U_ContractValue", 0).ToString();
                periodFrom = Convert.ToDateTime(dt.GetValue("U_PeriodFrom", 0)).ToString("yyyyMMdd");
                periodTo = Convert.ToDateTime(dt.GetValue("U_PeriodTo", 0)).ToString("yyyyMMdd");
                contractType = dt.GetValue("U_ContractType", 0).ToString();
                sector = dt.GetValue("U_Sector", 0).ToString();
                extractType = dt.GetValue("U_ExtractType", 0).ToString();
                projectName = dt.GetValue("U_ProjectName", 0).ToString();
                projectNo = dt.GetValue("U_ProjectNo", 0).ToString();
                region = dt.GetValue("U_Region", 0).ToString();
                unitNum = dt.GetValue("U_UnitNum", 0).ToString();

                isLoading = true;
                form.Freeze(true);
                ClearExtractValues(form);

                FillHeaderFields(
                    form,
                    contractCode,
                    contractorCode,
                    contractorName,
                    workType,
                    contractDate,
                    contractValue,
                    periodFrom,
                    periodTo,
                    contractType,
                    sector,
                    extractType,
                    projectName,
                    projectNo,
                    region,
                    unitNum
                );

                bool hasExtract = CheckIfExtractExists(contractCode);

                if (hasExtract)
                {
                    string lastExtractDocNum = FillExtractCombo(contractCode);
                    FillMatrixIfExtractExists(form, contractCode, lastExtractDocNum);
                    LoadExtractValuesToForm(form, contractCode, lastExtractDocNum);
                    SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)form.Items.Item("Item_37").Specific;
                    form.Items.Item("Item_37").Enabled = true;
                    btn.Select("all", SAPbouiCOM.BoSearchKey.psk_ByValue);
                    SAPbouiCOM.ComboBox btn2 = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
                    form.Items.Item("Item_41").Enabled = true;

                    Program.app.SetStatusBarMessage(
                        $"✔️ تم العثور على مستخلصات للعقد {contractCode} - آخر مستخلص رقم {lastExtractDocNum}",
                        SAPbouiCOM.BoMessageTime.bmt_Short, false);
                }
                else
                {
                    FillMatrix(form, contractCode);
                    SAPbouiCOM.ComboBox btn = (SAPbouiCOM.ComboBox)form.Items.Item("Item_37").Specific;
                    form.Items.Item("Item_37").Enabled = false;
                    SAPbouiCOM.ComboBox btn2 = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
                    form.Items.Item("Item_41").Enabled = false;
                    SAPbouiCOM.Button btn3 = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
                    form.Items.Item("Item_0").Enabled = true;

                    Program.app.SetStatusBarMessage(
                        $"ℹ️ لا توجد مستخلصات حالية للعقد {contractCode}",
                        SAPbouiCOM.BoMessageTime.bmt_Short, false);
                }
            }
            catch (Exception ex)
            {
                Program.app.SetStatusBarMessage("❌ Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
            }
            finally
            {
                form.Freeze(false);
                isLoading = false;
            }
        }

        private void ComboBox4_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            isLoading = true;
            SAPbouiCOM.Form form = Program.app.Forms.Item(pVal.FormUID);

            try
            {
                SAPbouiCOM.ComboBox combo = (SAPbouiCOM.ComboBox)form.Items.Item("Item_41").Specific;
                SAPbouiCOM.EditText edtContractCode = (SAPbouiCOM.EditText)form.Items.Item("Item_7").Specific;
                string contractCode = edtContractCode.Value;

                string selectedExtract = combo.Selected == null ? "" : combo.Selected.Value;
                if (string.IsNullOrEmpty(selectedExtract))
                {
                    Program.app.SetStatusBarMessage("⚠️ لم يتم اختيار مستخلص.", SAPbouiCOM.BoMessageTime.bmt_Short, false);
                    return;
                }

                form.Freeze(true);
                if (selectedExtract == "NEW")
                {
                    selectedExtract = GetLastExtractNumber(contractCode).ToString();
                    FillMatrixIfExtractExists(form, contractCode, selectedExtract);
                    LoadExtractValuesToForm(form, contractCode, selectedExtract);
                    ClearExtractValues(form);
                    SAPbouiCOM.Button btn = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
                    form.Items.Item("Item_0").Enabled = true;
                }
                else
                {
                    FillMatrixIfExtractExists(form, contractCode, selectedExtract, true);
                    LoadExtractValuesToForm(form, contractCode, selectedExtract, true);
                    SAPbouiCOM.Button btn = (SAPbouiCOM.Button)form.Items.Item("Item_0").Specific;
                    form.Items.Item("Item_0").Enabled = false;
                }

                Program.app.SetStatusBarMessage($"📋 تم تحميل بيانات المستخلص رقم {selectedExtract} بنجاح.", SAPbouiCOM.BoMessageTime.bmt_Short, false);
            }
            catch (Exception ex)
            {
                Program.app.SetStatusBarMessage("❌ Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
            }
            finally { form.Freeze(false); }
        }

        private void ComboBox0_ComboSelectAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (!pVal.ActionSuccess) return;

                SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);
                SAPbouiCOM.ComboBox combo = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_37").Specific;
                string selectedPhase = combo.Selected.Value;
                SAPbouiCOM.ComboBox combo2 = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_41").Specific;

                if (combo2.Selected.Value == null)
                {
                    Program.app.StatusBar.SetText("لا يوجد مستخلص ",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                    return;
                }

                string selectedPq = combo2.Selected.Value;
                SAPbouiCOM.EditText edtContract = (SAPbouiCOM.EditText)oForm.Items.Item("Item_7").Specific;
                string contractCode = edtContract.Value;
                selectedPq = GetLastExtractNumber(contractCode).ToString();

                if (combo.Value == "all")
                {
                    FillMatrixIfExtractExists(oForm, contractCode, selectedPq);
                    LoadExtractValuesToForm(oForm, contractCode, selectedPq);
                }
                else
                {
                    FillMatrixWithPhase(oForm, contractCode, selectedPhase, selectedPq);
                }
            }
            catch
            {
                Program.app.StatusBar.SetText("لا يوجد مستخلص ",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }

        private void Button0_ClickBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            isLoading = true;
            SAPbouiCOM.Form oForm = Program.app.Forms.Item(pVal.FormUID);
            oForm.Freeze(true);

            try
            {
                SaveExtract(oForm);
                ClearAllFields(oForm);
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("خطأ في زرار Save: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
                BubbleEvent = false;
            }
            finally { oForm.Freeze(false); }
        }

        private void Matrix0_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            try
            {
                if (pVal.ColUID != "Col_6") return;

                SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_34").Specific;
                int row = pVal.Row;

                double prevQty = GetCellDouble(oMatrix, "Col_5", row);
                double presQty = GetCellDouble(oMatrix, "Col_6", row);
                double qty = GetCellDouble(oMatrix, "Col_2", row);
                double remQty = GetCellDouble(oMatrix, "Col_10", row);
                double price = GetCellDouble(oMatrix, "Col_3", row);
                double oldLineTotal = GetCellDouble(oMatrix, "Col_8", row);
                double currentTotal = ParseDouble(EditText17.Value);

                double totalQty = prevQty + presQty;
                double percent = (qty == 0) ? 0 : (presQty / qty);
                double newRemQty = (remQty == 0) ? qty - presQty : remQty - presQty;
                double newLineTotal = presQty * price;
                double updatedTotals = (currentTotal == 0) ? newLineTotal : currentTotal - oldLineTotal + newLineTotal;

                var calcResults = CalcAllPercentages(oForm);

                SetCell(oMatrix, "Col_7", row, totalQty);
                SetCell(oMatrix, "Col_0", row, percent);
                SetCell(oMatrix, "Col_10", row, newRemQty);
                SetCell(oMatrix, "Col_8", row, newLineTotal);
                EditText17.Value = updatedTotals.ToString("0.00");

                ApplyCalculatedResults(oForm, calcResults);
                UpdateTotal(oForm);
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText("❌ Error: " + ex.Message,
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }

        // Lost Focus Event Handlers
        private void EditText27_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_29", "Item_43");
            UpdateTotal(oForm);
        }

        private void EditText28_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_46", "Item_45");
            UpdateTotal(oForm);
        }

        private void EditText29_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_47", "Item_51");
            UpdateTotal(oForm);
        }

        private void EditText30_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_48", "Item_53");
            UpdateTotal(oForm);
        }

        private void EditText31_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_49", "Item_55");
            UpdateTotal(oForm);
        }

        private void EditText32_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            AddValueToTotal(oForm, "Item_66", "Item_62");
        }

        private void EditText33_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_67", "Item_59");
            UpdateTotal(oForm);
        }

        private void EditText34_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
        {
            if (isLoading) return;
            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
            CalcPercentByIDs(oForm, "Item_68", "Item_61");
            UpdateTotal(oForm);
        }
        #endregion

        #region Load Extract Values
        private static void LoadExtractValuesToForm(SAPbouiCOM.Form oForm, string contractCode, string extractNumber, bool all = false)
        {
            try
            {
                string sql = $@"
                    SELECT TOP 1 *
                    FROM ""@EXTRACTOR_HDR""
                    WHERE ""U_ContrNo"" = '{contractCode}'
                      AND ""U_QuoteNum"" = '{extractNumber}'";

                SAPbobsCOM.Recordset oRec =
                    (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                oRec.DoQuery(sql);

                if (!oRec.EoF)
                {
                    if (all == true)
                    {
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_43").Specific).Value = oRec.Fields.Item("U_ExtDisc").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_45").Specific).Value = oRec.Fields.Item("U_Pure").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_51").Specific).Value = oRec.Fields.Item("U_WorkInsDisc").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_53").Specific).Value = oRec.Fields.Item("U_Insures").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_55").Specific).Value = oRec.Fields.Item("U_DepositDisc").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_66").Specific).Value = oRec.Fields.Item("U_Others").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_59").Specific).Value = oRec.Fields.Item("U_Taxes").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_61").Specific).Value = oRec.Fields.Item("U_PrevDep").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific).Value = oRec.Fields.Item("U_TotalSet").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_64").Specific).Value = oRec.Fields.Item("U_PurePay").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_29").Specific).Value = oRec.Fields.Item("U_ExtDiscP").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_46").Specific).Value = oRec.Fields.Item("U_PurePer").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_47").Specific).Value = oRec.Fields.Item("U_WorkDiscP").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_48").Specific).Value = oRec.Fields.Item("U_InsurePer").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_49").Specific).Value = oRec.Fields.Item("U_DepDiscP").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_67").Specific).Value = oRec.Fields.Item("U_TaxPer").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_68").Specific).Value = oRec.Fields.Item("U_PrevDepP").Value.ToString();
                        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_35").Specific).Value = oRec.Fields.Item("U_TotalExt").Value.ToString();
                    }

                    ((SAPbouiCOM.EditText)oForm.Items.Item("Item_23").Specific).Value = oRec.Fields.Item("U_TotalPure").Value.ToString();

                    Program.app.StatusBar.SetText(
                        $"تم تحميل بيانات المستخلص {extractNumber} من العقد {contractCode} ✅",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Success);
                }
                else
                {
                    Program.app.StatusBar.SetText(
                        $"لم يتم العثور على مستخلص رقم {extractNumber} في العقد {contractCode} ⚠️",
                        SAPbouiCOM.BoMessageTime.bmt_Short,
                        SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
                }
            }
            catch (Exception ex)
            {
                Program.app.StatusBar.SetText(
                    $"خطأ أثناء تحميل بيانات المستخلص: {ex.Message}",
                    SAPbouiCOM.BoMessageTime.bmt_Short,
                    SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
        }
        #endregion
    }
}
#endregion


