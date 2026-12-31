using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using GlobalVariableModuleCs;
using VM.Core;

namespace UC10
{
    public partial class StrapSettingPage : UserControl
    {
        // Use the same name that works in your HookTap page
        private const string GlobalModule = "全局变量1";

        private bool _loaded;

        public StrapSettingPage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            ImageHost.SizeChanged += (s, e) =>
            {
                if (e.NewSize.Width > 0 && e.NewSize.Height > 0)
                    ImageControl_0.Size = e.NewSize;
            };
        }

        // Min, Max pairs. Each name is also the global variable name.
        private TextBox[] Boxes => new[]
        {
            S_LeftMin, S_LeftMax, S_RightMin, S_RightMax, S_AreaMin, S_AreaMax
        };

        private static GlobalVariableModuleTool Globals =>
            VmSolution.Instance[GlobalModule] as GlobalVariableModuleTool;

        private static string Format(TextBox box, float value) =>
            value.ToString(box.Name.StartsWith("S_Area") ? "F0" : "F1", CultureInfo.InvariantCulture);

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _loaded = false;
            try
            {
                // TODO: copy the image lines from your HookTap page here, using Flow6

                foreach (var box in Boxes)
                {
                    string raw = Globals.GetGlobalVar(box.Name);
                    box.Text = float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)
                        ? Format(box, v) : raw;
                }
                _loaded = true;
                StatusText.Text = "Current limits loaded.";
            }
            catch (Exception ex)
            {
                StatusText.Text = "Could not load: " + ex.Message;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!_loaded)
            {
                StatusText.Text = "Not saved. Limits were not loaded.";
                return;
            }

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
                {
                    boxes[i].Text = Format(boxes[i], values[i]);
                    Globals.SetGlobalVar(boxes[i].Name, boxes[i].Text);
                }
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
