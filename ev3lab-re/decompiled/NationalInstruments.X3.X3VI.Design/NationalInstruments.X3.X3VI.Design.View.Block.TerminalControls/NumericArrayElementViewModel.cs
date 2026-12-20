using System.ComponentModel;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class NumericArrayElementViewModel : INotifyPropertyChanged
{
	public const string ValuePropertyName = "Value";

	public const string IndexPropertyName = "Index";

	private string _value;

	private int _index;

	public bool IsAddButton { get; private set; }

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!(_value == value))
			{
				_value = value;
				NotifyPropertyChanged("Value");
			}
		}
	}

	public int Index
	{
		get
		{
			return _index;
		}
		set
		{
			if (_index != value)
			{
				_index = value;
				NotifyPropertyChanged("Index");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public NumericArrayElementViewModel()
	{
	}

	public NumericArrayElementViewModel(string value, int index)
	{
		Value = value;
		Index = index;
		IsAddButton = false;
	}

	public NumericArrayElementViewModel(bool isAddButton)
	{
		IsAddButton = isAddButton;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
