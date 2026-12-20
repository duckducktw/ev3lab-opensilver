using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class MovementHelper
{
	private enum MoveAction
	{
		None,
		Bounds,
		Parent,
		CantReparent
	}

	private AdornerManager _adornerManager = new AdornerManager();

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private UIPosition _initialMovePoint;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private UIPosition _initialSizePoint;

	private Collection<ReparentingInformation> _reparentingInformation = new Collection<ReparentingInformation>();

	private Collection<FrameworkElement> _sizingElements = new Collection<FrameworkElement>();

	private bool _useTransactions = true;

	private UIPosition _newPosition;

	private DesignerParentInfo _interactiveDesignerParentInfo;

	private DesignerParentInfo _dropDesignerParentInfo;

	private DesignerParentInfo _currentParentInfo;

	private DesignerParentInfo _newDesignerParentInfo;

	private IDesignerParent _lastMouseOver;

	private Adorner _previewReparentAdorner;

	private bool _lastMovementFailed;

	private Dictionary<IDesignerParent, List<Adorner>> _moveAdorners = new Dictionary<IDesignerParent, List<Adorner>>();

	private bool _canRevertLastMovement;

	private Collection<FrameworkElement> _makeSpaceRightElements = new Collection<FrameworkElement>();

	private Collection<FrameworkElement> _makeSpaceDownElements = new Collection<FrameworkElement>();

	public static readonly Color HighlightParentColor = Color.FromArgb(byte.MaxValue, (byte)86, (byte)176, (byte)196);

	public static readonly string MakeSpaceStartElement = "MakeSpaceStartElement";

	private Point _reparentOffset;

	public DesignerEditControl EditControl { get; private set; }

	public MovementOptions Options { get; private set; }

	public SnapMoveSizeHelper SnapHelper { get; private set; }

	internal Point ResizeOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public UIPosition NewPosition
	{
		get
		{
			return _newPosition;
		}
		private set
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_newPosition = value;
			InteractiveDesignerParentInfo = null;
			DropDesignerParentInfo = null;
			DependencyObject val = (DependencyObject)(object)DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)EditControl.EditPanel, _newPosition.AddOffset((UIElement)(object)EditControl.EditPanel, _reparentOffset), null);
			if (val == null)
			{
				val = (DependencyObject)(object)EditControl.EditPanel;
			}
			IDesignerParent designerParent = null;
			while (val != null)
			{
				designerParent = DesignerNodeHelpers.GetNonInheritedDesignerParent((val is FrameworkElement) ? val : null);
				if (UpdateTargets(designerParent, (FrameworkElement)(object)((val is FrameworkElement) ? val : null)))
				{
					break;
				}
				val = VisualTreeWalker.GetParent(val);
			}
		}
	}

	public DesignerParentInfo InteractiveDesignerParentInfo
	{
		get
		{
			return _interactiveDesignerParentInfo;
		}
		private set
		{
			_interactiveDesignerParentInfo = value;
		}
	}

	public DesignerParentInfo DropDesignerParentInfo
	{
		get
		{
			return _dropDesignerParentInfo;
		}
		private set
		{
			_dropDesignerParentInfo = value;
		}
	}

	public DesignerParentInfo CurrentDesignerParentInfo
	{
		get
		{
			return _currentParentInfo;
		}
		private set
		{
			_currentParentInfo = value;
		}
	}

	public DesignerParentInfo NewDesignerParentInfo
	{
		get
		{
			return _newDesignerParentInfo;
		}
		private set
		{
			_newDesignerParentInfo = value;
		}
	}

	public DesignerParentInfo FirstDesignerParentInfo
	{
		get
		{
			if (DropDesignerParentInfo == null)
			{
				return InteractiveDesignerParentInfo;
			}
			return DropDesignerParentInfo;
		}
	}

	public bool ShouldBeginTransaction
	{
		get
		{
			if (_useTransactions)
			{
				return EditControl.SourceFile.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction;
			}
			return false;
		}
	}

	public bool HasElementsToMove
	{
		get
		{
			if (_reparentingInformation != null)
			{
				return _reparentingInformation.Count > 0;
			}
			return false;
		}
	}

	public bool HasElementsToMoveOrSize
	{
		get
		{
			if (_reparentingInformation == null || _reparentingInformation.Count <= 0)
			{
				return _sizingElements.Count > 0;
			}
			return true;
		}
	}

	private IEnumerable<ReparentingInformation> ReparentingInformation
	{
		get
		{
			return _reparentingInformation;
		}
		set
		{
			_reparentingInformation.Clear();
			if (value != null)
			{
				_reparentingInformation.AddRange(value);
			}
		}
	}

	private Adorner PreviewReparentAdorner
	{
		get
		{
			return _previewReparentAdorner;
		}
		set
		{
			if (value != null)
			{
				((UIElement)value).IsHitTestVisible = false;
				RemovePreviewHighlights();
				if (value != null)
				{
					_adornerManager.AddActiveAdorner(value, (FrameworkElement)(object)EditControl, value);
				}
			}
			else if (_previewReparentAdorner != null)
			{
				_adornerManager.RemoveAdorner(_previewReparentAdorner, (FrameworkElement)(object)EditControl, _previewReparentAdorner);
			}
			_previewReparentAdorner = value;
		}
	}

	public bool CanRevertLastMovement
	{
		get
		{
			return _canRevertLastMovement;
		}
		set
		{
			_canRevertLastMovement = value;
		}
	}

	internal bool LastMovementFailed
	{
		get
		{
			return _lastMovementFailed;
		}
		set
		{
			_lastMovementFailed = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "MovementHelper", Justification = "TODO")]
	public MovementHelper(DesignerEditControl editControl)
	{
		if (editControl == null)
		{
			throw new InvalidOperationException("Cannot use MovementHelper without a valid edit Control.");
		}
		EditControl = editControl;
		Options = new MovementOptions();
		SnapHelper = new SnapMoveSizeHelper();
	}

	private bool UpdateTargets(IDesignerParent target, FrameworkElement child)
	{
		if (target != null)
		{
			ReparentingStyle reparentingStyle = target.ReparentingStyle;
			if (reparentingStyle == ReparentingStyle.Interactive && target.CanAddChildren(ReparentingInformation))
			{
				InteractiveDesignerParentInfo = new DesignerParentInfo(child);
				return true;
			}
			if (reparentingStyle == ReparentingStyle.OnDrop && DropDesignerParentInfo == null && target.CanAddChildren(ReparentingInformation))
			{
				DropDesignerParentInfo = new DesignerParentInfo(child);
			}
		}
		return false;
	}

	public void InitializeMovement(UIPosition position, IEnumerable<FrameworkElement> elements)
	{
		CommonInit(position);
		foreach (FrameworkElement element in elements)
		{
			ReparentingInformation item = new ReparentingInformation(element, this);
			_reparentingInformation.Add(item);
		}
		SnapHelper.BeginSnapMoveElements(position, ReparentingInformation.Select((ReparentingInformation info) => info.VisualObject), null);
		FinishInitialization(position);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "reparenting", Justification = "TODO")]
	public void InitializeMovement(UIPosition position, IEnumerable<ReparentingInformation> reparentingInformation, bool offsetForResize)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		CommonInit(position);
		ReparentingInformation = reparentingInformation;
		FrameworkElement visualObject = reparentingInformation.First().VisualObject;
		IViewElement viewElement = DesignerNodeHelpers.GetViewElement((DependencyObject)(object)visualObject);
		Point value = new Point(0.0, 0.0);
		if (offsetForResize)
		{
			if (viewElement != null)
			{
				if (viewElement.Resizable)
				{
					IResizableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<IResizableItem>((DependencyObject)(object)visualObject);
					if (nonInheritedInterface != null && nonInheritedInterface.ResizeDirections != ResizeDirection.All)
					{
						value = new Point(viewElement.Width / 2.0, viewElement.Height);
						flag = false;
					}
					else if (nonInheritedInterface != null)
					{
						switch (nonInheritedInterface.PlacementPosition)
						{
						case PlacementPosition.Center:
							value = new Point(viewElement.Width / 2.0, viewElement.Height / 2.0);
							flag = false;
							break;
						case PlacementPosition.TopLeft:
							flag = false;
							break;
						case PlacementPosition.BottomRight:
							value = new Point(viewElement.Width, viewElement.Height);
							flag = true;
							break;
						}
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					value = new Point(viewElement.Width / 2.0, viewElement.Height / 2.0);
				}
			}
			else
			{
				value = new Point(0.0, 0.0);
			}
		}
		SnapHelper.BeginSnapMoveElements(position, ReparentingInformation.Select((ReparentingInformation info) => info.VisualObject), value);
		FinishInitialization(position);
		if (flag)
		{
			_reparentOffset = new Point(0.0 - value.X, 0.0 - value.Y);
		}
		ResizeOffset = new Point(0.0 - value.X, 0.0 - value.Y);
	}

	public void InitializeSizing(UIPosition position, IEnumerable<FrameworkElement> elements)
	{
		_sizingElements = new Collection<FrameworkElement>();
		_initialSizePoint = position;
		if (elements != null)
		{
			_sizingElements.AddRange(elements);
		}
		SnapHelper.BeginSnapSizeElements(position, elements);
	}

	public void InitializeMakeSpace(Panel startPanel, UIPosition pos, ITransactionInfo outerAsyncTransaction)
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)startPanel);
		if (modelForVisual != null)
		{
			outerAsyncTransaction.AddTag(new ObjectTag(MakeSpaceStartElement, modelForVisual));
		}
		AddChildrenToMakeSpace(startPanel, null, pos);
		InitializeMovement(pos, _makeSpaceDownElements.Union(_makeSpaceRightElements));
		InitializeSizing(pos, _sizingElements);
	}

	public void ShowMovementAdorners(UIPosition position)
	{
		ReparentingInformation reparentingInformation = ReparentingInformation.FirstOrDefault();
		if (reparentingInformation != null)
		{
			CurrentDesignerParentInfo = new DesignerParentInfo(reparentingInformation.CurrentDesignerParent, EditControl);
			NewPosition = position;
			MoveAction changeType = SelectAction();
			UpdateAdorners(changeType);
		}
	}

	public ICompletedTransaction MoveElements(UIPosition position)
	{
		return MoveElements(position, MovementDirection.Any);
	}

	public ICompletedTransaction MoveElements(UIPosition position, Action customMovementAction)
	{
		return MoveElements(position, MovementDirection.Any, null, customMovementAction);
	}

	public ICompletedTransaction MoveElements(UIPosition position, MovementDirection directionConstraint)
	{
		return MoveElements(position, directionConstraint, null, null);
	}

	public ICompletedTransaction MoveElements(UIPosition position, MovementDirection directionConstraint, IEnumerable<FrameworkElement> elements, Action customMovementAction)
	{
		CanRevertLastMovement = true;
		ReparentingInformation reparentingInformation = ReparentingInformation.FirstOrDefault();
		if (reparentingInformation == null)
		{
			return null;
		}
		ICompletedTransaction completedTransaction = null;
		Options.MovementDirection = directionConstraint;
		NewPosition = position;
		MoveAction moveAction = SelectAction();
		CurrentDesignerParentInfo = new DesignerParentInfo(reparentingInformation.CurrentDesignerParent, EditControl);
		NewDesignerParentInfo = CurrentDesignerParentInfo;
		IActiveTransaction activeTransaction = null;
		if (ShouldBeginTransaction)
		{
			activeTransaction = BeginTransaction("update pos", TransactionPurpose.NonUser);
			if (activeTransaction.GetTag("X3DoUnsnapSnap") != null)
			{
				ITransactionManager transactionManager = EditControl.SourceFile.TransactionManager;
				transactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.NestedTransactions);
			}
		}
		switch (moveAction)
		{
		case MoveAction.Bounds:
			ChangeBounds(elements);
			break;
		case MoveAction.Parent:
			if (CanChangeParents(ReparentingInformation, InteractiveDesignerParentInfo.Interface))
			{
				ChangeParents(ReparentingInformation, InteractiveDesignerParentInfo.Interface);
			}
			else
			{
				moveAction = MoveAction.CantReparent;
			}
			ChangeBounds(elements);
			break;
		}
		customMovementAction?.Invoke();
		if (activeTransaction != null)
		{
			completedTransaction = activeTransaction.Commit();
			if (completedTransaction.Status == TransactionResultStatus.FatalError)
			{
				LastMovementFailed = true;
				completedTransaction = null;
			}
			else
			{
				LastMovementFailed = false;
			}
			activeTransaction.Dispose();
		}
		UpdateAdorners(moveAction);
		return completedTransaction;
	}

	public void SizeElements(UIPosition position, bool allowFlipping)
	{
		SnapHelper.SnapSizeElements(position, DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)_sizingElements[0]), _sizingElements, allowFlipping);
	}

	public void MakeSpaceElements(UIPosition position)
	{
		CanRevertLastMovement = true;
		bool allowInteractiveReparenting = Options.AllowInteractiveReparenting;
		Options.AllowInteractiveReparenting = false;
		if (HasElementsToMoveOrSize)
		{
			if (ShouldBeginTransaction)
			{
				using IActiveTransaction activeTransaction = BeginTransaction("Make Space", TransactionPurpose.NonUser);
				MakeSpace(position);
				activeTransaction.Commit();
			}
			else
			{
				MakeSpace(position);
			}
		}
		Options.AllowInteractiveReparenting = allowInteractiveReparenting;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	public bool CanChangeParents(IEnumerable<ReparentingInformation> infos, IDesignerParent newParent)
	{
		NewDesignerParentInfo = new DesignerParentInfo(newParent, EditControl);
		IEnumerable<ReparentingInformation> source = infos.Where((ReparentingInformation info) => DesignerNodeProperties.GetMoveable((DependencyObject)(object)info.VisualObject) && info.Reparentable);
		ILookup<IDesignerParent, ReparentingInformation> lookup = source.ToLookup((ReparentingInformation info) => info.CurrentDesignerParent);
		List<ReparentingInformation> list = new List<ReparentingInformation>();
		foreach (IGrouping<IDesignerParent, ReparentingInformation> item in lookup)
		{
			if (item.Key != null && item.Key.CanRemoveChildren(item))
			{
				list.AddRange(item);
			}
		}
		DesignerParentInfo newParentInfo = new DesignerParentInfo(newParent, EditControl);
		IEnumerable<ReparentingInformation> enumerable = list.Where((ReparentingInformation info) => info.Element != newParentInfo.Model && info.CurrentDesignerParent != newParent);
		if (enumerable.Any() && newParent.CanAddChildren(enumerable))
		{
			return true;
		}
		return false;
	}

	public void ChangeParent(ReparentingInformation info, IDesignerParent newParent)
	{
		ChangeParents(new ReparentingInformation[1] { info }, newParent);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	public void ChangeParents(IEnumerable<ReparentingInformation> infos, IDesignerParent newParent)
	{
		NewDesignerParentInfo = new DesignerParentInfo(newParent, EditControl);
		IActiveTransaction activeTransaction = null;
		if (ShouldBeginTransaction)
		{
			activeTransaction = BeginTransaction("Update Bounds", TransactionPurpose.NonUser);
		}
		ReparentingInformation[] array = infos.Where((ReparentingInformation info) => (info.Reparentable || (newParent == null && info.Deletable)) && DesignerNodeProperties.GetMoveable((DependencyObject)(object)info.VisualObject) && info.CurrentDesignerParent != NewDesignerParentInfo.Interface).ToArray();
		ILookup<IDesignerParent, ReparentingInformation> lookup = array.ToLookup((ReparentingInformation info) => info.CurrentDesignerParent);
		foreach (IGrouping<IDesignerParent, ReparentingInformation> item in lookup)
		{
			if (item.Key != null)
			{
				item.Key.RemoveChildren(item);
			}
		}
		if (newParent != null && array.Any())
		{
			newParent.AddChildren(array);
		}
		CurrentDesignerParentInfo = NewDesignerParentInfo;
		activeTransaction?.Commit();
	}

	public void ChangeParentsToFirstAvailableParent()
	{
		if (CanChangeParents(ReparentingInformation, FirstDesignerParentInfo.Interface))
		{
			ChangeParents(ReparentingInformation, FirstDesignerParentInfo.Interface);
		}
	}

	public void FinishMakeSpace(UIPosition pos)
	{
		bool allowInteractiveReparenting = Options.AllowInteractiveReparenting;
		Options.AllowInteractiveReparenting = false;
		FinishMovement(pos);
		ClearMakeSpaceList(_makeSpaceRightElements);
		ClearMakeSpaceList(_makeSpaceDownElements);
		ClearMakeSpaceList(_sizingElements);
		Options.AllowInteractiveReparenting = allowInteractiveReparenting;
	}

	public void FinishMovement(UIPosition pos)
	{
		NewPosition = pos;
		if (!LastMovementFailed)
		{
			FinishOperation(pos);
		}
		foreach (ReparentingInformation item in ReparentingInformation)
		{
			((UIElement)item.VisualObject).IsHitTestVisible = true;
		}
		RemoveAdorners();
		_reparentingInformation.Clear();
		SnapHelper.EndSnapping();
		DropDesignerParentInfo = null;
		InteractiveDesignerParentInfo = null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ClearMakeSpaceList(Collection<FrameworkElement> list)
	{
		list.ForEach((FrameworkElement fe) =>
		{
			((UIElement)fe).IsHitTestVisible = true;
		});
		list.OfType<ISelectableSubItems>().ForEach((ISelectableSubItems custom) =>
		{
			custom.EndMakeSpace();
		});
		list.Clear();
	}

	private void CommonInit(UIPosition position)
	{
		LastMovementFailed = false;
		RemovePreviewHighlights();
		_reparentingInformation.Clear();
		SnapHelper.Clear();
		_initialMovePoint = position;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "position", Justification = "TODO")]
	private void FinishInitialization(UIPosition position)
	{
		ReparentingInformation = ReparentingInformation.Where((ReparentingInformation info) => DesignerNodeProperties.GetMoveable((DependencyObject)(object)info.VisualObject)).ToList();
		foreach (ReparentingInformation item in ReparentingInformation)
		{
			((UIElement)item.VisualObject).IsHitTestVisible = false;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "pos", Justification = "TODO")]
	private void FinishOperation(UIPosition pos)
	{
		if (!ReparentingInformation.Any())
		{
			return;
		}
		ReparentingInformation reparentingInformation = ReparentingInformation.First();
		if (Options.AllowInteractiveReparenting && !ReparentingInformation.Where((ReparentingInformation t) => !t.Reparentable).Any() && reparentingInformation.CurrentDesignerParent != FirstDesignerParentInfo.Interface)
		{
			ChangeParentsToFirstAvailableParent();
		}
		IDesignerParent designerParent = FirstDesignerParentInfo.Interface;
		if (designerParent == null)
		{
			return;
		}
		if (ShouldBeginTransaction)
		{
			using (IActiveTransaction activeTransaction = BeginTransaction("Finish placement", TransactionPurpose.NonUser))
			{
				designerParent.FinishPlacement(ReparentingInformation);
				activeTransaction.Commit();
				return;
			}
		}
		designerParent.FinishPlacement(ReparentingInformation);
	}

	private MoveAction SelectAction()
	{
		if (Options.AllowInteractiveReparenting && InteractiveDesignerParentInfo != null && !ReparentingInformation.Where((ReparentingInformation t) => !t.Reparentable).Any())
		{
			ReparentingInformation reparentingInformation = ReparentingInformation.FirstOrDefault();
			if (reparentingInformation != null && reparentingInformation.Reparentable && reparentingInformation.Element.Parent != InteractiveDesignerParentInfo.Model)
			{
				return MoveAction.Parent;
			}
		}
		return MoveAction.Bounds;
	}

	private void ChangeBounds(IEnumerable<FrameworkElement> constrainedElements)
	{
		ILookup<IDesignerParent, ReparentingInformation> lookup = ReparentingInformation.ToLookup((ReparentingInformation info) => info.CurrentDesignerParent);
		foreach (IGrouping<IDesignerParent, ReparentingInformation> item in lookup)
		{
			IDesignerParent key = item.Key;
			if (key == null)
			{
				continue;
			}
			if (constrainedElements != null)
			{
				key.UpdatePositions(item.Where((ReparentingInformation i) => constrainedElements.Contains(i.VisualObject)));
			}
			else
			{
				key.UpdatePositions(item);
			}
		}
	}

	private void MakeSpace(UIPosition position)
	{
		bool useTransactions = _useTransactions;
		_useTransactions = false;
		if (_sizingElements.Count > 0)
		{
			SnapHelper.SnapSizeMakeSpaceElements(position, DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)_sizingElements[0]), _sizingElements);
		}
		MoveElements(position, MovementDirection.LeftRight, _makeSpaceRightElements, null);
		MoveElements(position, MovementDirection.UpDown, _makeSpaceDownElements, null);
		_useTransactions = useTransactions;
	}

	private void AddChildrenToMakeSpace(Panel panel, FrameworkElement except, UIPosition startPosition)
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)panel);
		if (modelForVisual != null)
		{
			AddChildrenToMakeSpace(modelForVisual, panel, except, startPosition, recurse: true, MovementDirection.Any);
		}
	}

	private void AddChildrenToMakeSpace(Element parentElement, Panel panel, FrameworkElement except, UIPosition startPosition, bool recurse, MovementDirection allowableDirections)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		Point position = startPosition.GetPosition((UIElement)(object)panel);
		foreach (Element child in parentElement.Children)
		{
			if (child is NestedDiagram)
			{
				FrameworkElement val = EditControl.TryGetVisualForModel(child);
				Panel val2 = (Panel)(object)((val is Panel) ? val : null);
				if (val2 != null && (object)val2 != except)
				{
					MovementDirection allowableDirections2 = MovementDirection.UpDown;
					AddChildrenToMakeSpace(child, val2, (FrameworkElement)(object)val2, startPosition, recurse: false, allowableDirections2);
				}
				continue;
			}
			FrameworkElement val3 = EditControl.TryGetVisualForModel(child);
			if (val3 == null)
			{
				continue;
			}
			Rect uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)val3, (FrameworkElement)(object)panel);
			double bottom = uIElementRect.Bottom;
			double right = uIElementRect.Right;
			if (except == null || (val3 != except && !((DependencyObject)(object)val3).IsAncestorOf((DependencyObject)(object)except) && DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val3) != DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)except)))
			{
				if (bottom >= position.Y && (allowableDirections & MovementDirection.UpDown) != 0)
				{
					AddToMakeSpaceElements(_makeSpaceDownElements, val3, startPosition, MovementDirection.UpDown);
				}
				if (right >= position.X && (allowableDirections & MovementDirection.LeftRight) != 0)
				{
					AddToMakeSpaceElements(_makeSpaceRightElements, val3, startPosition, MovementDirection.LeftRight);
				}
			}
		}
		if (recurse && parentElement is NestedDiagram)
		{
			Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)panel);
			FrameworkElement val4 = EditControl.TryGetVisualForModel(parentElement);
			FrameworkElement val5 = EditControl.TryGetVisualForModel(parentElement.Parent);
			FrameworkElement resizableElement = DesignerNodeHelpers.GetResizableElement(val4, (FrameworkElement)(object)parentPanel, ignoreSelectable: true);
			if (resizableElement != null)
			{
				AddToMakeSpaceElements(_sizingElements, resizableElement, startPosition, MovementDirection.None);
			}
			else if (val4 != null && DesignerNodeHelpers.GetResizable((DependencyObject)(object)val4))
			{
				AddToMakeSpaceElements(_sizingElements, val4, startPosition, MovementDirection.None);
			}
			else if (val5 != null && DesignerNodeHelpers.GetResizable((DependencyObject)(object)val5))
			{
				AddToMakeSpaceElements(_sizingElements, val5, startPosition, MovementDirection.None);
			}
			AddChildrenToMakeSpace(parentElement.Parent, panel, (FrameworkElement)(object)panel, startPosition, recurse: true, MovementDirection.Any);
			AddChildrenToMakeSpace(parentPanel, val5, new UIPosition((UIElement)(object)panel, position));
		}
	}

	private static bool AddToMakeSpaceElements(Collection<FrameworkElement> elements, FrameworkElement element, UIPosition startPosition, MovementDirection direction)
	{
		bool result = false;
		if (!elements.Contains(element))
		{
			if (element is ISelectableSubItems selectableSubItems)
			{
				selectableSubItems.BeginMakeSpace(startPosition, direction);
			}
			elements.Add(element);
		}
		return result;
	}

	private IActiveTransaction BeginTransaction(string description, TransactionPurpose purpose)
	{
		ITransactionManager transactionManager = EditControl.SourceFile.TransactionManager;
		return transactionManager.BeginTransaction(description, purpose);
	}

	private void UpdateAdorners(MoveAction changeType)
	{
		UpdateParentHighlight(changeType);
		UpdateMoveAdorners(changeType);
		UpdateHoverAdorners(changeType);
	}

	private void RemoveAdorners()
	{
		RemovePreviewHighlights();
		_moveAdorners.ToArray().ForEach((KeyValuePair<IDesignerParent, List<Adorner>> item) =>
		{
			RemoveMoveAdorners(item.Key);
		});
		RemoveHoverAdorners();
	}

	private void UpdateHoverAdorners(MoveAction changeType)
	{
		if (changeType != MoveAction.CantReparent && Options.AllowInteractiveReparenting && Options.AllowManualReparenting && CurrentDesignerParentInfo.Interface != FirstDesignerParentInfo.Interface)
		{
			if (_lastMouseOver != FirstDesignerParentInfo.Interface)
			{
				RemoveHoverAdorners();
				_lastMouseOver = FirstDesignerParentInfo.Interface;
				if (FirstDesignerParentInfo.Interface is IDesignerParentAdornerProvider designerParentAdornerProvider)
				{
					designerParentAdornerProvider.GetDragOverAdorners(ReparentingInformation)?.ForEach((Adorner adorner) =>
					{
						AdornerManager adornerManager = _adornerManager;
						UIElement adornedElement = adorner.AdornedElement;
						adornerManager.AddActiveAdorner(this, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), adorner);
					});
				}
			}
		}
		else
		{
			RemoveHoverAdorners();
		}
		_adornerManager.GetAdorners(this).ForEach((Adorner adorner) =>
		{
			UpdateDesignerAdornerPosition(FirstDesignerParentInfo.Interface, adorner);
		});
	}

	private void RemoveHoverAdorners()
	{
		_adornerManager.RemoveAllAdorners(this, null);
		_lastMouseOver = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "changeType", Justification = "TODO")]
	private void UpdateMoveAdorners(MoveAction changeType)
	{
		IEnumerable<KeyValuePair<IDesignerParent, List<Adorner>>> source = _moveAdorners.Where((KeyValuePair<IDesignerParent, List<Adorner>> item) => !ReparentingInformation.Any((ReparentingInformation info) => info.CurrentDesignerParent == item.Key));
		source.ToList().ForEach((KeyValuePair<IDesignerParent, List<Adorner>> item) =>
		{
			RemoveMoveAdorners(item.Key);
		});
		ILookup<IDesignerParent, ReparentingInformation> items = ReparentingInformation.ToLookup((ReparentingInformation info) => info.CurrentDesignerParent);
		items.ForEach((IGrouping<IDesignerParent, ReparentingInformation> info) =>
		{
			UpdateMoveAdorners(info.Key, info);
		});
	}

	private void UpdateMoveAdorners(IDesignerParent forParent, IEnumerable<ReparentingInformation> infos)
	{
		if (forParent == null)
		{
			return;
		}
		if (!_moveAdorners.ContainsKey(forParent))
		{
			List<Adorner> list = new List<Adorner>();
			_moveAdorners.Add(forParent, list);
			if (forParent is IDesignerParentAdornerProvider designerParentAdornerProvider)
			{
				IEnumerable<Adorner> boundsChangeAdorners = designerParentAdornerProvider.GetBoundsChangeAdorners(infos);
				if (boundsChangeAdorners != null)
				{
					list.AddRange(boundsChangeAdorners);
					list.ForEach((Adorner adorner) =>
					{
						AdornerManager adornerManager = _adornerManager;
						IDesignerParent owner = forParent;
						UIElement adornedElement = adorner.AdornedElement;
						adornerManager.AddActiveAdorner(owner, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), adorner);
					});
				}
			}
		}
		_moveAdorners[forParent].ForEach((Adorner adorner) =>
		{
			UpdateDesignerAdornerPosition(forParent, adorner);
		});
	}

	private void RemoveMoveAdorners(IDesignerParent forParent)
	{
		_adornerManager.RemoveAllAdorners(forParent, null);
		_moveAdorners.Remove(forParent);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "parent", Justification = "TODO")]
	private void UpdateDesignerAdornerPosition(IDesignerParent parent, Adorner adorner)
	{
		if (adorner is IDesignerParentAdorner designerParentAdorner)
		{
			designerParentAdorner.UpdatePositions(ReparentingInformation);
		}
	}

	private void UpdateParentHighlight(MoveAction changeType)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		if (!Options.AllowInteractiveReparenting)
		{
			return;
		}
		FrameworkElement val = FirstDesignerParentInfo.Visual;
		bool flag = DesignerSurfaceProperties.GetHighlightDesignerParents((DependencyObject)(object)val);
		if (FirstDesignerParentInfo.Interface is IDesignerParentAdornerProvider designerParentAdornerProvider)
		{
			flag &= designerParentAdornerProvider.ShowHighlightRect;
		}
		if (flag && (changeType == MoveAction.Parent || FirstDesignerParentInfo.Interface.ReparentingStyle == ReparentingStyle.OnDrop))
		{
			if (val == DesignerNodeHelpers.GetRootElement((DependencyObject)(object)val))
			{
				val = (FrameworkElement)(object)EditControl.ScrollViewer;
			}
			if (!(PreviewReparentAdorner is HighlightAdorner highlightAdorner) || (object)highlightAdorner.AdornedElement != val)
			{
				PreviewReparentAdorner = new HighlightAdorner((UIElement)(object)val, (Brush)new SolidColorBrush(HighlightParentColor));
			}
		}
		else
		{
			RemovePreviewHighlights();
		}
	}

	private void RemovePreviewHighlights()
	{
		PreviewReparentAdorner = null;
	}

	static MovementHelper()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
	}
}
