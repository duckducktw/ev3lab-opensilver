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
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimplePlainDataTableControl : UserControl, ISimpleControl, IWeakEventListener
{
	private enum GridLineDirection
	{
		Horizontal,
		Vertical
	}

	public static readonly DependencyProperty HideHorizontalGridLinesProperty = DependencyProperty.Register("HideHorizontalGridLines", typeof(bool), typeof(SimplePlainDataTableControl), new PropertyMetadata((PropertyChangedCallback)HideHorizontalGridLinesChanged));

	public static readonly DependencyProperty HideVerticalGridLinesProperty = DependencyProperty.Register("HideVerticalGridLines", typeof(bool), typeof(SimplePlainDataTableControl), new PropertyMetadata((PropertyChangedCallback)HideVerticalGridLinesChanged));








	public SimplePlainDataTableControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).DataContextChanged += SimplePlainDataTableControl_DataContextChanged;
		((FrameworkElement)this).SetBinding(HideHorizontalGridLinesProperty, new Binding("HideHorizontalGridLines"));
		((FrameworkElement)this).SetBinding(HideVerticalGridLinesProperty, new Binding("HideVerticalGridLines"));
	}

	public static void HideHorizontalGridLinesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SimplePlainDataTableControl simplePlainDataTableControl = (SimplePlainDataTableControl)(object)d;
		if (e.NewValue != null)
		{
			if ((bool)e.NewValue)
			{
				simplePlainDataTableControl.HideGridLines(GridLineDirection.Horizontal);
			}
			else
			{
				simplePlainDataTableControl.ShowGridLines(GridLineDirection.Horizontal);
			}
		}
	}

	public static void HideVerticalGridLinesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SimplePlainDataTableControl simplePlainDataTableControl = (SimplePlainDataTableControl)(object)d;
		if (e.NewValue != null)
		{
			if ((bool)e.NewValue)
			{
				simplePlainDataTableControl.HideGridLines(GridLineDirection.Vertical);
			}
			else
			{
				simplePlainDataTableControl.ShowGridLines(GridLineDirection.Vertical);
			}
		}
	}

	private void ShowGridLines(GridLineDirection gridLineDirection)
	{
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
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
		{
			Rectangle val = (Rectangle)(object)((item is Rectangle) ? item : null);
			if (val != null && ((FrameworkElement)val).Tag is GridLineDirection && gridLineDirection == (GridLineDirection)((FrameworkElement)val).Tag)
			{
				((Shape)val).Fill = (Brush)(object)Brushes.Transparent;
			}
		}
	}

	public void SimplePlainDataTableControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			UpdateDataTableView();
			WeakEventManagerBase<ISimpleDataChanged, SimpleDataChangedEventManager>.AddListener((PlainDataTableSimpleData)((FrameworkElement)this).DataContext, this);
		}
	}

	private void UpdateDataTableView()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected Obj, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected Obj, but got Unknown
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Expected Obj, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected Obj, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Expected Obj, but got Unknown
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Expected Obj, but got Unknown
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Expected Obj, but got Unknown
		if (!(((FrameworkElement)this).DataContext is PlainDataTableSimpleData { DataTable: var dataTable } plainDataTableSimpleData))
		{
			return;
		}
		List<UIElement> list = new List<UIElement>();
		for (int i = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Count / 2; i < dataTable.Count; i++)
		{
			ColumnDefinitionCollection columnDefinitions = _tableGrid.ColumnDefinitions;
			ColumnDefinition val = new ColumnDefinition();
			val.Width = new GridLength(plainDataTableSimpleData.ColumnWidths[i]);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions).Add(val);
			ColumnDefinitionCollection columnDefinitions2 = _tableGrid.ColumnDefinitions;
			ColumnDefinition val2 = new ColumnDefinition();
			val2.Width = new GridLength(4.0, (GridUnitType)1);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions2).Add(val2);
			for (int j = 0; j < ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Count / 2; j++)
			{
				UserControl val3;
				if (IsControlEditMode())
				{
					DataTableCellEditControl dataTableCellEditControl = new DataTableCellEditControl();
					((FrameworkElement)dataTableCellEditControl).Margin = new Thickness(1.0);
					val3 = (UserControl)(object)dataTableCellEditControl;
				}
				else
				{
					DataTableCellViewControl dataTableCellViewControl = new DataTableCellViewControl();
					((FrameworkElement)dataTableCellViewControl).Margin = new Thickness(1.0);
					val3 = (UserControl)(object)dataTableCellViewControl;
				}
				((FrameworkElement)val3).DataContext = dataTable[i][j];
				((DependencyObject)val3).SetValue(Grid.ColumnProperty, (object)(i * 2));
				((DependencyObject)val3).SetValue(Grid.RowProperty, (object)(j * 2));
				list.Add((UIElement)(object)val3);
			}
			Rectangle val4 = new Rectangle();
			((Shape)val4).Fill = (Brush)(object)(plainDataTableSimpleData.HideHorizontalGridLines ? Brushes.Transparent : Brushes.Black);
			((FrameworkElement)val4).Tag = GridLineDirection.Horizontal;
			Rectangle val5 = val4;
			((DependencyObject)val5).SetValue(Grid.ColumnProperty, (object)(i * 2 + 1));
			((DependencyObject)val5).SetValue(Grid.RowSpanProperty, (object)int.MaxValue);
			list.Add((UIElement)(object)val5);
			if (IsControlEditMode())
			{
				Rectangle val6 = new Rectangle();
				((Shape)val6).Fill = (Brush)(object)Brushes.DarkGray;
				((FrameworkElement)val6).Width = 4.0;
				((UIElement)val6).IsHitTestVisible = false;
				Rectangle val7 = val6;
				((DependencyObject)val7).SetValue(Grid.ColumnProperty, (object)(i * 2 + 1));
				((DependencyObject)val7).SetValue(Grid.RowProperty, (object)0);
				list.Add((UIElement)(object)val7);
				GridSplitter gridSplitter = new GridSplitter();
				((FrameworkElement)gridSplitter).VerticalAlignment = (VerticalAlignment)3;
				((FrameworkElement)gridSplitter).HorizontalAlignment = (HorizontalAlignment)2;
				((FrameworkElement)gridSplitter).Width = 4.0;
				((FrameworkElement)gridSplitter).Margin = new Thickness(0.0, 0.0, -4.0, 0.0);
				((UIElement)gridSplitter).Opacity = 0.0;
				GridSplitter gridSplitter2 = gridSplitter;
				((DependencyObject)gridSplitter2).SetValue(Grid.ColumnProperty, (object)(i * 2));
				((DependencyObject)gridSplitter2).SetValue(Grid.RowProperty, (object)0);
				((UIElement)gridSplitter2).MouseLeftButtonUp += GridSplitter_MouseLeftButtonUp;
				list.Add((UIElement)(object)gridSplitter2);
			}
		}
		for (int num = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Count / 2 - 1; num > dataTable.Count - 1; num--)
		{
			List<UIElement> list2 = new List<UIElement>();
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
			{
				int num2 = (int)((DependencyObject)item).GetValue(Grid.ColumnProperty);
				if (num2 == num * 2 || num2 == num * 2 + 1)
				{
					list2.Add(item);
				}
			}
			foreach (UIElement item2 in list2)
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
				RowDefinition val8 = new RowDefinition();
				val8.Height = new GridLength(plainDataTableSimpleData.RowHeights[k]);
				((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions).Add(val8);
				RowDefinitionCollection rowDefinitions2 = _tableGrid.RowDefinitions;
				RowDefinition val9 = new RowDefinition();
				val9.Height = new GridLength(4.0, (GridUnitType)1);
				((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions2).Add(val9);
				for (int l = 0; l < ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions).Count / 2; l++)
				{
					UserControl val10;
					if (IsControlEditMode())
					{
						DataTableCellEditControl dataTableCellEditControl2 = new DataTableCellEditControl();
						((FrameworkElement)dataTableCellEditControl2).Margin = new Thickness(1.0);
						val10 = (UserControl)(object)dataTableCellEditControl2;
					}
					else
					{
						DataTableCellViewControl dataTableCellViewControl2 = new DataTableCellViewControl();
						((FrameworkElement)dataTableCellViewControl2).Margin = new Thickness(1.0);
						val10 = (UserControl)(object)dataTableCellViewControl2;
					}
					((FrameworkElement)val10).DataContext = dataTable[l][k];
					((DependencyObject)val10).SetValue(Grid.ColumnProperty, (object)(l * 2));
					((DependencyObject)val10).SetValue(Grid.RowProperty, (object)(k * 2));
					list.Add((UIElement)(object)val10);
				}
				Rectangle val11 = new Rectangle();
				((Shape)val11).Fill = (Brush)(object)(plainDataTableSimpleData.HideVerticalGridLines ? Brushes.Transparent : Brushes.Black);
				((FrameworkElement)val11).Tag = GridLineDirection.Vertical;
				Rectangle val12 = val11;
				((DependencyObject)val12).SetValue(Grid.ColumnSpanProperty, (object)int.MaxValue);
				((DependencyObject)val12).SetValue(Grid.RowProperty, (object)(k * 2 + 1));
				list.Add((UIElement)(object)val12);
				if (IsControlEditMode())
				{
					Rectangle val13 = new Rectangle();
					((Shape)val13).Fill = (Brush)(object)Brushes.DarkGray;
					((FrameworkElement)val13).Height = 4.0;
					((UIElement)val13).IsHitTestVisible = false;
					Rectangle val14 = val13;
					((DependencyObject)val14).SetValue(Grid.ColumnProperty, (object)0);
					((DependencyObject)val14).SetValue(Grid.RowProperty, (object)(k * 2 + 1));
					list.Add((UIElement)(object)val14);
					GridSplitter gridSplitter3 = new GridSplitter();
					((FrameworkElement)gridSplitter3).VerticalAlignment = (VerticalAlignment)2;
					((FrameworkElement)gridSplitter3).HorizontalAlignment = (HorizontalAlignment)3;
					((FrameworkElement)gridSplitter3).Height = 4.0;
					((FrameworkElement)gridSplitter3).Margin = new Thickness(0.0, 0.0, 0.0, -4.0);
					((UIElement)gridSplitter3).Opacity = 0.0;
					GridSplitter gridSplitter4 = gridSplitter3;
					((DependencyObject)gridSplitter4).SetValue(Grid.ColumnProperty, (object)0);
					((DependencyObject)gridSplitter4).SetValue(Grid.RowProperty, (object)(k * 2));
					((UIElement)gridSplitter4).MouseLeftButtonUp += GridSplitter_MouseLeftButtonUp;
					list.Add((UIElement)(object)gridSplitter4);
				}
			}
			for (int num3 = ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Count / 2 - 1; num3 > dataTable[0].Count - 1; num3--)
			{
				List<UIElement> list3 = new List<UIElement>();
				foreach (UIElement item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children)
				{
					int num4 = (int)((DependencyObject)item3).GetValue(Grid.RowProperty);
					if (num4 == num3 * 2 || num4 == num3 * 2 + 1)
					{
						list3.Add(item3);
					}
				}
				foreach (UIElement item4 in list3)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children).Remove(item4);
				}
				((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Remove(((IEnumerable<RowDefinition>)_tableGrid.RowDefinitions).LastOrDefault());
				((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions).Remove(((IEnumerable<RowDefinition>)_tableGrid.RowDefinitions).LastOrDefault());
			}
		}
		foreach (UIElement item5 in list)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_tableGrid).Children).Add(item5);
		}
	}

	private void GridSplitter_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)this).DataContext is PlainDataTableSimpleData plainDataTableSimpleData)
		{
			GridSplitter gridSplitter = (GridSplitter)sender;
			if ((int)((FrameworkElement)gridSplitter).HorizontalAlignment == 2)
			{
				int num = (int)((DependencyObject)gridSplitter).GetValue(Grid.ColumnProperty);
				int columnIndex = num / 2;
				GridLength width = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_tableGrid.ColumnDefinitions)[num].Width;
				plainDataTableSimpleData.UpdateColumnWidths(columnIndex, width.Value);
			}
			else
			{
				int num2 = (int)((DependencyObject)gridSplitter).GetValue(Grid.RowProperty);
				int row = num2 / 2;
				GridLength height = ((PresentationFrameworkCollection<RowDefinition>)(object)_tableGrid.RowDefinitions)[num2].Height;
				plainDataTableSimpleData.UpdateRowHeight(row, height.Value);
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
	}

	private void AddRowButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is PlainDataTableSimpleData plainDataTableSimpleData)
		{
			plainDataTableSimpleData.AddRow();
		}
	}

	private void AddColumnButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is PlainDataTableSimpleData plainDataTableSimpleData)
		{
			plainDataTableSimpleData.AddColumn();
		}
	}

	private void DeleteRowButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is PlainDataTableSimpleData plainDataTableSimpleData)
		{
			plainDataTableSimpleData.DeleteRow();
		}
	}

	private void DeleteColumnButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)(Button)sender).DataContext is PlainDataTableSimpleData plainDataTableSimpleData)
		{
			plainDataTableSimpleData.DeleteColumn();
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
	static SimplePlainDataTableControl()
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
