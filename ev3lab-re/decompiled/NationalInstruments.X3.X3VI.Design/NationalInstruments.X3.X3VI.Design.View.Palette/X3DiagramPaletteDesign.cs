using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.Palette;

public partial class X3DiagramPaletteDesign : UserControl, IWeakEventListener
{
	public static readonly DependencyProperty HideTabsProperty = DependencyProperty.Register("HideTabs", typeof(bool), typeof(X3DiagramPaletteDesign), (PropertyMetadata)null);

	private ContentAdorner _trashcanPlacementAdorner;

	private ContentAdorner _placementAdorner;

	private bool _mouseDown;

	private PaletteElementLeaf _dragStartElement;

	private ObservableCollection<PaletteElementLeaf> _selectedElements = new ObservableCollection<PaletteElementLeaf>();




	[Import]
	public InternalGuidedHelpAPI ActivityAPI { get; set; }

	public AdobeAnalyticsLogger Logger { get; set; }

	public bool HideTabs
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HideTabsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HideTabsProperty, (object)value);
		}
	}

	private AdornerLayer _adornerLayer => AdornerLayer.GetAdornerLayer((UIElement)(object)this);

	private IUserInterface UI => ((DependencyObject)(object)this).GetUserInterface();

	private IEnumerable<PaletteElementLeaf> SelectedElements => _selectedElements;

	public X3DiagramPaletteDesign()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += X3DiagramPaletteDesign_FirstLoaded;
		((FrameworkElement)this).Unloaded += X3DiagramPaletteDesign_Unloaded;
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
		DragDrop.AddDragEnterHandler((DependencyObject)(object)this, HandleDragEnter);
		DragDrop.AddDragLeaveHandler((DependencyObject)(object)this, HandleDragLeave);
		DragDrop.AddDropHandler((DependencyObject)(object)this, HandleDrop);
	}

	private void X3DiagramPaletteDesign_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			ICompositionHost host = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host;
			host.CompositionContainer.SatisfyImportsOnce(this);
			((FrameworkElement)this).DataContext = new X3PaletteViewModel(host);
			_selectedElements.CollectionChanged += SelectedElement_CollectionChanged;
			Binding val = new Binding("PaletteCategories");
			val.Source = ((FrameworkElement)this).DataContext;
			val.Converter = (IValueConverter)(object)new PaletteTabConverter((UserControl)(object)this);
			((FrameworkElement)_paletteTabControl).SetBinding(ItemsControl.ItemsSourceProperty, val);
			Binding val2 = new Binding("CurrentPaletteIndex");
			val2.Source = ((FrameworkElement)this).DataContext;
			val2.Mode = (BindingMode)3;
			((FrameworkElement)_paletteTabControl).SetBinding(TabControl.SelectedIndexProperty, val2);
			WeakEventManagerBase<IGoToPalette, GoToPaletteEventManager>.AddListener(((X3PaletteViewModel)((FrameworkElement)this).DataContext).PaletteModel, this);
			DocumentEditControl.AddNewObjectAddedHandler(UI.ActiveRootVisual, HandlePlacementToolRelease);
		}
	}

	private void X3DiagramPaletteDesign_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		UnregisterOnAnyMouseLeftButtonDown((Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonDown));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
	}

	private void LeafButton_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		((FrameworkElement)(object)this).PlatformRecordMouseEvent(e);
		UIPosition position = new UIPosition((FrameworkElement)sender, e);
		LeafProcessMouseMove(sender, position);
	}

	internal void LeafProcessMouseMove(object sender, UIPosition position)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (PlatformSupport.UserStartedDrag(position) && _mouseDown)
		{
			((UIElement)(FrameworkElement)sender).ReleaseMouseCapture();
			DragInformation dragInformation = new DragInformation(SelectedElements.Select((PaletteElementLeaf elem) => elem.Target), string.Empty, DragAction.Placement);
			NationalInstruments.Core.Platform.Restricted.IDataObject dataObject = new NationalInstruments.Core.Platform.Restricted.DataObject("PersistentObject", dragInformation, autoConvert: true);
			dataObject.SetData("System.String", dragInformation.GenerateSerializedElements(), convert: true);
			DragDropSupport.PlatformDoDragDrop((DependencyObject)((sender is DependencyObject) ? sender : null), dataObject, DragDropEffects.Scroll | DragDropEffects.Copy, DragDropComplete);
		}
	}

	private void LeafButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		LeafProcessMouseLeftButtonUp(sender);
	}

	internal void LeafProcessMouseLeftButtonUp(object sender)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_dragStartElement = null;
		_mouseDown = false;
		((UIElement)(FrameworkElement)sender).ReleaseMouseCapture();
	}

	private void LeafButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host);
		if (activeDesigner != null && activeDesigner.DocumentEditor is X3VIDiagramControl)
		{
			X3VIDiagramControl x3VIDiagramControl = (X3VIDiagramControl)activeDesigner.DocumentEditor;
			if (x3VIDiagramControl.GetCurrentToolType(activeDesigner.ActiveTool) != X3Tool.Auto)
			{
				return;
			}
		}
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			((UIElement)val).CaptureMouse();
			((FrameworkElement)(object)this).PlatformRecordMouseEvent((MouseEventArgs)(object)e);
			LeafProcessMouseLeftButtonDown(val, ((MouseEventArgs)e).GetPosition(UIHelpers.RootVisual));
		}
	}

	internal void LeafProcessMouseLeftButtonDown(FrameworkElement fe, Point position)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		_mouseDown = true;
		if (fe != null && fe.DataContext != null && fe.DataContext is PaletteElementLeafViewModel paletteElementLeafViewModel)
		{
			_dragStartElement = paletteElementLeafViewModel.Model;
			if (_dragStartElement != null)
			{
				ClearSelection();
				Image val = new Image();
				((FrameworkElement)val).Width = fe.ActualWidth;
				((FrameworkElement)val).Height = fe.ActualHeight;
				Image val2 = val;
				val2.Source = (ImageSource)(object)ThumbnailHelper.CreateThumbnail(fe, (int)fe.ActualWidth, (int)fe.ActualHeight);
				((UIElement)val2).CacheMode = (CacheMode)new BitmapCache();
				UIHelpers.RootVisual.MouseMove += RootVisual_MouseMove;
				AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
				_placementAdorner = new ContentAdorner(UIHelpers.RootVisual, (FrameworkElement)(object)val2);
				((UIElement)_placementAdorner).IsHitTestVisible = false;
				_placementAdorner.Position = position;
				adornerLayer.Add(_placementAdorner);
				AddSelectedItem(_dragStartElement);
			}
		}
	}

	private void RootVisual_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		_placementAdorner.Position = e.GetPosition(UIHelpers.RootVisual);
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition(UIHelpers.RootVisual, new UIPosition((FrameworkElement)(object)this, e), HitTestFilterCallback);
		if (UIHelpers.VisualAncestorWithType<PlacementTool>((DependencyObject)(object)frameworkElementAtPosition, true) != null)
		{
			((UIElement)_placementAdorner).Visibility = (Visibility)1;
		}
		else
		{
			((UIElement)_placementAdorner).Visibility = (Visibility)0;
		}
	}

	private HitTestFilterBehavior HitTestFilterCallback(DependencyObject target)
	{
		if (UIHelpers.GetHitTestOverlay(target))
		{
			return HitTestFilterBehavior.ContinueSkipSelf;
		}
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null && !val.IsHitTestVisible)
		{
			return HitTestFilterBehavior.ContinueSkipSelf;
		}
		return HitTestFilterBehavior.Continue;
	}

	private void HandleDragEnter(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
		if (e.Data is SelectionTool || e.Data is System.Windows.IDataObject)
		{
			Image val = new Image();
			val.Stretch = (Stretch)0;
			((FrameworkElement)val).Width = 30.0;
			((FrameworkElement)val).Height = 30.0;
			((FrameworkElement)val).Margin = new Thickness(-30.0, -30.0, 0.0, 0.0);
			Image val2 = val;
			val2.Source = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/View/Palette/Resources/delete-selection-cursor.png", UriKind.Relative));
			((UIElement)val2).CacheMode = (CacheMode)new BitmapCache();
			UIHelpers.RootVisual.MouseMove += TrashcanRootVisual_MouseMove;
			_trashcanPlacementAdorner = new ContentAdorner(UIHelpers.RootVisual, (FrameworkElement)(object)val2);
			((UIElement)_trashcanPlacementAdorner).IsHitTestVisible = false;
			_trashcanPlacementAdorner.Position = e.GetPosition(UIHelpers.RootVisual);
			((UIElement)_trashcanPlacementAdorner).Visibility = (e.Data is System.Windows.IDataObject ? Visibility.Collapsed : Visibility.Visible);
			adornerLayer.Add(_trashcanPlacementAdorner);
		}
	}

	private void TrashcanRootVisual_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (_trashcanPlacementAdorner != null)
		{
			_trashcanPlacementAdorner.Position = e.GetPosition(UIHelpers.RootVisual);
			FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition(UIHelpers.RootVisual, new UIPosition((FrameworkElement)(object)this, e), HitTestFilterCallback);
			if (frameworkElementAtPosition == null || _placementAdorner != null)
			{
				((UIElement)_trashcanPlacementAdorner).Visibility = (Visibility)1;
			}
			else if (UIHelpers.VisualAncestorWithType<PlacementTool>((DependencyObject)(object)frameworkElementAtPosition, true) != null)
			{
				((UIElement)_trashcanPlacementAdorner).Visibility = (Visibility)1;
			}
			else
			{
				((UIElement)_trashcanPlacementAdorner).Visibility = (Visibility)0;
			}
		}
		else
		{
			UIHelpers.RootVisual.MouseMove -= TrashcanRootVisual_MouseMove;
		}
	}

	private void HandleDragLeave(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		ProcessDragLeave();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal void ProcessDragLeave()
	{
		RemoveTrashcanAdorner();
		RemovePlacementAdorner();
	}

	private void HandleDrop(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		ProcessHandleDrop(e.Data as X3SelectionTool);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal void ProcessHandleDrop(X3SelectionTool tool)
	{
		if (tool != null)
		{
			ElementSelection elementSelection = SelectionTool.CreateElementSelection(tool.SelectedItems.Select((IDesignerItem item) => item.View), forCopy: false);
			tool.CompleteTransaction(cancel: true);
			using (tool.TransactionManager.BeginAtomicAction())
			{
				using IActiveTransaction activeTransaction = tool.TransactionManager.BeginTransaction("Trash items", TransactionPurpose.User);
				elementSelection.Delete();
				X3VIDiagramControl x3VIDiagramControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)tool) as X3VIDiagramControl;
				x3VIDiagramControl.X3DiagramCanvasHelper.SnapOnDelete();
				activeTransaction.Commit();
			}
		}
		RemoveTrashcanAdorner();
		RemovePlacementAdorner();
	}

	private void RemoveTrashcanAdorner()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		if (_trashcanPlacementAdorner != null)
		{
			UIHelpers.RootVisual.MouseMove -= TrashcanRootVisual_MouseMove;
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			adornerLayer.Remove(_trashcanPlacementAdorner);
			_trashcanPlacementAdorner = null;
		}
	}

	private void SelectedElement_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		UnregisterOnAnyMouseLeftButtonDown((Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonDown));
		List<string> selectedPaletteElements = (from element in SelectedElements
			where !string.IsNullOrEmpty(element.Target)
			select element.Target).ToList();
		DesignerPalette.SetSelectedPaletteElements(selectedPaletteElements);
		if (SelectedElements.Count() > 0)
		{
			_ignoreMouseDownEvent = MouseHelper.ActiveMouseEvent;
			RegisterOnAnyMouseLeftButtonDown((Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonDown));
		}
	}

	private MouseEventArgs _ignoreMouseDownEvent;

	private void OnAnyMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		// OpenSilver port: ignore the same MouseLeftButtonDown event that triggered RegisterOnAnyMouseLeftButtonDown
		if (object.ReferenceEquals(e, _ignoreMouseDownEvent))
		{
			_ignoreMouseDownEvent = null;
			return;
		}
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			IUserInterface exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<IUserInterface>();
			bool flag = false;
			if (exportedValue != null && exportedValue.ActiveDocumentEditor != null && PlacementTool.GetPlacementTool((FrameworkElement)(object)exportedValue.ActiveDocumentEditor) != null)
			{
				flag = PlacementTool.GetPlacementTool((FrameworkElement)(object)exportedValue.ActiveDocumentEditor).MaintainPlacing;
			}
			object originalSource = ((RoutedEventArgs)e).OriginalSource;
			UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
			if (visualAboveTarget != null && !flag)
			{
				ClearSelection();
				ContextHelpHitTestable(value: true);
				ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
				UnregisterOnAnyMouseLeftButtonDown((Delegate)new MouseButtonEventHandler(OnAnyMouseLeftButtonDown));
			}
		}
	}

	private void HandlePlacementToolRelease(object sender, RoutedEventArgs e)
	{
		PlacementReleaseEventArgs e2 = (PlacementReleaseEventArgs)(object)e;
		if (e2.Status != PlacementStatus.PlacedContinue)
		{
			ClearSelection();
		}
	}

	private void ClearSelection()
	{
		RemovePlacementAdorner();
		ReleaseSelectedItems(SelectedElements.ToArray());
	}

	private void RemovePlacementAdorner()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		if (_placementAdorner != null)
		{
			UIHelpers.RootVisual.MouseMove -= RootVisual_MouseMove;
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			adornerLayer.Remove(_placementAdorner);
			_placementAdorner = null;
		}
	}

	private void ReleaseSelectedItems(params PaletteElementLeaf[] paletteElements)
	{
		foreach (PaletteElementLeaf leaf in paletteElements)
		{
			RemoveSelectedItem(leaf);
		}
	}

	protected void RemoveSelectedItem(PaletteElementLeaf leaf)
	{
		_selectedElements.Remove(leaf);
	}

	private void AddSelectedItem(PaletteElementLeaf leaf)
	{
		_selectedElements.Add(leaf);
		ContextHelpHitTestable(value: false);
	}

	private void DragDropComplete(DragDropEffects effects)
	{
		ClearSelection();
		_dragStartElement = null;
		_mouseDown = false;
		ContextHelpHitTestable(value: true);
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	private void ContextHelpHitTestable(bool value)
	{
		ChildWindow contextHelpWindow = ((IGetContextHelpWindow)Application.Current.RootVisual).ContextHelpWindow;
		if (contextHelpWindow != null)
		{
			((UIElement)contextHelpWindow).IsHitTestVisible = value;
		}
	}

	private static void RegisterOnAnyMouseLeftButtonDown(Delegate handler)
	{
		if (UIHelpers.RootVisual != null)
		{
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, handler, true);
		}
	}

	private static void UnregisterOnAnyMouseLeftButtonDown(Delegate handler)
	{
		if (UIHelpers.RootVisual != null)
		{
			UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, handler);
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(GoToPaletteEventManager))
		{
			GoToPaletteItem(((GoToPaletteEventArgs)e).PaletteItemName);
		}
		return true;
	}

	private void GoToPaletteItem(string paletteItemName)
	{
		X3PaletteViewModel x3PaletteViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<X3PaletteViewModel>((FrameworkElement)(object)this);
		x3PaletteViewModel.OpenPaletteWithElementAndHilight(paletteItemName);
	}

	public void GoToPalette(PaletteType paletteType)
	{
		_paletteTabControl.SelectedIndex = (int)paletteType;
	}

}
