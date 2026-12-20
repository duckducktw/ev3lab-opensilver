using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Printing;
using NationalInstruments.Composition;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View;

public partial class PrintDialogChildWindow : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;

	private bool _needToDoStuffInUnloaded;

	private object _errorShowLock = new object();

	private bool _errorShown;

	private bool _showError;

	private bool _isClosed;

	private PrintDocument _printDocument;

	private PrintOptions _printOptions;

	private string _documentName;

	private bool _optionsSetup;

	private bool _printActivity;

	private string _currentPageImage;

	private bool _isProgramOptionsSet;

	private bool _isContentOptionsSet;




















	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	private IPrintable PrintableDocument
	{
		get
		{
			if (IsDataLog)
			{
				return DataLogControl;
			}
			return DiagramCanvas;
		}
	}

	private DataLogExperimentDocumentEditControl DataLogControl
	{
		get
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return null;
			}
			return DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocumentEditor as DataLogExperimentDocumentEditControl;
		}
	}

	private X3DataflowDiagramCanvas DiagramCanvas
	{
		get
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return null;
			}
			return DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocumentEditor.Designer.EditPanel as X3DataflowDiagramCanvas;
		}
	}

	private bool IsDataLog
	{
		get
		{
			if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
			{
				return false;
			}
			return DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocumentEditor.Designer == null;
		}
	}

	public ModalityState ModalityState => ModalityState.SuperModal;

	public void SetupContent(ToolChildWindow childWindow)
	{
		_parentChildWindow = childWindow;
		_parentChildWindow.Title = Printing.PrintDialogTitle;
		_parentChildWindow.Closed += _parentChildWindow_Closed;
		((FrameworkElement)this).LayoutUpdated += PrintDialogChildWindow_LayoutUpdated;
	}

	public PrintDialogChildWindow()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += PrintDialogChildWindow_Loaded;
		((FrameworkElement)this).Unloaded += PrintDialogChildWindow_Unloaded;
	}

	private void PrintDialogChildWindow_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		List<ComboBox> list = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
		foreach (ComboBox item in list)
		{
			if (((ItemsControl)item).Items != null && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)item).Items).Count > 0 && ((Selector)item).SelectedIndex < 0)
			{
				((Selector)item).SelectedIndex = 0;
			}
		}
		if (((FrameworkElement)_pagesTextBox).ActualWidth > 0.0 && double.IsNaN(((FrameworkElement)_pagesTextBox).Width))
		{
			TextBoxValidationTooltip pagesTextBox = _pagesTextBox;
			double actualWidth = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_pagesTextBoxGrid.ColumnDefinitions)[1].ActualWidth;
			Thickness margin = ((FrameworkElement)_pagesTextBox).Margin;
			double num = actualWidth - margin.Left;
			Thickness margin2 = ((FrameworkElement)_pagesTextBox).Margin;
			((FrameworkElement)pagesTextBox).Width = num - margin2.Right;
		}
	}

	private void PrintDialogChildWindow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		_needToDoStuffInUnloaded = false;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			_needToDoStuffInUnloaded = true;
			ICompositionHost host = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host;
			host.CompositionContainer.SatisfyImportsOnce(this);
			((FrameworkElement)this).DataContext = this;
			PrintStatus.Text = string.Empty;
			PrintableDocument.PrintJobStarting += OnPrintingStarted;
			PrintableDocument.PrintJobCompleted += OnPrintingComplete;
			((FrameworkElement)PrintTypeComboBox).DataContext = PrintableDocument.AvailablePrintTypeOptions;
			((Selector)PrintTypeComboBox).SelectedIndex = 0;
			((FrameworkElement)PrintOptionItemsControl).DataContext = PrintableDocument.AvailablePrintOptions;
			((Selector)PrintLayoutComboBox).SelectionChanged += PrintLayoutComboBox_SelectionChanged;
			UpdatePreviewPane();
			RefreshPrintOptions();
		}
	}

	private void PrintDialogChildWindow_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (_needToDoStuffInUnloaded)
		{
			PrintableDocument.PrintJobStarting -= OnPrintingStarted;
			PrintableDocument.PrintJobCompleted -= OnPrintingComplete;
			((Selector)PrintLayoutComboBox).SelectionChanged -= PrintLayoutComboBox_SelectionChanged;
		}
	}

	private void DisableButtons()
	{
		((Control)PrintButton).IsEnabled = false;
		((Control)_pagesTextBox).IsEnabled = false;
		((Control)PrintTypeComboBox).IsEnabled = false;
		List<ComboBox> list = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
		foreach (ComboBox item in list)
		{
			((Control)item).IsEnabled = false;
		}
		if (_printActivity)
		{
			_parentChildWindow.HideCloseButton();
		}
	}

	private void EnableButtons()
	{
		((Control)PrintButton).IsEnabled = true;
		((Control)_pagesTextBox).IsEnabled = true;
		((Control)PrintTypeComboBox).IsEnabled = true;
		List<ComboBox> list = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
		foreach (ComboBox item in list)
		{
			((Control)item).IsEnabled = true;
		}
		_parentChildWindow.ShowCloseButton();
	}

	private PrintOptions GetPrintOptions()
	{
		PrintOptions printOptions = new PrintOptions();
		List<ComboBox> list = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
		foreach (ComboBox item in list)
		{
			if (!(((Selector)item).SelectedItem is PrintOptionDescription printOptionDescription))
			{
				continue;
			}
			printOptions[printOptionDescription.Option] = printOptionDescription.Enabled;
			if (printOptionDescription.OptionsToFalse == null)
			{
				continue;
			}
			foreach (PrintOption item2 in printOptionDescription.OptionsToFalse)
			{
				printOptions[item2] = false;
			}
		}
		return printOptions;
	}

	private void SetStatus(string status)
	{
		PrintStatus.Text = status;
	}

	private void UpdatePreviewPane()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected Obj, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		List<ComboBox> list = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
		foreach (ComboBox item in list)
		{
			flag &= ((Selector)item).SelectedItem != null;
		}
		if (!flag)
		{
			return;
		}
		if (!_printActivity)
		{
			Image previewImage = PreviewImage;
			IPrintable printableDocument = PrintableDocument;
			PrintDocument printDocument = _printDocument;
			string documentName = _documentName;
			PrintOptions printOptions = _printOptions;
			bool printActivity = _printActivity;
			Thickness margin = ((FrameworkElement)PreviewImage).Margin;
			double num = 380.0 - margin.Left;
			Thickness margin2 = ((FrameworkElement)PreviewImage).Margin;
			double width = num - margin2.Right;
			Thickness margin3 = ((FrameworkElement)PreviewImage).Margin;
			double num2 = 280.0 - margin3.Top;
			Thickness margin4 = ((FrameworkElement)PreviewImage).Margin;
			previewImage.Source = (ImageSource)(object)printableDocument.Preview(printDocument, documentName, printOptions, printActivity, null, PrintLayout.Single, width, num2 - margin4.Bottom, null, currentSlideWithBuildInstructions: false);
			((FrameworkElement)LayoutRoot).Width = 668.0;
			((FrameworkElement)LayoutRoot).Height = 328.0;
			((FrameworkElement)PreviewPane).Width = 380.0;
			((FrameworkElement)PreviewPane).Height = 280.0;
		}
		else
		{
			PrintLayout printLayout = PrintLayout.SingleLandscape;
			if (_printActivity && ((Selector)PrintLayoutComboBox).SelectedItem != null)
			{
				string value = (string)((FrameworkElement)(ComboBoxItem)((Selector)PrintLayoutComboBox).SelectedItem).Tag;
				printLayout = (PrintLayout)Enum.Parse(typeof(PrintLayout), value, ignoreCase: true);
				if (printLayout == PrintLayout.Single || printLayout == PrintLayout.Double || printLayout == PrintLayout.Quadruple || printLayout == PrintLayout.Sextuple)
				{
					((FrameworkElement)LayoutRoot).Width = 568.0;
					((FrameworkElement)LayoutRoot).Height = 428.0;
					((FrameworkElement)PreviewPane).Width = 280.0;
					((FrameworkElement)PreviewPane).Height = 380.0;
				}
				else
				{
					((FrameworkElement)LayoutRoot).Width = 668.0;
					((FrameworkElement)LayoutRoot).Height = 328.0;
					((FrameworkElement)PreviewPane).Width = 380.0;
					((FrameworkElement)PreviewPane).Height = 280.0;
				}
			}
			else
			{
				((FrameworkElement)LayoutRoot).Width = 668.0;
				((FrameworkElement)LayoutRoot).Height = 328.0;
				((FrameworkElement)PreviewPane).Width = 380.0;
				((FrameworkElement)PreviewPane).Height = 280.0;
			}
			List<int> list2 = null;
			if (_printOptions[PrintOption.SpecificPages])
			{
				list2 = PrintableDocument.ParseSpecificPages(((TextBox)_pagesTextBox).Text);
				if (list2 != null && list2.Count > 0)
				{
					_pagesTextBox.HideValidationMessage();
					Image previewImage2 = PreviewImage;
					IPrintable printableDocument2 = PrintableDocument;
					PrintDocument printDocument2 = _printDocument;
					string documentName2 = _documentName;
					PrintOptions printOptions2 = _printOptions;
					bool printActivity2 = _printActivity;
					List<int> specificPages = list2;
					PrintLayout printLayout2 = printLayout;
					Thickness margin5 = ((FrameworkElement)PreviewImage).Margin;
					double num3 = 280.0 - margin5.Left;
					Thickness margin6 = ((FrameworkElement)PreviewImage).Margin;
					double width2 = num3 - margin6.Right;
					Thickness margin7 = ((FrameworkElement)PreviewImage).Margin;
					double num4 = 380.0 - margin7.Top;
					Thickness margin8 = ((FrameworkElement)PreviewImage).Margin;
					previewImage2.Source = (ImageSource)(object)printableDocument2.Preview(printDocument2, documentName2, printOptions2, printActivity2, specificPages, printLayout2, width2, num4 - margin8.Bottom, null, currentSlideWithBuildInstructions: false);
				}
				else
				{
					_pagesTextBox.ShowValidationMessage();
				}
			}
			else
			{
				ICreatePrintImage createPrintImage = (ICreatePrintImage)(from a in VisualTreeWalker.GetVisualAncestorsAndSelf((FrameworkElement)PrintableDocument)
					where a is ICreatePrintImage
					select a).First();
				bool currentSlideWithBuildInstructions = createPrintImage.HasBuildingInstructionSlides() && _printOptions[PrintOption.CurrentPage] && _printOptions[PrintOption.BuildingInstructionsOn];
				createPrintImage.GetCurrentSlideIndex();
				Image previewImage3 = PreviewImage;
				IPrintable printableDocument3 = PrintableDocument;
				PrintDocument printDocument3 = _printDocument;
				string documentName3 = _documentName;
				PrintOptions printOptions3 = _printOptions;
				bool printActivity3 = _printActivity;
				PrintLayout printLayout3 = printLayout;
				Thickness margin9 = ((FrameworkElement)PreviewImage).Margin;
				double num5 = 280.0 - margin9.Left;
				Thickness margin10 = ((FrameworkElement)PreviewImage).Margin;
				double width3 = num5 - margin10.Right;
				Thickness margin11 = ((FrameworkElement)PreviewImage).Margin;
				double num6 = 380.0 - margin11.Top;
				Thickness margin12 = ((FrameworkElement)PreviewImage).Margin;
				previewImage3.Source = (ImageSource)(object)printableDocument3.Preview(printDocument3, documentName3, printOptions3, printActivity3, null, printLayout3, width3, num6 - margin12.Bottom, _printOptions[PrintOption.CurrentPage] ? _currentPageImage : null, currentSlideWithBuildInstructions);
			}
		}
		PreviewImage.Stretch = (Stretch)0;
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.DoCloseWhenPossible();
	}

	private void OnPrintingComplete(object sender, PrintJobCompletedArgs e)
	{
		SetStatus(string.Empty);
		CloseButton_Click(sender, null);
		if (_isClosed && e.ShowError)
		{
			lock (_errorShowLock)
			{
				if (!_errorShown)
				{
					MessageDialog.ShowError(OnePointOneDictionary.PrintingErrorGeneric);
					_errorShown = true;
				}
				return;
			}
		}
		_showError = e.ShowError;
	}

	private void _parentChildWindow_Closed(object sender, EventArgs e)
	{
		_isClosed = true;
		if (!_showError)
		{
			return;
		}
		lock (_errorShowLock)
		{
			if (!_errorShown)
			{
				MessageDialog.ShowError(OnePointOneDictionary.PrintingErrorGeneric);
				_errorShown = true;
			}
		}
	}

	private void OnPrintingStarted(object sender, EventArgs e)
	{
		DisableButtons();
		SetStatus("Printing...");
	}

	public void RefreshPrintOptions()
	{
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected Obj, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected Obj, but got Unknown
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return;
		}
		_optionsSetup = true;
		PrintOptionDescription printOptionDescription = (PrintOptionDescription)((Selector)PrintTypeComboBox).SelectedItem;
		if (printOptionDescription.Option == PrintOption.Program || printOptionDescription.Option == PrintOption.Datalogger)
		{
			if (!_isProgramOptionsSet)
			{
				((FrameworkElement)PrintOptionItemsControl).DataContext = PrintableDocument.AvailablePrintOptions;
				_isProgramOptionsSet = true;
				_isContentOptionsSet = false;
			}
			_printActivity = false;
			_documentName = DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocument.DocumentName + " Diagram";
			_printOptions = GetPrintOptions();
			((UIElement)_pagesTextBoxGrid).Visibility = (Visibility)1;
			((UIElement)PrintLayoutComboBox).Visibility = (Visibility)1;
		}
		else
		{
			if (!_isContentOptionsSet)
			{
				((FrameworkElement)PrintOptionItemsControl).DataContext = (ConfigTokens.TeacherVersion ? PrintActivityHelper.ActivityTeacherPrintOptions : PrintActivityHelper.ActivityPrintOptions);
				_isProgramOptionsSet = false;
				_isContentOptionsSet = true;
			}
			_printActivity = true;
			_documentName = Path.GetFileNameWithoutExtension(DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocument.DocumentName) + " Content.ev3a";
			_printOptions = GetPrintOptions();
			if (_printOptions[PrintOption.CurrentPage])
			{
				List<ComboBox> list = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
				foreach (ComboBox item in list)
				{
					((UIElement)item).Visibility = (Visibility)0;
					PrintOptionDescription printOptionDescription2 = ((Selector)item).SelectedItem as PrintOptionDescription;
					if (printOptionDescription2.Option == PrintOption.StudentAndTeacher)
					{
						((UIElement)item).Visibility = (Visibility)1;
					}
				}
			}
			else
			{
				List<ComboBox> list2 = VisualTreeWalker.FindVisualChildren<ComboBox>((DependencyObject)(object)PrintOptionItemsControl).ToList();
				foreach (ComboBox item2 in list2)
				{
					((UIElement)item2).Visibility = (Visibility)0;
				}
			}
			if (_printOptions[PrintOption.SpecificPages])
			{
				((UIElement)_pagesTextBoxGrid).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)_pagesTextBoxGrid).Visibility = (Visibility)1;
			}
			((UIElement)PrintLayoutComboBox).Visibility = (Visibility)0;
			if (string.IsNullOrEmpty(_currentPageImage))
			{
				string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				ICreatePrintImage createPrintImage = (ICreatePrintImage)(from a in VisualTreeWalker.GetVisualAncestorsAndSelf((FrameworkElement)PrintableDocument)
					where a is ICreatePrintImage
					select a).First();
				_currentPageImage = createPrintImage.PrintCurrentPage(_printOptions, text);
			}
		}
		_printDocument = new PrintDocument();
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		RefreshPrintOptions();
		UpdatePreviewPane();
	}

	private void PrintTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		RefreshPrintOptions();
		UpdatePreviewPane();
		((ComboBox)sender).IsDropDownOpen = false;
	}

	private void PrintLayoutComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdatePreviewPane();
		PrintLayoutComboBox.IsDropDownOpen = false;
	}

	private void ShowProgressBar(string status)
	{
		_progressBarStatus.Text = status;
		((UIElement)_progressBarGrid).Visibility = (Visibility)0;
	}

	private void HideProgressBar()
	{
		((UIElement)_progressBarGrid).Visibility = (Visibility)1;
	}

	private void PrintButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		DisableButtons();
		if (!_optionsSetup)
		{
			return;
		}
		PrintLayout printLayout = PrintLayout.Single;
		if (_printActivity)
		{
			ICreatePrintImage createPrintImage = (ICreatePrintImage)(from a in VisualTreeWalker.GetVisualAncestorsAndSelf((FrameworkElement)PrintableDocument)
				where a is ICreatePrintImage
				select a).First();
			if (!PrintActivityHelper.ActivityHasSlides(createPrintImage, createPrintImage.GetActivityControl()))
			{
				CancelPrePrinting(null, null);
				return;
			}
			if (((Selector)PrintLayoutComboBox).SelectedItem != null)
			{
				string value = (string)((FrameworkElement)(ComboBoxItem)((Selector)PrintLayoutComboBox).SelectedItem).Tag;
				printLayout = (PrintLayout)Enum.Parse(typeof(PrintLayout), value, ignoreCase: true);
			}
			List<int> list = null;
			if (_printOptions[PrintOption.SpecificPages])
			{
				list = PrintableDocument.ParseSpecificPages(((TextBox)_pagesTextBox).Text);
			}
			bool flag = _printOptions[PrintOption.CurrentPage] && _printOptions[PrintOption.BuildingInstructionsOn] && createPrintImage.HasBuildingInstructionSlides();
			if (_printOptions[PrintOption.CurrentPage] && !flag)
			{
				_parentChildWindow.ShowCloseButton();
				PrintableDocument.SetActivityImagesForCurrentPagePrint(_currentPageImage, printLayout);
				PrintableDocument.PrintActivity(_printDocument, _documentName, ConfigTokens.DoVectorPrinting, Path.GetDirectoryName(_currentPageImage));
				return;
			}
			if (_printOptions[PrintOption.SpecificPages] && (list == null || list.Count == 0))
			{
				_pagesTextBox.ShowValidationMessage();
				EnableButtons();
				return;
			}
			_pagesTextBox.HideValidationMessage();
			ShowProgressBar(OnePointOneSpecial.PreparingDocument);
			SavedSlidePosition currentSlideIndex = createPrintImage.GetCurrentSlideIndex();
			BackgroundWorker backgroundWorker = new BackgroundWorker();
			backgroundWorker.DoWork += BackgroundWorker_DoWork;
			PrintInfo argument = new PrintInfo(createPrintImage, createPrintImage.GetActivityControl(), PrintableDocument, _printDocument, _documentName, _printOptions, list, printLayout, ConfigTokens.DoVectorPrinting, currentSlideIndex, flag);
			backgroundWorker.RunWorkerAsync(argument);
		}
		else
		{
			PrintableDocument.Print(_printDocument, _documentName, _printOptions, ConfigTokens.DoVectorPrinting);
		}
	}

	private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e)
	{
		try
		{
			_ = (BackgroundWorker)sender;
			PrintInfo printInfo = (PrintInfo)e.Argument;
			string activityImagesFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			if (!Directory.Exists(activityImagesFolder))
			{
				Directory.CreateDirectory(activityImagesFolder);
			}
			printInfo.PrintableDocument.PrePrintActivity(printInfo.StudioWindow, printInfo.ActivityControl, printInfo.PrintOptions, printInfo.SpecificPages, printInfo.PrintLayout, activityImagesFolder, (int value, int max) =>
			{
				UpdateProgress(value, max);
			}, printInfo.CurrentSlideWithBuildInstructions, printInfo.SavedSlidePosition);
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Expected Obj, but got Unknown
				if (printInfo.SavedSlidePosition != null)
				{
					ICreatePrintImage createPrintImage = (ICreatePrintImage)(from a in VisualTreeWalker.GetVisualAncestorsAndSelf((FrameworkElement)PrintableDocument)
						where a is ICreatePrintImage
						select a).First();
					createPrintImage.SetCurrentSlideIndex(printInfo.SavedSlidePosition);
				}
				_parentChildWindow.ShowCloseButton();
				HideProgressBar();
				MessageDialog.ShowMessage(OnePointOneSpecial.DocumentReadyMessage, OnePointOneSpecial.ContinueButton, () =>
				{
					PrintableDocument.PrintActivity(printInfo.PrintDocument, printInfo.DocumentName, printInfo.DoVectorPrinting, activityImagesFolder);
				}, GeneralEditor.CancelButton, () =>
				{
					CancelPrePrinting(activityImagesFolder, printInfo.SavedSlidePosition);
				}, () =>
				{
					CancelPrePrinting(activityImagesFolder, printInfo.SavedSlidePosition);
				});
			}));
		}
		catch (Exception ex)
		{
			Exception exception = ex;
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				X3Log.DebugLog.ReportError(exception, "Printing error occured");
				_parentChildWindow.ShowCloseButton();
				lock (_errorShowLock)
				{
					if (!_errorShown)
					{
						MessageDialog.ShowError(OnePointOneDictionary.PrintingErrorGeneric);
						_errorShown = true;
					}
				}
			}));
		}
	}

	private void UpdateProgress(int value, int max)
	{
		_progressBar.IsIndeterminate = false;
		((RangeBase)_progressBar).Minimum = 0.0;
		((RangeBase)_progressBar).Maximum = max;
		((RangeBase)_progressBar).Value = value;
		_progressBarStatus.Text = OnePointOneSpecial.PreparingDocument + " " + value + " / " + max;
	}

	private void CancelPrePrinting(string activityImagesFolder, SavedSlidePosition savedSlidePosition)
	{
		try
		{
			if (!string.IsNullOrEmpty(activityImagesFolder))
			{
				foreach (string item in Directory.EnumerateFiles(activityImagesFolder))
				{
					File.Delete(item);
				}
				Directory.Delete(activityImagesFolder);
			}
			if (!string.IsNullOrEmpty(_currentPageImage))
			{
				string directoryName = Path.GetDirectoryName(_currentPageImage);
				foreach (string item2 in Directory.EnumerateFiles(directoryName))
				{
					File.Delete(item2);
				}
				Directory.Delete(directoryName);
			}
		}
		catch
		{
		}
		CloseButton_Click(this, null);
	}

	private void _pagesTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		List<int> list = null;
		if (_printOptions[PrintOption.SpecificPages])
		{
			list = PrintableDocument.ParseSpecificPages(((TextBox)_pagesTextBox).Text);
			if (list != null && list.Count > 0)
			{
				_pagesTextBox.HideValidationMessage();
			}
			else
			{
				_pagesTextBox.ShowValidationMessage();
			}
		}
	}

}
