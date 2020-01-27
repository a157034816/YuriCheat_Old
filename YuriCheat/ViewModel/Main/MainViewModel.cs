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
                            Thread.Sleep(1000);
                            //判断对局状态
                            int addr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x00683D4C, typeof(int));
                            int tag = (int) MemoryControlHelp.ReadValue(addr + 0x30C, typeof(int));
                            if (tag > 0)
                            {
                                if (!Info.CombatIsRun)
                                {
                                    Info.CombatIsRun = true;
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