using System.Windows;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class DrawingState : ImageEditorState
{
	public override void EnterState(ImageEditorViewModel viewModel)
	{
		viewModel.RightPaneMessageText = PluginHost.Environment.GetLocalizedString(ImageEditorViewModel.ImageEditorResource, "PreviewExplanation");
		viewModel.WizardButtonsVisible = (Visibility)1;
		viewModel.ToolsVisible = (Visibility)0;
		viewModel.ZoomButtonsVisible = (Visibility)1;
		viewModel.ThresholdVisible = (Visibility)1;
		viewModel.CurrentTool = new PenTool();
	}
}
