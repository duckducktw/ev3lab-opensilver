using System.Diagnostics.CodeAnalysis;

namespace System.Windows.Markup;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public interface IComponentConnector
{
	void InitializeComponent();

	void Connect(int connectionId, object target);
}
