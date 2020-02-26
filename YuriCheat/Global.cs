using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using YuriCheat.Lib;
using YuriCheat.Model.Setting;
using YuriCheat.Model.UnitEdit;
using YuriCheat.View.Setting;
using YuriCheat.View.UnitEdit;

namespace YuriCheat
{
    static class Global
    {
        public static MainWindow MainWindow;
        public static SettingWindow SettingWindow = new SettingWindow();
        public static UnitEditWindow UnitClassEditWindow = new UnitEditWindow();

//        public static DBInstance CheatDb;

        public static iniHelp OptionConfig { get; set; }
        public static iniHelp TranslateSysConfig { get; set; }
        public static iniHelp TranslateConfig { get; set; }
        public static iniHelp RulesConfig { get; set; }

        private static readonly OpenFileDialog OpenFileDialog = new OpenFileDialog();

        public static void INIChangeGamePath()
        {
            OpenFileDialog.Filter = "例:gamemd.exe|*.exe";
            if (OpenFileDialog.ShowDialog() == true)
            {
                SettingWindow.General.GamePath = OpenFileDialog.FileName;

                if (!SettingWindow.General.GameName.ToLower().Contains("game"))
                {
                    MessageBox.Show("你选择的游戏路径很可能是不正确的,或许你得重新找找游戏的路径(游戏安装路径下的gamemd文件),如果你觉得正确,且的确是正确的,那么你可以点击右上角X(不会再弹出框框了),然后反馈给作者");
                    INIChangeGamePath();
                }
                else
                {
                    MessageBox.Show("路径正确");
                }
            }
        }

        public static void INIChangeRa2Path()
        {
            OpenFileDialog.Filter = "例:ra2md.exe|*.exe";
            if (OpenFileDialog.ShowDialog() == true)
            {
                SettingWindow.General.Ra2Path = OpenFileDialog.FileName;
                
            }
        }

        public static void DisplayMessage(string s)
        {
            MainWindow.Dispatcher?.Invoke(() =>
            {
                MainWindow.提示文本.Content = s;
            });
        }
    }
}