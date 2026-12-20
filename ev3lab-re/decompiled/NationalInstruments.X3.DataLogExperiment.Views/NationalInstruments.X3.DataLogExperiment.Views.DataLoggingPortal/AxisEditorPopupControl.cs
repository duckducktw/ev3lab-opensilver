using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class AxisEditorPopupControl : UserControl, IPopupControl<MiniAxisControlInfo>, INotifyPropertyChanged
{
	private AxisEditorControl _axisEditorControl;

	private MiniAxisControlInfo _controlValue;






	public MiniAxisControlInfo ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (_controlValue != value)
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AxisEditorPopupControl(AxisEditorControl axisEditorControl)
	{
		InitializeComponent();
		_axisEditorControl = axisEditorControl;
		((ItemsControl)MiniAxesListBox).ItemsSource = _axisEditorControl.MiniAxes;
		MiniAxisControlInfo miniAxisControlInfo = _axisEditorControl.MiniAxes.Where((MiniAxisControlInfo x) => x.IsSelected).SingleOrDefault();
		if (miniAxisControlInfo != null)
		{
			((Selector)MiniAxesListBox).SelectedItem = miniAxisControlInfo;
		}
	}

	private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void OKButton_Click(object sender, RoutedEventArgs e)
	{
		if (((Selector)MiniAxesListBox).SelectedItem != null)
		{
			ControlValue = (MiniAxisControlInfo)((Selector)MiniAxesListBox).SelectedItem;
		}
		((X3PopupOverlay)(object)((FrameworkElement)this).Parent).ClosePopup();
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		((X3PopupOverlay)(object)((FrameworkElement)this).Parent).ClosePopup();
	}

	private void MiniAxesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (ListBox)sender;
		foreach (object removedItem in e.RemovedItems)
		{
			((MiniAxisControlInfo)removedItem).IsSelected = false;
		}
		foreach (object addedItem in e.AddedItems)
		{
			((MiniAxisControlInfo)addedItem).IsSelected = true;
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
