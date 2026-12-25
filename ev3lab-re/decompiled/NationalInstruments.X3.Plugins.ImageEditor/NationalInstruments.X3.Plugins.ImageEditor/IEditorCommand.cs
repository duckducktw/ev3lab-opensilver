namespace NationalInstruments.X3.Plugins.ImageEditor;

public interface IEditorCommand
{
	void Execute(IEditorModel model);

	void Revert(IEditorModel model);
}
