using System;
using System.ComponentModel;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public abstract class FileFolderLinearViewModel : INotifyPropertyChanged
{
	public string DateCreatedPropertyName = "DateCreated";

	private DateTime _dateCreated;

	public abstract string Name { get; }

	public int TabCount { get; protected set; }

	public DateTime DateCreated
	{
		get
		{
			return _dateCreated;
		}
		set
		{
			_dateCreated = value;
			RaisePropertyChanged(DateCreatedPropertyName);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
