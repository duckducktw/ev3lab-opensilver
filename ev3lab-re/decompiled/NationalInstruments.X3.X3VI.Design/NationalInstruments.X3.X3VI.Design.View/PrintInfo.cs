using System.Collections.Generic;
using System.Windows;
using System.Windows.Printing;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View;

public class PrintInfo
{
	public ICreatePrintImage StudioWindow { get; set; }

	public FrameworkElement ActivityControl { get; set; }

	public IPrintable PrintableDocument { get; set; }

	public PrintDocument PrintDocument { get; set; }

	public string DocumentName { get; set; }

	public PrintOptions PrintOptions { get; set; }

	public List<int> SpecificPages { get; set; }

	public PrintLayout PrintLayout { get; set; }

	public bool DoVectorPrinting { get; set; }

	public SavedSlidePosition SavedSlidePosition { get; set; }

	public bool CurrentSlideWithBuildInstructions { get; set; }

	public PrintInfo(ICreatePrintImage studioWindow, FrameworkElement activityControl, IPrintable printableDocument, PrintDocument printDocument, string documentName, PrintOptions printOptions, List<int> specificPages, PrintLayout printLayout, bool doVectorPrinting, SavedSlidePosition savedSlidePosition, bool currentSlideWithBuildInstructions)
	{
		StudioWindow = studioWindow;
		ActivityControl = activityControl;
		PrintableDocument = printableDocument;
		PrintDocument = printDocument;
		DocumentName = documentName;
		PrintOptions = printOptions;
		SpecificPages = specificPages;
		PrintLayout = printLayout;
		DoVectorPrinting = doVectorPrinting;
		SavedSlidePosition = savedSlidePosition;
		CurrentSlideWithBuildInstructions = currentSlideWithBuildInstructions;
	}
}
