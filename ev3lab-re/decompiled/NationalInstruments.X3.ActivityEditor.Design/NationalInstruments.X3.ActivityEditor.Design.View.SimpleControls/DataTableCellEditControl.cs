using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class DataTableCellEditControl : UserControl
{



	private void DataTableCellEditControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			ChangeCellVisual();
		}
	}

	public DataTableCellEditControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).DataContextChanged += DataTableCellEditControl_DataContextChanged;
		((FrameworkElement)this).Loaded += DataTableCellControl_Loaded;
	}

	private void DataTableCellControl_Loaded(object sender, RoutedEventArgs e)
	{
		ChangeCellVisual();
	}

	private void ChangeCellVisual()
	{
		if (((FrameworkElement)this).DataContext is PlainDataTableCell plainDataTableCell)
		{
			switch (plainDataTableCell.DataTableCellType)
			{
			case DataTableCellType.String:
			case DataTableCellType.TopLabel:
			case DataTableCellType.SideLabel:
				((UIElement)_stringGrid).Visibility = (Visibility)0;
				break;
			default:
				((UIElement)_stringGrid).Visibility = (Visibility)1;
				break;
			}
		}
	}

}
