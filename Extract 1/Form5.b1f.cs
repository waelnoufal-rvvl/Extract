using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SAPbobsCOM;


namespace Extract_1
{
    [FormAttribute("Extract_1.Form5", "Form5.b1f")]
    class Form5 : UserFormBase
    {
        public Form5()
        {
        }

        /// <summary>
        /// Initialize components. Called by framework after form created.
        /// </summary>
        public override void OnInitializeComponent()
        {
            this.StaticText0 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_0").Specific));
            this.EditText0 = ((SAPbouiCOM.EditText)(this.GetItem("Item_2").Specific));
            //  نوع المستخلص
            this.StaticText2 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_3").Specific));
            this.EditText1 = ((SAPbouiCOM.EditText)(this.GetItem("Item_4").Specific));
            //  القطاعات
            this.StaticText3 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_5").Specific));
            this.EditText2 = ((SAPbouiCOM.EditText)(this.GetItem("Item_6").Specific));
            //  المراحل
            this.StaticText4 = ((SAPbouiCOM.StaticText)(this.GetItem("Item_7").Specific));
            this.EditText3 = ((SAPbouiCOM.EditText)(this.GetItem("Item_8").Specific));
            this.Button0 = ((SAPbouiCOM.Button)(this.GetItem("Item_9").Specific));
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

        }

        private SAPbouiCOM.EditText EditText0;
        private SAPbouiCOM.StaticText StaticText2;
        private SAPbouiCOM.EditText EditText1;
        private SAPbouiCOM.StaticText StaticText3;
        private SAPbouiCOM.EditText EditText2;
        private SAPbouiCOM.StaticText StaticText4;
        private SAPbouiCOM.EditText EditText3;
        private SAPbouiCOM.Button Button0;

        private void Button0_ClickBefore(object sboObject, SAPbouiCOM.SBOItemEventArg pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                string contractType = EditText0.Value.Trim();
                string extractType = EditText1.Value.Trim();
                string sector = EditText2.Value.Trim();
                string phase = EditText3.Value.Trim();

                // نوع العقد
                if (!string.IsNullOrEmpty(contractType))
                    setuptables.data.InsertIncrementalRow("CONTRACT_TYPE", contractType);

                // نوع المستخلص
                if (!string.IsNullOrEmpty(extractType))
                    setuptables.data.InsertIncrementalRow("EXTRACT_TYPE", extractType);

                // القطاعات
                if (!string.IsNullOrEmpty(sector))
                    setuptables.data.InsertIncrementalRow("SECTORS", sector);

                // المراحل
                if (!string.IsNullOrEmpty(phase))
                    setuptables.data.InsertIncrementalRow("PHASES", phase);

                Program.app.SetStatusBarMessage("تمت إضافة البيانات بنجاح", SAPbouiCOM.BoMessageTime.bmt_Short, false);
            }
            catch (Exception ex)
            {
                Program.app.SetStatusBarMessage($"خطأ: {ex.Message}", SAPbouiCOM.BoMessageTime.bmt_Short, true);
            }
        }

    }
}
