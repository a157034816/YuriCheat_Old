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
                        }

                        while (true)
                        {
                            Thread.Sleep(500);
                            //判断对局状态
                            int currentPlayer = (int) MemoryControlHelp.ReadValue(0x00A83D4C, typeof(int));
                            if (currentPlayer > 0)
                            {
                                if (!Info.CombatIsRun)
                                {
                                    Info.CombatIsRun = true;
                                }
                                else
                                {
                                    #region 对局中:解冻超时空

                                    if (Info.消除超时空)
                                    {
                                        int unitsLength = (int) MemoryControlHelp.ReadValue(0x00A8EC88, typeof(int));
                                        int unitsGroup = (int) MemoryControlHelp.ReadValue(0x00A8EC7C, typeof(int));
                                        for (int i = 0; i < unitsLength; i++)
                                        {
                                            var unitAddr = (int) MemoryControlHelp.ReadValue(unitsGroup + i * 4, typeof(int));
                                            var unitPlayer = (int) MemoryControlHelp.ReadValue(unitAddr + 0x21C, typeof(int));
                                            if (unitPlayer == currentPlayer)
                                            {
                                                var value = (byte) MemoryControlHelp.ReadValue(unitAddr + 0x271, typeof(byte));
                                                if (value == 1)
                                                {
                                                    MemoryControlHelp.WriteValue(unitAddr + 0x271, (byte) 0);
                                                }
                                            }
                                        }
                                    }

                                    #endregion
                                }
                            }
                            else
                            {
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