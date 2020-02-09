﻿using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace YuriCheat.Lib
{
    public class iniHelp
    {
        #region 声明读写INI文件的API函数 
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string defVal, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string defVal, byte[] retVal, int size, string filePath);
        #endregion


        private string _path;


        public void OpenFile(string path)
        {
            this._path = path;
        }


        /// <summary>
        /// 写配置
        /// </summary>
        /// <param name="section">节点</param>
        /// <param name="key">属性名</param>
        /// <param name="val">属性值</param>
        /// <returns>是否成功(true = 成功)</returns>
        public bool Write(string section, string key, string val)
        {
            return WritePrivateProfileString(section, key, val, _path) != 0;
        }
        /// <summary>
        /// 读配置
        /// </summary>
        /// <param name="section">节点</param>
        /// <param name="key">属性名</param>
        /// <param name="defVal">默认值</param>
        /// <param name="size">大小</param>
        /// <returns>字符串结果</returns>
        public string Read(string section, string key, string defVal = "", int size = 1024)
        {
            if (File.Exists(_path))
            {
                StringBuilder builder = new StringBuilder();
                GetPrivateProfileString(section, key, defVal, builder, size, _path);
                return builder.ToString();
            }
            return "";
        }
    }
}
