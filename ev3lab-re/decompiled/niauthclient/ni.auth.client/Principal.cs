using System.ComponentModel;
using System.Xml.Serialization;

namespace ni.auth.client;

[XmlType]
public class Principal : INotifyPropertyChanged
{
	private string _Name = "";

	private bool _BuiltIn = false;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (!_Name.Equals(value))
			{
				_Name = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("Name"));
				}
			}
		}
	}

	public ushort ID { get; set; }

	public bool BuiltIn
	{
		get
		{
			return _BuiltIn;
		}
		set
		{
			if (_BuiltIn != value)
			{
				_BuiltIn = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("BuiltIn"));
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(sender, args);
		}
	}
}
