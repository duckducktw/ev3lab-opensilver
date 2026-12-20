using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Printing;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.Designer;

namespace NationalInstruments.X3.X3VI.Design;

public class X3DataflowDiagramCanvas : DataflowDiagramCanvas, IDesignerParent, IPrintable
{
	private TranslateTransform _diagramResetTransform;

	private Rect _diagramSize;

	private Transform _oldDiagramTransform;

	private Transform _oldScrollViewerTransform;

	private PrintOptions _printOptions;

	private PrintLayout _printLayout;

	private string _activityImagesFolder;

	private IEnumerator<string> _activityImages;

	public X3DiagramCanvasHelper X3DiagramCanvasHelper
	{
		get
		{
			if (DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this) is X3VIDiagramControl x3VIDiagramControl)
			{
				return x3VIDiagramControl.X3DiagramCanvasHelper;
			}
			return null;
		}
	}

	private bool GraphProgrammingDocument => ((X3VIDocument)DesignerEditControl.GetDesigner((DependencyObject)(object)this).DocumentEditor.EditorInfo.Document).IsGraphProgrammingDocument;

	public override ReparentingStyle ReparentingStyle => base.ReparentingStyle;

	public List<List<PrintOptionDescription>> AvailablePrintOptions
	{
		get
		{
			List<List<PrintOptionDescription>> list = new List<List<PrintOptionDescription>>();
			list.Add(PrintOptions.DiagramContentOptions);
			list.Add(PrintOptions.ForceLandscapeOptions);
			return list;
		}
	}

	public List<PrintOptionDescription> AvailablePrintTypeOptions => PrintOptions.PrintProgramOrContentOptions;

	public event EventHandler<PrintJobCompletedArgs> PrintJobCompleted;

	public event EventHandler PrintJobStarting;

	public X3DataflowDiagramCanvas()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		DesignerSurfaceProperties.SetSnapToGrid((DependencyObject)(object)this, snapToGrid: true);
		DesignerSurfaceProperties.SetSnapToGridSize((DependencyObject)(object)this, new Size(1.0, 1.0));
		DesignerSurfaceProperties.SetShowControlAdorners((DependencyObject)(object)this, show: true);
		DesignerSurfaceProperties.SetHighlightDesignerParents((DependencyObject)(object)this, val: false);
	}

	protected override void OnLoadedInitialize()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoadedInitialize();
		if (GraphProgrammingDocument)
		{
			OffsetPadding = new Thickness(0.0);
		}
	}

	public override bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return base.CanAddChildren(infos);
	}

	public override bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return base.CanRemoveChildren(infos);
	}

	public override void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		using (IActiveTransaction transaction = X3DiagramCanvasHelper.BeginInnerTransactionIfNecessary(this, "AddChildren"))
		{
			base.AddChildren(infos);
			transaction.CheckNullCommit();
		}
		X3DiagramCanvasHelper.SetReparenting(reparenting: true);
	}

	public override void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		X3DiagramCanvasHelper.RemoveChildren(infos, this, GraphProgrammingDocument);
		base.RemoveChildren(infos);
		X3DiagramCanvasHelper.SetReparenting(reparenting: true);
	}

	public override void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
		base.FinishPlacement(infos);
		X3DiagramCanvasHelper.FinishPlacement();
	}

	public void CanceledTransactionFinishPlacement()
	{
		if (X3DiagramCanvasHelper != null)
		{
			X3DiagramCanvasHelper.FinishPlacement();
		}
	}

	public override void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		if (X3DiagramCanvasHelper.ShouldRun(this))
		{
			X3DiagramCanvasHelper.UpdatePositions(infos, this, GraphProgrammingDocument);
		}
		else
		{
			base.UpdatePositions(infos);
		}
		X3DiagramCanvasHelper.SetReparenting(reparenting: false);
	}

	public WriteableBitmap Preview(PrintDocument printDocument, string documentName, PrintOptions printOptions, bool printActivity, List<int> specificPages, PrintLayout printLayout, double width, double height, string currentPageImage, bool currentSlideWithBuildInstructions)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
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
			CalculateDiagramMeasurements();
			FrameworkElement diagramPrintElement = GetDiagramPrintElement(printOptions);
			TransformGroup diagramPrintTransform = GetDiagramPrintTransform(1056.0, 816.0, printOptions);
			TransformCollection children = diagramPrintTransform.Children;
			ScaleTransform val2 = new ScaleTransform();
			val2.ScaleX = width / 1056.0;
			val2.ScaleY = height / 816.0;
			((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val2);
			val = new WriteableBitmap(Convert.ToInt32(width), Convert.ToInt32(height));
			val.Render((UIElement)(object)diagramPrintElement, (Transform)(object)diagramPrintTransform);
			val.Invalidate();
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
		CalculateDiagramMeasurements();
		_oldDiagramTransform = ((UIElement)this).RenderTransform;
		_oldScrollViewerTransform = ((UIElement)DesignerEditControl.GetDesigner((DependencyObject)(object)this).ScrollViewer).RenderTransform;
	}

	private void PrintDocument_OnPrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement diagramPrintElement = GetDiagramPrintElement(_printOptions);
		Size printableArea = e.PrintableArea;
		double width = printableArea.Width;
		Size printableArea2 = e.PrintableArea;
		TransformGroup diagramPrintTransform = GetDiagramPrintTransform(width, printableArea2.Height, _printOptions);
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
				diagramPrintTransform = GetDiagramPrintTransform(height2, printableArea6.Width, _printOptions);
				TransformCollection children = diagramPrintTransform.Children;
				RotateTransform val = new RotateTransform();
				val.Angle = 90.0;
				((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val);
				TransformCollection children2 = diagramPrintTransform.Children;
				TranslateTransform val2 = new TranslateTransform();
				Size printableArea7 = e.PrintableArea;
				val2.X = printableArea7.Width;
				((PresentationFrameworkCollection<Transform>)(object)children2).Add((Transform)(object)val2);
			}
		}
		((UIElement)diagramPrintElement).RenderTransform = (Transform)(object)diagramPrintTransform;
		e.PageVisual = (UIElement)(object)diagramPrintElement;
	}

	private void PrintDocument_OnEndPrint(object sender, EndPrintEventArgs e)
	{
		bool showError = LogPrintError(e.Error);
		((UIElement)this).RenderTransform = _oldDiagramTransform;
		((UIElement)DesignerEditControl.GetDesigner((DependencyObject)(object)this).ScrollViewer).RenderTransform = _oldScrollViewerTransform;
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

	private void CalculateDiagramMeasurements()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		_diagramSize = default;
		Point val = new Point(double.PositiveInfinity, double.PositiveInfinity);
		bool flag = false;
		foreach (Element diagramChild in DiagramChildren)
		{
			if (diagramChild is Node { Bounds: var bounds } node)
			{
				if (bounds.Left < val.X)
				{
					Rect bounds2 = node.Bounds;
					val.X = bounds2.Left;
				}
				Rect bounds3 = node.Bounds;
				if (bounds3.Top < val.Y)
				{
					Rect bounds4 = node.Bounds;
					val.Y = bounds4.Top;
				}
				if (!flag)
				{
					ref Rect diagramSize = ref _diagramSize;
					Rect bounds5 = node.Bounds;
					diagramSize.X = bounds5.X;
					ref Rect diagramSize2 = ref _diagramSize;
					Rect bounds6 = node.Bounds;
					diagramSize2.Y = bounds6.Y;
					ref Rect diagramSize3 = ref _diagramSize;
					Rect bounds7 = node.Bounds;
					diagramSize3.Width = bounds7.Width;
					ref Rect diagramSize4 = ref _diagramSize;
					Rect bounds8 = node.Bounds;
					diagramSize4.Height = bounds8.Height;
					flag = true;
				}
				else
				{
					_diagramSize.Union(node.Bounds);
				}
			}
		}
		if (double.IsInfinity(val.X) || double.IsInfinity(val.Y))
		{
			val = default;
		}
		TranslateTransform val2 = new TranslateTransform();
		Point offset = Offset;
		val2.X = 0.0 - (offset.X + val.X);
		Point offset2 = Offset;
		val2.Y = 0.0 - (offset2.Y + val.Y);
		_diagramResetTransform = val2;
	}

	private FrameworkElement GetDiagramPrintElement(PrintOptions options)
	{
		if (options[PrintOption.ShowEntireDiagram])
		{
			return (FrameworkElement)(object)this;
		}
		return (FrameworkElement)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).ScrollViewer;
	}

	private TransformGroup GetDiagramPrintTransform(double width, double height, PrintOptions options)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		TransformGroup val = new TransformGroup();
		double centerY = 0.0;
		double num = 1.0;
		if (options[PrintOption.ShowEntireDiagram])
		{
			((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)_diagramResetTransform);
			TransformCollection children = val.Children;
			TranslateTransform val2 = new TranslateTransform();
			val2.X = 0.0;
			val2.Y = 0.5 * height - 0.5 * _diagramSize.Height;
			((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val2);
			num = Math.Min(1.0, Math.Min(width / _diagramSize.Width, height / _diagramSize.Height));
			centerY = 0.5 * height;
		}
		else
		{
			FrameworkElement scrollViewer = (FrameworkElement)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)this).ScrollViewer;
			num = Math.Min(1.0, Math.Min(width / scrollViewer.ActualWidth, height / scrollViewer.ActualHeight));
		}
		TransformCollection children2 = val.Children;
		ScaleTransform val3 = new ScaleTransform();
		val3.ScaleX = num;
		val3.ScaleY = num;
		val3.CenterY = centerY;
		((PresentationFrameworkCollection<Transform>)(object)children2).Add((Transform)(object)val3);
		return val;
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
}
