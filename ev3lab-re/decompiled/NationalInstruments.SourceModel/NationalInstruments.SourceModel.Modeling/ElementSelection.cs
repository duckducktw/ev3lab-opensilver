using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling;

public class ElementSelection
{
	private class TemporaryWire
	{
		public WireSplit Split { get; private set; }

		public Wire NewWire { get; private set; }

		public Dictionary<WireJoint, WireJoint> Mappings { get; private set; }

		public TemporaryWire(WireSplit split, Wire newWire, Dictionary<WireJoint, WireJoint> mappings)
		{
			Split = split;
			NewWire = newWire;
			Mappings = mappings;
		}
	}

	internal class SegmentedWire
	{
		public string Identifier { get; set; }

		public List<WireSegment> Segments { get; private set; }

		public SegmentedWire()
		{
			Segments = new List<WireSegment>();
		}
	}

	internal class WireSplit
	{
		public Wire OriginalWire { get; private set; }

		public List<SegmentedWire> SegmentedWires { get; private set; }

		public WireSplit(Wire originalWire)
		{
			OriginalWire = originalWire;
			SegmentedWires = new List<SegmentedWire>();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Element> SelectedElements { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IDictionary<Wire, List<WireSegment>> SelectedWires { get; private set; }

	public ElementSelection()
	{
		SelectedElements = new List<Element>();
		SelectedWires = new Dictionary<Wire, List<WireSegment>>();
	}

	public void Delete()
	{
		foreach (Element selectedElement in SelectedElements)
		{
			selectedElement.Delete();
		}
		foreach (KeyValuePair<Wire, List<WireSegment>> selectedWire in SelectedWires)
		{
			selectedWire.Key.DeleteSegments(selectedWire.Value, selectedWire.Key.GetWiringBehavior());
		}
	}

	public void Copy(Stream stream)
	{
		Copy(stream, new Dictionary<string, string>());
	}

	public void Copy(Stream stream, Dictionary<string, string> data)
	{
		if (data == null)
		{
			throw new ArgumentException("Data must be non-null", "data");
		}
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "    ";
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
		XmlWriter xmlWriter = XmlWriter.Create(stream, xmlWriterSettings);
		MergeScriptBuilder builder = new MergeScriptBuilder();
		foreach (KeyValuePair<string, string> datum in data)
		{
			builder.AddData(datum.Key, datum.Value);
		}
		builder.BeginMergeGroup(".");
		List<WireSplit> list = CreateWireSplits();
		ElementSelectionModelGeneratorContext context = CreateModelGeneratorContext(list);
		List<TemporaryWire> list2 = CreateTemporaryWires(list);
		foreach (TemporaryWire item in list2)
		{
			context.MergeJointMapping(item.Split.OriginalWire.Identifier, item.Mappings);
			string code = item.Split.OriginalWire.Model.GenerateElementToString(item.NewWire, PropertyContext.EmptyContext, context);
			builder.AddItem(new MergeItemInfo(code));
		}
		List<Element> list3 = new List<Element>(SelectedElements);
		list3.AddRange(SelectedElements.OfType<IMergeSource>().SelectMany((IMergeSource x) => x.ItemsToAddToSelection));
		list3 = list3.Distinct().ToList();
		list3.SelectMany((Element x) => x.GetSelfAndDescendantsBreadthFirst(null)).OfType<IMergeSource>().ForEach((IMergeSource x) =>
		{
			x.AddFusedParameters(builder);
		});
		IEnumerable<MergeElementInfo> infos = from child in list3
			where child.Model != null
			select new MergeElementInfo(child)
			{
				WiringContext = context
			};
		builder.AddElements(infos);
		builder.EndMergeGroup();
		builder.WriteToStream(xmlWriter);
		xmlWriter.Flush();
		stream.Flush();
	}

	public CloneResult Clone(ICompositionHost host)
	{
		List<WireSplit> list = CreateWireSplits();
		ElementSelectionModelGeneratorContext context = CreateModelGeneratorContext(list);
		List<ModelParserResult> list2 = new List<ModelParserResult>();
		List<TemporaryWire> source = CreateTemporaryWires(list);
		list2.AddRange(SelectedElements.Select((Element element) => CloneElement(element, element.Model, context, host)));
		list2.AddRange(source.Select((TemporaryWire tempWire) => CloneElement(tempWire.NewWire, tempWire.Split.OriginalWire.Model, context, host)));
		ModelParserResult modelParserResult = list2.Inject(new ModelParserResult(), (ModelParserResult accum, ModelParserResult result) =>
		{
			accum.Merge(result);
			return accum;
		});
		return new CloneResult((Enumerable.Count(SelectedElements) == 1) ? list2.First().RootElement : null, modelParserResult.WireDescriptions);
	}

	private ElementSelectionModelGeneratorContext CreateModelGeneratorContext(List<WireSplit> wireSplits)
	{
		List<SelectedWireableInfo> list = CreateSelectedWireableInfo();
		IEnumerable<SelectedWireInfo> first = CreateSelectedWireInfo(list);
		IEnumerable<SelectedWireInfo> second = CreateSelectedSplitWireInfo(wireSplits, list);
		return new ElementSelectionModelGeneratorContext(first.Concat(second), list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ModelParserResult CloneElement(Element element, IModel model, IModelGeneratorContext wireContext, ICompositionHost host)
	{
		string code = model.GenerateElementToString(element, PropertyContext.EmptyContext, wireContext);
		SourceFileParser sourceFileParser = host.CreateInstance<SourceFileParser>();
		return sourceFileParser.ParseTopLevelElement(code);
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Modeling.WireSegment>", Justification = "TODO")]
	private List<WireSplit> CreateWireSplits()
	{
		List<WireSplit> list = new List<WireSplit>();
		foreach (KeyValuePair<Wire, List<WireSegment>> selectedWire in SelectedWires)
		{
			List<WireSegment> list2 = new List<WireSegment>(selectedWire.Value);
			WireSplit wireSplit = new WireSplit(selectedWire.Key);
			list.Add(wireSplit);
			while (list2.Count > 0)
			{
				SegmentedWire segmentedWire = new SegmentedWire();
				wireSplit.SegmentedWires.Add(segmentedWire);
				new List<WireSegment>();
				Stack<WireSegment> stack = new Stack<WireSegment>();
				List<WireSegment> list3 = new List<WireSegment>();
				stack.Push(list2[0]);
				list3.Add(list2[0]);
				while (stack.Count > 0)
				{
					WireSegment wireSegment = stack.Pop();
					segmentedWire.Segments.Add(wireSegment);
					list2.Remove(wireSegment);
					List<WireSegment> adjacentSegments = selectedWire.Key.GetAdjacentSegments(wireSegment);
					foreach (WireSegment item in adjacentSegments)
					{
						foreach (WireSegment item2 in selectedWire.Value)
						{
							if (item.HasSameJoints(item2) && !list3.Contains(item2))
							{
								stack.Push(item2);
								list3.Add(item2);
							}
						}
					}
				}
			}
		}
		GenerateSegmentedWireIdentifiers(list, SelectedElements.OfType<Connectable>());
		return list;
	}

	private List<TemporaryWire> CreateTemporaryWires(List<WireSplit> splits)
	{
		List<TemporaryWire> list = new List<TemporaryWire>();
		foreach (WireSplit split in splits)
		{
			foreach (SegmentedWire segmentedWire in split.SegmentedWires)
			{
				Wire wire = Wire.CreateWireFromSegments(segmentedWire.Segments, out var jointMapping);
				wire.Identifier = segmentedWire.Identifier;
				CopyAndConnectElementsToJointsForWireGeneration(wire, jointMapping);
				wire.CopyPropertiesFrom(segmentedWire.Segments.First().Wire);
				list.Add(new TemporaryWire(split, wire, jointMapping));
			}
		}
		return list;
	}

	private void CopyAndConnectElementsToJointsForWireGeneration(Wire newWire, Dictionary<WireJoint, WireJoint> oldAndNewJoints)
	{
		foreach (KeyValuePair<WireJoint, WireJoint> oldAndNewJoint in oldAndNewJoints)
		{
			if (oldAndNewJoint.Key.Terminal == null)
			{
				continue;
			}
			Connectable connectable = oldAndNewJoint.Key.Terminal.ConnectedTerminal.Connectable;
			if (!SelectedElements.Contains(connectable))
			{
				continue;
			}
			Connectable connectable2 = (Connectable)Activator.CreateInstance(connectable.GetType());
			connectable2.Terminals.Clear();
			connectable2.Identifier = connectable.Identifier;
			foreach (Terminal terminal2 in connectable.Terminals)
			{
				Terminal terminal = (Terminal)Activator.CreateInstance(terminal2.GetType());
				terminal.Identifier = terminal2.Identifier;
				connectable2.Terminals.Add(terminal);
			}
			int index = oldAndNewJoint.Key.Terminal.ConnectedTerminal.Index;
			WireTerminal wireTerminal = newWire.WireTerminals.AddNew();
			wireTerminal.ConnectedTerminal = connectable2.Terminals[index];
			wireTerminal.Joint = oldAndNewJoint.Value;
		}
	}

	private void GenerateSegmentedWireIdentifiers(List<WireSplit> wireSplits, IEnumerable<Connectable> connectables)
	{
		foreach (WireSplit wireSplit in wireSplits)
		{
			wireSplit.SegmentedWires[0].Identifier = wireSplit.OriginalWire.Identifier;
			for (int i = 1; i < wireSplit.SegmentedWires.Count; i++)
			{
				int num = 0;
				string identifier = "w0";
				while (connectables.Any((Connectable c) => c.Identifier == identifier))
				{
					identifier = string.Format(CultureInfo.InvariantCulture, "w{0}", new object[1] { num });
					num++;
				}
				wireSplit.SegmentedWires[i].Identifier = identifier;
			}
		}
	}

	private IEnumerable<SelectedWireInfo> CreateSelectedSplitWireInfo(IEnumerable<WireSplit> wireSplits, IEnumerable<SelectedWireableInfo> wireableFragments)
	{
		foreach (WireSplit split in wireSplits)
		{
			Diagram diagram = split.OriginalWire.Diagram;
			bool hasTerminals = false;
			WireJoint startJoint = null;
			Point startJointPoint = default;
			List<SelectedWireSplitInfo> splits = new List<SelectedWireSplitInfo>();
			foreach (SegmentedWire segmentedWire in split.SegmentedWires)
			{
				IEnumerable<WireTerminal> enumerable = from s in segmentedWire.Segments
					where s.FirstJoint.Terminal != null || s.SecondJoint.Terminal != null
					select s.FirstJoint.Terminal ?? s.SecondJoint.Terminal;
				foreach (WireTerminal terminal in enumerable)
				{
					Func<SelectedWireableInfo, bool> predicate = (SelectedWireableInfo f) => f.Wireable.Identifier == terminal.ConnectedWireableTerminal.Wireable.Identifier;
					SelectedWireableInfo selectedWireableInfo = wireableFragments.FirstOrDefault(predicate);
					if (selectedWireableInfo != null)
					{
						splits.Add(new SelectedWireSplitInfo(segmentedWire.Identifier, selectedWireableInfo.NewWireableId, terminal.Identifier));
						hasTerminals = true;
					}
				}
			}
			if (!hasTerminals)
			{
				IEnumerable<WireJoint> segmentedJoints = split.SegmentedWires.SelectMany((SegmentedWire s1) => s1.Segments.SelectMany((WireSegment wireSegment) => wireSegment.Joints)).Distinct();
				startJoint = segmentedJoints.First((WireJoint j) => j.AdjacentJoints.Intersect(segmentedJoints).Count() == 1);
				startJointPoint = diagram.TransformPoint(startJoint.Point, startJoint.Wire.Diagram.RootDiagram);
			}
			yield return new SelectedWireInfo(split.OriginalWire.Identifier, startJoint, startJointPoint, splits, !hasTerminals);
		}
	}

	private List<SelectedWireableInfo> CreateSelectedWireableInfo()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		List<SelectedWireableInfo> list = new List<SelectedWireableInfo>();
		foreach (Wireable item in SelectedElements.OfType<Wireable>())
		{
			if (item is Node node)
			{
				list.Add(new SelectedWireableInfo(node, node.Diagram.TransformRect(node.Bounds, node.Diagram.RootDiagram)));
				if (node is Structure structure)
				{
					foreach (BorderNode borderNode in structure.BorderNodes)
					{
						list.Add(new SelectedWireableInfo(borderNode, borderNode.Bounds));
					}
				}
			}
			if (!(item is NestedDiagram { Structure: not null } nestedDiagram))
			{
				continue;
			}
			foreach (BorderNode borderNode2 in nestedDiagram.Structure.BorderNodes)
			{
				list.Add(new SelectedWireableInfo(borderNode2, borderNode2.Bounds));
			}
		}
		List<string> list2 = list.Select((SelectedWireableInfo w) => w.Wireable.Identifier).ToList();
		List<IGrouping<string, SelectedWireableInfo>> list3 = (from w in list
			group w by w.Wireable.Identifier).ToList();
		foreach (IGrouping<string, SelectedWireableInfo> item2 in list3)
		{
			if (item2.Count() <= 1)
			{
				continue;
			}
			IEnumerable<SelectedWireableInfo> enumerable = item2.Skip(1);
			foreach (SelectedWireableInfo item3 in enumerable)
			{
				int num = 1;
				string format = "id{0}";
				string text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { num });
				while (list2.Contains(text))
				{
					num++;
					text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { num });
				}
				item3.NewWireableId = text;
				list2.Add(text);
			}
		}
		return list;
	}

	private IEnumerable<SelectedWireInfo> CreateSelectedWireInfo(IEnumerable<SelectedWireableInfo> wireableInfo)
	{
		List<Wireable> wireables = wireableInfo.Select((SelectedWireableInfo w) => w.Wireable).ToList();
		List<WireableTerminal> wireableTerminals = wireables.SelectMany((Wireable w) => w.WireableTerminals).ToList();
		foreach (Wire wire in SelectedElements.OfType<Wire>())
		{
			if (wire.ConnectedWireables.Intersect(wireables).Any())
			{
				WireJoint startJoint = wire.Joints.First((WireJoint j) => j.Terminal != null && wireableTerminals.Contains(j.Terminal.ConnectedWireableTerminal));
				yield return new SelectedWireInfo(wire.Identifier, startJoint, startJoint.Point, Enumerable.Empty<SelectedWireSplitInfo>(), requiresJointMappings: false);
			}
			else
			{
				WireJoint startJoint2 = wire.Joints.First((WireJoint j) => j.AdjacentJoints.Count == 1);
				yield return new SelectedWireInfo(startPointInRoot: wire.Diagram.TransformPoint(startJoint2.Point, wire.Diagram.RootDiagram), wireId: wire.Identifier, startJoint: startJoint2, splits: Enumerable.Empty<SelectedWireSplitInfo>(), requiresJointMappings: false);
			}
		}
	}
}
