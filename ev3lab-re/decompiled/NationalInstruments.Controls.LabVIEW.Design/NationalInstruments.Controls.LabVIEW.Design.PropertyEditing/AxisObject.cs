using System.ComponentModel;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class AxisObject : INotifyPropertyChanged
{
	private string _name;

	private DoubleAxis _axis;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (_name != value)
			{
				_name = value;
				RaisePropertyChanged("Name");
			}
		}
	}

	public DoubleAxis Axis
	{
		get
		{
			return _axis;
		}
		set
		{
			if (_axis != value)
			{
				_axis = value;
				RaisePropertyChanged("Axis");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AxisObject(DoubleAxis axis)
	{
		Name = axis.Label as string;
		Axis = axis;
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
