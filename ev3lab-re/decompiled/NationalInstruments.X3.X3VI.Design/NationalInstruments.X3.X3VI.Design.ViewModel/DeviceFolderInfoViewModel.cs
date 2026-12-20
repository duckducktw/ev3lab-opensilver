using System.Collections.Generic;
using System.ComponentModel;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class DeviceFolderInfoViewModel : DeviceInfoViewModel, INotifyPropertyChanged
{
	private bool _minimized;

	public string Name { get; set; }

	public bool ReadOnly { get; set; }

	public bool Minimized
	{
		get
		{
			return _minimized;
		}
		set
		{
			if (value != _minimized)
			{
				_minimized = value;
				RaisePropertyChanged("Minimized");
			}
		}
	}

	public List<DeviceFolderInfoViewModel> Folders { get; set; }

	public List<DeviceFileInfoViewModel> Files { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public DeviceFolderInfoViewModel()
	{
		Folders = new List<DeviceFolderInfoViewModel>();
		Files = new List<DeviceFileInfoViewModel>();
	}

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
