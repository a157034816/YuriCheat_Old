using System;
using System.Collections.Generic;
using System.Text;

namespace YuriCheat.Lib.SQLHelp
{
    public enum FieldType
    {
        Integer,
        Text,
        Blob,
    }

    public class SQLCreateTable
    {
        private string _table;
        private readonly List<string> _fields;
        private string _primaryKey;
        private bool _autoAdd;
        
        public SQLCreateTable()
        {
            _fields = new List<string>();
        }

        public SQLCreateTable Table(string str)
        {
            _table = str;
            return this;
        }

        public SQLCreateTable InsertField(string name, FieldType type, bool notNull = false, bool autoAdd = false)
        {
            StringBuilder sb = new StringBuilder();
            if (_fields.Count>0)
            {
                sb.Append(",");
            }
            sb.Append($" '{name}' {GetType(type)} {(notNull ? "NOT NULL" : "")} ");
            if (autoAdd)
            {
                _autoAdd = true;
                sb.Append(" PRIMARY KEY AUTOINCREMENT ");
            }
            _fields.Add(sb.ToString());
            return this;
        }

        public SQLCreateTable SetPrimaryKey(string name)
        {
            if (_autoAdd==default)
            {
                _primaryKey = $"PRIMARY KEY ('{_primaryKey}')";
            }
            return this;
        }

        public string Create()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"CREATE TABLE '{_table}' (");
            for (int i = 0; i < _fields.Count; i++)
            {
                sb.Append(_fields[i]);
            }

            if (_primaryKey!=default)
            {
                sb.Append(_primaryKey);
            }
            sb.Append(");");
            return sb.ToString();
        }

        private string GetType(FieldType type)
        {
            switch (type)
            {
                case FieldType.Integer:
                    return "INTEGER";
                case FieldType.Text:
                    return "TEXT";
                case FieldType.Blob:
                    return "blob";
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
    }
}