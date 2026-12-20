using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class TerminalDisplayTool : Grid, IAsyncTransactionCreator
{
	private Point _dragOffset;

	private TerminalDisplayToolItem _draggingVisual;

	private HighlightAdorner _highlightAdorner;

	private bool _mouseDown;

	private bool _startedDrag;

	private VirtualInstrument _vi;

	private bool _addedHandlers;








	private IEnumerable<TerminalDisplayToolItem> PlacedTerminals => ((IEnumerable)((Panel)InputsCanvas).Children).OfType<TerminalDisplayToolItem>().Concat(((IEnumerable)((Panel)OutputsCanvas).Children).OfType<TerminalDisplayToolItem>());

	private FrontPanelModelElement Model => DesignerNodeProperties.GetLocalModelElement((DependencyObject)(object)this) as FrontPanelModelElement;

	public ITransactionManager TransactionManager => Model.TransactionManager;

	public event EventHandler TerminalPlaced;

	public TerminalDisplayTool(VirtualInstrument vi)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		InitializeComponent();
		_vi = vi;
		DesignerNodeProperties.SetLocalModelElement((DependencyObject)(object)this, vi.Icon.IconCanvasProxy);
		RefreshTerminalDisplay(vi, ParameterCallDirection.Input);
		RefreshTerminalDisplay(vi, ParameterCallDirection.Output);
		DesignerSurfaceProperties.SetRoundDuringMovement((DependencyObject)(object)this, round: false);
		DesignerSurfaceProperties.SetSnapToGridSize((DependencyObject)(object)this, new Size(0.1, 0.1));
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)this, HandleMouseMove);
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, HandleMouseLeftButtonDown);
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, HandleMouseLeftButtonUp);
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, HandleMouseMove);
		((FrameworkElement)InputsCanvas).SizeChanged += TerminalPanel_SizeChanged;
		((FrameworkElement)OutputsCanvas).SizeChanged += TerminalPanel_SizeChanged;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		if (_addedHandlers)
		{
			_vi.PropertyChanged -= VirtualInstrument_PropertyChanged;
			_vi.Icon.IconCanvasProxy.PropertyChanged -= Icon_PropertyChanged;
			if (UIHelpers.RootVisual != null)
			{
				UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonDown));
				UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonUp));
			}
			_addedHandlers = false;
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (!_addedHandlers)
		{
			_vi.PropertyChanged += VirtualInstrument_PropertyChanged;
			_vi.Icon.IconCanvasProxy.PropertyChanged += Icon_PropertyChanged;
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonDown), true);
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonUpEvent, (Delegate)new MouseButtonEventHandler(HandleAnyMouseLeftButtonUp), true);
			_addedHandlers = true;
		}
		RefreshTerminalDisplay(_vi, ParameterCallDirection.Passthrough);
	}

	private void TerminalPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		double actualWidth = ((FrameworkElement)InputsCanvas).ActualWidth;
		double actualWidth2 = ((FrameworkElement)OutputsCanvas).ActualWidth;
		double num = actualWidth2 - actualWidth;
		if (num < 0.0)
		{
			((FrameworkElement)InputsCanvas).Margin = default;
			((FrameworkElement)OutputsCanvas).Margin = new Thickness(0.0, 0.0, 0.0 - num, 0.0);
		}
		else if (num > 0.0)
		{
			((FrameworkElement)InputsCanvas).Margin = new Thickness(num, 0.0, 0.0, 0.0);
			((FrameworkElement)OutputsCanvas).Margin = default;
		}
		else
		{
			((FrameworkElement)InputsCanvas).Margin = default;
			((FrameworkElement)OutputsCanvas).Margin = default;
		}
	}

	private void HandleAnyMouseLeftButtonUp(object sender, MouseEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		_mouseDown = false;
		if (_startedDrag)
		{
			_startedDrag = false;
		}
		else
		{
			FinishUnplacedTerminalPlacement(new UIPosition((UIElement)(object)this, e.GetPosition((UIElement)(object)this)));
		}
	}

	private void HandleMouseLeftButtonUp(object sender, MouseEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		_mouseDown = false;
		((UIElement)(object)this).PlatformReleaseMouseCapture();
		if (_startedDrag)
		{
			_startedDrag = false;
		}
		else
		{
			FinishUnplacedTerminalPlacement(new UIPosition((UIElement)(object)this, e.GetPosition((UIElement)(object)this)));
		}
	}

	private void HandleAnyMouseLeftButtonDown(object sender, MouseEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!_startedDrag && !_mouseDown)
		{
			FinishUnplacedTerminalPlacement(new UIPosition((UIElement)(object)this, e.GetPosition((UIElement)(object)this)));
		}
	}

	private void HandleMouseLeftButtonDown(object sender, MouseEventArgs e)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (ProcessMouseLeftButtonDown(new UIPosition((UIElement)(object)this, e.GetPosition((UIElement)(object)this))))
		{
			e.SetHandled(handled: true);
		}
	}

	internal bool ProcessMouseLeftButtonDown(UIPosition position)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (_startedDrag)
		{
			return false;
		}
		Point position2 = position.GetPosition((UIElement)(object)this);
		if (!FinishUnplacedTerminalPlacement(new UIPosition((UIElement)(object)this, position2)) && GetTerminalDisplayToolItemAtPosition(position2) != null)
		{
			_mouseDown = true;
			((UIElement)(object)this).PlatformCaptureMouse();
			return true;
		}
		return false;
	}

	private void FinishUnplacedTerminalPlacement()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_draggingVisual != null)
		{
			Thickness margin = ((FrameworkElement)_draggingVisual).Margin;
			double left = margin.Left;
			Thickness margin2 = ((FrameworkElement)_draggingVisual).Margin;
			FinishUnplacedTerminalPlacement(new UIPosition((UIElement)(object)this, new Point(left, margin2.Top)));
		}
	}

	private ITerminalPlacer GetTerminalPlacerAtPosition(Point position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Rect uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)InputsCanvas);
		if (uIElementRect.Contains(position))
		{
			return InputsCanvas;
		}
		Rect uIElementRect2 = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)OutputsCanvas);
		if (uIElementRect2.Contains(position))
		{
			return OutputsCanvas;
		}
		return DisplayGrid;
	}

	internal bool FinishUnplacedTerminalPlacement(UIPosition position)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		_topRow.Height = new GridLength(1.0, (GridUnitType)2);
		_bottomRow.Height = new GridLength(1.0, (GridUnitType)2);
		InputsCanvas.ShowOrHideDragAdorners(show: false);
		OutputsCanvas.ShowOrHideDragAdorners(show: false);
		_mouseDown = false;
		if (_draggingVisual != null)
		{
			DataItem model = _draggingVisual.Model;
			ITerminalPlacer terminalPlacerAtPosition = GetTerminalPlacerAtPosition(position.GetAsModelPosition((FrameworkElement)(object)this));
			terminalPlacerAtPosition?.PlaceTerminal(_draggingVisual, position.GetAsModelPosition((FrameworkElement)((terminalPlacerAtPosition is FrameworkElement) ? terminalPlacerAtPosition : null)));
			_draggingVisual.Dragging = false;
			ShowHighlightAdorner(null);
			_draggingVisual = null;
			if (TerminalPlaced != null)
			{
				TerminalPlaced(this, EventArgs.Empty);
			}
			TransactionManager.EndAsyncTransaction(this, cancel: false);
			if (model.CallDirection != ParameterCallDirection.None)
			{
				RefreshTerminalDisplay(model.VirtualInstrument, model.CallDirection);
			}
			return true;
		}
		return false;
	}

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (_draggingVisual != null || _mouseDown)
		{
			e.SetHandled(handled: true);
		}
		ProcessMouseMove(new UIPosition((UIElement)(object)this, e.GetPosition((UIElement)(object)this)));
	}

	internal void ProcessMouseMove(UIPosition position)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		if (_draggingVisual != null)
		{
			ITerminalPlacer terminalPlacerAtPosition = GetTerminalPlacerAtPosition(position.GetPosition((UIElement)(object)DisplayGrid));
			if (terminalPlacerAtPosition != null)
			{
				_startedDrag = false;
				DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)_draggingVisual);
				FrameworkElement reference = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
				Point parentPosition = position.GetPosition((UIElement)(object)reference).Offseted(0.0 - _dragOffset.X, 0.0 - _dragOffset.Y);
				Point position2 = position.GetPosition((UIElement)((terminalPlacerAtPosition is FrameworkElement) ? terminalPlacerAtPosition : null));
				UIElement highlightedElement = terminalPlacerAtPosition.OnDragOver(_draggingVisual, parentPosition, position2);
				ShowHighlightAdorner(highlightedElement);
			}
			return;
		}
		if (_mouseDown)
		{
			Point position3 = position.GetPosition((UIElement)(object)this);
			TerminalDisplayToolItem terminalDisplayToolItemAtPosition = GetTerminalDisplayToolItemAtPosition(position3);
			if (terminalDisplayToolItemAtPosition != null)
			{
				Point position4 = position.GetPosition((UIElement)(object)terminalDisplayToolItemAtPosition);
				DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)terminalDisplayToolItemAtPosition);
				Panel val = (Panel)(object)((parent2 is Panel) ? parent2 : null);
				if (val is ITerminalPlacer terminalPlacer)
				{
					terminalPlacer.RemoveTerminal(terminalDisplayToolItemAtPosition);
				}
				else if (val != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)terminalDisplayToolItemAtPosition);
				}
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)DisplayGrid).Children).Add((UIElement)(object)terminalDisplayToolItemAtPosition);
				StartDrag(terminalDisplayToolItemAtPosition, position3.Offseted(0.0 - position4.X, 0.0 - position4.Y), position4);
			}
			return;
		}
		foreach (TerminalDisplayToolItem placedTerminal in PlacedTerminals)
		{
			Rect uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)placedTerminal._contentPanel);
			bool flag = uIElementRect.Contains(position.GetPosition((UIElement)(object)this));
			if (flag != placedTerminal.Highlighted)
			{
				placedTerminal.Highlighted = flag;
			}
		}
	}

	private TerminalDisplayToolItem GetTerminalDisplayToolItemAtPosition(Point position)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		foreach (TerminalDisplayToolItem placedTerminal in PlacedTerminals)
		{
			Rect uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)placedTerminal._contentPanel);
			if (uIElementRect.Contains(position))
			{
				return placedTerminal;
			}
		}
		return null;
	}

	private void ShowHighlightAdorner(UIElement highlightedElement)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		AdornerManager adornerManager = AdornerManager.GetAdornerManager((DependencyObject)(object)this);
		if (_highlightAdorner != null)
		{
			adornerManager.RemoveAdorner(_highlightAdorner, (FrameworkElement)(object)this, _highlightAdorner);
			_highlightAdorner = null;
		}
		if (highlightedElement != null)
		{
			_highlightAdorner = new HighlightAdorner(highlightedElement, (Brush)new SolidColorBrush(MovementHelper.HighlightParentColor));
			((UIElement)_highlightAdorner).IsHitTestVisible = false;
			adornerManager.AddActiveAdorner(_highlightAdorner, (FrameworkElement)(object)this, _highlightAdorner);
		}
	}

	private TerminalDisplayToolItem GetOrCreateVisualForDataItem(Panel parent, DataItem item)
	{
		TerminalDisplayToolItem terminalDisplayToolItem = ((IEnumerable)parent.Children).OfType<TerminalDisplayToolItem>().FirstOrDefault((TerminalDisplayToolItem x) => ((FrameworkElement)x).DataContext == item);
		if (terminalDisplayToolItem == null)
		{
			terminalDisplayToolItem = new TerminalDisplayToolItem();
			((FrameworkElement)terminalDisplayToolItem).DataContext = item;
			DesignerNodeProperties.SetModelElement((DependencyObject)(object)terminalDisplayToolItem, item);
			terminalDisplayToolItem.TerminalDisplayItemType = item.CallDirection;
			((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Add((UIElement)(object)terminalDisplayToolItem);
			((UIElement)terminalDisplayToolItem).IsHitTestVisible = true;
			((UIElement)(object)parent).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)terminalDisplayToolItem, null));
		}
		return terminalDisplayToolItem;
	}

	public void StartDrag(DataItem dataItem, Point position)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		_startedDrag = true;
		StartDrag(GetOrCreateVisualForDataItem((Panel)(object)DisplayGrid, dataItem), position, new Point(position.X, 7.0));
	}

	private void StartDrag(TerminalDisplayToolItem visual, Point position, Point offset)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		FinishUnplacedTerminalPlacement();
		TransactionManager.BeginAsyncTransaction("Place terminal", this);
		_draggingVisual = visual;
		_dragOffset = offset;
		((FrameworkElement)visual).Margin = new Thickness(position.X, position.Y, 0.0, 0.0);
		visual.Dragging = true;
		_topRow.Height = new GridLength(_topRow.ActualHeight);
		_bottomRow.Height = new GridLength(_bottomRow.ActualHeight);
		((FrameworkElement)InputsCanvas).Height = Model.Height + 14.0;
		((FrameworkElement)OutputsCanvas).Height = Model.Height + 14.0;
		InputsCanvas.ShowOrHideDragAdorners(show: true);
		OutputsCanvas.ShowOrHideDragAdorners(show: true);
		_mouseDown = true;
	}

	private void VirtualInstrument_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Inputs")
		{
			RefreshTerminalDisplay(sender as VirtualInstrument, ParameterCallDirection.Input);
		}
		if (e.PropertyName == "Outputs")
		{
			RefreshTerminalDisplay(sender as VirtualInstrument, ParameterCallDirection.Output);
		}
	}

	private void Icon_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Height")
		{
			RefreshTerminalDisplay(VirtualInstrument.GetVirtualInstrument(sender as Element), ParameterCallDirection.Passthrough);
		}
	}

	private void RefreshTerminalDisplay(VirtualInstrument vi, ParameterCallDirection dir)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (dir == ParameterCallDirection.Passthrough)
		{
			RefreshTerminalDisplay(vi, ParameterCallDirection.Input);
			RefreshTerminalDisplay(vi, ParameterCallDirection.Output);
		}
		double num = 0.0;
		double num2 = 0.0;
		IEnumerable<DataItem> items = ((dir == ParameterCallDirection.Input) ? vi.Inputs : vi.Outputs);
		TerminalDisplayGrid canvas = ((dir == ParameterCallDirection.Input) ? InputsCanvas : OutputsCanvas);
		(from x in ((IEnumerable)((Panel)canvas).Children).OfType<TerminalDisplayToolItem>()
			where !items.Contains(x.Model)
			select x).ToList().ForEach((TerminalDisplayToolItem x) =>
		{
			canvas.RemoveTerminal(x);
		});
		HorizontalAlignment val = (HorizontalAlignment)((dir == ParameterCallDirection.Input) ? 2 : 0);
		foreach (DataItem item in items)
		{
			TerminalDisplayToolItem orCreateVisualForDataItem = GetOrCreateVisualForDataItem((Panel)(object)canvas, item);
			orCreateVisualForDataItem.TerminalDisplayItemType = dir;
			num = orCreateVisualForDataItem.Model.CallIndex * 14;
			if (num > num2)
			{
				num2 = num;
			}
			if (!orCreateVisualForDataItem.Dragging)
			{
				((FrameworkElement)orCreateVisualForDataItem).HorizontalAlignment = val;
				((FrameworkElement)orCreateVisualForDataItem).Margin = new Thickness(0.0, num, 0.0, 0.0);
			}
		}
		RefreshGuideLines(canvas, items, val);
		((FrameworkElement)canvas).Height = Model.Height;
	}

	private void RefreshGuideLines(TerminalDisplayGrid canvas, IEnumerable<DataItem> items, HorizontalAlignment horizAlign)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((IEnumerable)((Panel)canvas).Children).OfType<Line>().ToList().ForEach((Line l) =>
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)canvas).Children).Remove((UIElement)(object)l);
		});
		for (double num = 7.0; num < Model.Height; num += 14.0)
		{
			int index = (int)(num / 14.0);
			if (items.FirstOrDefault((DataItem d) => d.CallIndex == index) == null)
			{
				Line val = new Line();
				((Shape)val).Stroke = (Brush)(object)Brushes.Black;
				((Shape)val).StrokeThickness = 0.1;
				double y = (val.Y2 = num - ((Shape)val).StrokeThickness / 2.0);
				val.Y1 = y;
				((FrameworkElement)val).HorizontalAlignment = horizAlign;
				val.X1 = 0.0;
				val.X2 = 1.0;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)canvas).Children).Add((UIElement)(object)val);
			}
		}
	}

	public void CompleteTransaction(bool cancel)
	{
		FinishUnplacedTerminalPlacement();
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

}
