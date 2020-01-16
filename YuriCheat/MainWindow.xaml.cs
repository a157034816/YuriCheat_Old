using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using YuriCheat.CheatHelp;
using YuriCheat.Lib;
using YuriCheat.Lib.Misc;
using YuriCheat.Lib.SQLHelp;
using YuriCheat.Misc;
using YuriCheat.View.Setting;
using YuriCheat.View.UnitEdit;
using YuriCheat.ViewModel.Main;
using GeneralSetting = YuriCheat.Model.Setting.Static.GeneralSetting;

namespace YuriCheat
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {

        private UnitsCheat Cheat { get;}

        public MainViewModel MainViewModel { get; }

        public MainWindow()
        {
            InitializeComponent();

            MainViewModel = new MainViewModel();
            BaseGrid.DataContext = MainViewModel;
            
            Cheat = new UnitsCheat();
            UnitCheat.DataContext = Cheat;
            
            Init();
        }

        private void Init()
        {
            if (!ProcessHelp.IsAdministrator())
            {
                MessageBox.Show("请以管理员身份运行程序");
                Application.Current.Shutdown();
            }
            
            IniInit();


        }

        private void IniInit()
        {
            Global.OptionConfig = new iniHelp();
            Global.OptionConfig.OpenFile("./config.ini");

            var path = "";
            path = GeneralSetting.GamePath;
            if (!File.Exists(path))
            {
                Global.INIChangeGamePath();
            }

            path = GeneralSetting.Ra2Path;
            if (!File.Exists(path))
            {
                Global.INIChangeRa2Path();
            }
        }

//        private void SQLiteinit()
//        {
//            Global.CheatDb = SQLiteHelp.Open("YuriCheat");
//            string sql;
//            sql = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name='unit_class';";
//            SQLiteDataReader sqLiteDataReader = Global.CheatDb.Query(sql);
//            sqLiteDataReader.Read();
//            int count = sqLiteDataReader.GetInt32(0);
//            if (count == 0)
//            {
//                sql = new SQLCreateTable().Table("unit_class")
//                    .InsertField("id", FieldType.Integer, true, true)
//                    .InsertField("name", FieldType.Text)
//                    .InsertField("data", FieldType.Blob)
//                    .Create();
//                Global.CheatDb.Exec(sql);
//            }
//        }

        void RunGame()
        {
            if (GeneralSetting.Ra2Path!= "" && ProcessHelp.GetPidByProcessName(GeneralSetting.GameName) == 0)
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = GeneralSetting.Ra2Path,
                    Arguments = "-speedcontrol -win",
                    WindowStyle = ProcessWindowStyle.Normal
                };
                //启动的应用程序名称
                Process.Start(startInfo);
                if (!GeneralSetting.NoBoxRun)
                {
                    MessageBox.Show("正在运行游戏", "提示");
                }
            }
            else
            {
                MessageBox.Show("游戏已经在运行了,如果没有显示游戏窗口,请检查任务管理器", "提示");
            }
        }

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            MenuItem MI = sender as MenuItem;
            switch (MI.Header)
            {
                case "启动":
                    RunGame();
                    break;
                case "单位模板编辑器":
//                    if (Global.UnitClassList == default)
//                    {
//                        Global.UnitClassList = new List<UnitClassModel>();
//                        string sql = new SQLQuery().Table("unit_class").Order("id").Create();
//                        SQLiteDataReader sqLiteDataReader = Global.CheatDb.Query(sql);
//                        while (sqLiteDataReader.Read())
//                        {
//                            UnitClassModel uc = new UnitClassModel();
//                            uc.ID = sqLiteDataReader.GetInt32(0);
//                            uc.Name = sqLiteDataReader.GetString(1);
//                            string s = sqLiteDataReader.GetString(2);
//                            uc.Bytes = Convert.FromBase64String(s);
//                            Global.UnitClassList.Add(uc);
//                        }
//                    }

                    Global.UnitClassEdit = new UnitEditWindow();
                    Global.UnitClassEdit.Show();
                    break;
                case "选项":
                    SettingWindow settingWindow = new SettingWindow();
                    settingWindow.Show();
                    break;
                default:
                    MessageBox.Show("暂时还没有此功能,可能是作者忘记了,可以提醒一下哦");
                    break;
            }
        }

        private void Button_OnClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            switch (btn.Content)
            {
                case "消除黑幕":
                    int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                    int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr, typeof(int));
                    Asm asm = new Asm();
                    asm.Pushad();
                    asm.Push_EBX();
                    asm.Mov_EDX(playerbaseAddr);
                    asm.Mov_ECX(0x87F7E8);
                    asm.Push_EDX();
                    asm.Mov_EBX(0x00577D90);
                    asm.Call_EBX();
                    asm.Pop_EBX();
                    asm.Popad();
                    asm.Ret();
                    asm.RunAsm(ProcessHelp.GetPidByProcessName(GeneralSetting.GameName));
                    return;
                case "修改":
                            
                    int UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
                    int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

                    int UnitAddr;
                    
                    switch (btn.Tag)
                    {
                        case "等级":

                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                switch (Cheat.Level)
                                {
                                    case 0:
                                        MemoryControlHelp.WriteValue(UnitAddr + 0x152, (short) 0);
                                        break;
                                    case 1:
                                        MemoryControlHelp.WriteValue(UnitAddr + 0x152, (short) 0x3F80);
                                        break;
                                    case 2:
                                        MemoryControlHelp.WriteValue(UnitAddr + 0x152, (short) 0x4000);
                                        break;
                                }
                            }

                            break;
                        case "攻击倍数":
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x160, Convert.ToDouble(Cheat.Attack));
                            }

                            break;
                        case "防御倍数":
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x158, Convert.ToDouble(Cheat.Armor));
                            }
                            break;
                        case "速度倍数":
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x580, Convert.ToDouble(Cheat.Speed));
                            }
                            break;
                    }

                    break;
                default:
                    MessageBox.Show("暂时还没有此功能,可能是作者忘记了,可以提醒一下哦");
                    return;
            }

            switch (btn.Tag)
            {
                case "":
                case "等级":
                    break;
            }
        }

        private void MainWindow_OnClosed(object sender, EventArgs e)
        {
            MainViewModel.Free();
        }

        private void PlayerList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count != 0)
            {
                MainViewModel.Info.CurrentPlayer = (Player) e.AddedItems[0];
            }
        }



        private void Cheat_OnClick(object sender, RoutedEventArgs e)
        {
        }


        private byte[] 测试values;

        private void MI测试1_Click(object sender, RoutedEventArgs e)
        {
            int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
            int UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase, typeof(int));
            int UnitClass = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
            测试values = MemoryControlHelp.ReadBytes(UnitClass, 0xF00);
//            string sql = new SQLInsert().Table("test").SetKV("name", "灰熊").SetKV("data", Convert.ToBase64String(测试values)).Create();
//            _db.Exec(sql);
        }

        private void MI测试2_Click(object sender, RoutedEventArgs e)
        {
            int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
            int UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase, typeof(int));
            string sql = new SQLQuery().Table("test").Create();
//            SQLiteDataReader sqLiteDataReader = _db.Query(sql); 
//            sqLiteDataReader.Read();
//            byte[] bytes = Convert.FromBase64String(sqLiteDataReader.GetString(2));
            int UnitClass = MemoryControlHelp.AllocAndWriteBytes(测试values);
            MemoryControlHelp.WriteValue(UnitAddr + 0x6C4, UnitClass);
        }
    }
}