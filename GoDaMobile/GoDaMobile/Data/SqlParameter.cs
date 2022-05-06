using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    public class SqlParameter : ISqlParameter
    {
        public SqlParameter(string name, object value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; set; }
        public object Value { get; set; }
    }
}
