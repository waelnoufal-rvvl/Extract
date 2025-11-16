#region All
using SAPbouiCOM.Framework;
using System;

namespace Extract_1
{
    class Menu
    {
        private static bool environmentInitialized = false;

        public void AddMenuItems()
        {
            SAPbouiCOM.Menus oMenus = null;
            SAPbouiCOM.MenuItem oMenuItem = null;

            oMenus = Application.SBO_Application.Menus;

            SAPbouiCOM.MenuCreationParams oCreationPackage = null;
            oCreationPackage = (SAPbouiCOM.MenuCreationParams)
                Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);

            // إضافة منيو رئيسي داخل Modules
            oMenuItem = Application.SBO_Application.Menus.Item("43520"); // Modules
            oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_POPUP;
            oCreationPackage.UniqueID = "Extract_1";
            oCreationPackage.String = "PAYMENT CERTIFICATE";
            oCreationPackage.Enabled = true;
            oCreationPackage.Position = -1;

            oMenus = oMenuItem.SubMenus;


            try
            {
                if (!Application.SBO_Application.Menus.Exists("Extract_1"))
                {
                    oMenus.AddEx(oCreationPackage);
                }
            }
            catch { }

            try
            {
                // المنيو الداخلي الأول (Form1)
                if (!Application.SBO_Application.Menus.Exists("Extract_1.Form1"))
                {
                    oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                    oCreationPackage.UniqueID = "Extract_1.Form1";
                    oCreationPackage.String = "CONTRACTS";
                    Application.SBO_Application.Menus.Item("Extract_1").SubMenus.AddEx(oCreationPackage);
                }

                // المنيو الداخلي الثاني (Form3)
                if (!Application.SBO_Application.Menus.Exists("Extract_1.Form3"))
                {
                    oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                    oCreationPackage.UniqueID = "Extract_1.Form3";
                    oCreationPackage.String = "PAYMENT CERTIFICATE";
                    Application.SBO_Application.Menus.Item("Extract_1").SubMenus.AddEx(oCreationPackage);
                }

                // المنيو الداخلي الثالث (Form4)


                // إضافة منيو setup كـ POPUP
                if (!Application.SBO_Application.Menus.Exists("Extract_1.Form5"))
                {
                    oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_POPUP;
                    oCreationPackage.UniqueID = "Extract_1.Form5";
                    oCreationPackage.String = "Setup";
                    Application.SBO_Application.Menus.Item("Extract_1").SubMenus.AddEx(oCreationPackage);
                }

                // إضافة الأربع SubMenus داخل setup
                if (Application.SBO_Application.Menus.Exists("Extract_1.Form5"))
                {
                    oMenuItem = Application.SBO_Application.Menus.Item("Extract_1.Form5");
                    oMenus = oMenuItem.SubMenus;

                    AddSubMenu(oMenus, "Extract_1.Setup1", "نوع العقد");
                    AddSubMenu(oMenus, "Extract_1.Setup2", "نوع المستخلص");
                    AddSubMenu(oMenus, "Extract_1.Setup3", "القطاعات");
                    AddSubMenu(oMenus, "Extract_1.Setup4", "المراحل");

                }
            }
            catch
            {
                Application.SBO_Application.SetStatusBarMessage("Menus already exist", SAPbouiCOM.BoMessageTime.bmt_Short, true);
            }
        }

        private void AddSubMenu(SAPbouiCOM.Menus parentMenus, string uid, string title)
        {
            if (!Application.SBO_Application.Menus.Exists(uid))
            {
                SAPbouiCOM.MenuCreationParams sub =
                    (SAPbouiCOM.MenuCreationParams)Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);

                sub.Type = SAPbouiCOM.BoMenuType.mt_STRING;
                sub.UniqueID = uid;
                sub.String = title;

                parentMenus.AddEx(sub);
            }
        }

        public void SBO_Application_MenuEvent(ref SAPbouiCOM.MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            try
            {
                if (!environmentInitialized)
                {

                    environmentInitialized = true;

                    Application.SBO_Application.SetStatusBarMessage("✔ تم تهيئة الجداول بنجاح", SAPbouiCOM.BoMessageTime.bmt_Short, false);
                }

                if (pVal.BeforeAction)
                {
                    switch (pVal.MenuUID)
                    {
                        case "Extract_1.Form1":
                            new Form1().Show();
                            BubbleEvent = false;
                            break;
                        case "Extract_1.Form3":
                            new Form3().Show();
                            BubbleEvent = false;
                            break;

                        case "Extract_1.Form5":
                            new Form5().Show();
                            BubbleEvent = false;
                            break;
                        case "Extract_1.Setup1":
                            new Form6().Show();
                            BubbleEvent = false;
                            break;
                        case "Extract_1.Setup2":
                            new Form7().Show();
                            BubbleEvent = false;
                            break;
                        case "Extract_1.Setup3":
                            new Form8().Show();
                            BubbleEvent = false;
                            break;
                        case "Extract_1.Setup4":
                            new Form9().Show();
                            BubbleEvent = false;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Application.SBO_Application.MessageBox(ex.ToString(), 1, "Ok", "", "");
            }
        }
    }

}

#endregion

#region All2
//using SAPbouiCOM.Framework;
//using System;

//namespace Extract_1
//{
//    class Menu
//    {
//        private static bool environmentInitialized = false;

//        public void AddMenuItems()
//        {
//            SAPbouiCOM.Menus oMenus = null;
//            SAPbouiCOM.MenuItem oMenuItem = null;

//            oMenus = Application.SBO_Application.Menus;

//            SAPbouiCOM.MenuCreationParams oCreationPackage = null;
//            oCreationPackage = (SAPbouiCOM.MenuCreationParams)
//                Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);

//            // إضافة منيو رئيسي داخل Modules
//            oMenuItem = Application.SBO_Application.Menus.Item("43520"); // Modules
//            oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_POPUP;
//            oCreationPackage.UniqueID = "Extract_1";
//            oCreationPackage.String = "PAYMENT CERTIFICATE";
//            oCreationPackage.Enabled = true;
//            oCreationPackage.Position = -1;

//            oMenus = oMenuItem.SubMenus;


//            try
//            {
//                if (!Application.SBO_Application.Menus.Exists("Extract_1"))
//                {
//                    oMenus.AddEx(oCreationPackage);
//                }
//            }
//            catch { }

//            try
//            {
//                // المنيو الداخلي الأول (Form1)
//                if (!Application.SBO_Application.Menus.Exists("Extract_1.Form1"))
//                {
//                    oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
//                    oCreationPackage.UniqueID = "Extract_1.Form1";
//                    oCreationPackage.String = "CONTRACTS";
//                    Application.SBO_Application.Menus.Item("Extract_1").SubMenus.AddEx(oCreationPackage);
//                }

//                // المنيو الداخلي الثاني (Form3)
//                if (!Application.SBO_Application.Menus.Exists("Extract_1.Form3"))
//                {
//                    oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_STRING;
//                    oCreationPackage.UniqueID = "Extract_1.Form3";
//                    oCreationPackage.String = "PAYMENT CERTIFICATE";
//                    Application.SBO_Application.Menus.Item("Extract_1").SubMenus.AddEx(oCreationPackage);
//                }

//                // إضافة منيو setup كـ POPUP
//                if (!Application.SBO_Application.Menus.Exists("Extract_1.Form5"))
//                {
//                    oCreationPackage.Type = SAPbouiCOM.BoMenuType.mt_POPUP;
//                    oCreationPackage.UniqueID = "Extract_1.Form5";
//                    oCreationPackage.String = "Setup";
//                    Application.SBO_Application.Menus.Item("Extract_1").SubMenus.AddEx(oCreationPackage);
//                }

//                // إضافة الأربع SubMenus داخل setup
//                if (Application.SBO_Application.Menus.Exists("Extract_1.Form5"))
//                {
//                    oMenuItem = Application.SBO_Application.Menus.Item("Extract_1.Form5");
//                    oMenus = oMenuItem.SubMenus;

//                    AddSubMenu(oMenus, "Extract_1.Setup1", "نوع العقد");
//                    AddSubMenu(oMenus, "Extract_1.Setup2", "نوع المستخلص");
//                    AddSubMenu(oMenus, "Extract_1.Setup3", "القطاعات");
//                    AddSubMenu(oMenus, "Extract_1.Setup4", "المراحل");
//                }
//            }
//            catch
//            {
//                Application.SBO_Application.SetStatusBarMessage("Menus already exist", SAPbouiCOM.BoMessageTime.bmt_Short, true);
//            }
//        }

//        private void AddSubMenu(SAPbouiCOM.Menus parentMenus, string uid, string title)
//        {
//            if (!Application.SBO_Application.Menus.Exists(uid))
//            {
//                SAPbouiCOM.MenuCreationParams sub =
//                    (SAPbouiCOM.MenuCreationParams)Application.SBO_Application.CreateObject(SAPbouiCOM.BoCreatableObjectType.cot_MenuCreationParams);

//                sub.Type = SAPbouiCOM.BoMenuType.mt_STRING;
//                sub.UniqueID = uid;
//                sub.String = title;

//                parentMenus.AddEx(sub);
//            }
//        }

//        public void SBO_Application_MenuEvent(ref SAPbouiCOM.MenuEvent pVal, out bool BubbleEvent)
//        {
//            BubbleEvent = true;

//            try
//            {
//                // ✅ FIX: Initialize data structures on first menu click
//                if (!environmentInitialized && pVal.BeforeAction)
//                {
//                    try
//                    {
//                        Application.SBO_Application.SetStatusBarMessage(
//                            "⏳ جاري تهيئة الجداول...",
//                            SAPbouiCOM.BoMessageTime.bmt_Short,
//                            false);

//                        // ✅ Initialize all data structures
//                        bool allSuccess = true;

//                        // 1. Contract Data
//                        try
//                        {
//                            DataInitializer.Initialize();
//                        }
//                        catch (Exception ex)
//                        {
//                            Application.SBO_Application.SetStatusBarMessage(
//                                $"⚠️ تحذير: مشكلة في Contract Data - {ex.Message}",
//                                SAPbouiCOM.BoMessageTime.bmt_Medium,
//                                true);
//                            allSuccess = false;
//                        }

//                        // 2. Extract Data - THIS WAS MISSING!
//                        try
//                        {
//                            most5lscs.Initialize();
//                        }
//                        catch (Exception ex)
//                        {
//                            Application.SBO_Application.SetStatusBarMessage(
//                                $"⚠️ تحذير: مشكلة في Extract Data - {ex.Message}",
//                                SAPbouiCOM.BoMessageTime.bmt_Medium,
//                                true);
//                            allSuccess = false;
//                        }

//                        // 3. Setup Tables
//                        try
//                        {
//                            setuptables.data.Initialize();
//                        }
//                        catch (Exception ex)
//                        {
//                            Application.SBO_Application.SetStatusBarMessage(
//                                $"⚠️ تحذير: مشكلة في Setup Tables - {ex.Message}",
//                                SAPbouiCOM.BoMessageTime.bmt_Medium,
//                                true);
//                            allSuccess = false;
//                        }

//                        environmentInitialized = true;

//                        if (allSuccess)
//                        {
//                            Application.SBO_Application.SetStatusBarMessage(
//                                "✅ تم تهيئة جميع الجداول بنجاح",
//                                SAPbouiCOM.BoMessageTime.bmt_Short,
//                                false);
//                        }
//                        else
//                        {
//                            Application.SBO_Application.SetStatusBarMessage(
//                                "⚠️ تم التهيئة مع بعض التحذيرات - تحقق من اللوج",
//                                SAPbouiCOM.BoMessageTime.bmt_Medium,
//                                true);
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        Application.SBO_Application.SetStatusBarMessage(
//                            $"❌ خطأ في التهيئة: {ex.Message}",
//                            SAPbouiCOM.BoMessageTime.bmt_Long,
//                            true);

//                        // Log the error
//                        System.Diagnostics.Debug.WriteLine($"Initialization Error: {ex}");

//                        // Don't block menu usage even if initialization fails
//                        environmentInitialized = true;
//                    }
//                }

//                if (pVal.BeforeAction)
//                {
//                    switch (pVal.MenuUID)
//                    {
//                        case "Extract_1.Form1":
//                            new Form1().Show();
//                            break;
//                        case "Extract_1.Form3":
//                            new Form3().Show();
//                            break;
//                        case "Extract_1.Form5":
//                            new Form5().Show();
//                            break;
//                        case "Extract_1.Setup1":
//                            new Form6().Show();
//                            break;
//                        case "Extract_1.Setup2":
//                            new Form7().Show();
//                            break;
//                        case "Extract_1.Setup3":
//                            new Form8().Show();
//                            break;
//                        case "Extract_1.Setup4":
//                            new Form9().Show();
//                            break;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Application.SBO_Application.MessageBox(ex.ToString(), 1, "Ok", "", "");
//            }
//        }
//    }
//}
#endregion
