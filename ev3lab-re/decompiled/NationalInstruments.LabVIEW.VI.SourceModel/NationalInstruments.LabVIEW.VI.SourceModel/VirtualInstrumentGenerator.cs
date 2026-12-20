using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.VI.Modeling;
using NationalInstruments.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[PartCreationPolicy(CreationPolicy.NonShared)]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
[Export(typeof(VirtualInstrumentGenerator))]
public class VirtualInstrumentGenerator : XmlModelGenerator, IVirtualInstrumentVisitor, IElementVisitor
{
	public const string SchemaUri = "http://www.ni.com/VirtualInstrument.xsd";

	public const string NoStructurePrefix = "NoStructure";

	private Stack<StructureContext> _structures = new Stack<StructureContext>();

	private PropertyContext _currentPropertyContext;

	[Import]
	public ICompositionHost Host { get; set; }

	private bool IsInStructure => _structures.Count > 0;

	protected string StructurePrefix
	{
		get
		{
			if (_structures.Count > 0)
			{
				return _structures.Peek().Prefix;
			}
			return "NoStructure";
		}
	}

	public ElementVisitorBaseCalling BaseCalling => ElementVisitorBaseCalling.None;

	public void VisitVirtualInstrument(VirtualInstrument vi)
	{
		XmlWriter.WriteStartElement("VirtualInstrument", "http://www.ni.com/VirtualInstrument.xsd");
		XmlWriter.WriteAttributeString("IsTopLevel", vi.IsTopLevel.ToXmlString());
		XmlWriter.WriteAttributeString("IsReentrant", vi.IsReentrant.ToXmlString());
		if (!string.IsNullOrEmpty(vi.Description))
		{
			XmlWriter.WriteAttributeString("Description", vi.Description);
		}
		XmlWriter.WriteAttributeString("Version", "1.0.2.0");
		WriteDefinitionAttributes(vi, _currentPropertyContext);
		foreach (DataItem dataItem in vi.DataItems)
		{
			RouteGenerator(dataItem, this);
		}
		if (vi.FrontPanel != null)
		{
			RouteGenerator(vi.FrontPanel, this);
		}
		RouteGenerator(vi.BlockDiagram, this);
		RouteGenerator(vi.Icon, this);
		XmlWriter.WriteEndElement();
	}

	public void VisitFrontPanel(FrontPanel frontPanel)
	{
		XmlWriter.WriteStartElement("FrontPanel", "http://www.ni.com/VirtualInstrument.xsd");
		frontPanel.GenerateXaml(XmlWriter, XamlGeneratorOption.DesignTime, XamlPlatformOption.Current);
		XmlWriter.WriteEndElement();
	}

	public void VisitBlockDiagram(BlockDiagram blockDiagram)
	{
		XmlWriter.WriteStartElement("BlockDiagram", "http://www.ni.com/VirtualInstrument.xsd");
		WriteElementAttributes(blockDiagram, _currentPropertyContext);
		VisitDiagram(blockDiagram);
		XmlWriter.WriteEndElement();
	}

	public void VisitIcon(Icon icon)
	{
		if (!icon.IsDefault)
		{
			XmlWriter.WriteStartElement("Icon", "http://www.ni.com/VirtualInstrument.xsd");
			icon.GenerateXaml(XmlWriter, XamlGeneratorOption.DesignTime);
			XmlWriter.WriteEndElement();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitXamlElement(XamlElement proxy)
	{
		XamlModelGenerator exportedValue = Host.GetExportedValue<XamlModelGenerator>();
		exportedValue.Initialize(XmlWriter, XamlGeneratorOption.DesignTime, _currentPropertyContext);
		exportedValue.GenerateXamlElement(proxy, XamlGeneratingHints.WriteDescendantNamespaces | XamlGeneratingHints.DesignTime);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitMergeScript(MergeScript script)
	{
	}

	public void VisitSourceFile(SourceFile sourceFile)
	{
		throw new InvalidOperationException();
	}

	public void VisitNamespace(Namespace n)
	{
		throw new InvalidOperationException();
	}

	public void VisitWhileLoop(WhileLoop whileLoop)
	{
		XmlWriter.WriteStartElement("WhileLoop", "http://www.ni.com/VirtualInstrument.xsd");
		WriteStructureAttributes(whileLoop, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("DiagramId", QualifiedName.EncodeIdentifier(whileLoop.NestedDiagram.Identifier));
		using (BeginStructure("WhileLoop"))
		{
			RouteGenerator(whileLoop.NestedDiagram, this);
			foreach (BorderNode borderNode in whileLoop.BorderNodes)
			{
				RouteGenerator(borderNode, this);
			}
		}
		XmlWriter.WriteEndElement();
	}

	public void VisitConfigurableWhileLoop(ConfigurableWhileLoop whileLoop)
	{
		XmlWriter.WriteStartElement("ConfigurableWhileLoop", "http://www.ni.com/VirtualInstrument.xsd");
		WriteStructureAttributes(whileLoop, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("DiagramId", QualifiedName.EncodeIdentifier(whileLoop.NestedDiagram.Identifier));
		XmlWriter.WriteAttributeString("InterruptName", whileLoop.InterruptName);
		WriteTerminal(whileLoop.SequenceInTerminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
		WriteTerminal(whileLoop.SequenceOutTerminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
		using (BeginStructure("ConfigurableWhileLoop"))
		{
			RouteGenerator(whileLoop.NestedDiagram, this);
			foreach (BorderNode borderNode in whileLoop.BorderNodes)
			{
				RouteGenerator(borderNode, this);
			}
		}
		XmlWriter.WriteEndElement();
	}

	public void VisitForLoop(ForLoop forLoop)
	{
		XmlWriter.WriteStartElement("ForLoop", "http://www.ni.com/VirtualInstrument.xsd");
		XmlWriter.WriteAttributeString("DiagramId", QualifiedName.EncodeIdentifier(forLoop.NestedDiagram.Identifier));
		WriteStructureAttributes(forLoop, ViewModelAttributes.Bounds, _currentPropertyContext);
		using (BeginStructure("ForLoop"))
		{
			RouteGenerator(forLoop.NestedDiagram, this);
			foreach (BorderNode borderNode in forLoop.BorderNodes)
			{
				RouteGenerator(borderNode, this);
			}
		}
		XmlWriter.WriteEndElement();
	}

	public void VisitFlatSequence(FlatSequence flatSequence)
	{
		XmlWriter.WriteStartElement("FlatSequence", "http://www.ni.com/VirtualInstrument.xsd");
		WriteStructureAttributes(flatSequence, ViewModelAttributes.Bounds, _currentPropertyContext);
		using (BeginStructure("FlatSequence"))
		{
			foreach (NestedDiagram nestedDiagram in flatSequence.NestedDiagrams)
			{
				XmlWriter.WriteStartElement("FlatSequence.Frame");
				WriteDiagramAttributes(nestedDiagram, ViewModelAttributes.Bounds, _currentPropertyContext);
				using (BeginDiagram(nestedDiagram))
				{
					RouteGenerator(nestedDiagram, this);
				}
				XmlWriter.WriteEndElement();
			}
			foreach (BorderNode borderNode in flatSequence.BorderNodes)
			{
				RouteGenerator(borderNode, this);
			}
		}
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableFlatCaseStructure(ConfigurableFlatCaseStructure structure)
	{
		VisitCaseStructureCore(structure, "ConfigurableFlatCaseStructure");
	}

	public void VisitFlatSequenceTunnel(FlatSequenceTunnel tunnel)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".Tunnel", "http://www.ni.com/VirtualInstrument.xsd");
			WriteBorderNodeAttributes(tunnel, WireableAttributes.AllTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitCaseStructure(CaseStructure caseStructure)
	{
		VisitCaseStructureCore(caseStructure, "CaseStructure");
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void VisitCaseStructureCore(CaseStructure caseStructure, string structurePrefix)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		XmlWriter.WriteStartElement(structurePrefix, "http://www.ni.com/VirtualInstrument.xsd");
		WriteStructureAttributes(caseStructure, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("DataType", InlineWriter.ToEncodedType(caseStructure.SelectorType));
		XmlWriter.WriteAttributeString("UserSelectorBounds", caseStructure.UserSelectorRect.ToXmlString());
		if (caseStructure.SelectedCase != null)
		{
			XmlWriter.WriteAttributeString("Selected", QualifiedName.EncodeIdentifier(caseStructure.SelectedCase.Identifier));
		}
		if (caseStructure.DefaultCase != null)
		{
			XmlWriter.WriteAttributeString("Default", QualifiedName.EncodeIdentifier(caseStructure.DefaultCase.Identifier));
		}
		if (caseStructure is ConfigurableCaseStructure)
		{
			XmlWriter.WriteAttributeString("PairedConfigurableMethodCall", ((ConfigurableCaseStructure)caseStructure).PairedConfigurableMethodCall.Identifier);
			WriteTerminal(((ConfigurableCaseStructure)caseStructure).SequenceOutTerminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
		}
		using (BeginStructure(structurePrefix))
		{
			foreach (NestedDiagram nestedDiagram in caseStructure.NestedDiagrams)
			{
				RouteGenerator(nestedDiagram, this);
			}
			foreach (BorderNode borderNode in caseStructure.BorderNodes)
			{
				RouteGenerator(borderNode, this);
			}
		}
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableCaseStructure(ConfigurableCaseStructure configurableCaseStructure)
	{
		VisitCaseStructureCore(configurableCaseStructure, "ConfigurableCaseStructure");
	}

	public void VisitDataAccessor(DataAccessor dataAccessor)
	{
		XmlWriter.WriteStartElement("DataAccessor", "http://www.ni.com/VirtualInstrument.xsd");
		XmlWriter.WriteAttributeString("DataItem", dataAccessor.DataItemName);
		WriteNodeAttributes(dataAccessor, WireableAttributes.None, ViewModelAttributes.Bounds, _currentPropertyContext);
		_ = dataAccessor.DataItem;
		WriteTerminal(dataAccessor.Terminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitLoop(Loop loop)
	{
		throw new NotImplementedException();
	}

	public void VisitLoopTunnel(LoopTunnel loopTunnel)
	{
		VisitLoopTunnelCore(loopTunnel, "Tunnel", ViewModelAttributes.TopLeft);
	}

	private void VisitLoopTunnelCore(LoopTunnel loopTunnel, string tunnelString, ViewModelAttributes viewModelAttributes)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + "." + tunnelString, "http://www.ni.com/VirtualInstrument.xsd");
			XmlWriter.WriteAttributeString("AutoIndex", loopTunnel.AutoIndex.ToString());
			WriteBorderNodeAttributes(loopTunnel, WireableAttributes.AllTerminals, viewModelAttributes, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitConfigurableLoopTunnel(ConfigurableLoopTunnel configurableLoopTunnel)
	{
		VisitLoopTunnelCore(configurableLoopTunnel, "ConfigurableLoopTunnel", ViewModelAttributes.Bounds);
	}

	public void VisitConfigurableCaseTunnel(ConfigurableCaseTunnel configurableCaseTunnel)
	{
		VisitCaseTunnelCore(configurableCaseTunnel, "ConfigurableCaseTunnel", ViewModelAttributes.Bounds);
	}

	public void VisitLoopCondition(LoopCondition loopCondition)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".Condition", "http://www.ni.com/VirtualInstrument.xsd");
			if (loopCondition.ContinueIfTrue)
			{
				XmlWriter.WriteAttributeString("ContinueIfTrue", loopCondition.ContinueIfTrue.ToXmlString());
			}
			WriteNodeAttributes(loopCondition, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitBuiltInConfigurableMethodCall(BuiltInConfigurableMethodCall builtInConfigurableMethodCall)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".BuiltInMethod", "http://www.ni.com/VirtualInstrument.xsd");
			XmlWriter.WriteAttributeString("CallType", builtInConfigurableMethodCall.CallType.ToString());
			VisitConfigurableMethodCall(builtInConfigurableMethodCall);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitLoopCount(LoopCount loopCount)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".Count", "http://www.ni.com/VirtualInstrument.xsd");
			WriteWireableAttributes(loopCount, WireableAttributes.AllTerminals, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitLoopIteration(LoopIteration loopIteration)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".Iteration", "http://www.ni.com/VirtualInstrument.xsd");
			WriteNodeAttributes(loopIteration, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitLiteral(Literal literal)
	{
		XmlWriter.WriteStartElement("Literal", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(literal, WireableAttributes.ConnectedTerminals, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("Interpretation", literal.Interpretation.ToString());
		XmlWriter.WriteAttributeString("DataType", InlineWriter.ToEncodedType(literal.DataType));
		XmlWriter.WriteValue(literal.ToEncodedText());
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitMethodCall(MethodCall methodCall)
	{
		XmlWriter.WriteStartElement("MethodCall", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(methodCall, WireableAttributes.None, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("Target", methodCall.Target.ToEncodedString());
		foreach (NodeTerminal nodeTerminal in methodCall.NodeTerminals)
		{
			WriteTerminal(nodeTerminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
		}
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableMethodCall(ConfigurableMethodCall methodCall)
	{
		VisitConfigurableMethodCallCore(methodCall, "ConfigurableMethodCall");
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitPairedConfigurableMethodCall(PairedConfigurableMethodCall methodCall)
	{
		VisitConfigurableMethodCallCore(methodCall, "PairedConfigurableMethodCall");
	}

	public void VisitSequenceNode(SequenceNode sequenceNode)
	{
		XmlWriter.WriteStartElement("SequenceNode", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(sequenceNode, WireableAttributes.None, ViewModelAttributes.Bounds, _currentPropertyContext);
		foreach (NodeTerminal nodeTerminal in sequenceNode.NodeTerminals)
		{
			WriteTerminal(nodeTerminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
		}
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void VisitConfigurableMethodCallCore(ConfigurableMethodCall methodCall, string methodCallType)
	{
		XmlWriter.WriteStartElement(methodCallType, "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(methodCall, WireableAttributes.None, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("Target", methodCall.Target.ToEncodedString());
		if (methodCall.FreshlyCreatedMyBlock)
		{
			XmlWriter.WriteAttributeString("FreshlyCreatedMyBlock", methodCall.FreshlyCreatedMyBlock.ToXmlString());
		}
		if (methodCall is PairedConfigurableMethodCall)
		{
			XmlWriter.WriteAttributeString("PairedStructure", ((PairedConfigurableMethodCall)methodCall).PairedStructure.Identifier);
		}
		if (methodCall is ConfigurableMegaAccessor)
		{
			XmlWriter.WriteAttributeString("AccessorType", ((ConfigurableMegaAccessor)methodCall).ConfigurableMegaAccessorType.ToString());
		}
		if (methodCall.IsCommentBlock)
		{
			XmlWriter.WriteAttributeString("Comment", methodCall.CommentText);
		}
		foreach (ConfigurableMethodCall sensorReadSubVI in methodCall.SensorReadSubVIs)
		{
			if (methodCall.IsDatalog)
			{
				VisitConfigurableMethodCall(sensorReadSubVI);
			}
		}
		foreach (ConfigurableMethodTerminal configurableMethodTerminal in methodCall.ConfigurableMethodTerminals)
		{
			XmlWriter.WriteStartElement("ConfigurableMethodTerminal", "http://www.ni.com/VirtualInstrument.xsd");
			if (configurableMethodTerminal.ConfiguredValue != null)
			{
				XmlWriter.WriteAttributeString("ConfiguredValue", configurableMethodTerminal.ConfiguredValue);
			}
			WriteTerminal(configurableMethodTerminal, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
		foreach (NodeTerminal item in methodCall.NodeTerminals.Where((NodeTerminal t) => !(t is ConfigurableMethodTerminal)))
		{
			WriteTerminal(item, TerminalAttributes.Bounds | TerminalAttributes.Direction | TerminalAttributes.Hotspot | TerminalAttributes.Wire | TerminalAttributes.DataType, _currentPropertyContext);
		}
		XmlWriter.WriteEndElement();
	}

	public void VisitConfigurableWaitFor(ConfigurableWaitFor callStatic)
	{
		VisitConfigurableMethodCallCore(callStatic, "ConfigurableWaitFor");
	}

	public void VisitConfigurableMegaAccessor(ConfigurableMegaAccessor configurableMegaAccessor)
	{
		VisitConfigurableMethodCallCore(configurableMegaAccessor, "ConfigurableMegaAccessor");
	}

	public void VisitInterruptsToListenForDataItem(InterruptsToListenForDataItem interruptsToListenForDataItem)
	{
		VisitDataItemCore(interruptsToListenForDataItem, "InterruptsToListenForDataItem");
	}

	public void VisitConfigurableMethodTerminal(ConfigurableMethodTerminal callStatic)
	{
		VisitNodeTerminal(callStatic);
	}

	public void VisitWire(Wire wire)
	{
		WriteWire(wire, "Wire", "http://www.ni.com/VirtualInstrument.xsd", _currentPropertyContext);
	}

	public void VisitStructure(Structure structure)
	{
		throw new NotImplementedException();
	}

	public void VisitDiagram(Diagram diagram)
	{
		using (BeginDiagram(diagram))
		{
			foreach (Element item in diagram.Children.Where((Element c) => !(c is WireableTerminal)))
			{
				RouteGenerator(item, this);
			}
		}
	}

	public void VisitBorderNode(BorderNode borderNode)
	{
	}

	public void VisitElement(Element element)
	{
		throw new NotImplementedException();
	}

	public void VisitNode(Node node)
	{
		throw new NotImplementedException();
	}

	public void VisitDataItem(DataItem dataItem)
	{
		VisitDataItemCore(dataItem, "DataItem");
	}

	public void VisitDataItemCore(DataItem dataItem, string elementNameToWrite)
	{
		XmlWriter.WriteStartElement(elementNameToWrite, "http://www.ni.com/VirtualInstrument.xsd");
		WritePropertyForElement(dataItem, "Name", dataItem.Name.ToEncodedString(), _currentPropertyContext);
		XmlWriter.WriteAttributeString("DataType", InlineWriter.ToEncodedType(dataItem.DataType));
		XmlWriter.WriteAttributeString("DefaultTerminalDirection", dataItem.DefaultTerminalDirection.ToString());
		if (dataItem.ForCall)
		{
			XmlWriter.WriteAttributeString("CallUsage", dataItem.CallUsage.ToString());
			XmlWriter.WriteAttributeString("CallDirection", dataItem.CallDirection.ToString());
			XmlWriter.WriteAttributeString("CallIndex", dataItem.CallIndex.ToString(CultureInfo.InvariantCulture));
		}
		if (dataItem.IsBuffered)
		{
			XmlWriter.WriteAttributeString("BufferSize", dataItem.BufferSize.ToString(CultureInfo.InvariantCulture));
		}
		if (dataItem.IsLatched)
		{
			XmlWriter.WriteAttributeString("IsLatched", dataItem.IsLatched.ToXmlString());
		}
		if (dataItem.IsSelfSustaining)
		{
			XmlWriter.WriteAttributeString("IsSelfSustaining", dataItem.IsSelfSustaining.ToXmlString());
		}
		if (dataItem.AdaptToDiagramType)
		{
			XmlWriter.WriteAttributeString("AdaptToDiagramType", dataItem.AdaptToDiagramType.ToXmlString());
		}
		PropertyFusion propertyFusion = _currentPropertyContext.PropertyFusions.FirstOrDefault((PropertyFusion ps) => ps.Element == dataItem && ps.PropertyName == "CurrentValue");
		if (propertyFusion != null)
		{
			WriteValueAttribute("CurrentValue", dataItem.CurrentValue);
		}
		if (dataItem.DefaultValue != null)
		{
			WriteValueAttribute("DefaultValue", dataItem.DefaultValue);
		}
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitVINode(VINode node)
	{
		XmlWriter.WriteStartElement(node.GetType().Name, "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(node, WireableAttributes.AllTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitPrimitive(Primitive primitive)
	{
		XmlWriter.WriteStartElement(primitive.Kind.ToString(), "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(primitive, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitCaseDiagram(CaseDiagram caseDiagram)
	{
		string text = ".Case";
		if (caseDiagram is ConfigurableCaseDiagram && StructurePrefix == "NoStructure")
		{
			text = ".ConfigurableCase";
		}
		XmlWriter.WriteStartElement(StructurePrefix + text, "http://www.ni.com/VirtualInstrument.xsd");
		WriteDiagramAttributes(caseDiagram, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("Pattern", caseDiagram.Pattern);
		using (BeginDiagram(caseDiagram))
		{
			VisitDiagram(caseDiagram);
		}
		XmlWriter.WriteEndElement();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		_currentPropertyContext = propertyContext;
		RouteGenerator(element, this);
		XmlWriter.Flush();
	}

	public void VisitCaseSelector(CaseSelector caseSelector)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".Selector");
			WriteBorderNodeAttributes(caseSelector, WireableAttributes.AllTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitCaseTunnel(CaseTunnel caseTunnel)
	{
		VisitCaseTunnelCore(caseTunnel, "Tunnel", ViewModelAttributes.TopLeft);
	}

	private void VisitCaseTunnelCore(CaseTunnel caseTunnel, string tunnelString, ViewModelAttributes viewModelAttributes)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + "." + tunnelString);
			WriteBorderNodeAttributes(caseTunnel, WireableAttributes.AllTerminals, viewModelAttributes, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitRightShiftRegister(RightShiftRegister rightRegister)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".RightShiftRegister");
			WriteBorderNodeAttributes(rightRegister, WireableAttributes.AllTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitLeftShiftRegister(LeftShiftRegister leftRegister)
	{
		if (IsInStructure)
		{
			XmlWriter.WriteStartElement(StructurePrefix + ".LeftShiftRegister");
			XmlWriter.WriteAttributeString("RightRegister", QualifiedName.EncodeIdentifier(leftRegister.RightShiftRegister.Identifier));
			WriteBorderNodeAttributes(leftRegister, WireableAttributes.AllTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
			XmlWriter.WriteEndElement();
		}
	}

	public void VisitWaitMs(WaitMs waitMs)
	{
		XmlWriter.WriteStartElement("WaitMs", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(waitMs, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitArrayIndex(ArrayIndex arrayIndex)
	{
		WriteVerticallyGrowableRankAdaptiveNode(arrayIndex, "ArrayIndex");
	}

	public void VisitReplaceArraySubset(ReplaceArraySubset replaceArraySubset)
	{
		WriteVerticallyGrowableRankAdaptiveNode(replaceArraySubset, "ReplaceArraySubset");
	}

	public void VisitInsertIntoArray(InsertIntoArray insertIntoArray)
	{
		WriteVerticallyGrowableRankAdaptiveNode(insertIntoArray, "InsertIntoArray");
	}

	public void VisitInitializeArray(InitializeArray initializeArray)
	{
		WriteVerticalGrowNode(initializeArray, "InitializeArray");
	}

	public void VisitBuildArray(BuildArray buildArray)
	{
		XmlWriter.WriteStartElement("BuildArray", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(buildArray, WireableAttributes.ConnectedTerminals, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("VerticalChunkCount", buildArray.VerticalChunkCount.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteAttributeString("ConcatenateInputs", buildArray.ConcatenateInputs.ToXmlString());
		XmlWriter.WriteEndElement();
	}

	public void VisitReshapeArray(ReshapeArray reshapeArray)
	{
		WriteVerticalGrowNode(reshapeArray, "ReshapeArray");
	}

	public void VisitInterleaveArray(InterleaveArray interleaveArray)
	{
		WriteVerticalGrowNode(interleaveArray, "InterleaveArray");
	}

	public void VisitDecimateArray(DecimateArray decimateArray)
	{
		WriteVerticalGrowNode(decimateArray, "DecimateArray");
	}

	public void VisitDeleteFromArray(DeleteFromArray deleteFromArray)
	{
		WriteRankAdaptiveNode(deleteFromArray, "DeleteFromArray");
	}

	public void VisitArraySubset(ArraySubset arraySubset)
	{
		WriteRankAdaptiveNode(arraySubset, "ArraySubset");
	}

	public void VisitBundle(Bundle bundle)
	{
		WriteVerticalGrowNode(bundle, "Bundle");
	}

	public void VisitUnbundle(Unbundle unbundle)
	{
		WriteVerticalGrowNode(unbundle, "Unbundle");
	}

	public void VisitConcatenateStrings(ConcatenateStrings concatenateStrings)
	{
		WriteVerticalGrowNode(concatenateStrings, "ConcatenateStrings");
	}

	public void VisitFormatIntoString(FormatIntoString formatIntoString)
	{
		WriteVerticalGrowNode(formatIntoString, "FormatIntoString");
	}

	public void VisitScanFromString(ScanFromString scanFromString)
	{
		WriteVerticalGrowNode(scanFromString, "ScanFromString");
	}

	public void VisitScanValue(ScanValue scanValue)
	{
		XmlWriter.WriteStartElement("ScanValue", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(scanValue, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitToMoreSpecificClass(ToMoreSpecificClass toMoreSpecificClass)
	{
		XmlWriter.WriteStartElement("ToMoreSpecificClass", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(toMoreSpecificClass, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitComment(Comment comment)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		XmlWriter.WriteStartElement("Comment", "http://www.ni.com/VirtualInstrument.xsd");
		WriteViewElementAttributes(comment, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("SizeMode", comment.SizeMode.ToString());
		if (comment.SizeMode == CommentSizeMode.Collapsed)
		{
			XmlWriter.WriteAttributeString("UnpinnedSizeMode", comment.UnpinnedSizeMode.ToString());
			XmlWriter xmlWriter = XmlWriter;
			Size unpinnedSize = comment.UnpinnedSize;
			xmlWriter.WriteAttributeString("UnpinnedWidth", unpinnedSize.Width.ToString(CultureInfo.InvariantCulture));
			XmlWriter xmlWriter2 = XmlWriter;
			Size unpinnedSize2 = comment.UnpinnedSize;
			xmlWriter2.WriteAttributeString("UnpinnedHeight", unpinnedSize2.Height.ToString(CultureInfo.InvariantCulture));
		}
		if (comment.AttachedTo is Connectable connectable)
		{
			XmlWriter.WriteAttributeString("AttachedTo", connectable.IdentifierPath);
		}
		if (comment.AttachedToPoint != Comment.UnattachedPoint)
		{
			StringBuilder stringBuilder = new StringBuilder();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			object[] array = new object[2];
			Point attachedToPoint = comment.AttachedToPoint;
			array[0] = attachedToPoint.X;
			Point attachedToPoint2 = comment.AttachedToPoint;
			array[1] = attachedToPoint2.Y;
			stringBuilder.AppendFormat(invariantCulture, "{0} {1}", array);
			XmlWriter.WriteAttributeString("AttachedToPoint", stringBuilder.ToString());
		}
		XmlWriter.WriteAttributeString("AttachStyle", comment.AttachStyle.ToString());
		XmlWriter.WriteStartElement("Content");
		XmlWriter.WriteString(comment.Content);
		XmlWriter.WriteEndElement();
		XmlWriter.WriteEndElement();
	}

	protected void WriteValueAttribute(string name, object value)
	{
		XamlModelGenerator exportedValue = Host.GetExportedValue<XamlModelGenerator>();
		exportedValue.Initialize(XmlWriter, XamlGeneratorOption.DesignTime, _currentPropertyContext);
		Type type = value.GetType();
		if (type.IsPrimitive)
		{
			XmlWriter.WriteAttributeString(name, InlineWriter.ToEncodedText(value));
			return;
		}
		if (exportedValue.CanSerialize(value))
		{
			try
			{
				XmlWriter.WriteAttributeString(name, exportedValue.Serialize(value));
				return;
			}
			catch (NotImplementedException)
			{
				return;
			}
		}
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			if ((object)elementType != typeof(Point) && (object)elementType != typeof(Error) && !typeof(DependencyObject).IsAssignableFrom(elementType))
			{
				XmlWriter.WriteAttributeString(name, InlineWriter.ToEncodedText(value));
			}
		}
		else if ((object)type == typeof(Error) || value is DependencyObject)
		{
			XmlWriter.WriteStartElement(name);
			exportedValue.WriteObject(value);
			XmlWriter.WriteEndElement();
		}
	}

	private void WriteRankAdaptiveNode<N>(N node, string name) where N : Node, IRankAdaptiveNode
	{
		XmlWriter.WriteStartElement(name, "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(node, WireableAttributes.ConnectedTerminals, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteAttributeString("Rank", node.Rank.ToString(CultureInfo.InvariantCulture));
		XmlWriter.WriteEndElement();
	}

	private void WriteVerticalGrowNode<N>(N node, string name) where N : Node, IVerticalGrowNode
	{
		XmlWriter.WriteStartElement(name, "http://www.ni.com/VirtualInstrument.xsd");
		XmlWriter.WriteAttributeString("VerticalChunkCount", node.VerticalChunkCount.ToString(CultureInfo.InvariantCulture));
		WriteNodeAttributes(node, WireableAttributes.ConnectedTerminals, ViewModelAttributes.Bounds, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	private void WriteVerticallyGrowableRankAdaptiveNode<N>(N node, string name) where N : Node, IViewVerticalGrowNode, IRankAdaptiveNode
	{
		XmlWriter.WriteStartElement(name, "http://www.ni.com/VirtualInstrument.xsd");
		XmlWriter.WriteAttributeString("Rank", node.Rank.ToString(CultureInfo.InvariantCulture));
		WriteVerticalGrowNodeAttributes(node, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	private void WriteComparisonNode(ComparisonNode node, string name)
	{
		XmlWriter.WriteStartElement(name, "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(node, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		if (node.ComparisonMode == ComparisonMode.CompareAggregates)
		{
			XmlWriter.WriteAttributeString("ComparisonMode", node.ComparisonMode.ToString());
		}
		XmlWriter.WriteEndElement();
	}

	protected StructureContext BeginStructure(string name)
	{
		StructureContext structureContext = new StructureContext(this, name);
		StructureContext result = structureContext;
		try
		{
			_structures.Push(structureContext);
			structureContext = null;
			return result;
		}
		finally
		{
			structureContext?.Dispose();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	public void EndStructure(StructureContext context)
	{
		_structures.Pop();
	}

	private void RouteGenerator(Element element, IVirtualInstrumentVisitor generator)
	{
		if (element.Parent != null && !(element.Parent is IModel) && element.Parent.SchemaName != element.SchemaName)
		{
			IModelGenerator modelGenerator = null;
			if (element.Model != element.Parent.Model)
			{
				modelGenerator = element.Model.CreateGenerator();
			}
			else
			{
				IEnumerable<Lazy<IModelGenerator, IModelGeneratorExportInfo>> exports = Host.CompositionContainer.GetExports<IModelGenerator, IModelGeneratorExportInfo>();
				modelGenerator = exports.First((Lazy<IModelGenerator, IModelGeneratorExportInfo> a) => a.Metadata.SchemaName == element.SchemaName).Value;
			}
			modelGenerator.Initialize(XmlWriter, ModelGeneratorContext);
			modelGenerator.Generate(element, PropertyContext.EmptyContext);
		}
		else
		{
			element.AcceptVisitor(generator);
		}
	}

	public void VisitBorderNodeTerminal(BorderNodeTerminal borderNodeTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitConnectable(Connectable connectable)
	{
		throw new NotImplementedException();
	}

	public void VisitContent(Content content)
	{
		throw new NotImplementedException();
	}

	public void VisitDefinition(Definition definition)
	{
		throw new NotImplementedException();
	}

	public void VisitNestedDiagram(NestedDiagram nestedDiagram)
	{
		VisitDiagram(nestedDiagram);
	}

	public void VisitNodeTerminal(NodeTerminal nodeTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitRootDiagram(RootDiagram rootDiagram)
	{
		VisitDiagram(rootDiagram);
	}

	public void VisitRootScope(RootScope rootScope)
	{
		throw new NotImplementedException();
	}

	public void VisitSimpleStructure(SimpleStructure simpleStructure)
	{
		throw new NotImplementedException();
	}

	public void VisitSimpleTunnel(SimpleTunnel simpleTunnel)
	{
		throw new NotImplementedException();
	}

	public void VisitTerminal(Terminal terminal)
	{
		throw new NotImplementedException();
	}

	public void VisitTunnel(Tunnel tunnel)
	{
		throw new NotImplementedException();
	}

	public void VisitWireJoint(WireJoint wireJoint)
	{
		throw new NotImplementedException();
	}

	public void VisitWireSegment(WireSegment wireSegment)
	{
		throw new NotImplementedException();
	}

	public void VisitWireTerminal(WireTerminal wireTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitWireable(Wireable wireable)
	{
		throw new NotImplementedException();
	}

	public void VisitWireableTerminal(WireableTerminal wireableTerminal)
	{
		throw new NotImplementedException();
	}

	public void VisitComparisonNode(ComparisonNode comparisonNode)
	{
		throw new NotImplementedException();
	}

	public void VisitIsEqual(IsEqual isEqual)
	{
		WriteComparisonNode(isEqual, "IsEqual");
	}

	public void VisitIsNotEqual(IsNotEqual isNotEqual)
	{
		WriteComparisonNode(isNotEqual, "IsNotEqual");
	}

	public void VisitIsGreater(IsGreater isGreater)
	{
		WriteComparisonNode(isGreater, "IsGreater");
	}

	public void VisitIsLess(IsLess isLess)
	{
		WriteComparisonNode(isLess, "IsLess");
	}

	public void VisitIsGreaterOrEqual(IsGreaterOrEqual isGreaterOrEqual)
	{
		WriteComparisonNode(isGreaterOrEqual, "IsGreaterOrEqual");
	}

	public void VisitIsLessOrEqual(IsLessOrEqual isLessOrEqual)
	{
		WriteComparisonNode(isLessOrEqual, "IsLessOrEqual");
	}

	public void VisitMaxAndMin(MaxAndMin maxAndMin)
	{
		WriteComparisonNode(maxAndMin, "MaxAndMin");
	}

	public void VisitInRangeAndCoerce(InRangeAndCoerce inRangeAndCoerce)
	{
		WriteComparisonNode(inRangeAndCoerce, "InRangeAndCoerce");
	}

	public void VisitJoinNumbers(JoinNumbers joinNumbers)
	{
		XmlWriter.WriteStartElement("JoinNumbers", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(joinNumbers, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitSplitNumber(SplitNumber splitNumber)
	{
		XmlWriter.WriteStartElement("SplitNumber", "http://www.ni.com/VirtualInstrument.xsd");
		WriteNodeAttributes(splitNumber, WireableAttributes.ConnectedTerminals, ViewModelAttributes.TopLeft, _currentPropertyContext);
		XmlWriter.WriteEndElement();
	}

	public void VisitStartBlock(StartBlock startBlock)
	{
		VisitConfigurableMethodCallCore(startBlock, "StartBlock");
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void VisitConfigurableEquation(ConfigurableMethodCall equationBlock)
	{
		VisitConfigurableMethodCallCore(equationBlock, "ConfigurableEquation");
	}
}
