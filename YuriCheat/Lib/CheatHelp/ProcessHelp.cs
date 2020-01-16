using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;

namespace YuriCheat.CheatHelp
{
    public static class ProcessHelp
    {
        private const int TOKEN_QUERY = 8;
        private const int TOKEN_ADJUST_PRIVILEGES = 32;

        [DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr h, int acc, ref IntPtr phtok);

        //[DllImport("kernel32.dll", ExactSpelling = true)]
        //private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        public static int GetPid(string windowTitle)
        {
            Process[] processes = Process.GetProcesses();
            foreach (Process process in processes)
            {
                bool flag = process.MainWindowTitle.IndexOf(windowTitle) != -1;
                if (flag)
                {
                    return process.Id;
                }
            }
            return 0;
        }

        public static int GetPidByProcessName(string processName)
        {
            Process[] processesByName = Process.GetProcessesByName(processName);
            Process[] array = processesByName;
            int num = 0;
            if (num >= array.Length)
            {
                return 0;
            }
            else
            {
                Process process = array[num];
                return process.Id;
            }
        }

        public static IntPtr FindWindow(string title)
        {
            Process[] processes = Process.GetProcesses();
            foreach (Process process in processes)
            {
                bool flag = process.MainWindowTitle.IndexOf(title) != -1;
                if (flag)
                {
                    return process.MainWindowHandle;
                }
            }
            return IntPtr.Zero;
        }

        public static bool IsAdministrator()
        {
            bool result;
            try
            {
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                result = principal.IsInRole(WindowsBuiltInRole.Administrator);

                //http://www.cnblogs.com/Interkey/p/RunAsAdmin.html
                //AppDomain domain = Thread.GetDomain();
                //domain.SetPrincipalPolicy(PrincipalPolicy.WindowsPrincipal);
                //WindowsPrincipal windowsPrincipal = (WindowsPrincipal)Thread.CurrentPrincipal;
                //result = windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                result = false;
            }
            return result;
        }
    }
}
