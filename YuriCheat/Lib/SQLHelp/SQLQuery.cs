using System;
using System.Collections.Generic;
using System.Text;

namespace YuriCheat.Lib.SQLHelp
{
    public class SQLQuery
    {
        private string _table = "";
        private readonly List<string> _field;
        private readonly List<string> _join;
        private string _where;
        private string _order;
        private string _limit;

        public SQLQuery()
        {
            _field = new List<string>();
            _join = new List<string>();
        }

        public SQLQuery Table(string str)
        {
            _table = str;
            return this;
        }

        public SQLQuery Field(string str)
        {
            _field.Add(str);
            return this;
        }

        public SQLQuery Where(string str)
        {
            _where = str;
            return this;
        }

        public SQLQuery WhereAnd(string str)
        {
            _where += " AND " + str;
            return this;
        }

        public SQLQuery WhereOr(string str)
        {
            _where += " OR " + str;
            return this;
        }

        public SQLQuery Order(string str)
        {
            _order = str;
            return this;
        }

        public SQLQuery Limit(int first, int last)
        {
            _limit = $"{first},{last}";
            return this;
        }

        public SQLQuery Page(int count, int pageNum)
        {
            _limit = $"{(pageNum - 1) * count},{count}";
            return this;
        }

        public SQLQuery InnerJoin(string table, string on)
        {
            _join.Add($"INNER JOIN {table} ON {on}");
            return this;
        }

        public SQLQuery LeftJoin(string table, string on)
        {
            _join.Add($"LEFT JOIN {table} ON {on}");
            return this;
        }

        public SQLQuery RightJoin(string table, string on)
        {
            _join.Add($"RIGHT JOIN {table} ON {on}");
            return this;
        }

        public string Create()
        {
            var sb = new StringBuilder();

            sb.Append($"SELECT {(_field.Count == 0 ? "*" : string.Join(",", _field))} FROM {_table}");
            if (_join.Count != 0)
            {
                sb.Append(" ");
                sb.Append(string.Join(" ", _join));
            }

            if (_where != default)
            {
                sb.Append(" WHERE ");
                sb.Append(_where);
            }

            if (_order != default)
            {
                sb.Append(" ORDER BY ");
                sb.Append(_order);
            }

            if (_limit != default)
            {
                sb.Append(" LIMIT ");
                sb.Append(_limit);
            }

            return sb.ToString();
        }
    }
}