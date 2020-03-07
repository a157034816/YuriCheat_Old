using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using YuriCheat.Annotations;
using YuriCheat.Lib.CheatHelp;
using YuriCheat.Lib.CheatHelp.HotKeyHelp;
using YuriCheat.Model.Setting;
using YuriCheat.Model.UnitEdit;
using YuriCheat.ViewModel.Main;

namespace YuriCheat.Model.Main
{
    public sealed class WindowInfo : INotifyPropertyChanged
    {
        public int Pid;
        private bool _gameIsRun;

        public bool GameIsRun
        {
            get { return _gameIsRun; }
            set
            {
                _gameIsRun = value;
                if (value == false)
                {
                    CombatIsRun = false;
                    CheckAres = false;
                    IsMO3 = false;
                    IsRN = false;
                    金钱不减 = false;
                    没有负载 = false;
                    随处建造 = false;
                    科技全开 = false;
                    心灵探测 = false;
                    瞬间建造 = false;
                    消除超时空 = false;
                    自动修理建筑 = false;
                    远程装载 = false;
                }

                OnPropertyChanged("GameIsRun");
                OnPropertyChanged("GameIsRunValue");
            }
        }

        private bool _CheckAres;

        public bool CheckAres
        {
            get { return _CheckAres; }
            set
            {
                _CheckAres = value;
                OnPropertyChanged("CheckAres");
                OnPropertyChanged("CheckAresValue");
            }
        }

        private int _AresAddr;

        public int AresAddr
        {
            get { return _AresAddr; }
            set
            {
                _AresAddr = value;
                OnPropertyChanged("AresAddr");
            }
        }

        public int TrajectoryHelper_GetObstacle = 0;

        private bool _combatIsRun = false;

        public bool CombatIsRun
        {
            get { return _combatIsRun; }
            set
            {
                _combatIsRun = value;
                AllIsEnable = value;
                if (value == false)
                {
                    //找不到对局了
                    MemoryControlHelp.FreeAll();
                }
                else
                {
                    Global.UnitClassEditWindow.UnitEdit.Building.GetUnits();
                    Global.UnitClassEditWindow.UnitEdit.Infantry.GetUnits();
                    Global.UnitClassEditWindow.UnitEdit.Vehicle.GetUnits();
                    Global.UnitClassEditWindow.UnitEdit.Aircraft.GetUnits();
//                    Global.UnitClassEditWindow.UnitEditViewModel.Warhead.GetUnits();

                    try
                    {
                        Global.MainWindow.Dispatcher?.Invoke(() =>
                        {
                            Global.MainWindow.CBPlayerList.SelectedIndex = 1;
                            Global.MainWindow.CBPlayerList.SelectedIndex = 0;
                            //初始化赋值单位选择框
                            string Building = Global.OptionConfig.Read("CheatClass", "Building");
                            if (Building != "")
                                Global.MainWindow.CBBuilding.SelectedItem = Global.UnitClassEditWindow.UnitEdit.Building.UnitSysList.Find(x => x.Name == Building);
                            string Infantry = Global.OptionConfig.Read("CheatClass", "Infantry");
                            if (Infantry != "")
                                Global.MainWindow.CBInfantry.SelectedItem = Global.UnitClassEditWindow.UnitEdit.Infantry.UnitSysList.Find(x => x.Name == Infantry);
                            string Vehicle = Global.OptionConfig.Read("CheatClass", "Vehicle");
                            if (Vehicle != "")
                                Global.MainWindow.CBVehicle.SelectedItem = Global.UnitClassEditWindow.UnitEdit.Vehicle.UnitSysList.Find(x => x.Name == Vehicle);
                            string Aircraft = Global.OptionConfig.Read("CheatClass", "Aircraft");
                            if (Aircraft != "")
                                Global.MainWindow.CBAircraft.SelectedItem = Global.UnitClassEditWindow.UnitEdit.Aircraft.UnitSysList.Find(x => x.Name == Aircraft);
                        });
                    }
                    catch (Exception e)
                    {
                        MessageBox.Show(e.Message);
                    }
                }

                OnPropertyChanged("AllIsEnable");
                OnPropertyChanged("CombatIsRunValue");
            }
        }

        private bool _IsMO3;

        public bool IsMO3
        {
            get { return _IsMO3; }
            set
            {
                _IsMO3 = value;
                OnPropertyChanged("IsMO3");
            }
        }

        private bool _IsRN;

        public bool IsRN
        {
            get { return _IsRN; }
            set
            {
                _IsRN = value;
                OnPropertyChanged("IsRN");
            }
        }

        private int _召唤数量 = 1;

        public int 召唤数量
        {
            get { return _召唤数量; }
            set
            {
                if (value > 0 && value < 100)
                {
                    _召唤数量 = value;
                }

                OnPropertyChanged("召唤数量");
            }
        }

        public byte GameIsRunValue
        {
            get { return (byte) (GameIsRun ? 100 : 0); }
            set { }
        }

        public byte CombatIsRunValue
        {
            get { return (byte) (CombatIsRun ? 100 : 0); }
            set { }
        }

        public byte CheckAresValue
        {
            get { return (byte) (CheckAres ? 100 : 0); }
            set { }
        }

        private bool _allIsEnable;

        public bool AllIsEnable
        {
            get => _allIsEnable;
            set { _allIsEnable = value; }
        }

        private Player _currentPlayer;

        public Player CurrentPlayer
        {
            get => _currentPlayer;
            set
            {
                _currentPlayer = value;
                OnPropertyChanged("CurrentPlayer");
            }
        }

        public List<Player> PlayerList { get; }

        private bool _金钱不减;

        private static byte[] 金钱不减缓存表 = {0x89, 0x83, 0x0C, 0x03, 0x00, 0x00};

        public bool 金钱不减
        {
            get { return _金钱不减; }
            set
            {
                _金钱不减 = value;

                const long addr = 0x004F98BF;
                if (value)
                {
                    for (var i = 0; i < 6; i++)
                    {
                        MemoryControlHelp.WriteValue(addr + i, (byte) 0x90);
                    }

                    Global.DisplayMessage("金钱不减-已开启");
                }
                else
                {
                    for (int i = 0; i < 6; i++)
                    {
                        MemoryControlHelp.WriteValue(addr + i, 金钱不减缓存表[i]);
                    }

                    Global.DisplayMessage("金钱不减-已关闭");
                }

                OnPropertyChanged("金钱不减");
            }
        }

        private bool _没有负载;

        private static byte[] 负载缓存表原本 = {0x89, 0x96, 0xA8, 0x53, 0x00, 0x00};
        private static byte[] 负载缓存表生效 = {0x90, 0x90, 0x90, 0x90, 0x90, 0x90};

        public bool 没有负载
        {
            get { return _没有负载; }
            set
            {
                _没有负载 = value;

                const long addr = 0x00508D18;
                if (value)
                {
                    MemoryControlHelp.WriteBytes(addr, 负载缓存表生效);
                    Global.DisplayMessage("没有负载-已开启");
                }
                else
                {
                    MemoryControlHelp.WriteBytes(addr, 负载缓存表原本);
                    Global.DisplayMessage("没有负载-已关闭");
                }

                OnPropertyChanged("没有负载");
            }
        }

        private bool _随处建造;

        private static byte[] 建造拦截缓存表1 = {0x0F, 0x84, 0xC4, 0x01, 0x00, 0x00};
        private static byte[] 建造拦截缓存表2 = {0x0F, 0x84, 0xB6, 0x01, 0x00, 0x00};

        public bool 随处建造
        {
            get { return _随处建造; }
            set
            {
                _随处建造 = value;

                const long addr1 = 0x00400000 + 0xABAAC;
                const long addr2 = 0x00400000 + 0xABABA;

                if (value)
                {
                    byte[] nop = new byte[6];
                    for (var i = 0; i < 6; i++)
                    {
                        nop[i] = 0x90;
                    }

                    MemoryControlHelp.WriteBytes(addr1, nop);
                    MemoryControlHelp.WriteBytes(addr2, nop);

                    Global.DisplayMessage("随处建造(伪)-已开启");
                }
                else
                {
                    MemoryControlHelp.WriteBytes(addr1, 建造拦截缓存表1);
                    MemoryControlHelp.WriteBytes(addr2, 建造拦截缓存表2);

                    Global.DisplayMessage("随处建造(伪)-已关闭");
                }

                OnPropertyChanged("随处建造");
            }
        }

        private bool _科技全开;

        //用于避免删除无用的选项
        private byte[] 科技全开_开_建筑 =
        {
            0x8B, 0x0C, 0xB0, 0x8B, 0x81, 0x34, 0x06, 0x00, 0x00, 0x83, 0xF8, 0xFF, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,
            0x90, 0x90, 0x90
        };

        private byte[] 科技全开_开_载具 =
            {0x8B, 0x04, 0xB2, 0x8B, 0x80, 0x34, 0x06, 0x00, 0x00, 0x83, 0xF8, 0xFF, 0x90, 0x90, 0x90};

        private byte[] 科技全开_开_步兵 =
        {
            0x8B, 0x14, 0xB1, 0x8B, 0x82, 0x34, 0x06, 0x00, 0x00, 0x83, 0xF8, 0xFF, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,
            0x90, 0x90, 0x90
        };

        private byte[] 科技全开_开_飞机 =
        {
            0x8B, 0x0C, 0xB0, 0x8B, 0x81, 0x34, 0x06, 0x00, 0x00, 0x83, 0xF8, 0xFF, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90,
            0x90, 0x90, 0x90
        };

        private byte[] 科技全开_关_建筑 =
        {
            0x6A, 0x01, 0x6A, 0x00, 0x8B, 0x0C, 0xB0, 0x51, 0x8B, 0x0D, 0x4C, 0x3D, 0xA8, 0x00, 0xE8, 0x13, 0x21, 0x0B,
            0x00, 0x85, 0xC0
        };

        private byte[] 科技全开_关_载具 =
            {0x6A, 0x01, 0x6A, 0x00, 0x8B, 0x04, 0xB2, 0x50, 0xE8, 0xCE, 0x20, 0x0B, 0x00, 0x85, 0xC0};

        private byte[] 科技全开_关_步兵 =
        {
            0x6A, 0x01, 0x6A, 0x00, 0x8B, 0x14, 0xB1, 0x8B, 0x0D, 0x4C, 0x3D, 0xA8, 0x00, 0x52, 0xE8, 0x8D, 0x20, 0x0B,
            0x00, 0x85, 0xC0, 0x74, 0x0D, 0x56, 0x6A
        };

        private byte[] 科技全开_关_飞机 =
        {
            0x6A, 0x01, 0x6A, 0x00, 0x8B, 0x0C, 0xB0, 0x51, 0x8B, 0x0D, 0x4C, 0x3D, 0xA8, 0x00, 0xE8, 0x4D, 0x20, 0x0B,
            0x00, 0x85, 0xC0, 0x74, 0x0D, 0x56, 0x6A
        };

        //用于避免删除无用的选项
        private byte[] 科技全开_开 = {0xE9, 0xDB, 0x02, 0x00, 0x00, 0x90};
        private byte[] 科技全开_关 = {0x0F, 0x85, 0xDA, 0x02, 0x00, 0x00};


        public bool 科技全开
        {
            get { return _科技全开; }
            set
            {
                _科技全开 = value;
                if (value)
                {
                    MemoryControlHelp.WriteBytes(0x0044574A, 科技全开_开_建筑);
                    MemoryControlHelp.WriteBytes(0x00445795, 科技全开_开_载具);
                    MemoryControlHelp.WriteBytes(0x004457D0, 科技全开_开_步兵);
                    MemoryControlHelp.WriteBytes(0x00445810, 科技全开_开_飞机);

                    MemoryControlHelp.WriteBytes(0x006AA788, 科技全开_开);

                    Global.DisplayMessage("科技全开-已开启");
                }
                else
                {
                    MemoryControlHelp.WriteBytes(0x0044574A, 科技全开_关_建筑);
                    MemoryControlHelp.WriteBytes(0x00445795, 科技全开_关_载具);
                    MemoryControlHelp.WriteBytes(0x004457D0, 科技全开_关_步兵);
                    MemoryControlHelp.WriteBytes(0x00445810, 科技全开_关_飞机);

                    MemoryControlHelp.WriteBytes(0x006AA788, 科技全开_关);
                    Global.DisplayMessage("科技全开-已关闭");
                }

                OnPropertyChanged("科技全开");
            }
        }

        private bool _心灵探测;

        private byte[] 心灵探测_开 = {0xC7, 0x80, 0x0C, 0x17, 0x00, 0x00, 0xFF, 0xFF, 0x7F, 0x00};
        private byte[] 心灵探测_关 = {0x8B, 0x88, 0x0C, 0x17, 0x00, 0x00, 0x85, 0xC9, 0x7E, 0x47};

        public bool 心灵探测
        {
            get { return _心灵探测; }
            set
            {
                _心灵探测 = value;
                if (value)
                {
                    MemoryControlHelp.WriteBytes(0x004414A0, 心灵探测_开);
                    Global.DisplayMessage("心灵探测-已开启");
                }
                else
                {
                    MemoryControlHelp.WriteBytes(0x004414A0, 心灵探测_关);
                    Global.DisplayMessage("心灵探测-已关闭");
                }

                OnPropertyChanged("心灵探测");
            }
        }

        private bool _消除超时空;

        public bool 消除超时空
        {
            get { return _消除超时空; }
            set
            {
                _消除超时空 = value;
                if (value)
                {
                    Global.DisplayMessage("消除超时空-已开启");
                }
                else
                {
                    Global.DisplayMessage("消除超时空-已关闭");
                }
                OnPropertyChanged("消除超时空");
            }
        }

        private bool _瞬间建造;

        public bool 瞬间建造
        {
            get { return _瞬间建造; }
            set
            {
                _瞬间建造 = value;
                if (value)
                {
                    Global.DisplayMessage("瞬间建造-已开启");
                }
                else
                {
                    Global.DisplayMessage("瞬间建造-已关闭");
                }

                OnPropertyChanged("瞬间建造");
            }
        }

        private bool _远程装载;

        public bool 远程装载
        {
            get { return _远程装载; }
            set
            {
                _远程装载 = value;
                if (value)
                {
                    Global.DisplayMessage("瞬间建造-已开启");
                }
                else
                {
                    Global.DisplayMessage("瞬间建造-已关闭");
                }

                OnPropertyChanged("远程装载");
            }
        }

        private string _superWeaponNum = "0";

        public string SuperWeaponNum
        {
            get { return _superWeaponNum; }
            set
            {
                try
                {
                    int result = int.Parse(value);
                    _superWeaponNum = value;
                }
                catch
                {
                }

                OnPropertyChanged("SuperWeaponNum");
            }
        }


        private bool _自动修理建筑;

        public bool 自动修理建筑
        {
            get { return _自动修理建筑; }
            set
            {
                _自动修理建筑 = value;
                OnPropertyChanged("自动修理建筑");
            }
        }

        public WindowInfo()
        {
            PlayerList = new List<Player>();
            for (var i = 0; i < 8; i++)
            {
                PlayerList.Add(new Player(i));
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}