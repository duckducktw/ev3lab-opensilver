using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public partial class PlacementTool : UserControl, IDesignerTool, IPlacementHelperMasterTool
{
	private IPlacementTool _activeHelperTool;

	private bool _continuePlacement;

	private DesignerEditControl _designerEditControl;

	private bool _dragging;

	private bool _initiallyPlaced;

	private UIPosition _lastMovePosition;

	private PlacementToolState _placementToolState;

	private bool _placingInstancedElements;

	private bool _registeredMouseButton;

	public static readonly DependencyProperty PlacementToolProperty = DependencyProperty.RegisterAttached("PlacementTool", typeof(PlacementTool), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	private IDisposable _commandManagerDisable;



	public IEnumerable<Element> CurrentElements => PlacementHelper.Elements;

	public IEnumerable<FrameworkElement> CurrentVisualElements => PlacementHelper.CurrentVisualElements;

	public bool IsCopyPaste { get; set; }

	public bool MaintainPlacing
	{
		get
		{
			return _continuePlacement;
		}
		set
		{
			_continuePlacement = value;
		}
	}

	public bool ManualPlacement { get; set; }

	internal DesignerEditControl DesignerEditControl
	{
		get
		{
			if (_designerEditControl != null)
			{
				return _designerEditControl;
			}
			return DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		}
		private set
		{
			_designerEditControl = value;
		}
	}

	internal bool Dragging
	{
		get
		{
			return _dragging;
		}
		set
		{
			_dragging = value;
		}
	}

	internal PlacementToolState PlacementState
	{
		get
		{
			return _placementToolState;
		}
		set
		{
			_placementToolState = value;
		}
	}

	internal FrameworkElement RootPanel => (FrameworkElement)(object)DesignerEditControl.EditPanel;

	private bool Placed { get; set; }

	internal PlacementHelper PlacementHelper { get; set; }

	private Control PreviousTool { get; set; }

	private bool InX3VIDocument
	{
		get
		{
			if (DesignerEditControl != null && DesignerEditControl.SourceFile != null && DesignerEditControl.SourceFile.MainDefinition != null)
			{
				return DesignerEditControl.SourceFile.MainDefinition.OverridingModelDefinitionType == "X3VIDocument";
			}
			return false;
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

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler PlacementToolRelease
	{
		add
		{
			((UIElement)(object)this).AddHandler(DocumentEditControl.NewItemAddedEvent, value);
		}
		remove
		{
			((UIElement)(object)this).RemoveHandler(DocumentEditControl.NewItemAddedEvent, value);
		}
	}

	public PlacementTool()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += PlacementTool_Loaded;
		((FrameworkElement)this).Unloaded += PlacementTool_Unloaded;
		PlacementHelper = new PlacementHelper(this);
		DragDrop.AddPreviewDropHandler((DependencyObject)(object)this, HandleDrop);
		DragDrop.AddPreviewDragLeaveHandler((DependencyObject)(object)this, HandlePreviewDragLeave);
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, HandlePreviewMouseLeftButtonDown);
		DesigntimeCanvas.AddMouseLeave((DependencyObject)(object)this, HandleMouseLeave);
		DesigntimeCanvas.AddPreviewMouseLeftButtonUp((DependencyObject)(object)this, HandlePreviewMouseLeftButtonUp);
		DesigntimeCanvas.AddMouseEnter((DependencyObject)(object)this, HandleMouseEnter);
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)this, HandlePreviewMouseMove);
		DragDrop.AddDragEnterHandler((DependencyObject)(object)this, HandleDragEnter);
		DragDrop.AddPreviewDragOverHandler((DependencyObject)(object)this, HandlePreviewDragOver);
	}

	public PlacementToolState BeginManualPlacement(IEnumerable<string> elements, UIPosition uiPosition, Action customMovementAction)
	{
		ManualPlacement = true;
		DesignerPalette.SetSelectedPaletteElements(elements);
		return BeginPlacement(elements, uiPosition, customMovementAction);
	}

	public PlacementToolState BeginPlacement(Element element, UIPosition uiPosition)
	{
		return BeginPlacement(element, uiPosition, null);
	}

	public PlacementToolState BeginPlacement(Element element, UIPosition uiPosition, Action customMovementAction)
	{
		_placingInstancedElements = true;
		return BeginPlacement(new Element[1] { element }, uiPosition, customMovementAction);
	}

	public void CancelPlacement()
	{
		if (PlacementState == PlacementToolState.ControlCeded)
		{
			_activeHelperTool.Cancel();
		}
		if (PlacementState != PlacementToolState.None)
		{
			PlacementHelper.CancelPlacement();
			Dragging = false;
			IsCopyPaste = false;
			ManualPlacement = false;
			Placed = false;
			ResetState();
			FirePlacementToolRelease(PlacementStatus.Cancelled, new Collection<UIElement>());
			PlacementState = PlacementToolState.None;
		}
	}

	public void EndPlacement(UIPosition uiPosition)
	{
		ManualPlacement = false;
		PlacementHelper.EndPlacement(uiPosition);
		Placed = true;
		ResetState();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can't use the base type because Silverlight requires the child type")]
	public static PlacementTool GetPlacementTool(FrameworkElement source)
	{
		if (source != null)
		{
			return ((DependencyObject)(object)source).GetInheritedValue(PlacementToolProperty) as PlacementTool;
		}
		return null;
	}

	public void PasteMergeScript(MergeScript mergeScript, UIPosition position)
	{
		IsCopyPaste = true;
		PlacementHelper.PasteMergeScript(mergeScript, position);
		IsCopyPaste = false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DisableCommandManager()
	{
		if (_commandManagerDisable == null)
		{
			_commandManagerDisable = NiCommandCompat.BeginIgnoreInvalidateRequery();
		}
	}

	private void EnableCommandManager()
	{
		if (_commandManagerDisable != null)
		{
			_commandManagerDisable.Dispose();
			_commandManagerDisable = null;
		}
	}

	internal PlacementToolState BeginPlacement(IEnumerable<string> elements, UIPosition uiPosition, Action customMovementAction)
	{
		return BeginPlacement(PlacementHelper.CreateNodesFromItemStrings(elements), uiPosition, customMovementAction);
	}

	internal PlacementToolState BeginPlacement(IEnumerable<Element> elements, UIPosition uiPosition, Action customMovementAction)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		IActiveTransaction activeTransaction = PlacementHelper.TransactionManager.BeginAsyncTransaction("Placement Transaction", PlacementHelper);
		if (InX3VIDocument && activeTransaction.GetTag("X3DoUnsnapSnap") == null)
		{
			activeTransaction.AddTag(new BasicTag("X3DoUnsnapSnap"));
		}
		if (uiPosition == null)
		{
			uiPosition = new UIPosition((UIElement)(object)designer.EditPanel, new Point(0.0, 0.0));
		}
		PlacementHelper.ClearVariables();
		((Control)DesignerEditControl.GetDesigner((DependencyObject)(object)this)).Focus();
		PlacementHelper.CustomMovementAction = customMovementAction;
		if (PlacementHelper.AddParsedElementsToDiagram(elements, uiPosition))
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)this)?.DeselectAll();
			IPlacementHelperTool placementHelperTool = PlacementHelper.FindHelperTool(PlacementHelper.Elements);
			if (!IsCopyPaste && placementHelperTool != null)
			{
				CedeControlToCustomPlacementTool(placementHelperTool, DesignerNodeHelpers.GetModelForVisual((DependencyObject)((placementHelperTool is FrameworkElement) ? placementHelperTool : null)));
			}
			else
			{
				PlacementHelper.BeginPlacement(uiPosition);
				if (PlacementHelper.Elements.Any() && PlacementState == PlacementToolState.None)
				{
					PlacementState = PlacementToolState.Placing;
				}
				DisableCommandManager();
				_initiallyPlaced = true;
				switch (PlacementHelper.DetermineInitialResizeCursorDirection())
				{
				case ResizeDirection.Vertical:
					((FrameworkElement)this).Cursor = Cursors.SizeNS;
					((FrameworkElement)(object)this).SetForceCursor(force: true);
					break;
				case ResizeDirection.All:
					((FrameworkElement)this).Cursor = Cursors.SizeNWSE;
					((FrameworkElement)(object)this).SetForceCursor(force: true);
					break;
				default:
					((FrameworkElement)this).Cursor = Cursors.Arrow;
					((FrameworkElement)(object)this).SetForceCursor(force: false);
					break;
				}
			}
		}
		else if (PlacementHelper.TransactionManager.ActiveTransactionOwner == PlacementHelper)
		{
			PlacementHelper.TransactionManager.EndAsyncTransaction(PlacementHelper, cancel: true);
		}
		return _placementToolState;
	}

	internal void FirePlacementToolRelease(PlacementStatus status, IEnumerable<UIElement> elements)
	{
		EnableCommandManager();
		if (status == PlacementStatus.Placed && MaintainPlacing)
		{
			status = PlacementStatus.PlacedContinue;
		}
		if (!MaintainPlacing)
		{
			DesignerPalette.SetSelectedPaletteElements(new List<string>());
		}
		DesignerEditControl designerEditControl = DesignerEditControl;
		Panel editPanel = designerEditControl.EditPanel;
		IEnumerable<FrameworkElement> newVisuals = elements.Where((UIElement e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)e.Visibility == 0;
		}).OfType<FrameworkElement>();
		ICompletedTransaction transaction = null;
		if (status != PlacementStatus.Cancelled)
		{
			transaction = PlacementHelper.LastCompletedTransaction;
			PlacementHelper.LastCompletedTransaction = null;
		}
		PlacementReleaseEventArgs placementReleaseEventArgs = new PlacementReleaseEventArgs((DependencyObject)(object)editPanel, newVisuals, status, transaction)
		{
			IsPaste = IsCopyPaste
		};
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			((UIElement)(object)editPanel).RaiseEvent(placementReleaseEventArgs);
		}));
		foreach (UIElement element in elements)
		{
			if (element is IPlacementNotify placementNotify)
			{
				placementNotify.Placed(placementReleaseEventArgs);
			}
			if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element) is IPlacementNotify placementNotify2)
			{
				placementNotify2.Placed(placementReleaseEventArgs);
			}
		}
	}

	internal void BeginDragPlacement(UIPosition position, NationalInstruments.Core.Platform.Restricted.IDataObject dataObject)
	{
		if (_initiallyPlaced)
		{
			return;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer == null || (dataObject.GetDataPresent("DesignerID") && dataObject.GetData("DesignerID") is string text && text == designer.UniqueId))
		{
			return;
		}
		Panel val = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)RootPanel, position, null);
		if (val == null)
		{
			return;
		}
		Collection<string> collection = new Collection<string>();
		DragInformation dragInformation = DragInformation.ExtractDragInformation(dataObject);
		if (dragInformation == null)
		{
			return;
		}
		if (dragInformation.DragAction == DragAction.Placement)
		{
			foreach (string xmlElement in dragInformation.XmlElements)
			{
				collection.Add(xmlElement);
			}
		}
		else if (dragInformation.DragAction == DragAction.Movement && !dragInformation.OriginatingDesignerIdentifier.Equals(designer.UniqueId))
		{
			foreach (string xmlElement2 in dragInformation.XmlElements)
			{
				collection.Add(xmlElement2);
			}
		}
		if (Enumerable.Count(collection) > 0)
		{
			Dragging = true;
			BeginPlacement(collection, position, null);
		}
	}

	internal bool ProcessPreviewMouseLeftButtonDown(UIPosition position)
	{
		if (PlacementState != PlacementToolState.None)
		{
			FinishPlacementOrStartSizing(position);
			return true;
		}
		return false;
	}

	internal bool ProcessPreviewMouseLeftButtonUp(UIPosition position)
	{
		bool flag = PlacementState == PlacementToolState.Placing && DragDropSupport.InDragDrop;
		if (PlacementState == PlacementToolState.Sizing || flag)
		{
			if (flag)
			{
				Dragging = true;
			}
			FinishPlacementOrStartSizing(position);
			Dragging = false;
			return true;
		}
		return false;
	}

	internal void UpdateMouseMovePosition()
	{
		if (_lastMovePosition != null)
		{
			if (PlacementState == PlacementToolState.Sizing)
			{
				PlacementHelper.SizePlacementMove(_lastMovePosition);
			}
			else if (!Placed)
			{
				PlacementHelper.MovePlacement(_lastMovePosition);
			}
		}
		_lastMovePosition = null;
	}

	internal void ManualMouseMovePosition(UIPosition pos)
	{
		PlacementHelper.MovePlacement(pos);
	}

	internal bool ProcessDrop(UIPosition position)
	{
		if (PlacementState != PlacementToolState.None)
		{
			FinishPlacementOrStartSizing(position);
			Dragging = false;
			IsCopyPaste = false;
			return true;
		}
		return false;
	}

	internal bool ProcessMouseEnter(UIPosition position)
	{
		if (Dragging)
		{
			Dragging = false;
			ResetState();
			FirePlacementToolRelease(PlacementStatus.Cancelled);
		}
		if (PlacementState != PlacementToolState.Sizing)
		{
			BeginMousePlacement(position);
		}
		if (_initiallyPlaced || Placed || PlacementState == PlacementToolState.ControlCeded)
		{
			return true;
		}
		return false;
	}

	internal void ProcessMouseLeave()
	{
		if (!_placingInstancedElements && PlacementState != PlacementToolState.Sizing)
		{
			ResetState();
		}
	}

	internal void ProcessPreviewDragLeave(DependencyObject source)
	{
		if (_placingInstancedElements)
		{
			return;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (source == null || !((DependencyObject)(object)designer.EditPanel).IsAncestorOf(source))
		{
			ResetState();
			if (Dragging)
			{
				Dragging = false;
				FirePlacementToolRelease(PlacementStatus.Cancelled);
			}
		}
	}

	internal bool ProcessPreviewDragOver(UIPosition position, NationalInstruments.Core.Platform.Restricted.IDataObject data)
	{
		bool result = false;
		BeginDragPlacement(position, data);
		if (_initiallyPlaced)
		{
			if (PlacementState == PlacementToolState.Sizing)
			{
				PlacementHelper.SizePlacementMove(position);
			}
			else if (!Placed)
			{
				PlacementHelper.MovePlacement(position);
			}
			result = true;
		}
		return result;
	}

	private void BeginMousePlacement(UIPosition position)
	{
		if (_initiallyPlaced)
		{
			return;
		}
		Panel val = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)RootPanel, position, null);
		if (val != null)
		{
			IList<string> selectedPaletteElements = DesignerPalette.GetSelectedPaletteElements();
			if (selectedPaletteElements.Any() || PlacementHelper.Elements.Any())
			{
				Dragging = false;
				BeginPlacement(selectedPaletteElements, position, null);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "node", Justification = "TODO")]
	private void CedeControlToCustomPlacementTool(IPlacementHelperTool helperTool, Element node)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)((helperTool is FrameworkElement) ? helperTool : null);
		if (helperTool != null && val != null)
		{
			IDesignerTool designerTool = helperTool.ToolHelperSetup(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val), (UIElement)(object)val, this);
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (designerTool != null && designer != null)
			{
				Placed = true;
				DesignerEditControl = designer;
				PlacementState = PlacementToolState.ControlCeded;
				EnableCommandManager();
				PreviousTool = designer.ActiveTool;
				designer.ActiveTool = (Control)designerTool;
				_activeHelperTool = (IPlacementTool)designerTool;
			}
		}
	}

	private void FinishPlacementOrStartSizing(UIPosition uiPosition)
	{
		IsCopyPaste = false;
		if (PlacementState == PlacementToolState.Sizing)
		{
			PlacementHelper.EndSizePlacement(uiPosition);
			Placed = true;
			ResetState();
		}
		else if (PlacementHelper.ShouldSizePlace() && !Dragging)
		{
			PlacementHelper.MovePlacement(uiPosition);
			ResizeDirection resizeDirection = PlacementHelper.StartSizePlacement(uiPosition);
			if (resizeDirection == ResizeDirection.All)
			{
				((FrameworkElement)this).Cursor = Cursors.SizeNWSE;
			}
			else
			{
				((FrameworkElement)this).Cursor = Cursors.SizeNS;
			}
			PlacementState = PlacementToolState.Sizing;
			((FrameworkElement)(object)this).SetForceCursor(force: true);
		}
		else
		{
			EndPlacement(uiPosition);
		}
	}

	private void FirePlacementToolRelease(PlacementStatus status)
	{
		FirePlacementToolRelease(status, new Collection<UIElement>());
	}

	private void HandleAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (PlacementState == PlacementToolState.Placing)
		{
			PlacementHelper.CancelPlacement();
			CancelPlacement();
		}
	}

	private void HandleDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		BeginDragPlacement(new UIPosition((FrameworkElement)(object)this, e), e.Data);
	}

	private void HandleDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		e.Handled = ProcessDrop(new UIPosition((FrameworkElement)(object)this, e));
	}

	private void HandleMouseEnter(object sender, MouseEventArgs e)
	{
		e.SetHandled(ProcessMouseEnter(new UIPosition((FrameworkElement)(object)this, e)));
	}

	private void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		ProcessMouseLeave();
	}

	private void HandlePreviewDragLeave(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		ProcessPreviewDragLeave((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
	}

	private void HandlePreviewDragOver(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		e.Handled = ProcessPreviewDragOver(new UIPosition((FrameworkElement)(object)this, e), e.Data);
		e.Effects = (e.Handled ? DragDropEffects.All : DragDropEffects.None);
	}

	private void HandlePreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = ProcessPreviewMouseLeftButtonDown(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	private void HandlePreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		e.Handled = ProcessPreviewMouseLeftButtonUp(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	private void HandlePreviewMouseMove(object sender, MouseEventArgs e)
	{
		bool handled = ProcessPreviewMouseMove(new UIPosition((FrameworkElement)(object)this, e));
		e.SetHandled(handled);
	}

	internal bool ProcessPreviewMouseMove(UIPosition movePosition)
	{
		_lastMovePosition = movePosition;
		if (!_initiallyPlaced)
		{
			BeginMousePlacement(_lastMovePosition);
		}
		UpdateMouseMovePosition();
		if (_initiallyPlaced || Placed || PlacementState == PlacementToolState.ControlCeded)
		{
			return true;
		}
		return false;
	}

	private void PlacementTool_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			((DependencyObject)(object)this).GetHost()?.CompositionContainer.SatisfyImportsOnce(PlacementHelper);
		}
		if (!_registeredMouseButton && UIHelpers.RootVisual != null)
		{
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonDown), true);
			_registeredMouseButton = true;
		}
	}

	private void PlacementTool_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if (UIHelpers.RootVisual != null && _registeredMouseButton)
		{
			UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonDown));
			_registeredMouseButton = false;
		}
	}

	private void ResetState()
	{
		EnableCommandManager();
		if (!Placed)
		{
			PlacementHelper.CancelPlacement();
		}
		else
		{
			PlacementHelper.ClearVariables();
		}
		Placed = false;
		PlacementState = PlacementToolState.None;
		_initiallyPlaced = false;
		_placingInstancedElements = false;
		((FrameworkElement)this).Cursor = Cursors.Arrow;
		((FrameworkElement)(object)this).SetForceCursor(force: false);
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		((DependencyObject)designer).SetValue(PlacementToolProperty, (object)this);
		DesignerEditControl = designer;
		if (PlacementState == PlacementToolState.ControlCeded)
		{
			PlacementState = PlacementToolState.None;
			FirePlacementToolRelease(PlacementStatus.Cancelled);
		}
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		if (PlacementState != PlacementToolState.ControlCeded)
		{
			if (PlacementState != PlacementToolState.None)
			{
				ResetState();
			}
			((DependencyObject)designer).SetValue(PlacementToolProperty, (object)null);
		}
	}

	public void CancelPendingOperations()
	{
		IList<string> selectedPaletteElements = DesignerPalette.GetSelectedPaletteElements();
		if (selectedPaletteElements != null && selectedPaletteElements.Count > 0)
		{
			DesignerPalette.SetSelectedPaletteElements(new List<string>());
			FirePlacementToolRelease(PlacementStatus.Cancelled, new List<UIElement>());
		}
	}

	public void PlacementHelperToolFinished()
	{
		PlacementHelperToolFinished(Enumerable.Empty<UIElement>());
	}

	public void PlacementHelperToolCanceled()
	{
		PlacementHelperToolFinished(Enumerable.Empty<UIElement>(), success: false);
	}

	public void PlacementHelperToolFinished(IEnumerable<UIElement> elements)
	{
		PlacementHelperToolFinished(elements, success: true);
	}

	private void PlacementHelperToolFinished(IEnumerable<UIElement> elements, bool success)
	{
		Placed = success;
		if (DesignerEditControl != null)
		{
			PlacementState = PlacementToolState.None;
			_activeHelperTool = null;
			DesignerEditControl.ActiveTool = PreviousTool;
			if (success)
			{
				PlacementHelper.FinishPlacement();
			}
			else
			{
				PlacementHelper.CancelPlacement();
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				FirePlacementToolRelease(PlacementStatus.HelperToolFinished, elements);
			}));
			ResetState();
		}
	}

}
