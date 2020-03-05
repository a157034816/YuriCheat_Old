using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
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

//            string s = (string) MI声明.Header;
//            byte[] b = Encoding.Default.GetBytes(s);
//            StringBuilder sb = new StringBuilder();
//            sb.Append("byte[] b = new byte[35]{");
//            sb.Append(b[0].ToString());
//            for (int i = 1; i < b.Length; i++)
//            {
//                sb.Append(",");
//                sb.Append(b[i].ToString());
//            }
//            sb.Append("}");
//            string s1 = sb.ToString();
            byte[] b = new byte[35]
            {
                66, 121, 58, 183, 197, 198, 168, 206, 222, 201, 249, 187, 185, 186, 220, 179, 244, 32, 32, 183, 180,
                192, 161, 81, 81, 58, 49, 53, 55, 48, 51, 52, 56, 49, 54
            };
//            byte[] b = new byte[66]
//            {
//                215, 247, 213, 223, 58, 183, 197, 198, 168, 206, 222, 201, 249, 187, 185, 186, 220, 179, 244, 32, 32, 32, 32, 188, 248, 211, 218, 195, 187, 211, 208, 186, 220, 186, 195, 181, 216, 189, 187, 193, 247, 198, 189, 204, 168, 44,
//                206, 210,
//                197, 170, 193, 203, 184, 246, 200, 186, 58, 57, 54, 55, 56, 56, 53, 52, 49, 53
//            };
            string s = Encoding.Default.GetString(b);
            MI声明.Header = s;
            //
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


            if (!File.Exists("./队列召唤配置.ini"))
            {
                File.WriteAllText("./队列召唤配置.ini",
                    @";    大家可以自己配置队列
;    快捷键是Ctrl+Alt+小键盘0    到    Ctrl+Alt+小键盘9
;    每个单位之间用逗号隔开,数量的话上限没有测试过,应该蛮多的
;    逗号和冒号必须是这样的(,)(:)
;    前缀j:建筑,b:步兵,z:载具,f:飞机
;    下面会举例
[队列配置]
队列1=j:0,j:1,b:0,z:0
队列2=
队列3=
队列4=
队列5=
队列6=
队列7=
队列8=
队列9=
队列10=
", Encoding.Default);
            }


            var path = Global.SettingWindow.General.GamePath;
            if (!File.Exists(path))
            {
                Global.INIChangeGamePath();
            }

            path = Global.SettingWindow.General.Ra2Path;
            if (!File.Exists(path))
            {
                Global.INIChangeRa2Path();
            }


            if (File.Exists("./公告.txt"))
            {
                var announcementWindow = new AnnouncementWindow();
                announcementWindow.Show();
            }
        }

        #region 快捷键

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

            foreach (HotKeySettingModel model in Global.SettingWindow.HotKey.AndNumberPanelHotKeyList)
            {
                model.Check = true;
            }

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
                    foreach (HotKeySettingModel model in Global.SettingWindow.HotKey.AndNumberPanelHotKeyList)
                    {
                        if (model.HotKeyStartId == sid)
                        {
                            model.Exec();
                        }
                    }

                    foreach (HotKeySettingModel model in Global.SettingWindow.HotKey.HotKeyList)
                    {
                        if (model.HotKeyStartId == sid)
                        {
                            model.Exec();
                        }
                    }

                    break;
            }

            return IntPtr.Zero;
        }

        #endregion

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            MenuItem MI = sender as MenuItem;
            int UnitBase;
            int UnitAddr;
            switch (MI.Tag)
            {
                case "启动":
                    if (Global.SettingWindow.General.Ra2Path != "" &&
                        ProcessHelp.GetPidByProcessName(Global.SettingWindow.General.GameName) == 0)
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
                    UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

                    if (UnitCount == 1)
                    {
                        UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase, typeof(int));
                        int addr = 0;

                        switch (YuriCheatHelp.CheckUnitType(UnitAddr))
                        {
                            case 0: //建筑
                                addr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x520, typeof(int));
                                foreach (BuildingModel model in Global.UnitClassEditWindow.UnitEdit.Building.UnitSysList)
                                {
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                        break;
                                    }
                                }

                                break;
                            case 1: //步兵
                                addr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C0, typeof(int));
                                foreach (InfantryModel model in Global.UnitClassEditWindow.UnitEdit.Infantry.UnitSysList)
                                {
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                        break;
                                    }
                                }

                                break;
                            case 2: //载具
                                addr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                foreach (VehicleModel model in Global.UnitClassEditWindow.UnitEdit.Vehicle.UnitSysList)
                                {
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                        break;
                                    }
                                }

                                break;
                            case 3: //飞机
                                addr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                foreach (AircraftModel model in Global.UnitClassEditWindow.UnitEdit.Aircraft.UnitSysList)
                                {
                                    if (addr == model.Address)
                                    {
                                        Global.DisplayMessage($"单位ID:{model.Id},名称:{model.Name},中文:{model.名称}");
                                        break;
                                    }
                                }

                                break;
                        }
                    }
                    else
                    {
                        Global.DisplayMessage(UnitCount == 0 ? "你没有选择单位呢" : "选择的单位太多了!!!");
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
                case "测试修改器运行是否正常":
                    int i = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x683CE4, typeof(int));
                    if (MainViewModel.Info.GameIsRun)
                    {
                        if (i == 0)
                        {
                            MessageBox.Show("读取内存失败,试试联系作者吧~");
                        }
                        else
                        {
                            MessageBox.Show("读取内存成功,你可以开心的玩啦~");
                        }
                    }
                    else
                    {
                        MessageBox.Show("游戏还没有开哦(或者没有检测到游戏)");
                    }

                    break;
                case "其他1":

//                    #region DEBUG
//
//                    //复制一个单位,测试
//                    UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));
//                    byte[] bytes = MemoryControlHelp.ReadBytes(UnitBase, 0x6EC);
//                    var newUnitBase = MemoryControlHelp.AllocAndWriteMemory(bytes);
//                    int UnitsLength = (int) MemoryControlHelp.ReadValue(0x00A8EC88, typeof(int));
//                    int UnitsGroup = (int) MemoryControlHelp.ReadValue(0x00A8EC7C, typeof(int));
//
//                    MemoryControlHelp.WriteValue(UnitsGroup + UnitsLength * 4, newUnitBase);
//                    MemoryControlHelp.WriteValue(0x00A8EC88, UnitsLength + 1);
//
//                    #endregion

                    break;
                default:
                    MessageBox.Show("暂时还没有此功能,可能是作者忘记了,可以提醒一下哦");
                    break;
            }
        }

        private List<byte> 单位字节剪贴板 = new List<byte>();

        public void Button_OnClickEx(params string[] args)
        {
            int playerListBaseAddr;
            int playerbaseAddr;
            Asm asm;
            int UnitCount;
            int UnitBase;
            int UnitAddr;
            switch (args[0])
            {
                case "消除黑幕":
                    // playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                    playerbaseAddr = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                    asm = new Asm();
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

                    Global.DisplayMessage("黑幕已经清除");
                    return;
                case "激活超武":
                    // playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                    playerbaseAddr = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                    int SuperWeaponListAddr = (int) MemoryControlHelp.ReadValue(playerbaseAddr + 0x258, typeof(int));
                    int superWeaponNum = int.Parse(MainViewModel.Info.SuperWeaponNum);
                    int CurrentSuperWeaponAddr = (int) MemoryControlHelp.ReadValue(SuperWeaponListAddr + superWeaponNum * 4, typeof(int));

                    //修改6C冷却
                    MemoryControlHelp.WriteValue(CurrentSuperWeaponAddr + 0x6C, 0x01000100);

                    //修改鼠标指针
                    MemoryControlHelp.WriteValue(0x00400000 + 0x4809A0, superWeaponNum);
                    break;
                case "切换控制":
                    var id = MainViewModel.Info.CurrentPlayer.ID;
                    playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                    playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + id * 4, typeof(int)); //当前选择框所选的玩家

                    var currentPlayer = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int)); //游戏中当前玩家

                    if (currentPlayer != playerbaseAddr)
                    {
                        MemoryControlHelp.WriteValue(playerbaseAddr + 0x1EC, (byte) 1);
                        MemoryControlHelp.WriteValue(0x00A83D4C, playerbaseAddr);
                    }

                    break;
                case "召唤":
                    var unitGroupAddr = 0;
                    int unitAddr;
                    switch (CB_单位类型.SelectedIndex)
                    {
                        case 0:
                            unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x683C6C, typeof(int));
                            break;
                        case 1:
                            unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68E34C, typeof(int));
                            break;
                        case 2:
                            unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x683CE4, typeof(int));
                            break;
                        case 3:
                            unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68B21C, typeof(int));
                            break;
                    }

                    unitAddr = (int) MemoryControlHelp.ReadValue(unitGroupAddr + Convert.ToInt32(TB_单位代码.Text) * 4,
                        typeof(int));

                    if (MainViewModel.Info.CheckAres)
                    {
                        int TrajectoryHelper_GetObstacle = MainViewModel.Info.TrajectoryHelper_GetObstacle;

                        if (TrajectoryHelper_GetObstacle != 0)
                        {
                            int mov_edi;
                            int mov_esi;
                            if (MainViewModel.Info.IsRN)
                            {
                                mov_edi = TrajectoryHelper_GetObstacle + 0x7488;
                                mov_esi = TrajectoryHelper_GetObstacle + 0x748E;
                            }
                            else
                            {
                                mov_edi = TrajectoryHelper_GetObstacle + 0x72A7;
                                mov_esi = TrajectoryHelper_GetObstacle + 0x72AD;
                            }

                            List<byte> unit_bytes = new List<byte>();

                            for (int i = 0; i < MainViewModel.Info.召唤数量; i++)
                            {
                                unit_bytes.AddRange(BitConverter.GetBytes(unitAddr));
                            }

                            var 开始地址 = MemoryControlHelp.AllocAndWriteMemory(unit_bytes.ToArray()); //注入单位列表

                            MemoryControlHelp.WriteValue(mov_edi, (byte) 0xBF);
                            MemoryControlHelp.WriteValue(mov_edi + 1, 开始地址 + unit_bytes.Count); //esi+单位数*4||esi+单位数组字节长度
                            MemoryControlHelp.WriteValue(mov_edi + 5, (byte) 0x90);
                            MemoryControlHelp.WriteValue(mov_esi, (byte) 0xBE);
                            MemoryControlHelp.WriteValue(mov_esi + 1, 开始地址); //开始地址
                            MemoryControlHelp.WriteValue(mov_esi + 5, (byte) 0x90);

                            // playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                            playerbaseAddr = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                            调用召唤超武(playerbaseAddr, 开始地址);
                        }
                        else
                        {
                            Global.DisplayMessage("召唤失败,没有找到Ares函数的地址");
                        }
                    }

                    break;
                case "复制":
                    单位字节剪贴板.Clear();
                    UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
                    UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

                    for (int i = 0; i < UnitCount; i++)
                    {
                        UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                        int UnitClassAddr = 0;

                        switch (YuriCheatHelp.CheckUnitType(UnitAddr))
                        {
                            case 0: //建筑
                                UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x520, typeof(int));
                                break;
                            case 1: //步兵
                                UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C0, typeof(int));
                                break;
                            case 2: //载具
                                UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                break;
                            case 3: //飞机
                                UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                break;
                        }

                        if (UnitClassAddr != 0)
                        {
                            单位字节剪贴板.AddRange(BitConverter.GetBytes(UnitClassAddr));
                        }
                    }

                    break;
                case "粘贴":

                    if (MainViewModel.Info.CheckAres)
                    {
                        int TrajectoryHelper_GetObstacle = MainViewModel.Info.TrajectoryHelper_GetObstacle;

                        if (TrajectoryHelper_GetObstacle != 0)
                        {
                            int mov_edi;
                            int mov_esi;
                            if (MainViewModel.Info.IsRN)
                            {
                                mov_edi = TrajectoryHelper_GetObstacle + 0x7488;
                                mov_esi = TrajectoryHelper_GetObstacle + 0x748E;
                            }
                            else
                            {
                                mov_edi = TrajectoryHelper_GetObstacle + 0x72A7;
                                mov_esi = TrajectoryHelper_GetObstacle + 0x72AD;
                            }

                            var 开始地址 = MemoryControlHelp.AllocAndWriteMemory(单位字节剪贴板.ToArray()); //注入单位列表

                            MemoryControlHelp.WriteValue(mov_edi, (byte) 0xBF);
                            MemoryControlHelp.WriteValue(mov_edi + 1, 开始地址 + 单位字节剪贴板.Count); //esi+单位数*4||esi+单位数组字节长度
                            MemoryControlHelp.WriteValue(mov_edi + 5, (byte) 0x90);
                            MemoryControlHelp.WriteValue(mov_esi, (byte) 0xBE);
                            MemoryControlHelp.WriteValue(mov_esi + 1, 开始地址); //开始地址
                            MemoryControlHelp.WriteValue(mov_esi + 5, (byte) 0x90);

                            // playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                            playerbaseAddr = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                            调用召唤超武(playerbaseAddr, 开始地址);
                        }
                        else
                        {
                            Global.DisplayMessage("召唤失败,没有找到Ares函数的地址");
                        }
                    }

                    break;
                case "修改":
                    UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
                    UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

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
                        case "占为己有":
                            int PlayerAddr;
                            PlayerAddr = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                            for (int i = 0; i < UnitCount; i++)
                            {
                                UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                /*
                                 mov edi,0x0CBEDA90
                                mov eax,0x0EA93008
                                mov edx,[edi]
                                push 0x1
                                push eax
                                mov ecx,edi
                                call [edx+0x3D4]
                                 */
                                int edx = (int) MemoryControlHelp.ReadValue(UnitAddr, typeof(int));
                                asm = new Asm();
                                asm.Pushad();
                                asm.Mov_EBX(0x1);
                                asm.Push_EBX();
                                asm.Mov_EBX(PlayerAddr);
                                asm.Push_EBX();
                                asm.Mov_ECX(UnitAddr);
                                asm.Mov_EBX((int) MemoryControlHelp.ReadValue(edx + 0x3D4, typeof(int)));
                                asm.Call_EBX();
                                asm.Popad();
                                asm.Ret();
                                asm.RunAsm(ProcessHelp.GetPidByProcessName(Global.SettingWindow.General.GameName));

                                Global.DisplayMessage("占为己有,成了!");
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

                                int UnitClassAddr = 0;
                                int UnitMaxHP;
                                switch (YuriCheatHelp.CheckUnitType(UnitAddr))
                                {
                                    case 0: //建筑
                                        if (CBBuilding.SelectedIndex != -1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x520, ((BuildingModel) CBBuilding.SelectedItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x520, typeof(int));
                                        }

                                        break;
                                    case 1: //步兵
                                        if (CBInfantry.SelectedIndex != -1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x6C0, ((InfantryModel) CBInfantry.SelectedItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C0, typeof(int));
                                        }

                                        break;
                                    case 2: //载具
                                        if (CBVehicle.SelectedIndex != -1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x6C4, ((VehicleModel) CBVehicle.SelectedItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                        }

                                        break;
                                    case 3: //飞机
                                        if (CBAircraft.SelectedIndex != -1)
                                        {
                                            MemoryControlHelp.WriteValue(UnitAddr + 0x6C4, ((AircraftModel) CBAircraft.SelectedItem).Address);
                                            UnitClassAddr = (int) MemoryControlHelp.ReadValue(UnitAddr + 0x6C4, typeof(int));
                                        }

                                        break;
                                }

                                UnitMaxHP = (int) MemoryControlHelp.ReadValue(UnitClassAddr + 0xA0, typeof(int));
                                MemoryControlHelp.WriteValue(UnitAddr + 0x6C, UnitMaxHP <= 0 ? 1 : UnitMaxHP);
                            }

                            break;
                    }

                    break;
                default:
                    MessageBox.Show("暂时还没有此功能,可能是作者忘记了,可以提醒一下哦");
                    return;
            }
        }

        private byte[] RN7488 = {0x8B, 0xB7, 0xA4, 0x04, 0x00, 0x00, 0x8B, 0xBF, 0xA8, 0x04, 0x00, 0x00};
        private byte[] Ares72A7 = {0x8B, 0xBB, 0x50, 0x04, 0x00, 0x00, 0x8B, 0xB3, 0x4C, 0x04, 0x00, 0x00};
        private List<Thread> _threads = new List<Thread>();

        private void 调用召唤超武(int playerbaseAddr, int unitGroupAddr)
        {
            int _SuperWeaponListAddr = (int) MemoryControlHelp.ReadValue(playerbaseAddr + 0x258, typeof(int));
            int _superWeaponNum;
            if (MainViewModel.Info.IsMO3)
                _superWeaponNum = 61;
            else if (MainViewModel.Info.IsRN)
                _superWeaponNum = 51;
            else
                goto 超武调用失败;

            int _CurrentSuperWeaponAddr = (int) MemoryControlHelp.ReadValue(_SuperWeaponListAddr + _superWeaponNum * 4, typeof(int));

            //修改6C冷却
            MemoryControlHelp.WriteValue(_CurrentSuperWeaponAddr + 0x6C, 0x01000100);
            //修改鼠标指针
            MemoryControlHelp.WriteValue(0x00400000 + 0x4809A0, _superWeaponNum);
            goto 超武调用成功;
            超武调用失败:
            Global.DisplayMessage("调用召唤超武失败,请自行调用");
            return;
            超武调用成功:
            Global.DisplayMessage("调用召唤超武成功");

            Thread thread = null;
            thread = new Thread(() =>
            {
                _threads.Add(thread);
                var CurrentSuperWeaponAddr = _CurrentSuperWeaponAddr;
                var UnitGroupAddr = unitGroupAddr;
                while (true)
                {
                    Thread.Sleep(5000);
                    if ((int) MemoryControlHelp.ReadValue(CurrentSuperWeaponAddr + 0x6C, typeof(int)) != 0x01000100)
                    {
                        MemoryControlHelp.FreeAddr(UnitGroupAddr);

                        if (_threads.Count == 1)
                        {
                            //还原代码
                            int TrajectoryHelper_GetObstacle = MainViewModel.Info.TrajectoryHelper_GetObstacle;
                            int addr;
                            if (MainViewModel.Info.IsRN)
                            {
                                addr = TrajectoryHelper_GetObstacle + 0x7488;
                                MemoryControlHelp.WriteBytes(addr, RN7488);
                            }
                            else
                            {
                                addr = TrajectoryHelper_GetObstacle + 0x72A7;
                                MemoryControlHelp.WriteBytes(addr, Ares72A7);
                            }
                        }

                        _threads.Remove(thread);
                        thread.Abort();
                    }
                }
            });
            thread.Start();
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

            if (cb.SelectedItem != null)
            {
                Global.OptionConfig.Write("CheatClass", key, ((UnitBaseModel) cb.SelectedItem).Name);
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            Global.DisplayMessage("在里面只能输入超武的序号哦,例如:0,1,2,3,4,5(从0开始)");
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Process.Start("http://shang.qq.com/wpa/qunwpa?idkey=e15243636c1a5eb95096ce418dafb81d985d82ee6873960eb91fe0f94988f451");
        }

        public void 队列召唤(int i)
        {
            ++i;

            bool 找到节点 = false;
            string read = "j:0";
            StreamReader sr = new StreamReader("./队列召唤配置.ini", Encoding.Default);
            while (!sr.EndOfStream)
            {
                string str = sr.ReadLine(); //读取每行数据
                if (str == "[队列配置]")
                {
                    找到节点 = true;
                    continue;
                }

                if (找到节点)
                {
                    if (str.Contains($"队列{i}="))
                    {
                        string[] split = str.Split('=');
                        read = split[1].Split(';')[0];
                        break;
                    }
                }
            }
            sr.Close();

            string[] strings = read.Split(',');

            单位字节剪贴板.Clear();
            int UnitClassAddr;
            int unitGroupAddr = 0;

            foreach (string s in strings)
            {
                string[] ss = s.Split(':');
                if (!Global.isNumberic(ss[1]))
                {
                    MessageBox.Show("队列" + i + ":单位代码填写有误,如果检查不出来,推荐在群里寻求帮助,嘻嘻");
                    return;
                }

                switch (ss[0])
                {
                    case "j": //建筑
                        unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x683C6C, typeof(int));
                        break;
                    case "b": //步兵
                        unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68E34C, typeof(int));
                        break;
                    case "z": //载具
                        unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x683CE4, typeof(int));
                        break;
                    case "f": //飞机
                        unitGroupAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68B21C, typeof(int));
                        break;
                }

                UnitClassAddr = (int) MemoryControlHelp.ReadValue(unitGroupAddr + Convert.ToInt32(ss[1]) * 4, typeof(int));


                if (UnitClassAddr != 0)
                {
                    单位字节剪贴板.AddRange(BitConverter.GetBytes(UnitClassAddr));
                }
            }

            Button_OnClickEx("粘贴");
        }
    }
}