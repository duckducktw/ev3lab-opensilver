namespace NationalInstruments.LabVIEW.VI.Designer;

public interface IPropertyCommandView
{
	bool IsChecked { get; }

	IPropertyCommand Command { get; }

	string MenuText { get; }

	void SetTarget(PropertyCommandTarget target);

	bool AppliesToProperty(PropertyCommandTarget target);
}
