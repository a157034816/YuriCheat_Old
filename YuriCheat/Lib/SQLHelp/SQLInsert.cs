using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace YuriCheat.Lib.SQLHelp
{
    public class SQLInsert
    {
        private string _table = "";
        private readonly List<string> _field;
        private readonly List<string> _value;

        public SQLInsert()
        {
            _field = new List<string>();
            _value = new List<string>();
        }

        public SQLInsert Table(string str)
        {
            _table = str;
            return this;
        }

        /// <summary>
        /// 只能在Field或者Value的len一致
        /// </summary>
        /// <param name="fstr"></param>
        /// <param name="vstr"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public SQLInsert SetKV(string fstr, string vstr)
        {
            if (_value.Count != _field.Count)
            {
                throw new Exception("只能在Field和Value的len相等才可以使用AddFV");
            }
            else
            {
                _field.Add(fstr);
                _value.Add($"'{vstr}'");
            }

            return this;
        }

        /// <summary>
        /// 只能在Field或者Value的len一致
        /// </summary>
        /// <param name="fstr"></param>
        /// <param name="vstr"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public SQLInsert SetKV(string fstr, byte[] vstr)
        {
            if (_value.Count != _field.Count)
            {
                throw new Exception("只能在Field和Value的len相等才可以使用AddFV");
            }
            else
            {
                _field.Add(fstr);
                _value.Add($"'{Convert.ToBase64String(vstr)}'");
            }

            return this;
        }

        public string Create()
        {
            return $"insert into {_table} ({string.Join(",", _field)})values({string.Join(",", _value)})";
        }

        public long GetLastId(SQLiteCommand cmd, int cmdResult)
        {
            cmd.Parameters.Clear();
            if (cmdResult > 0)
            {
                cmd.CommandText = "SELECT last_insert_rowid()";
                return (long) cmd.ExecuteScalar();
            }
            else
                return -1;
        }
    }
}