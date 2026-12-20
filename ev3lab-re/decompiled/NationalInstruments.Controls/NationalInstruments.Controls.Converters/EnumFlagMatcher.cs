using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "Type deals with flags enums, where the term 'flag' is appropriate.")]
public sealed class EnumFlagMatcher : IValueMatcher
{
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "Type deals with flags enums, where the term 'flag' is appropriate.")]
	public bool MatchOnAnyFlag { get; set; }

	public bool IsMatch(object value, object target)
	{
		long num = Convert.ToInt64(value, CultureInfo.CurrentCulture);
		long num2 = Convert.ToInt64(target, CultureInfo.CurrentCulture);
		long num3 = num & num2;
		return MatchOnAnyFlag ? (num3 != 0) : (num3 == num2);
	}

	public override string ToString()
	{
		return "{0}: MatchOnAnyFlag={1}".FormatWithCurrentCulture(GetType().Name, MatchOnAnyFlag);
	}
}
