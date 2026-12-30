using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VM.Core;

namespace UC10
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class OverviewPage : UserControl
    {
        public OverviewPage()
        {
            InitializeComponent();
        }

        public void UpdateCamera(int camera)
        {
            VmProcedure vmProcedure = (VmProcedure)VmSolution.Instance["Flow1"]; //check Uncut befoe 
            VmProcedure vmProcedure1 = (VmProcedure)VmSolution.Instance["Flow2"]; //check Cut Weld
            VmProcedure vmProcedure2 = (VmProcedure)VmSolution.Instance["Flow3"]; //Indexer A 1st check
            VmProcedure vmProcedure3 = (VmProcedure)VmSolution.Instance["Flow4"]; //Indexer A 2nd check
            VmProcedure vmProcedure4 = (VmProcedure)VmSolution.Instance["Flow5"]; //Indexer B surface check?
            VmProcedure vmProcedure5 = (VmProcedure)VmSolution.Instance["Flow6"]; //Output Station

            var ioNameInfos = vmProcedure?.ModuResult?.GetAllOutputNameInfo(); //flow1
            var ioNameInfos1 = vmProcedure1?.ModuResult?.GetAllOutputNameInfo(); //flow2
            var ioNameInfos2 = vmProcedure2?.ModuResult?.GetAllOutputNameInfo(); //flow3
            var ioNameInfos3 = vmProcedure3?.ModuResult?.GetAllOutputNameInfo(); //flow4
            var ioNameInfos4 = vmProcedure4?.ModuResult?.GetAllOutputNameInfo(); //flow5
            var ioNameInfos5 = vmProcedure5?.ModuResult?.GetAllOutputNameInfo(); //flow6
            
            //test this, not yet test for this 
            Application.Current.Dispatcher.Invoke(() =>
            {
                switch (camera)
                {
                    //new added sequence, cut station before checking
                    case 1:
                        ImageControl_0.ImageSource = VmSolution.Instance["@Flow1.[Display].%OutputImage%"];

                        if (ioNameInfos != null)
                        {
                            string result = GetOutputStringSafe(vmProcedure.ModuResult, ioNameInfos[0].Name);
                            //update the ok/ng pattern
                            if (result == "1")
                            {
                                ResultBadge_0.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                                ResultText_0.Text = "OK";
                            }
                            else if (result == "2")
                            {
                                ResultBadge_0.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                                ResultText_0.Text = "NG";
                            }
                        }
                        //UpdateOverallResult();
                        break;

                    case 2:
                        ImageControl_1.ImageSource = VmSolution.Instance[@"Flow2.[Display].%OutputImage%"];
                        if (ioNameInfos1 != null)
                        {
                            string result = GetOutputStringSafe(vmProcedure1.ModuResult, ioNameInfos1[0].Name);
                            if (result == "1")
                            {
                                ResultBadge_1.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                                ResultText_1.Text = "OK";
                            }
                            else if (result == "2")
                            {
                                ResultBadge_1.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                                ResultText_1.Text = "NG";
                            }
                        }
                        //UpdateOverallResult();
                        break;

                    case 3:
                        ImageControl_1.ImageSource = VmSolution.Instance["@Flow3.[Display].%OutputImage%"];
                        if (ioNameInfos2 != null)
                        {
                            string result = GetOutputStringSafe(vmProcedure2.ModuResult, ioNameInfos2[0].Name);
                            if (result == "1")
                            {
                                ResultBadge_1.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                                ResultText_1.Text = "OK";
                            }
                            else if (result == "2")
                            {
                                ResultBadge_1.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                                ResultText_1.Text = "NG";
                            }
                        }
                        //UpdateOverallResult(); no use this, does not have a final result
                        break;

                    case 4:
                        ImageControl_3.ImageSource = VmSolution.Instance["@Flow4.[Display].%Image0%"];
                        if (ioNameInfos3 != null)
                        {
                            string result = GetOutputStringSafe(vmProcedure3.ModuResult, ioNameInfos3[1].Name);
                            if (result == "1")
                            {
                                ResultBadge_2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                                ResultText_2.Text = "OK";
                            }
                            else if (result == "2")
                            {
                                ResultBadge_2.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                                ResultText_2.Text = "NG";
                            }
                        }
                        //UpdateOverallResult(); hwliaoohhh
                        break;

                    case 5:
                        ImageControl_4.ImageSource = VmSolution.Instance["@Flow5.[Display].%OutputImage%"]; //flow4
                        if (ioNameInfos4 != null)
                        {
                            string result = GetOutputStringSafe(vmProcedure4.ModuResult, ioNameInfos4[0].Name);
                            if (result == "1")
                            {
                                ResultBadge_3.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                                ResultText_3.Text = "OK";
                            }
                            else if (result == "2")
                            {
                                ResultBadge_3.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                                ResultText_3.Text = "NG";
                            }
                        }
                        //UpdateOverallResult();                                                     
                        break;

                    case 6:
                        ImageControl_2.ImageSource = VmSolution.Instance["@Flow6.[Display].%OutputImage%"];
                        if (ioNameInfos5 != null)
                        {
                            string result = GetOutputStringSafe(vmProcedure5.ModuResult, ioNameInfos5[0].Name);
                            if (result == "1")
                            {
                                ResultBadge_4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                                ResultText_4.Text = "OK";
                            }
                            else if (result == "2")
                            {
                                ResultBadge_4.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                                ResultText_4.Text = "NG";
                            }
                        }
                        break;
                }//UpdateOverallResult1(); //if need wait five image results, then call function at here and remove the function calling in every case
            });
        }
        
        private void UpdateOverallResult()
        {
            bool hasNg = 
                ResultText_0.Text == "NG" ||
                ResultText_1.Text == "NG" ||
                ResultText_2.Text == "NG" ||
                ResultText_3.Text == "NG" ||
                ResultText_4.Text == "NG";

            if (hasNg)
            {
                OverallResultBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E07A6A"));
                OverallResultText.Text = "FAIL";
            }
            else
            {
                OverallResultBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#339995"));
                OverallResultText.Text = "PASS";
            }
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
                if(output?.astStringVal != null && output.astStringVal.Length > 0)
                {
                    return output.astStringVal[0]?.strValue;
                }
            }
            catch 
            {
                //silently ignore
            }
            return null;
        }
    }
}
