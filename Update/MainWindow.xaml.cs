using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using YuriHelper;

namespace Update
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private IPEndPoint _ipEndPoint;
        private Socket _socket;
        private Thread _socketThread;

        public enum ShowWindowCommands : int
        {
            SW_HIDE = 0,
            SW_SHOWNORMAL = 1, //用最近的大小和位置显示，激活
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
            InitializeComponent();

            DisplayContent("检测中...");

            SocketInit();
        }

        private void SocketInit()
        {
            _socketThread = new Thread(() =>
            {
                while (!_socket.Connected)
                {
                    SocketHelp.ConnetAsync(_socket, _ipEndPoint, Call);
                    Thread.Sleep(2000);
                }

                Thread.CurrentThread.Abort();
            });
            string ip = "122.51.143.42";
            int port = 15704;
            IPAddress ipAddress = IPAddress.Parse(ip);
            _ipEndPoint = new IPEndPoint(ipAddress, port);
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            SocketHelp.ConnetAsync(_socket, _ipEndPoint, Call);
        }

        private void Call(Socket socket, object[] objects)
        {
            if (objects.Length == 0)
            {
                return;
            }

            Print($"{(指令0) objects[1]}");
            switch ((指令0) objects[0])
            {
                case 指令0.杂项:
                    Print($"    {(指令1连接) objects[1]}");
                    switch ((指令1连接) objects[1])
                    {
                        case 指令1连接.连接退出:
                            Print("服务器退出");
                            if (!_socketThread.IsAlive)
                            {
                                _socketThread.Start();
                            }

                            break;
                        case 指令1连接.连接成功:
                            Print("连接成功");
                            SocketHelp.SendAsync(_socket, 指令0.版本, 指令1版本.获取所有文件MD5);
                            break;
                        case 指令1连接.连接失败:
                            Print("连接失败");
                            if (!_socketThread.IsAlive)
                            {
                                _socketThread.Start();
                            }

                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    break;
                case 指令0.版本:
                    Print($"    {(指令1版本) objects[1]}");
                    switch ((指令1版本) objects[1])
                    {
                        case 指令1版本.校对MD5:
                            string[] fileNames = ((string) objects[2]).Split(new string[] {"|"}, StringSplitOptions.None);
                            string[] fileMD5s = ((string) objects[3]).Split(new string[] {"|"}, StringSplitOptions.None);
                            List<string> downLoadFiles = new List<string>();

                            for (int i = 0; i < fileNames.Length; i++)
                            {
                                string path = fileNames[i].Replace("YuriCheat\\", "");
                                if (File.Exists(path))
                                {
                                    if (GetFileSize(path)>0)
                                    {
                                        FileModel fm = new FileModel(path);
                                        if (!fm.CheckMD5(fileMD5s[i]))
                                        {
                                            downLoadFiles.Add(fileNames[i]);
                                        }

                                        fm.Free();
                                    }
                                    else
                                    {
                                        downLoadFiles.Add(fileNames[i]);
                                    }
                                }
                                else
                                {
                                    downLoadFiles.Add(fileNames[i]);
                                }
                            }

                            if (downLoadFiles.Count > 0)
                            {
                                if (MessageBox.Show($"修改器版本不一致,是否更新?", "更新提示", MessageBoxButton.YesNo) ==
                                    MessageBoxResult.Yes)
                                {
                                    SocketHelp.SendAsync(socket, 指令0.下载, 指令1下载.开始下载, string.Join("|", downLoadFiles));
                                    DisplayContent("正在下载,可能比较慢,请耐心等待...");
                                }
                                else
                                {
                                    StringBuilder sb = new StringBuilder();
                                    sb.Append(Directory.GetCurrentDirectory());
                                    sb.Append("\\bin\\YuriCheatEngine.exe");

                                    ShellExecute(IntPtr.Zero, "open", sb.ToString(), "", "", ShowWindowCommands.SW_SHOWNORMAL);
                                    Environment.Exit(0);
                                }
                            }
                            else
                            {
                                StringBuilder sb = new StringBuilder();
                                sb.Append(Directory.GetCurrentDirectory());
                                sb.Append("\\bin\\YuriCheatEngine.exe");

                                ShellExecute(IntPtr.Zero, "open", sb.ToString(), "", "", ShowWindowCommands.SW_SHOWNORMAL);
                                Environment.Exit(0);
                            }

                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    break;
                case 指令0.下载:
                    Print($"    {(指令1下载) objects[1]}");
                    FileStream fs;
                    string downLoadPath;
                    switch ((指令1下载) objects[1])
                    {
                        case 指令1下载.下载文件:
                            downLoadPath = ((string) objects[2]).Replace("YuriCheat\\", "New\\");
                            string path = Path.GetDirectoryName(downLoadPath);
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            DisplayContent("正在下载,可能比较慢,请耐心等待..." + "\n" + Path.GetFileName(downLoadPath));

                            fs = File.Create(downLoadPath, Convert.ToInt32(objects[3]));
                            fs.Close();
                            break;
                        case 指令1下载.正在传输字节:
                            downLoadPath = ((string) objects[2]).Replace("YuriCheat\\", "New\\");
                            byte[] bytes = (byte[]) objects[3];
                            fs = new FileStream(downLoadPath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
                            fs.Seek((long) objects[4], SeekOrigin.Begin);
                            fs.Write(bytes, 0, bytes.Length);
                            fs.Close();
                            break;
                        case 指令1下载.全部下载完成:

                            MessageBox.Show("更新完毕!请重新运行\"修改器主程序\"", "更新提示", MessageBoxButton.OK);
                            Environment.Exit(0);

                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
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

        /// <summary>
        /// 根据 模糊进程名 结束进程
        /// </summary>
        /// <param name="strProcName">模糊进程名</param>
        public void KillProcA(string strProcName)
        {
            try
            {
                //模糊进程名  枚举
                //Process[] ps = Process.GetProcesses();  //进程集合
                foreach (Process p in Process.GetProcesses())
                {
                    Print(p.ProcessName + p.Id);

                    if (p.ProcessName.IndexOf(strProcName) > -1) //第一个字符匹配的话为0，这与VB不同
                    {
                        if (!p.CloseMainWindow())
                        {
                            p.Kill();
                        }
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

            StreamReader reader = process.StandardOutput; //截取输出流

            string output = reader.ReadLine(); //每次读取一行

            while (!reader.EndOfStream)
            {
                //PrintThrendInfo(output);
                output += reader.ReadLine();
            }

            process.WaitForExit();
            return output;
        }
        
        public static long GetFileSize(string sFullName)
        {
            long lSize = 0;
            if (File.Exists(sFullName))
                lSize = new FileInfo(sFullName).Length;
            return lSize;
        }

        private void MainWindow_OnClosed(object sender, EventArgs e)
        {
            _socket.Close();
            _socketThread.Abort();
            Process.GetCurrentProcess().Kill();
        }

        private void DisplayContent(string str)
        {
            标签.Dispatcher.Invoke(() => { 标签.Content = str; });
        }

#if DEBUG
        private void Print(object obj)
        {
            Console.WriteLine(obj);
        }
#else
        private void Print(object obj){}
#endif
    }
}