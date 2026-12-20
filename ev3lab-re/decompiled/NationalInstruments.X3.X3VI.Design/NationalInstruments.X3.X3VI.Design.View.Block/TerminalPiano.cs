using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class TerminalPiano : UserControl, IPopupControl<string>, INotifyPropertyChanged
{
	public const string Identifier = "Piano";

	public const double CustomLeftOffset = 15.0;

	public const double CustomTopOffset = -3.0;

	public const PopupPositionAroundOrigin CustomPopupPositionAroundOrigin = PopupPositionAroundOrigin.BottomCenter;

	public const string ControlValueName = "ControlValue";

	private string _controlValue;

	private IEnumerable<UIElement> _keys;





	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				UpdateVisual();
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalPiano()
	{
		InitializeComponent();
		IEnumerable<UIElementCollection> source = from a in VisualTreeWalker.FindVisualChildren<StackPanel>((DependencyObject)(object)Adorner.BodyContent)
			select ((Panel)a).Children;
		_keys = ((IEnumerable<UIElement>)source.ElementAt(0)).Concat((IEnumerable<UIElement>)source.ElementAt(1));
	}

	private void UpdateVisual()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		string text = ConfiguredValueUtilities.TryGetUserValueStringFromSerializedValueString(ControlValue, BuiltinDataType.String);
		((TextBlock)((Border)Adorner.HeaderContent).Child).Text = text ?? string.Empty;
		foreach (ImageToggleButton key in _keys)
		{
			((ToggleButton)key).IsChecked = ControlValue == (string)((FrameworkElement)key).Tag;
		}
	}

	private void Key_Click(object sender, RoutedEventArgs e)
	{
		ImageToggleButton imageToggleButton = (ImageToggleButton)sender;
		string text = (string)((FrameworkElement)imageToggleButton).Tag;
		if (text != ControlValue)
		{
			ControlValue = text;
		}
		((ToggleButton)imageToggleButton).IsChecked = true;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
