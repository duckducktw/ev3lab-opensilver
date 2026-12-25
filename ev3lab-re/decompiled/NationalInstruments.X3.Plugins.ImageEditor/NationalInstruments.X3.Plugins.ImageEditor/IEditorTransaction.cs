namespace NationalInstruments.X3.Plugins.ImageEditor;

public interface IEditorTransaction
{
	void Begin(IEditorModel model);

	void Commit(IEditorModel model);
}
