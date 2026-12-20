using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class ColorPicker : UserControl
{
	public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(SolidColorBrush), typeof(ColorPicker), new PropertyMetadata((PropertyChangedCallback)OnSelectedColorChanged));












	public SolidColorBrush SelectedColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (SolidColorBrush)((DependencyObject)this).GetValue(SelectedColorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedColorProperty, (object)value);
		}
	}

	private static void OnSelectedColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ColorPicker colorPicker = (ColorPicker)(object)sender;
		SolidColorBrush val = (SolidColorBrush)args.NewValue;
		switch (((object)val.Color/*cast due to constrained. prefix*/).ToString())
		{
		case "#FFFF0000":
			((ToggleButton)colorPicker.RedRadioButton).IsChecked = true;
			break;
		case "#FFFFA500":
			((ToggleButton)colorPicker.OrangeRadioButton).IsChecked = true;
			break;
		case "#FFFFFF00":
			((ToggleButton)colorPicker.YellowRadioButton).IsChecked = true;
			break;
		case "#FF00FF00":
			((ToggleButton)colorPicker.GreenRadioButton).IsChecked = true;
			break;
		case "#FF0000FF":
			((ToggleButton)colorPicker.BlueRadioButton).IsChecked = true;
			break;
		case "#FF800080":
			((ToggleButton)colorPicker.PurpleRadioButton).IsChecked = true;
			break;
		case "#FFFF69B4S":
			((ToggleButton)colorPicker.HotPinkRadioButton).IsChecked = true;
			break;
		case "#FF000000":
			((ToggleButton)colorPicker.BlackRadioButton).IsChecked = true;
			break;
		case "#FFFFFFFF":
			((ToggleButton)colorPicker.WhiteRadioButton).IsChecked = true;
			break;
		}
	}

	public ColorPicker()
	{
		InitializeComponent();
	}

	private void RadioButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		RadioButton val = (RadioButton)sender;
		SelectedColor = (SolidColorBrush)((Control)val).Background;
	}

	[DebuggerNonUserCode]
	static ColorPicker()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
