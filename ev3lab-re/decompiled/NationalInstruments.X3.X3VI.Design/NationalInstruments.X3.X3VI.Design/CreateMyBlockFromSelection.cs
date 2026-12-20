using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using System.Windows;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

[Export]
public class CreateMyBlockFromSelection : X3SelectionAnalyzer
{
	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	public void Create()
	{
		if (!VerifySelectionIsNonEmpty())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.MyBlockNotOnDiagramError);
			return;
		}
		if (!VerifyNoStartBlock())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.MyBlockInvalidSelectionError3);
			return;
		}
		if (!VerifyNoMegaAccessor())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.MyBlockInvalidSelectionErrorMyBlockTerminalBlock);
			return;
		}
		if (!VerifySelectionTree())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.MyBlockInvalidSelectionError1);
			return;
		}
		if (!VerifyNoParallelSideEffects())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.MyBlockInvalidSelectionError4);
			return;
		}
		CreateMyBlockUserInteraction userInteraction = Host.CreateInstance<CreateMyBlockUserInteraction>();
		X3CreateSubVIFromSelection x3CreateSubVIFromSelection = new X3CreateSubVIFromSelection(Host, userInteraction, null, CreateMyBlockLaunchWizard);
		x3CreateSubVIFromSelection.Execute();
	}

	private void CreateMyBlockLaunchWizard(FinishWizard postWizardExecute, WizardData wizardData)
	{
		VirtualInstrument virtualInstrument = ((VIDocument)wizardData.NewDocument).VirtualInstrument;
		int num = 0;
		int num2 = 0;
		foreach (Element child in virtualInstrument.BlockDiagram.Children)
		{
			if (!(child is DataAccessor))
			{
				continue;
			}
			DataAccessor dataAccessor = (DataAccessor)child;
			if (X3DataTypeHelper.GetX3TypeFromDataType(dataAccessor.DataItem.DataType) == X3Type.X3Sequence)
			{
				if (dataAccessor.DataItem.CallDirection == ParameterCallDirection.Input)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		if (num <= 1 && num2 <= 1)
		{
			ToolChildWindow toolChildWindow = new ToolChildWindow();
			Builder content = new Builder(postWizardExecute, wizardData, isNewMyBlock: true);
			toolChildWindow.ShowAndInitWindow(content);
			return;
		}
		X3Log.DebugLog.Assert(condition: false, " We should not hit this anymore due to detection.");
		wizardData.UserResponse = CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI;
		bool done = false;
		postWizardExecute((CreateSubVIFromSelectionResult result, Document newDocument, MethodCall newMethodCall) =>
		{
			done = true;
		}, wizardData);
		while (!done)
		{
			Thread.Sleep(1);
		}
	}

	public void ReopenMyBlockEditor()
	{
		IViewElement selectedMyBlock = SelectionTool.SelectedElements.OfType<IViewElement>().FirstOrDefault();
		if (selectedMyBlock == null)
		{
			return;
		}
		IDesignerItem designerItem = SelectionTool.SelectedItems.FirstOrDefault();
		if (designerItem == null)
		{
			return;
		}
		BlockNodeViewModel blockNodeViewModel = (BlockNodeViewModel)designerItem.ViewModel;
		if (!blockNodeViewModel.IsMyBlock)
		{
			return;
		}
		blockNodeViewModel.GetDocument((Document document) =>
		{
			if (document != null)
			{
				ReopenMyBlockEditor(document, ((ConfigurableMethodCall)selectedMyBlock).Diagram);
			}
		}, (DependencyObject)(object)blockNodeViewModel.EditControl);
	}

	private void ReopenMyBlockEditor(Document myBlockDocument, Diagram callingDiagram)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (myBlockDocument != null)
		{
			IActiveTransaction activeTransaction = callingDiagram.TransactionManager.BeginTransaction("Create SubVI From Selection", TransactionPurpose.User);
			activeTransaction.AddTag(new BasicTag(CoreBatchRule.DoNotAutoDeleteBorderNodesTransactionTag));
			WizardData wizardData = new WizardData(CreateSubVIFromSelectionValidationIssueResponse.ContinueCreatingSubVI, myBlockDocument, callingDiagram, activeTransaction, new Point(0.0, 0.0));
			CreateMyBlockUserInteraction userInteraction = Host.CreateInstance<CreateMyBlockUserInteraction>();
			X3CreateSubVIFromSelection x3CreateSubVIFromSelection = new X3CreateSubVIFromSelection(Host, userInteraction, null, EditMyBlockLaunchWizard);
			x3CreateSubVIFromSelection.ExecuteEditMyBlock(wizardData);
		}
	}

	private void EditMyBlockLaunchWizard(FinishWizard postWizardExecute, WizardData wizardData)
	{
		VirtualInstrument virtualInstrument = ((VIDocument)wizardData.NewDocument).VirtualInstrument;
		int num = 0;
		int num2 = 0;
		foreach (Element child in virtualInstrument.BlockDiagram.Children)
		{
			if (!(child is DataAccessor))
			{
				continue;
			}
			DataAccessor dataAccessor = (DataAccessor)child;
			if (X3DataTypeHelper.GetX3TypeFromDataType(dataAccessor.DataItem.DataType) == X3Type.X3Sequence)
			{
				if (dataAccessor.DataItem.CallDirection == ParameterCallDirection.Input)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		if (num <= 1 && num2 <= 1)
		{
			ToolChildWindow toolChildWindow = new ToolChildWindow();
			Builder content = new Builder(postWizardExecute, wizardData, isNewMyBlock: false);
			toolChildWindow.ShowAndInitWindow(content);
			return;
		}
		X3Log.DebugLog.Assert(condition: false, " We should not hit this anymore due to detection.");
		wizardData.UserResponse = CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI;
		bool done = false;
		postWizardExecute((CreateSubVIFromSelectionResult result, Document newDocument, MethodCall newMethodCall) =>
		{
			done = true;
		}, wizardData);
		while (!done)
		{
			Thread.Sleep(1);
		}
	}
}
