using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public static class ConverterUtilities
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tokenizer", Justification = "TODO")]
	public static object ToData(string encodedText, IDataType expectedDataType, InlineConverterModes tokenizerMode)
	{
		using MixedInlineConverter mixedInlineConverter = new MixedInlineConverter();
		return mixedInlineConverter.ConvertData(encodedText, expectedDataType, tokenizerMode);
	}

	public static object ToData(string encodedText)
	{
		return ToData(encodedText, null, InlineConverterModes.None);
	}

	public static object ToData(string encodedText, IDataType expectedDataType)
	{
		return ToData(encodedText, expectedDataType, InlineConverterModes.None);
	}
}
