namespace NationalInstruments.SourceModel.Shell;

public enum DocumentCloseEditorState
{
	CloseImmediately,
	CancelClose,
	WaitForDelegate,
	PromptUser
}
