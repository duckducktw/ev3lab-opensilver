namespace NationalInstruments.LabVIEW.ExecutionFramework;

public interface IBindableData
{
	string Name { get; set; }

	bool ShouldUpdateBinding();
}
