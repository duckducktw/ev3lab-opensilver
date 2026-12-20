using System.ComponentModel;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class RingValue : INotifyPropertyChanged
{
	private string _name;

	private string _value;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			NotifyPropertyChanged("Name");
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			NotifyPropertyChanged("Value");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public RingValue(string name, string value)
	{
		Name = name;
		Value = value;
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}
}
