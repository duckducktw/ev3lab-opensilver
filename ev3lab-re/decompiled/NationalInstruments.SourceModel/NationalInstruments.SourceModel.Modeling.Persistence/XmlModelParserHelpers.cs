using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

public static class XmlModelParserHelpers
{
	private static readonly Regex _rectRegex = new Regex("((?:-?\\d+(\\.\\d+)?)|(?:NaN))\\s+((?:-?\\d+(\\.\\d+)?)|(?:NaN))\\s+((?:-?\\d+(\\.\\d+)?)|(?:NaN))\\s+((?:-?\\d+(\\.\\d+)?)|(?:NaN))");

	private static readonly Regex _sizeRegex = new Regex("((?:-?\\d+(\\.\\d+)?)|(?:NaN))\\s+((?:-?\\d+(\\.\\d+)?)|(?:NaN))");

	private static readonly Regex _pointRegex = new Regex("((?:-?\\d+(\\.\\d+)?)|(?:NaN))\\s+((?:-?\\d+(\\.\\d+)?)|(?:NaN))");

	public static bool TryParseRectXml(string value, out Rect result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		result = default;
		Match match = _rectRegex.Match(value);
		if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && double.TryParse(match.Groups[3].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3) && double.TryParse(match.Groups[5].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4) && double.TryParse(match.Groups[7].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result5))
		{
			result.X = result2;
			result.Y = result3;
			result.Width = result4;
			result.Height = result5;
			return true;
		}
		return match.Success;
	}

	public static bool TryParseSizeXml(string value, out Size result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		result = default;
		Match match = _sizeRegex.Match(value);
		if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && double.TryParse(match.Groups[3].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			result.Width = result2;
			result.Height = result3;
			return true;
		}
		return match.Success;
	}

	public static bool TryParsePointXml(string value, out Point result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		result = default;
		Match match = _pointRegex.Match(value);
		if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && double.TryParse(match.Groups[3].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
		{
			result.X = result2;
			result.Y = result3;
			return true;
		}
		return match.Success;
	}
}
