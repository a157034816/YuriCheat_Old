using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using YuriCheat.Lib;
using Path = System.IO.Path;

namespace MainProgram
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public enum ShowWindowCommands : int
        {

            SW_HIDE = 0,
            SW_SHOWNORMAL = 1,    //用最近的大小和位置显示，激活
            SW_NORMAL = 1,
            SW_SHOWMINIMIZED = 2,
            SW_SHOWMAXIMIZED = 3,
            SW_MAXIMIZE = 3,
            SW_SHOWNOACTIVATE = 4,
            SW_SHOW = 5,
            SW_MINIMIZE = 6,
            SW_SHOWMINNOACTIVE = 7,
            SW_SHOWNA = 8,
            SW_RESTORE = 9,
            SW_SHOWDEFAULT = 10,
            SW_MAX = 10
        }
        [DllImport("shell32.dll")]
        static extern IntPtr ShellExecute(
            IntPtr hwnd,
            string lpOperation,
            string lpFile,
            string lpParameters,
            string lpDirectory,
            ShowWindowCommands nShowCmd);
        
        public MainWindow()
        {
            //InitializeComponent();

            Init();
        }

        private void Init()
        {
            /*
             * 判断有无New文件夹
             * 如果有
             *     全都搬到根目录,然后运行Update
             * 如果没有
             *     运行Update,关闭自己.
             *     Update检查更新
             *     -旧版本,提示更新
             *         -更新
             *             下载完毕,运行主程序,关闭自己
             *         -不更新
             *             运行修改器
             *     -新版本
             *         运行修改器
             * )
             */
            if (Directory.Exists(".\\New"))
            {
                foreach (string s in GetAllFilesFromPath(".\\New", true))
                {
                    string newPath = s.Replace("New\\", "");
                    if (Path.GetExtension(newPath) == ".exe")
                    {
                        KillProc(Path.GetFileName(newPath));
                    }

                    if (File.Exists(newPath))
                    {
                        File.Delete(newPath);
                    }

                    string dir = Path.GetDirectoryName(newPath);
                    if (!Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    
                    File.Move(s, newPath);
                }

                Directory.Delete(".\\New",true);

                RunCheat();
            }
            else
            {
                if (!Directory.Exists("./bin"))
                {
                    Directory.CreateDirectory("./bin");
                }
                if (File.Exists("./bin/Config.ini"))
                {
                    iniHelp ini = new iniHelp();
                    ini.OpenFile("./bin/Config.ini");
                    string 检查更新 = ini.Read("General", "检查更新", "yes");
                    if (检查更新 == "yes")
                    {
                        RunUpdate();
                    }
                    else
                    {
                        RunCheat();
                    }
                }
                else
                {
                    RunUpdate();
                }
            }
        }

        private void RunCheat()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Directory.GetCurrentDirectory());
            sb.Append("\\bin\\YuriCheatEngine.exe");

            
            ShellExecute(IntPtr.Zero, "open", sb.ToString(), "", "", ShowWindowCommands.SW_SHOWNORMAL);
            Environment.Exit(0);
        }

        private void RunUpdate()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Directory.GetCurrentDirectory());
            sb.Append("\\Update.exe");
            
            ShellExecute(IntPtr.Zero, "open", sb.ToString(), "", "", ShowWindowCommands.SW_SHOWNORMAL);
            Environment.Exit(0);
        }

        /// <summary>
        /// 根据“精确进程名”结束进程
        /// </summary>
        /// <param name="strProcName">精确进程名</param>
        public void KillProc(string strProcName)
        {
            try
            {
                //精确进程名  用GetProcessesByName
                foreach (Process p in Process.GetProcessesByName(strProcName))
                {
                    if (!p.CloseMainWindow())
                    {
                        p.Kill();
                    }
                }
            }
            catch
            {
            }
        }

        private string ExcuteCmd(string c, string workDirectory = null)
        {
            Process process = new Process();
            process.StartInfo.FileName = "cmd.exe";
            process.StartInfo.WorkingDirectory = workDirectory;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardInput = true;
            process.Start();
 
            process.StandardInput.WriteLine(c);
            process.StandardInput.AutoFlush = true;
            process.StandardInput.WriteLine("exit");
 
            StreamReader reader = process.StandardOutput;//截取输出流
 
            string output = reader.ReadLine();//每次读取一行
 
            while (!reader.EndOfStream)
            {
                //PrintThrendInfo(output);
                output += reader.ReadLine();
            }
 
            process.WaitForExit();
            return output;
        }
        
        public static string[] GetAllFilesFromPath(string path, bool isTiGui)
        {
            if (!Directory.Exists(path))
                return null;
            List<string> files = new List<string>();
            if (isTiGui)
            {
                string[] dirs = Directory.GetDirectories(path); //得到子目录
                foreach (var str in dirs)
                {
                    files.AddRange(GetAllFilesFromPath(str, isTiGui));
                }
            }

            string[] tempfiles = Directory.GetFiles(path);
            files.AddRange(tempfiles);
            return files.ToArray();
        }
    }
}