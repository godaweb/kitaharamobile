using System;
using System.Collections.Generic;
using System.Text;

namespace GoDaMobile.Services
{
    public interface IAssemblyService
    {
        string GetPackageName();
        string GetVersionName();
        int GetVersionCode();
    }
}
