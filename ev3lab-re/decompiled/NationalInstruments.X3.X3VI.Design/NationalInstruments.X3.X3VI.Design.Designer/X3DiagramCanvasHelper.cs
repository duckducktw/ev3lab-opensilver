using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Behavior;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.Designer;

public class X3DiagramCanvasHelper
{
	private enum InsertType
	{
		Left,
		Center,
		Right
	}

	private bool _isPreDragSetup;

	private bool _updatePositions;

	private bool _reparentingMove;

	private bool _isSelectedClumpInsertable;

	private List<Tuple<SnapperWrapper, SnapperWrapper>> _outerBlocksToSnap;

	private Node _snappableInputNode;

	private Node _snappableOutputNode;

	private List<Node> _selectedInputNodes;

	private List<Node> _selectedOutputNodes;

	private List<Node> _selectedInputSnappableNodes;

	private List<Node> _selectedOutputSnappableNodes;

	private List<Node> _selectedClumpInputSnappableNodes;

	private List<Node> _selectedClumpOutputSnappableNodes;

	private HashSet<Element> _selectionSetNonNode;

	private HashSet<Node> _selectionSetNode;

	private HashSet<Node> _selectionClumpNode;

	private HashSet<Wire> _snappedWiresToDelete;

	private HashSet<Wire> _wiresToDeleteWhenPreDragSetupTrue;

	private Diagram _sourceDiagram;

	private Stack<GhostBlock> _ghostBlocksPool;

	private List<GhostBlock> _currentGhostBlocks;

	private Dictionary<Element, IShiftableViewModel> _modelToShiftableViewDictionary;

	public X3DiagramCanvasHelper()
	{
		_ghostBlocksPool = new Stack<GhostBlock>();
		_currentGhostBlocks = new List<GhostBlock>();
	}

	public IActiveTransaction BeginInnerTransactionIfNecessary(DiagramCanvas canvas, string name)
	{
		ITransactionManager transactionManager = DesignerEditControl.GetDesigner((DependencyObject)(object)canvas).SourceFile.TransactionManager;
		if (transactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction)
		{
			return transactionManager.BeginTransaction(name, TransactionPurpose.NonUser);
		}
		return null;
	}

	public bool ShouldRun(DiagramCanvas canvas)
	{
		Transaction activeCompositeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)canvas).SourceFile.TransactionManager.ActiveCompositeTransaction;
		if (activeCompositeTransaction.GetTag("X3DoUnsnapSnap") == null)
		{
			return false;
		}
		if (activeCompositeTransaction.ParentTransaction is Transaction { Transactions: var transactions })
		{
			return !transactions.Where((TransactionItem a) => a is Transaction && ((Transaction)a).Description == "Initial placement move transaction").Any();
		}
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	public void FinishPlacement()
	{
		if (_updatePositions)
		{
			HideGhostBlocks();
		}
		_isPreDragSetup = false;
		_updatePositions = false;
	}

	public void HideGhostBlocks()
	{
		if (_modelToShiftableViewDictionary == null || _ghostBlocksPool == null || _currentGhostBlocks == null)
		{
			return;
		}
		foreach (IShiftableViewModel value in _modelToShiftableViewDictionary.Values)
		{
			if (value != null)
			{
				value.CanvasOffsetLeft = 0.0;
				value.CanvasOffsetTop = 0.0;
			}
		}
		_ghostBlocksPool.PushRange(_currentGhostBlocks);
		_currentGhostBlocks.Clear();
		foreach (GhostBlock item in _ghostBlocksPool)
		{
			item.ParentNode = null;
			((UIElement)item).Visibility = (Visibility)1;
			if (((FrameworkElement)item).Parent != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)(DiagramCanvas)(object)((FrameworkElement)item).Parent).Children).Remove((UIElement)(object)item);
			}
		}
	}

	private static bool NodeTypeIsSnappable(Node node)
	{
		return SnapperWrapper.CanSnapTo(node);
	}

	public void RemoveChildren(IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas, bool isGraphProgrammingDocument)
	{
		ITransactionManager transactionManager = DesignerEditControl.GetDesigner((DependencyObject)(object)diagramCanvas).SourceFile.TransactionManager;
		using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("RemoveChildrenPreDragSetup", TransactionPurpose.NonUser);
		PreDragSetup(infos, diagramCanvas, isGraphProgrammingDocument);
		activeTransaction.Commit();
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void PreDragSetup(IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas, bool isGraphProgrammingDocument)
	{
		if (_isPreDragSetup)
		{
			foreach (Wire item3 in _wiresToDeleteWhenPreDragSetupTrue)
			{
				item3.Delete();
			}
			return;
		}
		_isPreDragSetup = true;
		_isSelectedClumpInsertable = false;
		_outerBlocksToSnap = new List<Tuple<SnapperWrapper, SnapperWrapper>>();
		_snappableInputNode = null;
		_snappableOutputNode = null;
		_selectedInputNodes = new List<Node>();
		_selectedOutputNodes = new List<Node>();
		_selectedInputSnappableNodes = new List<Node>();
		_selectedOutputSnappableNodes = new List<Node>();
		_selectedClumpInputSnappableNodes = new List<Node>();
		_selectedClumpOutputSnappableNodes = new List<Node>();
		_selectionSetNonNode = new HashSet<Element>();
		_selectionSetNode = new HashSet<Node>();
		_selectionClumpNode = new HashSet<Node>();
		_snappedWiresToDelete = new HashSet<Wire>();
		_wiresToDeleteWhenPreDragSetupTrue = new HashSet<Wire>();
		_modelToShiftableViewDictionary = new Dictionary<Element, IShiftableViewModel>();
		Element element = null;
		_sourceDiagram = null;
		foreach (ReparentingInformation info in infos)
		{
			Element element2 = info.Element;
			if (element == null)
			{
				element = element2;
			}
			if (element2 is Node)
			{
				Node node = (Node)element2;
				_selectionSetNode.Add(node);
				if (info.VisualObject.DataContext is IShiftableViewModel shiftableViewModel)
				{
					_modelToShiftableViewDictionary.Add(element2, shiftableViewModel);
					shiftableViewModel.CanvasOffsetLeft = 0.0;
					shiftableViewModel.CanvasOffsetTop = 0.0;
				}
				Node nextNode = X3WireHelper.GetNextNode(node, upstream: false);
				if (nextNode != null && new SnapperWrapper(nextNode).IsRightStructureSpecialNode)
				{
					Wire wireIfConnected = X3WireHelper.GetNodeSequenceTerminal(node, Direction.Output).GetWireIfConnected();
					if (wireIfConnected != null && !X3WireHelper.IsWireSnapped(wireIfConnected))
					{
						_wiresToDeleteWhenPreDragSetupTrue.Add(wireIfConnected);
						wireIfConnected.Delete();
					}
				}
				foreach (Terminal terminal in node.Terminals)
				{
					if (terminal.Connected && X3DataTypeHelper.GetX3TypeFromDataType(terminal.DataType) != X3Type.X3Sequence)
					{
						Wire modelElement = (Wire)terminal.ConnectedTerminal.Parent;
						DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)info.VisualObject);
						X3WireControl x3WireControl = (X3WireControl)(object)designer.TryGetVisualForModel(modelElement);
						X3WireViewModel x3WireViewModel = (X3WireViewModel)((FrameworkElement)x3WireControl).DataContext;
						X3PlugViewModel x3PlugViewModel = x3WireViewModel.WireEndJointsViewModel.Find((X3PlugViewModel a) => a.WireJoint.Terminal == terminal.ConnectedTerminal);
						if (x3PlugViewModel != null)
						{
							x3PlugViewModel.CanvasOffsetLeft = 0.0;
							x3PlugViewModel.CanvasOffsetTop = 0.0;
							_modelToShiftableViewDictionary.Add(terminal, x3PlugViewModel);
						}
					}
				}
			}
			else
			{
				_modelToShiftableViewDictionary.Add(element2, null);
				_selectionSetNonNode.Add(element2);
			}
		}
		if (element != null)
		{
			_selectionClumpNode = FindConnectedSelection(element, _selectionSetNode);
			FindSelectionEndNodes(_selectionSetNode, _snappedWiresToDelete, _selectedInputNodes, _selectedOutputNodes, _selectedInputSnappableNodes, _selectedOutputSnappableNodes);
			foreach (Node selectedInputSnappableNode in _selectedInputSnappableNodes)
			{
				if (_selectionClumpNode.Contains(selectedInputSnappableNode))
				{
					_selectedClumpInputSnappableNodes.Add(selectedInputSnappableNode);
				}
			}
			foreach (Node selectedOutputSnappableNode in _selectedOutputSnappableNodes)
			{
				if (_selectionClumpNode.Contains(selectedOutputSnappableNode))
				{
					_selectedClumpOutputSnappableNodes.Add(selectedOutputSnappableNode);
				}
			}
			if (_selectedClumpInputSnappableNodes.Count == 1 && NodeTypeIsSnappable(_selectedClumpInputSnappableNodes[0]))
			{
				_snappableInputNode = _selectedClumpInputSnappableNodes[0];
			}
			if (_selectedClumpOutputSnappableNodes.Count == 1 && NodeTypeIsSnappable(_selectedClumpOutputSnappableNodes[0]))
			{
				_snappableOutputNode = _selectedClumpOutputSnappableNodes[0];
			}
			if (_snappableInputNode != null && _snappableOutputNode != null)
			{
				_isSelectedClumpInsertable = IsClumpCompletelySnapped(_snappableInputNode, _selectedClumpOutputSnappableNodes) != null;
			}
		}
		foreach (Node selectedInputSnappableNode2 in _selectedInputSnappableNodes)
		{
			Node node2 = IsClumpCompletelySnapped(selectedInputSnappableNode2, _selectedOutputSnappableNodes);
			if (node2 != null)
			{
				WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(selectedInputSnappableNode2, Direction.Input);
				WireableTerminal nodeSequenceTerminal2 = X3WireHelper.GetNodeSequenceTerminal(node2, Direction.Output);
				if (nodeSequenceTerminal.Connected && nodeSequenceTerminal2.Connected)
				{
					Wire wire = (Wire)nodeSequenceTerminal.ConnectedTerminal.Parent;
					Wire wire2 = (Wire)nodeSequenceTerminal2.ConnectedTerminal.Parent;
					X3Log.DebugLog.Assert(X3WireHelper.IsWireSnapped(wire), "Warning: Wire in is not snapped");
					X3Log.DebugLog.Assert(X3WireHelper.IsWireSnapped(wire2), "Warning: Wire out is not snapped");
					SnapperWrapper item = new SnapperWrapper((Wireable)X3WireHelper.GetWireSequenceTerminal(wire, Direction.Input).ConnectedTerminal.Parent);
					SnapperWrapper item2 = new SnapperWrapper((Wireable)X3WireHelper.GetWireSequenceTerminal(wire2, Direction.Output).ConnectedTerminal.Parent);
					_outerBlocksToSnap.Add(new Tuple<SnapperWrapper, SnapperWrapper>(item, item2));
				}
			}
		}
		if (_selectionSetNode.Any())
		{
			_sourceDiagram = _selectionSetNode.First().Diagram;
		}
	}

	public void SetReparenting(bool reparenting)
	{
		_reparentingMove = reparenting;
	}

	private static Tuple<NodeTerminal, NodeTerminal> GetLeftRightBuiltinTerminals(Diagram diagram)
	{
		if (!(diagram is NestedDiagram))
		{
			return null;
		}
		Structure structure = ((NestedDiagram)diagram).Structure;
		if (structure is ConfigurableCaseStructure)
		{
			ConfigurableCaseDiagram configurableCaseDiagram = (ConfigurableCaseDiagram)diagram;
			NodeTerminal sequenceTerminal = configurableCaseDiagram.LeftSequenceNode.SequenceTerminal;
			NodeTerminal sequenceTerminal2 = configurableCaseDiagram.RightSequenceNode.SequenceTerminal;
			return new Tuple<NodeTerminal, NodeTerminal>(sequenceTerminal, sequenceTerminal2);
		}
		if (structure is ConfigurableWhileLoop)
		{
			ConfigurableWhileLoop configurableWhileLoop = (ConfigurableWhileLoop)structure;
			NodeTerminal sequenceOutTerminal = configurableWhileLoop.BuiltInMethodLoopIndex.SequenceOutTerminal;
			NodeTerminal sequenceInTerminal = configurableWhileLoop.BuiltInMethodStopCondition.SequenceInTerminal;
			return new Tuple<NodeTerminal, NodeTerminal>(sequenceOutTerminal, sequenceInTerminal);
		}
		return null;
	}

	private static Tuple<NodeTerminal, NodeTerminal> GetSpecialSnappingTerminals(Diagram diagram)
	{
		Tuple<NodeTerminal, NodeTerminal> leftRightBuiltinTerminals = GetLeftRightBuiltinTerminals(diagram);
		if (leftRightBuiltinTerminals != null)
		{
			Wire wireIfConnected = leftRightBuiltinTerminals.Item2.GetWireIfConnected();
			if (wireIfConnected != null && (from t in wireIfConnected.Terminals
				select t.ConnectedTerminal into t
				where t.Direction == Direction.Output
				select t).FirstOrDefault() is NodeTerminal item)
			{
				return new Tuple<NodeTerminal, NodeTerminal>(item, leftRightBuiltinTerminals.Item2);
			}
		}
		return null;
	}

	private bool PossiblyDoSmartStructureInsert(Node hitNode, InsertType insertType, IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		if (_snappableInputNode == null || _snappableOutputNode == null)
		{
			return false;
		}
		Tuple<NodeTerminal, NodeTerminal> specialSnappingTerminals = GetSpecialSnappingTerminals(_snappableInputNode.Diagram);
		if (specialSnappingTerminals == null)
		{
			return false;
		}
		bool flag = false;
		SnapperWrapper snapperWrapper = new SnapperWrapper(specialSnappingTerminals.Item1.Node);
		SnapperWrapper snapperWrapper2 = new SnapperWrapper(specialSnappingTerminals.Item2.Node);
		WireableTerminal wireableTerminal = ((_snappableInputNode == null) ? null : X3WireHelper.GetNodeSequenceTerminal(_snappableInputNode, Direction.Input));
		WireableTerminal wireableTerminal2 = ((_snappableOutputNode == null) ? null : X3WireHelper.GetNodeSequenceTerminal(_snappableOutputNode, Direction.Output));
		if (insertType == InsertType.Left && (hitNode == snapperWrapper.Node || (hitNode == snapperWrapper2.Node && snapperWrapper2.CannotSnapToMyRight)) && DoesNotCauseLoopsLeft(snapperWrapper, specialSnappingTerminals.Item1, wireableTerminal))
		{
			flag = true;
		}
		if (insertType == InsertType.Right && (hitNode == snapperWrapper2.Node || (hitNode == snapperWrapper.Node && snapperWrapper.CannotSnapToMyLeft)) && DoesNotCauseLoopsRight(snapperWrapper2, specialSnappingTerminals.Item2, wireableTerminal2))
		{
			flag = true;
		}
		if (insertType == InsertType.Center && (hitNode == snapperWrapper2.Node || (hitNode == snapperWrapper.Node && snapperWrapper.CannotSnapToMyLeft)) && DoesNotCauseLoopsCenter(snapperWrapper2, specialSnappingTerminals.Item2, wireableTerminal2, wireableTerminal))
		{
			flag = true;
		}
		if (!flag)
		{
			return false;
		}
		Wire wireIfConnected = specialSnappingTerminals.Item1.GetWireIfConnected();
		IEnumerable<Terminal> source = wireIfConnected.Terminals.Select((Terminal t) => t.ConnectedTerminal);
		if (wireIfConnected != null && source.Count() == 2 && source.Contains(specialSnappingTerminals.Item1) && source.Contains(specialSnappingTerminals.Item2))
		{
			wireIfConnected.Delete();
			Point val = specialSnappingTerminals.Item1.HotspotSubtract(wireableTerminal);
			X3BehaviorHelper.MoveNodeChainRecursive(_snappableInputNode, val.X, val.Y, WalkDirection.Right, forDrag: true, _modelToShiftableViewDictionary);
			ShowGhostBlocks(infos, diagramCanvas);
			Point val2 = wireableTerminal2.HotspotSubtract(specialSnappingTerminals.Item2);
			X3BehaviorHelper.MoveNodeChainRecursive(specialSnappingTerminals.Item2.Node, Math.Max(0.0, val2.X), 0.0, WalkDirection.Right, forDrag: false, null);
			_snappableInputNode.Diagram.RootDiagram.WireWithin(wireableTerminal, specialSnappingTerminals.Item1);
			_snappableInputNode.Diagram.RootDiagram.WireWithin(wireableTerminal2, specialSnappingTerminals.Item2);
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	public void UpdatePositions(IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas, bool isGraphProgrammingDocument)
	{
		ITransactionManager transactionManager = DesignerEditControl.GetDesigner((DependencyObject)(object)diagramCanvas).SourceFile.TransactionManager;
		using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("UpdatePositionsCoreUnsnap", TransactionPurpose.NonUser))
		{
			UpdatePositionsCoreUnsnap(infos, diagramCanvas, isGraphProgrammingDocument);
			activeTransaction.Commit();
		}
		using (IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction("MoveElementsOnPanel", TransactionPurpose.NonUser))
		{
			IEnumerable<ReparentingInformation> reparentInfo = infos.Where((ReparentingInformation t) => t.Element is Content && ((Content)t.Element).State != ContentState.Detached);
			DesignerSurfaceProperties.MoveElementsOnPanel(reparentInfo);
			activeTransaction2.Commit();
		}
		using IActiveTransaction activeTransaction3 = transactionManager.BeginTransaction("UpdatePositionsCoreSnap", TransactionPurpose.NonUser);
		UpdatePositionsCoreSnap(infos, diagramCanvas, isGraphProgrammingDocument);
		activeTransaction3.Commit();
	}

	private void UpdatePositionsCoreUnsnap(IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas, bool isGraphProgrammingDocument)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		_updatePositions = true;
		PreDragSetup(infos, diagramCanvas, isGraphProgrammingDocument);
		foreach (Wire item3 in _snappedWiresToDelete)
		{
			item3.Delete();
		}
		foreach (Tuple<SnapperWrapper, SnapperWrapper> item4 in _outerBlocksToSnap)
		{
			SnapperWrapper item = item4.Item1;
			SnapperWrapper item2 = item4.Item2;
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(item, Direction.Output);
			WireableTerminal nodeSequenceTerminal2 = X3WireHelper.GetNodeSequenceTerminal(item2, Direction.Input);
			Point val = nodeSequenceTerminal.HotspotSubtract(nodeSequenceTerminal2);
			X3BehaviorHelper.MoveNodeChainRecursive(item2, val.X, val.Y, WalkDirection.Right);
			nodeSequenceTerminal.Diagram.RootDiagram.WireBetweenNoAutoRouting(nodeSequenceTerminal, nodeSequenceTerminal2);
		}
		if (_sourceDiagram != null)
		{
			X3VIDocument.EnsureDiagramWiredAcross(_sourceDiagram);
		}
		if (_reparentingMove)
		{
			foreach (Node selectedInputNode in _selectedInputNodes)
			{
				WireableTerminal nodeSequenceTerminal3 = X3WireHelper.GetNodeSequenceTerminal(selectedInputNode, Direction.Input);
				if (nodeSequenceTerminal3.Connected)
				{
					Wire wire = (Wire)nodeSequenceTerminal3.ConnectedTerminal.Parent;
					nodeSequenceTerminal3.ConnectedTerminal = null;
					X3WireHelper.RemoveDanglingWireEnds(wire);
				}
			}
			foreach (Node selectedOutputNode in _selectedOutputNodes)
			{
				WireableTerminal nodeSequenceTerminal4 = X3WireHelper.GetNodeSequenceTerminal(selectedOutputNode, Direction.Output);
				if (nodeSequenceTerminal4.Connected)
				{
					Wire wire2 = (Wire)nodeSequenceTerminal4.ConnectedTerminal.Parent;
					nodeSequenceTerminal4.ConnectedTerminal = null;
					X3WireHelper.RemoveDanglingWireEnds(wire2);
				}
			}
		}
		foreach (GhostBlock currentGhostBlock in _currentGhostBlocks)
		{
			((UIElement)currentGhostBlock).Visibility = (Visibility)1;
		}
		foreach (IShiftableViewModel value in _modelToShiftableViewDictionary.Values)
		{
			if (value != null)
			{
				value.CanvasOffsetLeft = 0.0;
				value.CanvasOffsetTop = 0.0;
			}
		}
	}

	private void UpdatePositionsCoreSnap(IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas, bool isGraphProgrammingDocument)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		ReparentingInformation reparentingInformation = infos.ElementAtOrDefault(0);
		if (reparentingInformation != null && reparentingInformation.CurrentDesignerParent != reparentingInformation.NewDesignerParent.Interface)
		{
			return;
		}
		bool flag = false;
		if (_isSelectedClumpInsertable)
		{
			Point val = new Point(_snappableInputNode.Left + 10.0, _snappableInputNode.Top);
			Size val2 = new Size(Math.Min(_snappableInputNode.Width, 60.0), _snappableInputNode.Height);
			Rect hitTestRect = new Rect(val, val2);
			List<SnapperWrapper> list = HitTest(hitTestRect, (Diagram)_snappableInputNode.Parent);
			if (list.Count > 0)
			{
				SnapperWrapper snapperWrapper = FindBestHitRectBasedOnArea(list, ref hitTestRect);
				flag = PossiblyDoSmartStructureInsert(snapperWrapper.Node, InsertType.Center, infos, diagramCanvas);
				if (!flag && !snapperWrapper.CannotInsertOver)
				{
					WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(snapperWrapper, Direction.Input);
					if (nodeSequenceTerminal != null)
					{
						WireableTerminal nodeSequenceTerminal2 = X3WireHelper.GetNodeSequenceTerminal(_snappableOutputNode, Direction.Output);
						WireableTerminal nodeSequenceTerminal3 = X3WireHelper.GetNodeSequenceTerminal(_snappableInputNode, Direction.Input);
						if (DoesNotCauseLoopsCenter(snapperWrapper, nodeSequenceTerminal, nodeSequenceTerminal2, nodeSequenceTerminal3))
						{
							Point val3 = nodeSequenceTerminal.HotspotSubtract(nodeSequenceTerminal3);
							X3BehaviorHelper.MoveNodeChainRecursive(_snappableInputNode, val3.X, val3.Y, WalkDirection.Right, forDrag: true, _modelToShiftableViewDictionary);
							ShowGhostBlocks(infos, diagramCanvas);
							if (nodeSequenceTerminal.Connected)
							{
								WireTerminal wireTerminal = (WireTerminal)nodeSequenceTerminal.ConnectedTerminal;
								wireTerminal.ConnectedTerminal = X3WireHelper.GetNodeSequenceTerminal(_snappableInputNode, Direction.Input);
							}
							Point val4 = nodeSequenceTerminal2.HotspotSubtract(nodeSequenceTerminal);
							X3BehaviorHelper.MoveNodeChainRecursive(snapperWrapper, val4.X, val4.Y, WalkDirection.Right);
							Wire wireIfConnected = nodeSequenceTerminal2.GetWireIfConnected();
							Wire wireIfConnected2 = nodeSequenceTerminal.GetWireIfConnected();
							if (wireIfConnected == null || wireIfConnected != wireIfConnected2)
							{
								_snappableOutputNode.Diagram.RootDiagram.WireWithin(nodeSequenceTerminal2, nodeSequenceTerminal);
							}
							flag = true;
						}
					}
				}
			}
		}
		if (!flag && _snappableInputNode != null)
		{
			Point val5 = new Point(_snappableInputNode.Left - 60.0 + 10.0, _snappableInputNode.Top);
			Size val6 = new Size(60.0, _snappableInputNode.Height);
			Rect hitTestRect2 = new Rect(val5, val6);
			Diagram diagram = (Diagram)_snappableInputNode.Parent;
			List<SnapperWrapper> list2;
			if (isGraphProgrammingDocument)
			{
				list2 = new List<SnapperWrapper>();
				IEnumerable<Node> source = diagram.Nodes.Where((Node a) =>
				{
					WireableTerminal nodeSequenceTerminal10 = X3WireHelper.GetNodeSequenceTerminal(a, Direction.Output);
					return nodeSequenceTerminal10 != null && !nodeSequenceTerminal10.Connected && a != _snappableInputNode;
				});
				X3Log.DebugLog.Assert(source.Count() == 1, "Warning: nodes.Count() != 1 in Left side snap");
				Node wireable = source.First();
				list2.Add(new SnapperWrapper(wireable));
			}
			else
			{
				list2 = HitTest(hitTestRect2, diagram);
			}
			if (list2.Count > 0)
			{
				SnapperWrapper snapperWrapper2 = ((!isGraphProgrammingDocument) ? FindBestHitRectBasedOnArea(list2, ref hitTestRect2) : list2[0]);
				flag = PossiblyDoSmartStructureInsert(snapperWrapper2.Node, InsertType.Left, infos, diagramCanvas);
				if (!flag && !snapperWrapper2.CannotSnapToMyRight)
				{
					WireableTerminal nodeSequenceTerminal4 = X3WireHelper.GetNodeSequenceTerminal(snapperWrapper2, Direction.Output);
					if (nodeSequenceTerminal4 != null && (!nodeSequenceTerminal4.Connected || !X3WireHelper.IsWireSnapped((Wire)nodeSequenceTerminal4.ConnectedTerminal.Parent) || snapperWrapper2.Node is Structure || X3WireHelper.GetNextNode(snapperWrapper2.Node, upstream: false) is Structure))
					{
						WireableTerminal nodeSequenceTerminal5 = X3WireHelper.GetNodeSequenceTerminal(_snappableInputNode, Direction.Input);
						if (!nodeSequenceTerminal5.Connected && (!nodeSequenceTerminal4.Connected || _snappableOutputNode != null) && DoesNotCauseLoopsLeft(snapperWrapper2, nodeSequenceTerminal4, nodeSequenceTerminal5))
						{
							Point val7 = nodeSequenceTerminal4.HotspotSubtract(nodeSequenceTerminal5);
							X3BehaviorHelper.MoveNodeChainRecursive(_snappableInputNode, val7.X, val7.Y, WalkDirection.Right, forDrag: true, _modelToShiftableViewDictionary);
							ShowGhostBlocks(infos, diagramCanvas);
							if (nodeSequenceTerminal4.Connected)
							{
								WireTerminal wireTerminal2 = (WireTerminal)nodeSequenceTerminal4.ConnectedTerminal;
								wireTerminal2.ConnectedTerminal = null;
								_ = (Wire)wireTerminal2.Parent;
								WireableTerminal nodeSequenceTerminal6 = X3WireHelper.GetNodeSequenceTerminal(_snappableOutputNode, Direction.Output);
								Point val8 = nodeSequenceTerminal6.DiagramHotspot();
								double deltaX = val8.X - wireTerminal2.Joint.X;
								Point val9 = nodeSequenceTerminal6.DiagramHotspot();
								double deltaY = val9.Y - wireTerminal2.Joint.Y;
								wireTerminal2.ConnectedTerminal = nodeSequenceTerminal6;
								X3BehaviorHelper.MoveNodeChainRecursiveFirstNodeDone(_snappableOutputNode, deltaX, deltaY, sequenceOutWasSnapped: false);
							}
							_snappableInputNode.Diagram.RootDiagram.WireWithin(nodeSequenceTerminal5, nodeSequenceTerminal4);
							flag = true;
						}
					}
				}
			}
		}
		if (flag || _snappableOutputNode == null || isGraphProgrammingDocument)
		{
			return;
		}
		Point val10 = new Point(_snappableOutputNode.Left + _snappableOutputNode.Width, _snappableOutputNode.Top);
		Size val11 = new Size(45.0, _snappableOutputNode.Height);
		Rect hitTestRect3 = new Rect(val10, val11);
		List<SnapperWrapper> list3 = HitTest(hitTestRect3, (Diagram)_snappableOutputNode.Parent);
		if (list3.Count <= 0)
		{
			return;
		}
		SnapperWrapper snapperWrapper3 = FindBestHitRectBasedOnArea(list3, ref hitTestRect3);
		if (PossiblyDoSmartStructureInsert(snapperWrapper3.Node, InsertType.Right, infos, diagramCanvas) || snapperWrapper3.CannotSnapToMyLeft)
		{
			return;
		}
		WireableTerminal nodeSequenceTerminal7 = X3WireHelper.GetNodeSequenceTerminal(snapperWrapper3, Direction.Input);
		if (nodeSequenceTerminal7 == null || (nodeSequenceTerminal7.Connected && X3WireHelper.IsWireSnapped((Wire)nodeSequenceTerminal7.ConnectedTerminal.Parent) && !(snapperWrapper3.Node is Structure) && !(X3WireHelper.GetNextNode(snapperWrapper3.Node, upstream: false) is Structure)))
		{
			return;
		}
		WireableTerminal nodeSequenceTerminal8 = X3WireHelper.GetNodeSequenceTerminal(_snappableOutputNode, Direction.Output);
		if (nodeSequenceTerminal8.Connected || !DoesNotCauseLoopsRight(snapperWrapper3, nodeSequenceTerminal7, nodeSequenceTerminal8))
		{
			return;
		}
		if (nodeSequenceTerminal7.Connected)
		{
			if (_snappableInputNode != null)
			{
				WireTerminal wireTerminal3 = (WireTerminal)nodeSequenceTerminal7.ConnectedTerminal;
				_ = (Wire)wireTerminal3.Parent;
				WireableTerminal nodeSequenceTerminal9 = X3WireHelper.GetNodeSequenceTerminal(_snappableInputNode, Direction.Input);
				Point val12 = nodeSequenceTerminal7.HotspotSubtract(nodeSequenceTerminal9);
				X3BehaviorHelper.MoveNodeChainRecursive(_snappableOutputNode, val12.X, val12.Y, WalkDirection.Left, forDrag: true, _modelToShiftableViewDictionary);
				ShowGhostBlocks(infos, diagramCanvas);
				wireTerminal3.ConnectedTerminal = nodeSequenceTerminal9;
				Point val13 = nodeSequenceTerminal8.HotspotSubtract(nodeSequenceTerminal7);
				X3BehaviorHelper.MoveNodeChainRecursive(snapperWrapper3, val13.X, val13.Y, WalkDirection.Right);
				_snappableOutputNode.Diagram.RootDiagram.WireWithin(nodeSequenceTerminal8, nodeSequenceTerminal7);
				flag = true;
			}
		}
		else
		{
			Point val14 = nodeSequenceTerminal7.HotspotSubtract(nodeSequenceTerminal8);
			X3BehaviorHelper.MoveNodeChainRecursive(_snappableOutputNode, val14.X, val14.Y, WalkDirection.Left, forDrag: true, _modelToShiftableViewDictionary);
			ShowGhostBlocks(infos, diagramCanvas);
			_snappableOutputNode.Diagram.RootDiagram.WireWithin(nodeSequenceTerminal8, nodeSequenceTerminal7);
			flag = true;
		}
	}

	private bool DoesNotCauseLoopsCenter(SnapperWrapper hitNode, WireableTerminal hitNodeSeqInTerm, WireableTerminal snappableOutputNodeOutSeqTerm, WireableTerminal snappableInputNodeInSeqTerm)
	{
		if (!X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(hitNodeSeqInTerm, snappableOutputNodeOutSeqTerm))
		{
			Node nextNode = X3WireHelper.GetNextNode(hitNode.Node, upstream: true);
			WireableTerminal thisWiringEnd = ((nextNode == null) ? null : X3WireHelper.GetNodeSequenceTerminal(nextNode, Direction.Output));
			if (!hitNodeSeqInTerm.Connected || !X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(thisWiringEnd, snappableInputNodeInSeqTerm))
			{
				return true;
			}
		}
		return false;
	}

	private bool DoesNotCauseLoopsLeft(SnapperWrapper hitNode, WireableTerminal hitNodeSeqOutTerm, WireableTerminal snappableInputNodeInSeqTerm)
	{
		if (!X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(hitNodeSeqOutTerm, snappableInputNodeInSeqTerm))
		{
			if (!hitNodeSeqOutTerm.Connected || _snappableOutputNode == null)
			{
				return true;
			}
			Wire wire = hitNodeSeqOutTerm.ConnectedTerminal.Parent as Wire;
			IEnumerable<Node> enumerable = from term in X3WireHelper.GetWireSequenceTerminals(wire, Direction.Output)
				select (Node)term.ConnectedTerminal.Parent;
			foreach (Node item in enumerable)
			{
				WireableTerminal thisWiringEnd = ((item == null) ? null : X3WireHelper.GetNodeSequenceTerminal(item, Direction.Input));
				WireableTerminal thatWiringStart = ((_snappableOutputNode == null) ? null : X3WireHelper.GetNodeSequenceTerminal(_snappableOutputNode, Direction.Output));
				if (X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(thisWiringEnd, thatWiringStart))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private bool DoesNotCauseLoopsRight(SnapperWrapper hitNode, WireableTerminal hitNodeSeqInTerm, WireableTerminal snappableOutputNodeOutSeqTerm)
	{
		if (!X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(hitNodeSeqInTerm, snappableOutputNodeOutSeqTerm))
		{
			Node nextNode = X3WireHelper.GetNextNode(hitNode.Node, upstream: true);
			WireableTerminal thisWiringEnd = ((nextNode == null) ? null : X3WireHelper.GetNodeSequenceTerminal(nextNode, Direction.Output));
			WireableTerminal thatWiringStart = ((_snappableInputNode == null) ? null : X3WireHelper.GetNodeSequenceTerminal(_snappableInputNode, Direction.Input));
			if (!hitNodeSeqInTerm.Connected || _snappableInputNode == null || !X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(thisWiringEnd, thatWiringStart))
			{
				return true;
			}
		}
		return false;
	}

	private void ShowGhostBlocks(IEnumerable<ReparentingInformation> infos, DiagramCanvas diagramCanvas)
	{
		foreach (ReparentingInformation info in infos)
		{
			if (info.Element is Node parentNode)
			{
				ShowGhostBlock(parentNode, diagramCanvas);
			}
		}
	}

	private void ShowGhostBlock(Node parentNode, DiagramCanvas diagramCanvas)
	{
		GhostBlock ghostBlock = _currentGhostBlocks.Where((GhostBlock a) => a.ParentNode == parentNode).FirstOrDefault();
		if (ghostBlock == null)
		{
			if (_ghostBlocksPool.Count == 0)
			{
				ghostBlock = new GhostBlock();
			}
			else
			{
				ghostBlock = _ghostBlocksPool.Pop();
				X3Log.DebugLog.Assert(((FrameworkElement)ghostBlock).Parent == null, "Warning: ghostBlock.Parent != null in ShowGhostBlock");
			}
			_currentGhostBlocks.Add(ghostBlock);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)diagramCanvas).Children).Insert(0, (UIElement)(object)ghostBlock);
		}
		if ((object)((FrameworkElement)ghostBlock).Parent != diagramCanvas)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)(DiagramCanvas)(object)((FrameworkElement)ghostBlock).Parent).Children).Remove((UIElement)(object)ghostBlock);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)diagramCanvas).Children).Insert(0, (UIElement)(object)ghostBlock);
		}
		ghostBlock.ParentNode = parentNode;
		((FrameworkElement)ghostBlock).Height = parentNode.Height;
		((FrameworkElement)ghostBlock).Width = parentNode.Width;
		((DependencyObject)ghostBlock).SetValue(OffsetCanvas.TopProperty, (object)parentNode.Top);
		((DependencyObject)ghostBlock).SetValue(OffsetCanvas.LeftProperty, (object)parentNode.Left);
		((DependencyObject)ghostBlock).SetValue(Canvas.ZIndexProperty, (object)0);
		((UIElement)ghostBlock).Visibility = (Visibility)0;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static Node IsClumpCompletelySnapped(Node startNode, List<Node> endNodes)
	{
		Node node = startNode;
		bool flag = true;
		while (!endNodes.Contains(node))
		{
			if (node is PairedConfigurableMethodCall)
			{
				node = ((PairedConfigurableMethodCall)node).PairedStructure;
				continue;
			}
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(node, Direction.Output);
			if (nodeSequenceTerminal != null && nodeSequenceTerminal.Connected)
			{
				Wire wire = (Wire)nodeSequenceTerminal.ConnectedTerminal.Parent;
				if (!X3WireHelper.IsWireSnapped(wire))
				{
					flag = false;
					break;
				}
				if (X3WireHelper.GetWireSequenceTerminal(wire, Direction.Output).ConnectedTerminal.Parent is Node node2)
				{
					node = node2;
					continue;
				}
				flag = false;
				break;
			}
			flag = false;
			break;
		}
		if (!flag)
		{
			return null;
		}
		return node;
	}

	private static SnapperWrapper FindBestHitRectBasedOnArea(List<SnapperWrapper> hitNodes, ref Rect hitTestRect)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SnapperWrapper snapperWrapper = null;
		double num = 0.0;
		foreach (SnapperWrapper hitNode in hitNodes)
		{
			Rect val = new Rect(hitTestRect.X, hitTestRect.Y, hitTestRect.Width, hitTestRect.Height);
			if (snapperWrapper == null)
			{
				snapperWrapper = hitNode;
				val.Intersect(hitNode.Bounds);
				num = val.Height * val.Width;
				continue;
			}
			val.Intersect(hitNode.Bounds);
			double num2 = val.Height * val.Width;
			if (num2 > num)
			{
				snapperWrapper = hitNode;
				num = num2;
			}
		}
		return snapperWrapper;
	}

	private List<SnapperWrapper> HitTest(Rect rightHitRect, Diagram diagram)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<IViewElement> enumerable = diagram.HitTest(rightHitRect);
		List<SnapperWrapper> list = new List<SnapperWrapper>();
		foreach (IViewElement item in enumerable)
		{
			if (SnapperWrapper.CanSnapTo(item))
			{
				SnapperWrapper snapperWrapper = new SnapperWrapper((Wireable)item);
				if (!snapperWrapper.AlreadySelected(_selectionSetNode))
				{
					list.Add(snapperWrapper);
				}
			}
		}
		return list;
	}

	private static void FindSelectionEndNodes(HashSet<Node> selectionSet, HashSet<Wire> snappedWiresToDelete, List<Node> inputNodes, List<Node> outputNodes, List<Node> inputSnappableNodes, List<Node> outputSnappableNodes)
	{
		foreach (Node item in selectionSet)
		{
			CheckIsEndNode(item, selectionSet, snappedWiresToDelete, inputNodes, inputSnappableNodes, Direction.Input);
			CheckIsEndNode(item, selectionSet, snappedWiresToDelete, outputNodes, outputSnappableNodes, Direction.Output);
		}
	}

	private static void CheckIsEndNode(Node node, HashSet<Node> selectionSet, HashSet<Wire> snappedWiresToDelete, List<Node> endNodesList, List<Node> endNodeSnappableList, Direction direction)
	{
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(node, direction);
		if (nodeSequenceTerminal == null)
		{
			return;
		}
		if (nodeSequenceTerminal.Connected)
		{
			Wire wire = (Wire)nodeSequenceTerminal.ConnectedTerminal.Parent;
			WireTerminal wireSequenceTerminal = X3WireHelper.GetWireSequenceTerminal(wire, direction);
			if (wireSequenceTerminal == null)
			{
				return;
			}
			SnapperWrapper snapperWrapper = new SnapperWrapper((Wireable)wireSequenceTerminal.ConnectedTerminal.Parent);
			if (SnapperWrapper.CanSnapTo(snapperWrapper.Node) && !snapperWrapper.AlreadySelected(selectionSet))
			{
				if (X3WireHelper.IsWireSnapped(wire))
				{
					endNodeSnappableList.Add(node);
					snappedWiresToDelete.Add(wire);
				}
				endNodesList.Add(node);
			}
		}
		else
		{
			endNodeSnappableList.Add(node);
			endNodesList.Add(node);
		}
	}

	private HashSet<Node> FindConnectedSelection(Element element, HashSet<Node> selectionSet)
	{
		HashSet<Node> hashSet = new HashSet<Node>();
		FindConnectedSelectionRecursive(element, selectionSet, hashSet);
		return hashSet;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void FindConnectedSelectionRecursive(Element element, HashSet<Node> selectionSet, HashSet<Node> selectedClumpSet)
	{
		if (element is Wire)
		{
			Wire wire = (Wire)element;
			foreach (Terminal inputTerminal in wire.InputTerminals)
			{
				if (inputTerminal.Connected && inputTerminal.DataType == X3SequenceWireDataType.DataType && inputTerminal.ConnectedTerminal is NodeTerminal)
				{
					FindConnectedSelectionRecursive((Node)inputTerminal.ConnectedTerminal.Parent, selectionSet, selectedClumpSet);
				}
			}
			{
				foreach (Terminal outputTerminal in wire.OutputTerminals)
				{
					if (outputTerminal.Connected && outputTerminal.DataType == X3SequenceWireDataType.DataType && outputTerminal.ConnectedTerminal is NodeTerminal)
					{
						FindConnectedSelectionRecursive((Node)outputTerminal.ConnectedTerminal.Parent, selectionSet, selectedClumpSet);
					}
				}
				return;
			}
		}
		if (!(element is Node))
		{
			return;
		}
		Node node = (Node)element;
		if (selectionSet.Contains(node) && !selectedClumpSet.Contains(node))
		{
			selectedClumpSet.Add(node);
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(node, Direction.Input);
			if (nodeSequenceTerminal != null && nodeSequenceTerminal.Connected)
			{
				FindConnectedSelectionRecursive((Wire)nodeSequenceTerminal.ConnectedTerminal.Parent, selectionSet, selectedClumpSet);
			}
			else if (node is ConfigurableCaseStructure)
			{
				FindConnectedSelectionRecursive(((ConfigurableCaseStructure)node).PairedConfigurableMethodCall, selectionSet, selectedClumpSet);
			}
			WireableTerminal nodeSequenceTerminal2 = X3WireHelper.GetNodeSequenceTerminal(node, Direction.Output);
			if (nodeSequenceTerminal2 != null && nodeSequenceTerminal2.Connected)
			{
				FindConnectedSelectionRecursive((Wire)nodeSequenceTerminal2.ConnectedTerminal.Parent, selectionSet, selectedClumpSet);
			}
			else if (node is PairedConfigurableMethodCall)
			{
				FindConnectedSelectionRecursive(((PairedConfigurableMethodCall)node).PairedStructure, selectionSet, selectedClumpSet);
			}
		}
	}

	internal void SnapOnDelete()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (_outerBlocksToSnap == null)
		{
			return;
		}
		foreach (Tuple<SnapperWrapper, SnapperWrapper> item3 in _outerBlocksToSnap)
		{
			SnapperWrapper item = item3.Item1;
			SnapperWrapper item2 = item3.Item2;
			WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(item, Direction.Output);
			WireableTerminal nodeSequenceTerminal2 = X3WireHelper.GetNodeSequenceTerminal(item2, Direction.Input);
			Point val = nodeSequenceTerminal.HotspotSubtract(nodeSequenceTerminal2);
			X3BehaviorHelper.MoveNodeChainRecursive(item2, val.X, val.Y, WalkDirection.Right);
			Wire wireIfConnected = nodeSequenceTerminal.GetWireIfConnected();
			Wire wireIfConnected2 = nodeSequenceTerminal2.GetWireIfConnected();
			wireIfConnected?.Delete();
			wireIfConnected2?.Delete();
			nodeSequenceTerminal.Diagram.RootDiagram.WireBetweenNoAutoRouting(nodeSequenceTerminal, nodeSequenceTerminal2);
		}
	}
}
