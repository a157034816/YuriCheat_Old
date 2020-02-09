using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace YuriHelper
{
    public enum 指令0
    {
        杂项,
        版本,
        下载,
    }

    public enum 指令1连接
    {
        连接进入,
        连接退出,
        连接成功,
        连接失败,
    }

    public enum 指令1版本
    {
        获取所有文件MD5,
        校对MD5,
    }

    public enum 指令1下载
    {
        登记下载文件,
        开始下载,
        下载文件,
        正在传输字节,
        文件下载完成,
        全部下载完成,
    }

    public static class SocketHelp
    {
        public delegate void AnalysisCall(Socket socket, object[] objects);

        public static void AcceptAsync(Socket socket, AnalysisCall call)
        {
            socket.BeginAccept(ar =>
            {
                Socket client = socket.EndAccept(ar);
                Console.WriteLine($"连接进入:{client.RemoteEndPoint}");
                call(client, new object[] { 指令0.杂项, 指令1连接.连接进入 });
                ReceiveAsync(client, call);
                AcceptAsync(socket, call);
            }, null);
        }

        public static void ConnetAsync(Socket socket, IPAddress address, int port, AnalysisCall call)
        {
            ConnetAsync(socket, new IPEndPoint(address, port), call);
        }

        public static void ConnetAsync(Socket socket, EndPoint point, AnalysisCall call)
        {
            try
            {
                socket.BeginConnect(point, ar =>
                {
                    try
                    {
                        socket.EndConnect(ar);
                        call(socket, new object[] { 指令0.杂项, 指令1连接.连接成功 });
                        ReceiveAsync(socket, call);
                    }
                    catch (SocketException e)
                    {
                        Console.WriteLine(e);
                        call(socket, new object[] { 指令0.杂项, 指令1连接.连接失败 });
                    }
                }, null);
            }
            catch (SocketException e)
            {
                Console.WriteLine(e);
            }
        }

        //        public static void SendAsync(Socket socket, byte[] bytes)
        //        {
        //            socket.BeginSend(bytes, 0, bytes.Length, SocketFlags.None, ar =>
        //            {
        //                try
        //                {
        //                    socket.EndSend(ar);
        //                }
        //                catch (SocketException e)
        //                {
        //                    Console.WriteLine(e);
        //                    throw;
        //                }
        //            }, null);
        //        }

        private static void ReceiveAsync(Socket socket, AnalysisCall call)
        {
            byte[] buf = new byte[1024 * 1024];
            try
            {
                socket.BeginReceive(buf, 0, buf.Length, SocketFlags.None, (ar =>
                {
                    try
                    {
                        int length = socket.EndReceive(ar);
                        if (length>0)
                        {
                            object[] objects = UnPack(buf.Take(length).ToArray());
                            call(socket, objects);
                        }
                    }
                    catch (SocketException e)
                    {
                        Console.WriteLine(e);
                    }

                    ReceiveAsync(socket, call);
                }), null);
            }
            catch (SocketException e)
            {
                Console.WriteLine(e);
                call(socket, new object[] { 指令0.杂项, 指令1连接.连接退出 });
            }
        }

        public static void SendAsync(Socket socket, params object[] objs)
        {
            if (objs.Length == 0)
            {
                return;
            }

            byte[] buf = Pack(objs);
            try
            {
                socket.BeginSend(buf, 0, buf.Length, SocketFlags.None, (ar =>
                {
                    try
                    {
                        int length = socket.EndSend(ar);
                    }
                    catch (SocketException e)
                    {
                        Console.WriteLine(e);
                    }
                }), null);
            }
            catch (SocketException se)
            {
                Console.WriteLine(se);
            }
        }

        private enum Typer
        {
            String,
            Char,
            Byte,
            Bytes,
            Short,
            UShort,
            Int,
            UInt,
            Long,
            ULong,
            Float,
            Double,
        }

        static uint GetUInt(int i)
        {
            return (uint) i;
        }

        private static byte[] Pack(params object[] objs)
        {
            List<byte> typeList = new List<byte>();
            List<byte> lengthList = new List<byte>();
            List<byte> contentList = new List<byte>();

            List<byte> resultList = new List<byte>();

            foreach (var o in objs)
            {
                byte[] bytes;
                //类型是byte
                //长度是ushort
                switch (o)
                {
                    case string v:
                        typeList.Add((byte)Typer.String);
                        bytes = Encoding.UTF8.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(bytes.Length)));
                        contentList.AddRange(bytes);
                        break;
                    case char v:
                        typeList.Add((byte)Typer.Char);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(1)));
                        contentList.Add(Convert.ToByte(v));
                        break;
                    case byte v:
                        typeList.Add((byte)Typer.Byte);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(1)));
                        contentList.Add(v);
                        break;
                    case byte[] v:
                        typeList.Add((byte)Typer.Bytes);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(v.Length)));
                        contentList.AddRange(v);
                        break;
                    case short v:
                        typeList.Add((byte)Typer.Short);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(2)));
                        contentList.AddRange(bytes);
                        break;
                    case ushort v:
                        typeList.Add((byte)Typer.UShort);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(2)));
                        contentList.AddRange(bytes);
                        break;
                    case int v:
                        typeList.Add((byte)Typer.Int);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(4)));
                        contentList.AddRange(bytes);
                        break;
                    case uint v:
                        typeList.Add((byte)Typer.UInt);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(4)));
                        contentList.AddRange(bytes);
                        break;
                    case long v:
                        typeList.Add((byte)Typer.Long);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(8)));
                        contentList.AddRange(bytes);
                        break;
                    case ulong v:
                        typeList.Add((byte)Typer.ULong);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(8)));
                        contentList.AddRange(bytes);
                        break;
                    case float v:
                        typeList.Add((byte)Typer.Float);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(4)));
                        contentList.AddRange(bytes);
                        break;
                    case double v:
                        typeList.Add((byte)Typer.Double);
                        bytes = BitConverter.GetBytes(v);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(8)));
                        contentList.AddRange(bytes);
                        break;
                    default:
                        typeList.Add((byte)Typer.Int);
                        bytes = BitConverter.GetBytes((int)o);
                        lengthList.AddRange(BitConverter.GetBytes(GetUInt(4)));
                        contentList.AddRange(bytes);
                        break;
                }
            }

            resultList.Add((byte)objs.Length);
            resultList.AddRange(typeList);
            resultList.AddRange(lengthList);
            resultList.AddRange(contentList);

            return resultList.ToArray();
        }

        private static object[] UnPack(byte[] bytes)
        {
            try
            {
                int paramsLength = bytes[0];
                byte[] types = bytes.Skip(1).Take(paramsLength).ToArray();
                int[] lengths = BytesToInt(bytes.Skip(1 + paramsLength).Take(paramsLength * 4).ToArray());
                byte[] contents = bytes.Skip(1 + paramsLength + paramsLength * 4).ToArray();

                object[] result = new object[paramsLength];
                int lastPos = 0;
                for (int i = 0; i < paramsLength; i++)
                {
                    Typer type = (Typer)types[i];
                    byte[] content = contents.Skip(lastPos).Take(lengths[i]).ToArray();
                    lastPos += lengths[i];
                    switch (type)
                    {
                        case Typer.String:
                            result[i] = Encoding.UTF8.GetString(content);
                            break;
                        case Typer.Char:
                            result[i] = content[0];
                            break;
                        case Typer.Byte:
                            result[i] = content[0];
                            break;
                        case Typer.Bytes:
                            result[i] = content;
                            break;
                        case Typer.Short:
                            result[i] = BitConverter.ToInt16(content, 0);
                            break;
                        case Typer.UShort:
                            result[i] = BitConverter.ToUInt16(content, 0);
                            break;
                        case Typer.Int:
                            result[i] = BitConverter.ToInt32(content, 0);
                            break;
                        case Typer.UInt:
                            result[i] = BitConverter.ToUInt32(content, 0);
                            break;
                        case Typer.Long:
                            result[i] = BitConverter.ToInt64(content, 0);
                            break;
                        case Typer.ULong:
                            result[i] = BitConverter.ToUInt64(content, 0);
                            break;
                        case Typer.Float:
                            result[i] = BitConverter.ToSingle(content, 0);
                            break;
                        case Typer.Double:
                            result[i] = BitConverter.ToDouble(content, 0);
                            break;
                    }
                }

                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return new object[]{};
        }

        private static int[] BytesToInt(byte[] bytes)
        {
            int[] ints = new int[bytes.Length / 4];
            for (int i = 0; i < ints.Length; i++)
            {
                ints[i] = BitConverter.ToInt32(bytes.Skip(i * 4).Take(4).ToArray(), 0);
            }

            return ints;
        }
    }
}