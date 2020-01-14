using System;
using System.Collections.Generic;

namespace YuriCheat.Lib.SQLHelp
{
    public class SQLUpdate
    {
        private string _table = "";
        private readonly List<string> _set;
        private string _where = "";

        public SQLUpdate()
        {
            _set = new List<string>();
        }
        
        public SQLUpdate Table(string str)
        {
            _table = str;
            return this;
        }

        public SQLUpdate Where(string str)
        {
            _where = str;
            return this;
        }

        public SQLUpdate WhereAnd(string str)
        {
            _where += " AND " + str;
            return this;
        }

        public SQLUpdate WhereOr(string str)
        {
            _where += " OR " + str;
            return this;
        }

        public SQLUpdate SetKV(string k, string v)
        {
            _set.Add($"{k}='{v}'");
            return this;
        }

        public string Create()
        {
            return $"update {_table} set {string.Join(",",_set)} where {_where}";
        }
    }
}