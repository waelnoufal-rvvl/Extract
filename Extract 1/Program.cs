
#region All 2
using SAPbouiCOM.Framework;
using System;
using System.IO;

namespace Extract_1
{
    class Program
    {

        #region Properties

        public static SAPbobsCOM.Company company;
        public static SAPbouiCOM.Application app;

        private static string logFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            $"ContractAddon_{DateTime.Now:yyyyMMdd}.log"
        );
        #endregion

        #region Main Entry Point

        [STAThread]
        static void Main(string[] args)
        {
            Application oApp = null;

            try
            {
                LogMessage("========================================");
                LogMessage("Application Starting...");
                LogMessage($"Start Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                LogMessage("========================================");

                // ✅ 1. Initialize SAP Application
                if (!InitializeApplication(args, out oApp))
                {
                    LogError("Failed to initialize SAP Application");
                    return;
                }

                // ✅ 2. Get Company and Application objects
                if (!ConnectToSAP())
                {
                    LogError("Failed to connect to SAP");
                    return;
                }

                // ✅ 3. Initialize data structures
                if (!InitializeDataStructures())
                {
                    LogError("Failed to initialize data structures");
                    ShowWarning("Some data structures failed to initialize. Check log file for details.");
                }

                // ✅ 4. Setup menu
                if (!SetupMenu())
                {
                    LogError("Failed to setup menu");
                    ShowWarning("Menu setup failed. Check log file for details.");
                }

                // ✅ 5. Register event handlers
                RegisterEventHandlers(oApp);

                LogMessage("✅ Application started successfully!");

                // ✅ 6. Run application
                oApp.Run();
            }
            catch (Exception ex)
            {
                LogException("Critical error in Main", ex);
                ShowError($"Critical Error:\n{ex.Message}\n\nCheck log file:\n{logFilePath}");
            }
            finally
            {
                CleanupResources();
                LogMessage("Application terminated.");
            }
        }
        #endregion

        #region Initialization Methods


        private static bool InitializeApplication(string[] args, out Application oApp)
        {
            try
            {
                LogMessage("Initializing SAP Application Framework...");

                if (args.Length < 1)
                {
                    oApp = new Application();

                }
                else
                {
                    // If you want to use an add-on identifier for the development license:
                    // oApp = new Application(args[0], "YOUR_ADDON_IDENTIFIER");
                    oApp = new Application(args[0]);
                }

                LogMessage("✅ SAP Application Framework initialized");
                return true;
            }
            catch (Exception ex)
            {
                oApp = null;
                LogException("Failed to initialize Application", ex);
                return false;
            }
        }

        private static bool ConnectToSAP()
        {
            try
            {
                LogMessage("Connecting to SAP Business One...");

                // Get DI Company object
                company = (SAPbobsCOM.Company)Application.SBO_Application.Company.GetDICompany();

                if (company == null)
                {
                    LogError("Failed to get DI Company object");
                    return false;
                }

                if (!company.Connected)
                {
                    LogError("DI Company is not connected");
                    return false;
                }

                // Get UI Application object
                app = (SAPbouiCOM.Application)Application.SBO_Application;

                if (app == null)
                {
                    LogError("Failed to get UI Application object");
                    return false;
                }

                LogMessage($"✅ Connected to SAP - Company: {company.CompanyName}");
                LogMessage($"   Database: {company.CompanyDB}");
                LogMessage($"   Server: {company.Server}");
                LogMessage($"   SAP Version: {company.Version}");

                return true;
            }
            catch (Exception ex)
            {
                LogException("Failed to connect to SAP", ex);
                return false;
            }
        }

        private static bool InitializeDataStructures()
        {
            bool allSuccess = true;

            try
            {
                LogMessage("========================================");
                LogMessage("Initializing Data Structures...");
                LogMessage("========================================");

                // ✅ 1. Main Contract Tables and UDO
                try
                {
                    LogMessage("Initializing Contract Data...");
                    DataInitializer.Initialize();
                    LogMessage("✅ Contract Data initialized");
                }
                catch (Exception ex)
                {
                    LogException("Failed to initialize Contract Data", ex);
                    allSuccess = false;
                }

                // ✅ 2. Extract/Statement Tables
                try
                {
                    LogMessage("Initializing Extract Data...");
                    most5lscs.Initialize();
                    LogMessage("✅ Extract Data initialized");
                }
                catch (Exception ex)
                {
                    LogException("Failed to initialize Extract Data", ex);
                    allSuccess = false;
                }

                // ✅ 3. Setup Tables (Lookup tables, etc.)
                try
                {
                    LogMessage("Initializing Setup Tables...");
                    setuptables.data.Initialize();
                    LogMessage("✅ Setup Tables initialized");
                }
                catch (Exception ex)
                {
                    LogException("Failed to initialize Setup Tables", ex);
                    allSuccess = false;
                }

                LogMessage("========================================");
                if (allSuccess)
                {
                    LogMessage("✅ All data structures initialized successfully");
                }
                else
                {
                    LogMessage("⚠️ Some data structures failed to initialize");
                }
                LogMessage("========================================");

                return allSuccess;
            }
            catch (Exception ex)
            {
                LogException("Critical error in InitializeDataStructures", ex);
                return false;
            }
        }


        private static bool SetupMenu()
        {
            try
            {
                LogMessage("Setting up menu...");

                Menu myMenu = new Menu();
                myMenu.AddMenuItems();

                LogMessage("✅ Menu setup completed");
                return true;
            }
            catch (Exception ex)
            {
                LogException("Failed to setup menu", ex);
                return false;
            }
        }


        private static void RegisterEventHandlers(Application oApp)
        {
            try
            {
                LogMessage("Registering event handlers...");

                // Menu events
                Menu myMenu = new Menu();
                oApp.RegisterMenuEventHandler(myMenu.SBO_Application_MenuEvent);

                // Application events
                Application.SBO_Application.AppEvent +=
                    new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(SBO_Application_AppEvent);

                LogMessage("✅ Event handlers registered");
            }
            catch (Exception ex)
            {
                LogException("Failed to register event handlers", ex);
            }
        }

        #endregion

        #region Application Events


        static void SBO_Application_AppEvent(SAPbouiCOM.BoAppEventTypes EventType)
        {
            try
            {
                switch (EventType)
                {
                    case SAPbouiCOM.BoAppEventTypes.aet_ShutDown:
                        LogMessage("Shutdown event received");
                        CleanupResources();
                        System.Windows.Forms.Application.Exit();
                        break;

                    case SAPbouiCOM.BoAppEventTypes.aet_CompanyChanged:
                        LogMessage("Company changed event received");
                        // Reinitialize company object
                        company = (SAPbobsCOM.Company)Application.SBO_Application.Company.GetDICompany();
                        LogMessage($"New company: {company?.CompanyName}");

                        // Reinitialize data structures (tables, UDOs) for the new database
                        if (!InitializeDataStructures())
                        {
                            LogError("Failed to initialize data structures after company change");
                            ShowWarning("Some data structures failed to initialize. Check log file for details.");
                        }
                        break;

                    case SAPbouiCOM.BoAppEventTypes.aet_FontChanged:
                        LogMessage("Font changed event received");
                        break;

                    case SAPbouiCOM.BoAppEventTypes.aet_LanguageChanged:
                        LogMessage("Language changed event received");
                        break;

                    case SAPbouiCOM.BoAppEventTypes.aet_ServerTerminition:
                        LogMessage("Server termination event received");
                        CleanupResources();
                        System.Windows.Forms.Application.Exit();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                LogException($"Error handling AppEvent: {EventType}", ex);
            }
        }

        #endregion

        #region Cleanup


        private static void CleanupResources()
        {
            try
            {
                LogMessage("Cleaning up resources...");

                if (company != null && company.Connected)
                {
                    try
                    {
                        // Note: Usually you don't disconnect the company object
                        // as it's managed by SAP, but we release the COM object
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(company);
                        company = null;
                        LogMessage("✅ Company object released");
                    }
                    catch (Exception ex)
                    {
                        LogException("Error releasing company object", ex);
                    }
                }

                LogMessage("✅ Cleanup completed");
            }
            catch (Exception ex)
            {
                LogException("Error in CleanupResources", ex);
            }
        }

        #endregion

        #region Logging Methods


        private static void LogMessage(string message)
        {
            try
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(logFilePath, logEntry + Environment.NewLine);

                // Also write to debug output
                System.Diagnostics.Debug.WriteLine(logEntry);
            }
            catch
            {
                // Ignore logging errors to prevent infinite loops
            }
        }


        private static void LogError(string message)
        {
            LogMessage($"❌ ERROR: {message}");
        }

        private static void LogException(string context, Exception ex)
        {
            LogMessage("========================================");
            LogMessage($"❌ EXCEPTION: {context}");
            LogMessage($"Message: {ex.Message}");
            LogMessage($"Type: {ex.GetType().FullName}");
            LogMessage($"Stack Trace:\n{ex.StackTrace}");

            if (ex.InnerException != null)
            {
                LogMessage($"Inner Exception: {ex.InnerException.Message}");
                LogMessage($"Inner Stack Trace:\n{ex.InnerException.StackTrace}");
            }

            LogMessage("========================================");
        }

        #endregion

        #region UI Helper Methods

        private static void ShowError(string message)
        {
            try
            {
                if (app != null)
                {
                    app.MessageBox(message, 1, "OK", "", "");
                    app.SetStatusBarMessage(message, SAPbouiCOM.BoMessageTime.bmt_Short, true);
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show(
                        message,
                        "Error",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Error
                    );
                }
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show(message, "Error");
            }
        }

        private static void ShowWarning(string message)
        {
            try
            {
                if (app != null)
                {
                    app.SetStatusBarMessage(message, SAPbouiCOM.BoMessageTime.bmt_Medium, false);
                }
                else
                {
                    System.Windows.Forms.MessageBox.Show(
                        message,
                        "Warning",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning
                    );
                }
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show(message, "Warning");
            }
        }

        #endregion
    }
}

#endregion


#region All
//using SAPbouiCOM.Framework;
//using System;
//using System.Collections.Generic;


//namespace Extract_1
//{
//    class Program
//    {
//        /// <summary>
//        /// The main entry point for the application.
//        /// </summary>
//        /// 
//        public static SAPbobsCOM.Company company;
//        public static SAPbouiCOM.Application app;
//        [STAThread]
//        static void Main(string[] args)
//        {
//            try
//            {
//                Application oApp = null;
//                if (args.Length < 1)
//                {
//                    oApp = new Application();
//                }
//                else
//                {
//                    //If you want to use an add-on identifier for the development license, you can specify an add-on identifier string as the second parameter.
//                    //oApp = new Application(args[0], "XXXXX");
//                    oApp = new Application(args[0]);
//                }
//                Menu MyMenu = new Menu();
//                company = (SAPbobsCOM.Company)Application.SBO_Application.Company.GetDICompany();
//                app = (SAPbouiCOM.Application)Application.SBO_Application;
//                DataInitializer.Initialize();
//                most5lscs.Initialize();

//                setuptables.data.Initialize();
//                MyMenu.AddMenuItems();
//                oApp.RegisterMenuEventHandler(MyMenu.SBO_Application_MenuEvent);
//                Application.SBO_Application.AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(SBO_Application_AppEvent);
//                oApp.Run();
//            }
//            catch (Exception ex)
//            {
//                System.Windows.Forms.MessageBox.Show(ex.Message);
//            }
//        }

//        static void SBO_Application_AppEvent(SAPbouiCOM.BoAppEventTypes EventType)
//        {
//            switch (EventType)
//            {
//                case SAPbouiCOM.BoAppEventTypes.aet_ShutDown:
//                    //Exit Add-On
//                    System.Windows.Forms.Application.Exit();
//                    break;
//                case SAPbouiCOM.BoAppEventTypes.aet_CompanyChanged:
//                    break;
//                case SAPbouiCOM.BoAppEventTypes.aet_FontChanged:
//                    break;
//                case SAPbouiCOM.BoAppEventTypes.aet_LanguageChanged:
//                    break;
//                case SAPbouiCOM.BoAppEventTypes.aet_ServerTerminition:
//                    break;
//                default:
//                    break;
//            }
//        }
//    }
//}

#endregion
