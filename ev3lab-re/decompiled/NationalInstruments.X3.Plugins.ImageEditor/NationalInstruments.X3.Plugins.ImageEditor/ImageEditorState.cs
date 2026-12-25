namespace NationalInstruments.X3.Plugins.ImageEditor;

public abstract class ImageEditorState
{
	public ImageEditorState()
	{
	}

	public abstract void EnterState(ImageEditorViewModel viewModel);

	public virtual void Cancel(ImageEditorViewModel viewModel)
	{
	}

	public virtual void Next(ImageEditorViewModel viewModel)
	{
	}
}
