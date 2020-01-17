using System.Windows;
using YuriCheat.Lib.CheatHelp.HotKeyHelp;
using YuriCheat.Model.Setting;
using YuriCheat.ViewModel.Setting;

namespace YuriCheat.View.Setting
{
    public partial class SettingWindow : Window
    {
        public GeneralSettingViewModel General { get; }
        public HotKeySettingViewModel HotKey { get; }


        public SettingWindow()
        {
            InitializeComponent();

            General = new GeneralSettingViewModel();//通用设置
            HotKey = new HotKeySettingViewModel();//热键设置

            TI通用.DataContext = General;
            TI热键.DataContext = HotKey;
        }

        private void ChangeGamePath_OnClick(object sender, RoutedEventArgs e)
        {
            Global.INIChangeGamePath();
        }

        private void ChangeRa2Path_OnClick(object sender, RoutedEventArgs e)
        {
            Global.INIChangeRa2Path();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            Visibility = Visibility.Hidden;
        }
    }
}