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
    /// Filter tokens transform
    /// </summary>
    [Description("Filters tokens from the input stream"), DisplayName("Filter")]
    [TransformArgument(typeof(String), "filter", "The strings to filter for", true)]
    public class FilterTransform : IUnaryDataTransformer
    {
        /// <inheritdoc/>
        public string Name => "filter";

        /// <inheritdoc/>
        public object Apply(object input, params object[] parms)
        {
            var filterTerms = parms[0].ToString().Split(',');
            if(input is String s)
            {
                return String.Join(" ", s.Split(' ').Where(t => !filterTerms.Contains(t)));
            }
            else if(input is IEnumerable e)
            {
                return e.OfType<String>().Where(t => !filterTerms.Contains(t));
            }
            else
            {
                throw new InvalidOperationException(String.Format(ErrorMessages.ARGUMENT_INCOMPATIBLE_TYPE, typeof(String), input.GetType()));
            }
        }
    }
}
