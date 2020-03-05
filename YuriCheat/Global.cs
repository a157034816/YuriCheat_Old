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
        public static iniHelp CallQueueConfig { get; set; }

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
            MainWindow.Dispatcher?.Invoke(() => { MainWindow.提示文本.Content = s; });
        }

        public static string UTF8toGB2312(string str)
        {
            try
            {
                Encoding utf8 = Encoding.GetEncoding(65001);
                Encoding gb2312 = Encoding.Default; //Encoding.Default ,936
                byte[] temp = Encoding.Convert(utf8, gb2312, utf8.GetBytes(str));
                return gb2312.GetString(temp);
            }
            catch (Exception ex) //(UnsupportedEncodingException ex)
            {
                return null;
            }
        }

        public static bool isNumberic(string message)
        {
            //判断是否为整数字符串
            //是的话则将其转换为数字并将其设为out类型的输出值、返回true, 否则为false
            try
            {
                //当数字字符串的为是少于4时，以下三种都可以转换，任选一种
                //如果位数超过4的话，请选用Convert.ToInt32() 和int.Parse()
 
                //result = int.Parse(message);
                //result = Convert.ToInt16(message);
                int int32 = Convert.ToInt32(message);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}