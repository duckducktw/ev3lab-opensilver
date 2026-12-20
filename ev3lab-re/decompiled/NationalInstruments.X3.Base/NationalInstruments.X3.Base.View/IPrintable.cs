using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Printing;

namespace NationalInstruments.X3.Base.View;

public interface IPrintable
{
	List<List<PrintOptionDescription>> AvailablePrintOptions { get; }

	List<PrintOptionDescription> AvailablePrintTypeOptions { get; }

	event EventHandler<PrintJobCompletedArgs> PrintJobCompleted;

	event EventHandler PrintJobStarting;

	WriteableBitmap Preview(PrintDocument printDocument, string documentName, PrintOptions printOptions, bool printActivity, List<int> specificPages, PrintLayout printLayout, double width, double height, string currentPageImage, bool currentSlideWithBuildInstructions);

	void Print(PrintDocument printDocument, string documentName, PrintOptions printOptions, bool doVectorPrinting);

	void PrintActivity(PrintDocument printDocument, string documentName, bool doVectorPrinting, string activityImagesFolder);

	void PrePrintActivity(ICreatePrintImage studioWindow, FrameworkElement activityControl, PrintOptions printOptions, List<int> specificPages, PrintLayout printLayout, string activityImagesFolder, Action<int, int> updateUIActionValueMax, bool currentSlideWithBuildInstructions, SavedSlidePosition currentSlide);

	void SetActivityImagesForCurrentPagePrint(string currentPageImagePath, PrintLayout printLayout);

	List<int> ParseSpecificPages(string pages);
}
