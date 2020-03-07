using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace YuriCheat.Lib.CheatHelp
{
    class AddrAndLen
    {
        public int Addr;
        public int Lenght;

        public AddrAndLen(int addr, int lenght)
        {
            Addr = addr;
            Lenght = lenght;
        }
    }

    public static class MemoryControlHelp
    {
        public struct MEMORY_BASIC_INFORMATION
        {
            public int BaseAddress;
            public int AllocationBase;
            public int AllocationProtect;
            public int RegionSize; //区域大小
            public int State; //状态
            public int Protect; //保护类型
            public int lType;
        }

        private const int PAGE_EXECUTE_READWRITE = 0x4;
        private const int MEM_COMMIT = 4096;
        private const int MEM_RELEASE = 0x8000;
        private const int MEM_DECOMMIT = 0x4000;
        private const int PROCESS_ALL_ACCESS = 0x1F0FFF;
        private const int PROCESS_CREATE_THREAD = 0x2;
        private const int PROCESS_VM_OPERATION = 0x8;
        private const int PROCESS_VM_WRITE = 0x20;

        private static IntPtr CurrentProcess;
        private static List<AddrAndLen> AllocList = new List<AddrAndLen>();

        [DllImport("kernel32.dll")]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, IntPtr lpBuffer, int nSize,
            IntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize,
            IntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", EntryPoint = "WriteProcessMemory")]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize,
            IntPtr lpNumberOfBytesWritten);


        [DllImport("Kernel32.dll")]
        private static extern int VirtualAllocEx(IntPtr hProcess, int lpAddress, int dwSize, short flAllocationType,
            short flProtect);

        [DllImport("Kernel32.dll")]
        private static extern int VirtualAllocEx(int hProcess, int lpAddress, int dwSize, int flAllocationType,
            int flProtect);

        [DllImport("Kernel32.dll")]
        private static extern int VirtualFreeEx(int hProcess, int lpAddress, int dwSize, int flAllocationType);

        [DllImport("kernel32.dll")]
        private static extern void CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll")]
        private static extern int VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress,
            out MEMORY_BASIC_INFORMATION lpBuffer, int dwLength);


        public static void FreeAddr(int addr)
        {
            foreach (var addrAndLen in AllocList)
            {
                if (addrAndLen.Addr == addr)
                {
                    VirtualFreeEx((int) CurrentProcess, addrAndLen.Addr, addrAndLen.Lenght, MEM_RELEASE);
                }
            }
        }

        public static void FreeAll()
        {
            foreach (var addrAndLen in AllocList)
            {
                VirtualFreeEx((int) CurrentProcess, addrAndLen.Addr, addrAndLen.Lenght, MEM_RELEASE);
            }

            AllocList.Clear();
            // if (CurrentProcess != null)
            // {
            //     CloseHandle(CurrentProcess);
            // }
        }

        public static bool OpenProcess(string processName)
        {
            int pid = ProcessHelp.GetPidByProcessName(processName);
            IntPtr ptr = ProcessHelp.OpenProcess(PROCESS_ALL_ACCESS | PROCESS_CREATE_THREAD | PROCESS_VM_WRITE, false,
                pid);
            if (ptr != (IntPtr) 0)
            {
                CurrentProcess = ptr;
                return true;
            }

            return false;
        }

        public static bool OpenProcess(int pid)
        {
            IntPtr ptr = ProcessHelp.OpenProcess(PROCESS_ALL_ACCESS | PROCESS_CREATE_THREAD | PROCESS_VM_WRITE, false,
                pid);
            if (ptr != (IntPtr) 0)
            {
                CurrentProcess = ptr;
                return true;
            }

            return false;
        }

        public static object ReadValue(long baseAddress, Type type)
        {
            int Count = Marshal.SizeOf(type);
            try
            {
                byte[] arr = new byte[Count];
                IntPtr intPtr = Marshal.UnsafeAddrOfPinnedArrayElement(arr, 0);
                ReadProcessMemory(CurrentProcess, (IntPtr) baseAddress, intPtr, Count, IntPtr.Zero);
                switch (Count)
                {
                    case 1:
                        return Marshal.ReadByte(intPtr);
                    case 2:
                        return Marshal.ReadInt16(intPtr);
                    case 4:
                        return Marshal.ReadInt32(intPtr);
                    case 8:
                        return Marshal.ReadInt64(intPtr);
                    default:
                        return Marshal.ReadByte(intPtr);
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public static void WriteValue(long baseAddress, object value)
        {
            int length = Marshal.SizeOf(value);
            byte[] bs = new byte[length];
            switch (value.GetType().Name)
            {
                case "Byte":
                    bs = new[] {(byte) value};
                    break;
                case "Int16":
                    bs = BitConverter.GetBytes(Convert.ToInt16(value));
                    break;
                case "UInt16":
                    bs = BitConverter.GetBytes(Convert.ToUInt16(value));
                    break;
                case "Int32":
                    bs = BitConverter.GetBytes(Convert.ToInt32(value));
                    break;
                case "UInt32":
                    bs = BitConverter.GetBytes(Convert.ToUInt32(value));
                    break;
                case "Int64":
                    bs = BitConverter.GetBytes(Convert.ToInt64(value));
                    break;
                case "UInt64":
                    bs = BitConverter.GetBytes(Convert.ToUInt64(value));
                    break;
                case "Single":
                    bs = BitConverter.GetBytes(Convert.ToSingle(value));
                    break;
                case "Double":
                    bs = BitConverter.GetBytes(Convert.ToDouble(value));
                    break;
            }

            WriteProcessMemory(CurrentProcess, (IntPtr) baseAddress, bs, length, IntPtr.Zero);
        }

        private static int Alloc(int lenght)
        {
            if (CurrentProcess == (IntPtr) 0) return 0;
            var addr = VirtualAllocEx(CurrentProcess, 0, lenght, MEM_COMMIT, PAGE_EXECUTE_READWRITE);
            AllocList.Add(new AddrAndLen(addr, lenght));
            return addr;
        }

        public static byte[] ReadBytes(long baseAddress, int lenght)
        {
            try
            {
                byte[] arr = new byte[lenght];
                IntPtr intPtr = Marshal.UnsafeAddrOfPinnedArrayElement(arr, 0);
                ReadProcessMemory(CurrentProcess, (IntPtr) baseAddress, intPtr, lenght, IntPtr.Zero);
                for (int i = 0; i < lenght; i++)
                {
                    arr[i] = Marshal.ReadByte(intPtr, i);
                }

                return arr;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static void WriteBytes(long baseAddress, byte[] values)
        {
            WriteProcessMemory(CurrentProcess, (IntPtr) baseAddress, values, values.Length, IntPtr.Zero);
        }


        /// <summary>
        /// 注入内存
        /// </summary>
        /// <param name="values">数据</param>
        /// <returns>地址</returns>
        public static int AllocAndWriteMemory(byte[] values)
        {
            int addr = Alloc(values.Length);
            WriteBytes(addr, values);
            return addr;
        }

        /// <summary>
        /// 释放内存
        /// </summary>
        /// <param name="addr"></param>
        /// <returns>是否成功</returns>
        public static bool FreeMemory(int addr)
        {
            foreach (AddrAndLen addrAndLen in AllocList)
            {
                if (addrAndLen.Addr == addr)
                {
                    VirtualFreeEx((int) CurrentProcess, addr, addrAndLen.Lenght, MEM_RELEASE);
                    return true;
                }
            }

            return false;
        }

        public static int[] FindMemory(byte[] findBytes, int startAddr = 0, int endAddr = 0)
        {
            List<int> resultAddresss = new List<int>();
            int 内存地址 = startAddr;
            var sizeOf = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
            byte[] 缓冲区;
            bool readResult;
            int findedAddr = 0;
            while (内存地址 <= endAddr && VirtualQueryEx(CurrentProcess, (IntPtr) 内存地址, out MEMORY_BASIC_INFORMATION memoryInfo, sizeOf) != 0)
            {
                if (memoryInfo.Protect != 16 && memoryInfo.Protect != 1 && memoryInfo.Protect != 512)
                {
                    缓冲区 = new byte[memoryInfo.RegionSize];
                    readResult = ReadProcessMemory(CurrentProcess, (IntPtr) 内存地址, 缓冲区, memoryInfo.RegionSize, IntPtr.Zero);
                    while (readResult)
                    {
                        findedAddr = IndexOf(缓冲区, findBytes, findedAddr);
                        if (findedAddr == -1)
                        {
                            findedAddr = 0;
                            break;
                        }
                        else
                        {
                            resultAddresss.Add(findedAddr + 内存地址);
                            findedAddr += findBytes.Length;
                        }
                    }
                }

                内存地址 += memoryInfo.RegionSize; //搜索下一内存块
            }

            return resultAddresss.ToArray();
        }

        public static int FindMemoryOnlyOne(byte[] findBytes, int startAddr = 0, int endAddr = 0)
        {
            int 内存地址 = startAddr;
            var sizeOf = Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));
            byte[] 缓冲区;
            bool readResult;
            int findedAddr = 0;
            while (内存地址 <= endAddr && VirtualQueryEx(CurrentProcess, (IntPtr) 内存地址, out MEMORY_BASIC_INFORMATION memoryInfo, sizeOf) != 0)
            {
                if (memoryInfo.Protect != 16 && memoryInfo.Protect != 1 && memoryInfo.Protect != 512)
                {
                    缓冲区 = new byte[memoryInfo.RegionSize];
                    readResult = ReadProcessMemory(CurrentProcess, (IntPtr) 内存地址, 缓冲区, memoryInfo.RegionSize, IntPtr.Zero);
                    while (readResult)
                    {
                        findedAddr = IndexOf(缓冲区, findBytes, findedAddr);
                        if (findedAddr == -1)
                        {
                            findedAddr = 0;
                            break;
                        }
                        else
                        {
                            return findedAddr + 内存地址;
                        }
                    }
                }

                内存地址 += memoryInfo.RegionSize; //搜索下一内存块
            }

            return 0;
        }

        private static int IndexOf(byte[] parentArray, byte[] array, int startIndex = 0)
        {
            var firstIndex = Array.IndexOf(parentArray, array[0], startIndex);
            if (firstIndex != -1)
            {
                for (int i = firstIndex; i < parentArray.Length; i++)
                {
                    if (parentArray.Length - i < array.Length)
                    {
                        return -1;
                    }

                    bool b = true;
                    for (int j = 0; j < array.Length; j++)
                    {
                        if (parentArray[i + j] != array[j])
                        {
                            b = false;
                        }
                    }

                    if (b)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }
    }
}