using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using YuriCheat.Lib;
using YuriCheat.Misc;
using YuriCheat.Model.Setting;
using YuriCheat.Model.Setting.Static;
using YuriCheat.Model.UnitEdit;
using GeneralSetting = YuriCheat.Model.Setting.Static.GeneralSetting;

namespace YuriCheat
{
    static class Global
    {
        public static bool GameIsRun
        {
            get => MainWindow.GameIsRun.Value == 100;
            set => MainWindow.GameIsRun.Value = value ? 100 : 0;
        }

        public static bool CombatIsRun
        {
            get => MainWindow.CombatIsRun.Value == 100;
            set => MainWindow.CombatIsRun.Value = value ? 100 : 0;
        }

        public static MainWindow MainWindow { get; set; }
        public static List<UnitClassModel> UnitClassList { get; set; }
        public static DBInstance CheatDb;

        public static iniHelp Config;
        public static OpenFileDialog OpenFileDialog = new OpenFileDialog();

        public static void INIChangeGamePath()
        {
            OpenFileDialog.Filter = "例:gamemd.exe|*.exe";
            if (OpenFileDialog.ShowDialog() == true)
            {
                GeneralSetting.GamePath = OpenFileDialog.FileName;
            }
        }

        public static void INIChangeRa2Path()
        {
            OpenFileDialog.Filter = "例:ra2md.exe|*.exe";
            if (OpenFileDialog.ShowDialog() == true)
            {
                GeneralSetting.Ra2Path = OpenFileDialog.FileName;
            }
        }
    }
}