using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public partial class SelectionTool : UserControl, IDesignerTool, IAsyncTransactionCreator, NationalInstruments.Core.Platform.Restricted.IDataObject, ISelectionManager
{
	internal enum DragMode
	{
		None,
		DragMove,
		MakeSpace,
		DragSelect,
		DragCopy,
		DragCopyOrCtrlClick,
		MakeSpaceCompass
	}

	private const int FreezeThreshold = 300;

	public const string X3DoUnsnapSnapTagName = "X3DoUnsnapSnap";

	public static readonly DependencyProperty SelectionToolProperty = DependencyProperty.RegisterAttached("SelectionTool", typeof(SelectionTool), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty ClickSelectionThresholdProperty = DependencyProperty.RegisterAttached("ClickSelectionThreshold", typeof(double), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.Inherits));

	private readonly DesignerItemCollection _hardSelectedItems = new DesignerItemCollection();

	private bool _isAggregate;

	private ICompletedTransaction _lastMoveTransaction;

	private ITransactionInfo _activeAsyncTransaction;

	private FrameworkElement _hoverSelect;

	private Rect _hoverSelectRect;

	private DragMode _dragMode;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private RubberBandAdorner _rubberBandAdorner;

	private UIPosition _rubberBandPanelStart;

	private FrameworkElement _delayDeselectElement;

	private SelectionAdorner _selectionAdorner;

	private bool _leftMouseDown;

	private bool _didLoadedInit;

	private MovementHelper _moveHelper;

	private IDisposable _dragUserTrackingLock;

	private List<Adorner> _pushAdorners;

	private UIPosition _lastClickPosition;

	private Point _nextPastePosition;

	private Point _lastDragOver;

	private bool _consumeLeftButtonUp;

	private bool _registeredTransactionStateChanged;

	private ITransactionManager _monitoredTransactionManager;

	private DesignerItem[] _dragStartSelection;

	private FrameworkElement _delayDeselectExcept;

	private bool _leftToolButStillOnIt;

	private List<FrameworkElement> _pendingRemoveChildren = new List<FrameworkElement>();

	private bool _pendingNotifySelectionChanged;

	private List<FrameworkElement> _queuedSelection = new List<FrameworkElement>();

	private int _selectionAdornerHideCount;

	private IDisposable _dragHideSelectionAdorner;

	private bool _hasCapture;

	private bool _dragging;



	private string TransactionSelectionKey => Designer.UniqueId + "_ActiveSelection";

	public bool Dragging
	{
		get
		{
			return _dragging;
		}
		private set
		{
			_dragging = value;
			NotifyOnDragging(value);
		}
	}

	public bool DoNotEnsureSelectionSanity { get; set; }

	public Point NextPastePosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _nextPastePosition;
		}
	}

	public static bool HoverSelect
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(SelectionTool), "HoverSelect", defaultValue: true);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(SelectionTool), "HoverSelect", value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IPushAdornerFactory, IPushAdornerFactoryInfo>> PushAdornerFactories { get; set; }

	public Element HoverSelectedElement => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_hoverSelect);

	public FrameworkElement HoverSelectedVisual => _hoverSelect;

	public IEnumerable<IDesignerItem> SelectedItems => _hardSelectedItems.Cast<IDesignerItem>();

	public IEnumerable<Element> SelectedElements => _hardSelectedItems.Models;

	public bool AreElementsSelected => _hardSelectedItems.Count > 0;

	public AdornerManager AdornerManager
	{
		get
		{
			if (Designer != null)
			{
				return Designer.AdornerManager;
			}
			return null;
		}
	}

	internal SelectionAdorner SelectionAdorner => _selectionAdorner;

	protected internal DesignerEditControl Designer { get; private set; }

	protected ICompletedTransaction LastMoveTransaction
	{
		get
		{
			return _lastMoveTransaction;
		}
		set
		{
			_lastMoveTransaction = value;
		}
	}

	private bool InX3VIDocument
	{
		get
		{
			if (Designer != null && Designer.SourceFile != null && Designer.SourceFile.MainDefinition != null)
			{
				return Designer.SourceFile.MainDefinition.OverridingModelDefinitionType == "X3VIDocument";
			}
			return false;
		}
	}

	private MovementHelper MovementHelper
	{
		get
		{
			if (_moveHelper == null)
			{
				_moveHelper = new MovementHelper(DesignerEditControl.GetDesigner((DependencyObject)(object)this));
			}
			return _moveHelper;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Seleted", Justification = "TODO")]
	protected IEnumerable<DesignerItem> HardSeletedItemsThatAreNotISelectableSlaves => _hardSelectedItems.Where((DesignerItem t) => !t.IsISelectableSlave());

	private Size MoveDelta
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			Size snapToGridSize = DesignerSurfaceProperties.GetSnapToGridSize((DependencyObject)(object)designer.EditPanel);
			if (KeyboardHelpers.IsShiftKeyDown())
			{
				snapToGridSize.Width *= 4.0;
				snapToGridSize.Height *= 4.0;
			}
			return snapToGridSize;
		}
	}

	public bool IsEditTool => true;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public ITransactionManager TransactionManager
	{
		get
		{
			DesignerEditControl designer = Designer;
			if (designer != null)
			{
				return Designer.SourceFile.TransactionManager;
			}
			return null;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	private void NotifyOnDragging(bool value)
	{
		ChildWindow contextHelpWindow = ((IGetContextHelpWindow)Application.Current.RootVisual).ContextHelpWindow;
		if (contextHelpWindow != null)
		{
			((UIElement)contextHelpWindow).IsHitTestVisible = !value;
		}
	}

	public static SelectionTool GetSelectionTool(DependencyObject source)
	{
		if (source != null)
		{
			return source.GetInheritedValue(SelectionToolProperty) as SelectionTool;
		}
		return null;
	}

	public static void SetClickSelectionThreshold(DependencyObject source, double threshold)
	{
		source.SetValue(ClickSelectionThresholdProperty, (object)threshold);
	}

	public static double GetClickSelectionThreshold(DependencyObject source)
	{
		return (double)source.GetInheritedValue(ClickSelectionThresholdProperty);
	}

	public static void RefreshAdorners(FrameworkElement source)
	{
		GetSelectionTool((DependencyObject)(object)source)?.RefreshItemAdorners(source);
	}

	public SelectionTool()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		AutomationProperties.SetName((DependencyObject)(object)this, "SelectionTool");
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		SetDragMode(DragMode.None);
		_pushAdorners = new List<Adorner>();
		InitializeComponent();
		InitHandlers();
		DesignerEditControl.AddModelVisualRemovingHandler((DependencyObject)(object)this, HandleModelVisualRemoving);
		_selectionAdorner = new SelectionAdorner(this);
		DocumentEditControl.AddNewObjectAddedHandler((DependencyObject)(object)this, OnPlacementRelease);
	}

	public void SelectItem(Element source, bool deselectOthers)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			FrameworkElement source2 = designer.TryGetVisualForModel(source);
			SelectItem(source2, deselectOthers);
		}
	}

	public void SelectItem(FrameworkElement source, bool deselectOthers)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null && source != null)
		{
			bool flag = false;
			FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)source);
			if (deselectOthers)
			{
				flag = DeselectAll(selectableElement, notify: false);
			}
			if (flag | HardSelectItem(source, notify: false, force: true, queueSelection: false))
			{
				NotifySelectionChanged((FrameworkElement)(object)this);
			}
		}
	}

	public void SelectItems(IEnumerable<Element> items)
	{
		DesignerEditControl editControl = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (editControl != null)
		{
			SelectItems(from item in items
				select editControl.TryGetVisualForModel(item) into item
				where item != null
				select item);
		}
	}

	public void SelectItems(IEnumerable<FrameworkElement> items)
	{
		SelectItems(items, null);
	}

	public void SelectItems(IEnumerable<FrameworkElement> items, ElementSelection selection)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			DeselectAll(notify: false);
			HardSelectItems(items, notify: false, selection);
			NotifySelectionChanged((FrameworkElement)(object)this);
		}
	}

	public bool IsItemSelected(DependencyObject item)
	{
		FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement(item);
		return _hardSelectedItems.Find(selectableElement) != null;
	}

	public void RefreshItemAdorners(FrameworkElement child)
	{
		if (!MultipleItemsSelected() && IsItemSelected((DependencyObject)(object)child))
		{
			AdornerManager.RemoveItemAdorners(this, child);
			AddSelectAdorners(child, newSelection: true, softSelect: false);
		}
	}

	public void DeselectAll()
	{
		DeselectAll(_hardSelectedItems.Any());
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool SkipVisualGivenExceptChild(FrameworkElement visual, FrameworkElement exceptChild)
	{
		if (object.ReferenceEquals(visual, exceptChild))
		{
			return true;
		}
		if (visual != null && exceptChild != null)
		{
			DesignerItem designerItem = new DesignerItem(visual);
			DesignerItem designerItem2 = new DesignerItem(exceptChild);
			DesignerItem iSelectableMaster = designerItem.GetISelectableMaster();
			if (iSelectableMaster != null && object.ReferenceEquals(iSelectableMaster.Model, designerItem2.Model))
			{
				return true;
			}
		}
		return false;
	}

	public bool DeselectAll(FrameworkElement exceptChild, bool notify)
	{
		if (exceptChild != null)
		{
			DesignerItem designerItem = new DesignerItem(exceptChild);
			if (designerItem.IsISelectableSlave())
			{
				return DeselectAll(designerItem.GetISelectableMaster().View, notify);
			}
		}
		bool flag = false;
		if (AdornerManager != null)
		{
			AdornerManager.RemoveAllAdorners(this, exceptChild);
		}
		FrameworkElement[] array = _hardSelectedItems.Select((DesignerItem item) => item.ContentPresenter).ToArray();
		foreach (FrameworkElement val in array)
		{
			if (!SkipVisualGivenExceptChild(val, exceptChild))
			{
				flag = true;
				DeselectItem(val, checkSelected: false, notify: false);
			}
		}
		ClearSelectedItems(exceptChild);
		if (notify && flag)
		{
			NotifySelectionChanged((FrameworkElement)(object)this);
		}
		return flag;
	}

	public virtual void DeleteSelectedItems()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (!SelectedItems.Any())
		{
			return;
		}
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("Delete items", TransactionPurpose.User);
		activeTransaction.AddTag(new BasicTag("DeleteSelection"));
		using (TransactionManager.BeginAtomicAction())
		{
			using IActiveTransaction activeTransaction2 = TransactionManager.BeginTransaction("Delete items", TransactionPurpose.User);
			bool flag = true;
			foreach (DesignerItem hardSelectedItem in _hardSelectedItems)
			{
				VisualTreeWalker.GetParent((DependencyObject)(object)hardSelectedItem.ContentPresenter);
				Element model = hardSelectedItem.Model;
				if (flag)
				{
					IViewElement viewElement = model.Parent as IViewElement;
					IViewElement viewElement2 = model as IViewElement;
					if (viewElement != null && viewElement2 != null)
					{
						IViewElement toViewModel = DesignerNodeProperties.GetModelElement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel) as IViewElement;
						_nextPastePosition = viewElement.TransformPoint(viewElement2.Bounds.TopLeft(), toViewModel);
						flag = false;
					}
				}
			}
			ElementSelection elementSelection = CreateElementSelection(_hardSelectedItems.Select((DesignerItem item) => item.ContentPresenter), forCopy: false);
			DeselectAll();
			elementSelection.Delete();
			activeTransaction2.Commit();
		}
		activeTransaction.Commit();
	}

	public void DeselectItem(FrameworkElement child)
	{
		DeselectItem(child, checkSelected: true, notify: true);
	}

	public void DeselectItem(Element child)
	{
		DesignerItem designerItem = _hardSelectedItems.Find(child);
		if (designerItem != null)
		{
			DeselectItem(designerItem.ContentPresenter, checkSelected: true, notify: true);
		}
	}

	public void SelectAll()
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)designer.EditPanel);
			ClearSelectedItems();
			SelectItems(modelForVisual.Children);
		}
	}

	public static bool TryGetSerializationReason(Dictionary<string, string> mergeData, out SerializationReason reason)
	{
		reason = SerializationReason.Copy;
		if (mergeData != null && mergeData.TryGetValue("SerializationReason", out var value))
		{
			reason = (SerializationReason)Enum.Parse(typeof(SerializationReason), value, ignoreCase: false);
			return true;
		}
		return false;
	}

	public void InitiateDrag()
	{
		if (DragDropSupport.InDragDrop)
		{
			return;
		}
		bool flag = false;
		if (_hardSelectedItems.Any() && !KeyboardHelpers.IsJustShiftKeyDown())
		{
			flag = true;
		}
		if (flag)
		{
			MakeMouseOverObjectAnchorOfSelection();
			if (KeyboardHelpers.IsJustExtendKeyDown() && CanCopy())
			{
				SetDragMode(DragMode.DragCopy);
			}
			else
			{
				SetDragMode(DragMode.DragMove);
			}
			Dragging = true;
			AdornerManager.HideAllAdornersExceptType(this, typeof(IShowsSelectionAdorner));
			((UIElement)_selectionAdorner).IsHitTestVisible = false;
			if (SelectedItems.Any())
			{
				_dragStartSelection = _hardSelectedItems.ToArray();
			}
			DragDropSupport.PlatformDoDragDrop((DependencyObject)(object)this, this, DragDropEffects.Copy | DragDropEffects.Move, DragDropComplete);
		}
	}

	public void CopySelectedItems()
	{
		CopySelectedItemsToClipboard(SerializationReason.Copy);
	}

	public string SerializeSelectedItems(SerializationReason reason)
	{
		return SerializeSelectedChildren(reason);
	}

	public void PasteSelectedItemsAtLocation(UIPosition position)
	{
		PasteCore(position);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void SelectChildrenInRect(Rect selectionRect)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (selectionRect.Width != 0.0 || selectionRect.Height != 0.0)
		{
			bool flag = false;
			FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this);
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)rootElement);
			if (modelForVisual is Diagram)
			{
				Panel val = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)rootElement, selectionRect.TopLeft(), null);
				Panel val2 = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)rootElement, selectionRect.BottomRight(), null);
				flag = ((val != val2) ? SelectModelChildrenInRect(modelForVisual, selectionRect) : SelectModelChildrenInRect(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val), selectionRect));
			}
			else if (modelForVisual is XamlElement)
			{
				flag = SelectXamlElementChildrenInRect((XamlElement)modelForVisual, selectionRect);
			}
			if (flag)
			{
				NotifySelectionChanged((FrameworkElement)(object)this);
			}
		}
	}

	public static ElementSelection CreateElementSelection(IEnumerable<FrameworkElement> selectedItems, bool forCopy)
	{
		ElementSelection elementSelection = new ElementSelection();
		foreach (FrameworkElement selectedItem in selectedItems)
		{
			if (selectedItem is IProvideModelElementSelection provideModelElementSelection)
			{
				provideModelElementSelection.AddToSelection(elementSelection);
			}
			else if (!forCopy || DesignerNodeHelpers.GetCanCopy((DependencyObject)(object)selectedItem))
			{
				Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedItem);
				elementSelection.SelectedElements.Add(modelForVisual);
			}
		}
		return elementSelection;
	}

	private void InitHandlers()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, OnPreviewMouseLeftButtonDown);
		DesigntimeCanvas.AddPreviewMouseLeftButtonUp((DependencyObject)(object)this, OnPreviewMouseLeftButtonUp);
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnMouseLeftButtonDown);
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, OnMouseLeftButtonUp);
		DesigntimeCanvas.AddMouseLeave((DependencyObject)(object)this, OnMouseLeave);
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)this, OnPreviewMouseMove);
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, OnMouseMove);
		DragDrop.AddDragEnterHandler((DependencyObject)(object)this, HandleDragEnter);
		DragDrop.AddDragLeaveHandler((DependencyObject)(object)this, HandleDragLeave);
		DragDrop.AddDragOverHandler((DependencyObject)(object)this, HandleDragOver);
		DragDrop.AddDropHandler((DependencyObject)(object)this, HandleDrop);
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
	}

	private void HandleDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (Dragging)
		{
			FinishDrag(e.GetPosition((UIElement)(object)this));
		}
	}

	private void HandleDragOver(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (Dragging)
		{
			_lastDragOver = e.GetPosition((UIElement)(object)this);
			HandleMouseMoveDuringDrag(_lastDragOver, force: false);
			e.Effects = DragDropEffects.Move;
		}
	}

	private void HandleDragLeave(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		UIPosition position = new UIPosition((FrameworkElement)(object)this, e);
		OnDragLeave(e, position);
	}

	internal void SetClickPosition(UIPosition pos)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		_lastClickPosition = pos;
		_nextPastePosition = _lastClickPosition.GetAsModelPosition(DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this));
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "unusedSender", Justification = "TODO")]
	internal AdornerPreprocessMouseEventResult ProcessMouseLeftButtonDown(object unusedSender, MouseButtonEventArgs e, bool preview)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		AdornerPreprocessMouseEventResult adornerPreprocessMouseEventResult = AdornerPreprocessMouseEventResult.None;
		UIPosition position = new UIPosition((UIElement)(object)this, ((MouseEventArgs)e).GetPosition((UIElement)(object)this));
		adornerPreprocessMouseEventResult = ProcessMouseLeftButtonDown(position, preview);
		if (adornerPreprocessMouseEventResult != AdornerPreprocessMouseEventResult.None)
		{
			e.Handled = true;
		}
		if (adornerPreprocessMouseEventResult == AdornerPreprocessMouseEventResult.Selected)
		{
			FrameworkElement frameworkElementNearPosition = DesignerNodeHelpers.GetFrameworkElementNearPosition((UIElement)(object)this, position, null, GetClickSelectionThreshold((DependencyObject)(object)this));
			((UIElement)(object)frameworkElementNearPosition).RaiseEvent(new SelectedMouseButtonDownEventArgs(e, (DependencyObject)(object)this));
		}
		return adornerPreprocessMouseEventResult;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal AdornerPreprocessMouseEventResult ProcessMouseLeftButtonDown(UIPosition position, bool preview)
	{
		AdornerPreprocessMouseEventResult adornerPreprocessMouseEventResult = AdornerPreprocessMouseEventResult.None;
		_leftMouseDown = true;
		SetClickPosition(position);
		object focusedElement = FocusManager.GetFocusedElement();
		FrameworkElement val = (FrameworkElement)((focusedElement is FrameworkElement) ? focusedElement : null);
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (!preview && (val == null || ((object)designer != val && !((DependencyObject)(object)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this)).IsAncestorOf((DependencyObject)(object)val))))
		{
			((UIElement)(object)designer).PlatformFocus();
		}
		if (_dragMode != DragMode.None)
		{
			return AdornerPreprocessMouseEventResult.Handled;
		}
		FrameworkElement frameworkElementNearPosition = DesignerNodeHelpers.GetFrameworkElementNearPosition((UIElement)(object)this, position, null, GetClickSelectionThreshold((DependencyObject)(object)this));
		bool flag = false;
		FrameworkElement val2 = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementNearPosition);
		if (val2 != null)
		{
			FrameworkElement selectionTarget = DesignerNodeProperties.GetSelectionTarget((DependencyObject)(object)val2);
			if (selectionTarget != null)
			{
				val2 = selectionTarget;
			}
		}
		if (val2.IsISelectableChild())
		{
			val2 = val2.GetISelectableParentVisual();
		}
		if (!KeyboardHelpers.IsJustExtendKeyDown() && !KeyboardHelpers.IsJustShiftKeyDown())
		{
			if (!IsItemSelected((DependencyObject)(object)val2))
			{
				flag |= DeselectAll(val2, notify: false);
			}
			else
			{
				MultipleItemsSelected();
			}
		}
		if (DesignerNodeHelpers.GetFavorChildSelection((DependencyObject)(object)frameworkElementNearPosition))
		{
			if (!preview)
			{
				Panel visualElement = (Panel)(object)((frameworkElementNearPosition is Panel) ? frameworkElementNearPosition : null);
				Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
				if (modelForVisual != null)
				{
					FrameworkElement val3 = Designer.TryGetVisualForModel(modelForVisual);
					Panel val4 = (Panel)(object)((val3 is Panel) ? val3 : null);
					if (val4 != null)
					{
						visualElement = val4;
					}
				}
				if (KeyboardHelpers.IsJustExtendKeyDown())
				{
					StartMakeSpace();
				}
				else
				{
					StartDragSelect();
				}
			}
		}
		else if (val2 != null)
		{
			if (KeyboardHelpers.IsJustExtendKeyDown() || KeyboardHelpers.IsJustShiftKeyDown())
			{
				if (KeyboardHelpers.IsJustExtendKeyDown())
				{
					SetDragMode(DragMode.DragCopyOrCtrlClick);
				}
				_delayDeselectElement = val2;
				adornerPreprocessMouseEventResult = AdornerPreprocessMouseEventResult.Handled;
			}
			else
			{
				bool flag2 = HardSelectItem(frameworkElementNearPosition, notify: false, force: false, queueSelection: true);
				if (flag2)
				{
					flag = false;
				}
				bool canOperateWithEditTool = DesignerSurfaceProperties.GetCanOperateWithEditTool((DependencyObject)(object)this);
				if (flag2 || !preview || !canOperateWithEditTool)
				{
					if (!preview)
					{
						FinishQueuedSelection();
					}
					adornerPreprocessMouseEventResult = AdornerPreprocessMouseEventResult.Selected;
				}
			}
		}
		if (flag)
		{
			NotifySelectionChanged((FrameworkElement)(object)this);
		}
		if (adornerPreprocessMouseEventResult == AdornerPreprocessMouseEventResult.None && (MultipleItemsSelected() || !_isAggregate || !preview))
		{
			adornerPreprocessMouseEventResult = AdornerPreprocessMouseEventResult.Handled;
		}
		return adornerPreprocessMouseEventResult;
	}

	internal void ProcessMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		e.Handled = ProcessMouseLeftButtonUp(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
		if (!_consumeLeftButtonUp)
		{
			return;
		}
		_consumeLeftButtonUp = false;
		if (Mouse.Captured == null)
		{
			UIElement visualAboveTargetObject = PlatformSupport.GetVisualAboveTargetObject(((RoutedEventArgs)(object)e).GetOriginalSource());
			if (visualAboveTargetObject != null)
			{
				((UIElement)(object)visualAboveTargetObject).RaiseEvent(new SelectedMouseButtonUpEventArgs(e, (DependencyObject)(object)this));
			}
			e.Handled = true;
		}
	}

	internal bool ProcessMouseLeftButtonUp(UIPosition pos)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		_leftMouseDown = false;
		if (_dragMode != DragMode.None)
		{
			_delayDeselectExcept = null;
		}
		FinishQueuedSelection();
		if (KeyboardHelpers.IsJustExtendKeyDown() || KeyboardHelpers.IsJustShiftKeyDown())
		{
			if (IsItemSelected((DependencyObject)(object)_delayDeselectElement))
			{
				DeselectItem(_delayDeselectElement, checkSelected: true, notify: true);
			}
			else
			{
				HardSelectItem(_delayDeselectElement, notify: true, force: false, queueSelection: false);
			}
			result = true;
		}
		if (_dragMode == DragMode.DragCopyOrCtrlClick)
		{
			SetDragMode(DragMode.None);
			result = true;
		}
		if (_dragMode != DragMode.None)
		{
			result = true;
			FinishDrag(pos.GetPosition((UIElement)(object)this));
		}
		if (_delayDeselectExcept != null)
		{
			DeselectAll();
			HardSelectItem(_delayDeselectExcept, notify: true, force: false, queueSelection: false);
			result = true;
		}
		_delayDeselectExcept = null;
		return result;
	}

	internal bool ProcessMouseMove(UIPosition pos)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		Point position = pos.GetPosition((UIElement)(object)this);
		if (_dragMode != DragMode.None && !Dragging)
		{
			flag = !HandleMouseMoveDuringDrag(position, force: false);
		}
		if (flag && PlatformSupport.UserStartedDrag(pos) && _leftMouseDown)
		{
			if (_dragMode == DragMode.DragCopyOrCtrlClick)
			{
				if (!IsItemSelected((DependencyObject)(object)_delayDeselectElement))
				{
					DeselectAll(_delayDeselectElement, notify: false);
					HardSelectItem(_delayDeselectElement, notify: true, force: false, queueSelection: true);
				}
				InitiateDrag();
			}
			else
			{
				InitiateDrag();
			}
		}
		return false;
	}

	internal bool ProcessPreviewMouseMove(UIPosition position)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (DragDropSupport.InDragDrop)
		{
			return true;
		}
		if (_isAggregate && (object)Mouse.Captured != this && !KeyboardHelpers.IsExtendKeyDown() && HoverSelect && Mouse.LeftButton == MouseButtonState.Released)
		{
			FrameworkElement frameworkElementNearPosition = DesignerNodeHelpers.GetFrameworkElementNearPosition((UIElement)(object)this, position, null, GetClickSelectionThreshold((DependencyObject)(object)this));
			FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementNearPosition);
			if (IsItemSelected((DependencyObject)(object)selectableElement))
			{
				((FrameworkElement)(object)this).SetForceCursor(force: false);
			}
			else if (_dragMode == DragMode.None)
			{
				if (selectableElement != null)
				{
					if (!_hardSelectedItems.Any((DesignerItem item) => item.ContentPresenter == selectableElement))
					{
						SoftSelectItem(selectableElement, frameworkElementNearPosition);
					}
					((FrameworkElement)(object)this).SetForceCursor(force: true);
				}
				else if (_hoverSelect != null && !_hoverSelectRect.Contains(position.GetPosition((UIElement)(object)this)))
				{
					DeselectItem(_hoverSelect, checkSelected: false, notify: false);
					_hoverSelect = null;
				}
			}
		}
		return false;
	}

	internal void StartDrag(DragMode dragMode)
	{
		SetDragMode(dragMode);
		UIPosition lastClickPosition = _lastClickPosition;
		if (_dragMode == DragMode.MakeSpace)
		{
			Panel startPanel = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)this, lastClickPosition, null);
			DeselectAll();
			MovementHelper.InitializeMakeSpace(startPanel, lastClickPosition, _activeAsyncTransaction);
			_hasCapture = ((UIElement)(object)this).PlatformCaptureMouse();
		}
		else if (_dragMode == DragMode.DragCopy)
		{
			BeginDragCopy(lastClickPosition);
		}
		else if (_dragMode == DragMode.DragSelect)
		{
			_hasCapture = ((UIElement)(object)this).PlatformCaptureMouse();
		}
		else if (_dragMode == DragMode.DragMove)
		{
			if (_hardSelectedItems.Count > 300)
			{
				_selectionAdorner.Freeze(lastClickPosition);
			}
			MovementHelper.Options.AllowInteractiveReparenting = true;
			MovementHelper.InitializeMovement(lastClickPosition, _hardSelectedItems.Select((DesignerItem item) => item.ContentPresenter));
		}
		if (_dragUserTrackingLock != null)
		{
			_dragUserTrackingLock.Dispose();
		}
		_dragUserTrackingLock = Designer.BeginUserTracking();
	}

	internal bool HandleMouseMoveDuringDrag(Point point, bool force)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (_dragMode == DragMode.DragCopy || _dragMode == DragMode.DragCopyOrCtrlClick)
		{
			return false;
		}
		UIPosition uIPosition = new UIPosition((UIElement)(object)this, point);
		if (_rubberBandAdorner != null)
		{
			_rubberBandAdorner.UpdateEndpoint(uIPosition.GetPosition((UIElement)(object)this));
		}
		if (_dragMode == DragMode.DragSelect)
		{
			return true;
		}
		if (_selectionAdorner.Frozen)
		{
			_selectionAdorner.FreezeDelta(uIPosition);
			if (!force)
			{
				MovementHelper.ShowMovementAdorners(uIPosition);
				return true;
			}
		}
		if (TransactionManager.ActiveTransactionOwner != this)
		{
			return false;
		}
		using (Designer.SourceFile.TransactionManager.BeginAtomicAction())
		{
			if (_dragMode == DragMode.MakeSpace)
			{
				LastMoveTransaction = SizingRevertRecommitHelper.RevertRecommitAction(Designer.SourceFile.TransactionManager, uIPosition, "Dragging", (object data, Point delta, IActiveTransaction activeTransaction2) =>
				{
					//IL_0013: Unknown result type (might be due to invalid IL or missing references)
					if (MovementHelper.HasElementsToMoveOrSize)
					{
						UIPosition position = ((UIPosition)data).AddOffset(delta);
						MovementHelper.MakeSpaceElements(position);
					}
					return true;
				}, () =>
				{
					if (LastMoveTransaction != null)
					{
						ICompletedTransaction lastMoveTransaction = LastMoveTransaction;
						LastMoveTransaction.RevertCommittedNestedTransaction();
						LastMoveTransaction = null;
						return lastMoveTransaction;
					}
					return (ICompletedTransaction)null;
				});
			}
			else if (_dragMode == DragMode.DragMove)
			{
				if (LastMoveTransaction != null)
				{
					LastMoveTransaction.RevertCommittedNestedTransaction();
					LastMoveTransaction = null;
				}
				if (MovementHelper.HasElementsToMoveOrSize)
				{
					ITransactionManager transactionManager = Designer.SourceFile.TransactionManager;
					using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Dragging", TransactionPurpose.NonUser);
					if (activeTransaction.GetTag("X3DoUnsnapSnap") != null)
					{
						transactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.NestedTransactions);
					}
					MovementHelper.MoveElements(uIPosition);
					LastMoveTransaction = activeTransaction.Commit();
				}
			}
			if ((LastMoveTransaction != null && LastMoveTransaction.Status == TransactionResultStatus.FatalError) || !MovementHelper.CanRevertLastMovement)
			{
				LastMoveTransaction = null;
			}
		}
		return true;
	}

	protected internal virtual void FinishDrag(Point mousePosition, bool canceling)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (_dragUserTrackingLock != null)
		{
			_dragUserTrackingLock.Dispose();
			_dragUserTrackingLock = null;
		}
		if (_dragMode == DragMode.None)
		{
			return;
		}
		bool cancel = false;
		if (!canceling)
		{
			HandleMouseMoveDuringDrag(mousePosition, force: true);
		}
		UIPosition uIPosition = new UIPosition((UIElement)(object)this, mousePosition);
		switch (_dragMode)
		{
		case DragMode.MakeSpace:
			RemoveRubberBandAdorner();
			MovementHelper.FinishMakeSpace(uIPosition);
			break;
		case DragMode.DragMove:
			((FrameworkElement)this).Cursor = Cursors.Arrow;
			cancel = MovementHelper.LastMovementFailed;
			MovementHelper.FinishMovement(uIPosition);
			break;
		case DragMode.DragSelect:
		{
			FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this);
			SelectChildrenInRect(new Rect(_rubberBandPanelStart.GetPosition((UIElement)(object)rootElement), uIPosition.GetPosition((UIElement)(object)rootElement)));
			RemoveRubberBandAdorner();
			break;
		}
		}
		if (!canceling)
		{
			CompleteTransaction(cancel);
		}
		_lastMoveTransaction = null;
		if (_selectionAdorner.Frozen)
		{
			_selectionAdorner.Unfreeze();
		}
		((FrameworkElement)(object)this).InvalidateVisual();
		SetDragMode(DragMode.None);
		if (_hasCapture)
		{
			((UIElement)(object)this).PlatformReleaseMouseCapture();
			_hasCapture = false;
		}
		Dragging = false;
		foreach (FrameworkElement pendingRemoveChild in _pendingRemoveChildren)
		{
			if (Designer.TryGetVisualForModel(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)pendingRemoveChild)) == null)
			{
				RemoveSelectableChildren(pendingRemoveChild);
			}
		}
		_pendingRemoveChildren.Clear();
		foreach (DesignerItem item in _hardSelectedItems.ToList())
		{
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item.View) != item.Model || item.Model.Parent == null)
			{
				X3Log.DebugLog.Assert(condition: false, "Removing item from SelectionTool because its model has changed or because item.Model.Parent == null.");
				_hardSelectedItems.Remove(item);
			}
		}
	}

	public void MoveSelectedLeft()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if (_hardSelectedItems.Count == 1 && _hardSelectedItems[0] is ISelectableSubItems selectableSubItems)
		{
			flag = !selectableSubItems.MoveSelectedLeft();
		}
		if (flag)
		{
			bool roundDuringMovement = DesignerSurfaceProperties.GetRoundDuringMovement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel);
			Size moveDelta = MoveDelta;
			MoveSelected(-1.0 * moveDelta.Width, 0.0, roundDuringMovement);
		}
	}

	public void MoveSelectedRight()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if (_hardSelectedItems.Count == 1 && _hardSelectedItems[0] is ISelectableSubItems selectableSubItems)
		{
			flag = !selectableSubItems.MoveSelectedRight();
		}
		if (flag)
		{
			bool roundDuringMovement = DesignerSurfaceProperties.GetRoundDuringMovement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel);
			Size moveDelta = MoveDelta;
			MoveSelected(moveDelta.Width, 0.0, roundDuringMovement);
		}
	}

	public void MoveSelectedUp()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if (_hardSelectedItems.Count == 1 && _hardSelectedItems[0] is ISelectableSubItems selectableSubItems)
		{
			flag = !selectableSubItems.MoveSelectedUp();
		}
		if (flag)
		{
			bool roundDuringMovement = DesignerSurfaceProperties.GetRoundDuringMovement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel);
			Size moveDelta = MoveDelta;
			MoveSelected(0.0, -1.0 * moveDelta.Height, roundDuringMovement);
		}
	}

	public void MoveSelectedDown()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if (_hardSelectedItems.Count == 1 && _hardSelectedItems[0] is ISelectableSubItems selectableSubItems)
		{
			flag = !selectableSubItems.MoveSelectedDown();
		}
		if (flag)
		{
			bool roundDuringMovement = DesignerSurfaceProperties.GetRoundDuringMovement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel);
			Size moveDelta = MoveDelta;
			MoveSelected(0.0, moveDelta.Height, roundDuringMovement);
		}
	}

	internal bool StartDragSelect()
	{
		CreateRubberBandAdorner(makeSpace: false, _lastClickPosition);
		StartDrag(DragMode.DragSelect);
		return true;
	}

	internal bool StartMakeSpace()
	{
		CreateRubberBandAdorner(makeSpace: true, _lastClickPosition);
		StartDrag(DragMode.MakeSpace);
		return true;
	}

	internal bool ProcessDragEnter(NationalInstruments.Core.Platform.Restricted.IDataObject data)
	{
		bool result = false;
		if (!_leftToolButStillOnIt)
		{
			bool flag = false;
			if (data == this)
			{
				flag = true;
			}
			if (!flag && data.GetDataPresent("DesignerID") && data.GetData("DesignerID") is string text && text == Designer.UniqueId)
			{
				flag = true;
			}
			if (!flag && data.GetDataPresent("PersistentObject"))
			{
				DragInformation dragInformation = DragInformation.ExtractDragInformation(data);
				if (dragInformation != null && dragInformation.DragAction == DragAction.Movement && dragInformation.OriginatingDesignerIdentifier.Equals(Designer.UniqueId))
				{
					flag = true;
				}
			}
			if (flag && _dragUserTrackingLock == null)
			{
				Dragging = true;
				DragMode dragMode = _dragMode;
				if (dragMode == DragMode.None)
				{
					dragMode = ((!KeyboardHelpers.IsJustExtendKeyDown()) ? DragMode.DragMove : DragMode.DragCopy);
				}
				StartDrag(dragMode);
				result = true;
			}
		}
		else
		{
			_leftToolButStillOnIt = false;
		}
		return result;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (!_didLoadedInit)
		{
			ICompositionHost host = ((DependencyObject)(object)this).GetHost();
			if (host != null)
			{
				host.CompositionContainer.SatisfyImportsOnce(this);
				_didLoadedInit = true;
			}
		}
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
		if (adornerLayer != null && !adornerLayer.Contains(_selectionAdorner))
		{
			adornerLayer.Add(_selectionAdorner);
		}
		RegisterTransactionStateChanged();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		UnregisterTransactionStateChanged();
	}

	private void OnPlacementRelease(object sender, RoutedEventArgs e)
	{
		PlacementReleaseEventArgs e2 = (PlacementReleaseEventArgs)(object)e;
		if (Designer == null)
		{
			return;
		}
		List<FrameworkElement> list = new List<FrameworkElement>();
		if (e2.Status == PlacementStatus.Placed || e2.Status == PlacementStatus.HelperToolFinished)
		{
			list.AddRange(from item in e2.NewItems
				where item.Model.HasParent
				select item.View);
		}
		SelectItems(list);
	}

	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseLeftButtonDown(sender, e, preview: true);
		_consumeLeftButtonUp = e.Handled;
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseLeftButtonDown(sender, e, preview: false);
		if (!SelectedItems.Any())
		{
			((UIElement)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this)).PlatformFocus();
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private void OnPreviewMouseMove(object sender, MouseEventArgs e)
	{
		ProcessPreviewMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	private void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseLeftButtonUp(e);
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		FinishQueuedSelection();
	}

	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		_consumeLeftButtonUp = false;
	}

	private void CanDelete(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = SelectedItems.Any() && !Designer.IsTrackingUser;
	}

	private void OnDeleteSelected(object sender, ExecutedRoutedEventArgs e)
	{
		DeleteSelectedItems();
	}

	private void HandleModelVisualRemoving(object sender, RoutedEventArgs e)
	{
		object originalSource = e.GetOriginalSource();
		FrameworkElement val = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
		if (!InsideDragOperation())
		{
			RemoveSelectableChildren(val);
		}
		else
		{
			_pendingRemoveChildren.Add(val);
		}
	}

	private void HandleDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		OnDragEnter(sender, e);
	}

	private void OnMoveSelectedLeft(object sender, ExecutedRoutedEventArgs e)
	{
		MoveSelectedLeft();
	}

	private void OnMoveSelectedRight(object sender, ExecutedRoutedEventArgs e)
	{
		MoveSelectedRight();
	}

	private void OnMoveSelectedUp(object sender, ExecutedRoutedEventArgs e)
	{
		MoveSelectedUp();
	}

	private void OnMoveSelectedDown(object sender, ExecutedRoutedEventArgs e)
	{
		MoveSelectedDown();
	}

	private void OnCopy(object sender, ExecutedRoutedEventArgs e)
	{
		Copy();
	}

	public void Copy()
	{
		CopySelectedItemsToClipboard(SerializationReason.Copy);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void OnCut(object sender, ExecutedRoutedEventArgs e)
	{
		Cut();
	}

	public void Cut()
	{
		CopySelectedItemsToClipboard(SerializationReason.Cut);
		DeleteSelectedItems();
	}

	private void HandleTransactionStarted(object sender, TransactionEventArgs e)
	{
		if (e.TransactionInfo.Purpose == TransactionPurpose.User)
		{
			e.TransactionInfo.AddTag(new ObjectTag(TransactionSelectionKey, GetSelectionTransactionInfo()));
		}
	}

	private void HandleAtomicActionComplete(object sender, AtomicActionCompleteEventArgs e)
	{
		if (e.Pass < 1)
		{
			e.NeedsAnotherPass = true;
		}
		else if (e.Pass == 1 && _pendingNotifySelectionChanged)
		{
			NotifySelectionChanged((FrameworkElement)(object)this, force: true);
			_pendingNotifySelectionChanged = false;
		}
	}

	private void HandleTransactionStateChanged(object sender, TransactionEventArgs e)
	{
		if ((e.Reason == TransactionChangeReason.Undone || e.Reason == TransactionChangeReason.Redone) && e.TransactionInfo.GetTag(TransactionSelectionKey) is ObjectTag objectTag)
		{
			TransactionSelectionInfo selectionInfo = objectTag.TagValue as TransactionSelectionInfo;
			if (selectionInfo != null)
			{
				((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
				{
					if (!selectionInfo.SelectedModelElements.Any())
					{
						DeselectAll();
					}
					else
					{
						List<Element> list = new List<Element>(selectionInfo.SelectedModelElements);
						bool flag = false;
						foreach (IDesignerItem selectedItem in SelectedItems)
						{
							if (!list.Contains(selectedItem.Model))
							{
								flag = true;
								break;
							}
							list.Remove(selectedItem.Model);
						}
						if (list.Any())
						{
							flag = true;
						}
						if (flag)
						{
							List<FrameworkElement> toSelect = new List<FrameworkElement>();
							foreach (Element selectedModelElement in selectionInfo.SelectedModelElements)
							{
								FrameworkElement val = Designer.TryGetVisualForModel(selectedModelElement);
								if (val != null && val != null && !toSelect.Contains(val))
								{
									toSelect.Add(val);
								}
							}
							if (Designer.IsAnimatingAtomicAction)
							{
								EventHandler eventHandler = null;
								eventHandler = (object _o, EventArgs _e) =>
								{
									SelectItems(toSelect, selectionInfo.ElementSelection);
									Designer.AtomicAnimationComplete -= eventHandler;
								};
								Designer.AtomicAnimationComplete += eventHandler;
							}
							else
							{
								SelectItems(toSelect, selectionInfo.ElementSelection);
							}
						}
					}
				}));
			}
		}
		if (!_monitoredTransactionManager.InAtomicAction && (e.Reason == TransactionChangeReason.Redone || e.Reason == TransactionChangeReason.Undone || e.Reason == TransactionChangeReason.Completed) && _pendingNotifySelectionChanged)
		{
			NotifySelectionChanged((FrameworkElement)(object)this);
			_pendingNotifySelectionChanged = false;
		}
	}

	private void OnSelectAll(object sender, ExecutedRoutedEventArgs e)
	{
		SelectAll();
	}

	private void OnPaste(object sender, ExecutedRoutedEventArgs e)
	{
		Paste();
	}

	public void Paste()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		Panel val = (Panel)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)designer.EditPanel);
		Point position = DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)val, _nextPastePosition, 1);
		UIPosition uIPosition = DesignerSurfaceProperties.TranslateToUIPosition(val, position);
		Point val2 = uIPosition.GetPosition((UIElement)(object)val);
		Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)(object)val, (FrameworkElement)(object)val);
		if (!visualBoundingRect.Contains(val2))
		{
			val2.X = visualBoundingRect.Left + visualBoundingRect.Width / 2.0;
			val2.Y = visualBoundingRect.Top + visualBoundingRect.Height / 2.0;
			position = DesignerSurfaceProperties.TranslateToModelPosition(val, val2);
			position = DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)val, position, 1);
			uIPosition = DesignerSurfaceProperties.TranslateToUIPosition(val, position);
		}
		Rect val3 = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)designer.ScrollViewer, (FrameworkElement)(object)this);
		val3.Width = designer.ScrollViewer.ViewportWidth / designer.ControlZoomValue;
		val3.Height = designer.ScrollViewer.ViewportHeight / designer.ControlZoomValue;
		if (val3.Width > visualBoundingRect.Width || val3.Height > visualBoundingRect.Height)
		{
			val3 = visualBoundingRect;
		}
		if ((_nextPastePosition.X == 0.0 && _nextPastePosition.Y == 0.0) || !val3.Contains(val2))
		{
			val2 = new Point(val3.X + val3.Width / 2.0, val3.Y + val3.Height / 2.0);
			position = DesignerSurfaceProperties.TranslateToModelPosition(val, val2);
			position = DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)val, position, 1);
			uIPosition = DesignerSurfaceProperties.TranslateToUIPosition(val, position);
		}
		PasteCore(uIPosition);
		_nextPastePosition = uIPosition.GetAsModelPosition((FrameworkElement)(object)val);
		Size snapToGridSize = DesignerSurfaceProperties.GetSnapToGridSize((DependencyObject)(object)val);
		if (snapToGridSize.Width < 4.0)
		{
			snapToGridSize.Width = 4.0;
		}
		if (snapToGridSize.Height < 4.0)
		{
			snapToGridSize.Height = 4.0;
		}
		ref Point nextPastePosition = ref _nextPastePosition;
		nextPastePosition.X += snapToGridSize.Width * 2.0;
		ref Point nextPastePosition2 = ref _nextPastePosition;
		nextPastePosition2.Y += snapToGridSize.Height * 2.0;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanPaste(object sender, CanExecuteRoutedEventArgs e)
	{
		if (Designer.IsTrackingUser)
		{
			e.CanExecute = false;
		}
		else if (PlatformClipboard.ContainsText())
		{
			e.CanExecute = true;
		}
		else
		{
			e.CanExecute = false;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanCopy(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanCopy() && !Designer.IsTrackingUser;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void CanCut(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = CanCut() && !Designer.IsTrackingUser;
	}

	protected virtual void OnDragLeave(NationalInstruments.Core.Platform.Restricted.DragEventArgs e, UIPosition position)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (Designer != null)
		{
			bool flag = false;
			object originalSource = ((RoutedEventArgs)e).OriginalSource;
			DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
			if (val != null && ((DependencyObject)(object)this).IsAncestorOf(val))
			{
				flag = true;
			}
			if (flag && ElementInHitTestList((DependencyObject)(object)this, position, (UIElement)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this)))
			{
				_leftToolButStillOnIt = true;
				return;
			}
			_leftToolButStillOnIt = false;
			RevertCurrentTransaction();
			FinishDrag(position.GetPosition((UIElement)(object)this));
		}
	}

	protected virtual void OnDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		e.Handled = ProcessDragEnter(e.Data);
	}

	private void SetDragMode(DragMode dragMode)
	{
		_dragMode = dragMode;
		if (_dragMode != DragMode.DragSelect && _dragMode != DragMode.None && _dragMode != DragMode.DragCopyOrCtrlClick)
		{
			ITransactionManager transactionManager = TransactionManager;
			if (transactionManager != null && transactionManager.ActiveTransactionOwner != this)
			{
				_activeAsyncTransaction = transactionManager.BeginAsyncTransaction("Drag Node", this);
				if (InX3VIDocument && _activeAsyncTransaction.GetTag("X3DoUnsnapSnap") == null && (_dragMode == DragMode.DragCopy || _dragMode == DragMode.DragMove))
				{
					_activeAsyncTransaction.AddTag(new BasicTag("X3DoUnsnapSnap"));
				}
			}
		}
		if (SelectionAdorner == null || SelectionAdorner.Frozen)
		{
			return;
		}
		if (_dragMode == DragMode.None)
		{
			if (_dragHideSelectionAdorner != null)
			{
				_dragHideSelectionAdorner.Dispose();
				_dragHideSelectionAdorner = null;
			}
		}
		else if (_dragHideSelectionAdorner == null)
		{
			_dragHideSelectionAdorner = HideSelectionAdorner();
		}
	}

	public IDisposable HideSelectionAdorner()
	{
		if (_selectionAdornerHideCount++ == 0)
		{
			((UIElement)SelectionAdorner).Visibility = (Visibility)1;
		}
		return new HideSelectionAdornerLock(this);
	}

	internal void UnlockShowSelectionAdorner()
	{
		if (--_selectionAdornerHideCount == 0)
		{
			((UIElement)SelectionAdorner).Visibility = (Visibility)0;
		}
	}

	private string SerializeSelectedChildren(SerializationReason reason)
	{
		if (CanCopy() || _dragStartSelection != null)
		{
			IEnumerable<DesignerItem> source = _hardSelectedItems;
			if (!SelectedItems.Any() && _dragStartSelection != null)
			{
				source = _dragStartSelection;
			}
			ElementSelection elementSelection = CreateElementSelection(source.Select((DesignerItem item) => item.ContentPresenter), forCopy: true);
			_dragStartSelection = null;
			using MemoryStream memoryStream = new MemoryStream();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SerializationReason", reason.ToString());
			elementSelection.Copy(memoryStream, dictionary);
			byte[] array = memoryStream.ToArray();
			return Encoding.UTF8.GetString(array, 0, array.Length);
		}
		return string.Empty;
	}

	private void RegisterTransactionStateChanged()
	{
		if (Designer != null && !_registeredTransactionStateChanged)
		{
			_registeredTransactionStateChanged = true;
			_monitoredTransactionManager = Designer.SourceFile.TransactionManager;
			if (_monitoredTransactionManager != null)
			{
				_monitoredTransactionManager.TransactionStarted += HandleTransactionStarted;
				_monitoredTransactionManager.TransactionStateChanged += HandleTransactionStateChanged;
				_monitoredTransactionManager.AtomicActionComplete += HandleAtomicActionComplete;
			}
		}
	}

	private void UnregisterTransactionStateChanged()
	{
		if (_registeredTransactionStateChanged)
		{
			_registeredTransactionStateChanged = false;
			if (_monitoredTransactionManager != null)
			{
				_monitoredTransactionManager.TransactionStarted -= HandleTransactionStarted;
				_monitoredTransactionManager.TransactionStateChanged -= HandleTransactionStateChanged;
				_monitoredTransactionManager.AtomicActionComplete -= HandleAtomicActionComplete;
			}
		}
	}

	private void DragDropComplete(DragDropEffects effects)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Dragging)
		{
			if (_dragMode == DragMode.DragMove)
			{
				MovementHelper.LastMovementFailed = true;
			}
			FinishDrag(_lastDragOver);
		}
		((UIElement)_selectionAdorner).IsHitTestVisible = true;
		_dragStartSelection = null;
		FinishQueuedSelection();
		((DependencyObject)this).Dispatcher.PlatformBeginInvokeBackground(() =>
		{
			AdornerManager.RestoreHiddenAdorners(this);
		});
	}

	private void CreateRubberBandAdorner(bool makeSpace, UIPosition startPos)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this);
		_rubberBandPanelStart = startPos;
		_rubberBandAdorner = new RubberBandAdorner((UIElement)(object)this, _rubberBandPanelStart.GetPosition((UIElement)(object)this), makeSpace);
		((UIElement)_rubberBandAdorner).IsHitTestVisible = false;
		AdornerLayer.GetAdornerLayer((UIElement)(object)this)?.Add(_rubberBandAdorner);
	}

	private void RemoveRubberBandAdorner()
	{
		if (_rubberBandAdorner != null)
		{
			AdornerLayer.GetAdornerLayer((UIElement)(object)this)?.Remove(_rubberBandAdorner);
			_rubberBandAdorner = null;
		}
	}

	protected void FinishDrag(Point mousePosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		FinishDrag(mousePosition, canceling: false);
	}

	private object GetSelectionTransactionInfo()
	{
		TransactionSelectionInfo transactionSelectionInfo = new TransactionSelectionInfo();
		if (SelectedItems != null)
		{
			foreach (IDesignerItem selectedItem in SelectedItems)
			{
				transactionSelectionInfo.SelectedModelElements.Add(selectedItem.Model);
			}
		}
		if (SelectedItems != null && SelectedItems.Any())
		{
			transactionSelectionInfo.ElementSelection = CreateElementSelection(_hardSelectedItems.Select((DesignerItem item) => item.ContentPresenter), forCopy: false);
		}
		return transactionSelectionInfo;
	}

	protected void RevertCurrentTransaction()
	{
		CompleteTransaction(cancel: true);
	}

	private static bool ElementInHitTestList(DependencyObject reference, UIPosition position, UIElement testHit)
	{
		UIElement val = (UIElement)(object)DesignerNodeHelpers.GetFrameworkElementNearPosition((UIElement)(object)((reference is FrameworkElement) ? reference : null), position, null, GetClickSelectionThreshold((DependencyObject)(object)testHit));
		while (val != null && val != testHit)
		{
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val);
			val = (UIElement)(object)((parent is UIElement) ? parent : null);
		}
		return val == testHit;
	}

	private void MakeMouseOverObjectAnchorOfSelection()
	{
		if (_lastClickPosition == null)
		{
			return;
		}
		FrameworkElement frameworkElementNearPosition = DesignerNodeHelpers.GetFrameworkElementNearPosition((UIElement)(object)this, _lastClickPosition, null, GetClickSelectionThreshold((DependencyObject)(object)this));
		if (frameworkElementNearPosition != null)
		{
			FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)frameworkElementNearPosition);
			DesignerItem designerItem = _hardSelectedItems.Find(selectableElement);
			if (designerItem != null)
			{
				_hardSelectedItems.Remove(designerItem);
				_hardSelectedItems.Insert(0, designerItem);
			}
		}
	}

	private void DeselectAll(bool notify)
	{
		if (AdornerManager != null)
		{
			AdornerManager.RemoveAllAdorners(this, null);
		}
		if (_selectionAdorner != null)
		{
			_selectionAdorner.ClearSelection();
		}
		_hoverSelect = null;
		ClearSelectedItems();
		if (notify)
		{
			NotifySelectionChanged((FrameworkElement)(object)this);
		}
	}

	private void MoveSelected(double deltaX, double deltaY, bool round)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		int tickCount = Environment.TickCount;
		if (!SelectedItems.Any())
		{
			return;
		}
		using (IActiveTransaction activeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginTransaction("Move", TransactionPurpose.User))
		{
			foreach (FrameworkElement item in from item in _hardSelectedItems
				select item.ContentPresenter into item
				where !(item is ISelectableSubItems)
				select item)
			{
				Rect rect = DesignerNodeHelpers.GetElementRect((UIElement)(object)item);
				rect = rect.Offseted(deltaX, deltaY);
				if (round)
				{
					rect.X = Math.Floor(rect.X);
					rect.Y = Math.Floor(rect.Y);
				}
				DesignerNodeHelpers.SetElementPosition(item, new Point(rect.X, rect.Y));
			}
			IEnumerable<FrameworkElement> enumerable = from item in _hardSelectedItems
				select item.ContentPresenter into item
				where item is ISelectableSubItems
				select item;
			foreach (FrameworkElement item2 in enumerable)
			{
				((ISelectableSubItems)item2).MoveDelta(deltaX, deltaY, round);
			}
			activeTransaction.Commit();
		}
		int tickCount2 = Environment.TickCount;
		_ = tickCount2 - tickCount;
		_ = 20;
	}

	protected void ToggleSelection(FrameworkElement selectableElement, bool notify)
	{
		if (IsItemSelected((DependencyObject)(object)selectableElement))
		{
			DeselectItem(selectableElement, checkSelected: true, notify);
		}
		else
		{
			HardSelectItem(selectableElement, notify, force: false, queueSelection: false);
		}
	}

	private bool SelectXamlElementChildrenInRect(XamlElement element, Rect selectionRect)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this);
		foreach (XamlElement item in element.Children.OfType<XamlElement>())
		{
			bool selfSelected = false;
			flag |= SelfSelectChildItem(item, selectionRect, out selfSelected);
			if (selfSelected)
			{
				continue;
			}
			FrameworkElement val = Designer.TryGetVisualForModel(item);
			if (val != null && UIHelpers.IsRooted((DependencyObject)(object)val))
			{
				bool flag2 = false;
				bool flag3 = false;
				FrameworkElement element2 = val;
				if (val is IGetSizableFrameworkElement)
				{
					element2 = ((IGetSizableFrameworkElement)val).SizableFrameworkElement;
				}
				Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(element2, rootElement);
				IViewElement nonInheritedViewElement = DesignerNodeHelpers.GetNonInheritedViewElement((DependencyObject)(object)val);
				Point position = ((UIElement)(object)rootElement).TranslatePoint(selectionRect.TopLeft(), (UIElement)(object)val);
				Point position2 = ((UIElement)(object)rootElement).TranslatePoint(selectionRect.BottomRight(), (UIElement)(object)val);
				if (DesignerNodeHelpers.HitTestVisual((UIElement)(object)val, new UIPosition((UIElement)(object)val, position), new UIPosition((UIElement)(object)val, position2), null))
				{
					flag2 = true;
				}
				if (!selectionRect.Contains(visualBoundingRect) && item.Children.Any())
				{
					flag3 = SelectXamlElementChildrenInRect(item, selectionRect);
				}
				if (flag3)
				{
					flag = true;
				}
				if (!flag3 && flag2 && nonInheritedViewElement != null && nonInheritedViewElement.Selectable)
				{
					ToggleSelection(DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)val), notify: false);
					flag = true;
				}
			}
		}
		return flag;
	}

	private bool SelectModelChildrenInRect(Element element, Rect selectionRect)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this);
		List<DesignerItem> list = new List<DesignerItem>();
		foreach (Element child in element.Children)
		{
			bool selfSelected = false;
			flag |= SelfSelectChildItem(child, selectionRect, out selfSelected);
			if (selfSelected)
			{
				continue;
			}
			FrameworkElement val = Designer.TryGetVisualForModel(child);
			FrameworkElement val2 = val;
			if (val is IGetSizableFrameworkElement)
			{
				val2 = ((IGetSizableFrameworkElement)val).SizableFrameworkElement;
			}
			if (val2 == null)
			{
				continue;
			}
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(val2, rootElement);
			if (child is Structure)
			{
				if (selectionRect.Contains(visualBoundingRect))
				{
					list.Add(new DesignerItem(val));
				}
				else
				{
					flag |= SelectModelChildrenInRect(child, selectionRect);
				}
			}
			else if (child is Diagram)
			{
				flag |= SelectModelChildrenInRect(child, selectionRect);
			}
			else if (selectionRect.IntersectsWith(visualBoundingRect))
			{
				list.Add(new DesignerItem(val));
			}
		}
		IEnumerable<DesignerItem> source = list.Select((DesignerItem t) => (!t.IsISelectableSlave()) ? t : t.GetISelectableMaster());
		IEnumerable<FrameworkElement> source2 = source.Select((DesignerItem t) => t.View);
		IEnumerable<FrameworkElement> enumerable = source2.Distinct();
		if (enumerable.Any())
		{
			flag = true;
			foreach (FrameworkElement item in enumerable)
			{
				ToggleSelection(item, notify: false);
			}
		}
		return flag;
	}

	private bool SelfSelectChildItem(Element element, Rect selectionRect, out bool selfSelected)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = Designer.TryGetVisualForModel(element);
		if (val == null)
		{
			selfSelected = false;
			return false;
		}
		ISelectableSubItems selectableSubItems = element as ISelectableSubItems;
		if (selectableSubItems == null)
		{
			selectableSubItems = val as ISelectableSubItems;
		}
		if (selectableSubItems != null)
		{
			Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)val);
			Rect rect = ((UIElement)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)this)).TransformToVisual((UIElement)(object)parentPanel).TransformBounds(selectionRect);
			Point val2 = DesignerSurfaceProperties.TranslateToModelPosition(parentPanel, rect.TopLeft());
			Point val3 = DesignerSurfaceProperties.TranslateToModelPosition(parentPanel, rect.BottomRight());
			Rect testRect = new Rect(val2, val3);
			bool flag = selectableSubItems.RubberBandSelect(testRect);
			if (flag)
			{
				HardSelectItem(val, notify: false, force: false, queueSelection: false);
			}
			selfSelected = true;
			return flag;
		}
		selfSelected = false;
		return false;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected virtual bool HardSelectItem(FrameworkElement source, bool notify, bool force, bool queueSelection)
	{
		if (!force && Designer.IsTrackingUser)
		{
			return false;
		}
		FrameworkElement val = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)source);
		if (val == null)
		{
			return false;
		}
		FrameworkElement selectionTarget = DesignerNodeProperties.GetSelectionTarget((DependencyObject)(object)val);
		if (selectionTarget != null)
		{
			val = selectionTarget;
		}
		if (val.IsISelectableChild())
		{
			val = val.GetISelectableParentVisual();
		}
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)val) == null)
		{
			return false;
		}
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
		IEnumerable<Element> ancestors = modelForVisual.GetAncestors();
		if (_hardSelectedItems.Models.Intersect(ancestors).Any())
		{
			return false;
		}
		if (_hardSelectedItems.Models.FirstOrDefault() != null && _hardSelectedItems.Models.First().Parent != modelForVisual.Parent)
		{
			return false;
		}
		bool flag = val == _hoverSelect;
		if (val != _hoverSelect)
		{
			DeselectItem(_hoverSelect, checkSelected: false, notify: false);
		}
		_hoverSelect = null;
		bool flag2 = false;
		if (!IsItemSelected((DependencyObject)(object)val))
		{
			KeyboardHelpers.Focus((FrameworkElement)(object)Designer.EditPanel);
			IEnumerable<Element> descendantsBreadthFirst = modelForVisual.GetDescendantsBreadthFirst(null);
			Element[] items = _hardSelectedItems.Models.Intersect(descendantsBreadthFirst).ToArray();
			items.ForEach((Element item) =>
			{
				DesignerItem designerItem = _hardSelectedItems.Find(item);
				if (designerItem != null)
				{
					DeselectItem(designerItem.ContentPresenter, checkSelected: true, notify: false);
				}
			});
			_hardSelectedItems.Add(new DesignerItem(modelForVisual, val));
			flag2 = true;
		}
		if (!flag2)
		{
			queueSelection = false;
		}
		DesignerNodeHelpers.GetNonInheritedInterface<ISelectableItem>((DependencyObject)(object)val)?.Select(hardSelect: true, source, null);
		AddAdorners(val, source, soft: false, flag2 && !flag, queueSelection);
		if (!queueSelection)
		{
			if (flag2 && Enumerable.Count(_hardSelectedItems) == 1)
			{
				AddPushAdorners(val);
			}
			else if (Enumerable.Count(_hardSelectedItems) != 1)
			{
				ClearPushAdorners();
			}
			if (!flag2)
			{
				AdornerManager.ReselectAdorners(val);
			}
		}
		if (notify && flag2 && !queueSelection)
		{
			NotifySelectionChanged(val);
		}
		if (queueSelection)
		{
			_queuedSelection.Add(val);
		}
		return flag2;
	}

	private bool HardSelectItems(IEnumerable<FrameworkElement> visuals, bool notify, ElementSelection elementSelection)
	{
		HashSet<DesignerItem> hashSet = new HashSet<DesignerItem>();
		HashSet<Element> hashSet2 = new HashSet<Element>();
		hashSet2.AddRange(SelectedElements);
		foreach (FrameworkElement visual in visuals)
		{
			FrameworkElement val = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)visual);
			if (val != null)
			{
				FrameworkElement selectionTarget = DesignerNodeProperties.GetSelectionTarget((DependencyObject)(object)val);
				if (selectionTarget != null)
				{
					val = selectionTarget;
				}
				Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
				if (modelForVisual != null && hashSet2.Add(modelForVisual))
				{
					hashSet.Add(new DesignerItem(modelForVisual, val));
				}
			}
		}
		HashSet<Element> hashSet3 = new HashSet<Element>();
		foreach (DesignerItem item in hashSet.ToList())
		{
			foreach (Element ancestor in item.Model.GetAncestors())
			{
				if (hashSet2.Contains(ancestor))
				{
					hashSet.Remove(item);
					break;
				}
				if (!hashSet3.Add(ancestor))
				{
					break;
				}
			}
		}
		if (!hashSet.Any())
		{
			return false;
		}
		if (Enumerable.Count(hashSet) == 1)
		{
			return HardSelectItem(hashSet.First().ContentPresenter, notify: false, force: true, queueSelection: false);
		}
		KeyboardHelpers.Focus((FrameworkElement)(object)Designer.EditPanel);
		ClearPushAdorners();
		if (_hoverSelect != null)
		{
			DeselectItem(_hoverSelect, checkSelected: true, notify: false);
			_hoverSelect = null;
		}
		foreach (DesignerItem item2 in hashSet)
		{
			if (_hardSelectedItems.Find(item2.Model) == null)
			{
				_hardSelectedItems.Add(item2);
			}
			item2.QueryService<ISelectableItem>()?.Select(hardSelect: true, item2.ContentPresenter, elementSelection);
			_selectionAdorner.AddToSelection(item2.ContentPresenter, soft: false);
		}
		AdornerManager.RemoveAllAdornersExceptType<IShowsSelectionAdorner>(this);
		if (notify)
		{
			NotifySelectionChanged((FrameworkElement)(object)this);
		}
		return true;
	}

	private void NotifySelectionChanged(FrameworkElement source)
	{
		NotifySelectionChanged(source, force: false);
	}

	private void NotifySelectionChanged(FrameworkElement source, bool force)
	{
		if (force || _monitoredTransactionManager == null || (!_monitoredTransactionManager.IsTransacting && !_monitoredTransactionManager.InAtomicActionOrNotification))
		{
			((UIElement)(object)source).RaiseEvent(new RoutedEventArgs(DocumentEditControl.SelectionChangedEvent, (DependencyObject)(object)this));
		}
		else
		{
			_pendingNotifySelectionChanged = true;
		}
	}

	private void FinishQueuedSelection()
	{
		if (!_queuedSelection.Any())
		{
			return;
		}
		if (_queuedSelection.Count == 1)
		{
			FrameworkElement val = _queuedSelection.First();
			if (Enumerable.Count(_hardSelectedItems) == 1)
			{
				AddPushAdorners(val);
			}
			else
			{
				ClearPushAdorners();
			}
			NotifySelectionChanged(val);
			AddSelectAdorners(val, newSelection: true, softSelect: false);
		}
		_queuedSelection.Clear();
	}

	private void ClearPushAdorners()
	{
		foreach (Adorner pushAdorner in _pushAdorners)
		{
			AdornerManager.RemoveAdorner(this, pushAdorner);
		}
		_pushAdorners.Clear();
	}

	private void AddPushAdorners(FrameworkElement selectableElementSource)
	{
		ClearPushAdorners();
		FrameworkElement val = DesignerNodeHelpers.ModeledVisualFromElement(selectableElementSource);
		bool showControlAdorners = DesignerSurfaceProperties.GetShowControlAdorners((DependencyObject)(object)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel));
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
		FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)val);
		foreach (Lazy<IPushAdornerFactory, IPushAdornerFactoryInfo> pushAdornerFactory in PushAdornerFactories)
		{
			if (!pushAdornerFactory.Metadata.AdornedType.IsInstanceOfType(val) || !pushAdornerFactory.Metadata.ModelType.IsInstanceOfType(modelForVisual) || !pushAdornerFactory.Metadata.CanvasType.IsInstanceOfType(rootElement))
			{
				continue;
			}
			IPushAdornerFactory value = pushAdornerFactory.Value;
			Adorner adorner = value.CreateInstance((UIElement)(object)val);
			if (adorner != null && (!(adorner is ControlAdorner) || showControlAdorners))
			{
				if (adorner is IDesignerToolAdorner designerToolAdorner)
				{
					designerToolAdorner.Initialize(this);
				}
				AdornerManager.AddActiveAdorner(this, val, adorner);
				_pushAdorners.Add(adorner);
			}
		}
	}

	private void AddAdorners(FrameworkElement selectableElement, FrameworkElement mouseOver, bool soft, bool newSelection, bool queueSelection)
	{
		_selectionAdorner.AddToSelection(selectableElement, soft);
		if (MultipleItemsSelected() && !soft)
		{
			AdornerManager.RemoveAllAdornersExceptType<IShowsSelectionAdorner>(this);
			return;
		}
		FrameworkElement resizableElement = DesignerNodeHelpers.GetResizableElement(mouseOver, selectableElement);
		if ((soft || Enumerable.Count(_hardSelectedItems) == 1) && resizableElement != null && !(resizableElement is ISelectableItem))
		{
			ResizeAdorner resizeAdorner = (from a in AdornerManager.GetAdorners(this)
				where (object)a.AdornedElement == resizableElement
				select a).OfType<ResizeAdorner>().FirstOrDefault();
			if (resizeAdorner == null)
			{
				resizeAdorner = new ResizeAdorner((UIElement)(object)resizableElement, soft);
				AdornerManager.AddActiveAdorner(this, resizableElement, resizeAdorner);
			}
		}
		if (!queueSelection)
		{
			AddSelectAdorners(selectableElement, newSelection, soft);
		}
		if (!soft)
		{
			AdornerManager.UpdateToHardSelect(selectableElement);
			AdornerManager.UpdateToHardSelect(resizableElement);
		}
	}

	private void SoftSelectItem(FrameworkElement selectableElement, FrameworkElement source)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (!Designer.IsTrackingUser)
		{
			if (selectableElement != _hoverSelect && !_hardSelectedItems.Any((DesignerItem item) => item.ContentPresenter == selectableElement))
			{
				DesignerNodeHelpers.GetNonInheritedInterface<ISelectableItem>((DependencyObject)(object)selectableElement)?.Select(hardSelect: false, source, null);
				DeselectItem(_hoverSelect, checkSelected: false, notify: false);
				_hoverSelect = selectableElement;
				_hoverSelectRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)selectableElement, (FrameworkElement)(object)this);
				_hoverSelectRect = _hoverSelectRect.Inflated(30.0, 30.0);
			}
			AddAdorners(selectableElement, source, soft: true, newSelection: true, queueSelection: false);
		}
	}

	private void AddSelectAdorners(FrameworkElement child, bool newSelection, bool softSelect)
	{
		ISelectableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<ISelectableItem>((DependencyObject)(object)child);
		if (nonInheritedInterface == null)
		{
			return;
		}
		Collection<Adorner> collection = null;
		if (newSelection)
		{
			collection = nonInheritedInterface.GetSoftSelectAdorners();
			if (collection != null)
			{
				foreach (Adorner item in collection)
				{
					if (!(item is ControlAdorner) || DesignerSurfaceProperties.GetShowControlAdorners((DependencyObject)(object)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel)))
					{
						AdornerManager.AddActiveAdorner(this, child, item);
					}
				}
			}
		}
		Collection<Adorner> collection2 = null;
		if (!softSelect && _hardSelectedItems.Count == 1)
		{
			collection2 = nonInheritedInterface.GetHardSelectAdorners();
			if (collection != null)
			{
				foreach (ISoftSelectionAdorder item2 in collection.OfType<ISoftSelectionAdorder>())
				{
					item2.UpdateToHardSelection();
				}
			}
		}
		if (collection2 == null)
		{
			return;
		}
		foreach (Adorner item3 in collection2)
		{
			if (!(item3 is ControlAdorner) || DesignerSurfaceProperties.GetShowControlAdorners((DependencyObject)(object)DesignerNodeHelpers.GetRootElement((DependencyObject)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).EditPanel)))
			{
				AdornerManager.AddActiveAdorner(this, child, item3);
			}
		}
	}

	protected virtual bool DeselectItem(FrameworkElement child, bool checkSelected, bool notify)
	{
		if (child == null)
		{
			return false;
		}
		bool flag = IsItemSelected((DependencyObject)(object)child);
		if (checkSelected && !flag)
		{
			return false;
		}
		RemoveSelectedItem(child);
		AdornerManager.RemoveItemAdorners(this, child);
		_selectionAdorner.RemoveFromSelection(child);
		if (notify && flag)
		{
			NotifySelectionChanged(child);
		}
		return flag;
	}

	protected virtual bool MultipleItemsSelected()
	{
		return HardSeletedItemsThatAreNotISelectableSlaves.Skip(1).Any();
	}

	private void RemoveSelectedItem(FrameworkElement item)
	{
		DesignerItem designerItem = _hardSelectedItems.Find(item);
		if (designerItem != null)
		{
			if (!((UIElement)item).IsHitTestVisible)
			{
				((UIElement)item).IsHitTestVisible = true;
			}
			_hardSelectedItems.Remove(designerItem);
		}
		DesignerNodeHelpers.GetNonInheritedInterface<ISelectableItem>((DependencyObject)(object)item)?.Deselect();
	}

	private void ClearSelectedItems()
	{
		ClearSelectedItems(null);
	}

	private void ClearSelectedItems(FrameworkElement exceptChild)
	{
		FrameworkElement[] array = _hardSelectedItems.Select((DesignerItem item) => item.ContentPresenter).ToArray();
		FrameworkElement[] array2 = array;
		foreach (FrameworkElement val in array2)
		{
			if (!SkipVisualGivenExceptChild(val, exceptChild))
			{
				RemoveSelectedItem(val);
			}
		}
	}

	private void RemoveSelectableChildren(FrameworkElement element)
	{
		bool flag = false;
		foreach (FrameworkElement item in _hardSelectedItems.Select((DesignerItem item) => item.ContentPresenter).ToList())
		{
			if (item == element || ((DependencyObject)(object)element).IsAncestorOf((DependencyObject)(object)item))
			{
				flag |= DeselectItem(item, checkSelected: false, notify: false);
			}
		}
		if (_hoverSelect != null && (_hoverSelect == element || ((DependencyObject)(object)element).IsAncestorOf((DependencyObject)(object)_hoverSelect)))
		{
			DeselectItem(_hoverSelect, checkSelected: false, notify: false);
			_hoverSelect = null;
		}
		if (flag)
		{
			NotifySelectionChanged((FrameworkElement)(object)this);
		}
	}

	private bool InsideDragOperation()
	{
		if (_dragMode == DragMode.DragMove || _dragMode == DragMode.DragCopy)
		{
			return true;
		}
		return false;
	}

	private void BeginDragCopy(UIPosition position)
	{
		if (((object)this).Equals((object?)Mouse.Captured))
		{
			((UIElement)this).ReleaseMouseCapture();
		}
		PlacementTool placementTool = PlacementTool.GetPlacementTool((FrameworkElement)(object)this);
		if (placementTool != null && placementTool.PlacementState == PlacementToolState.None)
		{
			string text = SerializeSelectedChildren(SerializationReason.CtrlDrag);
			if (text.Length > 0)
			{
				placementTool.IsCopyPaste = true;
				placementTool.Dragging = true;
				placementTool.BeginPlacement(new string[1] { text }, position, null);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "We are handling user input, and multiple exception types could result.")]
	private void PasteCore(UIPosition pastePoint)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ICompositionHost host = ((DependencyObject)(object)this).GetHost();
		bool flag = false;
		string text = PlatformClipboard.GetText();
		if (!string.IsNullOrEmpty(text) && host != null)
		{
			try
			{
				MergeScript mergeScript = MergeScript.FromString(text, host);
				PlacementTool placementTool = PlacementTool.GetPlacementTool((FrameworkElement)(object)this);
				placementTool.PasteMergeScript(mergeScript, pastePoint);
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			NIMessageBox.Show("The clipboard contents are unsupported.", "Error", (MessageBoxButton)0, justLogTheMessage: true);
		}
	}

	private bool CanCut()
	{
		if (SelectedItems.Any())
		{
			return true;
		}
		return false;
	}

	private bool CanCopy()
	{
		bool result = false;
		if (SelectedItems.Any())
		{
			result = false;
			foreach (DesignerItem hardSelectedItem in _hardSelectedItems)
			{
				if (DesignerNodeHelpers.GetCanCopy((DependencyObject)(object)hardSelectedItem.ContentPresenter))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public void CopySelectedItemsToClipboard(SerializationReason reason)
	{
		if (CanCopy())
		{
			PlatformClipboard.SetText(SerializeSelectedChildren(reason));
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		((DependencyObject)designer).SetValue(SelectionToolProperty, (object)this);
		_isAggregate = isAggregate;
		if (!_isAggregate)
		{
			((FrameworkElement)(object)this).SetForceCursor(force: true);
		}
		designer.AddInputBindings(this, ((UIElement)(object)this).GetInputBindings());
		Designer = designer;
		RegisterTransactionStateChanged();
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		if (GetSelectionTool((DependencyObject)(object)designer) == this)
		{
			((DependencyObject)designer).SetValue(SelectionToolProperty, (object)null);
		}
		bool flag = false;
		if (replacementTool != null)
		{
			flag = replacementTool.IsModalTool;
		}
		if (!designerDeactivate && !flag)
		{
			DeselectAll();
			AdornerLayer.GetAdornerLayer((UIElement)(object)this)?.Remove(_selectionAdorner);
		}
		designer.RemoveInputBindings(((UIElement)(object)this).GetInputBindings());
		UnregisterTransactionStateChanged();
	}

	public void CancelPendingOperations()
	{
	}

	public void CompleteTransaction(bool cancel)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager != null && transactionManager.ActiveTransactionOwner == this)
		{
			if (cancel)
			{
				_leftMouseDown = false;
				FinishDrag(default, canceling: true);
			}
			using (Designer.SourceFile.TransactionManager.BeginAtomicAction())
			{
				transactionManager.EndAsyncTransaction(this, cancel);
			}
			_activeAsyncTransaction = null;
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.PassOwnership;
	}

	public object GetData(string dataType)
	{
		return GetData(dataType, convert: false);
	}

	public object GetData(Type dataType)
	{
		if ((object)dataType == typeof(SelectionTool))
		{
			return Designer.UniqueId;
		}
		if ((object)dataType == typeof(DragInformation))
		{
			return new DragInformation(SerializeSelectedChildren(SerializationReason.CtrlDrag), DesignerEditControl.GetDesigner((DependencyObject)(object)this).UniqueId, DragAction.Movement);
		}
		if ((object)dataType == typeof(string))
		{
			DragInformation dragInformation = new DragInformation(SerializeSelectedChildren(SerializationReason.CtrlDrag), DesignerEditControl.GetDesigner((DependencyObject)(object)this).UniqueId, DragAction.Movement);
			return dragInformation.GenerateSerializedElements();
		}
		return null;
	}

	public object GetData(string dataType, bool convert)
	{
		switch (dataType)
		{
		case "DesignerID":
			return Designer.UniqueId;
		case "PersistentObject":
			return new DragInformation(SerializeSelectedChildren(SerializationReason.CtrlDrag), DesignerEditControl.GetDesigner((DependencyObject)(object)this).UniqueId, DragAction.Movement);
		case "Text":
		{
			DragInformation dragInformation = new DragInformation(SerializeSelectedChildren(SerializationReason.CtrlDrag), DesignerEditControl.GetDesigner((DependencyObject)(object)this).UniqueId, DragAction.Movement);
			return dragInformation.GenerateSerializedElements();
		}
		default:
			return null;
		}
	}

	public bool GetDataPresent(string dataType)
	{
		return GetDataPresent(dataType, convert: false);
	}

	public bool GetDataPresent(Type dataType)
	{
		if ((object)dataType == typeof(string))
		{
			return true;
		}
		if ((object)dataType == typeof(DragInformation))
		{
			return true;
		}
		if ((object)dataType == typeof(SelectionTool))
		{
			return true;
		}
		return false;
	}

	public bool GetDataPresent(string dataType, bool convert)
	{
		return dataType switch
		{
			"DesignerID" => true, 
			"PersistentObject" => true, 
			"Text" => true, 
			_ => false, 
		};
	}

	public string[] GetFormats()
	{
		return new string[3] { "PersistentObject", "Text", "DesignerID" };
	}

	public string[] GetFormats(bool autoConvert)
	{
		return new string[3] { "PersistentObject", "Text", "DesignerID" };
	}

	public void SetData(object data)
	{
	}

	public void SetData(string dataType, object data)
	{
	}

	public void SetData(Type dataType, object data)
	{
	}

	public void SetData(string dataType, object data, bool convert)
	{
	}

}
