/*
 * Created by VisionMaster.
 * User: user
 * Date: 8/6/2026
 * Time: 5:34 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using VM.Core;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Apps.PcUI.Controls;
using VM.PlatformSDKCS;
using System.Text;
using Apps.Localization;
using System.Diagnostics;
using System.Windows.Threading;
using System.Windows.Media.Animation;
using UC10.Data_Page;

namespace UC10
{
    /// <summary>
    /// MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {

        public object LoadSolutionDataContext
        {
            get
            {
                return PlatformSDKManager.CreateInstance();
            }
        }

        #region Const

        public const string strSolutionFolder = "C:\\Users\\user\\Documents";

        #endregion

        #region variable

        private string strSolutionName = "test_V4.4.0.sol";

        PlcConnection plc = new PlcConnection();
        DispatcherTimer timer = new DispatcherTimer();
        bool isProcessing = false;
        private bool _plcConnected;

        private OverviewPage _overviewPage;
        private FoldingPage _foldingPage;
        private FoldingCamPage _foldingCamPage;
        private DataNavPage _dataNavPage;      // ← was never initialized
        private HookTapSettingPage _hookTapSettingPage;
        private readonly bool[] _flowCompleted = new bool[10];

        private bool _sidebarOpen = true;

        private AnacondaConnection2 _anaconda;
        private bool _anacondaConnected = true;

        #endregion

        public MainWindow()
        {
            CheckPlatformSDKCS();

            InitializeComponent();

            ProgressMask progressMask = new ProgressMask() { Name = "windowShadow" };

            progressMask.SetBinding(DataContextProperty, new Binding("LoadSolutionDataContext") { ElementName = "PlatformSDKForm" });
            progressMask.SetBinding(VisibilityProperty, new Binding("IsShow") { Converter = new BooleanToVisibilityConverter() });
            progressMask.SetBinding(ProgressMask.ValueProperty, new Binding("ProgressValue"));
            progressMask.SetBinding(ProgressMask.MessageProperty, new Binding("ProgressMessage"));
            progressMask.SetBinding(ProgressMask.IsShowProgressBarProperty, new Binding("IsShowProgressBar"));

            InitLang();

            // Solution callbacks
            ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionLoadBeginCallBack += MSolutionManager_OnSolutionLoadBeginCallBack;
            ServerSDKManager.serverSDKManager.mSolutionManager.OnSolutionLoadEndCallBack += MSolutionManager_OnSolutionLoadEndCallBack;
            ServerSDKManager.serverSDKManager.mSolutionManager.OnProxyCrashNotice += MSolutionManager_OnProxyCrashNotice;

            try
            {
                VmSolution.OnSolutionSaveBeginCallBack += VmSolution_OnSolutionSaveBeginCallBack;
            }
            catch (Exception ex)
            {
                FileNotFoundException fileEx = null;
                Exception current = ex;

                while (current != null)
                {
                    if (current is FileNotFoundException)
                    {
                        fileEx = (FileNotFoundException)current;
                        break;
                    }
                    current = current.InnerException;
                }

                MessageBox.Show(
                    "VisionMaster Startup Error\n\n" +
                    "Message:\n" + ex.Message + "\n\n" +
                    "Missing File:\n" +
                    (fileEx != null ? fileEx.FileName : "NOT FOUND") +
                    "\n\n" +
                    "Full Exception:\n" + ex,
                    "UC10",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                throw;
            }

            VmSolution.OnSolutionSaveEndCallBack += VmSolution_OnSolutionSaveEndCallBack;
            VmSolution.OnSolutionSaveProgressCallBack += VmSolution_OnSolutionSaveProgressCallBack;

            // ── Initialize all pages before anything uses them ──────────────
            _overviewPage = new OverviewPage();
            _dataNavPage = new DataNavPage();   // ← FIX: was missing
            _foldingPage = new FoldingPage();
            _hookTapSettingPage = new HookTapSettingPage();

            Grid.SetColumn(_foldingPage, 1);
            SidebarContentGrid.Children.Add(_foldingPage);
            _foldingPage.Visibility = Visibility.Collapsed;
            // ────────────────────────────────────────────────────────────────

            // PLC Connection
            _plcConnected = plc.Connect();
            if (_plcConnected)
            {
                SetVisionReady(false);   // clear any old value left in W0
                MessageBox.Show("PLC Connected");

                timer.Interval = TimeSpan.FromMilliseconds(100);
                timer.Tick += _dataNavPage.Timer_Tick;  // ← safe now; _dataNavPage is initialized
                //timer.Start(); //open later
            }
            else
            {
                MessageBox.Show("PLC Connection Failed. Please exit and reopen to connect again.");
            }

            InitializeDatabase();

            // Project status callback
            VmSolution.OnWorkStatusEvent += VmSolution_OnWorkStatusEvent;

            NavOverview.IsChecked = true;
            Loaded += (s, e) => NavigateTo("NavOverview");
        }

        // Writes 1 to W0 when the vision solution is loaded, otherwise 0
        private void SetVisionReady(bool ready)
        {
            if (!_plcConnected)
                return;

            try
            {
                plc.Write("W0", ready ? 1 : 0);   // TODO: change to your PlcConnection write method
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to write W0: " + ex.Message);
            }
        }

        private void VmSolution_OnWorkStatusEvent(ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workStatusInfo)
        {
            try
            {
                if (workStatusInfo.nWorkStatus == 0)
                {
                    int camera = 0;

                    switch (workStatusInfo.nProcessID)
                    {
                        case 10000: camera = 6; break;
                        case 10001: camera = 8; break;
                        case 10002: camera = 7; break;
                        case 10003: camera = 3; break;
                        case 10004: camera = 4; break;
                        case 10005: camera = 5; break;

                    }

                    if (camera != 0)
                    {
                        _overviewPage.UpdateCamera(camera);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            if (isProcessing)
                return;

            try
            {
                // read PLC address here
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in timer tick function" + ex.Message);
            }
        }

        private void VmSolution_OnSolutionSaveBeginCallBack(object sender, Apps.UIHelper.Extern.ObjectEventArgs args)
        {
            try
            {
                PlatformSDKManager.CreateInstance().IsShow = true;
                PlatformSDKManager.CreateInstance().ProgressMessage = AppLocalizationService.GetLang("方案保存中");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "STARTUP ERROR\n\n" +
                    "Message:\n" + ex.Message + "\n\n" +
                    "FileName:\n" + (ex as System.IO.FileNotFoundException)?.FileName + "\n\n" +
                    "Inner Exception:\n" + ex.InnerException?.Message + "\n\n" +
                    "StackTrace:\n" + ex.StackTrace,
                    "UC10 Startup Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                throw;
            }
        }

        private void VmSolution_OnSolutionSaveProgressCallBack(object sender, Apps.UIHelper.Extern.ObjectEventArgs args)
        {
            var progress = (uint)args.Param;
            PlatformSDKManager.CreateInstance().ProgressValue = progress;
        }

        private void VmSolution_OnSolutionSaveEndCallBack(object sender, Apps.UIHelper.Extern.EndEventArgs args)
        {
            PlatformSDKManager.CreateInstance().IsShow = false;
        }

        private void MSolutionManager_OnProxyCrashNotice(ImvsSdkDefine.IMVS_PROXY_CRASH_SP_INFO proxyCrashInfo)
        {
            var status = (int)proxyCrashInfo.nHasSolStatu;
            Dispatcher.BeginInvoke(new Action(() =>
            {
                SetVisionReady(false);   // vision is no longer ready
                MessageBox.Show("ProxyCrash!");
                if (status == 0) { }       // no solution — clear
                else if (status == 1) { }  // solution exists
            }));
        }

        private void MSolutionManager_OnSolutionLoadBeginCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_BEGEIN_INFO solutionLoadBeginInfo)
        {
            Dispatcher.BeginInvoke(new Action(() => SetVisionReady(false)));

            PlatformSDKManager.CreateInstance().IsShow = true;
            PlatformSDKManager.CreateInstance().ProgressMessage = AppLocalizationService.GetLang("方案加载中");
        }

        private void MSolutionManager_OnSolutionLoadEndCallBack(ImvsSdkDefine.IMVS_SOLUTION_LOAD_END_INFO solutionLoadEndInfo)
        {
            bool loaded = solutionLoadEndInfo.nStatus == 0;   // TODO: verify field name in your SDK

            Dispatcher.BeginInvoke(new Action(() =>
            {
                PlatformSDKManager.CreateInstance().IsShow = false;
                SetVisionReady(loaded);   // before the popup, so the PLC doesn't wait for OK

                try
                {
                    if (loaded)
                        VM.Controls.HikMessageBox.Show("Lang_LogTips", "Lang_SolLoadSuc", VM.Controls.MessageIcons.Ok, true);
                    else
                        VM.Controls.HikMessageBox.Show(AppLocalizationService.GetLang("Lang_SolLoadErr") + " " + solutionLoadEndInfo.nStatus);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }));
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadSolution();
        }

        private async void LoadSolution()
        {
            try
            {
                string strSolutionPath = "D:\\test_V4.4.0.sol";
                await PlatformSDKManager.CreateInstance().LoadSolution(strSolutionPath);
            }
            catch (Exception ex)
            {
                SetVisionReady(false);
                PlatformSDKManager.CreateInstance().IsShow = false;
                MessageBox.Show("Solution load failed: " + ex.Message);
            }
        }

        bool isShutDown = false;

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!isShutDown)
            {
                try
                {
                    e.Cancel = true;
                    var result = VM.Controls.HikMessageBox.Show(
                        AppLocalizationService.GetLang("Lang_Notice"),
                        AppLocalizationService.GetLang("Lang_Sure") + AppLocalizationService.GetLang("Off") + "?",
                        VM.Controls.MessageButtons.OkOrCancel,
                        VM.Controls.MessageIcons.Question,
                        true);

                    if (result != VM.Controls.DialogResult.Ok)
                        return;

                    if (NeedShowSaveNotice())
                    {
                        string strSolutionPath = Path.Combine(
                            Path.GetDirectoryName(typeof(MainWindow).Assembly.Location) + "\\" + strSolutionFolder + "\\",
                            strSolutionName);

                        PlatformSDKManager.CreateInstance().SaveSolution(strSolutionPath);
                        ShutDown();
                    }
                    else
                    {
                        ShutDown();
                    }
                }
                catch { }
            }
        }

        private bool NeedShowSaveNotice()
        {
            bool isSaveNotice = false;
            try
            {
                isSaveNotice = ServerSDKManager.serverSDKManager.mSolutionManager.IsSolModifyInfo();
            }
            catch { }
            return isSaveNotice;
        }

        internal void ShutDown()
        {
            SetVisionReady(false);

            PlatformSDKManager.CreateInstance().DestoryHandle(new Action(() =>
            {
                Dispatcher.Invoke(() =>
                {
                    isShutDown = true;
                    Close();
                });
            }));
        }

        /// <summary>
        /// Validates that the PlatformSDKCS environment is ready.
        /// </summary>
        private void CheckPlatformSDKCS()
        {
            try
            {
                var initPSDK = VM.PlatformSDKCS.ServerSDKManager.serverSDKManager;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Exception Type:\n" +
                    ex.GetType().FullName +
                    "\n\nMessage:\n" +
                    ex.Message +
                    "\n\nStackTrace:\n" +
                    ex.StackTrace,
                    "VisionMaster Initialization Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                isShutDown = true;
                App.Current.MainWindow.Close();
                Environment.Exit(0);
            }
        }

        private static void InitLang()
        {
            try
            {
                string langSet = Apps.Localization.AppLocalizationService.GetLangParm();
                LocalizationResourceDictionary.Instance.Source = new Uri(
                    "pack://SiteOfOrigin:,,,/Lang/" + langSet + ".xaml", UriKind.Absolute);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "InitLang Failed.\n\n" +
                    "Message:\n" + ex.Message +
                    "\n\nInnerException:\n" + ex.InnerException?.Message);
            }
        }

        private void NavButton_Checked(object sender, RoutedEventArgs e)
        {
            var button = sender as RadioButton;
            if (button == null)
                return;

            NavigateTo(button.Name); 
        }

        private async void InitializeDatabase()
        {
            bool connected = await DatabaseService.Instance.InitializeAsync(
                server: "localhost",
                database: "uc10_welding",
                userId: "root",
                password: "root");

            if (!connected)
                Debug.WriteLine("Database connection failed: " + DatabaseService.Instance.LastError);
            else
                Debug.WriteLine("Database connected.");
        }

        private void NavigateTo(string pageKey)
        {
            if (_foldingCamPage != null)
                _foldingCamPage.Visibility = Visibility.Collapsed;

            // Show DataNavPage tab strip only when on the Data page
            DataNavPageHost.Visibility = pageKey == "NavData"
                ? Visibility.Visible
                : Visibility.Collapsed;

            DataNavPageHost2.Visibility = pageKey == "NavData2"
                ? Visibility.Visible
                : Visibility.Collapsed;

            UIElement content;

            switch (pageKey)
            {
                case "NavData":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    _overviewPage.Visibility = Visibility.Collapsed;
                    content = null; // tab strip is in its own row; content area is empty (or sub-pages go here)
                    break;

                case "NavData2":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    _overviewPage.Visibility = Visibility.Collapsed;
                    content = null; // tab strip is in its own row; content area is empty (or sub-pages go here)
                    break;

                case "NavOverview":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    _overviewPage.Visibility = Visibility.Visible;
                    content = _overviewPage; 
                    break;

                case "NavCutWeld":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    content = PlaceholderPage("Cut Weld");
                    break;

                case "NavHookTab": //Hoook Tap Setting Page
                    _foldingPage.Visibility = Visibility.Collapsed;
                    //content = PlaceholderPage("Hook Tab Inspection");
                    _hookTapSettingPage.Visibility = Visibility.Visible;
                    content = _hookTapSettingPage;
                    break; 

                case "NavIndexerA":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    content = PlaceholderPage("Indexer A");
                    break;

                case "NavFolding2":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    if (_foldingCamPage == null)
                    {
                        _foldingCamPage = new FoldingCamPage();
                        Grid.SetColumn(_foldingCamPage, 1);
                        SidebarContentGrid.Children.Add(_foldingCamPage);
                    }
                    _foldingCamPage.Visibility = Visibility.Visible;
                    content = null;
                    break;

                case "NavFolding":
                    _foldingPage.Visibility = Visibility.Visible;
                    content = null;
                    break;

                case "NavParameters":
                    _foldingPage.Visibility = Visibility.Collapsed;
                    content = PlaceholderPage("Parameters");
                    break;

                default:
                    _foldingPage.Visibility = Visibility.Collapsed;
                    if (_foldingCamPage != null)
                        _foldingCamPage.Visibility = Visibility.Collapsed;
                    content = _overviewPage;
                    break;
            }

            MainContent.Content = content;
        }

        /// <summary>
        /// Temporary stand-in so the shell is runnable before the real pages exist.
        /// Delete once every page above has a real UserControl.
        /// </summary>
        private static UIElement PlaceholderPage(string pageName)
        {
            return new TextBlock
            {
                Text = $"{pageName} page",
                FontSize = 18,
                Foreground = (System.Windows.Media.Brush)Application.Current.Resources["TextSecondaryBrush"],
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
        }

        public event Action<int, int> CameraConnectionChanged;

        private void Handle_OnCameraConenctStatusCallBackEvent(ImvsSdkDefine.IMVS_CAMERA_CONNECT_STATUS_INFO cameraConnectStatusInfo)
        {
            int cameraID = (int)cameraConnectStatusInfo.nCameraID;
            int connectStatus = (int)cameraConnectStatusInfo.nConnectStatus;
            Console.WriteLine($"Camera ID {cameraID} connection: {connectStatus}");
            CameraConnectionChanged?.Invoke(cameraID, connectStatus);
        }

        private string GetOutputStringSafe(dynamic moduResult, string name)
        {
            var output1 = moduResult?.GetOutputString(name);
            if (output1?.astStringVal != null && output1.astStringVal.Length > 0)
            {
                return output1.astStringVal[0]?.strValue;
            }
            try
            {
                var output = moduResult?.GetOutputString(name);
                if (output?.astStringVal != null && output.astStringVal.Length > 0)
                {
                    return output.astStringVal[0]?.strValue;
                }
            }
            catch
            {
                // silently ignore
            }
            return null;
        }

        private void SidebarToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_sidebarOpen)
            {
                var anim = new DoubleAnimation(220, 0, TimeSpan.FromMilliseconds(220))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                anim.Completed += (s, _) =>
                {
                    SidebarBorder.Visibility = Visibility.Collapsed;
                    CollapsedToggleBar.Visibility = Visibility.Visible;
                };

                SidebarBorder.BeginAnimation(FrameworkElement.WidthProperty, anim);
            }
            else
            {
                SidebarBorder.Visibility = Visibility.Visible;
                CollapsedToggleBar.Visibility = Visibility.Collapsed;

                var anim = new DoubleAnimation(0, 220, TimeSpan.FromMilliseconds(220))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };

                SidebarBorder.BeginAnimation(FrameworkElement.WidthProperty, anim);
            }

            _sidebarOpen = !_sidebarOpen;
        }
    }
}
