using System;
using System.ComponentModel;
using System.Windows;

namespace NationalInstruments.Controls;

public sealed class BitWrapper : INotifyPropertyChanged
{
	private bool _bitValue;

	private string _positionLabel;

	private bool _readOnly;

	private Thickness _margin;

	public bool BitValue
	{
		get
		{
			return _bitValue;
		}
		set
		{
			if (_bitValue != value)
			{
				_bitValue = value;
				OnPropertyChanged("BitValue");
			}
		}
	}

	public string PositionLabel
	{
		get
		{
			return _positionLabel;
		}
		set
		{
			if (string.Compare(_positionLabel, value, StringComparison.Ordinal) != 0)
			{
				_positionLabel = value;
				OnPropertyChanged("PositionLabel");
			}
		}
	}

	public bool ReadOnly
	{
		get
		{
			return _readOnly;
		}
		set
		{
			if (_readOnly != value)
			{
				_readOnly = value;
				OnPropertyChanged("ReadOnly");
			}
		}
	}

	public Thickness Margin
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _margin;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (_margin != value)
			{
				_margin = value;
				OnPropertyChanged("Margin");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
			PropertyChanged(this, e);
		}
	}
}
