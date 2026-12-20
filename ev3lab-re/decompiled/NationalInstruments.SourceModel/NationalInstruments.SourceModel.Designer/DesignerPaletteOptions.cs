using System.ComponentModel;

namespace NationalInstruments.SourceModel.Designer;

public class DesignerPaletteOptions : INotifyPropertyChanged
{
	private PaletteLayout _layout;

	public PaletteLayout Layout
	{
		get
		{
			return _layout;
		}
		set
		{
			if (_layout != value)
			{
				_layout = value;
				OnPropertyChanged("Layout");
			}
		}
	}

	public bool SupportsDropImage { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public DesignerPaletteOptions()
	{
		SupportsDropImage = true;
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
