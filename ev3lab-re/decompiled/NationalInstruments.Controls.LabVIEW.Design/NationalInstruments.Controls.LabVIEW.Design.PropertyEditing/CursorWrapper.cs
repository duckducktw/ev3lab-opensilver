using System.ComponentModel;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class CursorWrapper : INotifyPropertyChanged
{
	private Cursor _cursor;

	public object Label
	{
		get
		{
			return _cursor.Label;
		}
		set
		{
			if (_cursor.Label != value)
			{
				_cursor.Label = value;
				RaisePropertyChanged("Label");
			}
		}
	}

	public Cursor Cursor
	{
		get
		{
			return _cursor;
		}
		set
		{
			if (_cursor != value)
			{
				_cursor = value;
				RaisePropertyChanged("Cursor");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CursorWrapper(Cursor cursor)
	{
		Cursor = cursor;
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
