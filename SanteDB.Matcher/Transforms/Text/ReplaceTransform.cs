using SanteDB.Core.i18n;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace SanteDB.Matcher.Transforms.Text
{
    /// <summary>
    /// Replace the value specified with the value provided
    /// </summary>
    [Description("Replaces data from the input with the specified replacement"), DisplayName("Replace")]
    [TransformArgument(typeof(String), "find", "The string to find", true)]
    [TransformArgument(typeof(String), "replace", "The string to replace it with (or null to remove)", false)]
    public class ReplaceTransform : IUnaryDataTransformer
    {
        /// <inhertidoc/>
        public string Name => "replace";

        /// <inhertidoc/>
        public object Apply(object input, params object[] parms)
        {
            var find = parms[0].ToString().Split(',');
            var replace = parms[1].ToString();
            if (input is String str)
            {
                foreach(var f in find)
                {
                    str = str.Replace(f, replace);
                }
                return str;
            }
            else if (input is IEnumerable e)
            {
                return e.OfType<String>().Select(s =>
                {
                    foreach (var f in find)
                    {
                        s = s.Replace(f, replace);
                    }
                    return s;
                });
            }
            else
            {
                throw new InvalidOperationException(String.Format(ErrorMessages.ARGUMENT_INCOMPATIBLE_TYPE, input?.GetType(), typeof(String)));
            }
        }
    }
}
