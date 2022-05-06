using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GoDaMobile
{
    public interface IPageConfirmGoBack
    {
        Task<bool> CanGoBackAsync();
    }
}
