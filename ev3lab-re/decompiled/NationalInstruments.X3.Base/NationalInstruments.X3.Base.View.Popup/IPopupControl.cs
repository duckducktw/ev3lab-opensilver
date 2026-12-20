using System.ComponentModel;

namespace NationalInstruments.X3.Base.View.Popup;

public interface IPopupControl<T> : INotifyPropertyChanged
{
	T ControlValue { get; set; }
}
