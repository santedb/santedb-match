using SanteDB.Core.i18n;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
            if(input is string str)
            {
                var re = new Regex(parms[0].ToString());
                return re.Replace(str, parms[1].ToString());
            }
            else
            {
                throw new InvalidOperationException(String.Format(ErrorMessages.ARGUMENT_INCOMPATIBLE_TYPE, input?.GetType(), typeof(String)));
            }
        }
    }
}
