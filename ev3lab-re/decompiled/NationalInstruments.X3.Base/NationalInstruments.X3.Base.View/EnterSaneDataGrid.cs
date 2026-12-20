using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.X3.Base.View;

public class EnterSaneDataGrid : DataGrid
{
	private Grid _columnGridLinesGrid;

	private ScrollBar _verticalScrollbar;

	private StackPanel _alternatingRowBackgroundStackPanel;

	private object _lastClickedRow;

	private TimeSpan _lastClickedTime;

	private SolidColorBrush _greyBrush;

	private Thickness _rowMargin;

	private KeyEventHandler m_EnterKeyDown;

	public Brush GridLineColor { get; set; }

	public double AlternatingRowHeight { get; set; }

	public event EventHandler<RowItemEventArgs> LeftMouseButtonClickedRow;

	public event EventHandler<RowItemEventArgs> LeftMouseButtonDoubleClickedRow;

	public event KeyEventHandler EnterKeyDown
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			KeyEventHandler val = this.m_EnterKeyDown;
			KeyEventHandler val2;
			do
			{
				val2 = val;
				KeyEventHandler value2 = (KeyEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_EnterKeyDown, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			KeyEventHandler val = this.m_EnterKeyDown;
			KeyEventHandler val2;
			do
			{
				val2 = val;
				KeyEventHandler value2 = (KeyEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_EnterKeyDown, value2, val2);
			}
			while (val != val2);
		}
	}

	public EnterSaneDataGrid()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		Color val = default;
		val.A = byte.MaxValue;
		val.R = 237;
		val.G = 237;
		val.B = 237;
		_greyBrush = new SolidColorBrush(val);
		_rowMargin = new Thickness(1.0, 1.0, 1.0, 0.0);
		// base._002Ector(); (removed)
		((FrameworkElement)this).Loaded += EnterSaneDataGrid_FirstLoaded;
		((UIElement)this).MouseLeftButtonUp += EnterSaneDataGrid_MouseLeftButtonUp;
	}

	private void EnterSaneDataGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		DataGridRow dataGridRow = VisualTreeWalker.FindAncestorOfType<DataGridRow>((DependencyObject)((RoutedEventArgs)e).OriginalSource);
		if (dataGridRow != null)
		{
			RaiseLeftMouseButtonClickedRowEvent(((FrameworkElement)dataGridRow).DataContext);
			TimeSpan lastClickedTime = new TimeSpan(Environment.TickCount);
			if (_lastClickedRow == dataGridRow && lastClickedTime.Subtract(_lastClickedTime) < new TimeSpan(500L))
			{
				_lastClickedRow = null;
				_lastClickedTime = default;
				RaiseLeftMouseButtonDoubleClickedRowEvent(((FrameworkElement)dataGridRow).DataContext);
			}
			else
			{
				_lastClickedRow = dataGridRow;
				_lastClickedTime = lastClickedTime;
			}
		}
	}

	private void RaiseLeftMouseButtonClickedRowEvent(object rowItem)
	{
		if (LeftMouseButtonClickedRow != null)
		{
			LeftMouseButtonClickedRow(this, new RowItemEventArgs(rowItem));
		}
	}

	private void RaiseLeftMouseButtonDoubleClickedRowEvent(object rowItem)
	{
		if (LeftMouseButtonDoubleClickedRow != null)
		{
			LeftMouseButtonDoubleClickedRow(this, new RowItemEventArgs(rowItem));
		}
	}

	private void EnterSaneDataGrid_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= EnterSaneDataGrid_FirstLoaded;
		_columnGridLinesGrid = (from x in VisualTreeWalker.FindVisualChildren<Grid>((DependencyObject)(object)this)
			where ((FrameworkElement)x).Name == "ColumnGridLinesGrid"
			select x).FirstOrDefault();
		_verticalScrollbar = (from a in VisualTreeWalker.FindVisualChildren<ScrollBar>((DependencyObject)(object)this)
			where ((FrameworkElement)a).Name == "VerticalScrollbar"
			select a).Single();
		_alternatingRowBackgroundStackPanel = (from a in VisualTreeWalker.FindVisualChildren<StackPanel>((DependencyObject)(object)this)
			where ((FrameworkElement)a).Name == "AlternatingRowBackgroundStackPanel"
			select a).Single();
		((FrameworkElement)this).LayoutUpdated += DataGrid_LayoutUpdated;
		for (int num = 0; num < Columns.Count - 1; num++)
		{
			UIElementCollection children = ((Panel)_columnGridLinesGrid).Children;
			Rectangle val = new Rectangle();
			((FrameworkElement)val).Width = 1.0;
			((Shape)val).Fill = GridLineColor;
			((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
			((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)(object)val);
		}
	}

	private void DataGrid_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		double val = -1.0;
		int num = 0;
		for (int i = 0; i < Columns.Count; i++)
		{
			DataGridColumn dataGridColumn = Columns[i];
			if ((int)dataGridColumn.Visibility == 0)
			{
				if (num == 0)
				{
					val = dataGridColumn.ActualWidth - 1.0;
				}
				else
				{
					Rectangle val2 = (Rectangle)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_columnGridLinesGrid).Children)[num - 1];
					double num2 = Math.Min(val, ((FrameworkElement)this).ActualWidth - 2.0);
					((FrameworkElement)val2).Margin = new Thickness(num2, 0.0, 0.0, 0.0);
					((UIElement)val2).Visibility = (Visibility)0;
					val = num2 + dataGridColumn.ActualWidth;
				}
				num++;
			}
		}
		for (int j = num - 1; j < ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_columnGridLinesGrid).Children).Count; j++)
		{
			Rectangle val3 = (Rectangle)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_columnGridLinesGrid).Children)[j];
			((UIElement)val3).Visibility = (Visibility)1;
		}
		if ((int)((UIElement)_verticalScrollbar).Visibility == 0)
		{
			((UIElement)_alternatingRowBackgroundStackPanel).Visibility = (Visibility)1;
			return;
		}
		((UIElement)_alternatingRowBackgroundStackPanel).Visibility = (Visibility)0;
		UpdateAlternatingRowBackground();
	}

	private void UpdateAlternatingRowBackground()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		double num = AlternatingRowHeight + _rowMargin.Top + _rowMargin.Bottom;
		double num2 = ((FrameworkElement)this).ActualHeight - 24.0;
		if (num == 0.0 || num2 <= 0.0 || double.IsInfinity(num2) || double.IsNaN(num2))
		{
			return;
		}
		int num3 = (int)Math.Ceiling(num2 / num);
		StackPanel alternatingRowBackgroundStackPanel = _alternatingRowBackgroundStackPanel;
		while (num3 < ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_alternatingRowBackgroundStackPanel).Children).Count)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)alternatingRowBackgroundStackPanel).Children).RemoveAt(((PresentationFrameworkCollection<UIElement>)(object)((Panel)alternatingRowBackgroundStackPanel).Children).Count - 1);
		}
		while (num3 > ((PresentationFrameworkCollection<UIElement>)(object)((Panel)_alternatingRowBackgroundStackPanel).Children).Count)
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)alternatingRowBackgroundStackPanel).Children).Count % 2 == 0)
			{
				UIElementCollection children = ((Panel)alternatingRowBackgroundStackPanel).Children;
				Rectangle val = new Rectangle();
				val.RadiusX = 3.0;
				val.RadiusY = 3.0;
				((Shape)val).Fill = (Brush)(object)_greyBrush;
				((FrameworkElement)val).Height = AlternatingRowHeight;
				((FrameworkElement)val).Margin = _rowMargin;
				((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)(object)val);
			}
			else
			{
				UIElementCollection children2 = ((Panel)alternatingRowBackgroundStackPanel).Children;
				Rectangle val2 = new Rectangle();
				val2.RadiusX = 3.0;
				val2.RadiusY = 3.0;
				((Shape)val2).Fill = (Brush)(object)Brushes.White;
				((FrameworkElement)val2).Height = AlternatingRowHeight;
				((FrameworkElement)val2).Margin = _rowMargin;
				((PresentationFrameworkCollection<UIElement>)(object)children2).Add((UIElement)(object)val2);
			}
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			e.Handled = true;
			if (this.m_EnterKeyDown != null)
			{
				this.m_EnterKeyDown.Invoke((object)this, e);
			}
		}
		base.OnKeyDown(e);
	}
}
