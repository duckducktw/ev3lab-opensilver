namespace NationalInstruments.SourceModel.Envoys;

public interface IProjectService
{
	Envoy AssociatedItem { get; }

	void Attach(Envoy envoy);

	void Detach();

	void OnProjectSave();
}
