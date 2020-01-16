using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.CheatHelp;
using YuriCheat.Misc;
using YuriCheat.ViewModel.Main;

namespace YuriCheat.Model.Main
{
    public sealed class WindowInfo : INotifyPropertyChanged
    {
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
                }

                OnPropertyChanged("GameIsRunValue");
            }
        }

        private bool _combatIsRun;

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
                    MemoryControlHelp.FreeAddr();
                }

                OnPropertyChanged("AllIsEnable");
                OnPropertyChanged("CombatIsRunValue");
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
                }
                else
                {
                    for (int i = 0; i < 6; i++)
                    {
                        MemoryControlHelp.WriteValue(addr + i, 金钱不减缓存表[i]);
                    }
                }

                OnPropertyChanged("金钱不减");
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
                        MemoryControlHelp.WriteValue(addr1 + i, 建造拦截缓存表1[i]);
                    }

                    for (var i = 0; i < 6; i++)
                    {
                        MemoryControlHelp.WriteValue(addr2 + i, 建造拦截缓存表2[2]);
                    }
                }

                OnPropertyChanged("随处建造");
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