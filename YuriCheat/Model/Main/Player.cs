using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.Lib.CheatHelp;

namespace YuriCheat.Model.Main
{
    public class Player : INotifyPropertyChanged
    {
        private const int BuidingNum = 15;

        private int _id;

        public int ID
        {
            get => _id;
            set
            {
                _id = value;
                Name = "玩家" + (value + 1);
            }
        }

        public string Name { get; set; }

        public bool 快速建造
        {
            get
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                long num = playerbaseAddr + 0x5388;
                return (byte) MemoryControlHelp.ReadValue(num, typeof(byte)) >= BuidingNum;
            }
            set
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr;

                Addr = playerbaseAddr + 0x5378;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"飞机建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x537C;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"步兵建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5380;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"载具建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5384;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"建筑建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5388;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"船只建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                if (value)
                {
                    Global.DisplayMessage($"{Name}:快速建造-已开启");
                }
                else
                {
                    Global.DisplayMessage($"{Name}:快速建造-已关闭");
                }

                OnPropertyChanged("快速建造");
            }
        }

        public bool AI帮玩
        {
            get
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr = playerbaseAddr + 0x1EC;

                return (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) == 0;
            }
            set
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr = playerbaseAddr + 0x1EC;

                bool b = (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) == 0;
                MemoryControlHelp.WriteValue(Addr, (byte) (!b ? 0 : 1));

                MemoryControlHelp.WriteValue(playerbaseAddr + 0x1F0, 0x01010001);


                Global.DisplayMessage($"{Name}:AI帮玩-已切换");
                OnPropertyChanged("AI帮玩");
            }
        }

        public bool 渗透状态
        {
            get
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr = playerbaseAddr + 0x2BC;

                return (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) == 1;
            }
            set
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr = playerbaseAddr + 0x2BC;

                byte v = (byte) (渗透状态 ? 0 : 1);
                for (int i = 0; i < 5; i++)
                {
                    MemoryControlHelp.WriteValue(Addr + i, v); 
                }


                Global.DisplayMessage($"{Name}:此玩家的间谍成功渗透其他国家(出厂一星,并且骇入多方科技)");
                OnPropertyChanged("渗透状态");
            }
        }

        public Player(int id)
        {
            ID = id;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}