using System;
using System.Windows;
using YuriCheat;
using YuriCheat.CheatHelp;

namespace YuriCheat.Misc
{
    public class Player
    {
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
                return (byte) MemoryControlHelp.ReadValue(num, typeof(byte)) >= 30;
            }
            set
            {
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr;

                Addr = playerbaseAddr + 0x5378;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? 30 : -30));
                Console.WriteLine($@"飞机建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x537C;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? 30 : -30));
                Console.WriteLine($@"步兵建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5380;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? 30 : -30));
                Console.WriteLine($@"战车建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5384;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? 30 : -30));
                Console.WriteLine($@"建筑建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");

                Addr = playerbaseAddr + 0x5388;
                MemoryControlHelp.WriteValue(Addr,
                    (byte) MemoryControlHelp.ReadValue(Addr, typeof(byte)) + (value ? 30 : -30));
                Console.WriteLine($@"船只建造速度地址:{Addr},速度{MemoryControlHelp.ReadValue(Addr, typeof(byte))}");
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
            }
        }

        public int 金钱数量
        {
            set { 
                int playerListBaseAddr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68022C, typeof(int));
                int playerbaseAddr = (int) MemoryControlHelp.ReadValue(playerListBaseAddr + _id * 4, typeof(int));
                int Addr = playerbaseAddr + 0x30C;
                
                MemoryControlHelp.WriteValue(Addr, value);}
        }

        public Player(int id)
        {
            ID = id;
        }
    }
}