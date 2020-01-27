using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YuriHelper
{
    public enum DownLoadState
    {
        Ready,
        DownLoad,
        Over,
    }

    public class FileModel
    {
        public readonly string Md5;
        public readonly string FilePath;
        public DownLoadState DownLoadState = DownLoadState.Ready;
        private readonly FileStream _fs;

        public FileModel(string path)
        {
            _fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);

            FilePath = path;
            Md5 = MD5Help.GetMD5Hash(Read((int) _fs.Length));
            _fs.Seek(0, SeekOrigin.Begin);
        }

        public void Free()
        {
            _fs.Close();
        }

        public bool CheckMD5(string md5)
        {
            return Md5 == md5;
        }

        public byte[] Read(int count)
        {
            byte[] array;
            if (_fs.Position != _fs.Length)
            {
                if (_fs.Position + count > _fs.Length)
                {
                    array = new byte[_fs.Length - _fs.Position];
                    _fs.Read(array, 0, array.Length);
                    return array;
                }
                else
                {
                    array = new byte[count];
                    _fs.Read(array, 0, array.Length);
                    return array;
                }
            }

            return null;
        }

        public long GetPosition()
        {
            return _fs.Position;
        }

        public long GetLength()
        {
            return _fs.Length;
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