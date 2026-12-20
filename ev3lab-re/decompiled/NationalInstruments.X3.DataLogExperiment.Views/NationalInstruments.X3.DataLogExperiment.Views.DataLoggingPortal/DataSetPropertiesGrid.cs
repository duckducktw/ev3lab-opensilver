using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class DataSetPropertiesGrid : Grid
{
	private DatalogDataTableControl _dataTable;

	public DataSetPropertiesGrid()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		((UIElement)this).GotFocus += OnFocus;
		((UIElement)this).MouseEnter += OnHover;
		((UIElement)this).LostFocus += OnUnfocus;
		((UIElement)this).MouseLeave += OnUnhover;
	}

	private DataTableRowListBox GetCorrespondingListBox()
	{
		DataTableRowListBox result = null;
		if (_dataTable == null)
		{
			_dataTable = VisualTreeWalker.FindAncestorOfType<DatalogDataTableControl>((DependencyObject)(object)this);
		}
		if (_dataTable != null && ((FrameworkElement)this).DataContext is DataTableDataSet)
		{
			int visibleDataSetsIndexOfDataSetViewModel = _dataTable.GetVisibleDataSetsIndexOfDataSetViewModel(((DataTableDataSet)((FrameworkElement)this).DataContext).ViewModel);
			if (visibleDataSetsIndexOfDataSetViewModel > -1)
			{
				DependencyObject val = _dataTable.PointsItemsControl.ItemContainerGenerator.ContainerFromIndex(visibleDataSetsIndexOfDataSetViewModel);
				ContentPresenter val2 = (ContentPresenter)(object)((val is ContentPresenter) ? val : null);
				if (val2 != null)
				{
					result = VisualTreeWalker.FindVisualChild<DataTableRowListBox>((DependencyObject)(object)val2);
				}
			}
		}
		return result;
	}

	public void OnFocus(object sender, EventArgs e)
	{
		DataTableRowListBox correspondingListBox = GetCorrespondingListBox();
		correspondingListBox?.OnFocus(correspondingListBox, new EventArgs());
	}

	public void OnUnfocus(object sender, EventArgs e)
	{
		GetCorrespondingListBox()?.OnUnfocus(this, new EventArgs());
	}

	private void OnHover(object sender, EventArgs e)
	{
		GetCorrespondingListBox()?.OnHover(this, new EventArgs());
	}

	private void OnUnhover(object sender, EventArgs e)
	{
		GetCorrespondingListBox()?.OnUnhover(this, new EventArgs());
	}
}
