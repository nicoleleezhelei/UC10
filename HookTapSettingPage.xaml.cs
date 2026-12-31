using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using GlobalVariableModuleCs;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using VM.Core;

namespace UC10VisionSoftware
{
    public partial class HookTapSettingPage : UserControl
    {
        // Change these to the names used in your solution
        private const string GlobalModule = "全局变量1";
        private const string ImageModule = "Flow3.Output Image1";

        private bool _loaded;

        public HookTapSettingPage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private TextBox[] Boxes => new[]
        {
            TopMin, TopMax, BottomMin, BottomMax,
            LeftMin, LeftMax, RightMin, RightMax
        };

        private static GlobalVariableModuleTool Globals =>
            (GlobalVariableModuleTool)VmSolution.Instance[GlobalModule];

        // Assumes your app has already loaded the .sol file
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                RenderView.ModuleSource = VmSolution.Instance[ImageModule] as VmModule;

                foreach (var box in Boxes)
                    box.Text = Globals.GetGlobalVar("HT_" + box.Name);

                _loaded = true;
                StatusText.Text = "Current limits loaded.";
            }
            catch (Exception ex)
            {
                _loaded = false;
                StatusText.Text = "Could not load from VisionMaster: " + ex.Message;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!_loaded)
            {
                StatusText.Text = "Not saved. Limits were not loaded.";
                return;
            }

            // Check all eight values before writing any of them
            var boxes = Boxes;
            var values = new float[boxes.Length];

            for (int i = 0; i < boxes.Length; i++)
            {
                if (!float.TryParse(boxes[i].Text, NumberStyles.Float, CultureInfo.InvariantCulture, out values[i])
                    || !(values[i] > 0) || float.IsInfinity(values[i]))
                {
                    StatusText.Text = "Not saved. " + boxes[i].Name + " must be a number above 0.";
                    return;
                }
            }

            for (int i = 0; i < boxes.Length; i += 2)
            {
                if (values[i] >= values[i + 1])
                {
                    StatusText.Text = "Not saved. " + boxes[i].Name + " must be smaller than " + boxes[i + 1].Name + ".";
                    return;
                }
            }

            try
            {
                for (int i = 0; i < boxes.Length; i++)
                    Globals.SetGlobalVar("HT_" + boxes[i].Name, values[i].ToString(CultureInfo.InvariantCulture));

                VmSolution.Save();
                StatusText.Text = "Saved at " + DateTime.Now.ToString("HH:mm:ss") + ".";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Save failed: " + ex.Message;
            }
        }
    }
}
