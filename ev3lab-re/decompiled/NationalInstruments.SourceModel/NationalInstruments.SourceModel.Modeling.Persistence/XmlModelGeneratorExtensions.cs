using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

public static class XmlModelGeneratorExtensions
{
	[SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "XML Schema values for boolean are 'true' or 'false'")]
	public static string ToXmlString(this bool value)
	{
		return value.ToString(CultureInfo.InvariantCulture).ToLowerInvariant();
	}

	public static string ToXmlString(this Rect bounds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1} {2} {3}", new object[4]
		{
			bounds.Left.FormatWithLimitedPrecision(3),
			bounds.Top.FormatWithLimitedPrecision(3),
			bounds.Width.FormatWithLimitedPrecision(3),
			bounds.Height.FormatWithLimitedPrecision(3)
		});
		return stringBuilder.ToString();
	}

	public static string ToXmlString(this Size size)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			size.Width.FormatWithLimitedPrecision(3),
			size.Height.FormatWithLimitedPrecision(3)
		});
		return stringBuilder.ToString();
	}

	public static string ToXmlString(this Point point)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
		{
			point.X.FormatWithLimitedPrecision(3),
			point.Y.FormatWithLimitedPrecision(3)
		});
		return stringBuilder.ToString();
	}

	public static string FormatWithLimitedPrecision(this double number, int decimalDigits)
	{
		string text = number.ToString(CultureInfo.InvariantCulture);
		int num = text.IndexOf('.');
		if (num != -1)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				new string('0', (number < 0.0) ? (num - 1) : num),
				new string('#', decimalDigits)
			});
			text = number.ToString(text2, CultureInfo.InvariantCulture);
		}
		return text;
	}
}
