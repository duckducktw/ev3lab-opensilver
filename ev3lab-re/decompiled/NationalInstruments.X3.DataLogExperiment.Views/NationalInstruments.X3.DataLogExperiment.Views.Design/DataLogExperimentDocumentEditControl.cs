using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Printing;
using NationalInstruments.Composition;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.DataLogExperiment.Views.Design;

public partial class DataLogExperimentDocumentEditControl : DocumentEditControl, IPrintable, IPartImportsSatisfiedNotification
{
	public NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal.DataLoggingPortal DataLoggingPortal => _dataLoggingPortal;

	private Thickness _oldPaletteMargin;

	private Thickness _oldPaletteContainingGridMargin;

	private Transform _oldTransform;

	private Grid _paletteGrid;

	private PrintOptions _printOptions;

	private PrintLayout _printLayout;

	private string _activityImagesFolder;

	private IEnumerator<string> _activityImages;

	private bool _disposed;




	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ITopLevelProjectProvider TopLevelProjectProvider { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }


	public override bool ProhibitUndoRedo
	{
		get
		{
			if (!base.ProhibitUndoRedo)
			{
				return DeviceModel.LockUI;
			}
			return true;
		}
	}

	private PaletteEquivalent Palette { get; set; }

	private double PortalOffset => 4.0;

	private bool PrintMode { get; set; }

	private bool WasInOscilloscopeMode { get; set; }

	public override IDocumentEditControlInfo EditorInfo
	{
		get
		{
			return base.EditorInfo;
		}
		set
		{
			base.EditorInfo = value;
			((FrameworkElement)this).DataContext = new DataLogExperimentViewModel((EditorInfo.Document as DataLogExperimentDocument).DataLogExperiment.Children[0] as DataLogExperimentDataService, Host);
		}
	}

	private bool IsReallyActive
	{
		get
		{
			if (TopLevelProjectProvider.ActiveProject == DocumentManager.ActiveProject && UserInterface.ActiveDocumentEditor == this)
			{
				return !_disposed;
			}
			return false;
		}
	}

	private DataLogExperimentViewModel ViewModel => ((FrameworkElement)this).DataContext as DataLogExperimentViewModel;

	public override DesignerEditControl Designer => null;

	public List<List<PrintOptionDescription>> AvailablePrintOptions
	{
		get
		{
			List<List<PrintOptionDescription>> list = new List<List<PrintOptionDescription>>();
			list.Add(PrintOptions.DatalogConfigurationPaletteOptions);
			list.Add(PrintOptions.DatalogLegendOptions);
			list.Add(PrintOptions.ForceLandscapeOptions);
			return list;
		}
	}

	public List<PrintOptionDescription> AvailablePrintTypeOptions => PrintOptions.PrintDataLogOrContentOptions;

	public event EventHandler<PrintJobCompletedArgs> PrintJobCompleted;

	public event EventHandler PrintJobStarting;

	public DataLogExperimentDocumentEditControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		InitializeComponent();
		PrintMode = false;
		((FrameworkElement)_scrollViewer).SizeChanged += ScrollViewer_SizeChanged;
	}

	private void RefreshOscilloscopeMode()
	{
		if (ViewModel.DataService.IsOscilloscopeMode && !IsReallyActive)
		{
			WasInOscilloscopeMode = true;
			ViewModel.DataService.StopOscilloscopeMode();
		}
		else if (!ViewModel.DataService.IsOscilloscopeMode && IsReallyActive && WasInOscilloscopeMode)
		{
			WasInOscilloscopeMode = false;
			ViewModel.DataService.StartOscilloscopeMode();
		}
	}

	private void UserInterface_ActiveEditorChanged(object sender, ActiveEditorChangedArgs e)
	{
		RefreshOscilloscopeMode();
		RefreshIsDataloggerConfigured();
	}

	private void RefreshIsDataloggerConfigured()
	{
		if (IsReallyActive)
		{
			ViewModel.DataService.RefreshIsDataloggerConfigured();
		}
	}

	private void TopLevelProjectProvider_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActiveProject")
		{
			RefreshOscilloscopeMode();
		}
	}

	protected override void Initialize()
	{
		StudioWindow source = UserInterface.ActiveRootVisual as StudioWindow;
		Palette = (from palette in VisualTreeWalker.FindVisualChildren<PaletteEquivalent>((DependencyObject)(object)source)
			where ((FrameworkElement)palette).Name == "Part_paletteEquivalent"
			select palette).First();
		UserInterface.ActiveEditorChanged += UserInterface_ActiveEditorChanged;
		TopLevelProjectProvider.PropertyChanged += TopLevelProjectProvider_PropertyChanged;
		if (ViewModel.DataService.HasData || ViewModel.DataService.ConnectedDeviceRuntimeType == "NXT")
		{
			WasInOscilloscopeMode = false;
		}
		else
		{
			WasInOscilloscopeMode = true;
		}
		RefreshOscilloscopeMode();
		base.Initialize();
	}

	protected void ScrollViewer_SizeChanged(object sender, EventArgs e)
	{
		if (!PrintMode)
		{
			((FrameworkElement)_dataLoggingPortal).Height = Math.Max(((FrameworkElement)_scrollViewer).ActualHeight - PortalOffset, 0.0);
			((FrameworkElement)_dataLoggingPortal).Width = Math.Max(((FrameworkElement)_scrollViewer).ActualWidth - PortalOffset, 0.0);
		}
	}

	public WriteableBitmap Preview(PrintDocument printDocument, string documentName, PrintOptions printOptions, bool printActivity, List<int> specificPages, PrintLayout printLayout, double width, double height, string currentPageImage, bool currentSlideWithBuildInstructions)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		WriteableBitmap val;
		if (printActivity)
		{
			ICreatePrintImage studioWindow = (ICreatePrintImage)(from a in VisualTreeWalker.GetVisualAncestorsAndSelf((FrameworkElement)(object)this)
				where a is ICreatePrintImage
				select a).First();
			val = PrintActivityHelper.Preview(studioWindow, printDocument, documentName, printOptions, printActivity, specificPages, printLayout, width, height, currentPageImage, currentSlideWithBuildInstructions);
		}
		else
		{
			FrameworkElement val2 = GenerateDataLogPrintElement(1056.0, 816.0, printOptions);
			TransformGroup val3 = new TransformGroup();
			TransformCollection children = val3.Children;
			ScaleTransform val4 = new ScaleTransform();
			val4.ScaleX = width / 1056.0;
			val4.ScaleY = height / 816.0;
			((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val4);
			val = new WriteableBitmap(Convert.ToInt32(width), Convert.ToInt32(height));
			val.Render((UIElement)(object)val2, (Transform)(object)val3);
			val.Invalidate();
			RestoreOriginalDataLogElement();
		}
		return val;
	}

	public void PrePrintActivity(ICreatePrintImage studioWindow, FrameworkElement activityControl, PrintOptions printOptions, List<int> specificPages, PrintLayout printLayout, string activityImagesFolder, Action<int, int> updateUIActionValueMax, bool currentSlideWithBuildInstructions, SavedSlidePosition currentSlide)
	{
		_printLayout = printLayout;
		_activityImagesFolder = activityImagesFolder;
		_activityImages = null;
		PrintActivityHelper.WriteOutImages(studioWindow, activityControl, activityImagesFolder, out _activityImages, printOptions, specificPages, -1, updateUIActionValueMax, currentSlideWithBuildInstructions, currentSlide);
	}

	public void SetActivityImagesForCurrentPagePrint(string currentPageImagePath, PrintLayout printLayout)
	{
		_printLayout = printLayout;
		IEnumerable<string> enumerable = Directory.EnumerateFiles(Path.GetDirectoryName(currentPageImagePath));
		_activityImages = enumerable.GetEnumerator();
		_activityImages.MoveNext();
	}

	public void PrintActivity(PrintDocument printDocument, string documentName, bool doVectorPrinting, string activityImagesFolder)
	{
		printDocument.BeginPrint += PrintActivity_OnBeginPrint;
		printDocument.PrintPage += PrintActivity_OnPrintPage;
		printDocument.EndPrint += PrintDocument_OnEndPrint;
		try
		{
			if (doVectorPrinting)
			{
				printDocument.Print(documentName);
			}
			else
			{
				printDocument.PrintBitmap(documentName);
			}
		}
		catch
		{
			MessageDialog.ShowError(MessagesWarningsErrors.GenericError);
		}
	}

	public void Print(PrintDocument printDocument, string documentName, PrintOptions printOptions, bool doVectorPrinting)
	{
		_printOptions = printOptions;
		printDocument.BeginPrint += PrintDocument_OnBeginPrint;
		printDocument.PrintPage += PrintDocument_OnPrintPage;
		printDocument.EndPrint += PrintDocument_OnEndPrint;
		try
		{
			if (doVectorPrinting)
			{
				printDocument.Print(documentName);
			}
			else
			{
				printDocument.PrintBitmap(documentName);
			}
		}
		catch
		{
			MessageDialog.ShowError(MessagesWarningsErrors.GenericError);
		}
	}

	public List<int> ParseSpecificPages(string pages)
	{
		ICreatePrintImage studioWindow = (ICreatePrintImage)(from a in VisualTreeWalker.GetVisualAncestorsAndSelf((FrameworkElement)(object)this)
			where a is ICreatePrintImage
			select a).First();
		return PrintActivityHelper.ParseSpecificPages(studioWindow, pages);
	}

	private void PrintActivity_OnBeginPrint(object sender, BeginPrintEventArgs e)
	{
		OnPrintJobStarting(new EventArgs());
	}

	private void PrintActivity_OnPrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		e.HasMorePages = PrintActivityHelper.OnPrint(_activityImages, out var pageVisual, e.PrintableArea, _printLayout, forPreview: false);
		e.PageVisual = (UIElement)(object)pageVisual;
	}

	private void PrintActivity_OnEndPrint(object sender, EndPrintEventArgs e)
	{
		bool showError = LogPrintError(e.Error);
		PrintActivityHelper.OnEndPrint(_activityImagesFolder);
		OnPrintJobCompleted(new PrintJobCompletedArgs(showError));
	}

	private void PrintDocument_OnBeginPrint(object sender, BeginPrintEventArgs e)
	{
		OnPrintJobStarting(new EventArgs());
		_oldTransform = ((UIElement)DataLoggingPortal).RenderTransform;
	}

	private void PrintDocument_OnPrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		Size printableArea = e.PrintableArea;
		double width = printableArea.Width;
		Size printableArea2 = e.PrintableArea;
		FrameworkElement val = GenerateDataLogPrintElement(width, printableArea2.Height, _printOptions);
		TransformGroup val2 = new TransformGroup();
		if (_printOptions[PrintOption.ForceLandscape])
		{
			Size printableArea3 = e.PrintableArea;
			double height = printableArea3.Height;
			Size printableArea4 = e.PrintableArea;
			if (height > printableArea4.Width)
			{
				Size printableArea5 = e.PrintableArea;
				double height2 = printableArea5.Height;
				Size printableArea6 = e.PrintableArea;
				val = GenerateDataLogPrintElement(height2, printableArea6.Width, _printOptions);
				TransformCollection children = val2.Children;
				RotateTransform val3 = new RotateTransform();
				val3.Angle = 90.0;
				((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val3);
				TransformCollection children2 = val2.Children;
				TranslateTransform val4 = new TranslateTransform();
				Size printableArea7 = e.PrintableArea;
				val4.X = printableArea7.Width;
				((PresentationFrameworkCollection<Transform>)(object)children2).Add((Transform)(object)val4);
			}
		}
		((UIElement)val).RenderTransform = (Transform)(object)val2;
		e.PageVisual = (UIElement)(object)val;
	}

	private void PrintDocument_OnEndPrint(object sender, EndPrintEventArgs e)
	{
		bool showError = LogPrintError(e.Error);
		RestoreOriginalDataLogElement();
		((UIElement)DataLoggingPortal).RenderTransform = _oldTransform;
		OnPrintJobCompleted(new PrintJobCompletedArgs(showError));
	}

	private static bool LogPrintError(Exception ex)
	{
		bool result = false;
		if (ex != null)
		{
			if (ex.InnerException == null)
			{
				X3Log.DebugLog.WriteLine("Printing Error. Message: " + ex.Message);
			}
			else
			{
				X3Log.DebugLog.ReportError(ex.InnerException, "Printing Error. Message: " + ex.Message + " \nStackTrace: " + ex.StackTrace);
			}
			result = true;
		}
		return result;
	}

	private FrameworkElement GenerateDataLogPrintElement(double width, double height, PrintOptions options)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		PrintMode = true;
		FrameworkElement dataLoggingPortal = (FrameworkElement)(object)DataLoggingPortal;
		if (options[PrintOption.ShowDatalogConfigurationPalette])
		{
			VisualTreeWalker.FindAncestorOfType<StudioWindow>((DependencyObject)(object)this);
			if (_paletteGrid == null)
			{
				DependencyObject parent = ((FrameworkElement)Palette).Parent;
				_paletteGrid = (Grid)(object)((parent is Grid) ? parent : null);
			}
			if (_paletteGrid != null)
			{
				((UIElement)DataLoggingPortal.PrintConfigurationPalette).Visibility = (Visibility)0;
				if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_paletteGrid).Children).Contains((UIElement)(object)Palette))
				{
					_oldPaletteMargin = ((FrameworkElement)Palette).Margin;
					_oldPaletteContainingGridMargin = ((FrameworkElement)Palette.ContainerGrid).Margin;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_paletteGrid).Children).Remove((UIElement)(object)Palette);
					((FrameworkElement)Palette).Margin = new Thickness(0.0);
					((FrameworkElement)Palette.ContainerGrid).Margin = new Thickness(0.0);
					DataLoggingPortal.PrintConfigurationPalette.Child = (UIElement)(object)Palette;
				}
			}
		}
		if (options[PrintOption.ShowDatalogLegend])
		{
			((UIElement)DataLoggingPortal.PrintLegend).Visibility = (Visibility)0;
			DataLoggingPortal.PrintLegendItemsControl.ItemsSource = DataLoggingPortal.ViewModel.NonCurveFitDataSets;
		}
		((FrameworkElement)DataLoggingPortal).Width = width;
		((FrameworkElement)DataLoggingPortal).Height = height;
		((UIElement)DataLoggingPortal).UpdateLayout();
		return dataLoggingPortal;
	}

	private void RestoreOriginalDataLogElement()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		PrintMode = false;
		((UIElement)DataLoggingPortal.PrintConfigurationPalette).Visibility = (Visibility)1;
		if (_paletteGrid != null)
		{
			DataLoggingPortal.PrintConfigurationPalette.Child = null;
			((FrameworkElement)Palette).Margin = _oldPaletteMargin;
			((FrameworkElement)Palette.ContainerGrid).Margin = _oldPaletteContainingGridMargin;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_paletteGrid).Children).Add((UIElement)(object)Palette);
			_paletteGrid = null;
		}
		((UIElement)DataLoggingPortal.PrintLegend).Visibility = (Visibility)1;
		NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal.DataLoggingPortal dataLoggingPortal = DataLoggingPortal;
		Size renderSize = ((UIElement)_scrollViewer).RenderSize;
		((FrameworkElement)dataLoggingPortal).Width = Math.Max(renderSize.Width - PortalOffset, 0.0);
		NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal.DataLoggingPortal dataLoggingPortal2 = DataLoggingPortal;
		Size renderSize2 = ((UIElement)_scrollViewer).RenderSize;
		((FrameworkElement)dataLoggingPortal2).Height = Math.Max(renderSize2.Height - PortalOffset, 0.0);
		((UIElement)DataLoggingPortal).UpdateLayout();
	}

	protected virtual void OnPrintJobCompleted(PrintJobCompletedArgs e)
	{
		if (PrintJobCompleted != null)
		{
			PrintJobCompleted(this, e);
		}
	}

	protected virtual void OnPrintJobStarting(EventArgs e)
	{
		if (PrintJobStarting != null)
		{
			PrintJobStarting(this, e);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				UserInterface.ActiveEditorChanged -= UserInterface_ActiveEditorChanged;
				TopLevelProjectProvider.PropertyChanged -= TopLevelProjectProvider_PropertyChanged;
				RefreshOscilloscopeMode();
			}
			base.Dispose(disposing);
		}
	}

	public void OnImportsSatisfied()
	{
	}

}
