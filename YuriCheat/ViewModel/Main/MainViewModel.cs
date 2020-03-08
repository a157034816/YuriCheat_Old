// #define 进程排错

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows;
using YuriCheat.Lib.CheatHelp;
using YuriCheat.Model.Main;

namespace YuriCheat.ViewModel.Main
{
    public class MainViewModel
    {
        private Thread _checkGameProcessThread;

        public WindowInfo Info { get; }

        public MainViewModel()
        {
            Info = new WindowInfo();

            Init();
        }

        private void Init()
        {
            byte[] RN7488 = {0x8B, 0xB7, 0xA4, 0x04, 0x00, 0x00, 0x8B, 0xBF, 0xA8, 0x04, 0x00, 0x00};
            byte[] Ares72A7 = {0x8B, 0xBB, 0x50, 0x04, 0x00, 0x00, 0x8B, 0xB3, 0x4C, 0x04, 0x00, 0x00};
            int[] offsets = {0x53BC, 0x53CC, 0x53B0, 0x53B4, 0x53B8, 0x53AC};
            int 上次金钱 = 0;
            int 上次超武指针 = -1;
            _checkGameProcessThread = new Thread(new ThreadStart(delegate
            {
                while (true)
                {
                    Thread.Sleep(1000);
                    if (ProcessHelp.GetPidByProcessName(Global.SettingWindow.General.GameName) != 0)
                    {
                        //找到进程
                        //设置内存帮助类的目标进程
                        MemoryControlHelp.OpenProcess(Global.SettingWindow.General.GameName);
                        if (!Info.GameIsRun)
                        {
                            Info.GameIsRun = true;
                            Thread.Sleep(3000);
#if 进程排错
                            MessageBox.Show("1");
#endif
                            foreach (Process p in Process.GetProcessesByName(Global.SettingWindow.General.GameName))
                            {
                                Info.Pid = p.Id;
                                try
                                {
#if 进程排错
                                    MessageBox.Show("2");
#endif
                                    foreach (ProcessModule m in p.Modules)
                                    {
                                        if (m.FileName.ToLower().Contains("ares.dll") ||
                                            m.FileName.ToLower().Contains("revenge.ext"))
                                        {
                                            Info.CheckAres = true;
                                            Info.AresAddr = m.BaseAddress.ToInt32();

                                            if (m.FileName.ToLower().Contains("revenge.ext"))
                                            {
                                                Info.TrajectoryHelper_GetObstacle = MemoryControlHelp.FindMemoryOnlyOne(
                                                    new byte[]
                                                    {
                                                        0x55, 0x8B, 0xEC, 0x83, 0xE4, 0xF8, 0x83, 0xEC, 0x0C, 0x53, 0x8B,
                                                        0x5D, 0x08
                                                    },
                                                    Info.AresAddr + 0x050000, Info.AresAddr + 0x0FFFFF);
                                            }
                                            else
                                            {
                                                Info.TrajectoryHelper_GetObstacle = MemoryControlHelp.FindMemoryOnlyOne(
                                                    new byte[]
                                                    {
                                                        0x56, 0x8B, 0x74, 0x24, 0x08, 0x8B, 0x4E, 0x14, 0xFF, 0x71, 0x18
                                                    },
                                                    Info.AresAddr + 0x050000, Info.AresAddr + 0x0FFFFF);
                                            }
                                        }

                                        if (m.FileName.ToLower().Contains("gamemd.exe"))
                                        {
#if 进程排错
                                            MessageBox.Show("3");
#endif
                                            if (File.Exists($"{Path.GetDirectoryName(m.FileName)}\\MentalOmegaClient.exe"))
                                            {
                                                Info.IsMO3 = true;
                                            }
                                        }

                                        if (m.FileName.ToLower().Contains("gamern.exe"))
                                        {
                                            Info.IsRN = true;
                                        }
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine(e);
                                }
                            }
                        }

                        while (true)
                        {
                            Thread.Sleep(100);
                            //判断对局状态
                            int currentPlayer = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));

                            if (currentPlayer > 0)
                            {
#if 进程排错
                                MessageBox.Show("4");
#endif
                                if (!Info.CombatIsRun)
                                {
                                    Info.CombatIsRun = true;
                                }
                                else
                                {
                                    int 当前玩家地址;

                                    #region 召唤相关
                                    
                                    //判断是否是不同的超武指针
                                    int 当前超武指针 = (int) MemoryControlHelp.ReadValue(0x008809A0, typeof(int));
                                    if (上次超武指针>0 && 上次超武指针 != 当前超武指针)
                                    {
                                        //还原游戏系统的召唤列表
                                        //还原代码
                                        Thread.Sleep(5000);
                                        int TrajectoryHelper_GetObstacle = Info.TrajectoryHelper_GetObstacle;
                                        int addr;
                                        if (Info.IsRN)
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
                                    上次超武指针 = (int) MemoryControlHelp.ReadValue(0x008809A0, typeof(int));


                                    //判断是否用了3000以上的钱
                                    当前玩家地址 = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                                    int 当前金钱 = (int) MemoryControlHelp.ReadValue(当前玩家地址 + 0x30C, typeof(int));
                                    if (上次金钱 - 当前金钱 > 2000)
                                    {
                                        MemoryControlHelp.WriteValue(当前玩家地址 + 0x30C, 当前金钱 + 3000);
                                    }

                                    上次金钱 = 当前金钱;

                                    #endregion


                                    #region 对局中:解冻超时空,自动修理建筑

                                    if (Info.消除超时空 || Info.自动修理建筑)
                                    {
                                        int unitsLength = (int) MemoryControlHelp.ReadValue(0x00A8EC88, typeof(int));
                                        int unitsGroup = (int) MemoryControlHelp.ReadValue(0x00A8EC7C, typeof(int));
                                        for (int i = 0; i < unitsLength; i++)
                                        {
                                            var unitAddr = (int) MemoryControlHelp.ReadValue(unitsGroup + i * 4, typeof(int));
                                            var unitPlayer = (int) MemoryControlHelp.ReadValue(unitAddr + 0x21C, typeof(int));
                                            if (unitPlayer == currentPlayer)
                                            {
                                                if (Info.消除超时空)
                                                {
                                                    var value = (byte) MemoryControlHelp.ReadValue(unitAddr + 0x271, typeof(byte));
                                                    if (value == 1)
                                                    {
                                                        MemoryControlHelp.WriteValue(unitAddr + 0x271, (byte) 0);
                                                    }
                                                }

                                                if (Info.自动修理建筑)
                                                {
                                                    int BuildingAddr = (int) MemoryControlHelp.ReadValue(unitAddr + 0x520, typeof(int));
                                                    if (BuildingAddr != 0 && BuildingAddr != -1) //建筑
                                                    {
                                                        var MaxHP = (int) MemoryControlHelp.ReadValue(BuildingAddr + 0xA0, typeof(int));
                                                        int HP = (int) MemoryControlHelp.ReadValue(unitAddr + 0x6C, typeof(int));
                                                        if (HP < MaxHP)
                                                        {
                                                            MemoryControlHelp.WriteValue(unitAddr + 0x6E8, (byte) 1);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    #endregion

                                    if (Info.瞬间建造)
                                    {
                                        for (int i = 0; i < offsets.Length; i++)
                                        {
                                            var 当前建造单位信息 = (int) MemoryControlHelp.ReadValue(当前玩家地址 + offsets[i], typeof(int));
                                            if (当前建造单位信息 != 0)
                                            {
                                                var 当前建造进度 = (int) MemoryControlHelp.ReadValue(当前建造单位信息 + 0x24, typeof(int));
                                                if (当前建造进度 < 53)
                                                {
                                                    MemoryControlHelp.WriteValue(当前建造单位信息 + 0x24, 53);
                                                }
                                            }
                                        }
                                    }

                                    if (Info.远程装载)
                                    {
                                        int UnitCount = (int) MemoryControlHelp.ReadValue(0x00A8ECC8, typeof(int));
                                        int UnitBase = (int) MemoryControlHelp.ReadValue(0x00A8ECBC, typeof(int));
                                        
                                        int MouseUnitTargetAddr;

                                        for (int i = 0; i < UnitCount; i++)
                                        {
                                            int unitAddr = (int) MemoryControlHelp.ReadValue(UnitBase + i * 4, typeof(int));
                                            MouseUnitTargetAddr = (int) MemoryControlHelp.ReadValue(unitAddr + 0x5A4, typeof(int));
                                            if (MouseUnitTargetAddr != 0)
                                            {
                                                int TargetUnitClassAddr = (int) MemoryControlHelp.ReadValue(MouseUnitTargetAddr + 0x6C4, typeof(int));
                                                int 是否可以运载 = (int) MemoryControlHelp.ReadValue(TargetUnitClassAddr + 0x3D4, typeof(int));//是否可以运载
                                                if (是否可以运载 == 3)
                                                {
                                                    Asm asm = new Asm();
                                                    asm.Pushad();
                                                    asm.Mov_ESI(MouseUnitTargetAddr);
                                                    asm.Mov_EBP(unitAddr);
                                                    int edx = (int) MemoryControlHelp.ReadValue(MouseUnitTargetAddr, typeof(int));
                                                    asm.Mov_EDX(edx);
                                                    asm.Push_EBP();
                                                    asm.Mov_ECX(MouseUnitTargetAddr);
                                                    int eax = (int) MemoryControlHelp.ReadValue(edx + 0x394, typeof(int));
                                                    asm.Mov_EAX(eax);
                                                    asm.Call_EAX();
                                                    asm.Popad();
                                                    asm.Ret();
                                                    asm.RunAsm(Info.Pid);
                                                }
                                            }
                                            
                                            
                                            // if (MouseUnitTargetAddr != 0)
                                            // {
                                            //     int unitsLength = (int) MemoryControlHelp.ReadValue(0x00A8EC88, typeof(int));
                                            //     int unitsGroup = (int) MemoryControlHelp.ReadValue(0x00A8EC7C, typeof(int));
                                            //     for (int j = 0; j < unitsLength; j++)
                                            //     {
                                            //         var unitAddrInGroup = (int) MemoryControlHelp.ReadValue(unitsGroup + j * 4, typeof(int));
                                            //         //判断此单位是不是鼠标单位的目标单位
                                            //         if (unitAddrInGroup == MouseUnitTargetAddr)
                                            //         {
                                            //             /*
                                            //                 容纳东西的单位	单位1
                                            //                 被塞进去的单位	单位2
                                            //                 mov esi,单位1
                                            //                 mov ebp,单位2
                                            //                 mov edx,[esi]
                                            //                 push ebp
                                            //                 mov ecx,esi
                                            //                 call [edx+394]
                                            //              */
                                            //             Asm asm = new Asm();
                                            //             asm.Pushad();
                                            //             asm.Mov_ESI(MouseUnitTargetAddr);
                                            //             asm.Mov_EBP(UnitAddrInMouse);
                                            //             int edx = (int) MemoryControlHelp.ReadValue(MouseUnitTargetAddr, typeof(int));
                                            //             asm.Mov_EDX(edx);
                                            //             asm.Push_EBP();
                                            //             asm.Mov_ECX(MouseUnitTargetAddr);
                                            //             int eax = (int) MemoryControlHelp.ReadValue(edx + 0x394, typeof(int));
                                            //             asm.Mov_EAX(eax);
                                            //             asm.Call_EAX();
                                            //             asm.Popad();
                                            //             asm.Ret();
                                            //             asm.RunAsm(Info.Pid);
                                            //             break;
                                            //         }
                                            //     }
                                            // }
                                        }
                                    }
                                }
                            }
                            else
                            {
#if 进程排错
                                MessageBox.Show("5");
#endif
                                if (Info.CombatIsRun)
                                {
                                    Info.CombatIsRun = false;
                                }

                                break;
                            }
                        }
                    }
                    else
                    {
                        //未找到进程
                        if (Info.GameIsRun)
                        {
                            Info.GameIsRun = false;
                        }
                    }
                }
            }));

            _checkGameProcessThread.Start();
        }

        public void Free()
        {
            _checkGameProcessThread.Abort();
        }
    }
}