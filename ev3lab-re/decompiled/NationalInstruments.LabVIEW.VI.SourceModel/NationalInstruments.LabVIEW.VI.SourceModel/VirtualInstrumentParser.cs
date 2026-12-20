using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Modeling;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export(typeof(IModelParser))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/VirtualInstrument.xsd")]
public class VirtualInstrumentParser : XmlModelParser
{
	private delegate Element SingleElementParser();

	private Dictionary<string, SingleElementParser> _allParsers;

	private Dictionary<string, SingleElementParser> _diagramChildParser;

	private string _loadedFromVersionString;

	private XmlReader _cachedReader;

	private ModelParserOptions _options;

	private static readonly Version _x3GlobalRefactorVersion = new Version(1, 0, 2, 1);

	private static readonly Version _x3ProjectNamespaceRemovedFromMethodCallTargetVersion = new Version(1, 0, 2, 8);

	[Import]
	public ICompositionHost Host { get; set; }

	[Import(AllowDefault = true)]
	public IProjectImportDependencyRedirector ProjectImportDependencyRedirector { get; set; }

	public VirtualInstrumentParser()
	{
		_allParsers = new Dictionary<string, SingleElementParser>();
		_allParsers.Add("VirtualInstrument", ParseVirtualInstrument);
		_allParsers.Add("DataItem", ParseDataItem);
		_allParsers.Add("InterruptsToListenForDataItem", ParseInterruptsToListenForDataItem);
		_allParsers.Add("FrontPanel", ParseFrontPanel);
		_allParsers.Add("BlockDiagram", ParseBlockDiagram);
		_allParsers.Add("Icon", ParseIcon);
		_allParsers.Add("NoStructure.Case", ParseCaseStructureCase<CaseDiagram>);
		_allParsers.Add("NoStructure.ConfigurableCase", ParseCaseStructureCase<ConfigurableCaseDiagram>);
		_allParsers.Add("FlatSequence.Frame", ParseFlatSequenceFrame);
		InitializeDiagramChildParsers(_allParsers);
		_diagramChildParser = new Dictionary<string, SingleElementParser>();
		InitializeDiagramChildParsers(_diagramChildParser);
	}

	public override void Initialize(object o, ModelParserOptions options)
	{
		_options = options;
		base.Initialize(o, options);
	}

	private void InitializeDiagramChildParsers(Dictionary<string, SingleElementParser> handlers)
	{
		handlers.Add("CaseStructure", ParseCaseStructure);
		handlers.Add("ConfigurableCaseStructure", ParseConfigurableCaseStructure);
		handlers.Add("ConfigurableFlatCaseStructure", ParseConfigurableFlatCaseStructure);
		handlers.Add("ForLoop", ParseForLoop);
		handlers.Add("WhileLoop", ParseWhileLoop);
		handlers.Add("ConfigurableWhileLoop", ParseConfigurableWhileLoop);
		handlers.Add("FlatSequence", ParseFlatSequence);
		handlers.Add("DataAccessor", ParseDataAccessor);
		handlers.Add("Literal", ParseLiteral);
		handlers.Add("Wire", ParseWire);
		handlers.Add("MethodCall", ParseMethodCall);
		handlers.Add("WaitMs", ParseNode<WaitMs>);
		handlers.Add("ConfigurableMethodCall", ParseConfigurableMethodCall);
		handlers.Add("PairedConfigurableMethodCall", ParsePairedConfigurableMethodCall);
		handlers.Add("SequenceNode", ParseSequenceNode);
		handlers.Add("ConfigurableMegaAccessor", ParseConfigurableMegaAccessor);
		handlers.Add("ConfigurableWaitFor", ParseConfigurableWaitFor);
		handlers.Add("ConfigurableGlobal", ParseConfigurableGlobal);
		handlers.Add("StartBlock", ParseStartBlock);
		handlers.Add("ArrayToMatrix", ParseNode<ArrayToMatrix>);
		handlers.Add("MatrixToArray", ParseNode<MatrixToArray>);
		handlers.Add("ToMoreSpecificClass", ParseNode<ToMoreSpecificClass>);
		handlers.Add("ArrayIndex", ParseRankAdaptiveVerticalGrowNode<ArrayIndex>);
		handlers.Add("ReplaceArraySubset", ParseRankAdaptiveVerticalGrowNode<ReplaceArraySubset>);
		handlers.Add("InsertIntoArray", ParseRankAdaptiveVerticalGrowNode<InsertIntoArray>);
		handlers.Add("InitializeArray", ParseVerticalGrowNode<InitializeArray>);
		handlers.Add("BuildArray", ParseBuildArray);
		handlers.Add("ReshapeArray", ParseVerticalGrowNode<ReshapeArray>);
		handlers.Add("InterleaveArray", ParseVerticalGrowNode<InterleaveArray>);
		handlers.Add("DecimateArray", ParseVerticalGrowNode<DecimateArray>);
		handlers.Add("DeleteFromArray", ParseRankAdaptiveNode<DeleteFromArray>);
		handlers.Add("ArraySubset", ParseRankAdaptiveNode<ArraySubset>);
		handlers.Add("ArrayLiteral", ParseArrayLiteral);
		handlers.Add("Bundle", ParseVerticalGrowNode<Bundle>);
		handlers.Add("Unbundle", ParseVerticalGrowNode<Unbundle>);
		handlers.Add("FormatIntoString", ParseVerticalGrowNode<FormatIntoString>);
		handlers.Add("ScanFromString", ParseVerticalGrowNode<ScanFromString>);
		handlers.Add("ScanValue", ParseNode<ScanValue>);
		handlers.Add("ConcatenateStrings", ParseVerticalGrowNode<ConcatenateStrings>);
		handlers.Add("Comment", ParseComment);
		handlers.Add("IsEqual", ParseNodeWithComparisonModeProperty<IsEqual>);
		handlers.Add("IsNotEqual", ParseNodeWithComparisonModeProperty<IsNotEqual>);
		handlers.Add("IsGreater", ParseNodeWithComparisonModeProperty<IsGreater>);
		handlers.Add("IsLess", ParseNodeWithComparisonModeProperty<IsLess>);
		handlers.Add("IsGreaterOrEqual", ParseNodeWithComparisonModeProperty<IsGreaterOrEqual>);
		handlers.Add("IsLessOrEqual", ParseNodeWithComparisonModeProperty<IsLessOrEqual>);
		handlers.Add("MaxAndMin", ParseNodeWithComparisonModeProperty<MaxAndMin>);
		handlers.Add("InRangeAndCoerce", ParseNodeWithComparisonModeProperty<InRangeAndCoerce>);
		handlers.Add("JoinNumbers", ParseNode<JoinNumbers>);
		handlers.Add("SplitNumber", ParseNode<SplitNumber>);
		FieldInfo[] fields = typeof(PrimitiveKind).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!handlers.ContainsKey(fieldInfo.Name))
			{
				handlers.Add(fieldInfo.Name, ParsePrimitive);
			}
		}
	}

	protected override bool OnParse()
	{
		_cachedReader = XmlReader;
		if (_cachedReader.NodeType == XmlNodeType.Element && _allParsers.ContainsKey(_cachedReader.LocalName))
		{
			SingleElementParser singleElementParser = _allParsers[_cachedReader.LocalName];
			Result.RootElement = singleElementParser();
			return true;
		}
		return false;
	}

	private bool IsDiagramChild(string name, string ns)
	{
		if (_diagramChildParser.ContainsKey(name))
		{
			return true;
		}
		if (ns != "http://www.ni.com/VirtualInstrument.xsd" && IsParseable(ns))
		{
			return true;
		}
		return false;
	}

	private VirtualInstrument ParseVirtualInstrument()
	{
		VirtualInstrument virtualInstrument = Host.CreateInstance<VirtualInstrument>();
		virtualInstrument.LoadedFromVersionString = string.Empty;
		virtualInstrument.Description = VirtualInstrument.DefaultDescription;
		if (!string.IsNullOrEmpty(_options.Name))
		{
			virtualInstrument.Name = new QualifiedName(_options.Name);
		}
		else
		{
			virtualInstrument.Name = new QualifiedName("Default");
		}
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (ParseDefinitionAttribute(virtualInstrument))
				{
					continue;
				}
				if (_cachedReader.LocalName.Equals("IconName"))
				{
					virtualInstrument.IconName = QualifiedName.Parse(_cachedReader.Value);
				}
				else if (_cachedReader.LocalName.Equals("GeometryName"))
				{
					virtualInstrument.GeometryName = QualifiedName.Parse(_cachedReader.Value);
				}
				else if (_cachedReader.LocalName.Equals("IsTopLevel"))
				{
					bool result = false;
					if (bool.TryParse(_cachedReader.Value, out result))
					{
						virtualInstrument.IsTopLevel = result;
					}
				}
				else if (_cachedReader.LocalName.Equals("IsReentrant"))
				{
					bool result2 = false;
					if (bool.TryParse(_cachedReader.Value, out result2))
					{
						virtualInstrument.IsReentrant = result2;
					}
				}
				else if (_cachedReader.LocalName.Equals("Description"))
				{
					virtualInstrument.Description = _cachedReader.Value;
				}
				else if (_cachedReader.LocalName.Equals("Version"))
				{
					virtualInstrument.LoadedFromVersionString = _cachedReader.Value;
					_loadedFromVersionString = _cachedReader.Value;
				}
				else
				{
					Result.ExtendedData.ReportUnknownName(virtualInstrument, _cachedReader.LocalName, _cachedReader.Value);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read())
			{
				if (_cachedReader.NodeType == XmlNodeType.EndElement)
				{
					virtualInstrument.UpdateSignature();
					_loadedFromVersionString = null;
					return virtualInstrument;
				}
				if (_cachedReader.LocalName.Equals("DataItem"))
				{
					virtualInstrument.DataItems.Add(ParseDataItem());
				}
				else if (_cachedReader.LocalName.Equals("InterruptsToListenForDataItem"))
				{
					virtualInstrument.DataItems.Add(ParseInterruptsToListenForDataItem());
				}
				else if (_cachedReader.LocalName.Equals("FrontPanel"))
				{
					virtualInstrument.TypelessFrontPanel = ParseFrontPanelTypeless();
				}
				else if (_cachedReader.LocalName.Equals("BlockDiagram"))
				{
					virtualInstrument.BlockDiagram = ParseBlockDiagram();
				}
				else if (_cachedReader.LocalName.Equals("Icon"))
				{
					virtualInstrument.TypelessIcon = ParseIconTypeless();
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		_loadedFromVersionString = null;
		return virtualInstrument;
	}

	private FrontPanel ParseFrontPanel()
	{
		FrontPanel frontPanel = Host.GetExportedValue<XamlElementFactory>().FromType(typeof(FrontPanelCanvas), createProxiedObject: false, new object[0]) as FrontPanel;
		if (!_cachedReader.IsEmptyElement)
		{
			_cachedReader.Read();
			if (_cachedReader.NodeType != XmlNodeType.EndElement)
			{
				frontPanel.OriginalXaml = _cachedReader.ReadOuterXml();
				while (_cachedReader.NodeType != XmlNodeType.EndElement && _cachedReader.LocalName != "FrontPanel")
				{
					_cachedReader.SkipToEnd();
					_cachedReader.Read();
				}
				frontPanel.Options = Options;
				if (Options.LoadingLevel != ModelLoadingLevel.Lazy)
				{
					frontPanel.LoadFromXaml();
				}
			}
		}
		return frontPanel;
	}

	private TypelessXamlElement ParseFrontPanelTypeless()
	{
		TypelessXamlElement result = null;
		if (!_cachedReader.IsEmptyElement)
		{
			_cachedReader.Read();
			if (_cachedReader.NodeType != XmlNodeType.EndElement)
			{
				TypelessXamlModelParser typelessXamlModelParser = Host.CompositionContainer.CreateInstance<TypelessXamlModelParser>();
				typelessXamlModelParser.Initialize(_cachedReader);
				result = typelessXamlModelParser.Parse();
				_cachedReader.SkipToEnd();
				while (_cachedReader.NodeType != XmlNodeType.EndElement && _cachedReader.LocalName != "FrontPanel")
				{
					_cachedReader.SkipToEnd();
					_cachedReader.Read();
				}
			}
		}
		return result;
	}

	private TypelessXamlElement ParseIconTypeless()
	{
		TypelessXamlElement result = null;
		if (!_cachedReader.IsEmptyElement)
		{
			_cachedReader.Read();
			if (_cachedReader.NodeType != XmlNodeType.EndElement)
			{
				TypelessXamlModelParser typelessXamlModelParser = Host.CompositionContainer.CreateInstance<TypelessXamlModelParser>();
				typelessXamlModelParser.Initialize(_cachedReader);
				result = typelessXamlModelParser.Parse();
				_cachedReader.SkipToEnd();
				while (_cachedReader.NodeType != XmlNodeType.EndElement && _cachedReader.LocalName != "Icon")
				{
					_cachedReader.SkipToEnd();
					_cachedReader.Read();
				}
			}
		}
		return result;
	}

	private BlockDiagram ParseBlockDiagram()
	{
		BlockDiagram blockDiagram = NewContent<BlockDiagram>();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read())
			{
				if (_cachedReader.NodeType == XmlNodeType.EndElement)
				{
					return blockDiagram;
				}
				if (_cachedReader.NodeType == XmlNodeType.Element && IsDiagramChild(_cachedReader.LocalName, _cachedReader.NamespaceURI))
				{
					blockDiagram.Children.Add(ParseDiagramChild());
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		return blockDiagram;
	}

	private Icon ParseIcon()
	{
		Icon icon = NewContent<Icon>();
		icon.InitIconCanvas(Host);
		if (!_cachedReader.IsEmptyElement)
		{
			_cachedReader.Read();
			if (_cachedReader.NodeType != XmlNodeType.EndElement)
			{
				icon.DesignTimeXaml = _cachedReader.ReadOuterXml();
				while (_cachedReader.NodeType != XmlNodeType.EndElement && _cachedReader.LocalName != "Icon")
				{
					_cachedReader.SkipToEnd();
					_cachedReader.Read();
				}
			}
			icon.IsDefault = false;
		}
		return icon;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private DataItem ParseDataItem()
	{
		return ParseDataItemCore<DataItem>();
	}

	private InterruptsToListenForDataItem ParseInterruptsToListenForDataItem()
	{
		return ParseDataItemCore<InterruptsToListenForDataItem>();
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private T ParseDataItemCore<T>() where T : DataItem, new()
	{
		T val = NewContent<T>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (_cachedReader.LocalName.Equals("Name"))
				{
					QualifiedName name = QualifiedName.Parse(_cachedReader.Value);
					val.Name = name;
				}
				else if (_cachedReader.LocalName.Equals("DataType"))
				{
					string value = _cachedReader.Value;
					if (string.CompareOrdinal(_cachedReader.Value, "NationalInstruments:Controls:LatchedState") == 0)
					{
						value = "NationalInstruments:LabVIEW:VI:SourceModel:LatchedState";
					}
					IDataType dataType = ParseDataType(value);
					val.DataType = dataType;
					HandleDataItemLatchedState(val);
				}
				else if (_cachedReader.LocalName.Equals("CallUsage"))
				{
					try
					{
						ParameterCallUsage callUsage = (ParameterCallUsage)Enum.Parse(typeof(ParameterCallUsage), _cachedReader.Value, ignoreCase: true);
						val.CallUsage = callUsage;
					}
					catch (ArgumentException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("CallIndex"))
				{
					int result = -1;
					if (int.TryParse(_cachedReader.Value, out result))
					{
						int callIndex = result;
						val.CallIndex = callIndex;
					}
				}
				else if (_cachedReader.LocalName.Equals("CallDirection"))
				{
					try
					{
						ParameterCallDirection callDirection = (ParameterCallDirection)Enum.Parse(typeof(ParameterCallDirection), _cachedReader.Value, ignoreCase: true);
						val.CallDirection = callDirection;
					}
					catch (ArgumentException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("BufferSize"))
				{
					int result2 = 0;
					if (int.TryParse(_cachedReader.Value, out result2) && result2 > 1)
					{
						int bufferSize = result2;
						val.BufferSize = bufferSize;
					}
				}
				else if (_cachedReader.LocalName.Equals("AdaptToDiagramType"))
				{
					try
					{
						bool adaptToDiagramType = bool.Parse(_cachedReader.Value);
						val.AdaptToDiagramType = adaptToDiagramType;
					}
					catch (FormatException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("IsLatched"))
				{
					try
					{
						bool isLatched = bool.Parse(_cachedReader.Value);
						val.IsLatched = isLatched;
					}
					catch (FormatException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("IsSelfSustaining"))
				{
					try
					{
						bool isSelfSustaining = bool.Parse(_cachedReader.Value);
						val.IsSelfSustaining = isSelfSustaining;
					}
					catch (FormatException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("DefaultValue"))
				{
					try
					{
						if (val.DataType.IsArray || (object)val.DataType.CompiledType == typeof(Error))
						{
							object defaultValue = ConverterUtilities.ToData(_cachedReader.Value, null, InlineConverterModes.InterpretNumericIdentifiers);
							val.DefaultValue = defaultValue;
						}
						else if (val.DataType.IsPrimitive)
						{
							object? defaultValue2 = Convert.ChangeType(_cachedReader.Value, val.DataType.CompiledType, CultureInfo.InvariantCulture);
							val.DefaultValue = defaultValue2;
						}
						else if (Host.CheckAccess())
						{
							TypelessToPureModelVisitor exportedValue = Host.CompositionContainer.GetExportedValue<TypelessToPureModelVisitor>();
							object obj = exportedValue.ConvertValue(_cachedReader.Value, val.DataType.CompiledType);
							if (obj != null)
							{
								val.DefaultValue = obj;
							}
						}
						else
						{
							DataItemDefaultValueInfo defaultValueForDeferredLoad = new DataItemDefaultValueInfo
							{
								Format = DataItemDefaultValueFormat.Inline,
								ValueString = _cachedReader.Value
							};
							val.DefaultValueForDeferredLoad = defaultValueForDeferredLoad;
						}
					}
					catch (FormatException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("CurrentValue"))
				{
					try
					{
						if (val.DataType.IsArray || (object)val.DataType.CompiledType == typeof(Error))
						{
							object currentValue = ConverterUtilities.ToData(_cachedReader.Value, null, InlineConverterModes.InterpretNumericIdentifiers);
							val.CurrentValue = currentValue;
						}
						else if (val.DataType.IsPrimitive)
						{
							object? currentValue2 = Convert.ChangeType(_cachedReader.Value, val.DataType.CompiledType, CultureInfo.InvariantCulture);
							val.CurrentValue = currentValue2;
						}
						else if (Host.CheckAccess())
						{
							TypelessToPureModelVisitor exportedValue2 = Host.CompositionContainer.GetExportedValue<TypelessToPureModelVisitor>();
							object obj2 = exportedValue2.ConvertValue(_cachedReader.Value, val.DataType.CompiledType);
							if (obj2 != null)
							{
								val.CurrentValue = obj2;
							}
						}
					}
					catch (FormatException)
					{
					}
				}
				else if (_cachedReader.LocalName.Equals("DefaultTerminalDirection"))
				{
					try
					{
						Direction defaultTerminalDirection = (Direction)Enum.Parse(typeof(Direction), _cachedReader.Value, ignoreCase: true);
						val.DefaultTerminalDirection = defaultTerminalDirection;
					}
					catch (FormatException)
					{
					}
				}
				else
				{
					Result.ExtendedData.ReportUnknownName(val, _cachedReader.LocalName, _cachedReader.Value);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals("DefaultValue"))
				{
					_cachedReader.Read();
					string text = _cachedReader.ReadOuterXml();
					if (Host.CheckAccess())
					{
						object obj3 = XamlReader.Load(text);
						if (val.CurrentValue == null)
						{
							object currentValue3;
							object defaultValue3 = (currentValue3 = obj3);
							val.DefaultValue = defaultValue3;
							val.CurrentValue = currentValue3;
						}
						else
						{
							val.DefaultValue = obj3;
						}
					}
					else
					{
						DataItemDefaultValueInfo defaultValueForDeferredLoad2 = new DataItemDefaultValueInfo
						{
							Format = DataItemDefaultValueFormat.NestedXaml,
							ValueString = text
						};
						val.DefaultValueForDeferredLoad = defaultValueForDeferredLoad2;
						val.DefaultValue = null;
					}
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		if (val.CurrentValue == null)
		{
			object defaultValue4 = val.DefaultValue;
			val.CurrentValue = defaultValue4;
		}
		return val;
	}

	[Obsolete]
	private static void HandleDataItemLatchedState(DataItem newDataItem)
	{
		IDataType dataType = BuiltinDataType.FromType(typeof(LatchedState));
		if (newDataItem.DataType == dataType)
		{
			newDataItem.DataType = BuiltinDataType.Boolean;
			newDataItem.IsLatched = true;
		}
		else if (newDataItem.DataType.IsArray && newDataItem.DataType.GetElementType() == dataType)
		{
			newDataItem.DataType = BuiltinDataType.Boolean.MakeArrayDataType(newDataItem.DataType.GetArrayRank());
		}
	}

	private Element ParseDiagramChild()
	{
		if (_diagramChildParser.TryGetValue(_cachedReader.LocalName, out var value))
		{
			return value();
		}
		IModelParser modelParser = CreateParser(_cachedReader.NamespaceURI);
		modelParser.Initialize(_cachedReader, Options);
		ModelParserResult modelParserResult = modelParser.Parse();
		Result.Merge(modelParserResult);
		return modelParserResult.RootElement;
	}

	private ForLoop ParseForLoop()
	{
		return ParseLoop<ForLoop>("ForLoop");
	}

	private WhileLoop ParseWhileLoop()
	{
		return ParseLoop<WhileLoop>("WhileLoop");
	}

	private WhileLoop ParseConfigurableWhileLoop()
	{
		return ParseLoop<ConfigurableWhileLoop>("ConfigurableWhileLoop");
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private LoopType ParseLoop<LoopType>(string name) where LoopType : Loop, new()
	{
		LoopType val = NewContent<LoopType>();
		List<BorderNode> list = new List<BorderNode>();
		List<RightShiftRegister> list2 = new List<RightShiftRegister>();
		ParseStructureAttributes(val, TerminalParsingPolicy.NoTerminals);
		val.NestedDiagram.Identifier = ParseIdentifier(_cachedReader.GetAttribute("DiagramId"));
		string attribute = _cachedReader.GetAttribute("InterruptName");
		if (attribute != null)
		{
			ConfigurableWhileLoop configurableWhileLoop = val as ConfigurableWhileLoop;
			configurableWhileLoop.InterruptName = attribute;
		}
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.LocalName.Equals(name + ".Condition"))
				{
					if (val.Condition == null)
					{
						LoopCondition condition = NewContent<LoopCondition>();
						val.Condition = condition;
					}
					string attribute2 = _cachedReader.GetAttribute("ContinueIfTrue");
					if (!string.IsNullOrEmpty(attribute2))
					{
						bool result = false;
						if (bool.TryParse(attribute2, out result))
						{
							val.Condition.ContinueIfTrue = result;
						}
					}
					ParseNodeAttributes(val.Condition, TerminalParsingPolicy.FindExisting);
					_cachedReader.MoveToElement();
					_cachedReader.SkipToEnd();
				}
				else if (_cachedReader.LocalName.Equals(name + ".BuiltInMethod"))
				{
					string attribute3 = _cachedReader.GetAttribute("CallType");
					BuiltInConfigurableMethodCallType result2 = BuiltInConfigurableMethodCallType.StopCondition;
					bool flag = Enum.TryParse<BuiltInConfigurableMethodCallType>(attribute3, out result2);
					ConfigurableWhileLoop configurableWhileLoop2 = val as ConfigurableWhileLoop;
					_cachedReader.Read();
					BuiltInConfigurableMethodCall builtInConfigurableMethodCall = ParseBuiltInConfigurableMethodCall(result2);
					switch (result2)
					{
					case BuiltInConfigurableMethodCallType.StopCondition:
						configurableWhileLoop2.BuiltInMethodStopCondition = builtInConfigurableMethodCall;
						break;
					case BuiltInConfigurableMethodCallType.LoopIndex:
						configurableWhileLoop2.BuiltInMethodLoopIndex = builtInConfigurableMethodCall;
						break;
					}
					_cachedReader.Read();
				}
				else if (_cachedReader.LocalName.Equals(name + ".Iteration"))
				{
					ParseNodeAttributes(val.Iteration, TerminalParsingPolicy.FindExisting);
					_cachedReader.MoveToElement();
					_cachedReader.SkipToEnd();
				}
				else if (_cachedReader.LocalName.Equals(name + ".Count"))
				{
					ForLoop forLoop = val as ForLoop;
					ParseBorderNodeAttributes(forLoop.Count, TerminalParsingPolicy.FindExisting);
					_cachedReader.MoveToElement();
					_cachedReader.SkipToEnd();
				}
				else if (_cachedReader.LocalName.Equals(name + ".Tunnel"))
				{
					ParseLoopTunnel<LoopTunnel>(list);
				}
				else if (_cachedReader.LocalName.Equals(name + ".ConfigurableLoopTunnel"))
				{
					ParseLoopTunnel<ConfigurableLoopTunnel>(list);
				}
				else if (_cachedReader.LocalName.Equals(name + ".LeftShiftRegister"))
				{
					try
					{
						string rightShiftRegisterID = _cachedReader.GetAttribute("RightRegister");
						RightShiftRegister rightShiftRegister = list2.Where((RightShiftRegister r) => r.Identifier == rightShiftRegisterID).Single();
						LeftShiftRegister leftShiftRegister = NewContent<LeftShiftRegister>();
						leftShiftRegister.Terminals.Clear();
						list.Add(leftShiftRegister);
						leftShiftRegister.RightShiftRegister = rightShiftRegister;
						rightShiftRegister.LeftShiftRegister = leftShiftRegister;
						ParseBorderNodeAttributes(leftShiftRegister, TerminalParsingPolicy.Create);
					}
					catch (InvalidOperationException)
					{
						string[] arguments = new string[1] { "Loop had malformed left shift register, could not find the right side" };
						val.ReportError("FileFormat", 0, arguments);
					}
					_cachedReader.MoveToElement();
					_cachedReader.SkipToEnd();
				}
				else if (_cachedReader.LocalName.Equals(name + ".RightShiftRegister"))
				{
					RightShiftRegister rightShiftRegister2 = NewContent<RightShiftRegister>();
					rightShiftRegister2.Terminals.Clear();
					list.Add(rightShiftRegister2);
					list2.Add(rightShiftRegister2);
					ParseBorderNodeAttributes(rightShiftRegister2, TerminalParsingPolicy.Create);
					_cachedReader.MoveToElement();
					_cachedReader.SkipToEnd();
				}
				else if (val is ConfigurableWhileLoop && XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("Terminal"))
				{
					NodeTerminal nodeTerminal = ParseWireableTerminal<NodeTerminal>("Terminal");
					if (nodeTerminal.Identifier == "SequenceOut")
					{
						(val as ConfigurableWhileLoop).SequenceOutTerminal = nodeTerminal;
					}
					else if (nodeTerminal.Identifier == "SequenceIn")
					{
						(val as ConfigurableWhileLoop).SequenceInTerminal = nodeTerminal;
					}
					val.Terminals.Add(nodeTerminal);
				}
				else if (IsDiagramChild(_cachedReader.LocalName, _cachedReader.NamespaceURI))
				{
					val.NestedDiagram.Children.Add(ParseDiagramChild());
				}
				else
				{
					_cachedReader.Skip();
				}
			}
		}
		val.EnsureView();
		SetupLoopTunnels(val, list);
		return val;
	}

	private void ParseLoopTunnel<T>(List<BorderNode> tunnels) where T : LoopTunnel, new()
	{
		T val = NewContent<T>();
		val.Terminals.Clear();
		tunnels.Add(val);
		string attribute = _cachedReader.GetAttribute("AutoIndex");
		if (!string.IsNullOrEmpty(attribute) && bool.TryParse(attribute, out var result))
		{
			bool autoIndex = result;
			val.AutoIndex = autoIndex;
		}
		_cachedReader.MoveToFirstAttribute();
		ParseBorderNodeAttributes(val, TerminalParsingPolicy.Create);
		_cachedReader.MoveToElement();
		_cachedReader.SkipToEnd();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetupLoopTunnels(Loop loop, List<BorderNode> tunnels)
	{
		foreach (BorderNode tunnel in tunnels)
		{
			if (tunnel.Terminals.Count % 2 != 0)
			{
				loop.ReportError("FileFormat", 0, "Loop had malformed tunnel, # of tunnels was not divisible by two, it was removed");
				continue;
			}
			for (int i = 0; i < tunnel.Terminals.Count; i += 2)
			{
				BorderNodeTerminal borderNodeTerminal = (BorderNodeTerminal)tunnel.Terminals[i];
				BorderNodeTerminal borderNodeTerminal2 = (BorderNodeTerminal)tunnel.Terminals[i + 1];
				borderNodeTerminal.Role = BorderNodeTerminalRole.Outer;
				borderNodeTerminal2.Role = BorderNodeTerminalRole.Inner;
			}
			if (!loop.BorderNodes.Contains(tunnel))
			{
				loop.BorderNodes.Add(tunnel);
			}
		}
	}

	private CaseStructure ParseCaseStructure()
	{
		return ParseCaseStructureCore<CaseStructure, CaseDiagram>("CaseStructure");
	}

	private ConfigurableCaseStructure ParseConfigurableCaseStructure()
	{
		return ParseCaseStructureCore<ConfigurableCaseStructure, ConfigurableCaseDiagram>("ConfigurableCaseStructure");
	}

	private ConfigurableFlatCaseStructure ParseConfigurableFlatCaseStructure()
	{
		return ParseCaseStructureCore<ConfigurableFlatCaseStructure, ConfigurableCaseDiagram>("ConfigurableFlatCaseStructure");
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private T ParseCaseStructureCore<T, U>(string name) where T : CaseStructure, new() where U : CaseDiagram, new()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		T val = NewContent<T>();
		List<CaseTunnel> list = new List<CaseTunnel>();
		if (val.Selector != null)
		{
			list.Add(val.Selector);
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (_cachedReader.LocalName.Equals("DataType"))
				{
					IDataType selectorType = ParseDataType(_cachedReader.Value);
					val.SelectorType = selectorType;
				}
				else if (_cachedReader.LocalName.Equals("Selected"))
				{
					text = ParseIdentifier(_cachedReader.Value);
				}
				else if (_cachedReader.LocalName.Equals("Default"))
				{
					text2 = ParseIdentifier(_cachedReader.Value);
				}
				else if (_cachedReader.LocalName.Equals("UserSelectorBounds"))
				{
					Rect result = default;
					if (XmlModelParserHelpers.TryParseRectXml(_cachedReader.Value, out result))
					{
						Rect userSelectorRect = result;
						val.UserSelectorRect = userSelectorRect;
					}
					else
					{
						string[] arguments = new string[0];
						val.ReportError("FileFormat", 19, arguments);
						Result.ExtendedData.ReportBadValue(val, _cachedReader.LocalName, _cachedReader.Value);
					}
				}
				else if (val is ConfigurableCaseStructure && _cachedReader.LocalName.Equals("PairedConfigurableMethodCall"))
				{
					(val as ConfigurableCaseStructure).PairedConfigurableMethodCallIdentifierForParse = ParseIdentifier(_cachedReader.Value);
				}
				else if (!ParseStructureAttribute(val, TerminalParsingPolicy.NoTerminals))
				{
					Result.ExtendedData.ReportUnknownName(val, _cachedReader.LocalName, _cachedReader.Value);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals(name + ".Tunnel"))
				{
					ParseCaseTunnel<CaseTunnel>(list);
				}
				else if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals(name + ".ConfigurableCaseTunnel"))
				{
					ParseCaseTunnel<ConfigurableCaseTunnel>(list);
				}
				else if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals(name + ".Selector"))
				{
					ParseBorderNodeAttributes(val.Selector, TerminalParsingPolicy.Create);
					_cachedReader.MoveToElement();
					_cachedReader.SkipToEnd();
				}
				else if (val is ConfigurableCaseStructure && XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("Terminal"))
				{
					NodeTerminal item = ((val as ConfigurableCaseStructure).SequenceOutTerminal = ParseWireableTerminal<NodeTerminal>("Terminal"));
					val.Terminals.Add(item);
				}
				else if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals(name + ".Case"))
				{
					string attribute = _cachedReader.GetAttribute("Pattern");
					CaseDiagram caseDiagram = ParseCaseStructureCase<U>();
					val.NestedDiagrams.Add(caseDiagram);
					if (!string.IsNullOrEmpty(attribute))
					{
						caseDiagram.Pattern = attribute;
					}
					if (!string.IsNullOrEmpty(text2) && caseDiagram.Identifier == text2)
					{
						val.DefaultCase = caseDiagram;
					}
					else if (!string.IsNullOrEmpty(text) && caseDiagram.Identifier == text)
					{
						val.SelectedCase = caseDiagram;
					}
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		if (val.NestedDiagrams.Count == 0)
		{
			val.NestedDiagrams.Add(NewContent<CaseDiagram>());
			string[] arguments2 = new string[1] { "CaseStructure had no cases, added one" };
			val.ReportError("FileFormat", 0, arguments2);
		}
		val.EnsureView();
		SetupCaseStructureTunnels(val, list);
		return val;
	}

	private void ParseCaseTunnel<T>(List<CaseTunnel> tunnels) where T : CaseTunnel, new()
	{
		T val = NewContent<T>();
		tunnels.Add(val);
		ParseBorderNodeAttributes(val, TerminalParsingPolicy.Create);
		_cachedReader.MoveToElement();
		_cachedReader.SkipToEnd();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetupCaseStructureTunnels(CaseStructure caseStructure, List<CaseTunnel> tunnels)
	{
		foreach (CaseTunnel tunnel in tunnels)
		{
			bool flag = true;
			if (tunnel.Terminals.Count == caseStructure.NestedDiagrams.Count + 1)
			{
				foreach (BorderNodeTerminal terminal in tunnel.BorderNodeTerminals)
				{
					if (terminal.Identifier == caseStructure.Identifier)
					{
						terminal.Primary = true;
						terminal.Role = BorderNodeTerminalRole.Outer;
						if (!caseStructure.Terminals.Contains(terminal))
						{
							caseStructure.Terminals.AddAlias(terminal);
						}
						continue;
					}
					NestedDiagram nestedDiagram = caseStructure.NestedDiagrams.Where((NestedDiagram d) => d.Identifier == terminal.Identifier).SingleOrDefault();
					if (nestedDiagram != null)
					{
						terminal.Primary = true;
						terminal.Role = BorderNodeTerminalRole.Inner;
						if (!nestedDiagram.Terminals.Contains(terminal))
						{
							nestedDiagram.Terminals.AddAlias(terminal);
						}
					}
					else
					{
						flag = false;
						caseStructure.ReportError("FileFormat", 0, "CaseStructure has malformed tunnel, a terminal references a non-existant diagram");
					}
				}
				if (flag && tunnel != caseStructure.Selector)
				{
					caseStructure.BorderNodes.Add(tunnel);
				}
			}
			else
			{
				caseStructure.ReportError("FileFormat", 0, "CaseStructure has malformed tunnel, tunnel did not have enough terminals");
			}
		}
	}

	private CaseDiagram ParseCaseStructureCase<T>() where T : CaseDiagram, new()
	{
		T val = NewContent<T>();
		ParseDiagramAttributes(val);
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read())
			{
				if (_cachedReader.NodeType == XmlNodeType.EndElement)
				{
					return val;
				}
				if (IsDiagramChild(_cachedReader.LocalName, _cachedReader.NamespaceURI))
				{
					val.Children.Add(ParseDiagramChild());
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		return val;
	}

	private FlatSequence ParseFlatSequence()
	{
		FlatSequence flatSequence = NewContent<FlatSequence>();
		ParseStructureAttributes(flatSequence, TerminalParsingPolicy.NoTerminals);
		List<FlatSequenceTunnel> list = new List<FlatSequenceTunnel>();
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals("FlatSequence.Frame"))
				{
					flatSequence.NestedDiagrams.Add(ParseFlatSequenceFrame());
				}
				else if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals("FlatSequence.Tunnel"))
				{
					FlatSequenceTunnel flatSequenceTunnel = NewContent<FlatSequenceTunnel>();
					flatSequenceTunnel.Multiplicity = BorderNodeMultiplicity.OneToOne;
					ParseBorderNodeAttributes(flatSequenceTunnel, TerminalParsingPolicy.Create);
					list.Add(flatSequenceTunnel);
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		if (flatSequence.NestedDiagrams.Count == 0)
		{
			flatSequence.NestedDiagrams.Add(NewContent<FlatSequenceDiagram>());
			flatSequence.ReportError("FileFormat", 0, "FlatSequence had no frames, added one");
		}
		flatSequence.EnsureView();
		SetupFlatSequenceTunnels(flatSequence, list);
		return flatSequence;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SetupFlatSequenceTunnels(FlatSequence flatSequence, List<FlatSequenceTunnel> tunnels)
	{
		foreach (FlatSequenceTunnel tunnel in tunnels)
		{
			if (tunnel.Terminals.Count == 2)
			{
				((BorderNodeTerminal)tunnel.Terminals[0]).Primary = true;
				((BorderNodeTerminal)tunnel.Terminals[1]).Primary = true;
				if (tunnel.Terminals[0].Identifier == flatSequence.Identifier)
				{
					NestedDiagram nestedDiagram = flatSequence.NestedDiagrams.Where((NestedDiagram d) => d.Identifier == tunnel.Terminals[1].Identifier).SingleOrDefault();
					if (nestedDiagram != null)
					{
						flatSequence.BorderNodes.Add(tunnel);
						tunnel.Relationship = BorderNodeRelationship.AncestorToDescendant;
						((BorderNodeTerminal)tunnel.Terminals[0]).Role = BorderNodeTerminalRole.Outer;
						flatSequence.Terminals.AddAlias(tunnel.Terminals[0]);
						((BorderNodeTerminal)tunnel.Terminals[1]).Role = BorderNodeTerminalRole.Inner;
						nestedDiagram.Terminals.AddAlias(tunnel.Terminals[1]);
					}
					else
					{
						flatSequence.ReportError("FileFormat", 0, "FlatSequence had malformed tunnel");
					}
					continue;
				}
				if (tunnel.Terminals[1].Identifier == flatSequence.Identifier)
				{
					NestedDiagram nestedDiagram2 = flatSequence.NestedDiagrams.Where((NestedDiagram d) => d.Identifier == tunnel.Terminals[0].Identifier).SingleOrDefault();
					if (nestedDiagram2 != null)
					{
						flatSequence.BorderNodes.Add(tunnel);
						tunnel.Relationship = BorderNodeRelationship.AncestorToDescendant;
						((BorderNodeTerminal)tunnel.Terminals[1]).Role = BorderNodeTerminalRole.Outer;
						flatSequence.Terminals.AddAlias(tunnel.Terminals[1]);
						((BorderNodeTerminal)tunnel.Terminals[0]).Role = BorderNodeTerminalRole.Inner;
						nestedDiagram2.Terminals.AddAlias(tunnel.Terminals[0]);
					}
					else
					{
						flatSequence.ReportError("FileFormat", 0, "FlatSequence had malformed tunnel");
					}
					continue;
				}
				NestedDiagram nestedDiagram3 = flatSequence.NestedDiagrams.Where((NestedDiagram d) => d.Identifier == tunnel.Terminals[0].Identifier).SingleOrDefault();
				NestedDiagram nestedDiagram4 = flatSequence.NestedDiagrams.Where((NestedDiagram d) => d.Identifier == tunnel.Terminals[1].Identifier).SingleOrDefault();
				if (nestedDiagram3 != null && nestedDiagram4 != null)
				{
					flatSequence.BorderNodes.Add(tunnel);
					tunnel.Relationship = BorderNodeRelationship.SiblingToSibling;
					((BorderNodeTerminal)tunnel.Terminals[0]).Role = BorderNodeTerminalRole.Sibling;
					nestedDiagram3.Terminals.AddAlias(tunnel.Terminals[0]);
					((BorderNodeTerminal)tunnel.Terminals[1]).Role = BorderNodeTerminalRole.Sibling;
					nestedDiagram4.Terminals.AddAlias(tunnel.Terminals[1]);
				}
				else
				{
					flatSequence.ReportError("FileFormat", 0, "FlatSequence had malformed tunnel");
				}
			}
			else
			{
				flatSequence.ReportError("FileFormat", 0, "FlatSequence had malformed tunnel");
			}
		}
	}

	private FlatSequenceDiagram ParseFlatSequenceFrame()
	{
		FlatSequenceDiagram flatSequenceDiagram = NewContent<FlatSequenceDiagram>();
		ParseDiagramAttributes(flatSequenceDiagram);
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read())
			{
				if (_cachedReader.NodeType == XmlNodeType.EndElement)
				{
					return flatSequenceDiagram;
				}
				if (_cachedReader.NodeType == XmlNodeType.Element && IsDiagramChild(_cachedReader.LocalName, _cachedReader.NamespaceURI))
				{
					flatSequenceDiagram.Children.Add(ParseDiagramChild());
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		return flatSequenceDiagram;
	}

	private DataAccessor ParseDataAccessor()
	{
		DataAccessor dataAccessor = NewContent<DataAccessor>();
		dataAccessor.DataItemName = _cachedReader.GetAttribute("DataItem");
		ParseNodeAttributes(dataAccessor, TerminalParsingPolicy.NoTerminals);
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals("Terminal"))
				{
					ParseWireableTerminalAttributes(dataAccessor.Terminal);
					_cachedReader.SkipToEnd();
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		if (string.IsNullOrEmpty(dataAccessor.DataItemName))
		{
			dataAccessor.DataItemName = dataAccessor.Terminal.Identifier;
		}
		return dataAccessor;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LabVIEW", Justification = "TODO")]
	private MethodCall ParseMethodCall()
	{
		MethodCall methodCall = NewContent<MethodCall>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (_cachedReader.LocalName.Equals("Target"))
				{
					methodCall.Target = QualifiedName.Parse(_cachedReader.Value.Replace("Labview", "LabVIEW"));
				}
				else if (!ParseNodeAttribute(methodCall, TerminalParsingPolicy.Create))
				{
					Result.ExtendedData.ReportUnknownName(methodCall, _cachedReader.LocalName, _cachedReader.Value);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read())
			{
				if (_cachedReader.NodeType == XmlNodeType.EndElement)
				{
					return methodCall;
				}
				if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals("Terminal"))
				{
					NodeTerminal item = ParseWireableTerminal<NodeTerminal>("Terminal", useUnattachedRecruiter: false);
					methodCall.Terminals.Add(item);
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		methodCall.LayoutMethodCall(MethodCallSignatureChangeReason.Relink);
		return methodCall;
	}

	private ConfigurableMethodTerminal ParseConfigurableMethodTerminal()
	{
		ConfigurableMethodTerminal configurableMethodTerminal = null;
		bool flag = false;
		string configuredValue = null;
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (XmlReader.LocalName.Equals("ConfiguredValue"))
				{
					flag = true;
					configuredValue = XmlReader.Value;
				}
			}
			while (XmlReader.MoveToNextAttribute());
		}
		XmlReader.MoveToElement();
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read() && XmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("Terminal"))
				{
					configurableMethodTerminal = ParseWireableTerminal<ConfigurableMethodTerminal>("Terminal");
					if (flag)
					{
						configurableMethodTerminal.ConfiguredValue = configuredValue;
					}
				}
				else
				{
					XmlReader.SkipToEnd();
				}
			}
		}
		return configurableMethodTerminal;
	}

	private ConfigurableMethodCall ParseConfigurableMethodCall()
	{
		ConfigurableMethodCall configurableMethodCall = ConfigurableMethodCall.CreateForParse<ConfigurableMethodCall>(Host);
		return ParseConfigurableMethodCallCore(configurableMethodCall);
	}

	private PairedConfigurableMethodCall ParsePairedConfigurableMethodCall()
	{
		PairedConfigurableMethodCall configurableMethodCall = ConfigurableMethodCall.CreateForParse<PairedConfigurableMethodCall>(Host);
		return ParseConfigurableMethodCallCore(configurableMethodCall);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private SequenceNode ParseSequenceNode()
	{
		SequenceNode sequenceNode = NewContent<SequenceNode>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (!ParseNodeAttribute(sequenceNode, TerminalParsingPolicy.Create))
				{
					Result.ExtendedData.ReportUnknownName(sequenceNode, _cachedReader.LocalName, _cachedReader.Value);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.NodeType == XmlNodeType.Element && _cachedReader.LocalName.Equals("Terminal"))
				{
					NodeTerminal item = ParseWireableTerminal<NodeTerminal>("Terminal", useUnattachedRecruiter: false);
					sequenceNode.Terminals.Add(item);
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		if (sequenceNode.Terminals.Count != 1)
		{
			throw new InvalidParseException("Unexpected number of terminals during parse");
		}
		return sequenceNode;
	}

	private ConfigurableMegaAccessor ParseConfigurableMegaAccessor()
	{
		ConfigurableMegaAccessor configurableMethodCall = ConfigurableMethodCall.CreateForParse<ConfigurableMegaAccessor>(Host);
		return ParseConfigurableMethodCallCore(configurableMethodCall);
	}

	private ConfigurableWaitFor ParseConfigurableWaitFor()
	{
		ConfigurableWaitFor configurableMethodCall = ConfigurableMethodCall.CreateForParse<ConfigurableWaitFor>(Host);
		return ParseConfigurableMethodCallCore(configurableMethodCall);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "version", Justification = "TODO")]
	private bool IsSourceFileVersionLessThan(Version version)
	{
		if (_options.SourceFileVersion != null && version != null)
		{
			return _options.SourceFileVersion < version;
		}
		return false;
	}

	private ConfigurableMethodCall ParseConfigurableGlobal()
	{
		if (IsSourceFileVersionLessThan(_x3GlobalRefactorVersion))
		{
			Result.RequiresDirtying = true;
			ConfigurableMethodCall configurableMethodCall = ConfigurableMethodCall.CreateForParse<ConfigurableMethodCall>(Host);
			string attribute = XmlReader.GetAttribute("UserDefinedName");
			ConfigurableMethodCall configurableMethodCall2 = ParseConfigurableMethodCallCore(configurableMethodCall);
			if (configurableMethodCall2 != null)
			{
				ConfigurableMethodTerminal configurableMethodTerminal = configurableMethodCall2.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Name.Equals("name")).FirstOrDefault();
				if (configurableMethodTerminal == null)
				{
					configurableMethodCall2.ConfigurableMethodTerminals.Add(new ConfigurableMethodTerminal(Direction.Input, BuiltinDataType.String, "name", default));
				}
				configurableMethodTerminal = configurableMethodCall2.ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => t.Name.Equals("name")).FirstOrDefault();
				if (configurableMethodTerminal == null)
				{
					throw new InvalidOperationException("error mutating configurable global");
				}
				configurableMethodTerminal.InMemoryConfiguredValue = attribute;
			}
			return configurableMethodCall2;
		}
		throw new InvalidOperationException("don't expect configurable global anymore");
	}

	private StartBlock ParseStartBlock()
	{
		StartBlock configurableMethodCall = ConfigurableMethodCall.CreateForParse<StartBlock>(Host);
		return ParseConfigurableMethodCallCore(configurableMethodCall);
	}

	private BuiltInConfigurableMethodCall ParseBuiltInConfigurableMethodCall(BuiltInConfigurableMethodCallType callType)
	{
		BuiltInConfigurableMethodCall builtInConfigurableMethodCall = ConfigurableMethodCall.CreateForParse<BuiltInConfigurableMethodCall>(Host);
		builtInConfigurableMethodCall.Initialize(callType);
		return ParseConfigurableMethodCallCore(builtInConfigurableMethodCall);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "No")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private T ParseConfigurableMethodCallCore<T>(T configurableMethodCall) where T : ConfigurableMethodCall
	{
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (XmlReader.LocalName.Equals("Target"))
				{
					QualifiedName qualifiedName = QualifiedName.Parse(XmlReader.Value);
					if (IsSourceFileVersionLessThan(_x3ProjectNamespaceRemovedFromMethodCallTargetVersion) && qualifiedName.Identifiers.Count() == 2 && qualifiedName.Head == "Project")
					{
						qualifiedName = qualifiedName.Tail;
					}
					if (ProjectImportDependencyRedirector != null)
					{
						qualifiedName = ProjectImportDependencyRedirector.GetRedirectedDependency(qualifiedName);
					}
					configurableMethodCall.Target = qualifiedName;
				}
				else if (XmlReader.LocalName.Equals("FreshlyCreatedMyBlock"))
				{
					try
					{
						bool freshlyCreatedMyBlock = bool.Parse(XmlReader.Value);
						configurableMethodCall.FreshlyCreatedMyBlock = freshlyCreatedMyBlock;
					}
					catch (FormatException)
					{
					}
				}
				else if (configurableMethodCall is PairedConfigurableMethodCall && XmlReader.LocalName.Equals("PairedStructure"))
				{
					(configurableMethodCall as PairedConfigurableMethodCall).PairedStructureIdentifierForParse = ParseIdentifier(_cachedReader.Value);
				}
				else if (configurableMethodCall is ConfigurableMegaAccessor && XmlReader.LocalName.Equals("AccessorType"))
				{
					string value = _cachedReader.Value;
					if (Enum.TryParse<ConfigurableMegaAccessorType>(value, out var result))
					{
						(configurableMethodCall as ConfigurableMegaAccessor).ConfigurableMegaAccessorType = result;
					}
				}
				else if (configurableMethodCall.IsCommentBlock && XmlReader.LocalName.Equals("Comment"))
				{
					string value2 = _cachedReader.Value;
					configurableMethodCall.CommentText = value2;
				}
				else if (!ParseNodeAttribute(configurableMethodCall, TerminalParsingPolicy.Create))
				{
					Result.ExtendedData.ReportUnknownName(configurableMethodCall, XmlReader.LocalName, XmlReader.Value);
				}
			}
			while (XmlReader.MoveToNextAttribute());
		}
		XmlReader.MoveToElement();
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read() && XmlReader.NodeType != XmlNodeType.EndElement)
			{
				if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("ConfigurableMethodTerminal"))
				{
					ConfigurableMethodTerminal configurableMethodTerminal = ParseConfigurableMethodTerminal();
					configurableMethodCall.Terminals.Add(configurableMethodTerminal);
					if (ProjectImportDependencyRedirector != null)
					{
						ProjectImportDependencyRedirector.RedirectConfiguredValue(configurableMethodTerminal);
					}
				}
				else if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("Terminal"))
				{
					NodeTerminal item = ParseWireableTerminal<NodeTerminal>("Terminal");
					configurableMethodCall.Terminals.Add(item);
				}
				else if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName.Equals("ConfigurableMethodCall"))
				{
					ConfigurableMethodCall item2 = ParseConfigurableMethodCall();
					if (configurableMethodCall.IsDatalog)
					{
						configurableMethodCall.SensorReadSubVIs.Add(item2);
					}
				}
				else
				{
					XmlReader.SkipToEnd();
				}
			}
		}
		configurableMethodCall.LayoutMethodCall(MethodCallSignatureChangeReason.Relink);
		return configurableMethodCall;
	}

	private Literal ParseArrayLiteral()
	{
		return ParseLiteralBase(NewContent<Literal>());
	}

	private Literal ParseLiteral()
	{
		return ParseLiteralBase(NewContent<Literal>());
	}

	private Literal ParseLiteralBase(Literal literal)
	{
		string text = _cachedReader.GetAttribute("Interpretation");
		string attribute = _cachedReader.GetAttribute("DataType");
		ParseNodeAttributes(literal, TerminalParsingPolicy.FindExisting);
		_cachedReader.MoveToElement();
		string text2 = null;
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.NodeType == XmlNodeType.Text)
				{
					text2 = _cachedReader.Value;
				}
				else
				{
					_cachedReader.SkipToEnd();
				}
			}
		}
		if (text == "String" || text == "Dynamic")
		{
			text = "Exact";
		}
		IDataType dataType = null;
		if (text2 == null && attribute != null)
		{
			dataType = ParseDataType(attribute);
			if (dataType != null)
			{
				text2 = dataType.CreateDefaultValue().ToString();
			}
		}
		if (text2 == null || attribute == null || text == null)
		{
			HandleCorruptLiteral(literal, text2, attribute);
		}
		else
		{
			if (dataType == null)
			{
				dataType = ParseDataType(attribute);
			}
			bool flag = Enum.TryParse<LiteralInterpretation>(text, out var _);
			if (dataType == null || !flag)
			{
				HandleCorruptLiteral(literal, text2, attribute);
			}
			else
			{
				literal.SetDataFromType(dataType);
				try
				{
					if (dataType == BuiltinDataType.String)
					{
						using MixedInlineTokenizer mixedInlineTokenizer = new MixedInlineTokenizer(text2);
						literal.SetDataFromText(mixedInlineTokenizer.ReadToken().Text, CultureInfo.InvariantCulture);
					}
					else
					{
						literal.SetDataFromSerializedText(text2, dataType);
					}
				}
				catch (InvalidOperationException)
				{
					HandleCorruptLiteral(literal, text2, attribute);
				}
			}
		}
		FixupBooleanArrayConstantFacade(literal);
		return literal;
	}

	[Todo("Chris Hamons", "This is backwards compatibility code for post-EAR VIs that can go away at some point")]
	private static void FixupBooleanArrayConstantFacade(Literal literal)
	{
		if (literal.Facade == "BooleanArrayConstantFacade")
		{
			literal.Facade = "ArrayConstantFacade";
			if (literal.Width < 44.0)
			{
				literal.Width = 44.0;
			}
		}
	}

	private static void HandleCorruptLiteral(Literal literal, string value, string possibleDataType)
	{
		literal.Interpretation = LiteralInterpretation.Exact;
		literal.SetDataFromType(BuiltinDataType.String);
		literal.Facade = string.Empty;
		literal.SetDataFromText((value != null) ? value : string.Empty, CultureInfo.InvariantCulture);
		string text = ((!string.IsNullOrEmpty(value)) ? string.Format(CultureInfo.InvariantCulture, " <{0}>", new object[1] { value }) : string.Empty);
		string text2 = ((possibleDataType != null) ? string.Format(CultureInfo.InvariantCulture, "(DataType: {0})", new object[1] { possibleDataType }) : string.Empty);
		literal.ReportError("FileFormat", 0, string.Format(CultureInfo.InvariantCulture, "Internal error in parsing constant{0}{1}. Recreating this constant may fix this issue.", new object[2] { text, text2 }));
	}

	private BuildArray ParseBuildArray()
	{
		BuildArray buildArray = NewContent<BuildArray>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				ParseVerticalGrowNodeAttribute(buildArray);
				ParseConcatenateInputsAttribute(buildArray);
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		FixTerminalIdsForOldVIsWithGrowNodes(buildArray);
		ParseNodeAttributes(buildArray, TerminalParsingPolicy.FindExisting);
		return buildArray;
	}

	private bool ParseConcatenateInputsAttribute(BuildArray buildArray)
	{
		if (_cachedReader.LocalName.Equals("ConcatenateInputs"))
		{
			bool result = false;
			if (bool.TryParse(_cachedReader.Value, out result))
			{
				buildArray.ConcatenateInputs = result;
			}
			else if (buildArray != null)
			{
				buildArray.ReportError("FileFormat", 25, new string[0]);
				Result.ExtendedData.ReportBadValue(buildArray, _cachedReader.LocalName, _cachedReader.Value);
			}
			return true;
		}
		return false;
	}

	private Node ParseRankAdaptiveNode<T>() where T : Node, IRankAdaptiveNode, new()
	{
		T val = NewContent<T>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				ParseRankAttribute(val);
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		ParseNodeAttributes(val, TerminalParsingPolicy.FindExisting);
		return val;
	}

	private Node ParseVerticalGrowNode<T>() where T : Node, IVerticalGrowNode, new()
	{
		T val = NewContent<T>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				ParseVerticalGrowNodeAttribute(val);
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		FixTerminalIdsForOldVIsWithGrowNodes(val);
		ParseNodeAttributes(val, TerminalParsingPolicy.FindExisting);
		return val;
	}

	private Node ParseRankAdaptiveVerticalGrowNode<T>() where T : Node, IVerticalGrowNode, IRankAdaptiveNode, new()
	{
		T val = NewContent<T>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (!ParseRankAttribute(val))
				{
					ParseVerticalGrowNodeAttribute(val);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		FixTerminalIdsForOldVIsWithGrowNodes(val);
		ParseNodeAttributes(val, TerminalParsingPolicy.FindExisting);
		return val;
	}

	private bool ParseRankAttribute(IRankAdaptiveNode node)
	{
		if (_cachedReader.LocalName.Equals("Rank"))
		{
			int result = 1;
			if (int.TryParse(_cachedReader.Value, out result))
			{
				node.Rank = result;
			}
			else if (node is Content content)
			{
				content.ReportError("FileFormat", 24, new string[0]);
				Result.ExtendedData.ReportBadValue(content, _cachedReader.LocalName, _cachedReader.Value);
			}
			return true;
		}
		return false;
	}

	private void FixTerminalIdsForOldVIsWithGrowNodes(Node node)
	{
		_cachedReader.MoveToFirstAttribute();
		if (!_cachedReader.MoveToAttribute("Terminals"))
		{
			return;
		}
		List<TerminalConnection> list = ParseTerminalConnections(_cachedReader.Value);
		foreach (TerminalConnection item in list)
		{
			string identifier = GrowNodeTerminalIDMutator.MutateTerminalID(item.TerminalId, node);
			WireableTerminal terminal = null;
			if (node.TryGetWireableTerminal(identifier, out terminal) && terminal != null && !string.IsNullOrEmpty(item.WireId))
			{
				terminal.Identifier = item.TerminalId;
				PrepareWireableTerminal(item.WireId, terminal);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private bool IsParsedVersionLessThan(Version version)
	{
		if (!string.IsNullOrEmpty(_loadedFromVersionString))
		{
			Version version2 = new Version(_loadedFromVersionString);
			return version2 < version;
		}
		return false;
	}

	private Node ParseNode<T>() where T : Node, new()
	{
		T val = NewContent<T>();
		ParseNodeAttributes(val, TerminalParsingPolicy.FindExisting);
		_cachedReader.MoveToElement();
		_cachedReader.SkipToEnd();
		return val;
	}

	private Node ParseNodeWithComparisonModeProperty<T>() where T : Node, IComparisonModeProperty, new()
	{
		T val = new T();
		bool flag = false;
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (_cachedReader.LocalName.Equals("ComparisonMode"))
				{
					try
					{
						ComparisonMode comparisonMode = (ComparisonMode)Enum.Parse(typeof(ComparisonMode), _cachedReader.Value, ignoreCase: true);
						val.ComparisonMode = comparisonMode;
						flag = true;
					}
					catch (ArgumentException)
					{
						Result.ExtendedData.ReportUnknownName(val, _cachedReader.LocalName, _cachedReader.Value);
					}
				}
				else if (!ParseNodeAttribute(val, TerminalParsingPolicy.FindExisting))
				{
					Result.ExtendedData.ReportUnknownName(val, _cachedReader.LocalName, _cachedReader.Value);
				}
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		if (!flag && !string.IsNullOrEmpty(_loadedFromVersionString))
		{
			Version version = new Version("1.0.0.426");
			Version version2 = new Version(_loadedFromVersionString);
			if (version2 < version)
			{
				val.ComparisonMode = ComparisonMode.CompareAggregates;
			}
		}
		_cachedReader.MoveToElement();
		_cachedReader.SkipToEnd();
		return val;
	}

	private Primitive ParsePrimitive()
	{
		string localName = _cachedReader.LocalName;
		Primitive primitive = NewContent<Primitive>();
		try
		{
			primitive.Kind = (PrimitiveKind)Enum.Parse(typeof(PrimitiveKind), localName, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			primitive.Kind = PrimitiveKind.None;
		}
		ParseNodeAttributes(primitive, TerminalParsingPolicy.FindExisting);
		_cachedReader.SkipToEnd();
		return primitive;
	}

	private Comment ParseComment()
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		Comment comment = NewContent<Comment>();
		if (_cachedReader.MoveToFirstAttribute())
		{
			do
			{
				if (_cachedReader.LocalName.Equals("SizeMode"))
				{
					try
					{
						comment.SizeMode = (CommentSizeMode)Enum.Parse(typeof(CommentSizeMode), _cachedReader.Value, ignoreCase: true);
					}
					catch (ArgumentException)
					{
						comment.ReportError("FileFormat", 0, "Could not parse comment size mode.");
					}
				}
				else if (_cachedReader.LocalName.Equals("UnpinnedSizeMode"))
				{
					try
					{
						comment.UnpinnedSizeMode = (CommentSizeMode)Enum.Parse(typeof(CommentSizeMode), _cachedReader.Value, ignoreCase: true);
					}
					catch (ArgumentException)
					{
						comment.ReportError("FileFormat", 0, "Could not parse comment unpinned size mode.");
					}
				}
				else if (_cachedReader.LocalName.Equals("AttachStyle"))
				{
					try
					{
						comment.AttachStyle = (CommentAttachStyle)Enum.Parse(typeof(CommentAttachStyle), _cachedReader.Value, ignoreCase: true);
					}
					catch (ArgumentException)
					{
						comment.ReportError("FileFormat", 0, "Could not parse comment attach style.");
					}
				}
				else if (_cachedReader.LocalName.Equals("UnpinnedWidth"))
				{
					double num = double.Parse(_cachedReader.Value, CultureInfo.InvariantCulture);
					Size unpinnedSize = comment.UnpinnedSize;
					comment.UnpinnedSize = new Size(num, unpinnedSize.Height);
				}
				else if (_cachedReader.LocalName.Equals("UnpinnedHeight"))
				{
					Size unpinnedSize2 = comment.UnpinnedSize;
					comment.UnpinnedSize = new Size(unpinnedSize2.Width, double.Parse(_cachedReader.Value, CultureInfo.InvariantCulture));
				}
				else if (_cachedReader.LocalName.Equals("AttachedTo"))
				{
					comment.AttachedToPath = _cachedReader.Value;
				}
				else if (_cachedReader.LocalName.Equals("AttachedToPoint"))
				{
					Point result = default;
					if (XmlModelParserHelpers.TryParsePointXml(_cachedReader.Value, out result))
					{
						comment.AttachedToPoint = result;
					}
					else
					{
						comment.LogicalModel.ReportError("FileFormat", 15, new string[0]);
						Result.ExtendedData.ReportBadValue(comment, _cachedReader.LocalName, _cachedReader.Value);
					}
				}
				ParseViewElementAttribute(comment);
			}
			while (_cachedReader.MoveToNextAttribute());
		}
		_cachedReader.MoveToElement();
		if (!_cachedReader.IsEmptyElement)
		{
			while (_cachedReader.Read() && _cachedReader.NodeType != XmlNodeType.EndElement)
			{
				if (_cachedReader.LocalName.Equals("Content"))
				{
					comment.Content = _cachedReader.ReadElementContentAs(typeof(string), null) as string;
					break;
				}
			}
		}
		return comment;
	}

	private Wire ParseWire()
	{
		return ParseWire<Wire>("Wire");
	}

	private bool IsParseable(string ns)
	{
		if (Host != null)
		{
			IEnumerable<Lazy<IModelParser, IModelParserInfo>> exports = Host.CompositionContainer.GetExports<IModelParser, IModelParserInfo>();
			return exports.Where((Lazy<IModelParser, IModelParserInfo> e) => e.Metadata.ParserNamespace == ns).Any();
		}
		return false;
	}

	private IModelParser CreateParser(string ns)
	{
		IEnumerable<Lazy<IModelParser, IModelParserInfo>> exports = Host.CompositionContainer.GetExports<IModelParser, IModelParserInfo>();
		return exports.Where((Lazy<IModelParser, IModelParserInfo> e) => e.Metadata.ParserNamespace == ns).Single().Value;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private T NewContent<T>() where T : Content, new()
	{
		return new T
		{
			UseUnattachedRecruiter = false
		};
	}
}
