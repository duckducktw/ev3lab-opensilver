using System.Windows;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class WizardThresholdState : ImageEditorState
{
	public override void EnterState(ImageEditorViewModel viewModel)
	{
		viewModel.RightPaneMessageText = PluginHost.Environment.GetLocalizedString(ImageEditorViewModel.ImageEditorResource, "ContrastExplanation");
		viewModel.WizardButtonsVisible = (Visibility)0;
		viewModel.ToolsVisible = (Visibility)1;
		viewModel.ZoomButtonsVisible = (Visibility)1;
		viewModel.ThresholdVisible = (Visibility)0;
		viewModel.CurrentTool = null;
		viewModel.Threshold = 0.3;
	}

	public override void Cancel(ImageEditorViewModel viewModel)
	{
		viewModel.CurrentState = new DrawingState();
	}

	public override void Next(ImageEditorViewModel viewModel)
	{
		viewModel.CurrentState = new DrawingState();
		viewModel.Update(viewModel.ImportImage.ToPixelGrid((float)viewModel.Threshold, 176, 128, viewModel.PanX, viewModel.PanY));
	}
}
