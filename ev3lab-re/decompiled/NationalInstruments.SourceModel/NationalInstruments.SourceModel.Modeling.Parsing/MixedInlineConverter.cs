using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public sealed class MixedInlineConverter : IDisposable
{
	private MixedInlineParser _parser;

	private void InitializeParser(string text, InlineConverterModes tokenizerMode)
	{
		if (_parser != null)
		{
			_parser.Dispose();
			_parser = null;
		}
		_parser = new MixedInlineParser(text, tokenizerMode);
	}

	public static IDataType ToDataType(string encodedText)
	{
		using MixedInlineConverter mixedInlineConverter = new MixedInlineConverter();
		return mixedInlineConverter.ConvertDataType(encodedText, InlineConverterModes.None);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tokenizer", Justification = "TODO")]
	public object ConvertData(string text, IDataType expectedDataType, InlineConverterModes tokenizerMode)
	{
		InitializeParser(text, tokenizerMode);
		InlineNode inlineNode = _parser.Parse();
		if (inlineNode is InlineEmptyNode)
		{
			return string.Empty;
		}
		if (inlineNode is InlineScalarLiteral literal)
		{
			return literal.Convert(CultureInfo.InvariantCulture, expectedDataType, tokenizerMode);
		}
		InlineTypeConverter inlineTypeConverter = new InlineTypeConverter();
		inlineNode.AcceptVisitor(inlineTypeConverter);
		if (inlineTypeConverter.HasData)
		{
			Type type = inlineTypeConverter.SpecifiedType;
			if ((object)type == null)
			{
				InlineInferredTypeConverter inlineInferredTypeConverter = new InlineInferredTypeConverter(CultureInfo.InvariantCulture, expectedDataType);
				inlineNode.AcceptVisitor(inlineInferredTypeConverter);
				type = inlineInferredTypeConverter.InferredType;
			}
			if ((object)type != null)
			{
				InlineDataConverter inlineDataConverter = new InlineDataConverter(type, CultureInfo.InvariantCulture, expectedDataType);
				inlineNode.AcceptVisitor(inlineDataConverter);
				return inlineDataConverter.Data;
			}
			throw new InlineConverterException("cannot create data from text");
		}
		return BuiltinDataType.FromType(inlineTypeConverter.SpecifiedType).CreateDefaultValue();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tokenizer", Justification = "TODO")]
	public IDataType ConvertDataType(string text, InlineConverterModes tokenizerMode)
	{
		InitializeParser(text, tokenizerMode);
		InlineNode inlineNode = _parser.Parse();
		if (inlineNode is InlineEmptyNode)
		{
			throw new InlineConverterException("cannot create type from an empty string");
		}
		InlineTypeConverter inlineTypeConverter = new InlineTypeConverter();
		inlineNode.AcceptVisitor(inlineTypeConverter);
		return BuiltinDataType.FromType(inlineTypeConverter.SpecifiedType);
	}

	public void Dispose()
	{
		_parser.Dispose();
	}
}
