using System.Windows;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class WizardResizeState : ImageEditorState
{
	public override void EnterState(ImageEditorViewModel viewModel)
	{
		viewModel.RightPaneMessageText = PluginHost.Environment.GetLocalizedString(ImageEditorViewModel.ImageEditorResource, "ResizeExplanation");
		viewModel.WizardButtonsVisible = (Visibility)0;
		viewModel.ZoomButtonsVisible = (Visibility)0;
		viewModel.ToolsVisible = (Visibility)1;
		viewModel.ThresholdVisible = (Visibility)1;
		viewModel.CurrentTool = new PanTool();
	}

	public override void Cancel(ImageEditorViewModel viewModel)
	{
		viewModel.CurrentState = new DrawingState();
	}

	public override void Next(ImageEditorViewModel viewModel)
	{
		viewModel.CurrentState = new WizardThresholdState();
	}
}
