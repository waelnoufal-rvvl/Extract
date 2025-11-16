using SAPbouiCOM;
using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Extract_1
{
    [FormAttribute("Extract_1.Form7", "Setup2 .b1f")]
    class Form7 : UserFormBase
    {
        public Form7()
        {
        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_0").Specific));
            this.EditText0 = ((SAPbouiCOM.EditText)(this.GetItem("Item_1").Specific));
            this.StaticText1 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_2").Specific));
            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_3").Specific));
            
            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("Item_4").Specific));
            this.Button0.ClickBefore += new SAPbouiCOM._IButtonEvents_ClickBeforeEventHandler(this.Button0_ClickBefore);
            this.OnCustomInitialize();

        }

        /// <summary>
        /// Initialize form event. Called by framework before form creation.
        /// </summary>
        public override void OnInitializeFormEvents()
        {
        }

        private SAPbouiCOM.StaticText StaticText0;

        private void OnCustomInitialize()
        {
            SAPbouiCOM.Form oForm = (SAPbouiCOM.Form)this.UIAPIRawForm;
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
            ShowNextCode();

            
        }

        private SAPbouiCOM.EditText EditText0;
        private SAPbouiCOM.StaticText StaticText1;
        private SAPbouiCOM.EditText EditText1;
        private SAPbouiCOM.Button Button0;

        private void Button0_ClickBefore(object sboObject, SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                string code = EditText0.Value;
                string contractType = EditText1.Value;

                if (string.IsNullOrWhiteSpace(contractType))
                {
                    Program.app.StatusBar.SetText("⚠️ من فضلك أدخل نوع العقد", BoMessageTime.bmt_Short, BoStatusBarMessageType.smt_Error);
                    return;
                }
                setuptables.data.InsertIncrementalRow("EXTRACT_TYPE", contractType);
                // حفظ في جدول UDT (مثلاً: @CONTRACT_TYPES)
                ShowNextCode();
            }
            catch (Exception ex)
            {
                Program.app.MessageBox("Error: " + ex.Message);
            }
        }

        private void ShowNextCode()
        {
            try
            {
                int nextCode = 1;
                SAPbobsCOM.Recordset rs = (SAPbobsCOM.Recordset)Program.company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.BoRecordset);
                rs.DoQuery(@"SELECT IFNULL(MAX(CAST(""Code"" AS INTEGER)), 0) + 1 AS ""NextCode"" 
             FROM ""@EXTRACT_TYPE""");

                if (!rs.EoF)
                {
                    nextCode = Convert.ToInt32(rs.Fields.Item("NextCode").Value);
                }

                EditText0.Value = nextCode.ToString();
            }
            catch (Exception ex)
            {
                Program.app.MessageBox("Load Code Error: " + ex.Message);
            }
        }

        
    }
}
