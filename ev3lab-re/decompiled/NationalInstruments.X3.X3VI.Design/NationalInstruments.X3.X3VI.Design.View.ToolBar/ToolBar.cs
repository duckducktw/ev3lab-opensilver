using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.ToolBar;

public partial class ToolBar : UserControl, IWeakEventListener
{
	private X3Tool _currentTool;

	private bool _inProgrammingDocument;





















	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public InternalGuidedHelpAPI GuidedHelpAPI { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public UserVisibleHelper UserVisibleHelper { get; set; }

	public ToolBar()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += ToolBar_Loaded;
		UpdateToolbar(null);
	}

	private void ToolBar_Loaded(object sender, RoutedEventArgs e)
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
			editSite.UserInterface.ActiveDocumentChanged += HandleActiveDocumentChanged;
			_currentTool = X3Tool.Auto;
			TurnOnTool(_currentTool);
		}
	}

	private void HandleActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		UpdateToolbar(e.ActiveDocument);
	}

	private void UpdateToolbar(Document activeDocument)
	{
		HideInnerToolbar();
		HideVIToolbar();
		HideDataLoggerToolbar();
		if (activeDocument is DataLogExperimentDocument)
		{
			_inProgrammingDocument = false;
			ShowDataLoggerToolbar();
			ShowInnerToolbar();
			DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
			if (dataLogExperimentView == null)
			{
				return;
			}
			if (((ToggleButton)AutoToolButton).IsChecked.HasValue && ((ToggleButton)NavigationToolButton).IsChecked.HasValue)
			{
				if (((ToggleButton)AutoToolButton).IsChecked.Value)
				{
					dataLogExperimentView.SetPanMode(isEnabled: false);
					if (dataLogExperimentView.EditPencilPredictionMode)
					{
						dataLogExperimentView.ToggleEditPredictionMode();
					}
				}
				else if (((ToggleButton)NavigationToolButton).IsChecked.Value)
				{
					dataLogExperimentView.SetPanMode(isEnabled: true);
				}
				else
				{
					if (dataLogExperimentView.EditPencilPredictionMode)
					{
						dataLogExperimentView.ToggleEditPredictionMode();
					}
					TurnOnTool(X3Tool.Auto);
				}
			}
			DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
			((ToggleButton)OscilloscopeToggleButton).IsChecked = dataLogExperimentViewModel.IsOscilloscopeMode;
			PropertyChangedEventManager.RemoveListener(GetDataLogExperimentViewModel(), this, string.Empty);
			PropertyChangedEventManager.AddListener(GetDataLogExperimentViewModel(), this, string.Empty);
		}
		else if (activeDocument is VIDocument)
		{
			_inProgrammingDocument = true;
			ShowVIToolbar();
			ShowInnerToolbar();
			TurnOnTool(_currentTool);
		}
	}

	internal void TabThroughTools()
	{
		if (_inProgrammingDocument)
		{
			if (_currentTool == X3Tool.Auto)
			{
				TurnOnTool(X3Tool.Navigate);
			}
			else
			{
				TurnOnTool(X3Tool.Auto);
			}
		}
	}

	private void ShowDataLoggerToolbar()
	{
		((UIElement)DataLoggerToolsStackPanel).Visibility = (Visibility)0;
	}

	private void HideDataLoggerToolbar()
	{
		((UIElement)DataLoggerToolsStackPanel).Visibility = (Visibility)1;
	}

	private void ShowVIToolbar()
	{
		((UIElement)VIToolsStackPanel).Visibility = (Visibility)0;
	}

	private void HideVIToolbar()
	{
		((UIElement)VIToolsStackPanel).Visibility = (Visibility)1;
	}

	private void HideInnerToolbar()
	{
		((UIElement)_toolbarInnerStackPanel).Visibility = (Visibility)1;
	}

	private void ShowInnerToolbar()
	{
		((UIElement)_toolbarInnerStackPanel).Visibility = (Visibility)0;
	}

	private void OpenButton_Click(object sender, RoutedEventArgs e)
	{
		RootMenuRibbonProvider.OpenProjectCommand.Execute(null, null);
	}

	private void AutoToolButton_Click(object sender, RoutedEventArgs e)
	{
		TurnOnTool(X3Tool.Auto);
		DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
		if (dataLogExperimentView != null)
		{
			dataLogExperimentView.SetPanMode(isEnabled: false);
			dataLogExperimentView.EditPencilPredictionMode = false;
		}
	}

	private void NavigationToolButton_Click(object sender, RoutedEventArgs e)
	{
		TurnOnTool(X3Tool.Navigate);
		DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
		if (dataLogExperimentView != null)
		{
			dataLogExperimentView.EditPencilPredictionMode = false;
			dataLogExperimentView.SetPanMode(isEnabled: true);
		}
	}

	private void CommentButton_Click(object sender, RoutedEventArgs e)
	{
		MakeComment();
	}

	public void MakeComment()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		DesignerEditControl designer = editSite.EditControl.Designer;
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (!(activeDocument is X3VIDocument x3VIDocument))
		{
			return;
		}
		using IActiveTransaction activeTransaction = x3VIDocument.VirtualInstrument.TransactionManager.BeginTransaction("Add Comment to BlockDiagram", TransactionPurpose.User);
		Panel editPanel = designer.EditPanel;
		Rect uIElementRect = DesignerNodeHelpers.GetUIElementRect((UIElement)(object)designer.ScrollViewer, (FrameworkElement)(object)editPanel);
		uIElementRect.Width = designer.ScrollViewer.ViewportWidth / designer.ControlZoomValue;
		uIElementRect.Height = designer.ScrollViewer.ViewportHeight / designer.ControlZoomValue;
		Point position = new Point(uIElementRect.X + 10.0, uIElementRect.Y + 10.0);
		Point val = DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)editPanel, DesignerSurfaceProperties.TranslateToModelPosition(editPanel, position), 1);
		SelectionTool.GetSelectionTool((DependencyObject)(object)designer);
		Comment comment = new Comment();
		comment.Top = val.Y;
		comment.Left = val.X;
		x3VIDocument.VirtualInstrument.BlockDiagram.Children.Add(comment);
		activeTransaction.Commit();
	}

	private void TurnOnTool(X3Tool tool)
	{
		ToggleToolVisual(tool);
		_currentTool = tool;
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host);
		if (activeDesigner != null && activeDesigner.DocumentEditor is X3VIDiagramControl)
		{
			X3VIDiagramControl x3VIDiagramControl = (X3VIDiagramControl)activeDesigner.DocumentEditor;
			if (tool != x3VIDiagramControl.GetCurrentToolType(activeDesigner.ActiveTool))
			{
				activeDesigner.ActiveTool = x3VIDiagramControl.GetToolControl(tool);
			}
		}
		else
		{
			if (activeDesigner == null || !(activeDesigner.DocumentEditor is DataLogExperimentDocumentEditControl))
			{
				return;
			}
			DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
			if (tool == X3Tool.None)
			{
				if (dataLogExperimentViewModel != null)
				{
					PropertyChangedEventManager.AddListener(dataLogExperimentViewModel, this, "EditPencilPredictionMode");
				}
			}
			else if (dataLogExperimentViewModel != null)
			{
				dataLogExperimentViewModel.EditPencilPredictionMode = false;
			}
		}
	}

	private void ToggleToolVisual(X3Tool tool)
	{
		((ToggleButton)AutoToolButton).IsChecked = tool == X3Tool.Auto;
		((ToggleButton)NavigationToolButton).IsChecked = tool == X3Tool.Navigate;
		((ToggleButton)DataloggerAutoToolButton).IsChecked = tool == X3Tool.Auto;
		((ToggleButton)DataloggerNavigationToolButton).IsChecked = tool == X3Tool.Navigate;
		((ToggleButton)DataloggerPredictionToggleButton).IsChecked = tool == X3Tool.None;
	}

	private void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		MenuRibbonProvider.SaveProjectToZipCommand.Execute(null, null);
	}

	private void UndoButton_Click(object sender, RoutedEventArgs e)
	{
		DocumentCommands.Undo.Execute(null, null);
	}

	private void RedoButton_Click(object sender, RoutedEventArgs e)
	{
		DocumentCommands.Redo.Execute(null, null);
	}

	private void ZoomMinusButton_Click(object sender, RoutedEventArgs e)
	{
		DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
		if (dataLogExperimentView != null)
		{
			dataLogExperimentView.ZoomMinus();
		}
		else
		{
			DocumentCommands.ZoomOut.Execute(null, null);
		}
	}

	private void ZoomPlusButton_Click(object sender, RoutedEventArgs e)
	{
		DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
		if (dataLogExperimentView != null)
		{
			dataLogExperimentView.ZoomPlus();
		}
		else
		{
			DocumentCommands.ZoomIn.Execute(null, null);
		}
	}

	private void Zoom100PercentButton_Click(object sender, RoutedEventArgs e)
	{
		DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
		if (dataLogExperimentView != null)
		{
			dataLogExperimentView.ZoomToFit();
		}
		else
		{
			DocumentCommands.Zoom100Percent.Execute(null, null);
		}
	}

	private void OpenTabsButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			OpenTabPopup openTabPopup = new OpenTabPopup(from t in UserVisibleHelper.GetSourceFileReferencesToShow(ConfigTokens.DeveloperMode)
				select t.Name.ToString());
			PopupOverlay popupOverlay = editSite.ShowPopup((UIElement)(object)openTabPopup, (UIElement)(Button)sender, Placement.BelowBottomLeft);
			openTabPopup.Initialize(popupOverlay, Host);
			popupOverlay.CustomTop = 5.0;
		}
	}

	private void DataLoggerOscilloscopeButton_Click(object sender, RoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		dataLogExperimentViewModel.ToggleOscilloscopeMode();
	}

	public void UntoggleDataLoggerOscilloscopeButton()
	{
		((ToggleButton)OscilloscopeToggleButton).IsChecked = false;
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		dataLogExperimentViewModel.StopOscilloscopeMode();
	}

	private void DataloggerAnalysisButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			DataLoggerToolBarPopup dataLoggerToolBarPopup = new DataLoggerToolBarPopup(DataLoggerToolBarPopupMode.Analysis);
			PopupOverlay popupOverlay = editSite.ShowPopup((UIElement)(object)dataLoggerToolBarPopup, (UIElement)(ToggleButton)sender, Placement.BelowBottomLeft);
			dataLoggerToolBarPopup.Initialize(popupOverlay);
			popupOverlay.PopupClosed += AnalysisPopup_PopupClosed;
			popupOverlay.CustomTop = 5.0;
		}
	}

	private void AnalysisPopup_PopupClosed(object sender, EventArgs e)
	{
		((ToggleButton)AnalysisToggleButton).IsChecked = false;
	}

	private void DataloggerPredictionButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		DataLoggerToolBarPopup dataLoggerToolBarPopup = new DataLoggerToolBarPopup(DataLoggerToolBarPopupMode.Prediction);
		PopupOverlay popupOverlay = editSite.ShowPopup((UIElement)(object)dataLoggerToolBarPopup, (UIElement)(ToggleButton)sender, Placement.BelowBottomLeft);
		dataLoggerToolBarPopup.Initialize(popupOverlay);
		popupOverlay.PopupClosed += PredictionPopup_PopupClosed;
		popupOverlay.CustomTop = 5.0;
		DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
		if (dataLogExperimentView != null)
		{
			ToggleToolVisual(X3Tool.None);
			if (!dataLogExperimentView.ViewModel.EditPencilPredictionMode)
			{
				dataLogExperimentView.SetPanMode(isEnabled: false);
			}
		}
	}

	private void PredictionPopup_PopupClosed(object sender, EventArgs e)
	{
		PopupOverlay popupOverlay = (PopupOverlay)sender;
		popupOverlay.PopupClosed -= PredictionPopup_PopupClosed;
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel != null)
		{
			if (dataLogExperimentViewModel.EditPencilPredictionMode)
			{
				TurnOnTool(X3Tool.None);
			}
			else if (!dataLogExperimentViewModel.IsPredictionDialogueVisible)
			{
				TurnOnTool(X3Tool.Auto);
			}
		}
	}

	private void DataloggerCommentButton_Click(object sender, RoutedEventArgs e)
	{
		MakeDataloggerComment();
	}

	public void MakeDataloggerComment()
	{
		GetDataLogExperimentViewModel()?.AddDatalogGraphChild(DatalogGraphChildType.Annotation);
	}

	private void DataloggerSnapshotButton_Click(object sender, RoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		dataLogExperimentViewModel.TakeSnapshot();
	}

	private DataLogExperimentViewModel GetDataLogExperimentViewModel()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return (DataLogExperimentViewModel)((FrameworkElement)(DataLogExperimentDocumentEditControl)editor).DataContext;
				}
			}
		}
		return null;
	}

	private DataLoggingPortal GetDataLogExperimentView()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return ((DataLogExperimentDocumentEditControl)editor).DataLoggingPortal;
				}
			}
		}
		return null;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DataLogExperimentViewModel)
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return true;
			}
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			_ = editSite.UserInterface.ActiveDocument;
			DataLogExperimentViewModel dataLogExperimentViewModel = (DataLogExperimentViewModel)sender;
			switch (((PropertyChangedEventArgs)e).PropertyName)
			{
			case "IsPredictionDialogueVisible":
				if (!dataLogExperimentViewModel.IsPredictionDialogueVisible && !dataLogExperimentViewModel.EditPencilPredictionMode)
				{
					TurnOnTool(X3Tool.Auto);
				}
				break;
			case "EditPencilPredictionMode":
				if (dataLogExperimentViewModel.EditPencilPredictionMode)
				{
					ToggleToolVisual(X3Tool.None);
					break;
				}
				((ToggleButton)DataloggerPredictionToggleButton).IsChecked = false;
				PropertyChangedEventManager.RemoveListener(GetDataLogExperimentViewModel(), this, "EditPencilPredictionMode");
				TurnOnTool(X3Tool.Auto);
				break;
			case "IsOscilloscopeMode":
				if (sender == GetDataLogExperimentViewModel())
				{
					((ToggleButton)OscilloscopeToggleButton).IsChecked = dataLogExperimentViewModel.IsOscilloscopeMode;
				}
				break;
			case "ExperimentRunning":
				if (sender == GetDataLogExperimentViewModel())
				{
					EnableDataloggerToolbarButtons(!dataLogExperimentViewModel.ExperimentRunning);
					if (dataLogExperimentViewModel.ExperimentRunning)
					{
						UntoggleDataLoggerOscilloscopeButton();
					}
				}
				break;
			}
		}
		return true;
	}

	public void EnableDataloggerToolbarButtons(bool isEnabled)
	{
		((Control)OscilloscopeToggleButton).IsEnabled = isEnabled;
		((Control)DataloggerNavigationToolButton).IsEnabled = isEnabled;
		((Control)DataloggerPredictionToggleButton).IsEnabled = isEnabled;
		((Control)AnalysisToggleButton).IsEnabled = isEnabled;
		((Control)DataloggerCommentButton).IsEnabled = isEnabled;
		((Control)DataloggerSnapshotButton).IsEnabled = isEnabled;
		((Control)SaveButton).IsEnabled = isEnabled;
		((Control)UndoButton).IsEnabled = isEnabled;
		((Control)RedoButton).IsEnabled = isEnabled;
		((Control)ZoomMinusButton).IsEnabled = isEnabled;
		((Control)ZoomPlusButton).IsEnabled = isEnabled;
		((Control)Zoom100PercentButton).IsEnabled = isEnabled;
	}

}
