using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public static class StringHelpers
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "str", Justification = "TODO")]
	public static string Clone(this string str)
	{
		return new string(str.ToCharArray());
	}
}
