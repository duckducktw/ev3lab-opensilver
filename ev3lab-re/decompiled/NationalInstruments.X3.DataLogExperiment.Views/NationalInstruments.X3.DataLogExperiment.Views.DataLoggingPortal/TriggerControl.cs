using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class TriggerControl : UserControl, INotifyPropertyChanged
{
	public const string ValuePropertyName = "Value";

	public const string TabPositionPropertyName = "TabPosition";

	public const string ColorPropertyName = "Color";

	private Thickness _tabRectMargin = new Thickness(43.0, 0.0, 0.0, 0.0);

	private Thickness _triggerAxisValueTextboxBorderMargin = new Thickness(52.0, 3.0, 0.0, 0.0);

	private Thickness _triggerValueTextboxMargin = new Thickness(52.0, 1.0, 0.0, 7.0);

	private double _value;

	private double _tabPosition;

	private SolidColorBrush _color;













	public double Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (value != _value)
			{
				_value = value;
				TriggerValueTextBox.Text = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", value);
				NotifyPropertyChanged("Value");
			}
		}
	}

	public double TabPosition
	{
		get
		{
			return _tabPosition;
		}
		set
		{
			if (value != _tabPosition)
			{
				_tabPosition = value;
				SetTabPosition(value);
				NotifyPropertyChanged("Value");
			}
		}
	}

	public SolidColorBrush Color
	{
		get
		{
			return _color;
		}
		set
		{
			if (value != _color)
			{
				_color = value;
				((Shape)TabRect).Fill = (Brush)(object)value;
				((Shape)LineRect).Fill = (Brush)(object)value;
				((Shape)TriggerOuterEllipse).Fill = (Brush)(object)value;
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TriggerControl()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		_value = 0.0;
	}

	private void SetTabPosition(double index)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		double num = index * 40.0;
		((FrameworkElement)TabRect).Margin = new Thickness(_tabRectMargin.Left + num, _tabRectMargin.Top, _tabRectMargin.Right, _tabRectMargin.Bottom);
		((FrameworkElement)TriggerAxisValueTextBoxBorder).Margin = new Thickness(_triggerAxisValueTextboxBorderMargin.Left + num, _triggerAxisValueTextboxBorderMargin.Top, _triggerAxisValueTextboxBorderMargin.Right, _triggerAxisValueTextboxBorderMargin.Bottom);
		((FrameworkElement)TriggerValueTextBox).Margin = new Thickness(_triggerValueTextboxMargin.Left + num, _triggerValueTextboxMargin.Top, _triggerValueTextboxMargin.Right, _triggerValueTextboxMargin.Bottom);
	}

	private void TriggerValueTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			CommitValue();
			((Control)InvisibleFocusTextBox).Focus();
		}
	}

	private void TriggerValueTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		CommitValue();
	}

	private void CommitValue()
	{
		if (ConfiguredValueUtilities.TryParseUserValueString(TriggerValueTextBox.Text, BuiltinDataType.Double, out var value))
		{
			double num = (double)value;
			bool flag = true;
			if (((FrameworkElement)this).DataContext is DatalogVerticalAxisViewModel datalogVerticalAxisViewModel)
			{
				if (((FrameworkElement)this).Name == "Trigger0" && datalogVerticalAxisViewModel.IsTrigger1Enabled)
				{
					flag = num > datalogVerticalAxisViewModel.Trigger1Value;
				}
				if (((FrameworkElement)this).Name == "Trigger1")
				{
					flag = num < datalogVerticalAxisViewModel.Trigger0Value;
				}
				if (num < datalogVerticalAxisViewModel.Range.Minimum || num > datalogVerticalAxisViewModel.Range.Maximum)
				{
					flag = false;
				}
			}
			if (flag)
			{
				Value = num;
				return;
			}
			TriggerValueTextBox.Text = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", Value);
		}
		else
		{
			TriggerValueTextBox.Text = ConfiguredValueUtilities.GetFormattedNumericUserValueString("{0:0.00}", Value);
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
