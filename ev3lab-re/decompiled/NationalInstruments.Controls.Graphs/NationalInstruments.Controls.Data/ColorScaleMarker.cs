using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.Controls.Data;

public class ColorScaleMarker : INotifyPropertyChanged
{
	private double _value;

	private Color _color;

	private PropertyChangedEventHandler _propertyChanged;

	public double Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (_value != value)
			{
				_value = value;
				RaisePropertyChanged("Value");
			}
		}
	}

	public Color Color
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _color;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (_color != value)
			{
				_color = value;
				RaisePropertyChanged("Color");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Combine(_propertyChanged, value);
		}
		remove
		{
			_propertyChanged = (PropertyChangedEventHandler)Delegate.Remove(_propertyChanged, value);
		}
	}

	public ColorScaleMarker()
	{
	}

	public ColorScaleMarker(double value, Color color)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_value = value;
		_color = color;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Called via Value property, which is called via binding")]
	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChangedEventHandler propertyChanged = _propertyChanged;
		OnPropertyChanged();
		propertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected virtual void OnPropertyChanged()
	{
	}
}
