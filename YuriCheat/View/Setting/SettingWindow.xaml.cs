using System.Windows;
using YuriCheat.Model.Setting;
using YuriCheat.ViewModel.Setting;

namespace YuriCheat.View.Setting
{
    public partial class SettingWindow : Window
    {
        private GeneralSettingViewModel General { get; }
        private HotKeySettingViewModel HotKey { get; }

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
            MessageBox.Show("虽然界面上面没有刷新,但是已经修改完毕");
        }

        private void ChangeRa2Path_OnClick(object sender, RoutedEventArgs e)
        {
            Global.INIChangeRa2Path();
            MessageBox.Show("虽然界面上面没有刷新,但是已经修改完毕");
        }
    }
}