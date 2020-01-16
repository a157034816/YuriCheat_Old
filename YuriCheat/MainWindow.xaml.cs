using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using YuriCheat.CheatHelp;
using YuriCheat.Lib;
using YuriCheat.Lib.SQLHelp;
using YuriCheat.Misc;
using YuriCheat.Model.Setting;
using YuriCheat.Model.Setting.Static;
using YuriCheat.Model.UnitEdit;
using YuriCheat.View;
using YuriCheat.View.Setting;
using YuriCheat.View.UnitEdit;
using GeneralSetting = YuriCheat.Model.Setting.Static.GeneralSetting;
using Path = System.IO.Path;

namespace YuriCheat
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private Thread _thread;

        private delegate void TimerAction();

        private TimerAction _timer;
        private List<Player> _playerList;
        private Player _currentPlayer;
        private UnitsCheat _cheat;

        public MainWindow()
        {
            InitializeComponent();

            Global.MainWindow = this;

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
//            SQLiteinit();

            _playerList = new List<Player>();
            for (var i = 0; i < 8; i++)
            {
                _playerList.Add(new Player(i));
            }

            PlayerList.ItemsSource = _playerList;

            _cheat = new UnitsCheat();
            UnitCheat.Content = _cheat;
        }

        private void IniInit()
        {
            Global.Config = new iniHelp();

            //            Global.OpenFileDialog.InitialDirectory = "c:\\";

            Global.Config.OpenFile("./config.ini");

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

        private void CreateTimer(TimerAction timer)
        {
            _thread = new Thread(new ThreadStart(timer));
            _thread.Start();
        }

        void RunGame()
        {
            //找不到gamemd进程
            if (ProcessHelp.GetPidByProcessName(GeneralSetting.GameName) == 0)
            {
                //启动ra2md
                var startInfo = new ProcessStartInfo
                {
                    FileName = GeneralSetting.Ra2Path,
                    Arguments = "-win",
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
                MessageBox.Show("游戏已经运行了,如果没有显示游戏窗口,请检查任务管理器", "提示");
            }
        }

        void FindGame(bool isRunGame = false)
        {
            try
            {
                if (!GeneralSetting.NoBoxFind)
                {
                    if (!isRunGame)
                    {
                        MessageBox.Show("修改器将进入死循环寻找游戏,直到游戏开启(或者等待5秒后自动跳出死循环)", "提示");
                    }
                }

                bool flag = true;
                Thread thread = new Thread(new ThreadStart(delegate
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Thread.Sleep(1000);
                    }

                    flag = false;
                }));
                thread.Start();
                while (ProcessHelp.GetPidByProcessName(GeneralSetting.GameName) == 0 && flag)
                {
                }

                thread.Abort();
                if (ProcessHelp.GetPidByProcessName(GeneralSetting.GameName) == 0 && !flag)
                {
                    MessageBox.Show("修改器未找到游戏", "提示");
                    return;
                }

                //只要找到就checkbox,并开启线程
                Global.GameIsRun = true;
                BaseGrid.IsEnabled = true;
                MemoryControlHelp.OpenProcess(GeneralSetting.GameName);
                MI启动.IsEnabled = false;
                MI寻找.IsEnabled = false;
                CreateTimer(delegate()
                {
                    do
                    {
                        //判断对局状态
                        int addr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x00683D4C, typeof(int));
                        int tag = (int) MemoryControlHelp.ReadValue(addr + 0x30C, typeof(int));
                        StatusBar.Dispatcher?.Invoke(() =>
                        {
                            if (tag > 0)
                            {
                                Global.CombatIsRun = true;
                                BaseGrid.IsEnabled = true;
                            }
                            else
                            {
                                Global.CombatIsRun = false;
                                BaseGrid.IsEnabled = false;
                                //TODO:关闭某些一开局就会重置的选项
                                PlayerList.SelectedIndex = -1;
                                MemoryControlHelp.FreeAddr();
                            }
                        });

                        Thread.Sleep(500);
                    } while (ProcessHelp.GetPidByProcessName(GeneralSetting.GameName) != 0);

                    //直到没找到
                    StatusBar.Dispatcher?.Invoke(() =>
                    {
                        Global.GameIsRun = false;
                        Global.UnitClassList = default;
                        MemoryControlHelp.FreeAll();
                        MI启动.IsEnabled = true;
                        MI寻找.IsEnabled = true;
                    });
                    _thread.Abort();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private void FindGame_OnClick(object sender, RoutedEventArgs e)
        {
            FindGame();
        }

        private void RunGame_OnClick(object sender, RoutedEventArgs e)
        {
            RunGame();
            FindGame(true);
        }

        private void MainWindow_OnClosed(object sender, EventArgs e)
        {
            _thread?.Abort();
            _cheat.Free();
            Global.CheatDb.Close();
        }

        private void PlayerList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count != 0)
            {
                _currentPlayer = (Player) e.AddedItems[0];
            }
        }

        private void MI选项_Click(object sender, RoutedEventArgs e)
        {
            SettingWindow settingWindow = new SettingWindow();
            settingWindow.Show();
        }


        #region Cheat

        //        private void TB_金钱数量_OnTextChanged(object sender, TextChangedEventArgs e)
        //        {
        //            var tb = sender as TextBox;
        //            try
        //            {
        //                _currentPlayer.金钱数量 = Convert.ToInt32(tb.Text);
        //            }
        //            catch (Exception ex)
        //            {
        //                _currentPlayer.金钱数量 = 10000;
        //            }
        //        }

        private static byte[] 金钱不减缓存表 = {0x89, 0x83, 0x0C, 0x03, 0x00, 0x00};

        private void CB_金钱不减_OnClick(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            const long addr = 0x004F98BF;
            if (cb.IsChecked == true)
            {
                for (var i = 0; i < 6; i++)
                {
                    MemoryControlHelp.WriteValue(addr + i, (byte) 0x90);
                }
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    MemoryControlHelp.WriteValue(addr + i, 金钱不减缓存表[i]);
                }
            }
        }

        private static byte[] 建造拦截1 = {0x0F, 0x84, 0xC4, 0x01, 0x00, 0x00};
        private static byte[] 建造拦截2 = {0x0F, 0x84, 0xB6, 0x01, 0x00, 0x00};

        private void CB_随处建造_OnClick(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            const long addr1 = 0x00400000 + 0xABAAC;
            const long addr2 = 0x00400000 + 0xABABA;

            if (cb.IsChecked == true)
            {
                for (var i = 0; i < 6; i++)
                {
                    MemoryControlHelp.WriteValue(addr1 + i, (byte) 0x90);
                }

                for (var i = 0; i < 6; i++)
                {
                    MemoryControlHelp.WriteValue(addr2 + i, (byte) 0x90);
                }
            }
            else
            {
                for (var i = 0; i < 6; i++)
                {
                    MemoryControlHelp.WriteValue(addr1 + i, 建造拦截1[i]);
                }

                for (var i = 0; i < 6; i++)
                {
                    MemoryControlHelp.WriteValue(addr2 + i, 建造拦截2[2]);
                }
            }
        }

        private void Cheat_OnClick(object sender, RoutedEventArgs e)
        {
            int UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
            int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

            int UnitAddr;

            for (int i = 0; i < UnitCount; i++)
            {
                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));

                foreach (UnitsCheat.UnitCheatDelegate cheatDelegate in _cheat._delegates)
                {
                    cheatDelegate(UnitAddr);
                }
            }
        }

        private void CB_消除黑幕_OnClick(object sender, RoutedEventArgs e)
        {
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
        }

        #endregion

        private byte[] 测试values;

        private void MI测试1_Click(object sender, RoutedEventArgs e)
        {
            int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
            int UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase, typeof(int));
            int UnitClass = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
            测试values = MemoryControlHelp.ReadBytes(UnitClass, 0xFFF);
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

        private void MI单位模板编辑器_Click(object sender, RoutedEventArgs e)
        {
            if (Global.UnitClassList == default)
            {
                Global.UnitClassList = new List<UnitClassModel>();
                string sql = new SQLQuery().Table("unit_class").Order("id").Create();
                SQLiteDataReader sqLiteDataReader = Global.CheatDb.Query(sql);
                while (sqLiteDataReader.Read())
                {
                    UnitClassModel uc = new UnitClassModel();
                    uc.ID = sqLiteDataReader.GetInt32(0);
                    uc.Name = sqLiteDataReader.GetString(1);
                    string s = sqLiteDataReader.GetString(2);
                    uc.Bytes = Convert.FromBase64String(s);
                    Global.UnitClassList.Add(uc);
                }
            }

            var unitClassEdit = new UnitEdit();
            unitClassEdit.Show();
        }

        private void MI测试3_Click(object sender, RoutedEventArgs e)
        {
            string sql = new SQLInsert().Table("unit_class").SetKV("name", "a").Create();
            int a = Global.CheatDb.Exec(sql);
        }
    }
}