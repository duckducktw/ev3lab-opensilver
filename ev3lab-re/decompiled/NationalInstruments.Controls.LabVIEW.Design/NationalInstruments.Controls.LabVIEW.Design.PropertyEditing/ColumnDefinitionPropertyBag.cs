using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public sealed class ColumnDefinitionPropertyBag : INotifyPropertyChanged
{
	private GridLength _width;

	private double _maxWidth;

	private double _minWidth;

	public GridLength Width
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _width;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (_width != value)
			{
				_width = value;
				OnPropertyChanged(new PropertyChangedEventArgs("Width"));
			}
		}
	}

	public double MinWidth
	{
		get
		{
			return _minWidth;
		}
		set
		{
			if (_minWidth != value)
			{
				_minWidth = value;
				OnPropertyChanged(new PropertyChangedEventArgs("MinWidth"));
			}
		}
	}

	public double MaxWidth
	{
		get
		{
			return _maxWidth;
		}
		set
		{
			if (_maxWidth != value)
			{
				_maxWidth = value;
				OnPropertyChanged(new PropertyChangedEventArgs("MaxWidth"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ColumnDefinitionPropertyBag()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Width = new GridLength(1.0, (GridUnitType)2);
		MinWidth = 0.0;
		MaxWidth = double.PositiveInfinity;
	}

	public static ColumnDefinitionPropertyBag CreateFromColumnDefinition(ColumnDefinition cd)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinitionPropertyBag columnDefinitionPropertyBag = new ColumnDefinitionPropertyBag();
		columnDefinitionPropertyBag.Width = cd.Width;
		columnDefinitionPropertyBag.MinWidth = cd.MinWidth;
		columnDefinitionPropertyBag.MaxWidth = cd.MaxWidth;
		return columnDefinitionPropertyBag;
	}

	public ColumnDefinition CreateColumnDefinition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinition val = new ColumnDefinition();
		val.Width = Width;
		val.MinWidth = MinWidth;
		val.MaxWidth = MaxWidth;
		return val;
	}

	private void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		PropertyChanged?.Invoke(this, e);
	}
}
