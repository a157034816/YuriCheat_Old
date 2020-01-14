using System;
using System.Collections.Generic;
using System.Threading;
using YuriCheat.CheatHelp;

namespace YuriCheat.Misc
{
    public class UnitsCheat
    {
        public const string ToolTip_Check = "这个勾选项代表着你下次点击修改按钮的时候,会不会对这一项生效";
        public const string ToolTip_Lock = "数值锁定";
        public int g_Heigth { get; set; }

        public bool LevelLock { get; set; }
        public int Level { get; set; }
        public bool LevelCheck { get; set; }

        public bool AttackLock { get; set; }
        public long Attack { get; set; }
        public bool AttackCheck { get; set; }

        public bool ArmorLock { get; set; }
        public long Armor { get; set; }
        public bool ArmorCheck { get; set; }

        public bool SpeedLock { get; set; }
        public long Speed { get; set; }
        public bool SpeedCheck { get; set; }

        public delegate void UnitCheatDelegate(int unitAddr);

        public readonly List<UnitCheatDelegate> _delegates = new List<UnitCheatDelegate>();

        /// <summary>
        /// 等级修改函数
        /// </summary>
        private UnitCheatDelegate _levelUnitCheat;

        private UnitCheatDelegate _attackUnitCheat;
        private UnitCheatDelegate _armorUnitCheat;
        private UnitCheatDelegate _speedUnitCheat;

        private Thread _thread;

        public UnitsCheat()
        {
            _thread = new Thread(new ThreadStart(delegate
            {
                while (true)
                {
                    int UnitCount = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECC8, typeof(int));
                    int UnitBase = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x68ECBC, typeof(int));

                    int UnitAddr;
                    for (int i = 0; i < UnitCount; i++)
                    {
                        UnitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                        if (LevelLock)_levelUnitCheat(UnitAddr);
                        if (AttackLock)_attackUnitCheat(UnitAddr);
                        if (ArmorLock)_armorUnitCheat(UnitAddr);
                        if (SpeedLock)_speedUnitCheat(UnitAddr);
                    }
                    Thread.Sleep(1000);
                }
            }));
            _thread.Start();

            #region Value

            g_Heigth = 20;
            //
            LevelLock = false;
            Level = 0;
            LevelCheck = false;
            //
            AttackLock = false;
            Attack = 1;
            AttackCheck = false;
            //
            ArmorLock = false;
            Armor = 1;
            ArmorCheck = false;
            //
            SpeedLock = false;
            Speed = 1;
            SpeedCheck = false;

            #endregion

            #region Func

            _levelUnitCheat = delegate(int unitAddr)
            {
                if (LevelCheck)
                {
                    switch (Level)
                    {
                        case 0:
                            MemoryControlHelp.WriteValue(unitAddr + 0x152, (short) 0);
                            break;
                        case 1:
                            MemoryControlHelp.WriteValue(unitAddr + 0x152, (short) 0x3F80);
                            break;
                        case 2:
                            MemoryControlHelp.WriteValue(unitAddr + 0x152, (short) 0x4000);
                            break;
                    }
                }
            };

            _attackUnitCheat = delegate(int unitAddr)
            {
                if (AttackCheck)
                {
                    MemoryControlHelp.WriteValue(unitAddr + 0x160, Convert.ToDouble(Attack));
                }
            };

            _armorUnitCheat = delegate(int unitAddr)
            {
                if (ArmorCheck)
                {
                    MemoryControlHelp.WriteValue(unitAddr + 0x158, Convert.ToDouble(Armor));
                }
            };

            _speedUnitCheat = delegate(int unitAddr)
            {
                if (SpeedCheck)
                {
                    MemoryControlHelp.WriteValue(unitAddr + 0x580, Convert.ToDouble(Speed));
                }
            };

            _delegates.Add(_levelUnitCheat);
            _delegates.Add(_attackUnitCheat);
            _delegates.Add(_armorUnitCheat);
            _delegates.Add(_speedUnitCheat);

            #endregion
        }

        public void Free()
        {
            _thread.Abort();
        }
    }
}