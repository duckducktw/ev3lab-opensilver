using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public partial class NavigateTool : UserControl, IDesignerTool
{
	private bool _panning;

	private double _initialHorizontalScrollPos;

	private double _initialVerticalScrollPos;

	private Point _intialMousePosition;

	private AutoTool _autoTool;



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
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, OnPreviewMouseLeftButtonDown);
		DesigntimeCanvas.AddPreviewMouseLeftButtonUp((DependencyObject)(object)this, OnPreviewMouseLeftButtonUp);
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnMouseLeftButtonDown);
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, OnMouseLeftButtonUp);
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)this, OnPreviewMouseMove);
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, OnMouseMove);
	}

	public NavigateTool(AutoTool autoTool)
	{
		_autoTool = autoTool;
		InitializeComponent();
		InitHandlers();
	}

	private void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		OnMouseLeftButtonDown(sender, e);
	}

	private void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		OnMouseLeftButtonUp(sender, e);
	}

	private void OnPreviewMouseMove(object sender, MouseEventArgs e)
	{
		OnMouseMove(sender, e);
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		if (_autoTool != null && (((int)Keyboard.Modifiers) & 1) != 1)
		{
			return;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer == null)
		{
			return;
		}
		if (_autoTool != null)
		{
			SelectionTool selectionTool = (SelectionTool)_autoTool.Tools.Where((IDesignerTool a) => a is SelectionTool).FirstOrDefault();
			if (selectionTool != null)
			{
				List<IDesignerItem> list = selectionTool.SelectedItems.Where((IDesignerItem a) => a.Model is IComment).ToList();
				foreach (IDesignerItem item in list)
				{
					selectionTool.DeselectItem(item.Model);
				}
			}
		}
		_panning = true;
		_intialMousePosition = ((MouseEventArgs)e).GetPosition((UIElement)(object)designer);
		_initialHorizontalScrollPos = designer.ScrollViewer.HorizontalOffset;
		_initialVerticalScrollPos = designer.ScrollViewer.VerticalOffset;
		e.Handled = true;
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		_panning = false;
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if (_panning)
		{
			if (_autoTool != null && (((int)Keyboard.Modifiers) & 1) != 1)
			{
				_panning = false;
				return;
			}
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			Point position = e.GetPosition((UIElement)(object)designer);
			designer.ScrollViewer.ScrollToHorizontalOffset(Math.Round(_initialHorizontalScrollPos + _intialMousePosition.X - position.X));
			designer.ScrollViewer.ScrollToVerticalOffset(Math.Round(_initialVerticalScrollPos + _intialMousePosition.Y - position.Y));
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (_autoTool == null)
		{
			((FrameworkElement)this).Cursor = Cursors.None;
			DesigntimeCanvas.SetCustomCursor((DependencyObject)(object)this, (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/Pan_32x32.png"));
			DesigntimeCanvas.SetCustomCursorHotSpot((DependencyObject)(object)this, new Point(8.0, 8.0));
			((FrameworkElement)(object)this).SetForceCursor(force: true);
		}
		else
		{
			((FrameworkElement)(object)this).SetForceCursor(force: false);
		}
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		((FrameworkElement)(object)this).SetForceCursor(force: false);
	}

	public void CancelPendingOperations()
	{
	}

}
