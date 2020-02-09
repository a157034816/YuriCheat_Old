using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using YuriHelper;

namespace YuriCheatServer
{
    public class MainViewModel
    {
        private readonly Thread _thread;
        private InfoModel InfoModel { get; } = new InfoModel();

        public MainViewModel()
        {
            IPAddress ipAddress = IPAddress.Parse(Global.IP);
            IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, Global.Port);
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(ipEndPoint);
            socket.Listen(20);
            SocketHelp.AcceptAsync(socket, Call);

            _thread = new Thread(() =>
            {
                while (true)
                {
                    //遍历所有客户端
                    for (int i = 0; i < InfoModel.ClientModels.Count; i++)
                    {
                        ClientModel model = InfoModel.ClientModels[i];
                        if (model != null)
                        {
                            //找到下载标志
                            if (model.DownLoadState == DownLoadState.DownLoad)
                            {
                                //且下载列表长度大于当前指向文件序号
                                if (model.FileList.Count > model.CurrentFileIndex)
                                {
                                    FileModel file = model.FileList[model.CurrentFileIndex];
                                    if (file.DownLoadState == DownLoadState.Ready)
                                    {
                                        file.DownLoadState = DownLoadState.DownLoad;
                                        SocketHelp.SendAsync(model.Socket, 指令0.下载, 指令1下载.下载文件, file.FilePath,
                                            file.GetLength());
                                    }
                                    else if (file.DownLoadState == DownLoadState.DownLoad &&
                                             file.GetPosition() == file.GetLength())
                                    {
                                        file.DownLoadState = DownLoadState.Over;
                                        model.CurrentFileIndex++;
                                        if (model.FileList.Count > model.CurrentFileIndex)
                                        {
                                            file.DownLoadState = DownLoadState.Over;
                                        }
                                    }
                                    else
                                    {
                                        long pos = file.GetPosition();
                                        byte[] bytes = file.Read(100 * 1024);
                                        if (bytes != null)
                                        {
                                            SocketHelp.SendAsync(model.Socket, 指令0.下载, 指令1下载.正在传输字节, file.FilePath,
                                                bytes, pos);
                                        }
                                        else
                                        {
                                            Console.WriteLine("读取文件字节的时候发生了错误");
                                        }
                                    }
                                }
                                else
                                {
                                    SocketHelp.SendAsync(model.Socket, 指令0.下载, 指令1下载.全部下载完成);
                                    model.DownLoadState = DownLoadState.Over;
                                }
                            }
                        }

                        Thread.Sleep(500 / InfoModel.ClientModels.Count);
                    }
                }
            });
            _thread.Start();
        }

        private void Call(Socket socket, object[] objects)
        {
            try
            {
                Console.WriteLine((指令0) objects[0]);
                switch ((指令0) objects[0])
                {
                    case 指令0.杂项:
                        Console.WriteLine($"    {(指令1连接) objects[1]}");
                        switch ((指令1连接) objects[1])
                        {
                            case 指令1连接.连接进入:
                                ++InfoModel.当前使用人数;
                                InfoModel.ClientModels.Add(new ClientModel(socket));
                                break;
                            case 指令1连接.连接退出:
                                --InfoModel.当前使用人数;
                                InfoModel.ClientModels.RemoveAll(item =>
                                    item.Socket.RemoteEndPoint == socket.RemoteEndPoint);
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                        break;
                    case 指令0.版本:
                        Console.WriteLine($"    {(指令1版本) objects[1]}");
                        switch ((指令1版本) objects[1])
                        {
                            case 指令1版本.获取所有文件MD5:
                                string[] files = FileModel.GetAllFilesFromPath(".\\YuriCheat\\", true);

                                List<string> fileNames = new List<string>();
                                List<string> fileMD5s = new List<string>();
                                foreach (string file in files)
                                {
                                    FileModel fm = new FileModel(file);
                                    Console.WriteLine(fm.FilePath);
                                    fileNames.Add(fm.FilePath);
                                    fileMD5s.Add(fm.Md5);
                                }

                                SocketHelp.SendAsync(socket, 指令0.版本, 指令1版本.校对MD5, string.Join("|", fileNames),
                                    string.Join("|", fileMD5s));

                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                        break;
                    case 指令0.下载:
                        Console.WriteLine($"    {(指令1下载) objects[1]}");
                        switch ((指令1下载) objects[1])
                        {
                            case 指令1下载.开始下载:
                                string[] fileNames =
                                    ((string) objects[2]).Split(new string[] {"|"}, StringSplitOptions.None);

                                FileModel fm;
                                ClientModel cm = InfoModel.ClientModels.Find(delegate(ClientModel item)
                                {
                                    return item.Socket.RemoteEndPoint == socket.RemoteEndPoint;
                                });
                                for (int i = 0; i < fileNames.Length; i++)
                                {
                                    fm = new FileModel(fileNames[i]);
                                    Console.WriteLine(fm.FilePath);
                                    cm.FileList.Add(fm);
                                }

                                InfoModel.ClientModels.Find(delegate(ClientModel item)
                                    {
                                        return item.Socket.RemoteEndPoint == socket.RemoteEndPoint;
                                    }).DownLoadState =
                                    DownLoadState.DownLoad;
                                break;
                            case 指令1下载.正在传输字节:
                                break;
                            case 指令1下载.文件下载完成:
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

//            if ((objects[0] is byte ? (byte) objects[0] : 0) == 255)
//            {
//                if ((byte)objects[1] == 0)
//                {
//                    ++InfoModel.当前使用人数;
//                }
//                else if ((byte)objects[1] == 1)
//                {
//                    --InfoModel.当前使用人数;
//                }
//            }
        }

        public void Free()
        {
            _thread.Abort();
        }
    }
}