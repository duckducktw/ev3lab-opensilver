using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.X3.DataLogExperiment.DataServices;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class DataTableRowListBox : ListBox
{
	public static readonly DependencyProperty FocusBorderBrushProperty = DependencyProperty.Register("FocusBorderBrush", typeof(SolidColorBrush), typeof(DataTableRowListBox), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)150, byte.MaxValue))));

	public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.Register("HoverBackground", typeof(SolidColorBrush), typeof(DataTableRowListBox), new PropertyMetadata((object)new SolidColorBrush(Color.FromArgb((byte)51, byte.MaxValue, byte.MaxValue, byte.MaxValue))));

	public SolidColorBrush FocusBorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (SolidColorBrush)((DependencyObject)this).GetValue(FocusBorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FocusBorderBrushProperty, (object)value);
		}
	}

	public SolidColorBrush HoverBackground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (SolidColorBrush)((DependencyObject)this).GetValue(HoverBackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HoverBackgroundProperty, (object)value);
		}
	}

	public DataTableRowListBox()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)this).GotFocus += OnFocus;
		((UIElement)this).MouseEnter += OnHover;
		((UIElement)this).LostFocus += OnUnfocus;
		((UIElement)this).MouseLeave += OnUnhover;
		((Control)this).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		((Control)this).BorderBrush = (Brush)new SolidColorBrush(Colors.Transparent);
		((Control)this).BorderThickness = new Thickness(2.0);
	}

	public void OnFocus(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ListBox val = (ListBox)sender;
		((Control)this).BorderBrush = (Brush)(object)FocusBorderBrush;
		if (val.SelectedItems.Count > 0)
		{
			DataPointViewModel dataPointViewModel = (DataPointViewModel)val.SelectedItems[0];
			DatalogDataSet datalogDataSet = dataPointViewModel.Point.DatalogDataSet;
			if (datalogDataSet != null && !datalogDataSet.IsSelected)
			{
				DataLogExperimentDataService dataService = ((DataTableDataSet)((FrameworkElement)this).DataContext).ViewModel.DatalogExperimentViewModel.DataService;
				dataService.SetDataSetSelection(datalogDataSet.ID);
			}
		}
	}

	public void OnUnfocus(object sender, EventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (sender is DataSetPropertiesGrid dataSetPropertiesGrid && !((DataTableDataSet)((FrameworkElement)dataSetPropertiesGrid).DataContext).ViewModel.IsSelected)
		{
			((Control)this).BorderBrush = (Brush)new SolidColorBrush(Colors.Transparent);
		}
	}

	public void OnHover(object sender, EventArgs e)
	{
		((Control)this).Background = (Brush)(object)HoverBackground;
	}

	public void OnUnhover(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		((Control)this).Background = (Brush)new SolidColorBrush(Colors.Transparent);
	}

	static DataTableRowListBox()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
	}
}
