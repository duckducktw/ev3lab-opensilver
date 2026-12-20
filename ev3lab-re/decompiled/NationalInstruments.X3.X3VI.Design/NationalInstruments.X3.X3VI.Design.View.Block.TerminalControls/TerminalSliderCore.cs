using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class TerminalSliderCore
{
	internal const string ControlValueName = "ControlValue";

	private float _minValue = -100f;

	private float _maxValue = 100f;

	private float _midpointSnapRadius = 9f;

	private string _controlValue;

	private UserControl MainControl { get; set; }

	private IPopupControl<string> PopupControl { get; set; }

	private Slider Slider { get; set; }

	private TerminalTextBoxCore TextBox { get; set; }

	private Rectangle CenterLine { get; set; }

	private Action<string> NotifyPropertyChanged { get; set; }

	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			string text;
			if (value != null)
			{
				float val = X3Serialization.ParseSingle(value);
				val = Math.Min(Math.Max(val, _minValue), _maxValue);
				text = X3Serialization.Serialize(val);
			}
			else
			{
				text = null;
			}
			if (!(_controlValue == text))
			{
				_controlValue = text;
				UpdateSliderValue();
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public TerminalSliderCore(UserControl mainControl, IPopupControl<string> popupControl, Slider slider, TerminalTextBoxCore textBox, Rectangle centerLine, Action<string> notifyPropertyChanged)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		MainControl = mainControl;
		PopupControl = popupControl;
		Slider = slider;
		TextBox = textBox;
		CenterLine = centerLine;
		NotifyPropertyChanged = notifyPropertyChanged;
		((RangeBase)Slider).ValueChanged += Slider_ValueChanged;
		((UIElement)Slider).MouseLeftButtonUp += Slider_MouseLeftButtonUp;
		TextBox.IPopupParent = PopupControl;
		Slider_ValueChanged(Slider, null);
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TextBox.SetInfoForPopup(point, creator);
		if (creator.BlockTerminalViewModel != null && creator.BlockTerminalViewModel.Attributes != null)
		{
			if (creator.BlockTerminalViewModel.Attributes.ContainsKey("MaxValue") && X3Serialization.TryParseSingle(creator.BlockTerminalViewModel.Attributes["MaxValue"], out var result))
			{
				_maxValue = result;
				((RangeBase)Slider).Maximum = _maxValue;
			}
			if (creator.BlockTerminalViewModel.Attributes.ContainsKey("MinValue") && X3Serialization.TryParseSingle(creator.BlockTerminalViewModel.Attributes["MinValue"], out var result2))
			{
				_minValue = result2;
				((RangeBase)Slider).Minimum = _minValue;
			}
			if (creator.BlockTerminalViewModel.Attributes.ContainsKey("Slider.HideMidpoint") && X3Serialization.TryParseBoolean(creator.BlockTerminalViewModel.Attributes["Slider.HideMidpoint"], out var _))
			{
				_midpointSnapRadius = 0f;
				((UIElement)CenterLine).Visibility = (Visibility)1;
			}
			if (creator.BlockTerminalViewModel.Attributes.ContainsKey("Slider.MidpointSnapRadius") && X3Serialization.TryParseSingle(creator.BlockTerminalViewModel.Attributes["Slider.MidpointSnapRadius"], out var result4))
			{
				_midpointSnapRadius = result4;
			}
		}
	}

	private void UpdateSliderValue()
	{
		((RangeBase)Slider).ValueChanged -= Slider_ValueChanged;
		if (ControlValue != null)
		{
			((RangeBase)Slider).Value = X3Serialization.ParseSingle(ControlValue);
		}
		((RangeBase)Slider).ValueChanged += Slider_ValueChanged;
	}

	private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Slider val = (Slider)sender;
		double num = (_minValue + _maxValue) / 2f;
		int num2 = (int)((RangeBase)val).Value;
		if (Math.Abs((double)num2 - num) <= (double)_midpointSnapRadius)
		{
			((RangeBase)val).Value = num;
		}
		ControlValue = X3Serialization.Serialize(Convert.ToSingle((int)((RangeBase)val).Value));
	}

	private void Slider_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		PopupControlHelpers.ClosePopup(MainControl);
	}
}
