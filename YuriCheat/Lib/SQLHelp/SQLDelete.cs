using System;
using System.Collections.Generic;

namespace YuriCheat.Lib.SQLHelp
{
    public class SQLDelete
    {
        private string _table = "";
        private string _where = "";

        public SQLDelete()
        {
        }

        public SQLDelete Table(string str)
        {
            _table = str;
            return this;
        }

        public SQLDelete Where(string str)
        {
            _where = str;
            return this;
        }

        public SQLDelete WhereAnd(string str)
        {
            _where += " AND " + str;
            return this;
        }

        public SQLDelete WhereOr(string str)
        {
            _where += " OR " + str;
            return this;
        }

        public string Create()
        {
            return $"DELETE FROM {_table} WHERE {_where}";
        }
    }
}