namespace NationalInstruments.ProjectExplorer;

public interface IProjectCopyPasteSupport
{
	bool CanCopy();

	void OnCopy();

	bool CanCut();

	void OnCut();

	bool CanPaste();

	void OnPaste();
}
