using System.Windows;
using YuriCheat.Model.Setting;
using YuriCheat.ViewModel.Setting;

namespace YuriCheat.View.Setting
{
    public partial class SettingWindow : Window
    {
        private readonly SettingViewModel _settingViewModel;
        
        public SettingWindow()
        {
            InitializeComponent();

            _settingViewModel = new SettingViewModel();
            TabControl.DataContext = _settingViewModel;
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