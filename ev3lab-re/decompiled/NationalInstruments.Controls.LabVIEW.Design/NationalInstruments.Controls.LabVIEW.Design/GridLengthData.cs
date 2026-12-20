using System.ComponentModel;
using System.Windows;

namespace NationalInstruments.Controls.LabVIEW.Design;

public sealed class GridLengthData : INotifyPropertyChanged
{
	private GridUnitType _unitType;

	private double _value;

	public GridUnitType GridUnitType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _unitType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (_unitType != value)
			{
				_unitType = value;
				OnPropertyChanged(new PropertyChangedEventArgs("GridUnitType"));
			}
		}
	}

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
				OnPropertyChanged(new PropertyChangedEventArgs("Value"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void InitFromGridLength(GridLength source)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		GridUnitType = source.GridUnitType;
		Value = source.Value;
	}

	private void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		PropertyChanged?.Invoke(this, e);
	}

	public GridLength CreateGridLength()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new GridLength(Value, GridUnitType);
	}
}
