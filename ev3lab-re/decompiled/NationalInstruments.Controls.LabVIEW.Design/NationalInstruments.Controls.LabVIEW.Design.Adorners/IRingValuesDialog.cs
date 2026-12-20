using System.Collections.ObjectModel;
using System.Windows;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

internal interface IRingValuesDialog
{
	bool EditableValues { get; set; }

	ObservableCollection<RingValue> ItemsList { get; set; }

	bool DialogOK { get; set; }

	void ShowModal(DependencyObject reference, DialogCloseHandler closeHandler, object userState);
}
