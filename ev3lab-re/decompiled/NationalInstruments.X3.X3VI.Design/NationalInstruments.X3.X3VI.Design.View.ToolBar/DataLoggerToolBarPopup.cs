using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.ToolBar;

public partial class DataLoggerToolBarPopup : UserControl
{
	private const string PointAnalysis = "PointAnalysis";

	private const string RangeValue = "RangeValue";

	private const string MakeAPrediction = "MakeAPrediction";

	private const string AdjustAPrediction = "AdjustAPrediction";

	private PopupOverlay _popup;

	private DataLoggerToolBarPopupMode _mode;










	public DataLoggerToolBarPopup(DataLoggerToolBarPopupMode mode)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		InitializeComponent();
		_mode = mode;
		if (_mode == DataLoggerToolBarPopupMode.Analysis)
		{
			((FrameworkElement)ListBoxItem0).Tag = "PointAnalysis";
			((FrameworkElement)ListBoxItem1).Tag = "RangeValue";
			Image0.Source = (ImageSource)new BitmapImage(new Uri("resources/datalogger-toolbar-point-analysis-icon.png", UriKind.Relative));
			Image1.Source = (ImageSource)new BitmapImage(new Uri("resources/datalogger-toolbar-range-value-icon.png", UriKind.Relative));
			TextBlock0.Text = Toolbar.PointAnalysisText;
			TextBlock1.Text = Toolbar.SectionAnalysisText;
		}
		else
		{
			((FrameworkElement)ListBoxItem0).Tag = "MakeAPrediction";
			((FrameworkElement)ListBoxItem1).Tag = "AdjustAPrediction";
			Image0.Source = (ImageSource)new BitmapImage(new Uri("resources/datalogger-toolbar-make-prediction-icon.png", UriKind.Relative));
			Image1.Source = (ImageSource)new BitmapImage(new Uri("resources/datalogger-toolbar-adjust-prediction-icon.png", UriKind.Relative));
			TextBlock0.Text = Toolbar.NewPredictionText;
			TextBlock1.Text = Toolbar.EditPredictionText;
		}
	}

	internal void Initialize(PopupOverlay popup)
	{
		_popup = popup;
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (e.AddedItems.Count <= 0)
		{
			return;
		}
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		string text = (string)((FrameworkElement)(ListBoxItem)e.AddedItems[0]).Tag;
		if (_mode == DataLoggerToolBarPopupMode.Analysis)
		{
			if (text == "PointAnalysis")
			{
				dataLogExperimentViewModel.AddDatalogGraphChild(DatalogGraphChildType.MultiPlotCursor);
			}
			else if (text == "RangeValue")
			{
				dataLogExperimentViewModel.AddDatalogGraphChild(DatalogGraphChildType.RangeCursor);
			}
		}
		else if (text == "MakeAPrediction")
		{
			dataLogExperimentViewModel.ShowPredictionDialogue(isEditPredictionMode: false);
		}
		else if (text == "AdjustAPrediction")
		{
			if (dataLogExperimentViewModel.SelectedDataSet != null && dataLogExperimentViewModel.SelectedDataSet.Source == DataSetSource.FormulaPrediction)
			{
				dataLogExperimentViewModel.ShowPredictionDialogue(isEditPredictionMode: true);
			}
			else if (!dataLogExperimentViewModel.EditPencilPredictionMode)
			{
				dataLogExperimentViewModel.ToggleEditPredictionMode();
			}
		}
		_popup.ClosePopup();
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

}
