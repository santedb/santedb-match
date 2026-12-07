using SanteDB.Core.i18n;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace SanteDB.Matcher.Transforms.Text
{
    /// <summary>
    /// Transforms the input value ot TRUE if the input matches the specified item
    /// </summary>
    [Description("Execute a regular expression replacement on the data"), DisplayName("Regex")]
    [TransformArgument(typeof(String), "regex", "The regex to match", true)]
    [TransformArgument(typeof(String), "replace", "The regular expression replacement", true)]
    public class RegexTransform : IUnaryDataTransformer
    {
        /// <inhertidoc/>
        public string Name => "regex";

        /// <inhertidoc/>
        public object Apply(object input, params object[] parms)
        {
            var re = new Regex(parms[0].ToString());
            if(input is string str)
            {
                return re.Replace(str, parms[1].ToString());
            }
            else if (input is IEnumerable e)
            {
                return e.OfType<String>().Select(s => re.Replace(s, parms[1].ToString()));
            }
            else
            {
                throw new InvalidOperationException(String.Format(ErrorMessages.ARGUMENT_INCOMPATIBLE_TYPE, input?.GetType(), typeof(String)));
            }
        }
    }
}
