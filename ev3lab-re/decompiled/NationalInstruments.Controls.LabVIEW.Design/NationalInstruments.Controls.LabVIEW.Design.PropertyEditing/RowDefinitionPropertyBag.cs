using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public sealed class RowDefinitionPropertyBag : INotifyPropertyChanged
{
	private GridLength _height;

	private double _maxHeight;

	private double _minHeight;

	public GridLength Height
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _height;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (_height != value)
			{
				_height = value;
				OnPropertyChanged(new PropertyChangedEventArgs("Height"));
			}
		}
	}

	public double MinHeight
	{
		get
		{
			return _minHeight;
		}
		set
		{
			if (_minHeight != value)
			{
				_minHeight = value;
				OnPropertyChanged(new PropertyChangedEventArgs("MinHeight"));
			}
		}
	}

	public double MaxHeight
	{
		get
		{
			return _maxHeight;
		}
		set
		{
			if (_maxHeight != value)
			{
				_maxHeight = value;
				OnPropertyChanged(new PropertyChangedEventArgs("MaxHeight"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public RowDefinitionPropertyBag()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Height = new GridLength(1.0, (GridUnitType)2);
		MinHeight = 0.0;
		MaxHeight = double.PositiveInfinity;
	}

	public static RowDefinitionPropertyBag FromRowDefinition(RowDefinition rd)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RowDefinitionPropertyBag rowDefinitionPropertyBag = new RowDefinitionPropertyBag();
		rowDefinitionPropertyBag.Height = rd.Height;
		rowDefinitionPropertyBag.MinHeight = rd.MinHeight;
		rowDefinitionPropertyBag.MaxHeight = rd.MaxHeight;
		return rowDefinitionPropertyBag;
	}

	public RowDefinition CreateRowDefinition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RowDefinition val = new RowDefinition();
		val.Height = Height;
		val.MinHeight = MinHeight;
		val.MaxHeight = MaxHeight;
		return val;
	}

	private void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		PropertyChanged?.Invoke(this, e);
	}
}
