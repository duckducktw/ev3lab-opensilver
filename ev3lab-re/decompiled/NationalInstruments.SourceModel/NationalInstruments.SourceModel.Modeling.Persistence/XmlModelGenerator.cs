using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Xml;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

public abstract class XmlModelGenerator : IModelGenerator, IDiagramModelGeneratorContextSite
{
	private Stack<IModelGeneratorContext> _modelGeneratorContexts;

	protected XmlWriter XmlWriter { get; private set; }

	public IModelGeneratorContext ModelGeneratorContext => _modelGeneratorContexts.Peek();

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "Notsurehowtomakerulehappy")]
	public void Initialize(object o, IModelGeneratorContext wireGeneratorContext)
	{
		_modelGeneratorContexts = new Stack<IModelGeneratorContext>();
		_modelGeneratorContexts.Push(wireGeneratorContext ?? new DiagramModelGeneratorContext(this));
		if (o is Stream)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.IndentChars = "    ";
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlWriter = XmlWriter.Create((Stream)o, xmlWriterSettings);
		}
		else
		{
			if (!(o is XmlWriter))
			{
				throw new ArgumentException("unsupported generating object", "o");
			}
			XmlWriter = (XmlWriter)o;
		}
	}

	public abstract void Generate(Element model, PropertyContext propertyContext);

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "diagram", Justification = "TODO")]
	protected IDisposable BeginDiagram(Diagram diagram)
	{
		DiagramModelGeneratorContext diagramModelGeneratorContext = new DiagramModelGeneratorContext(this);
		DiagramModelGeneratorContext result = diagramModelGeneratorContext;
		try
		{
			_modelGeneratorContexts.Push(diagramModelGeneratorContext);
			diagramModelGeneratorContext = null;
			return result;
		}
		finally
		{
			diagramModelGeneratorContext?.Dispose();
		}
	}

	public void EndDiagram(IModelGeneratorContext context)
	{
		if (context != _modelGeneratorContexts.Peek())
		{
			throw new InvalidOperationException("you must leave diagrams in a LIFO way");
		}
		_modelGeneratorContexts.Pop();
	}

	public void WritePropertyForElement(Element element, string propertyName, string propertyValue, PropertyContext context)
	{
		PropertyFusion propertyFusion = context.PropertyFusions.FirstOrDefault((PropertyFusion ps) => ps.Element == element && ps.PropertyName == propertyName);
		XmlWriter.WriteAttributeString(propertyName, (propertyFusion != null) ? propertyFusion.PropertyValue : propertyValue);
	}

	protected void WriteElementAttributes(Element element, PropertyContext context)
	{
		if (element is IQualifiedObject qualifiedObject && qualifiedObject.Name != null)
		{
			WritePropertyForElement(element, "Name", qualifiedObject.Name.ToEncodedString(), context);
		}
		if (!string.IsNullOrEmpty(element.Facade))
		{
			WritePropertyForElement(element, "Facade", element.Facade, context);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Cannot remove the method despite it no longer being necesarry since it might be used by clients")]
	protected void WriteConnectableAttributes(Connectable connectable, PropertyContext context)
	{
		WriteElementAttributes(connectable, context);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	protected void WriteWireableAttributes(Wireable wireable, WireableAttributes attributes, PropertyContext context)
	{
		WriteConnectableAttributes(wireable, context);
		if (!string.IsNullOrEmpty(wireable.Identifier))
		{
			IModelGeneratorContext modelGeneratorContext = _modelGeneratorContexts.Peek();
			WritePropertyForElement(wireable, "Id", EscapeIdentifier(modelGeneratorContext.MapWirableIdentifier(wireable)), context);
		}
		if (wireable.Terminals.Count > 0)
		{
			if ((attributes & WireableAttributes.AllTerminals) == WireableAttributes.AllTerminals)
			{
				WriteWireableTerminalAttributes(wireable, writeUnconnectedTerminals: true, context);
			}
			else if ((attributes & WireableAttributes.ConnectedTerminals) == WireableAttributes.ConnectedTerminals)
			{
				WriteWireableTerminalAttributes(wireable, writeUnconnectedTerminals: false, context);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected void WriteViewElementAttributes(IViewElement viewElement, ViewModelAttributes attributes, PropertyContext context)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		IModelGeneratorContext modelGeneratorContext = _modelGeneratorContexts.Peek();
		Rect bounds = modelGeneratorContext.MapViewElementBounds(viewElement);
		if (IsTopLeft(attributes))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				bounds.Left.FormatWithLimitedPrecision(3),
				bounds.Top.FormatWithLimitedPrecision(3)
			});
			WritePropertyForElement((Element)viewElement, "TopLeft", stringBuilder.ToString(), context);
		}
		else if (IsBounds(attributes))
		{
			WritePropertyForElement((Element)viewElement, "Bounds", bounds.ToXmlString(), context);
		}
		else if (IsSize(attributes))
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				bounds.Width.FormatWithLimitedPrecision(3),
				bounds.Height.FormatWithLimitedPrecision(3)
			});
			WritePropertyForElement((Element)viewElement, "Size", stringBuilder2.ToString(), context);
		}
		else
		{
			if ((attributes & ViewModelAttributes.Top) == ViewModelAttributes.Top)
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.Append(bounds.Top.FormatWithLimitedPrecision(3));
				WritePropertyForElement((Element)viewElement, "Top", stringBuilder3.ToString(), context);
			}
			if ((attributes & ViewModelAttributes.Left) == ViewModelAttributes.Left)
			{
				StringBuilder stringBuilder4 = new StringBuilder();
				stringBuilder4.Append(bounds.Left.FormatWithLimitedPrecision(3));
				WritePropertyForElement((Element)viewElement, "Left", stringBuilder4.ToString(), context);
			}
			if ((attributes & ViewModelAttributes.Width) == ViewModelAttributes.Width)
			{
				StringBuilder stringBuilder5 = new StringBuilder();
				stringBuilder5.Append(bounds.Width.FormatWithLimitedPrecision(3));
				WritePropertyForElement((Element)viewElement, "Width", stringBuilder5.ToString(), context);
			}
			if ((attributes & ViewModelAttributes.Height) == ViewModelAttributes.Height)
			{
				StringBuilder stringBuilder6 = new StringBuilder();
				stringBuilder6.Append(bounds.Height.FormatWithLimitedPrecision(3));
				WritePropertyForElement((Element)viewElement, "Height", stringBuilder6.ToString(), context);
			}
		}
		if (!string.IsNullOrEmpty(viewElement.Template))
		{
			WritePropertyForElement((Element)viewElement, "Template", viewElement.Template, context);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	protected void WriteWireableViewModelAttributes<T>(T wireable, WireableAttributes wireableAttributes, ViewModelAttributes viewModelAttributes, PropertyContext context) where T : Wireable, IViewElement
	{
		WriteWireableAttributes(wireable, wireableAttributes, context);
		WriteViewElementAttributes(wireable, viewModelAttributes, context);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	protected void WriteNodeAttributes(Node node, WireableAttributes wireableAttributes, ViewModelAttributes viewModelAttributes, PropertyContext context)
	{
		WriteWireableViewModelAttributes(node, wireableAttributes, viewModelAttributes, context);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	protected void WriteBorderNodeAttributes(BorderNode borderNode, WireableAttributes wireableAttributes, ViewModelAttributes viewModelAttributes, PropertyContext context)
	{
		WriteWireableViewModelAttributes(borderNode, wireableAttributes | WireableAttributes.AllTerminals, viewModelAttributes, context);
	}

	protected void WriteDiagramAttributes(Diagram diagram, ViewModelAttributes viewModelAttributes, PropertyContext context)
	{
		WriteWireableViewModelAttributes(diagram, WireableAttributes.None, viewModelAttributes, context);
	}

	protected void WriteStructureAttributes(Structure structure, ViewModelAttributes viewModelAttributes, PropertyContext context)
	{
		WriteWireableViewModelAttributes(structure, WireableAttributes.None, viewModelAttributes, context);
		if (!structure.AutoGrow)
		{
			WritePropertyForElement(structure, "AutoGrow", structure.AutoGrow.ToXmlString(), context);
		}
	}

	protected void WriteDefinitionAttributes(Definition definition, PropertyContext context)
	{
		if (!string.IsNullOrEmpty(definition.OverridingModelDefinitionType))
		{
			WritePropertyForElement(definition, "OverridingModelDefinitionType", definition.OverridingModelDefinitionType, context);
		}
	}

	private void WriteWireableTerminalAttributes(Wireable wireable, bool writeUnconnectedTerminals, PropertyContext propertyContext)
	{
		if (_modelGeneratorContexts.Count == 0)
		{
			throw new InvalidOperationException("must have a wire context to determine if a terminal should write its wire");
		}
		IModelGeneratorContext modelGeneratorContext = _modelGeneratorContexts.Peek();
		StringBuilder stringBuilder = new StringBuilder();
		string text = string.Empty;
		for (int i = 0; i < wireable.WireableTerminals.Count; i++)
		{
			WireableTerminal wireableTerminal = wireable.WireableTerminals[i];
			if (string.IsNullOrEmpty(wireableTerminal.Identifier))
			{
				throw new InvalidOperationException("cannot have a empty or null identifier for a terminal");
			}
			if (wireableTerminal.Connected)
			{
				Wire wire = wireableTerminal.ConnectedWireTerminal.Wire;
				if (modelGeneratorContext.ShouldGenerateWireForTerminal(wire.Identifier, wireableTerminal.Connectable.Identifier, wireableTerminal.Identifier))
				{
					string text2 = EscapeIdentifier(modelGeneratorContext.MapWireIdentifier(wire.Identifier, wireableTerminal.Wireable.Identifier, wireableTerminal.Identifier));
					string text3 = EscapeIdentifier(wireableTerminal.Identifier);
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}={2}", new object[3] { text, text3, text2 });
					text = ", ";
				}
				else if (writeUnconnectedTerminals)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
					{
						text,
						EscapeIdentifier(wireableTerminal.Identifier)
					});
					text = ", ";
				}
			}
			else if (writeUnconnectedTerminals)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					text,
					EscapeIdentifier(wireableTerminal.Identifier)
				});
				text = ", ";
			}
		}
		if (stringBuilder.Length > 0)
		{
			WritePropertyForElement(wireable, "Terminals", stringBuilder.ToString(), propertyContext);
		}
	}

	protected void WriteTerminal(WireableTerminal terminal, TerminalAttributes attributes, PropertyContext propertyContext)
	{
		XmlWriter.WriteStartElement("Terminal");
		WriteTerminalAttributes(terminal, attributes, propertyContext);
		XmlWriter.WriteEndElement();
	}

	protected void WriteTerminalAttributes(WireableTerminal terminal, TerminalAttributes attributes, PropertyContext propertyContext)
	{
		if (string.IsNullOrEmpty(terminal.Identifier))
		{
			throw new InvalidOperationException("cannot writer out terminal with empty or null identifier");
		}
		WritePropertyForElement(terminal, "Id", EscapeIdentifier(terminal.Identifier), propertyContext);
		if ((attributes & TerminalAttributes.Name) == TerminalAttributes.Name && !string.IsNullOrEmpty(terminal.Name))
		{
			WritePropertyForElement(terminal, "Name", terminal.Name, propertyContext);
		}
		if ((attributes & TerminalAttributes.Direction) == TerminalAttributes.Direction)
		{
			WritePropertyForElement(terminal, "Direction", terminal.Direction.ToString(), propertyContext);
		}
		if ((attributes & TerminalAttributes.Usage) == TerminalAttributes.Usage)
		{
			WritePropertyForElement(terminal, "Usage", terminal.Usage.ToString(), propertyContext);
		}
		if ((attributes & TerminalAttributes.Wire) == TerminalAttributes.Wire && terminal.Connected)
		{
			string propertyValue = EscapeIdentifier(terminal.ConnectedTerminal.Connectable.Identifier);
			WritePropertyForElement(terminal, "Wire", propertyValue, propertyContext);
		}
		if ((attributes & TerminalAttributes.DataType) == TerminalAttributes.DataType && terminal.DataType != null)
		{
			WritePropertyForElement(terminal, "DataType", InlineWriter.ToEncodedType(terminal.DataType), propertyContext);
		}
		WriteTerminalGeometryAttributes(terminal, attributes, propertyContext);
	}

	protected void WriteTerminalGeometryAttributes(WireableTerminal terminal, TerminalAttributes attributes, PropertyContext propertyContext)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if ((attributes & TerminalAttributes.Hotspot) == TerminalAttributes.Hotspot)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				terminal.RelativeHotspotX.FormatWithLimitedPrecision(3),
				terminal.RelativeHotspotY.FormatWithLimitedPrecision(3)
			});
			WritePropertyForElement(terminal, "Hotspot", stringBuilder.ToString(), propertyContext);
		}
		if (IsTopLeft(attributes))
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				terminal.Left.FormatWithLimitedPrecision(3),
				terminal.Top.FormatWithLimitedPrecision(3)
			});
			WritePropertyForElement(terminal, "TopLeft", stringBuilder2.ToString(), propertyContext);
			return;
		}
		if (IsBounds(attributes))
		{
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { terminal.Bounds.ToXmlString() });
			WritePropertyForElement(terminal, "Bounds", stringBuilder3.ToString(), propertyContext);
			return;
		}
		if (IsSize(attributes))
		{
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder4.AppendFormat(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				terminal.Width.FormatWithLimitedPrecision(3),
				terminal.Height.FormatWithLimitedPrecision(3)
			});
			WritePropertyForElement(terminal, "Size", stringBuilder4.ToString(), propertyContext);
			return;
		}
		if ((attributes & TerminalAttributes.Top) == TerminalAttributes.Top)
		{
			StringBuilder stringBuilder5 = new StringBuilder();
			stringBuilder5.Append(terminal.Top.FormatWithLimitedPrecision(3));
			WritePropertyForElement(terminal, "Top", stringBuilder5.ToString(), propertyContext);
		}
		if ((attributes & TerminalAttributes.Left) == TerminalAttributes.Left)
		{
			StringBuilder stringBuilder6 = new StringBuilder();
			stringBuilder6.Append(terminal.Left.FormatWithLimitedPrecision(3));
			WritePropertyForElement(terminal, "Left", stringBuilder6.ToString(), propertyContext);
		}
		if ((attributes & TerminalAttributes.Width) == TerminalAttributes.Width)
		{
			StringBuilder stringBuilder7 = new StringBuilder();
			stringBuilder7.Append(terminal.Width.FormatWithLimitedPrecision(3));
			WritePropertyForElement(terminal, "Width", stringBuilder7.ToString(), propertyContext);
		}
		if ((attributes & TerminalAttributes.Height) == TerminalAttributes.Height)
		{
			StringBuilder stringBuilder8 = new StringBuilder();
			stringBuilder8.Append(terminal.Height.FormatWithLimitedPrecision(3));
			WritePropertyForElement(terminal, "Height", stringBuilder8.ToString(), propertyContext);
		}
	}

	protected void WriteWireAttributes(Wire wire, bool writeRelative, PropertyContext propertyContext)
	{
		if (!writeRelative)
		{
			throw new ArgumentException("Writing wire joints in absolute coordinates is not supported", "writeRelative");
		}
		if (_modelGeneratorContexts.Count == 0)
		{
			throw new InvalidOperationException("must have a wire context to determine if a terminal should write its wire");
		}
		IModelGeneratorContext modelGeneratorContext = _modelGeneratorContexts.Peek();
		WriteConnectableAttributes(wire, propertyContext);
		if (!string.IsNullOrEmpty(wire.Identifier))
		{
			WritePropertyForElement(wire, "Id", EscapeIdentifier(wire.Identifier), propertyContext);
		}
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<WireJoint, int> dictionary = new Dictionary<WireJoint, int>();
		int num = 0;
		string text = string.Empty;
		int num2 = modelGeneratorContext.MapWireStartJointIndex(wire.Identifier, wire.Joints.IndexOf(wire.StartJoint));
		if (num2 != -1)
		{
			IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable = wire.WalkJoints(wire.Joints[num2]);
			foreach (AdjacentOrderedPair<WireJoint> item in enumerable)
			{
				double previousX = ((item.Previous != null) ? item.Previous.X : double.NaN);
				double previousY = ((item.Previous != null) ? item.Previous.Y : double.NaN);
				if (item.IsBranch)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}B({1})", new object[2]
					{
						text,
						dictionary[item.Previous]
					});
				}
				switch (item.Current.Purpose)
				{
				case WireJointPurpose.TerminalEnd:
				case WireJointPurpose.TerminalBranch:
				{
					WireableTerminal connectedWireableTerminal = item.Current.Terminal.ConnectedWireableTerminal;
					if (modelGeneratorContext.ShouldGenerateJointForTerminal(connectedWireableTerminal.Wireable.Identifier, connectedWireableTerminal.Identifier))
					{
						string text2 = EscapeIdentifier(modelGeneratorContext.MapWirableIdentifier(connectedWireableTerminal.Wireable));
						string text3 = EscapeIdentifier(connectedWireableTerminal.Identifier);
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}N({1}:{2})", new object[3] { text, text2, text3 });
					}
					else
					{
						AppendWireJointMovement(stringBuilder, previousX, previousY, text, item.Current);
					}
					break;
				}
				case WireJointPurpose.End:
				case WireJointPurpose.Branch:
				case WireJointPurpose.Bend:
					AppendWireJointMovement(stringBuilder, previousX, previousY, text, item.Current);
					break;
				}
				dictionary.Add(item.Current, num);
				num++;
				text = " ";
			}
		}
		string value = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(value))
		{
			XmlWriter.WriteAttributeString("Joints", value);
		}
	}

	protected void WriteVerticalGrowNodeAttributes<T>(T node, PropertyContext propertyContext) where T : Node, IVerticalGrowNode
	{
		XmlWriter.WriteAttributeString("VerticalChunkCount", node.VerticalChunkCount.ToString(CultureInfo.InvariantCulture));
		WriteNodeAttributes(node, WireableAttributes.ConnectedTerminals, ViewModelAttributes.Bounds, propertyContext);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string EscapeIdentifier(string identifier)
	{
		return QualifiedName.EncodeIdentifier(identifier);
	}

	protected void WriteWire(Wire wire, string name, string ns, PropertyContext propertyContext)
	{
		XmlWriter.WriteStartElement(name, ns);
		WriteWireAttributes(wire, writeRelative: true, propertyContext);
		XmlWriter.WriteEndElement();
	}

	private static bool IsSize(ViewModelAttributes attributes)
	{
		if ((attributes & ViewModelAttributes.Top) != ViewModelAttributes.Top && (attributes & ViewModelAttributes.Left) != ViewModelAttributes.Left && (attributes & ViewModelAttributes.Width) == ViewModelAttributes.Width)
		{
			return (attributes & ViewModelAttributes.Height) == ViewModelAttributes.Height;
		}
		return false;
	}

	private static bool IsBounds(ViewModelAttributes attributes)
	{
		if ((attributes & ViewModelAttributes.Top) == ViewModelAttributes.Top && (attributes & ViewModelAttributes.Left) == ViewModelAttributes.Left && (attributes & ViewModelAttributes.Width) == ViewModelAttributes.Width)
		{
			return (attributes & ViewModelAttributes.Height) == ViewModelAttributes.Height;
		}
		return false;
	}

	private static bool IsTopLeft(ViewModelAttributes attributes)
	{
		if ((attributes & ViewModelAttributes.Top) == ViewModelAttributes.Top && (attributes & ViewModelAttributes.Left) == ViewModelAttributes.Left && (attributes & ViewModelAttributes.Width) != ViewModelAttributes.Width)
		{
			return (attributes & ViewModelAttributes.Height) != ViewModelAttributes.Height;
		}
		return false;
	}

	private static bool IsSize(TerminalAttributes attributes)
	{
		if ((attributes & TerminalAttributes.Top) != TerminalAttributes.Top && (attributes & TerminalAttributes.Left) != TerminalAttributes.Left && (attributes & TerminalAttributes.Width) == TerminalAttributes.Width)
		{
			return (attributes & TerminalAttributes.Height) == TerminalAttributes.Height;
		}
		return false;
	}

	private static bool IsBounds(TerminalAttributes attributes)
	{
		if ((attributes & TerminalAttributes.Top) == TerminalAttributes.Top && (attributes & TerminalAttributes.Left) == TerminalAttributes.Left && (attributes & TerminalAttributes.Width) == TerminalAttributes.Width)
		{
			return (attributes & TerminalAttributes.Height) == TerminalAttributes.Height;
		}
		return false;
	}

	private static bool IsTopLeft(TerminalAttributes attributes)
	{
		if ((attributes & TerminalAttributes.Top) == TerminalAttributes.Top && (attributes & TerminalAttributes.Left) == TerminalAttributes.Left && (attributes & TerminalAttributes.Width) != TerminalAttributes.Width)
		{
			return (attributes & TerminalAttributes.Height) != TerminalAttributes.Height;
		}
		return false;
	}

	private void AppendWireJointMovement(StringBuilder jointsString, double previousX, double previousY, string spacer, WireJoint joint)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (!double.IsNaN(previousX) && WireJoint.JointEqual(previousX, joint.X))
		{
			jointsString.AppendFormat(CultureInfo.InvariantCulture, "{0}v({1})", new object[2]
			{
				spacer,
				(joint.Y - previousY).FormatWithLimitedPrecision(3)
			});
		}
		else if (!double.IsNaN(previousY) && WireJoint.JointEqual(previousY, joint.Y))
		{
			jointsString.AppendFormat(CultureInfo.InvariantCulture, "{0}h({1})", new object[2]
			{
				spacer,
				(joint.X - previousX).FormatWithLimitedPrecision(3)
			});
		}
		else if (double.IsNaN(previousX) || double.IsNaN(previousY))
		{
			Point val = _modelGeneratorContexts.Peek().MapWireStartPoint(joint.Wire.Identifier, joint.Point);
			jointsString.AppendFormat(CultureInfo.InvariantCulture, "{0}M({1},{2})", new object[3]
			{
				spacer,
				val.X.FormatWithLimitedPrecision(3),
				val.Y.FormatWithLimitedPrecision(3)
			});
		}
		else
		{
			jointsString.AppendFormat(CultureInfo.InvariantCulture, "{0}m({1},{2})", new object[3]
			{
				spacer,
				(joint.X - previousX).FormatWithLimitedPrecision(3),
				(joint.Y - previousY).FormatWithLimitedPrecision(3)
			});
		}
	}
}
