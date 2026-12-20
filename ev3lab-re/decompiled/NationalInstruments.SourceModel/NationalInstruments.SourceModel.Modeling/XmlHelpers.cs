using System.Text;

namespace NationalInstruments.SourceModel.Modeling;

public static class XmlHelpers
{
	public static string EscapeXmlChars(this string toEscape)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in toEscape)
		{
			switch (c)
			{
			case '&':
				stringBuilder.Append("&amp;");
				break;
			case '<':
				stringBuilder.Append("&lt;");
				break;
			case '>':
				stringBuilder.Append("&gt;");
				break;
			case '"':
				stringBuilder.Append("&quot;");
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public static string UnescapeXmlChars(this string toUnescape)
	{
		return toUnescape.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">")
			.Replace("&quot;", "\"");
	}
}
