using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Base.View;

public interface ICreatePrintImage
{
	FrameworkElement GetActivityControl();

	SavedSlidePosition GetCurrentSlideIndex();

	void SetCurrentSlideIndex(SavedSlidePosition savedSlidePosition);

	WriteableBitmap CreatePrintPreviewImage(Grid pageVisual);

	string PrintCurrentPage(PrintOptions options, string currentPageTempFolder);

	void PrintActivityImages(FrameworkElement activityControl, PrintOptions options, string activityImagesFolder, List<int> specificPages, int maxImages, Action<int, int> updateUIActionValueMax, bool currentSlideWithBuildInstructions, SavedSlidePosition currentSlide);

	List<int> ParseSpecificPages(string pages);

	bool ActivityHasSlides();

	bool HasBuildingInstructionSlides();
}
