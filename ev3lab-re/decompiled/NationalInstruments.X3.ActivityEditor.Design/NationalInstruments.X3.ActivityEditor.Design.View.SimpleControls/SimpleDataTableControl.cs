using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleDataTableControl : UserControl, ISimpleControl, IWeakEventListener
{
	private enum GridLineDirection
	{
		Horizontal,
		Vertical
	}

	private const int GridLineWidthHeight = 1;

	private const int GridSplitterWidthHeigth = 5;

	private const int GridSplitterMargin = 3;

	private RevertToEmptyOrMediaControlButton _revertButton;

	public static readonly DependencyProperty HideHorizontalGridLinesProperty = DependencyProperty.Register("HideHorizontalGridLines", typeof(bool), typeof(SimpleDataTableControl), new PropertyMetadata((PropertyChangedCallback)HideHorizontalGridLinesChanged));

	public static readonly DependencyProperty HideVerticalGridLinesProperty = DependencyProperty.Register("HideVerticalGridLines", typeof(bool), typeof(SimpleDataTableControl), new PropertyMetadata((PropertyChangedCallback)HideVerticalGridLinesChanged));

	private bool _initialLoadingMessage = true;

	private bool _loadedOnce;

	private bool _dataContextLoaded;

	private object _previousDataContext;














	public DataTableSimpleData ViewModel => (DataTableSimpleData)((FrameworkElement)this).DataContext;

	public SimpleDataTableControl()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).DataContextChanged += SimpleDataTableControl_DataContextChanged;
		((FrameworkElement)this).SetBinding(HideHorizontalGridLinesProperty, new Binding("HideHorizontalGridLines"));
		((FrameworkElement)this).SetBinding(HideVerticalGridLinesProperty, new Binding("HideVerticalGridLines"));
		((FrameworkElement)_scrollViewer).LayoutUpdated += _scrollViewer_LayoutUpdated;
		((FrameworkElement)this).LayoutUpdated += SimpleDataTableControl_LayoutUpdated;
	}

	private void _scrollViewer_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (_revertButton == null)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)
			{
				if (item is RevertToEmptyOrMediaControlButton)
				{
					_revertButton = (RevertToEmptyOrMediaControlButton)(object)item;
					break;
				}
			}
		}
		if (_revertButton == null)
		{
			return;
		}
		if (_scrollViewer.ScrollableHeight > 0.0)
		{
			Thickness margin = ((FrameworkElement)_revertButton).Margin;
			if (margin.Right != 17.0)
			{
				((FrameworkElement)_revertButton).Margin = new Thickness(0.0, 0.0, 17.0, 0.0);
			}
		}
		else
		{
			Thickness margin2 = ((FrameworkElement)_revertButton).Margin;
			if (margin2.Right != 0.0)
			{
				((FrameworkElement)_revertButton).Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			}
		}
	}

	public static void HideHorizontalGridLinesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SimpleDataTableControl simpleDataTableControl = (SimpleDataTableControl)(object)d;
		if (e.NewValue != null)
		{
			if ((bool)e.NewValue)
			{
				simpleDataTableControl.HideGridLines(GridLineDirection.Horizontal);
			}
			else
			{
				simpleDataTableControl.ShowGridLines(GridLineDirection.Horizontal);
			}
		}
	}

	public static void HideVerticalGridLinesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SimpleDataTableControl simpleDataTableControl = (SimpleDataTableControl)(object)d;
		if (e.NewValue != null)
		{
			if ((bool)e.NewValue)
			{
				simpleDataTableControl.HideGridLines(GridLineDirection.Vertical);
			}
			else
			{
				simpleDataTableControl.ShowGridLines(GridLineDirection.Vertical);
			}
		}
	}

	private void ShowGridLines(GridLineDirection gridLineDirection)
	{
		UpdateTopLeftBorder();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
		{
			Rectangle val = (Rectangle)(object)((item is Rectangle) ? item : null);
			if (val != null && ((FrameworkElement)val).Tag is GridLineDirection && gridLineDirection == (GridLineDirection)((FrameworkElement)val).Tag)
			{
				((Shape)val).Fill = (Brush)(object)Brushes.Black;
			}
		}
	}

	private void HideGridLines(GridLineDirection gridLineDirection)
	{
		UpdateTopLeftBorder();
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
		{
			Rectangle val = (Rectangle)(object)((item is Rectangle) ? item : null);
			if (val != null && ((FrameworkElement)val).Tag is GridLineDirection && gridLineDirection == (GridLineDirection)((FrameworkElement)val).Tag)
			{
				((Shape)val).Fill = (Brush)(object)Brushes.Transparent;
			}
		}
	}

	private void UpdateTopLeftBorder()
	{
		if (((FrameworkElement)this).DataContext is DataTableSimpleData dataTableSimpleData)
		{
			_leftBorder.BorderBrush = (Brush)(object)(dataTableSimpleData.HideVerticalGridLines ? Brushes.Transparent : Brushes.Black);
			_topBorder.BorderBrush = (Brush)(object)(dataTableSimpleData.HideHorizontalGridLines ? Brushes.Transparent : Brushes.Black);
		}
	}

	public void SimpleDataTableControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			_dataContextLoaded = true;
		}
		if (((FrameworkElement)this).DataContext != _previousDataContext)
		{
			_initialLoadingMessage = true;
		}
		if (((FrameworkElement)this).DataContext is DataTableSimpleData)
		{
			UpdateDataTableView();
			WeakEventManagerBase<ISimpleDataChanged, SimpleDataChangedEventManager>.AddListener((DataTableSimpleData)((FrameworkElement)this).DataContext, this);
		}
	}

	private void SimpleDataTableControl_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		if (_dataContextLoaded && (!_loadedOnce || _previousDataContext != ((FrameworkElement)this).DataContext))
		{
			if (_previousDataContext != null && _previousDataContext != ((FrameworkElement)this).DataContext)
			{
				_initialLoadingMessage = true;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children).Clear();
				((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Clear();
				((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Clear();
				UpdateDataTableView();
			}
			_previousDataContext = ((FrameworkElement)this).DataContext;
			_loadedOnce = true;
			DispatcherTimer val = new DispatcherTimer();
			val.Interval = new TimeSpan(0, 0, 0, 0, 35);
			val.Tick += DisplayMessageTimer_Tick;
			val.Start();
			_dataContextLoaded = false;
		}
	}

	private void DisplayMessageTimer_Tick(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DispatcherTimer val = (DispatcherTimer)sender;
		val.Tick -= DisplayMessageTimer_Tick;
		val.Stop();
		_initialLoadingMessage = false;
		UpdateDataTableView();
	}

	private void UpdateDataTableView()
	{
		if (((FrameworkElement)this).DataContext is DataTableSimpleData)
		{
			if (_initialLoadingMessage)
			{
				((UIElement)_loadingMessageBoarder).Visibility = (Visibility)0;
				((UIElement)this).InvalidateMeasure();
				((UIElement)this).InvalidateArrange();
				((UIElement)this).UpdateLayout();
				_initialLoadingMessage = false;
			}
			else
			{
				((UIElement)_loadingMessageBoarder).Visibility = (Visibility)1;
				UpdateDataTableViewCore();
			}
		}
	}

	private void UpdateDataTableViewCore()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected Obj, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected Obj, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected Obj, but got Unknown
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Expected Obj, but got Unknown
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected Obj, but got Unknown
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected Obj, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Expected Obj, but got Unknown
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Expected Obj, but got Unknown
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Expected Obj, but got Unknown
		if (!(((FrameworkElement)this).DataContext is DataTableSimpleData { DataTable: var dataTable } dataTableSimpleData))
		{
			return;
		}
		UpdateTopLeftBorder();
		List<UIElement> list = new List<UIElement>();
		List<UIElement> list2 = new List<UIElement>();
		bool flag = IsControlEditMode();
		for (int i = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Count / 2; i < dataTable.Count; i++)
		{
			ColumnDefinitionCollection columnDefinitions = _tableGrid.ColumnDefinitions;
			ColumnDefinition val = new ColumnDefinition();
			val.Width = new GridLength(dataTableSimpleData.ColumnWidths[i]);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions).Add(val);
			ColumnDefinitionCollection columnDefinitions2 = _tableGrid.ColumnDefinitions;
			ColumnDefinition val2 = new ColumnDefinition();
			val2.Width = new GridLength(1.0, (GridUnitType)1);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions2).Add(val2);
			for (int j = 0; j < ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Count / 2; j++)
			{
				SimpleRichTextControlWrapper simpleRichTextControlWrapper = new SimpleRichTextControlWrapper(flag || ViewModel.UserEditable);
				((FrameworkElement)simpleRichTextControlWrapper).Margin = new Thickness(0.0);
				SimpleRichTextControlWrapper simpleRichTextControlWrapper2 = simpleRichTextControlWrapper;
				((FrameworkElement)simpleRichTextControlWrapper2).DataContext = dataTable[i][j];
				((DependencyObject)simpleRichTextControlWrapper2).SetValue(Grid.ColumnProperty, (object)(i * 2));
				((DependencyObject)simpleRichTextControlWrapper2).SetValue(Grid.RowProperty, (object)(j * 2));
				list.Add((UIElement)(object)simpleRichTextControlWrapper2);
			}
			Rectangle val3 = new Rectangle();
			((Shape)val3).Fill = (Brush)(object)(dataTableSimpleData.HideVerticalGridLines ? Brushes.Transparent : Brushes.Black);
			((FrameworkElement)val3).Tag = GridLineDirection.Vertical;
			Rectangle val4 = val3;
			((DependencyObject)val4).SetValue(Grid.ColumnProperty, (object)(i * 2 + 1));
			((DependencyObject)val4).SetValue(Grid.RowSpanProperty, (object)int.MaxValue);
			list.Add((UIElement)(object)val4);
			if (flag || ViewModel.UserEditable)
			{
				GridSplitter gridSplitter = new GridSplitter();
				((FrameworkElement)gridSplitter).VerticalAlignment = (VerticalAlignment)3;
				((FrameworkElement)gridSplitter).HorizontalAlignment = (HorizontalAlignment)2;
				((FrameworkElement)gridSplitter).Width = 5.0;
				((FrameworkElement)gridSplitter).Margin = new Thickness(0.0, 0.0, -3.0, 0.0);
				((UIElement)gridSplitter).Opacity = 0.0;
				Color val5 = default;
				val5.A = 128;
				val5.R = 128;
				val5.G = byte.MaxValue;
				val5.B = 0;
				((Control)gridSplitter).Background = (Brush)new SolidColorBrush(val5);
				GridSplitter gridSplitter2 = gridSplitter;
				((DependencyObject)gridSplitter2).SetValue(Grid.ColumnProperty, (object)(i * 2));
				((DependencyObject)gridSplitter2).SetValue(Grid.RowSpanProperty, (object)int.MaxValue);
				((DependencyObject)gridSplitter2).SetValue(Canvas.ZIndexProperty, (object)99);
				((UIElement)gridSplitter2).MouseLeftButtonDown += GridSplitter_MouseLeftButtonDown;
				((UIElement)gridSplitter2).MouseLeftButtonUp += GridSplitter_MouseLeftButtonUp;
				list2.Add((UIElement)(object)gridSplitter2);
			}
		}
		for (int num = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Count / 2 - 1; num > dataTable.Count - 1; num--)
		{
			List<UIElement> list3 = new List<UIElement>();
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
			{
				int num2 = (int)((DependencyObject)item).GetValue(Grid.ColumnProperty);
				if (num2 == num * 2 || num2 == num * 2 + 1)
				{
					list3.Add(item);
				}
			}
			foreach (UIElement item2 in list3)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children).Remove(item2);
			}
			((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Remove(((IEnumerable<ColumnDefinition>)_tableGrid.ColumnDefinitions).LastOrDefault());
			((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Remove(((IEnumerable<ColumnDefinition>)_tableGrid.ColumnDefinitions).LastOrDefault());
		}
		if (dataTable.Count != 0)
		{
			for (int k = ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Count / 2; k < dataTable[0].Count; k++)
			{
				RowDefinitionCollection rowDefinitions = _tableGrid.RowDefinitions;
				RowDefinition val6 = new RowDefinition();
				val6.Height = new GridLength(dataTableSimpleData.RowHeights[k]);
				((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions).Add(val6);
				RowDefinitionCollection rowDefinitions2 = _tableGrid.RowDefinitions;
				RowDefinition val7 = new RowDefinition();
				val7.Height = new GridLength(1.0, (GridUnitType)1);
				((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions2).Add(val7);
				for (int l = 0; l < ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Count / 2; l++)
				{
					SimpleRichTextControlWrapper simpleRichTextControlWrapper3 = new SimpleRichTextControlWrapper(flag || ViewModel.UserEditable);
					((FrameworkElement)simpleRichTextControlWrapper3).Margin = new Thickness(0.0);
					SimpleRichTextControlWrapper simpleRichTextControlWrapper4 = simpleRichTextControlWrapper3;
					((FrameworkElement)simpleRichTextControlWrapper4).DataContext = dataTable[l][k];
					((DependencyObject)simpleRichTextControlWrapper4).SetValue(Grid.ColumnProperty, (object)(l * 2));
					((DependencyObject)simpleRichTextControlWrapper4).SetValue(Grid.RowProperty, (object)(k * 2));
					list.Add((UIElement)(object)simpleRichTextControlWrapper4);
				}
				Rectangle val8 = new Rectangle();
				((Shape)val8).Fill = (Brush)(object)(dataTableSimpleData.HideHorizontalGridLines ? Brushes.Transparent : Brushes.Black);
				((FrameworkElement)val8).Tag = GridLineDirection.Horizontal;
				Rectangle val9 = val8;
				((DependencyObject)val9).SetValue(Grid.ColumnSpanProperty, (object)int.MaxValue);
				((DependencyObject)val9).SetValue(Grid.RowProperty, (object)(k * 2 + 1));
				list.Add((UIElement)(object)val9);
				if (flag || ViewModel.UserEditable)
				{
					GridSplitter gridSplitter3 = new GridSplitter();
					((FrameworkElement)gridSplitter3).VerticalAlignment = (VerticalAlignment)2;
					((FrameworkElement)gridSplitter3).HorizontalAlignment = (HorizontalAlignment)3;
					((FrameworkElement)gridSplitter3).Height = 5.0;
					((FrameworkElement)gridSplitter3).Margin = new Thickness(0.0, 0.0, 0.0, -3.0);
					((UIElement)gridSplitter3).Opacity = 0.0;
					Color val10 = default;
					val10.A = 128;
					val10.R = 128;
					val10.G = byte.MaxValue;
					val10.B = 0;
					((Control)gridSplitter3).Background = (Brush)new SolidColorBrush(val10);
					GridSplitter gridSplitter4 = gridSplitter3;
					((DependencyObject)gridSplitter4).SetValue(Grid.ColumnSpanProperty, (object)int.MaxValue);
					((DependencyObject)gridSplitter4).SetValue(Grid.RowProperty, (object)(k * 2));
					((DependencyObject)gridSplitter4).SetValue(Canvas.ZIndexProperty, (object)99);
					((UIElement)gridSplitter4).MouseLeftButtonDown += GridSplitter_MouseLeftButtonDown;
					((UIElement)gridSplitter4).MouseLeftButtonUp += GridSplitter_MouseLeftButtonUp;
					list2.Add((UIElement)(object)gridSplitter4);
				}
			}
			for (int num3 = ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Count / 2 - 1; num3 > dataTable[0].Count - 1; num3--)
			{
				List<UIElement> list4 = new List<UIElement>();
				foreach (UIElement item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
				{
					int num4 = (int)((DependencyObject)item3).GetValue(Grid.RowProperty);
					if (num4 == num3 * 2 || num4 == num3 * 2 + 1)
					{
						list4.Add(item3);
					}
				}
				foreach (UIElement item4 in list4)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children).Remove(item4);
				}
				((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Remove(((IEnumerable<RowDefinition>)_tableGrid.RowDefinitions).LastOrDefault());
				((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Remove(((IEnumerable<RowDefinition>)_tableGrid.RowDefinitions).LastOrDefault());
			}
		}
		foreach (UIElement item5 in list.Concat(list2))
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children).Add(item5);
		}
		((UIElement)_loadingMessageBoarder).Visibility = (Visibility)1;
	}

	private void GridSplitter_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void GridSplitter_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).DataContext is DataTableSimpleData dataTableSimpleData)
		{
			GridSplitter gridSplitter = (GridSplitter)sender;
			if ((int)((FrameworkElement)gridSplitter).HorizontalAlignment == 2)
			{
				int num = (int)((DependencyObject)gridSplitter).GetValue(Grid.ColumnProperty);
				int columnIndex = num / 2;
				GridLength width = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions)[num].Width;
				dataTableSimpleData.UpdateColumnWidths(columnIndex, width.Value);
			}
			else
			{
				int num2 = (int)((DependencyObject)gridSplitter).GetValue(Grid.RowProperty);
				int row = num2 / 2;
				GridLength height = ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions)[num2].Height;
				dataTableSimpleData.UpdateRowHeight(row, height.Value);
			}
		}
	}

	private bool IsControlEditMode()
	{
		return VisualTreeWalker.FindAncestorOfType<ActivityEditorSlideView>((DependencyObject)(object)this) != null;
	}

	public void SetMode(bool editMode)
	{
		if (editMode)
		{
			VisualStateManager.GoToState((Control)(object)this, "EditMode", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ViewMode", false);
		}
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
		{
			if (item is SimpleRichTextControlWrapper)
			{
				SimpleRichTextControlWrapper simpleRichTextControlWrapper = (SimpleRichTextControlWrapper)(object)item;
				simpleRichTextControlWrapper.Control.SetMode(editMode);
			}
		}
	}

	private void AddRowButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is DataTableSimpleData dataTableSimpleData)
		{
			dataTableSimpleData.AddRow();
		}
	}

	private void AddColumnButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is DataTableSimpleData dataTableSimpleData)
		{
			dataTableSimpleData.AddColumn();
		}
	}

	private void DeleteRowButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is DataTableSimpleData dataTableSimpleData)
		{
			dataTableSimpleData.DeleteRow();
		}
	}

	private void DeleteColumnButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is DataTableSimpleData dataTableSimpleData)
		{
			dataTableSimpleData.DeleteColumn();
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(SimpleDataChangedEventManager))
		{
			UpdateDataTableView();
		}
		return true;
	}

	[DebuggerNonUserCode]
	static SimpleDataTableControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
