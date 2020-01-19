using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using YuriCheat.Lib;
using YuriCheat.Lib.CheatHelp;
using YuriCheat.Lib.CheatHelp.HotKeyHelp;
using YuriCheat.Lib.Misc;
using YuriCheat.Model.Main;
using YuriCheat.Model.Setting;
using YuriCheat.Model.UnitEdit;
using YuriCheat.View.Setting;
using YuriCheat.View.UnitEdit;
using YuriCheat.ViewModel.Main;

namespace YuriCheat
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private UnitsCheat Cheat { get; }

        public MainViewModel MainViewModel { get; }
        public IntPtr Hwnd;

        public MainWindow()
        {
            InitializeComponent();

            MainViewModel = new MainViewModel();
            Global.MainWindow = this;
            BaseGrid.DataContext = MainViewModel;

            Cheat = new UnitsCheat();
            UnitCheat.DataContext = Cheat;

            CBBuilding.ItemsSource = Global.UnitClassEditWindow.UnitEdit.Building.UnitSysList;
            CBInfantry.ItemsSource = Global.UnitClassEditWindow.UnitEdit.Infantry.UnitSysList;
            CBVehicle.ItemsSource = Global.UnitClassEditWindow.UnitEdit.Vehicle.UnitSysList;
            CBAircraft.ItemsSource = Global.UnitClassEditWindow.UnitEdit.Aircraft.UnitSysList;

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
            Global.OptionConfig.OpenFile("./Config.ini");

            Global.TranslateSysConfig = new iniHelp();
            Global.TranslateSysConfig.OpenFile("./TranslateSysConfig.ini");

            Global.TranslateConfig = new iniHelp();
            Global.TranslateConfig.OpenFile("./TranslateConfig.ini");

            Global.RulesConfig = new iniHelp();
            Global.RulesConfig.OpenFile("./RulesConfig.ini");

            var path = "";
            path = Global.SettingWindow.General.GamePath;
            if (!File.Exists(path))
            {
                Global.INIChangeGamePath();
            }

            path = Global.SettingWindow.General.Ra2Path;
            if (!File.Exists(path))
            {
                Global.INIChangeRa2Path();
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            // 获取窗体句柄
            Hwnd = new WindowInteropHelper(this).Handle;
            HwndSource hWndSource = HwndSource.FromHwnd(Hwnd);
            // 添加处理程序
            if (hWndSource != null) hWndSource.AddHook(WndProc);
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);

            foreach (HotKeySettingModel model in Global.SettingWindow.HotKey.HotKeyList)
            {
                if (model.Check)
                {
                    model.Check = model.Check;
                }
            }
        }

        /// <summary>
        /// 窗体回调函数，接收所有窗体消息的事件处理函数
        /// </summary>
        /// <param name="hWnd">窗口句柄</param>
        /// <param name="msg">消息</param>
        /// <param name="wideParam">附加参数1</param>
        /// <param name="longParam">附加参数2</param>
        /// <param name="handled">是否处理</param>
        /// <returns>返回句柄</returns>
        private IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wideParam, IntPtr longParam, ref bool handled)
        {
            switch (msg)
            {
                case HotKeyManager.WM_HOTKEY:
                    int sid = wideParam.ToInt32();
//                    Console.WriteLine($@"hWnd:{hWnd},
//                        msg:{msg},
//                        wideParam:{wideParam},
//                        longParam:{longParam},
//                        handled:{handled},
//                        sid:{sid}");
                    foreach (HotKeySettingModel model in Global.SettingWindow.HotKey.HotKeyList)
                    {
                        if (model.HotKeyStartId == sid)
                        {
                            model.Exec();
                        }
                    }

                    break;
//                    if (sid == m_HotKeySettings[EHotKeySetting.全屏])
//                    {
//                        hotkeySetting = EHotKeySetting.全屏;
//                        //TODO 执行全屏操作
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.截图])
//                    {
//                        hotkeySetting = EHotKeySetting.截图;
//                        //TODO 执行截图操作
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.播放])
//                    {
//                        hotkeySetting = EHotKeySetting.播放;
//                        //TODO ......
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.前进])
//                    {
//                        hotkeySetting = EHotKeySetting.前进;
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.后退])
//                    {
//                        hotkeySetting = EHotKeySetting.后退;
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.保存])
//                    {
//                        hotkeySetting = EHotKeySetting.保存;
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.打开])
//                    {
//                        hotkeySetting = EHotKeySetting.打开;
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.新建])
//                    {
//                        hotkeySetting = EHotKeySetting.新建;
//                    }
//                    else if (sid == m_HotKeySettings[EHotKeySetting.删除])
//                    {
//                        hotkeySetting = EHotKeySetting.删除;
//                    }
//
//                    MessageBox.Show(string.Format("触发【{0}】快捷键", hotkeySetting.ToString()));
//                    handled = true;
//                    break;
            }

            return IntPtr.Zero;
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

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            MenuItem MI = sender as MenuItem;
            switch (MI.Header)
            {
                case "启动":
                    if (Global.SettingWindow.General.Ra2Path != "" && ProcessHelp.GetPidByProcessName(Global.SettingWindow.General.GameName) == 0)
                    {
                        StringBuilder sb = new StringBuilder();
                        if (Global.SettingWindow.General.IsWindowRun)
                        {
                            sb.Append(" -win");
                        }

                        if (Global.SettingWindow.General.TaskSpeedIsOk)
                        {
                            sb.Append(" -speedcontrol");
                        }

                        var startInfo = new ProcessStartInfo
                        {
                            FileName = Global.SettingWindow.General.Ra2Path,
                            Arguments = sb.ToString(),
                            WindowStyle = ProcessWindowStyle.Normal
                        };
                        //启动的应用程序名称
                        Process.Start(startInfo);
                        if (!Global.SettingWindow.General.NoBoxRun)
                        {
                            MessageBox.Show("正在运行游戏", "提示");
                        }
                    }
                    else
                    {
                        MessageBox.Show("游戏已经在运行了,如果没有显示游戏窗口,请检查任务管理器", "提示");
                    }

                    break;
                case "获取当前单位ini的ID":
                    int UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
                    int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

                    if (UnitCount==1)
                    {
                        int UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase , typeof(int));
                        UnitType type = (UnitType) MemoryControlHelp.ReadValue(UnitAddr + 0x39C, typeof(int));

                        switch (type)
                        {
                            case UnitType.Building:
                                foreach (BuildingModel model in Global.UnitClassEditWindow.UnitEdit.Building.UnitSysList)
                                {
                                    int addr = (int)MemoryControlHelp.ReadValue(UnitAddr + 0x520, typeof(int));
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                    }
                                }
                                break;
                            case UnitType.Infantry:
                                foreach (InfantryModel model in Global.UnitClassEditWindow.UnitEdit.Infantry.UnitSysList)
                                {
                                    int addr = (int)MemoryControlHelp.ReadValue(UnitAddr + 0x6C0, typeof(int));
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                    }
                                }
                                break;
                            case UnitType.Vehicle:
                                foreach (VehicleModel model in Global.UnitClassEditWindow.UnitEdit.Vehicle.UnitSysList)
                                {
                                    int addr = (int)MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                    }
                                }
                                break;
                            case UnitType.Aircraft:
                                Global.DisplayMessage("作者还没有做=.=记得多多提醒");
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                    }
                    else
                    {
                        Global.DisplayMessage("选择的单位太多了!!!");
                    }
                    break;
                case "刷新单位列表":
                    if (MainViewModel.Info.CombatIsRun)
                    {
                        MainViewModel.Info.CombatIsRun = true;
                    }
                    break;
                case "单位模板编辑器":
                    Global.UnitClassEditWindow.Show();
                    break;
                case "选项":
                    Global.SettingWindow.Show();
                    break;
                default:
                    MessageBox.Show("暂时还没有此功能,可能是作者忘记了,可以提醒一下哦");
                    break;
            }
        }

        public void Button_OnClickEx(params string[] args)
        {
            switch (args[0])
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
                    asm.RunAsm(ProcessHelp.GetPidByProcessName(Global.SettingWindow.General.GameName));
                    return;
                case "修改":
                    int UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
                    int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

                    int UnitAddr;

                    switch (args[1])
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
                                MemoryControlHelp.WriteValue(UnitAddr + 0x160, Cheat.Attack);
                            }

                            break;
                        case "防御倍数":
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x158, Cheat.Armor);
//                                MemoryControlHelp.WriteBytes(UnitAddr + 0x158,BitConverter.GetBytes(Cheat.Armor));
                            }

                            break;
                        case "速度倍数":
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x580, Cheat.Speed);
                            }

                            break;
                        case "改变单位":
                            
                            //正式开始
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                UnitType type = (UnitType) MemoryControlHelp.ReadValue(UnitAddr + 0x39C, typeof(int));

                                int UnitClassAddr = 0;
                                int UnitMaxHP;
                                switch (type)
                                {
                                    case UnitType.Building:
                                        if (CBBuilding.SelectedIndex!=-1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x520, ((BuildingModel) CBBuilding.SelectionBoxItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x520, typeof(int));
                                        }
                                        break;
                                    case UnitType.Infantry:
                                        if (CBInfantry.SelectedIndex!=-1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x6C0, ((InfantryModel) CBInfantry.SelectionBoxItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C0, typeof(int));
                                        }
                                        break;
                                    case UnitType.Vehicle:
                                        if (CBVehicle.SelectedIndex!=-1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x6C4, ((VehicleModel) CBVehicle.SelectionBoxItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                        }
                                        break;
                                    case UnitType.Aircraft:
                                        MessageBox.Show("改变失败,作者暂未登记类型");
                                        break;
                                }

                                UnitMaxHP = (int) MemoryControlHelp.ReadValue(UnitClassAddr + 0xA0, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x6C, UnitMaxHP);
                            }

                            break;
                    }

                    break;
                default:
                    MessageBox.Show("暂时还没有此功能,可能是作者忘记了,可以提醒一下哦");
                    return;
            }
        }

        private void Button_OnClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Button_OnClickEx((string) btn.Content, (string) btn.Tag);
        }

        private void MainWindow_OnClosed(object sender, EventArgs e)
        {
            MainViewModel.Free();
            Process.GetCurrentProcess().Kill();
        }

        private void PlayerList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count != 0)
            {
                MainViewModel.Info.CurrentPlayer = (Player) e.AddedItems[0];
            }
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
            //string sql = new SQLQuery().Table("test").Create();
//            SQLiteDataReader sqLiteDataReader = _db.Query(sql); 
//            sqLiteDataReader.Read();
//            byte[] bytes = Convert.FromBase64String(sqLiteDataReader.GetString(2));
            int UnitClass = MemoryControlHelp.AllocAndWriteBytes(测试values);
            MemoryControlHelp.WriteValue(UnitAddr + 0x6C4, UnitClass);
        }

        private void TextBox_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            BindingExpression be = tb.GetBindingExpression(TextBox.TextProperty);
            be.UpdateSource();
        }

        private void ComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string key = "";
            ComboBox cb = sender as ComboBox;
            switch (cb.Name)
            {
                case "CBBuilding":
                    key = "Building";
                    break;
                case "CBInfantry":
                    key = "Infantry";
                    break;
                case "CBVehicle":
                    key = "Vehicle";
                    break;
                case "CBAircraft":
                    key = "Aircraft";
                    break;
            }

            Global.OptionConfig.Write("CheatClass", key, ((UnitBaseModel) cb.SelectedItem).Name);
        }
    }
}