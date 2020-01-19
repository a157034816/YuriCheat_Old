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