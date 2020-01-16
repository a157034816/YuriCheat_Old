using System.Collections.Generic;
using System.Threading;
using YuriCheat.CheatHelp;
using YuriCheat.Misc;
using YuriCheat.Model.Main;
using YuriCheat.Model.Setting.Static;

namespace YuriCheat.ViewModel.Main
{
    public class MainViewModel
    {
        public MainWindow Window { get; set; }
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
                    if (ProcessHelp.GetPidByProcessName(GeneralSetting.GameName) != 0)
                    {
                        //找到进程
                        //设置内存帮助类的目标进程
                        MemoryControlHelp.OpenProcess(GeneralSetting.GameName);
                        Info.GameIsRun = true;

                        while (true)
                        {
                            Thread.Sleep(1000);
                            //判断对局状态
                            int addr = (int) MemoryControlHelp.ReadValue(0x00400000 + 0x00683D4C, typeof(int));
                            int tag = (int) MemoryControlHelp.ReadValue(addr + 0x30C, typeof(int));
                            if (tag > 0)
                            {
                                Info.CombatIsRun = true;
                            }
                            else
                            {
                                Info.CombatIsRun = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        //未找到进程
                        Info.GameIsRun = false;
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