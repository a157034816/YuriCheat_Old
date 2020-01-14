using System.IO;
using System.Windows;
using YuriCheat.Misc.Setting;

namespace YuriCheat
{
    public partial class SettingWindow : Window
    {
        class 通用设置
        {
            public string GamePath
            {
                get => Misc.Setting.通用设置.GamePath;
                set{}
            }

            public string Ra2Path
            {
                get => Misc.Setting.通用设置.Ra2Path;
                set{}
            }

            public bool NoBoxRun
            {
                get => Misc.Setting.通用设置.NoBoxRun;
                set => Misc.Setting.通用设置.NoBoxRun = value;
            }

            public bool NoBoxFind
            {
                get => Misc.Setting.通用设置.NoBoxFind;
                set => Misc.Setting.通用设置.NoBoxFind = value;
            }
        }

        public SettingWindow()
        {
            InitializeComponent();

            Init();
        }

        private void Init()
        {
            TI通用.Content = new 通用设置();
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