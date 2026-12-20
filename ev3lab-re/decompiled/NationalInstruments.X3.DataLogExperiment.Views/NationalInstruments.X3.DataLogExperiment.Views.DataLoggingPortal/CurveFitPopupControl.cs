using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class CurveFitPopupControl : UserControl, IPopupControl<string>, INotifyPropertyChanged
{
	private CurveFitControl _curveFitControl;

	private bool _isInitializing;

	private string _controlValue;




	public string ControlValue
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

	public CurveFitPopupControl(CurveFitControl curveFitControl)
	{
		InitializeComponent();
		_curveFitControl = curveFitControl;
		_isInitializing = true;
		((Selector)CurveFitsListBox).SelectedIndex = CreateCurveFitIndex(_curveFitControl.CurveFit);
		_isInitializing = false;
	}

	private void CurveFitsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!_isInitializing)
		{
			_ = (ListBox)sender;
			if (e.AddedItems.Count > 0)
			{
				ControlValue = (string)((ContentControl)(ListBoxItem)e.AddedItems[0]).Content;
			}
			((X3PopupOverlay)(object)((FrameworkElement)this).Parent).ClosePopup();
		}
	}

	private int CreateCurveFitIndex(string curveFitString)
	{
		if (curveFitString == Datalogging.CurveFit1stOrderText)
		{
			return 1;
		}
		if (curveFitString == Datalogging.CurveFit2ndOrderText)
		{
			return 2;
		}
		if (curveFitString == Datalogging.CurveFit3rdOrderText)
		{
			return 3;
		}
		return 0;
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
