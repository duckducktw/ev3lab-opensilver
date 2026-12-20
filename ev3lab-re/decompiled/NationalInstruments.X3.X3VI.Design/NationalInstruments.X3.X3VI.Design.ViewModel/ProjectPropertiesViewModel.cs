using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public abstract class ProjectPropertiesViewModel : INotifyPropertyChanged
{
	public abstract string Name { get; }

	public virtual string NameWeight => "Normal";

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
