using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    public class SqlBuilder
    {
        private StringBuilder sb;


        public SqlBuilder()
        {
            sb = new StringBuilder();
        }


        public SqlBuilder Select(string select)
        {
            return this;
        }


        public SqlBuilder Append(string value)
        {
            sb.Append(value);
            sb.Append("\n");

            return this;
        }

        public void Clear()
        {
            sb.Clear();
        }

        public override string ToString()
        {
            return sb.ToString();
        }
    }
}
