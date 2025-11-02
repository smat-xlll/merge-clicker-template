using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.SMAT_Assets
{
    public static class NullGuard
    {
        public static Exception IfNull<T>(this T obj, string paramName = null) where T : class
        {
            return obj == null
                ? new ArgumentNullException(paramName ?? nameof(obj))
                : null;
        }
    }
}
