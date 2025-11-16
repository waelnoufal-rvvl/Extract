#region All
//using SAPbouiCOM.Framework;
//using System;
//using System.Collections.Generic;
//using System.Xml;
//using SAPbouiCOM;
//using SAPbobsCOM;

//namespace Extract_1
//{
//    [FormAttribute("Extract_1.Form1", "Form1.b1f")]
//    class Form1 : UserFormBase
//    {
//        public Form1()
//        {
//        }

//        /// <summary>
//        /// Initialize components. Called by framework after form created.
//        /// </summary>
//        public override void OnInitializeComponent()
//        {
//            //                                    اسم المقاول
//            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_3").Specific));
//            this.EditText0 = ((SAPbouiCOM.EditText)(this.GetItem("Item_4").Specific));
//            //                                   نوع العمل
//            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_5").Specific));
//            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_6").Specific));
//            //                                  تاريخ العقد
//            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_8").Specific));
//            this.EditText2 = ((SAPbouiCOM.EditText)(this.GetItem("Item_9").Specific));
//            //                                 كود العقد
//            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_21").Specific));
//            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("Item_22").Specific));
//            //                             قيمة العقد
//            this.EditText4 = ((SAPbouiCOM.EditText)(this.GetItem("Item_24").Specific));
//            this.StaticText4 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_23").Specific));
//            //                              الفترة من
//            this.StaticText5 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_25").Specific));
//            this.EditText5 = ((SAPbouiCOM.EditText)(this.GetItem("Item_26").Specific));
//            //                         الفترة   الي 
//            this.StaticText10 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_29").Specific));
//            this.EditText9 = ((SAPbouiCOM.EditText)(this.GetItem("Item_30").Specific));
//            //                           كودالمقاول
//            this.StaticText12 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_32").Specific));
//            this.EditText10 = ((SAPbouiCOM.EditText)(this.GetItem("Item_33").Specific));
//            //                          نوع العقد
//            this.StaticText13 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_34").Specific));
//            this.ComboBox0 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_35").Specific));
//            this.ComboBox0.ComboSelectAfter += new SAPbouiCOM._IComboBoxEvents_ComboSelectAfterEventHandler(this.ComboBox0_ComboSelectAfter);
//            //                          رقم المشروع
//            this.StaticText14 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_36").Specific));
//            this.EditText12 = ((SAPbouiCOM.EditText)(this.GetItem("Item_37").Specific));
//            //                         القطاع
//            this.StaticText16 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_40").Specific));
//            this.ComboBox1 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_41").Specific));
//            //                       نوع المستخلص
//            this.StaticText17 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_42").Specific));
//            this.ComboBox2 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_43").Specific));
//            //                       اسم المشروع
//            this.StaticText18 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_44").Specific));
//            this.EditText16 = ((SAPbouiCOM.EditText)(this.GetItem("Item_45").Specific));
//            //                    عرض السعر
//            this.EditText6 = ((SAPbouiCOM.EditText)(this.GetItem("Item_0").Specific));
//            this.StaticText6 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_1").Specific));
//            this.EditText6.ChooseFromListAfter += new SAPbouiCOM._IEditTextEvents_ChooseFromListAfterEventHandler(this.EditText6_ChooseFromListAfter);
//            //                   المنطقة
//            this.EditText7 = ((SAPbouiCOM.EditText)(this.GetItem("Item_2").Specific));
//            this.StaticText7 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_7").Specific));
//            //                 رقم الوحدة 
//            this.EditText8 = ((SAPbouiCOM.EditText)(this.GetItem("Item_10").Specific));
//            this.StaticText8 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_12").Specific));
//            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("1").Specific));
//            this.Button0.ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(this.Button0_ClickBefore);
//            //       حالة العقد
//            this.StaticText9 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_17").Specific));
//            this.ComboBox3 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_18").Specific));
//            //       الحالة
//            this.StaticText11 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_19").Specific));
//            this.ComboBox4 = ((SAPbouiCOM.ComboBox)(this.GetItem("Item_20").Specific));
//            this.Matrix1 = ((SAPbouiCOM.Matrix)(this.GetItem("Item_11").Specific));
//            this.Folder1 = ((SAPbouiCOM.Folder)(this.GetItem("Item_15").Specific));
//            this.Folder2 = ((SAPbouiCOM.Folder)(this.GetItem("Item_16").Specific));
//            //  الشخص المسؤل
//            this.StaticText22 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_49").Specific));
//            this.EditText17 = ((SAPbouiCOM.EditText)(this.GetItem("Item_50").Specific));
//            //    عدد المستخلصات
//            this.StaticText15 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_27").Specific));
//            this.EditText11 = ((SAPbouiCOM.EditText)(this.GetItem("Item_28").Specific));
//            this.StaticText19 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_31").Specific));
//            this.EditText13 = ((SAPbouiCOM.EditText)(this.GetItem("Item_38").Specific));
//            this.StaticText20 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_39").Specific));
//            this.EditText14 = ((SAPbouiCOM.EditText)(this.GetItem("Item_46").Specific));
//            this.StaticText21 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_47").Specific));
//            this.EditText15 = ((SAPbouiCOM.EditText)(this.GetItem("Item_48").Specific));
//            this.OnCustomInitialize();

//        }


//        private double CalcPercentByIDs(SAPbouiCOM.Form oForm, string percId, string resId)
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

//                // حساب النسبة
//                double result = percent * number;

//                // وضع الناتج في EditText الفردي
//                edtResult.Value = result.ToString("0.00");

//                // تحديث الناتج المجمع (بإضافة النسبة الجديدة)
//                double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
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


//        // جداول لتخزين القيم الأصلية
//        // جداول لتخزين القيم الأصلية
//        private Dictionary<string, (int Left, int Top, int Width, int Height)> originalPositions;
//        private int baseFormWidth;
//        private int baseFormHeight;
//        private string currentFormUID;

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
//        //    Program.app.ItemEvent += App_ItemEvent;
//        //}

//        //private void App_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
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




//        private void ClearAllFields(SAPbouiCOM.Form oForm)
//        {
//            try
//            {
//                oForm.Freeze(true); // علشان الأداء يكون أسرع ومفيش فلاش بالشاشة

//                foreach (SAPbouiCOM.Item item in oForm.Items)
//                {
//                    // لو العنصر EditText → امسح القيمة
//                    if (item.Specific is SAPbouiCOM.EditText editText)
//                    {
//                        editText.Value = string.Empty;
//                    }
//                    // لو العنصر ComboBox → امسح الاختيار

//                }
//                SAPbouiCOM.Matrix oMatrix = (SAPbouiCOM.Matrix)oForm.Items.Item("Item_11").Specific;
//                oMatrix.Clear();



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
//        /// <summary>
//        /// Initialize form event. Called by framework before form creation.
//        /// </summary>
//        private void EnableFormScroll(SAPbouiCOM.Form oForm)
//        {
//            try
//            {
//                // لو الـ Rectangle موجود قبل كده ما نضيفوش تاني
//                if (oForm.Items.Item("rectScroll") != null)
//                    return;
//            }
//            catch
//            {
//                // لو مش موجود يكمل
//            }

//            // نضيف Rectangle
//            SAPbouiCOM.Item rectItem = oForm.Items.Add("rectScroll", SAPbouiCOM.BoFormItemTypes.it_RECTANGLE);
//            rectItem.Left = 5;
//            rectItem.Top = 5;
//            rectItem.Width = oForm.Width + 300;   // العرض أكبر من الفورم
//            rectItem.Height = oForm.Height + 600; // الطول أكبر من الفورم

//            // نخليه مخفي عشان مايبانش
//            rectItem.Visible = false;
//        }

//        private SAPbouiCOM.UserDataSource dsDate;
//       public void FillAllCombos(SAPbouiCOM.Form oForm)
//{
//    SAPbobsCOM.Recordset rs;
//    SAPbouiCOM.ComboBox cmb;

//    // ============ 1) نوع العقد ============
//    rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
//    rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");

//    cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_35").Specific;
//    for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//        cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//    while (!rs.EoF)
//    {
//        string code = rs.Fields.Item("Code").Value.ToString();
//        string name = rs.Fields.Item("Name").Value.ToString();
//        cmb.ValidValues.Add(name, "");
//        rs.MoveNext();
//    }

//    // ============ 2) القطاع ============
//    rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");
//    cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_41").Specific;
//    for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//        cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//    while (!rs.EoF)
//    {
//        cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
//        rs.MoveNext();
//    }

//    // ============ 3) نوع المستخلص ============
//    rs.DoQuery(@"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");
//    cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_43").Specific;
//    for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//        cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//    while (!rs.EoF)
//    {
//        cmb.ValidValues.Add(rs.Fields.Item("Name").Value.ToString(), "");
//        rs.MoveNext();
//    }

//    // ============ 4) حالة العقد ============
//    cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_18").Specific;
//    for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//        cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//    cmb.ValidValues.Add("موافق", "");
//    cmb.ValidValues.Add("مرفوض", "");
//    cmb.ValidValues.Add("معلق", "");

//    // ============ 5) الحالة ============
//    cmb = (SAPbouiCOM.ComboBox)oForm.Items.Item("Item_20").Specific;
//    for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
//        cmb.ValidValues.Remove(i, SAPbouiCOM.BoSearchKey.psk_Index);

//    cmb.ValidValues.Add("مفتوح", "");
//    cmb.ValidValues.Add("مغلق", "");

//    // ============ اختيارات افتراضية ============
//    // مفيش Recordset.Rows.Count، فنقدر نستخدم Select(0) لو في عناصر
//    if (oForm.Items.Item("Item_35") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_35").Specific).ValidValues.Count > 0)
//        ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_35").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);

//    if (oForm.Items.Item("Item_41") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_41").Specific).ValidValues.Count > 0)
//        ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_41").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);

//    if (oForm.Items.Item("Item_43") != null && ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_43").Specific).ValidValues.Count > 0)
//        ((SAPbouiCOM.ComboBox)oForm.Items.Item("Item_43").Specific).Select(0, SAPbouiCOM.BoSearchKey.psk_Index);
//}


//        //        ((SAPbouiCOM.EditText)oForm.Items.Item("Item_6").Specific).Active = true;





//        private void EnableFields(SAPbouiCOM.Form oForm, bool enable)
//        {


//            oForm.Items.Item("Item_22").Enabled = enable; // Contract Code
//            oForm.Items.Item("Item_11").Enabled = enable; // Matrix
//            oForm.Items.Item("Item_24").Enabled = enable;
//            oForm.Items.Item("Item_33").Enabled = enable;
//            oForm.Items.Item("Item_4").Enabled = enable;

//            oForm.Items.Item("Item_0").Enabled = enable;

//        }


//        private void Application_ItemEvent(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;
//            try
//            {
//                SAPbouiCOM.Form oForm = Program.app.Forms.Item(FormUID);

//                if (pVal.EventType == SAPbouiCOM.BoEventTypes.et_FORM_ACTIVATE)

//                {
//                    switch (oForm.Mode)
//                    {
//                        case SAPbouiCOM.BoFormMode.fm_ADD_MODE:
//                            EnableFields(oForm, true); // Add → كل شيء enabled
//                            break;

//                        case SAPbouiCOM.BoFormMode.fm_FIND_MODE:
//                            EnableFields(oForm, true); // Find → كل شيء enabled
//                            break;

//                        case SAPbouiCOM.BoFormMode.fm_OK_MODE:
//                            EnableFields(oForm, false); // بعد OK → بعض الحقول disabled
//                            break;
//                        case SAPbouiCOM.BoFormMode.fm_UPDATE_MODE:
//                            EnableFields(oForm, false); // بعد OK → بعض الحقول disabled
//                            break;
//                    }
//                }
//            }
//            catch { }
//        }









//        /// <summary>
//        /// 
//        /// </summary>
//        private void OnCustomInitialize()
//        {
//            EditText6.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
//            EditText3.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
//            EditText4.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
//            EditText10.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
//            EditText0.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
//            Matrix1.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);

//            SAPbouiCOM.Form Form = Program.app.Forms.ActiveForm;
//            Program.app.StatusBar.SetText("Form TypeEx: " + Form.TypeEx, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);

//            EnableFormScroll((Form)this.UIAPIRawForm);
//            bool dsExists = true;
//            try { var ds = this.UIAPIRawForm.DataSources.UserDataSources.Item("dsDate"); }
//            catch { dsExists = false; }

//            if (!dsExists)
//            {
//                this.UIAPIRawForm.DataSources.UserDataSources.Add("dsDate", BoDataType.dt_DATE, 10);
//            }



//            // ---- 2. عمل Binding للحقول (بعد ما UserDataSource اتعمل) ----
//            //EditText2.DataBind.SetBound(true, "", "dsDate"); // تاريخ العقد
//            //EditText9.DataBind.SetBound(true, "", "dsDate"); // الفترة الي
//            //EditText5.DataBind.SetBound(true, "", "dsDate"); //
//            // ---- تكبير النصوص العربية ----
//            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;

//            // Loop to adjust static items (your existing logic)
//            foreach (SAPbouiCOM.Item item in oForm.Items)
//            {
//                if (item.Type == SAPbouiCOM.BoFormItemTypes.it_STATIC)
//                {
//                    item.Height = 22; // زيادة الارتفاع عشان النص يظهر كامل
//                }
//            }
//            foreach (SAPbouiCOM.Item item in oForm.Items)
//            {
//                if (item.Type == SAPbouiCOM.BoFormItemTypes.it_COMBO_BOX)
//                {
//                    item.Height = 22; // زيادة الارتفاع عشان النص يظهر كامل
//                }
//            }
//            foreach (SAPbouiCOM.Item item in oForm.Items)
//            {
//                if (item.Type == SAPbouiCOM.BoFormItemTypes.it_EDIT)
//                {
//                    // زوّد الارتفاع شوية عشان الحروف تظهر كاملة
//                    item.Height = 22;
//                }
//            }




//            // ---- الوصول لمجموعة الـ CFL ----
//            SAPbouiCOM.ChooseFromListCollection cfls = this.UIAPIRawForm.ChooseFromLists;

//            bool cflExists = true;
//            try { var existing = cfls.Item("CFL_0"); }
//            catch { cflExists = false; }

//            if (!cflExists)
//            {
//                SAPbouiCOM.ChooseFromListCreationParams cflParams =
//                    (SAPbouiCOM.ChooseFromListCreationParams)
//                    Program.app.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_ChooseFromListCreationParams);

//                cflParams.MultiSelection = false;
//                cflParams.ObjectType = "23"; // Sales Quotation
//                cflParams.UniqueID = "CFL_0";

//                cfls.Add(cflParams);
//            }

//            // ---- تحقق من وجود UserDataSource ----


//            // ---- إجبار الـ CFL يبان ----
//            this.EditText6.ChooseFromListUID = "CFL_0";
//            this.EditText6.ChooseFromListAlias = "DocNum";

//            // ---- تحديث الـ Form ----
//            FillAllCombos(oForm);
//            oForm.ClientHeight += 200;

//        }











//        private SAPbouiCOM.Matrix Matrix0;
//        private SAPbouiCOM.StaticText StaticText0;
//        private SAPbouiCOM.EditText EditText0;
//        private SAPbouiCOM.StaticText StaticText10;
//        private SAPbouiCOM.EditText EditText9;
//        private SAPbouiCOM.StaticText StaticText12;
//        private SAPbouiCOM.EditText EditText10;
//        private SAPbouiCOM.StaticText StaticText13;
//        private SAPbouiCOM.StaticText StaticText14;
//        private SAPbouiCOM.EditText EditText12;
//        private SAPbouiCOM.StaticText StaticText16;
//        private SAPbouiCOM.StaticText StaticText17;
//        private SAPbouiCOM.StaticText StaticText18;
//        private SAPbouiCOM.EditText EditText16;
//        private SAPbouiCOM.StaticText StaticText1;
//        private SAPbouiCOM.EditText EditText1;
//        private SAPbouiCOM.StaticText StaticText2;
//        private SAPbouiCOM.EditText EditText2;
//        private SAPbouiCOM.StaticText StaticText3;
//        private SAPbouiCOM.EditText EditText3;
//        private SAPbouiCOM.StaticText StaticText5;
//        private SAPbouiCOM.EditText EditText5;
//        private SAPbouiCOM.EditText EditText4;
//        private SAPbouiCOM.StaticText StaticText4;
//        private SAPbouiCOM.Matrix Matrix1;
//        private SAPbouiCOM.EditText EditText6;
//        private SAPbouiCOM.StaticText StaticText6;
//        private SAPbouiCOM.EditText EditText7;

//        public void OnInitializeFormEvents()
//        {


//        }

//        private SAPbouiCOM.StaticText StaticText7;
//        private SAPbouiCOM.EditText EditText8;
//        private SAPbouiCOM.StaticText StaticText8;

//        private void EditText6_ChooseFromListAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            bool action_happen = false;
//            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
//            try
//            {
//                SAPbouiCOM.ISBOChooseFromListEventArg cfl = (SAPbouiCOM.ISBOChooseFromListEventArg)pVal;
//                if (cfl.SelectedObjects == null) return;

//                SAPbouiCOM.DataTable oDataTable = cfl.SelectedObjects;

//                // Get DocNum and CardCode from CFL
//                string CardCode = oDataTable.GetValue("CardName", 0).ToString();
//                string DocNum = oDataTable.GetValue("DocNum", 0).ToString();
//                string doctotal = oDataTable.GetValue("DocTotal", 0).ToString();
//                string CardName = oDataTable.GetValue("CardCode", 0).ToString();
//                if (EditText6 != null) EditText6.Value = DocNum;
//                if (EditText0 != null) EditText0.Value = CardCode;
//                if (EditText4 != null) EditText4.Value = doctotal;
//                if (EditText10 != null) EditText10.Value = CardName;

//                int docNum = int.Parse(DocNum);


//                if (Program.company == null || !Program.company.Connected)
//                {
//                    Program.app.SetStatusBarMessage("Company object is not connected.", SAPbouiCOM.BoMessageTime.bmt_Short, true);
//                    return;
//                }

//                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//                // Use DocNum for query
//                string sql = $@"
//    SELECT 
//        Q.""ItemCode"",
//        Q.""Dscription"",
//        Q.""Quantity"",
//        Q.""Price"",
//        Q.""DiscPrcnt"",
//        Q.""VatPrcnt"",
//        Q.""VatGroup"",
//        V.""Rate"" AS ""TaxRateFromOVTG"",

//        -- 🟢 Price after discount (per unit)
//        (Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100)) AS ""NetAfterDisc"",

//        -- 🟢 Tax value per unit
//        ((Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100)) * (V.""Rate"" / 100)) AS ""TaxValue"",

//        -- 🟢 Gross price per unit (after discount + tax)
//        (Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100) * (1 + V.""Rate"" / 100)) AS ""GrossAfterDiscAndTax"",

//        -- 🟢 Total for line (quantity included)
//        (Q.""Quantity"" * Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100) * (1 + V.""Rate"" / 100)) AS ""TotalAfterDiscAndTax"",

//        Q.""LineTotal""

//    FROM QUT1 Q
//    INNER JOIN OQUT H ON Q.""DocEntry"" = H.""DocEntry""
//    LEFT JOIN OVTG V ON Q.""VatGroup"" = V.""Code""
//    WHERE H.""DocNum"" = {docNum}";



//                rs.DoQuery(sql);

//                // Initialize matrix if needed
//                if (Matrix1.RowCount > 0)
//                {
//                    Matrix1.Clear();
//                }


//                for (int row = 1; row <= rs.RecordCount; row++)
//                {
//                    Matrix1.AddRow();

//                    string itemCode = rs.Fields.Item("ItemCode").Value.ToString();
//                    string desc = rs.Fields.Item("Dscription").Value.ToString();
//                    string qty = rs.Fields.Item("Quantity").Value.ToString();
//                    string price = rs.Fields.Item("GrossAfterDiscAndTax").Value.ToString();
//                    string total = rs.Fields.Item("LineTotal").Value.ToString();

//                    ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_0").Cells.Item(row).Specific).Value = desc;
//                    ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_3").Cells.Item(row).Specific).Value = qty;
//                    ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_2").Cells.Item(row).Specific).Value = price;
//                    ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_5").Cells.Item(row).Specific).Value = total;
//                    ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_1").Cells.Item(row).Specific).Value = itemCode;

//                    // 🎯 Fill ComboBox "colPhase" for this row based on ItemCode
//                    SAPbouiCOM.ComboBox cmbPhase = (SAPbouiCOM.ComboBox)Matrix1.Columns.Item("Col_6").Cells.Item(row).Specific;

//                    // clear old values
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

//                    System.Runtime.InteropServices.Marshal.ReleaseComObject(rsPhase);
//                    rs.MoveNext();
//                }

//                action_happen = true;
//                Matrix1.AutoResizeColumns();
//                Matrix1.FlushToDataSource();
//                Matrix1.LoadFromDataSource();

//                System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("CFL Error: " + ex.Message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }

//        private Button Button0;

//        private Dictionary<string, string> GetHeaderData()
//        {
//            var headerData = new Dictionary<string, string>();

//            headerData["ContractorName"] = EditText0?.Value ?? "";
//            headerData["WorkType"] = EditText1?.Value ?? "";
//            headerData["ContractDate"] = EditText2?.Value ?? "";
//            headerData["ContractCode"] = EditText3?.Value ?? "";
//            headerData["ContractValue"] = EditText4?.Value ?? "";
//            headerData["PeriodFrom"] = EditText5?.Value ?? "";
//            headerData["PeriodTo"] = EditText9?.Value ?? "";
//            headerData["ContractorCode"] = EditText10?.Value ?? "";
//            headerData["ContractType"] = ComboBox0?.Value ?? "";
//            headerData["ProjectNo"] = EditText12?.Value ?? "";   // ✅ خليها ProjectCode عشان تبقى زي الـ UDT
//            headerData["Sector"] = ComboBox1?.Value ?? "";
//            headerData["ExtractType"] = ComboBox2?.Value ?? "";
//            headerData["ProjectName"] = EditText16?.Value ?? "";
//            headerData["QuotationNum"] = EditText6?.Value ?? "";   // ✅ نفس الاسم زي الـ UDT
//            headerData["Region"] = EditText7?.Value ?? "";
//            headerData["UnitNum"] = EditText8?.Value ?? "";        // ✅ نفس الاسم زي الـ UDT
//            headerData["contractStatus"] = ComboBox3?.Value ?? "";
//            headerData["Status"] = ComboBox4?.Value ?? "";
//            headerData["Admin"] = EditText17?.Value ?? "";



//            return headerData;
//        }






//        private void AddUDO(Dictionary<string, string> headerData)
//        {
//            // 🔹 احصل على الـ GeneralService للـ UDO
//            SAPbobsCOM.GeneralService oGeneralService =
//                (SAPbobsCOM.GeneralService)Program.company.GetCompanyService().GetGeneralService("UDO_Contract1");

//            SAPbobsCOM.GeneralData oGeneralData =
//                (SAPbobsCOM.GeneralData)oGeneralService.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralData);

//            // ================================
//            // 🟢 الهيدر (Header)
//            // ================================
//            if (headerData["ContractCode"].Trim() == "")
//            {
//                Program.app.SetStatusBarMessage("اختار المرحلة",
//                  SAPbouiCOM.BoMessageTime.bmt_Short, true);
//                return;
//            }
//            oGeneralData.SetProperty("U_ContractorCode", headerData["ContractorCode"]);
//            oGeneralData.SetProperty("U_ContractorName", headerData["ContractorName"]);
//            oGeneralData.SetProperty("U_WorkType", headerData["WorkType"]);
//            //oGeneralData.SetProperty("U_ContractDate", headerData["ContractDate"]);
//            oGeneralData.SetProperty("U_ContractCode", headerData["ContractCode"]);
//            oGeneralData.SetProperty("U_ContractValue", headerData["ContractValue"]);

//            if (DateTime.TryParseExact(headerData["ContractDate"], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime cd))
//                oGeneralData.SetProperty("U_ContractDate", cd);

//            if (DateTime.TryParseExact(headerData["PeriodFrom"], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pf))
//                oGeneralData.SetProperty("U_PeriodFrom", pf);

//            if (DateTime.TryParseExact(headerData["PeriodTo"], "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime pt))
//                oGeneralData.SetProperty("U_PeriodTo", pt);
//            // oGeneralData.SetProperty("U_PeriodFrom", headerData["PeriodFrom"]);
//            // oGeneralData.SetProperty("U_PeriodTo", headerData["PeriodTo"]);
//            oGeneralData.SetProperty("U_ContractType", headerData["ContractType"]);
//            oGeneralData.SetProperty("U_Sector", headerData["Sector"]);
//            oGeneralData.SetProperty("U_ExtractType", headerData["ExtractType"]);
//            oGeneralData.SetProperty("U_ProjectName", headerData["ProjectName"]);
//            oGeneralData.SetProperty("U_QuotationNum", headerData["QuotationNum"]);
//            oGeneralData.SetProperty("U_ProjectNo", headerData["ProjectNo"]);
//            oGeneralData.SetProperty("U_Region", headerData["Region"]);
//            oGeneralData.SetProperty("U_UnitNum", headerData["UnitNum"]);
//            oGeneralData.SetProperty("U_contractStatus", headerData["contractStatus"]);
//            oGeneralData.SetProperty("U_Status", headerData["Status"]);
//            oGeneralData.SetProperty("U_Admin", headerData["Admin"]);

//            // ================================
//            // 🟢 السطور (Lines) من الماتريكس
//            // ================================
//            SAPbobsCOM.GeneralDataCollection oChildren = oGeneralData.Child("CONTRACT1_LINES");

//            for (int i = 1; i <= Matrix1.RowCount; i++)
//            {
//                string itemCode = ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_1").Cells.Item(i).Specific).Value;
//                string desc = ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_0").Cells.Item(i).Specific).Value;
//                string qty = ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_3").Cells.Item(i).Specific).Value;
//                string price = ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_2").Cells.Item(i).Specific).Value;
//                string total = ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_5").Cells.Item(i).Specific).Value;
//                string note = ((SAPbouiCOM.EditText)Matrix1.Columns.Item("Col_4").Cells.Item(i).Specific).Value;


//                SAPbobsCOM.GeneralData oChild = oChildren.Add();
//                try
//                {
//                    string phase = ((SAPbouiCOM.ComboBox)Matrix1.Columns.Item("Col_6").Cells.Item(i).Specific).Selected.Value;
//                    oChild.SetProperty("U_Phase", phase);
//                }
//                catch (Exception)
//                {
//                    Program.app.SetStatusBarMessage("اختار المرحلة",
//                   SAPbouiCOM.BoMessageTime.bmt_Short, true);

//                    return;
//                }

//                if (string.IsNullOrWhiteSpace(itemCode)) continue;
//                oChild.SetProperty("U_ContractCode", headerData["ContractCode"]);
//                oChild.SetProperty("U_ItemCode", itemCode);
//                oChild.SetProperty("U_Description", desc);
//                oChild.SetProperty("U_Quantity", qty);
//                oChild.SetProperty("U_Price", price);
//                oChild.SetProperty("U_LineTotal", total);
//                oChild.SetProperty("U_Notes", note);

//            }

//            // ================================
//            // 🟢 إضافة السجل للـ UDO
//            // ================================
//            SAPbobsCOM.GeneralDataParams oParams = oGeneralService.Add(oGeneralData);

//            Program.app.SetStatusBarMessage("✅ تم إضافة العقد بنجاح! DocEntry = " +
//                oParams.GetProperty("DocEntry"), SAPbouiCOM.BoMessageTime.bmt_Short, false);
//        }


//        private bool ContractExists(string contractCode, out int docEntry)
//        {
//            docEntry = -1;

//            SAPbobsCOM.Recordset rs =
//                (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

//            rs.DoQuery($@"SELECT ""DocEntry"",""U_ContractCode""
//                  FROM ""@CONTRACT1_HDR""
//                  WHERE ""U_ContractCode"" = '{contractCode}'");

//            if (rs.RecordCount > 0)
//            {
//                docEntry = (int)rs.Fields.Item("DocEntry").Value;
//                return true;
//            }

//            return false;
//        }

//        private void Button0_ClickBefore(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;
//            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
//            if (pVal.FormMode == 0) // form mode
//            {


//            }
//            else if (pVal.FormMode == 1)
//            {



//            }
//            else if (pVal.FormMode == 2)
//            {


//            }

//            else if (pVal.FormMode == 3)
//            {
//                BubbleEvent = false;

//                var headerData = GetHeaderData();
//                string contractCode = headerData["ContractCode"];

//                if (string.IsNullOrWhiteSpace(contractCode))
//                {
//                    Program.app.SetStatusBarMessage("⚠️ برجاء إدخال كود العقد!", SAPbouiCOM.BoMessageTime.bmt_Short, true);
//                    return;
//                }

//                // ✅ تحقق من وجود العقد
//                if (ContractExists(contractCode, out int docEntry))
//                {
//                    Program.app.SetStatusBarMessage("❌ العقد موجود بالفعل (DocEntry: " + docEntry + ")، لا يمكن الإضافة مرة أخرى!",
//                        SAPbouiCOM.BoMessageTime.bmt_Short, true);
//                    return;
//                }

//                // ✅ إضافة جديدة للـ UDO
//                AddUDO(headerData);
//                ClearAllFields(oForm);
//            }
//        }


//        public static void AddExtract()
//        {
//            // 1. Get UDO Service
//            GeneralService oGeneralService =
//                (GeneralService)Program.company.GetCompanyService().GetGeneralService("UDO_Contract1");

//            // 2. Create GeneralData for Header
//            GeneralData oGeneralData =
//                (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

//            // ---------------- HEADER FIELDS ----------------
//            oGeneralData.SetProperty("U_ContractorCode", "C002");
//            oGeneralData.SetProperty("U_ContractorName", "def Construction");
//            oGeneralData.SetProperty("U_WorkType", "Civil Works");
//            oGeneralData.SetProperty("U_ContractDate", DateTime.Now);
//            oGeneralData.SetProperty("U_ContractCode", "133");
//            oGeneralData.SetProperty("U_ContractValue", 110000.00);
//            oGeneralData.SetProperty("U_PeriodFrom", DateTime.Now);
//            oGeneralData.SetProperty("U_PeriodTo", DateTime.Now.AddMonths(3));
//            oGeneralData.SetProperty("U_ContractType", "Annual");
//            oGeneralData.SetProperty("U_Sector", "Infrastructure");
//            oGeneralData.SetProperty("U_ExtractType", "Monthly");
//            oGeneralData.SetProperty("U_ProjectName", "Mall Expansion");
//            oGeneralData.SetProperty("U_QuotationNum", 566);
//            oGeneralData.SetProperty("U_ProjectNo", 1101);
//            oGeneralData.SetProperty("U_Region", "North");
//            oGeneralData.SetProperty("U_UnitNum", "Unit-45");

//            // ---------------- CHILD LINES ----------------
//            GeneralDataCollection oChildren = oGeneralData.Child("Contract1_LINES");

//            // Line 1
//            GeneralData oChild = oChildren.Add();
//            oChild.SetProperty("U_ContractCode", "122");
//            oChild.SetProperty("U_ItemCode", "ITM001");
//            oChild.SetProperty("U_Description", "Concrete Work");
//            oChild.SetProperty("U_Quantity", 50);
//            oChild.SetProperty("U_Price", 200);
//            oChild.SetProperty("U_LineTotal", 50 * 200);

//            // Line 2
//            oChild = oChildren.Add();
//            oChild.SetProperty("U_ContractCode", "122");
//            oChild.SetProperty("U_ItemCode", "ITM002");
//            oChild.SetProperty("U_Description", "Star Work");
//            oChild.SetProperty("U_Quantity", 30);
//            oChild.SetProperty("U_Price", 500);
//            oChild.SetProperty("U_LineTotal", 30 * 500);

//            // Line 3
//            oChild = oChildren.Add();
//            oChild.SetProperty("U_ContractCode", "122");
//            oChild.SetProperty("U_ItemCode", "ITM003");
//            oChild.SetProperty("U_Description", "Grass Installation");
//            oChild.SetProperty("U_Quantity", 10);
//            oChild.SetProperty("U_Price", 1000);
//            oChild.SetProperty("U_LineTotal", 10 * 1000);

//            // 3. Commit to SAP
//            try
//            {
//                GeneralDataParams oParams = oGeneralService.Add(oGeneralData);
//                Program.app.SetStatusBarMessage("UDO record created. DocEntry: " +
//                    oParams.GetProperty("DocEntry"), SAPbouiCOM.BoMessageTime.bmt_Short, false);
//            }
//            catch (Exception ex)
//            {
//                Program.app.SetStatusBarMessage("Error creating UDO: " + ex.Message,
//                    SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }

//        private void Button1_ClickBefore(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;
//            AddExtract();

//        }

//        private Button Button2;

//        private void Form_ResizeAfter(SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = (Form)this.UIAPIRawForm;
//            baseFormHeight = oForm.Height;
//            baseFormWidth = oForm.Width;


//            Button0.Item.Top = baseFormHeight - (Button0.Item.Height + 50);

//        }

//        private ComboBox ComboBox0;
//        private ComboBox ComboBox1;
//        private ComboBox ComboBox2;
//        private StaticText StaticText9;
//        private ComboBox ComboBox3;
//        private StaticText StaticText11;
//        private ComboBox ComboBox4;
//        private Folder Folder0;
//        private Folder Folder1;
//        private Folder Folder2;
//        private StaticText StaticText15;
//        private EditText EditText11;
//        private StaticText StaticText19;
//        private EditText EditText13;
//        private StaticText StaticText20;
//        private EditText EditText14;
//        private StaticText StaticText21;
//        private EditText EditText15;
//        private StaticText StaticText22;
//        private EditText EditText17;

//        private void ComboBox0_ComboSelectAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            string selectedcode = ComboBox0.Selected.Value;
//            string selecteddesc = ComboBox0.Selected.Description;
//        }
//        private void EditText27_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_29", "Item_43"); // خصم
//        }

//        private void EditText28_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_46", "Item_45"); // صافي
//        }

//        private void EditText29_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_47", "Item_51"); // تأمينات أعمال
//        }

//        private void EditText30_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_48", "Item_53"); // تأمينات عامة
//        }

//        private void EditText31_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_49", "Item_55"); // خصم العربون
//        }

//        private void EditText32_LostFocusAfter(object sboObject, SAPbouiCOM.SBOItemEventArg pVal)
//        {
//            try
//            {
//                SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;

//                // جلب EditTexts
//                SAPbouiCOM.EditText edtValue = (SAPbouiCOM.EditText)oForm.Items.Item("Item_32").Specific; // القيمة اللي المستخدم دخلها
//                SAPbouiCOM.EditText edtTotal = (SAPbouiCOM.EditText)oForm.Items.Item("Item_62").Specific; // الإجمالي المجمع

//                // تحويل القيم لأرقام
//                double newValue = string.IsNullOrEmpty(edtValue.Value) ? 0 : Convert.ToDouble(edtValue.Value);
//                double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);

//                // جمع القيمة الجديدة على الإجمالي
//                double newTotal = currentTotal + newValue;

//                // تحديث EditText الإجمالي
//                edtTotal.Value = newTotal.ToString("0.00");
//            }
//            catch (Exception ex)
//            {
//                SAPbouiCOM.Framework.Application.SBO_Application.MessageBox("Error in EditText32_LostFocusAfter: " + ex.Message);
//            }
//        }

//        private void EditText33_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_67", "Item_59"); // ضرائب // خصم دفعات سابقة
//        }
//        private void EditText34_LostFocusAfter(object sboObject, SBOItemEventArg pVal)
//        {
//            SAPbouiCOM.Form oForm = SAPbouiCOM.Framework.Application.SBO_Application.Forms.ActiveForm;
//            CalcPercentByIDs(oForm, "Item_68", "Item_61"); // ضرائب // خصم دفعات سابقة
//        }
//    }
//} 
#endregion

#region Form1 - Fixed Version
using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SAPbouiCOM;
using SAPbobsCOM;

namespace Extract_1
{
    [FormAttribute("Extract_1.Form1", "Form1.b1f")]
    class Form1 : UserFormBase
    {
        #region Constructor
        public Form1()
        {
        }
        #endregion

        #region Form Initialization
        public override void OnInitializeComponent()
        {
            this.StaticText23 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_27").Specific));
            this.EditText18 = ((SAPbouiCOM.EditText)(this.GetItem("Item_28").Specific));
            this.StaticText24 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_31").Specific));
            this.EditText19 = ((SAPbouiCOM.EditText)(this.GetItem("Item_38").Specific));
            this.StaticText25 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_39").Specific));
            this.EditText20 = ((SAPbouiCOM.EditText)(this.GetItem("Item_46").Specific));
            this.StaticText26 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_47").Specific));
            this.EditText21 = ((SAPbouiCOM.EditText)(this.GetItem("Item_48").Specific));
            this.OnCustomInitialize();

        }

        private void InitializeControls()
        {
            // اسم المقاول
            this.StaticText0 = ((StaticText)(this.GetItem("Item_3").Specific));
            this.EditText0 = ((EditText)(this.GetItem("Item_4").Specific));

            // نوع العمل
            this.StaticText1 = ((StaticText)(this.GetItem("Item_5").Specific));
            this.EditText1 = ((EditText)(this.GetItem("Item_6").Specific));

            // تاريخ العقد
            this.StaticText2 = ((StaticText)(this.GetItem("Item_8").Specific));
            this.EditText2 = ((EditText)(this.GetItem("Item_9").Specific));

            // كود العقد
            this.StaticText3 = ((StaticText)(this.GetItem("Item_21").Specific));
            this.EditText3 = ((EditText)(this.GetItem("Item_22").Specific));

            // قيمة العقد
            this.EditText4 = ((EditText)(this.GetItem("Item_24").Specific));
            this.StaticText4 = ((StaticText)(this.GetItem("Item_23").Specific));

            // الفترة من
            this.StaticText5 = ((StaticText)(this.GetItem("Item_25").Specific));
            this.EditText5 = ((EditText)(this.GetItem("Item_26").Specific));

            // الفترة الي
            this.StaticText10 = ((StaticText)(this.GetItem("Item_29").Specific));
            this.EditText9 = ((EditText)(this.GetItem("Item_30").Specific));

            // كود المقاول
            this.StaticText12 = ((StaticText)(this.GetItem("Item_32").Specific));
            this.EditText10 = ((EditText)(this.GetItem("Item_33").Specific));

            // نوع العقد
            this.StaticText13 = ((StaticText)(this.GetItem("Item_34").Specific));
            this.ComboBox0 = ((ComboBox)(this.GetItem("Item_35").Specific));
            this.ComboBox0.ComboSelectAfter += ComboBox0_ComboSelectAfter;

            // رقم المشروع
            this.StaticText14 = ((StaticText)(this.GetItem("Item_36").Specific));
            this.EditText12 = ((EditText)(this.GetItem("Item_37").Specific));

            // القطاع
            this.StaticText16 = ((StaticText)(this.GetItem("Item_40").Specific));
            this.ComboBox1 = ((ComboBox)(this.GetItem("Item_41").Specific));

            // نوع المستخلص
            this.StaticText17 = ((StaticText)(this.GetItem("Item_42").Specific));
            this.ComboBox2 = ((ComboBox)(this.GetItem("Item_43").Specific));

            // اسم المشروع
            this.StaticText18 = ((StaticText)(this.GetItem("Item_44").Specific));
            this.EditText16 = ((EditText)(this.GetItem("Item_45").Specific));

            // عرض السعر
            this.EditText6 = ((EditText)(this.GetItem("Item_0").Specific));
            this.StaticText6 = ((StaticText)(this.GetItem("Item_1").Specific));
            this.EditText6.ChooseFromListAfter += EditText6_ChooseFromListAfter;

            // المنطقة
            this.EditText7 = ((EditText)(this.GetItem("Item_2").Specific));
            this.StaticText7 = ((StaticText)(this.GetItem("Item_7").Specific));

            // رقم الوحدة
            this.EditText8 = ((EditText)(this.GetItem("Item_10").Specific));
            this.StaticText8 = ((StaticText)(this.GetItem("Item_12").Specific));

            // Button
            this.Button0 = ((Button)(this.GetItem("1").Specific));
            this.Button0.ClickBefore += Button0_ClickBefore;

            // حالة العقد
            this.StaticText9 = ((StaticText)(this.GetItem("Item_17").Specific));
            this.ComboBox3 = ((ComboBox)(this.GetItem("Item_18").Specific));

            // الحالة
            this.StaticText11 = ((StaticText)(this.GetItem("Item_19").Specific));
            this.ComboBox4 = ((ComboBox)(this.GetItem("Item_20").Specific));

            // Matrix
            this.Matrix1 = ((Matrix)(this.GetItem("Item_11").Specific));

            // Folders
            this.Folder1 = ((Folder)(this.GetItem("Item_15").Specific));
            this.Folder2 = ((Folder)(this.GetItem("Item_16").Specific));

            // الشخص المسؤول
            this.StaticText22 = ((StaticText)(this.GetItem("Item_49").Specific));
            this.EditText17 = ((EditText)(this.GetItem("Item_50").Specific));

            // عدد المستخلصات
            this.StaticText15 = ((StaticText)(this.GetItem("Item_27").Specific));
            this.EditText11 = ((EditText)(this.GetItem("Item_28").Specific));

            // Additional fields
            this.StaticText19 = ((StaticText)(this.GetItem("Item_31").Specific));
            this.EditText13 = ((EditText)(this.GetItem("Item_38").Specific));
            this.StaticText20 = ((StaticText)(this.GetItem("Item_39").Specific));
            this.EditText14 = ((EditText)(this.GetItem("Item_46").Specific));
            this.StaticText21 = ((StaticText)(this.GetItem("Item_47").Specific));
            this.EditText15 = ((EditText)(this.GetItem("Item_48").Specific));
        }
        #endregion

        #region Custom Initialization
        private void OnCustomInitialize()
        {
            try
            {
                Form oForm = (Form)this.UIAPIRawForm;

                // Initialize all controls first
                InitializeControls();

                // Set auto-managed attributes
                SetAutoManagedAttributes();

                // Initialize UserDataSource
                InitializeUserDataSource();

                // Enable form scroll
                EnableFormScroll(oForm);

                // Adjust item heights for Arabic text
                AdjustItemHeights(oForm);

                // Initialize Choose From List
                InitializeChooseFromList();

                // Fill combo boxes
                FillAllCombos(oForm);

                // Adjust form height
                oForm.ClientHeight += 200;

                ShowMessage("Form initialized successfully", false);
            }
            catch (Exception ex)
            {
                LogError("OnCustomInitialize", ex);
            }
        }

        private void SetAutoManagedAttributes()
        {
            EditText6.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
            EditText3.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
            EditText4.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
            EditText10.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
            EditText0.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
            Matrix1.Item.SetAutoManagedAttribute(BoAutoManagedAttr.ama_Editable, 1, BoModeVisualBehavior.mvb_False);
        }

        private void InitializeUserDataSource()
        {
            bool dsExists = true;
            try
            {
                var ds = this.UIAPIRawForm.DataSources.UserDataSources.Item("dsDate");
            }
            catch
            {
                dsExists = false;
            }

            if (!dsExists)
            {
                this.UIAPIRawForm.DataSources.UserDataSources.Add("dsDate", BoDataType.dt_DATE, 10);
            }
        }

        private void AdjustItemHeights(Form oForm)
        {
            foreach (Item item in oForm.Items)
            {
                if (item.Type == BoFormItemTypes.it_STATIC ||
                    item.Type == BoFormItemTypes.it_COMBO_BOX ||
                    item.Type == BoFormItemTypes.it_EDIT)
                {
                    item.Height = 22;
                }
            }
        }

        private void InitializeChooseFromList()
        {
            ChooseFromListCollection cfls = this.UIAPIRawForm.ChooseFromLists;
            bool cflExists = true;

            try
            {
                var existing = cfls.Item("CFL_0");
            }
            catch
            {
                cflExists = false;
            }

            if (!cflExists)
            {
                ChooseFromListCreationParams cflParams =
                    (ChooseFromListCreationParams)Program.app.CreateObject(BoCreatableObjectType.cot_ChooseFromListCreationParams);

                cflParams.MultiSelection = false;
                cflParams.ObjectType = "23"; // Sales Quotation
                cflParams.UniqueID = "CFL_0";

                cfls.Add(cflParams);
            }

            this.EditText6.ChooseFromListUID = "CFL_0";
            this.EditText6.ChooseFromListAlias = "DocNum";
        }
        #endregion

        #region Form Operations
        private void EnableFormScroll(Form oForm)
        {
            try
            {
                try
                {
                    if (oForm.Items.Item("rectScroll") != null)
                        return;
                }
                catch { }

                Item rectItem = oForm.Items.Add("rectScroll", BoFormItemTypes.it_RECTANGLE);
                rectItem.Left = 5;
                rectItem.Top = 5;
                rectItem.Width = oForm.Width + 300;
                rectItem.Height = oForm.Height + 600;
                rectItem.Visible = false;
            }
            catch (Exception ex)
            {
                LogError("EnableFormScroll", ex);
            }
        }

        private void ClearAllFields(Form oForm)
        {
            try
            {
                oForm.Freeze(true);

                foreach (Item item in oForm.Items)
                {
                    if (item.Specific is EditText editText)
                    {
                        editText.Value = string.Empty;
                    }
                }

                Matrix oMatrix = (Matrix)oForm.Items.Item("Item_11").Specific;
                oMatrix.Clear();
            }
            catch (Exception ex)
            {
                ShowError("Error while clearing fields: " + ex.Message);
            }
            finally
            {
                oForm.Freeze(false);
            }
        }

        private void EnableFields(Form oForm, bool enable)
        {
            try
            {
                oForm.Items.Item("Item_22").Enabled = enable;
                oForm.Items.Item("Item_11").Enabled = enable;
                oForm.Items.Item("Item_24").Enabled = enable;
                oForm.Items.Item("Item_33").Enabled = enable;
                oForm.Items.Item("Item_4").Enabled = enable;
                oForm.Items.Item("Item_0").Enabled = enable;
            }
            catch (Exception ex)
            {
                LogError("EnableFields", ex);
            }
        }
        #endregion

        #region ComboBox Operations
        public void FillAllCombos(Form oForm)
        {
            try
            {
                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                // 1) نوع العقد
                FillComboFromQuery(oForm, "Item_35", rs, @"SELECT ""Code"", ""Name"" FROM ""@CONTRACT_TYPE""");

                // 2) القطاع
                FillComboFromQuery(oForm, "Item_41", rs, @"SELECT ""Code"", ""Name"" FROM ""@SECTORS""");

                // 3) نوع المستخلص
                FillComboFromQuery(oForm, "Item_43", rs, @"SELECT ""Code"", ""Name"" FROM ""@EXTRACT_TYPE""");

                // 4) حالة العقد
                FillComboWithValues(oForm, "Item_18", new[] { "موافق", "مرفوض", "معلق" });

                // 5) الحالة
                FillComboWithValues(oForm, "Item_20", new[] { "مفتوح", "مغلق" });

                // Set default selections
                SelectFirstComboItem(oForm, "Item_35");
                SelectFirstComboItem(oForm, "Item_41");
                SelectFirstComboItem(oForm, "Item_43");

                System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
            }
            catch (Exception ex)
            {
                LogError("FillAllCombos", ex);
            }
        }

        private void FillComboFromQuery(Form oForm, string itemId, SAPbobsCOM.Recordset rs, string query)
        {
            try
            {
                rs.DoQuery(query);
                ComboBox cmb = (ComboBox)oForm.Items.Item(itemId).Specific;

                ClearComboValues(cmb);

                while (!rs.EoF)
                {
                    string name = rs.Fields.Item("Name").Value.ToString();
                    cmb.ValidValues.Add(name, "");
                    rs.MoveNext();
                }
            }
            catch (Exception ex)
            {
                LogError($"FillComboFromQuery ({itemId})", ex);
            }
        }

        private void FillComboWithValues(Form oForm, string itemId, string[] values)
        {
            try
            {
                ComboBox cmb = (ComboBox)oForm.Items.Item(itemId).Specific;
                ClearComboValues(cmb);

                foreach (string value in values)
                {
                    cmb.ValidValues.Add(value, "");
                }
            }
            catch (Exception ex)
            {
                LogError($"FillComboWithValues ({itemId})", ex);
            }
        }

        private void ClearComboValues(ComboBox cmb)
        {
            for (int i = cmb.ValidValues.Count - 1; i >= 0; i--)
            {
                cmb.ValidValues.Remove(i, BoSearchKey.psk_Index);
            }
        }

        private void SelectFirstComboItem(Form oForm, string itemId)
        {
            try
            {
                ComboBox cmb = (ComboBox)oForm.Items.Item(itemId).Specific;
                if (cmb.ValidValues.Count > 0)
                {
                    cmb.Select(0, BoSearchKey.psk_Index);
                }
            }
            catch { }
        }
        #endregion

        #region Event Handlers
        private void EditText6_ChooseFromListAfter(object sboObject, SBOItemEventArg pVal)
        {
            Form oForm = (Form)this.UIAPIRawForm;

            try
            {
                ISBOChooseFromListEventArg cfl = (ISBOChooseFromListEventArg)pVal;
                if (cfl.SelectedObjects == null) return;

                DataTable oDataTable = cfl.SelectedObjects;

                // Get values from CFL
                string cardCode = oDataTable.GetValue("CardName", 0).ToString();
                string docNum = oDataTable.GetValue("DocNum", 0).ToString();
                string docTotal = oDataTable.GetValue("DocTotal", 0).ToString();
                string cardName = oDataTable.GetValue("CardCode", 0).ToString();

                // Fill header fields
                if (EditText6 != null) EditText6.Value = docNum;
                if (EditText0 != null) EditText0.Value = cardCode;
                if (EditText4 != null) EditText4.Value = docTotal;
                if (EditText10 != null) EditText10.Value = cardName;

                // Fill matrix from quotation
                FillMatrixFromQuotation(int.Parse(docNum));
            }
            catch (Exception ex)
            {
                ShowError("CFL Error: " + ex.Message);
            }
        }

        private void FillMatrixFromQuotation(int docNum)
        {
            try
            {
                if (Program.company == null || !Program.company.Connected)
                {
                    ShowError("Company object is not connected.");
                    return;
                }

                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);

                string sql = $@"
                    SELECT 
                        Q.""ItemCode"",
                        Q.""Dscription"",
                        Q.""Quantity"",
                        Q.""Price"",
                        Q.""DiscPrcnt"",
                        Q.""VatPrcnt"",
                        Q.""VatGroup"",
                        V.""Rate"" AS ""TaxRateFromOVTG"",
                        (Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100)) AS ""NetAfterDisc"",
                        ((Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100)) * (V.""Rate"" / 100)) AS ""TaxValue"",
                        (Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100) * (1 + V.""Rate"" / 100)) AS ""GrossAfterDiscAndTax"",
                        (Q.""Quantity"" * Q.""Price"" * (1 - Q.""DiscPrcnt"" / 100) * (1 + V.""Rate"" / 100)) AS ""TotalAfterDiscAndTax"",
                        Q.""LineTotal""
                    FROM QUT1 Q
                    INNER JOIN OQUT H ON Q.""DocEntry"" = H.""DocEntry""
                    LEFT JOIN OVTG V ON Q.""VatGroup"" = V.""Code""
                    WHERE H.""DocNum"" = {docNum}";

                rs.DoQuery(sql);

                if (Matrix1.RowCount > 0)
                {
                    Matrix1.Clear();
                }

                for (int row = 1; row <= rs.RecordCount; row++)
                {
                    Matrix1.AddRow();

                    string itemCode = rs.Fields.Item("ItemCode").Value.ToString();
                    string desc = rs.Fields.Item("Dscription").Value.ToString();
                    string qty = rs.Fields.Item("Quantity").Value.ToString();
                    string price = rs.Fields.Item("GrossAfterDiscAndTax").Value.ToString();
                    string total = rs.Fields.Item("LineTotal").Value.ToString();

                    ((EditText)Matrix1.Columns.Item("Col_0").Cells.Item(row).Specific).Value = desc;
                    ((EditText)Matrix1.Columns.Item("Col_3").Cells.Item(row).Specific).Value = qty;
                    ((EditText)Matrix1.Columns.Item("Col_2").Cells.Item(row).Specific).Value = price;
                    ((EditText)Matrix1.Columns.Item("Col_5").Cells.Item(row).Specific).Value = total;
                    ((EditText)Matrix1.Columns.Item("Col_1").Cells.Item(row).Specific).Value = itemCode;

                    // Fill phase combo
                    FillPhaseCombo(row);

                    rs.MoveNext();
                }

                Matrix1.AutoResizeColumns();
                Matrix1.FlushToDataSource();
                Matrix1.LoadFromDataSource();

                System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
            }
            catch (Exception ex)
            {
                ShowError("Error filling matrix: " + ex.Message);
            }
        }

        private void FillPhaseCombo(int row)
        {
            try
            {
                ComboBox cmbPhase = (ComboBox)Matrix1.Columns.Item("Col_6").Cells.Item(row).Specific;

                for (int i = cmbPhase.ValidValues.Count - 1; i >= 0; i--)
                    cmbPhase.ValidValues.Remove(i, BoSearchKey.psk_Index);

                SAPbobsCOM.Recordset rsPhase = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                string sqlPhase = @"SELECT ""Code"", ""Name"" FROM ""@PHASES""";
                rsPhase.DoQuery(sqlPhase);

                while (!rsPhase.EoF)
                {
                    string name = rsPhase.Fields.Item("Name").Value.ToString();
                    cmbPhase.ValidValues.Add(name, "");
                    rsPhase.MoveNext();
                }

                System.Runtime.InteropServices.Marshal.ReleaseComObject(rsPhase);
            }
            catch (Exception ex)
            {
                LogError("FillPhaseCombo", ex);
            }
        }

        private void Button0_ClickBefore(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            Form oForm = (Form)this.UIAPIRawForm;

            try
            {
                if (pVal.FormMode == 3) // Add mode
                {
                    BubbleEvent = false;

                    var headerData = GetHeaderData();
                    string contractCode = headerData["ContractCode"];

                    if (string.IsNullOrWhiteSpace(contractCode))
                    {
                        ShowError("⚠️ برجاء إدخال كود العقد!");
                        return;
                    }

                    if (ContractExists(contractCode, out int docEntry))
                    {
                        ShowError($"❌ العقد موجود بالفعل (DocEntry: {docEntry})، لا يمكن الإضافة مرة أخرى!");
                        return;
                    }

                    AddUDO(headerData);
                   
                }
            }
            catch (Exception ex)
            {
                LogError("Button0_ClickBefore", ex);
            }
        }

        private void ComboBox0_ComboSelectAfter(object sboObject, SBOItemEventArg pVal)
        {
            try
            {
                string selectedCode = ComboBox0.Selected.Value;
                string selectedDesc = ComboBox0.Selected.Description;
            }
            catch (Exception ex)
            {
                LogError("ComboBox0_ComboSelectAfter", ex);
            }
        }
        #endregion

        #region UDO Operations
        private Dictionary<string, string> GetHeaderData()
        {
            var headerData = new Dictionary<string, string>
            {
                ["ContractorName"] = EditText0?.Value ?? "",
                ["WorkType"] = EditText1?.Value ?? "",
                ["ContractDate"] = EditText2?.Value ?? "",
                ["ContractCode"] = EditText3?.Value ?? "",
                ["ContractValue"] = EditText4?.Value ?? "",
                ["PeriodFrom"] = EditText5?.Value ?? "",
                ["PeriodTo"] = EditText9?.Value ?? "",
                ["ContractorCode"] = EditText10?.Value ?? "",
                ["ContractType"] = ComboBox0?.Value ?? "",
                ["ProjectNo"] = EditText12?.Value ?? "",
                ["Sector"] = ComboBox1?.Value ?? "",
                ["ExtractType"] = ComboBox2?.Value ?? "",
                ["ProjectName"] = EditText16?.Value ?? "",
                ["QuotationNum"] = EditText6?.Value ?? "",
                ["Region"] = EditText7?.Value ?? "",
                ["UnitNum"] = EditText8?.Value ?? "",
                ["contractStatus"] = ComboBox3?.Value ?? "",
                ["Status"] = ComboBox4?.Value ?? "",
                ["Admin"] = EditText17?.Value ?? ""
            };

            return headerData;
        }

        private void AddUDO(Dictionary<string, string> headerData)
        {
            Form oForm = (Form)this.UIAPIRawForm;
            try
            {
                SAPbobsCOM.GeneralService oGeneralService =
                    (SAPbobsCOM.GeneralService)Program.company.GetCompanyService().GetGeneralService("UDO_Contract1");

                SAPbobsCOM.GeneralData oGeneralData =
                    (SAPbobsCOM.GeneralData)oGeneralService.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralData);

                // Header fields
                if (string.IsNullOrWhiteSpace(headerData["ContractCode"]))
                {
                    ShowError("اختار المرحلة");
                    return;
                }

                oGeneralData.SetProperty("U_ContractorCode", headerData["ContractorCode"]);
                oGeneralData.SetProperty("U_ContractorName", headerData["ContractorName"]);
                oGeneralData.SetProperty("U_WorkType", headerData["WorkType"]);
                oGeneralData.SetProperty("U_ContractCode", headerData["ContractCode"]);
                oGeneralData.SetProperty("U_ContractValue", headerData["ContractValue"]);

                // Date fields
                if (DateTime.TryParseExact(headerData["ContractDate"], "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out DateTime cd))
                    oGeneralData.SetProperty("U_ContractDate", cd);

                if (DateTime.TryParseExact(headerData["PeriodFrom"], "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out DateTime pf))
                    oGeneralData.SetProperty("U_PeriodFrom", pf);

                if (DateTime.TryParseExact(headerData["PeriodTo"], "yyyyMMdd", null,
                    System.Globalization.DateTimeStyles.None, out DateTime pt))
                    oGeneralData.SetProperty("U_PeriodTo", pt);

                oGeneralData.SetProperty("U_ContractType", headerData["ContractType"]);
                oGeneralData.SetProperty("U_Sector", headerData["Sector"]);
                oGeneralData.SetProperty("U_ExtractType", headerData["ExtractType"]);
                oGeneralData.SetProperty("U_ProjectName", headerData["ProjectName"]);
                oGeneralData.SetProperty("U_QuotationNum", headerData["QuotationNum"]);
                oGeneralData.SetProperty("U_ProjectNo", headerData["ProjectNo"]);
                oGeneralData.SetProperty("U_Region", headerData["Region"]);
                oGeneralData.SetProperty("U_UnitNum", headerData["UnitNum"]);
                oGeneralData.SetProperty("U_contractStatus", headerData["contractStatus"]);
                oGeneralData.SetProperty("U_Status", headerData["Status"]);
                oGeneralData.SetProperty("U_Admin", headerData["Admin"]);

                // Lines
                SAPbobsCOM.GeneralDataCollection oChildren = oGeneralData.Child("CONTRACT1_LINES");

                for (int i = 1; i <= Matrix1.RowCount; i++)
                {
                    string itemCode = ((EditText)Matrix1.Columns.Item("Col_1").Cells.Item(i).Specific).Value;
                    if (string.IsNullOrWhiteSpace(itemCode)) continue;

                    string desc = ((EditText)Matrix1.Columns.Item("Col_0").Cells.Item(i).Specific).Value;
                    string qty = ((EditText)Matrix1.Columns.Item("Col_3").Cells.Item(i).Specific).Value;
                    string price = ((EditText)Matrix1.Columns.Item("Col_2").Cells.Item(i).Specific).Value;
                    string total = ((EditText)Matrix1.Columns.Item("Col_5").Cells.Item(i).Specific).Value;
                    string note = ((EditText)Matrix1.Columns.Item("Col_4").Cells.Item(i).Specific).Value;

                    SAPbobsCOM.GeneralData oChild = oChildren.Add();

                    try
                    {
                        string phase = ((ComboBox)Matrix1.Columns.Item("Col_6").Cells.Item(i).Specific).Selected.Value;
                        oChild.SetProperty("U_Phase", phase);
                    }
                    catch
                    {
                        ShowError("اختار المرحلة");
                        return;
                    }

                    oChild.SetProperty("U_ContractCode", headerData["ContractCode"]);
                    oChild.SetProperty("U_ItemCode", itemCode);
                    oChild.SetProperty("U_Description", desc);
                    oChild.SetProperty("U_Quantity", qty);
                    oChild.SetProperty("U_Price", price);
                    oChild.SetProperty("U_LineTotal", total);
                    oChild.SetProperty("U_Notes", note);
                }

                // Add to UDO
                SAPbobsCOM.GeneralDataParams oParams = oGeneralService.Add(oGeneralData);
                ShowMessage($"✅ تم إضافة العقد بنجاح! DocEntry = {oParams.GetProperty("DocEntry")}", false);
                ClearAllFields(oForm);
            }
            catch (Exception ex)
            {
                LogError("AddUDO", ex);
            }
        }

        private bool ContractExists(string contractCode, out int docEntry)
        {
            docEntry = -1;

            try
            {
                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                rs.DoQuery($@"SELECT ""DocEntry"", ""U_ContractCode"" FROM ""@CONTRACT1_HDR"" WHERE ""U_ContractCode"" = '{contractCode}'");

                if (rs.RecordCount > 0)
                {
                    docEntry = (int)rs.Fields.Item("DocEntry").Value;
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
                    return true;
                }

                System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);
            }
            catch (Exception ex)
            {
                LogError("ContractExists", ex);
            }

            return false;
        }
        #endregion

        #region Utility Methods
        private void ShowMessage(string message, bool isError)
        {
            try
            {
                Program.app.SetStatusBarMessage(message, BoMessageTime.bmt_Short, isError);
            }
            catch { }
        }

        private void ShowError(string message)
        {
            ShowMessage($"❌ {message}", true);
        }

        private void LogError(string method, Exception ex)
        {
            string errorMsg = $"Error in {method}: {ex.Message}";
            ShowError(errorMsg);
            System.Diagnostics.Debug.WriteLine($"{errorMsg}\nStack: {ex.StackTrace}");
        }

        private double CalcPercentByIDs(Form oForm, string percId, string resId)
        {
            try
            {
                EditText edtNumber = (EditText)oForm.Items.Item("Item_35").Specific;
                EditText edtPercent = (EditText)oForm.Items.Item(percId).Specific;
                EditText edtResult = (EditText)oForm.Items.Item(resId).Specific;
                EditText edtTotal = (EditText)oForm.Items.Item("Item_62").Specific;

                double number = string.IsNullOrEmpty(edtNumber.Value) ? 0 : Convert.ToDouble(edtNumber.Value);
                double percent = string.IsNullOrEmpty(edtPercent.Value) ? 0 : Convert.ToDouble(edtPercent.Value);

                double result = percent * number;
                edtResult.Value = result.ToString("0.00");

                double currentTotal = string.IsNullOrEmpty(edtTotal.Value) ? 0 : Convert.ToDouble(edtTotal.Value);
                double newTotal = currentTotal + result;
                edtTotal.Value = newTotal.ToString("0.00");

                return result;
            }
            catch (Exception ex)
            {
                LogError("CalcPercentByIDs", ex);
                return 0;
            }
        }
        #endregion

        #region Control Declarations
        private Matrix Matrix1;
        private StaticText StaticText0;
        private EditText EditText0;
        private StaticText StaticText1;
        private EditText EditText1;
        private StaticText StaticText2;
        private EditText EditText2;
        private StaticText StaticText3;
        private EditText EditText3;
        private EditText EditText4;
        private StaticText StaticText4;
        private StaticText StaticText5;
        private EditText EditText5;
        private EditText EditText6;
        private StaticText StaticText6;
        private EditText EditText7;
        private StaticText StaticText7;
        private EditText EditText8;
        private StaticText StaticText8;
        private StaticText StaticText9;
        private StaticText StaticText10;
        private EditText EditText9;
        private StaticText StaticText11;
        private StaticText StaticText12;
        private EditText EditText10;
        private EditText EditText11;
        private StaticText StaticText13;
        private EditText EditText12;
        private EditText EditText13;
        private StaticText StaticText14;
        private EditText EditText14;
        private StaticText StaticText15;
        private StaticText StaticText16;
        private EditText EditText15;
        private StaticText StaticText17;
        private EditText EditText16;
        private StaticText StaticText18;
        private EditText EditText17;
        private StaticText StaticText19;
        private StaticText StaticText20;
        private StaticText StaticText21;
        private StaticText StaticText22;
        private Button Button0;
        private ComboBox ComboBox0;
        private ComboBox ComboBox1;
        private ComboBox ComboBox2;
        private ComboBox ComboBox3;
        private ComboBox ComboBox4;
        private Folder Folder1;
        private Folder Folder2;
        #endregion

        #region Additional Event Handlers (if needed)
        //public void OnInitializeFormEvents()
        //{
        //    // Additional form events can be registered here
        //}

        private void Form_ResizeAfter(SBOItemEventArg pVal)
        {
            try
            {
                Form oForm = (Form)this.UIAPIRawForm;
                Button0.Item.Top = oForm.Height - (Button0.Item.Height + 50);
            }
            catch (Exception ex)
            {
                LogError("Form_ResizeAfter", ex);
            }
        }
        #endregion

        #region Static Helper Methods
        public static void AddExtract()
        {
            try
            {
                GeneralService oGeneralService =
                    (GeneralService)Program.company.GetCompanyService().GetGeneralService("UDO_Contract1");

                GeneralData oGeneralData =
                    (GeneralData)oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

                // Header
                oGeneralData.SetProperty("U_ContractorCode", "C002");
                oGeneralData.SetProperty("U_ContractorName", "def Construction");
                oGeneralData.SetProperty("U_WorkType", "Civil Works");
                oGeneralData.SetProperty("U_ContractDate", DateTime.Now);
                oGeneralData.SetProperty("U_ContractCode", "133");
                oGeneralData.SetProperty("U_ContractValue", 110000.00);
                oGeneralData.SetProperty("U_PeriodFrom", DateTime.Now);
                oGeneralData.SetProperty("U_PeriodTo", DateTime.Now.AddMonths(3));
                oGeneralData.SetProperty("U_ContractType", "Annual");
                oGeneralData.SetProperty("U_Sector", "Infrastructure");
                oGeneralData.SetProperty("U_ExtractType", "Monthly");
                oGeneralData.SetProperty("U_ProjectName", "Mall Expansion");
                oGeneralData.SetProperty("U_QuotationNum", 566);
                oGeneralData.SetProperty("U_ProjectNo", 1101);
                oGeneralData.SetProperty("U_Region", "North");
                oGeneralData.SetProperty("U_UnitNum", "Unit-45");

                // Lines
                GeneralDataCollection oChildren = oGeneralData.Child("Contract1_LINES");

                GeneralData oChild = oChildren.Add();
                oChild.SetProperty("U_ContractCode", "122");
                oChild.SetProperty("U_ItemCode", "ITM001");
                oChild.SetProperty("U_Description", "Concrete Work");
                oChild.SetProperty("U_Quantity", 50);
                oChild.SetProperty("U_Price", 200);
                oChild.SetProperty("U_LineTotal", 50 * 200);

                oChild = oChildren.Add();
                oChild.SetProperty("U_ContractCode", "122");
                oChild.SetProperty("U_ItemCode", "ITM002");
                oChild.SetProperty("U_Description", "Star Work");
                oChild.SetProperty("U_Quantity", 30);
                oChild.SetProperty("U_Price", 500);
                oChild.SetProperty("U_LineTotal", 30 * 500);

                oChild = oChildren.Add();
                oChild.SetProperty("U_ContractCode", "122");
                oChild.SetProperty("U_ItemCode", "ITM003");
                oChild.SetProperty("U_Description", "Grass Installation");
                oChild.SetProperty("U_Quantity", 10);
                oChild.SetProperty("U_Price", 1000);
                oChild.SetProperty("U_LineTotal", 10 * 1000);

                GeneralDataParams oParams = oGeneralService.Add(oGeneralData);
                Program.app.SetStatusBarMessage($"UDO record created. DocEntry: {oParams.GetProperty("DocEntry")}",
                    BoMessageTime.bmt_Short, false);
            }
            catch (Exception ex)
            {
                Program.app.SetStatusBarMessage($"Error creating UDO: {ex.Message}",
                    BoMessageTime.bmt_Short, true);
            }
        }
        #endregion

        private StaticText StaticText23;

        public override void OnInitializeFormEvents()
        {

        }

        private EditText EditText18;
        private StaticText StaticText24;
        private EditText EditText19;
        private StaticText StaticText25;
        private EditText EditText20;
        private StaticText StaticText26;
        private EditText EditText21;
    }
}
#endregion