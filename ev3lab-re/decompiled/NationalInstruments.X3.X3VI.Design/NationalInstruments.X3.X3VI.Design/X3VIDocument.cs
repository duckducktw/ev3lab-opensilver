using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.Designer;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(X3VIDocument))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class X3VIDocument : VIDocument
{
	public new const string DefaultDocumentName = "";

	public const string HasDisplayAdornersExpandedPropertyName = "HasDisplayAdornersExpanded";

	public const string NodesRectPropertyName = "NodesRect";

	private int _displayAdornersExpandedCount;

	private Rect _nodesRect;

	public bool IsGraphProgrammingDocument { get; set; }

	public override DocumentEditControl ActiveEditControl => Editors.Where((DocumentEditControl t) => t is X3VIDiagramControl).SingleOrDefault();

	public X3VIDiagramControl X3VIDiagramControl => ActiveEditControl as X3VIDiagramControl;

	public override int InitialEditorIndex => 0;

	public bool HasDisplayAdornersExpanded => _displayAdornersExpandedCount != 0;

	public Rect NodesRect
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _nodesRect;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(value == _nodesRect))
			{
				_nodesRect = value;
				NotifyPropertyChanged("NodesRect");
			}
		}
	}

	protected override void ArrowPressed(ArrowDirection arrowDirection)
	{
		if (!IsGraphProgrammingDocument)
		{
			base.ArrowPressed(arrowDirection);
		}
	}

	protected override void OnDeleteSelection(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteSelectionCore();
	}

	private void DeleteSelectionCore()
	{
		if (!(GetSelectionTool() is X3SelectionTool x3SelectionTool) || !x3SelectionTool.SelectedItems.Any())
		{
			return;
		}
		IEnumerable<Element> source = x3SelectionTool.SelectedItems.Select((IDesignerItem a) => a.Model);
		MovementHelper fakeMovementContext = new MovementHelper(X3VIDiagramControl.Designer);
		IEnumerable<ReparentingInformation> enumerable = source.Select((Element element) => new ReparentingInformation(element, fakeMovementContext));
		ILookup<IDesignerParent, ReparentingInformation> lookup = enumerable.ToLookup((ReparentingInformation info) => info.CurrentDesignerParent);
		X3DiagramCanvasHelper x3DiagramCanvasHelper = X3VIDiagramControl.X3DiagramCanvasHelper;
		using IActiveTransaction activeTransaction = x3SelectionTool.TransactionManager.BeginTransaction("Delete selection and snap", TransactionPurpose.User);
		activeTransaction.AddTag(new BasicTag("X3DoUnsnapSnap"));
		fakeMovementContext.ChangeParents(enumerable, null);
		X3Log.DebugLog.Assert(Enumerable.Count(lookup) == 1, "unexpected lookup.Count()");
		foreach (IGrouping<IDesignerParent, ReparentingInformation> item in lookup)
		{
			IDesignerParent key = item.Key;
			if (key is DiagramCanvas)
			{
				DiagramCanvas diagramCanvas = (DiagramCanvas)key;
				x3DiagramCanvasHelper.RemoveChildren(item, diagramCanvas, IsGraphProgrammingDocument);
				x3DiagramCanvasHelper.UpdatePositions(item, diagramCanvas, IsGraphProgrammingDocument);
				x3DiagramCanvasHelper.FinishPlacement();
			}
		}
		x3SelectionTool.OnDragLeave();
		x3SelectionTool.DeleteSelectedItems();
		using (IActiveTransaction activeTransaction2 = x3SelectionTool.TransactionManager.BeginTransaction("SnapOnDelete", TransactionPurpose.NonUser))
		{
			x3DiagramCanvasHelper.SnapOnDelete();
			activeTransaction2.Commit();
		}
		activeTransaction.Commit();
	}

	public override void CutSelection()
	{
		SelectionTool selectionTool = GetSelectionTool();
		if (selectionTool != null)
		{
			selectionTool.CopySelectedItemsToClipboard(SerializationReason.Cut);
			DeleteSelectionCore();
		}
	}

	public override IEnumerable<IDocumentEditControlInfo> CreateDefaultEditControls()
	{
		List<IDocumentEditControlInfo> list = new List<IDocumentEditControlInfo>(base.CreateDefaultEditControls());
		list.DeleteWhere((IDocumentEditControlInfo a) => a is DocumentEditControlInfo<VIDiagramControl>);
		DocumentEditControlInfo<X3VIDiagramControl> item = new DocumentEditControlInfo<X3VIDiagramControl>(this, VirtualInstrument.BlockDiagram, "Block Diagram", string.Empty, string.Empty);
		list.Insert(0, item);
		return list;
	}

	public void ResetDisplayAdornersExpandedCount()
	{
		_displayAdornersExpandedCount = 0;
		NotifyPropertyChanged("HasDisplayAdornersExpanded");
	}

	public void IncrementDisplayAdornersExpandedCount()
	{
		X3Log.DebugLog.Assert(_displayAdornersExpandedCount >= 0, "Warning: _displayAdornersExpandedCount < 0 in IncrementDisplayAdornersExpandedCount");
		_displayAdornersExpandedCount++;
		NotifyPropertyChanged("HasDisplayAdornersExpanded");
	}

	public void DecrementDisplayAdornersExpandedCount()
	{
		_displayAdornersExpandedCount--;
		NotifyPropertyChanged("HasDisplayAdornersExpanded");
		X3Log.DebugLog.Assert(_displayAdornersExpandedCount >= 0, "Warning: _displayAdornersExpandedCount < 0 in DecrementDisplayAdornersExpandedCount");
	}

	public override void InitializeToEnvoy(Envoy envoy)
	{
		base.InitializeToEnvoy(envoy);
		SourceFile.TransactionManager.OutermostTransactionEnding += TransactionManager_OutermostTransactionEnding;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.Labview.VI.SourceModel.ConfigurableMethodCall>", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.LabVIEW.VI.SourceModel.ConfigurableMethodCall>", Justification = "TODO")]
	private void TransactionManager_OutermostTransactionEnding(object sender, TransactionEventArgs e)
	{
		TransactionManager transactionManager = (TransactionManager)sender;
		if (X3VIDiagramControl != null && e.Reason == TransactionChangeReason.Completing)
		{
			((X3DataflowDiagramCanvas)X3VIDiagramControl.Diagram)?.CanceledTransactionFinishPlacement();
		}
		UpdateNodesRect();
		if (IsGraphProgrammingDocument)
		{
			IEnumerable<Element> enumerable = from a in SourceFile.MainDefinition.GetDescendantsBreadthFirst(null)
				where a is Node
				select a;
			StartBlock startBlock = (StartBlock)enumerable.Where((Element a) => a is StartBlock).First();
			HashSet<Node> hashSet = new HashSet<Node>();
			for (Node node = startBlock; node != null; node = X3WireHelper.GetNextNode(node, upstream: false))
			{
				hashSet.Add(node);
			}
			foreach (Element item in enumerable)
			{
				if (hashSet.Contains(item))
				{
					continue;
				}
				using (transactionManager.BeginAtomicAction())
				{
					using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Remove node not connected in Graph Programming", TransactionPurpose.NonUser);
					item.Delete();
					activeTransaction.Commit();
				}
			}
		}
		using (transactionManager.BeginAtomicAction())
		{
			using IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction("Remove bad wires and tunnels and non-root start blocks", TransactionPurpose.NonUser);
			bool flag = true;
			while (flag)
			{
				flag = false;
				List<StartBlock> list = (from a in SourceFile.MainDefinition.GetDescendantsBreadthFirst(null)
					where a is StartBlock
					select a).Cast<StartBlock>().ToList();
				foreach (StartBlock item2 in list)
				{
					if (item2.Diagram != ((VirtualInstrument)SourceFile.MainDefinition).BlockDiagram)
					{
						item2.Delete();
						flag = true;
					}
				}
				List<Tunnel> list2 = (from a in SourceFile.MainDefinition.GetDescendantsBreadthFirst(null)
					where a is Tunnel
					select a).Cast<Tunnel>().ToList();
				foreach (Tunnel item3 in list2)
				{
					if (item3.OuterTerminal == null || (item3.OuterTerminal.Direction == Direction.Input && !item3.OuterTerminal.Connected) || (item3.OuterTerminal.Direction == Direction.Output && !item3.InnerTerminals.Where((BorderNodeTerminal t) => t.Connected).Any()))
					{
						item3.Delete();
						flag = true;
					}
					if (item3.OuterTerminal == null && item3.OuterTerminal.Direction != Direction.Input && item3.OuterTerminal.Direction != Direction.Output)
					{
						X3Log.DebugLog.Assert(condition: false, "Tunnel with unknown direction??");
					}
				}
				List<Wire> list3 = (from a in SourceFile.MainDefinition.GetDescendantsBreadthFirst(null)
					where a is Wire
					select a).Cast<Wire>().ToList();
				foreach (Wire item4 in list3)
				{
					flag |= X3WireHelper.RemoveDanglingWireEnds(item4);
				}
			}
			activeTransaction2.Commit();
		}
		EnsureStructuresWiredAcross();
	}

	private void UpdateNodesRect()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Element> enumerable = from a in SourceFile.MainDefinition.GetDescendantsBreadthFirst(null)
			where a is Node
			select a;
		Rect nodesRect = default;
		bool flag = false;
		foreach (Node item in enumerable)
		{
			if (!flag)
			{
				Rect bounds = item.Bounds;
				nodesRect.X = bounds.X;
				Rect bounds2 = item.Bounds;
				nodesRect.Y = bounds2.Y;
				Rect bounds3 = item.Bounds;
				nodesRect.Width = bounds3.Width;
				Rect bounds4 = item.Bounds;
				nodesRect.Height = bounds4.Height;
				flag = true;
			}
			else
			{
				nodesRect.Union(item.Bounds);
			}
		}
		if (X3VIDiagramControl != null && X3VIDiagramControl.Diagram != null)
		{
			X3DataflowDiagramCanvas x3DataflowDiagramCanvas = (X3DataflowDiagramCanvas)X3VIDiagramControl.Diagram;
			double x = nodesRect.X;
			Point offset = x3DataflowDiagramCanvas.Offset;
			double num = x + offset.X;
			double y = nodesRect.Y;
			Point offset2 = x3DataflowDiagramCanvas.Offset;
			Rect nodesRect2 = new Rect(num, y + offset2.Y, nodesRect.Width, nodesRect.Height);
			NodesRect = nodesRect2;
		}
		else
		{
			NodesRect = nodesRect;
		}
	}

	private static Tuple<Node, Node> GetNodesToEnsure(Diagram diagram)
	{
		if (!(diagram.Parent is Structure structure))
		{
			return null;
		}
		if (structure is ConfigurableWhileLoop)
		{
			ConfigurableWhileLoop configurableWhileLoop = (ConfigurableWhileLoop)structure;
			return new Tuple<Node, Node>(configurableWhileLoop.BuiltInMethodLoopIndex, configurableWhileLoop.BuiltInMethodStopCondition);
		}
		if (structure is ConfigurableCaseStructure)
		{
			ConfigurableCaseDiagram configurableCaseDiagram = (ConfigurableCaseDiagram)diagram;
			return new Tuple<Node, Node>(configurableCaseDiagram.LeftSequenceNode, configurableCaseDiagram.RightSequenceNode);
		}
		return null;
	}

	private void EnsureStructuresWiredAcross()
	{
		IEnumerable<Structure> enumerable = (from a in SourceFile.MainDefinition.GetDescendantsBreadthFirst(null)
			where a is ConfigurableCaseStructure || a is ConfigurableWhileLoop
			select a).Cast<Structure>();
		foreach (Structure item in enumerable)
		{
			foreach (NestedDiagram nestedDiagram in item.NestedDiagrams)
			{
				EnsureDiagramWiredAcross(nestedDiagram);
			}
		}
	}

	public static Wire EnsureDiagramWiredAcross(Diagram diagram)
	{
		Tuple<Node, Node> nodesToEnsure = GetNodesToEnsure(diagram);
		if (nodesToEnsure == null)
		{
			return null;
		}
		Node item = nodesToEnsure.Item2;
		Node item2 = nodesToEnsure.Item1;
		Node node = item;
		while (node != null && node != item2 && X3WireHelper.GetNodeSequenceTerminal(node, Direction.Input) != null)
		{
			node = X3WireHelper.GetNextNode(node, upstream: true);
			if (node is ConfigurableCaseStructure)
			{
				node = X3WireHelper.GetNextNode(node, upstream: true);
			}
		}
		if (node != item2)
		{
			Node node2 = item2;
			Node thisNode = null;
			while (node2 != null && X3WireHelper.GetNodeSequenceTerminal(node2, Direction.Output) != null)
			{
				thisNode = node2;
				node2 = X3WireHelper.GetNextNode(node2, upstream: false);
				if (node2 is PairedConfigurableMethodCall)
				{
					node2 = X3WireHelper.GetNextNode(node2, upstream: false);
				}
			}
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(thisNode, Direction.Output);
			WireableTerminal nodeSequenceTerminal2 = X3WireHelper.GetNodeSequenceTerminal(item, Direction.Input);
			if (nodeSequenceTerminal2 == null || nodeSequenceTerminal == null)
			{
				X3Log.DebugLog.Assert(condition: false, " Can't find sequenceIn or sequenceOut for chain in structure");
				return null;
			}
			using IActiveTransaction transaction = ((nodeSequenceTerminal2.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? nodeSequenceTerminal2.TransactionManager.BeginTransaction("Connect Sequence Across", TransactionPurpose.NonUser) : null);
			if (nodeSequenceTerminal2.Connected)
			{
				nodeSequenceTerminal2.ConnectedWireTerminal.Delete();
			}
			if (nodeSequenceTerminal.Connected && nodeSequenceTerminal.GetWireIfConnected().ConnectedWireables.Count() > 1)
			{
				nodeSequenceTerminal.Diagram.WireWithin(nodeSequenceTerminal, nodeSequenceTerminal2);
			}
			else
			{
				nodeSequenceTerminal.Diagram.WireWithinNoAutoRouting(nodeSequenceTerminal, nodeSequenceTerminal2);
			}
			transaction.CheckNullCommit();
			return nodeSequenceTerminal.GetWireIfConnected();
		}
		return null;
	}
}
