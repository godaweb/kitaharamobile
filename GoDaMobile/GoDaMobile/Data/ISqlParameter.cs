using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Data
{
    public interface ISqlParameter
    {
        string Name { get; set; }
        object Value { get; set; }
    }
}
