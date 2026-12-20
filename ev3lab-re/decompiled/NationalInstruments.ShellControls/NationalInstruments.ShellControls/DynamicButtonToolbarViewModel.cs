using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.ShellControls;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Toolbar", Justification = "TODO")]
public class DynamicButtonToolbarViewModel : INotifyPropertyChanged
{
	private Orientation _orientation;

	private ObservableCollection<RibbonCommandInstance> _buttonItems = new ObservableCollection<RibbonCommandInstance>();

	public Orientation Orientation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _orientation;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (_orientation != value)
			{
				_orientation = value;
				OnPropertyChanged("Orientation");
			}
		}
	}

	public IEnumerable<RibbonCommandInstance> ButtonItems
	{
		get
		{
			return _buttonItems;
		}
		set
		{
			_buttonItems.Clear();
			_buttonItems.AddRange(value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
