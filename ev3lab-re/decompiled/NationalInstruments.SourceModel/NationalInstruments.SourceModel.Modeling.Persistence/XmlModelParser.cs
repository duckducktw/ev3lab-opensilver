using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Xml;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

public abstract class XmlModelParser : BaseModelParser
{
	private XmlReader _xmlReader;

	protected XmlReader XmlReader => _xmlReader;

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override void Initialize(object o, ModelParserOptions options)
	{
		base.Initialize(o, options);
		if (o is Stream)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			_xmlReader = XmlReader.Create((Stream)o, xmlReaderSettings);
			_xmlReader.Read();
		}
		else
		{
			if (!(o is XmlReader))
			{
				throw new ArgumentException("unsupported format", "o");
			}
			_xmlReader = (XmlReader)o;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "EndElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "XmlNodeType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "XmlReader", Justification = "TODO")]
	public sealed override ModelParserResult Parse()
	{
		try
		{
			if (_xmlReader.NodeType != XmlNodeType.Element)
			{
				throw new ModelParserException("Attempted to Parse with an XmlReader not on a start element");
			}
			string localName = _xmlReader.LocalName;
			if (OnParse())
			{
				FinishPreparations();
			}
			if (!_xmlReader.EOF)
			{
				if (_xmlReader.NodeType == XmlNodeType.EndElement)
				{
					string localName2 = _xmlReader.LocalName;
					if (localName != localName2)
					{
						throw new ModelParserException("Nested parser did not leave XmlReader on the same end element it started with");
					}
				}
				else
				{
					if (_xmlReader.NodeType != XmlNodeType.Element)
					{
						throw new ModelParserException("Nested parser did not leave XmlReader on XmlNodeType.EndElement");
					}
					string localName3 = _xmlReader.LocalName;
					if (localName != localName3)
					{
						throw new ModelParserException("Nested parser did not leave XmlReader on the same end element it started with");
					}
					if (!_xmlReader.IsEmptyElement)
					{
						throw new ModelParserException("Nested parser did not leave XmlReader on the same end element it started with");
					}
				}
			}
		}
		catch (XmlException inner)
		{
			throw new ModelParserException("Invalid format", inner);
		}
		ModelParserResult result = Result;
		FinishParse();
		return result;
	}

	protected abstract bool OnParse();

	protected bool ParseElementAttribute(Element element)
	{
		if (_xmlReader.LocalName.Equals("Name"))
		{
			if (!string.IsNullOrEmpty(_xmlReader.Value))
			{
				if (element is IQualifiedObject qualifiedObject)
				{
					qualifiedObject.Name = QualifiedName.Parse(_xmlReader.Value);
				}
				return true;
			}
		}
		else if (_xmlReader.LocalName.Equals("Facade"))
		{
			element.Facade = _xmlReader.Value;
		}
		return false;
	}

	protected bool ParseDefinitionAttribute(Definition definition)
	{
		if (_xmlReader.LocalName.Equals("OverridingModelDefinitionType"))
		{
			definition.OverridingModelDefinitionType = _xmlReader.Value;
			return true;
		}
		return false;
	}

	protected void ParseNodeAttributes(Node node, TerminalParsingPolicy policy)
	{
		ParseWireableViewModelAttributes(node, policy);
	}

	protected void ParseStructureAttributes(Structure structure, TerminalParsingPolicy policy)
	{
		if (_xmlReader.MoveToFirstAttribute())
		{
			do
			{
				ParseStructureAttribute(structure, policy);
			}
			while (_xmlReader.MoveToNextAttribute());
		}
		_xmlReader.MoveToElement();
	}

	protected bool ParseStructureAttribute(Structure structure, TerminalParsingPolicy policy)
	{
		if (_xmlReader.LocalName.Equals("AutoGrow"))
		{
			try
			{
				structure.AutoGrow = bool.Parse(_xmlReader.Value);
			}
			catch (FormatException)
			{
				structure.ReportError("FileFormat", 4, new string[0]);
				Result.ExtendedData.ReportBadValue(structure, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		return ParseWireableViewModelAttribute(structure, policy);
	}

	protected void ParseBorderNodeAttributes(BorderNode borderNode, TerminalParsingPolicy policy)
	{
		ParseWireableViewModelAttributes(borderNode, policy);
	}

	protected void ParseDiagramAttributes(Diagram diagram)
	{
		ParseWireableViewModelAttributes(diagram, TerminalParsingPolicy.NoTerminals);
	}

	protected bool ParseNodeAttribute(Node node, TerminalParsingPolicy policy)
	{
		return ParseWireableViewModelAttribute(node, policy);
	}

	protected bool ParseBorderNodeAttribute(BorderNode borderNode, TerminalParsingPolicy policy)
	{
		return ParseWireableViewModelAttribute(borderNode, policy);
	}

	protected bool ParseBorderNodeAttribute(Diagram diagram, TerminalParsingPolicy policy)
	{
		return ParseWireableViewModelAttribute(diagram, policy);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	protected void ParseWireableViewModelAttributes<T>(T wireable, TerminalParsingPolicy policy) where T : Wireable, IViewElement
	{
		if (_xmlReader.MoveToFirstAttribute())
		{
			do
			{
				ParseWireableViewModelAttribute(wireable, policy);
			}
			while (_xmlReader.MoveToNextAttribute());
		}
		_xmlReader.MoveToElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	protected bool ParseWireableViewModelAttribute<T>(T wireable, TerminalParsingPolicy policy) where T : Wireable, IViewElement
	{
		if (ParseWireableAttribute(wireable, policy))
		{
			return true;
		}
		if (ParseViewElementAttribute(wireable))
		{
			return true;
		}
		return false;
	}

	protected bool ParseConnectableAttribute(Connectable connectable)
	{
		if (ParseElementAttribute(connectable))
		{
			return true;
		}
		if (_xmlReader.LocalName.Equals("ID"))
		{
			Result.ExtendedData.ReportUnknownName(connectable, _xmlReader.LocalName, _xmlReader.Value);
			return false;
		}
		if (_xmlReader.LocalName.Equals("Id"))
		{
			try
			{
				connectable.Identifier = ParseIdentifier(_xmlReader.Value);
			}
			catch (InvalidTokenException)
			{
				connectable.ReportError("FileFormat", 9, new string[0]);
				Result.ExtendedData.ReportBadValue(connectable, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	protected bool ParseWireableAttribute(Wireable wireable, TerminalParsingPolicy policy)
	{
		if (ParseConnectableAttribute(wireable))
		{
			return true;
		}
		if (_xmlReader.LocalName.Equals("Terminals"))
		{
			try
			{
				List<TerminalConnection> list = ParseTerminalConnections(_xmlReader.Value);
				foreach (TerminalConnection item2 in list)
				{
					WireableTerminal terminal = null;
					if (!wireable.TryGetWireableTerminal(item2.TerminalId, out terminal))
					{
						if (policy == TerminalParsingPolicy.Create)
						{
							terminal = MakeTerminal(wireable, item2.TerminalId);
						}
						else
						{
							Message item = wireable.ReportError("FileFormat", 1, item2.TerminalId);
							Result.Messages.Add(item);
						}
					}
					if (terminal != null && !string.IsNullOrEmpty(item2.WireId))
					{
						PrepareWireableTerminal(item2.WireId, terminal);
					}
				}
			}
			catch (InvalidTokenException ex)
			{
				Result.ExtendedData.ReportBadValue(wireable, _xmlReader.LocalName, _xmlReader.Value);
				wireable.ReportError("FileFormat", 2, ex.Message);
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected List<TerminalConnection> ParseTerminalConnections(string terminalConnectionText)
	{
		using MixedInlineTokenizer mixedInlineTokenizer = new MixedInlineTokenizer(terminalConnectionText);
		List<TerminalConnection> list = new List<TerminalConnection>();
		while (true)
		{
			list.Add(ParseTerminalConnection(mixedInlineTokenizer));
			InlineToken inlineToken = mixedInlineTokenizer.PeekToken();
			if (inlineToken.TokenType == InlineTokenType.EndOfStream)
			{
				return list;
			}
			if (inlineToken.TokenType != InlineTokenType.Comma)
			{
				break;
			}
			mixedInlineTokenizer.EatToken();
		}
		throw new InvalidTokenException("expected comma");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TerminalConnection ParseTerminalConnection(MixedInlineTokenizer tokenizer)
	{
		InlineToken token = tokenizer.ReadToken();
		if (!IsValidConnectableIdentifier(token))
		{
			throw new InvalidTokenException("expected identifier");
		}
		if (tokenizer.PeekToken().TokenType == InlineTokenType.Equals)
		{
			tokenizer.EatToken();
			InlineToken token2 = tokenizer.ReadToken();
			if (!IsValidConnectableIdentifier(token2))
			{
				throw new InvalidTokenException("expected identifier");
			}
			TerminalConnection terminalConnection = new TerminalConnection();
			terminalConnection.TerminalId = token.Text;
			terminalConnection.WireId = token2.Text;
			return terminalConnection;
		}
		TerminalConnection terminalConnection2 = new TerminalConnection();
		terminalConnection2.TerminalId = token.Text;
		terminalConnection2.WireId = string.Empty;
		return terminalConnection2;
	}

	protected bool ParseViewElementAttribute(IViewElement viewElement)
	{
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		if (_xmlReader.LocalName.Equals("Left") || _xmlReader.LocalName.Equals("X"))
		{
			if (double.TryParse(_xmlReader.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				viewElement.Left = result;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 13, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Top") || _xmlReader.LocalName.Equals("Y"))
		{
			if (double.TryParse(_xmlReader.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				viewElement.Top = result2;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 14, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Width"))
		{
			if (double.TryParse(_xmlReader.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
			{
				viewElement.Width = result3;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 16, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Height"))
		{
			if (double.TryParse(_xmlReader.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
			{
				viewElement.Height = result4;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 17, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("TopLeft"))
		{
			Point result5 = default;
			if (XmlModelParserHelpers.TryParsePointXml(_xmlReader.Value, out result5))
			{
				viewElement.Left = result5.X;
				viewElement.Top = result5.Y;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 15, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Size"))
		{
			Size result6 = default;
			if (XmlModelParserHelpers.TryParseSizeXml(_xmlReader.Value, out result6))
			{
				viewElement.Width = result6.Width;
				viewElement.Height = result6.Height;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 18, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Bounds"))
		{
			Rect result7 = default;
			if (XmlModelParserHelpers.TryParseRectXml(_xmlReader.Value, out result7))
			{
				viewElement.Left = result7.Left;
				viewElement.Top = result7.Top;
				viewElement.Width = result7.Width;
				viewElement.Height = result7.Height;
			}
			else
			{
				viewElement.LogicalModel.ReportError("FileFormat", 19, new string[0]);
				Result.ExtendedData.ReportBadValue((Content)viewElement.LogicalModel, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Template"))
		{
			viewElement.Template = _xmlReader.Value;
			return true;
		}
		return false;
	}

	protected void ParseVerticalGrowNodeAttributes<T>(T growNode) where T : Node, IVerticalGrowNode
	{
		if (_xmlReader.MoveToFirstAttribute())
		{
			do
			{
				ParseVerticalGrowNodeAttribute(growNode);
			}
			while (_xmlReader.MoveToNextAttribute());
		}
		ParseNodeAttributes(growNode, TerminalParsingPolicy.FindExisting);
		_xmlReader.SkipToEnd();
	}

	protected bool ParseVerticalGrowNodeAttribute<T>(T growNode) where T : Node, IVerticalGrowNode
	{
		if (_xmlReader.LocalName.Equals("VerticalChunkCount") || _xmlReader.LocalName.Equals("ChunkCount"))
		{
			if (int.TryParse(_xmlReader.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				growNode.SetVerticalChunkCount(result, GrowNodeResizeDirection.Bottom);
			}
			else if (growNode != null)
			{
				growNode.ReportError("FileFormat", 23, new string[0]);
				Result.ExtendedData.ReportBadValue(growNode, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Reuse")]
	protected TTerminalType ParseWireableTerminal<TTerminalType>(string name) where TTerminalType : WireableTerminal, new()
	{
		return ParseWireableTerminal<TTerminalType>(name, useUnattachedRecruiter: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Reuse")]
	protected TTerminalType ParseWireableTerminal<TTerminalType>(string name, bool useUnattachedRecruiter) where TTerminalType : WireableTerminal, new()
	{
		TTerminalType val = new TTerminalType
		{
			UseUnattachedRecruiter = useUnattachedRecruiter
		};
		ParseWireableTerminalAttributes(val);
		if (string.IsNullOrEmpty(val.Name))
		{
			string identifier = val.Identifier;
			val.Name = identifier;
		}
		_xmlReader.SkipToEnd();
		return val;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	protected void ParseWireableTerminalAttributes(WireableTerminal terminal)
	{
		if (_xmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (!ParseWireableTerminalAttribute(terminal))
				{
					Result.ExtendedData.ReportUnknownName(terminal, _xmlReader.LocalName, _xmlReader.Value);
				}
			}
			while (_xmlReader.MoveToNextAttribute());
		}
		_xmlReader.MoveToElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	protected bool ParseWireableTerminalAttribute(WireableTerminal terminal)
	{
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		if (_xmlReader.LocalName.Equals("Description"))
		{
			Result.ExtendedData.ReportUnknownName(terminal, _xmlReader.LocalName, _xmlReader.Value);
			return true;
		}
		if (_xmlReader.LocalName.Equals("Id"))
		{
			try
			{
				terminal.Identifier = ParseIdentifier(_xmlReader.Value);
			}
			catch (InvalidTokenException ex)
			{
				terminal.ReportError("FileFormat", 9, ex.Message);
				Result.ExtendedData.ReportBadValue(terminal, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Name"))
		{
			terminal.Name = _xmlReader.Value;
			return true;
		}
		if (_xmlReader.LocalName.Equals("DataType"))
		{
			terminal.DataType = ParseDataType(_xmlReader.Value);
			return true;
		}
		if (_xmlReader.LocalName.Equals("Direction"))
		{
			try
			{
				terminal.Direction = (Direction)Enum.Parse(typeof(Direction), _xmlReader.Value, ignoreCase: true);
			}
			catch (ArgumentException)
			{
				terminal.ReportError("FileFormat", 10, new string[0]);
				Result.ExtendedData.ReportBadValue(terminal, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Wire"))
		{
			try
			{
				string wireID = ParseIdentifier(_xmlReader.Value);
				PrepareWireableTerminal(wireID, terminal);
			}
			catch (InvalidTokenException ex3)
			{
				terminal.ReportError("FileFormat", 9, ex3.Message);
				Result.ExtendedData.ReportBadValue(terminal, _xmlReader.LocalName, _xmlReader.Value);
			}
			return true;
		}
		if (_xmlReader.LocalName.Equals("Hotspot"))
		{
			Point result = default;
			if (XmlModelParserHelpers.TryParsePointXml(_xmlReader.Value, out result))
			{
				terminal.RelativeHotspotX = result.X;
				terminal.RelativeHotspotY = result.Y;
			}
			else
			{
				terminal.ReportError("FileFormat", 12, new string[0]);
				Result.ExtendedData.ReportBadValue(terminal, _xmlReader.Name, _xmlReader.Value);
			}
			return true;
		}
		if (ParseViewElementAttribute(terminal))
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Reuse")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	protected TWireType ParseWire<TWireType>(string name) where TWireType : Wire, new()
	{
		TWireType val = new TWireType();
		List<WireDescriptionOperation> jointActions = new List<WireDescriptionOperation>();
		while (_xmlReader.MoveToNextAttribute())
		{
			if (!ParseConnectableAttribute(val) && _xmlReader.LocalName.Equals("Joints"))
			{
				try
				{
					jointActions = ParseJoints(_xmlReader.Value);
				}
				catch (InvalidTokenException ex)
				{
					val.ReportError("FileFormat", 20, ex.Message);
					Result.ExtendedData.ReportBadValue(val, _xmlReader.LocalName, _xmlReader.Value);
				}
			}
		}
		PrepareWire(val, jointActions);
		_xmlReader.MoveToElement();
		_xmlReader.SkipToEnd();
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "Notsurewhyrulethinkstokenizerisnotdisposed")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static List<WireDescriptionOperation> ParseJoints(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new InvalidTokenException("joints cannot be empty");
		}
		using MixedInlineTokenizer mixedInlineTokenizer = new MixedInlineTokenizer(value);
		List<WireDescriptionOperation> list = new List<WireDescriptionOperation>();
		while (true)
		{
			InlineToken inlineToken = mixedInlineTokenizer.ReadToken();
			if (inlineToken.TokenType == InlineTokenType.EndOfStream)
			{
				return list;
			}
			if (inlineToken.TokenType != InlineTokenType.Identifier)
			{
				break;
			}
			switch (inlineToken.Text[0])
			{
			case 'v':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token8 = mixedInlineTokenizer.ReadToken();
				if (!IsNumberToken(token8))
				{
					throw new InvalidTokenException("expected number after 'v'");
				}
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				double value4 = double.Parse(token8.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(WireDescriptionOpcode.RelativeVerticalMove, value4));
				break;
			}
			case 'V':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token2 = mixedInlineTokenizer.ReadToken();
				if (!IsNumberToken(token2))
				{
					throw new InvalidTokenException("expected number after 'V'");
				}
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				double value2 = double.Parse(token2.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(WireDescriptionOpcode.AbsoluteVerticalMove, value2));
				break;
			}
			case 'h':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token9 = mixedInlineTokenizer.ReadToken();
				if (!IsNumberToken(token9))
				{
					throw new InvalidTokenException("expected number after 'h'");
				}
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				double value5 = double.Parse(token9.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(WireDescriptionOpcode.RelativeHorizontalMove, value5));
				break;
			}
			case 'H':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token3 = mixedInlineTokenizer.ReadToken();
				if (!IsNumberToken(token3))
				{
					throw new InvalidTokenException("expected number after 'H'");
				}
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				double value3 = double.Parse(token3.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(WireDescriptionOpcode.AbsoluteHorizontalMove, value3));
				break;
			}
			case 'm':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token6 = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.Comma);
				InlineToken token7 = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				if (!IsNumberToken(token6) || !IsNumberToken(token7))
				{
					throw new InvalidTokenException("expected number after 'm'");
				}
				double x = double.Parse(token6.Text, CultureInfo.InvariantCulture);
				double y = double.Parse(token7.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(WireDescriptionOpcode.RelativeMove, x, y));
				break;
			}
			case 'M':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token10 = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.Comma);
				InlineToken token11 = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				if (!IsNumberToken(token10) || !IsNumberToken(token11))
				{
					throw new InvalidTokenException("expected number after 'M'");
				}
				double x2 = double.Parse(token10.Text, CultureInfo.InvariantCulture);
				double y2 = double.Parse(token11.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(WireDescriptionOpcode.AbsoluteMove, x2, y2));
				break;
			}
			case 'N':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token4 = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.Colon);
				InlineToken token5 = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				if (!IsValidConnectableIdentifier(token4) || !IsValidConnectableIdentifier(token5))
				{
					throw new InvalidTokenException("expected identifiers");
				}
				list.Add(new WireDescriptionOperation(token4.Text, token5.Text));
				break;
			}
			case 'B':
			{
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisBegin);
				InlineToken token = mixedInlineTokenizer.ReadToken();
				mixedInlineTokenizer.EatToken(InlineTokenType.ParenthesisEnd);
				if (!IsNumberToken(token))
				{
					throw new InvalidTokenException("expected integer");
				}
				int branch = int.Parse(token.Text, CultureInfo.InvariantCulture);
				list.Add(new WireDescriptionOperation(branch));
				break;
			}
			default:
				throw new InvalidTokenException("unknown joint operation");
			}
		}
		throw new InvalidTokenException("expected action identifier");
	}

	private static bool IsNumberToken(InlineToken token)
	{
		switch (token.TokenType)
		{
		case InlineTokenType.Invalid:
		case InlineTokenType.AngleBracketBegin:
		case InlineTokenType.AngleBracketEnd:
		case InlineTokenType.Backquote:
		case InlineTokenType.Colon:
		case InlineTokenType.Comma:
		case InlineTokenType.CurlyBracketBegin:
		case InlineTokenType.CurlyBracketEnd:
		case InlineTokenType.EndOfStream:
		case InlineTokenType.Equals:
		case InlineTokenType.Identifier:
		case InlineTokenType.LiteralCharacter:
			return false;
		case InlineTokenType.LiteralDouble:
		case InlineTokenType.LiteralFalse:
		case InlineTokenType.LiteralFloat:
		case InlineTokenType.LiteralHexInteger:
		case InlineTokenType.LiteralInteger:
		case InlineTokenType.LiteralLong:
		case InlineTokenType.LiteralShort:
			return true;
		default:
			return false;
		}
	}

	private static WireableTerminal MakeTerminal(Wireable wireable, string terminalId)
	{
		WireableTerminal wireableTerminal = (WireableTerminal)wireable.CreateTerminal(terminalId);
		wireable.Terminals.Add(wireableTerminal);
		return wireableTerminal;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected IDataType ParseDataType(string value)
	{
		return MixedInlineConverter.ToDataType(value);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected string ParseIdentifier(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidTokenException("empty identifier");
		}
		using MixedInlineTokenizer mixedInlineTokenizer = new MixedInlineTokenizer(text);
		InlineToken token = mixedInlineTokenizer.ReadToken();
		if (!IsValidConnectableIdentifier(token))
		{
			throw new InvalidTokenException("expected an identifier");
		}
		if (mixedInlineTokenizer.PeekTokenType() != InlineTokenType.EndOfStream)
		{
			throw new InvalidTokenException("expected a single identifier");
		}
		return token.Text;
	}

	private static bool IsValidConnectableIdentifier(InlineToken token)
	{
		if (token.TokenType != InlineTokenType.LiteralFalse && token.TokenType != InlineTokenType.LiteralTrue)
		{
			return token.TokenType == InlineTokenType.Identifier;
		}
		return true;
	}
}
