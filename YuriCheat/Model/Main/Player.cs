using System.ComponentModel;
using System.Runtime.CompilerServices;
using YuriCheat.Annotations;
using YuriCheat.Lib.CheatHelp;

namespace YuriCheat.Model.Main
{
    public class Player:INotifyPropertyChanged
    {
        private const int BuidingNum = 60;
        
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
                MemoryControlHelp.WriteValue(Addr, (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"飞机建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x537C;
                MemoryControlHelp.WriteValue(Addr, (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"步兵建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5380;
                MemoryControlHelp.WriteValue(Addr, (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"战车建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5384;
                MemoryControlHelp.WriteValue(Addr, (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
//                Console.WriteLine($@"建筑建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5388;
                MemoryControlHelp.WriteValue(Addr, (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? BuidingNum : -BuidingNum));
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

                byte current = (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte));
                MemoryControlHelp.WriteValue(Addr, current == 1 ? 0 : 1);
                MemoryControlHelp.WriteValue(Addr + 1, current == 1 ? 1 : 0);
                MemoryControlHelp.WriteValue(Addr + 2, current == 1 ? 1 : 0);
                MemoryControlHelp.WriteValue(Addr + 3, current == 1 ? 1 : 0);
                
                
                Global.DisplayMessage($"{Name}:AI帮玩-已切换");
                OnPropertyChanged("AI帮玩");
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