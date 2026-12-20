using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View.Popup;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class MultiTerminalExample : UserControl, IPopupControl<Dictionary<string, string>>, INotifyPropertyChanged
{
	public const string Identifier = "MultiTerminalExample";

	public const string ControlValuePropertyName = "ControlValue";

	private Dictionary<string, string> _controlValue;



	public Dictionary<string, string> ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (value != _controlValue)
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public MultiTerminalExample()
	{
		InitializeComponent();
	}

	protected void NotifyPropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}

}
