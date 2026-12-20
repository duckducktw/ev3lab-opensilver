using System.Windows.Media;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class EnumArrayAdornerViewModel : EnumAdornerViewModel
{
	private bool _isChecked;

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			if (value != _isChecked)
			{
				_isChecked = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public EnumArrayAdornerViewModel(string value, string name, ImageSource imageSource)
		: base(value, name, imageSource, isBoolean: false, ignoreImageAdorner: false)
	{
	}
}
