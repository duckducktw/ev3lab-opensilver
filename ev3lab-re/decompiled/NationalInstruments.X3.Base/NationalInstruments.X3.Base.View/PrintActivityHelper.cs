using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Printing;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Base.View;

public static class PrintActivityHelper
{
	public static List<List<PrintOptionDescription>> ActivityPrintOptions
	{
		get
		{
			List<List<PrintOptionDescription>> list = new List<List<PrintOptionDescription>>();
			list.Add(PrintOptions.PrintAllPagesOrCurrentOptions);
			list.Add(PrintOptions.PrintBuildingInstructionsOptions);
			return list;
		}
	}

	public static List<List<PrintOptionDescription>> ActivityTeacherPrintOptions
	{
		get
		{
			List<List<PrintOptionDescription>> list = new List<List<PrintOptionDescription>>();
			list.Add(PrintOptions.PrintAllPagesOrCurrentOptions);
			list.Add(PrintOptions.PrintBuildingInstructionsOptions);
			list.Add(PrintOptions.PrintStudentAndTeacherOptions);
			return list;
		}
	}

	public static TransformGroup GetActivityPrintTransform(FrameworkElement fe, double width, double height)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		TransformGroup val = new TransformGroup();
		double centerY = 0.0;
		double num = 1.0;
		num = Math.Min(1.0, Math.Min(width / fe.ActualWidth, height / fe.ActualHeight));
		TransformCollection children = val.Children;
		ScaleTransform val2 = new ScaleTransform();
		val2.ScaleX = num;
		val2.ScaleY = num;
		val2.CenterY = centerY;
		((PresentationFrameworkCollection<Transform>)(object)children).Add((Transform)(object)val2);
		return val;
	}

	public static bool ActivityHasSlides(ICreatePrintImage studioWindow, FrameworkElement activityControl)
	{
		return studioWindow?.ActivityHasSlides() ?? false;
	}

	public static WriteableBitmap Preview(ICreatePrintImage studioWindow, PrintDocument printDocument, string documentName, PrintOptions printOptions, bool printActivity, List<int> specificPages, PrintLayout printLayout, double width, double height, string currentPageImage, bool currentSlideWithBuildInstructions)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		SavedSlidePosition savedSlidePosition = null;
		if (studioWindow != null)
		{
			savedSlidePosition = studioWindow.GetCurrentSlideIndex();
		}
		bool flag = currentPageImage != null && !currentSlideWithBuildInstructions;
		string text = null;
		if (!flag)
		{
			text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		}
		int maxImages = -1;
		switch (printLayout)
		{
		case PrintLayout.Single:
		case PrintLayout.SingleLandscape:
			maxImages = 1;
			break;
		case PrintLayout.Double:
		case PrintLayout.DoubleLandscape:
			maxImages = 2;
			break;
		case PrintLayout.Quadruple:
		case PrintLayout.QuadrupleLandscape:
			maxImages = 4;
			break;
		case PrintLayout.Sextuple:
		case PrintLayout.SextupleLandscape:
			maxImages = 6;
			break;
		}
		IEnumerator<string> activityImages;
		if (!flag)
		{
			WriteOutImages(studioWindow, studioWindow.GetActivityControl(), text, out activityImages, printOptions, specificPages, maxImages, null, currentSlideWithBuildInstructions, savedSlidePosition);
		}
		else
		{
			IEnumerable<string> enumerable = Directory.EnumerateFiles(Path.GetDirectoryName(currentPageImage));
			activityImages = enumerable.GetEnumerator();
			activityImages.MoveNext();
		}
		OnPrint(activityImages, out var pageVisual, new Size(width, height), printLayout, forPreview: true);
		WriteableBitmap result;
		if (studioWindow != null)
		{
			result = studioWindow.CreatePrintPreviewImage(pageVisual);
			studioWindow.SetCurrentSlideIndex(savedSlidePosition);
			if (!flag)
			{
				try
				{
					foreach (string item in Directory.EnumerateFiles(text))
					{
						File.Delete(item);
					}
					Directory.Delete(text);
				}
				catch
				{
				}
			}
		}
		else
		{
			result = null;
		}
		return result;
	}

	public static bool WriteOutImages(ICreatePrintImage studioWindow, FrameworkElement activityControl, string activityImagesFolder, out IEnumerator<string> activityImages, PrintOptions printOptions, List<int> specificPages, int maxImages, Action<int, int> updateUIActionValueMax, bool currentSlideWithBuildInstructions, SavedSlidePosition currentSlide)
	{
		activityImages = null;
		if (studioWindow != null)
		{
			studioWindow.PrintActivityImages(activityControl, printOptions, activityImagesFolder, specificPages, maxImages, updateUIActionValueMax, currentSlideWithBuildInstructions, currentSlide);
			IEnumerable<string> enumerable = Directory.EnumerateFiles(activityImagesFolder);
			int num = enumerable.Count();
			activityImages = enumerable.GetEnumerator();
			activityImages.MoveNext();
			return num != 0;
		}
		return false;
	}

	public static bool OnPrint(IEnumerator<string> activityImages, out Grid pageVisual, Size printableArea, PrintLayout printLayout, bool forPreview)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Expected Obj, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected Obj, but got Unknown
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Expected Obj, but got Unknown
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected Obj, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Expected Obj, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Expected Obj, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected Obj, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected Obj, but got Unknown
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Expected Obj, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Expected Obj, but got Unknown
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Expected Obj, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Expected Obj, but got Unknown
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Expected Obj, but got Unknown
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Expected Obj, but got Unknown
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Expected Obj, but got Unknown
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Expected Obj, but got Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Expected Obj, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Expected Obj, but got Unknown
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Expected Obj, but got Unknown
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Expected Obj, but got Unknown
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Expected Obj, but got Unknown
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Expected Obj, but got Unknown
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Expected Obj, but got Unknown
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Expected Obj, but got Unknown
		//IL_0ca7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Expected Obj, but got Unknown
		//IL_0d7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Expected Obj, but got Unknown
		//IL_0f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Expected Obj, but got Unknown
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Expected Obj, but got Unknown
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Expected Obj, but got Unknown
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Expected Obj, but got Unknown
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfa: Expected Obj, but got Unknown
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Expected Obj, but got Unknown
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f85: Expected Obj, but got Unknown
		//IL_0f9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Expected Obj, but got Unknown
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aae: Expected Obj, but got Unknown
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Expected Obj, but got Unknown
		//IL_0e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Expected Obj, but got Unknown
		//IL_100b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Expected Obj, but got Unknown
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1d: Expected Obj, but got Unknown
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eac: Expected Obj, but got Unknown
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_105c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1063: Expected Obj, but got Unknown
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_108f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Expected Obj, but got Unknown
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Expected Obj, but got Unknown
		//IL_10e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Expected Obj, but got Unknown
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_1149: Expected Obj, but got Unknown
		//IL_1160: Unknown result type (might be due to invalid IL or missing references)
		//IL_1175: Unknown result type (might be due to invalid IL or missing references)
		pageVisual = null;
		if (activityImages.Current == null)
		{
			return false;
		}
		double num = Math.Max(printableArea.Height, printableArea.Width);
		Grid val = new Grid();
		((FrameworkElement)val).Width = num;
		((FrameworkElement)val).Height = num;
		Grid val2 = val;
		((FrameworkElement)val2).FlowDirection = (FlowDirection)Application.Current.Resources[(object)"ApplicationFlowDirection"];
		Grid val3 = new Grid();
		((FrameworkElement)val3).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)val3).VerticalAlignment = (VerticalAlignment)0;
		Grid val4 = val3;
		int num2 = 0;
		if (!forPreview)
		{
			((FrameworkElement)val4).HorizontalAlignment = (HorizontalAlignment)Application.Current.Resources[(object)"ApplicationFlowAlignment"];
		}
		if (printLayout == PrintLayout.Single || printLayout == PrintLayout.Double || printLayout == PrintLayout.Quadruple || printLayout == PrintLayout.Sextuple)
		{
			((FrameworkElement)val4).Width = printableArea.Width;
			((FrameworkElement)val4).Height = printableArea.Height;
		}
		else
		{
			((FrameworkElement)val4).Width = printableArea.Height;
			((FrameworkElement)val4).Height = printableArea.Width;
			if (!forPreview)
			{
				TransformGroup val5 = new TransformGroup();
				RotateTransform val6 = new RotateTransform();
				val6.Angle = 90.0;
				val6.CenterX = ((FrameworkElement)val4).Width / 2.0;
				val6.CenterY = ((FrameworkElement)val4).Height / 2.0;
				RotateTransform val7 = val6;
				TranslateTransform val9;
				if ((int)((FrameworkElement)val4).HorizontalAlignment == 0)
				{
					TranslateTransform val8 = new TranslateTransform();
					val8.X = 0.0 - (((FrameworkElement)val4).Width / 2.0 - ((FrameworkElement)val4).Height / 2.0);
					val8.Y = 0.0 - (((FrameworkElement)val4).Height / 2.0 - ((FrameworkElement)val4).Width / 2.0);
					val9 = val8;
				}
				else
				{
					TranslateTransform val10 = new TranslateTransform();
					val10.X = ((FrameworkElement)val4).Width / 2.0 - ((FrameworkElement)val4).Height / 2.0;
					val10.Y = 0.0 - (((FrameworkElement)val4).Height / 2.0 - ((FrameworkElement)val4).Width / 2.0);
					val9 = val10;
				}
				((PresentationFrameworkCollection<Transform>)(object)val5.Children).Add((Transform)(object)val7);
				((PresentationFrameworkCollection<Transform>)(object)val5.Children).Add((Transform)(object)val9);
				((UIElement)val4).RenderTransform = (Transform)(object)val5;
			}
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Add((UIElement)(object)val4);
		switch (printLayout)
		{
		case PrintLayout.Single:
			num2 = 1;
			break;
		case PrintLayout.Double:
		{
			num2 = 2;
			RowDefinitionCollection rowDefinitions10 = val4.RowDefinitions;
			RowDefinition val31 = new RowDefinition();
			val31.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions10).Add(val31);
			RowDefinitionCollection rowDefinitions11 = val4.RowDefinitions;
			RowDefinition val32 = new RowDefinition();
			val32.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions11).Add(val32);
			break;
		}
		case PrintLayout.Quadruple:
		{
			num2 = 4;
			RowDefinitionCollection rowDefinitions8 = val4.RowDefinitions;
			RowDefinition val27 = new RowDefinition();
			val27.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions8).Add(val27);
			RowDefinitionCollection rowDefinitions9 = val4.RowDefinitions;
			RowDefinition val28 = new RowDefinition();
			val28.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions9).Add(val28);
			ColumnDefinitionCollection columnDefinitions10 = val4.ColumnDefinitions;
			ColumnDefinition val29 = new ColumnDefinition();
			val29.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions10).Add(val29);
			ColumnDefinitionCollection columnDefinitions11 = val4.ColumnDefinitions;
			ColumnDefinition val30 = new ColumnDefinition();
			val30.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions11).Add(val30);
			break;
		}
		case PrintLayout.Sextuple:
		{
			num2 = 6;
			RowDefinitionCollection rowDefinitions5 = val4.RowDefinitions;
			RowDefinition val22 = new RowDefinition();
			val22.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions5).Add(val22);
			RowDefinitionCollection rowDefinitions6 = val4.RowDefinitions;
			RowDefinition val23 = new RowDefinition();
			val23.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions6).Add(val23);
			RowDefinitionCollection rowDefinitions7 = val4.RowDefinitions;
			RowDefinition val24 = new RowDefinition();
			val24.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions7).Add(val24);
			ColumnDefinitionCollection columnDefinitions8 = val4.ColumnDefinitions;
			ColumnDefinition val25 = new ColumnDefinition();
			val25.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions8).Add(val25);
			ColumnDefinitionCollection columnDefinitions9 = val4.ColumnDefinitions;
			ColumnDefinition val26 = new ColumnDefinition();
			val26.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions9).Add(val26);
			break;
		}
		case PrintLayout.SingleLandscape:
			num2 = 1;
			break;
		case PrintLayout.DoubleLandscape:
		{
			num2 = 2;
			ColumnDefinitionCollection columnDefinitions6 = val4.ColumnDefinitions;
			ColumnDefinition val20 = new ColumnDefinition();
			val20.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions6).Add(val20);
			ColumnDefinitionCollection columnDefinitions7 = val4.ColumnDefinitions;
			ColumnDefinition val21 = new ColumnDefinition();
			val21.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions7).Add(val21);
			break;
		}
		case PrintLayout.QuadrupleLandscape:
		{
			num2 = 4;
			RowDefinitionCollection rowDefinitions3 = val4.RowDefinitions;
			RowDefinition val16 = new RowDefinition();
			val16.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions3).Add(val16);
			RowDefinitionCollection rowDefinitions4 = val4.RowDefinitions;
			RowDefinition val17 = new RowDefinition();
			val17.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions4).Add(val17);
			ColumnDefinitionCollection columnDefinitions4 = val4.ColumnDefinitions;
			ColumnDefinition val18 = new ColumnDefinition();
			val18.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions4).Add(val18);
			ColumnDefinitionCollection columnDefinitions5 = val4.ColumnDefinitions;
			ColumnDefinition val19 = new ColumnDefinition();
			val19.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions5).Add(val19);
			break;
		}
		case PrintLayout.SextupleLandscape:
		{
			num2 = 6;
			RowDefinitionCollection rowDefinitions = val4.RowDefinitions;
			RowDefinition val11 = new RowDefinition();
			val11.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions).Add(val11);
			RowDefinitionCollection rowDefinitions2 = val4.RowDefinitions;
			RowDefinition val12 = new RowDefinition();
			val12.Height = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)rowDefinitions2).Add(val12);
			ColumnDefinitionCollection columnDefinitions = val4.ColumnDefinitions;
			ColumnDefinition val13 = new ColumnDefinition();
			val13.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions).Add(val13);
			ColumnDefinitionCollection columnDefinitions2 = val4.ColumnDefinitions;
			ColumnDefinition val14 = new ColumnDefinition();
			val14.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions2).Add(val14);
			ColumnDefinitionCollection columnDefinitions3 = val4.ColumnDefinitions;
			ColumnDefinition val15 = new ColumnDefinition();
			val15.Width = new GridLength(1.0, (GridUnitType)2);
			((PresentationFrameworkCollection<ColumnDefinition>)(object)columnDefinitions3).Add(val15);
			break;
		}
		}
		List<Image> list = new List<Image>();
		int num3 = 0;
		while (activityImages.Current != null && num3 < num2)
		{
			BitmapImage bitmap = BitmapImageFromByteArray(File.ReadAllBytes(activityImages.Current));
			((DependencyObject)Application.Current.RootVisual).Dispatcher.BeginInvoke((Action)(() =>
			{
				((IHaveImageLoader)Application.Current.RootVisual).LoadImage(bitmap);
			}));
			Image val33 = new Image();
			val33.Source = (ImageSource)(object)bitmap;
			val33.Stretch = (Stretch)2;
			((FrameworkElement)val33).MaxWidth = ((BitmapSource)bitmap).PixelWidth;
			((FrameworkElement)val33).MaxHeight = ((BitmapSource)bitmap).PixelHeight;
			((FrameworkElement)val33).Margin = new Thickness(1.0);
			Image item = val33;
			list.Add(item);
			activityImages.MoveNext();
			num3++;
		}
		switch (printLayout)
		{
		case PrintLayout.Single:
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)list[0]);
			break;
		case PrintLayout.Double:
		{
			Border val70 = new Border();
			val70.BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)val70).Margin = new Thickness(1.0);
			val70.BorderThickness = new Thickness(1.0);
			Border val71 = val70;
			val71.Child = (UIElement)(object)list[0];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val71);
			if (list.Count > 1)
			{
				Border val72 = new Border();
				val72.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val72).Margin = new Thickness(1.0);
				val72.BorderThickness = new Thickness(1.0);
				Border val73 = val72;
				val73.Child = (UIElement)(object)list[1];
				Grid.SetRow((FrameworkElement)(object)val73, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val73);
			}
			break;
		}
		case PrintLayout.Quadruple:
		{
			Border val74 = new Border();
			val74.BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)val74).Margin = new Thickness(1.0);
			val74.BorderThickness = new Thickness(1.0);
			Border val75 = val74;
			val75.Child = (UIElement)(object)list[0];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val75);
			if (list.Count > 1)
			{
				Border val76 = new Border();
				val76.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val76).Margin = new Thickness(1.0);
				val76.BorderThickness = new Thickness(1.0);
				Border val77 = val76;
				val77.Child = (UIElement)(object)list[1];
				Grid.SetColumn((FrameworkElement)(object)val77, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val77);
			}
			if (list.Count > 2)
			{
				Border val78 = new Border();
				val78.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val78).Margin = new Thickness(1.0);
				val78.BorderThickness = new Thickness(1.0);
				Border val79 = val78;
				val79.Child = (UIElement)(object)list[2];
				Grid.SetRow((FrameworkElement)(object)val79, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val79);
			}
			if (list.Count > 3)
			{
				Border val80 = new Border();
				val80.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val80).Margin = new Thickness(1.0);
				val80.BorderThickness = new Thickness(1.0);
				Border val81 = val80;
				val81.Child = (UIElement)(object)list[3];
				Grid.SetColumn((FrameworkElement)(object)val81, 1);
				Grid.SetRow((FrameworkElement)(object)val81, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val81);
			}
			break;
		}
		case PrintLayout.Sextuple:
		{
			Border val50 = new Border();
			val50.BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)val50).Margin = new Thickness(1.0);
			val50.BorderThickness = new Thickness(1.0);
			Border val51 = val50;
			val51.Child = (UIElement)(object)list[0];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val51);
			if (list.Count > 1)
			{
				Border val52 = new Border();
				val52.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val52).Margin = new Thickness(1.0);
				val52.BorderThickness = new Thickness(1.0);
				Border val53 = val52;
				val53.Child = (UIElement)(object)list[1];
				Grid.SetColumn((FrameworkElement)(object)val53, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val53);
			}
			if (list.Count > 2)
			{
				Border val54 = new Border();
				val54.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val54).Margin = new Thickness(1.0);
				val54.BorderThickness = new Thickness(1.0);
				Border val55 = val54;
				val55.Child = (UIElement)(object)list[2];
				Grid.SetRow((FrameworkElement)(object)val55, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val55);
			}
			if (list.Count > 3)
			{
				Border val56 = new Border();
				val56.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val56).Margin = new Thickness(1.0);
				val56.BorderThickness = new Thickness(1.0);
				Border val57 = val56;
				val57.Child = (UIElement)(object)list[3];
				Grid.SetColumn((FrameworkElement)(object)val57, 1);
				Grid.SetRow((FrameworkElement)(object)val57, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val57);
			}
			if (list.Count > 4)
			{
				Border val58 = new Border();
				val58.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val58).Margin = new Thickness(1.0);
				val58.BorderThickness = new Thickness(1.0);
				Border val59 = val58;
				val59.Child = (UIElement)(object)list[4];
				Grid.SetRow((FrameworkElement)(object)val59, 2);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val59);
			}
			if (list.Count > 5)
			{
				Border val60 = new Border();
				val60.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val60).Margin = new Thickness(1.0);
				val60.BorderThickness = new Thickness(1.0);
				Border val61 = val60;
				val61.Child = (UIElement)(object)list[5];
				Grid.SetColumn((FrameworkElement)(object)val61, 1);
				Grid.SetRow((FrameworkElement)(object)val61, 2);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val61);
			}
			break;
		}
		case PrintLayout.SingleLandscape:
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)list[0]);
			break;
		case PrintLayout.DoubleLandscape:
		{
			Border val46 = new Border();
			val46.BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)val46).Margin = new Thickness(1.0);
			val46.BorderThickness = new Thickness(1.0);
			Border val47 = val46;
			val47.Child = (UIElement)(object)list[0];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val47);
			if (list.Count > 1)
			{
				Border val48 = new Border();
				val48.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val48).Margin = new Thickness(1.0);
				val48.BorderThickness = new Thickness(1.0);
				Border val49 = val48;
				val49.Child = (UIElement)(object)list[1];
				Grid.SetColumn((FrameworkElement)(object)val49, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val49);
			}
			break;
		}
		case PrintLayout.QuadrupleLandscape:
		{
			Border val62 = new Border();
			val62.BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)val62).Margin = new Thickness(1.0);
			val62.BorderThickness = new Thickness(1.0);
			Border val63 = val62;
			val63.Child = (UIElement)(object)list[0];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val63);
			if (list.Count > 1)
			{
				Border val64 = new Border();
				val64.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val64).Margin = new Thickness(1.0);
				val64.BorderThickness = new Thickness(1.0);
				Border val65 = val64;
				val65.Child = (UIElement)(object)list[1];
				Grid.SetColumn((FrameworkElement)(object)val65, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val65);
			}
			if (list.Count > 2)
			{
				Border val66 = new Border();
				val66.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val66).Margin = new Thickness(1.0);
				val66.BorderThickness = new Thickness(1.0);
				Border val67 = val66;
				val67.Child = (UIElement)(object)list[2];
				Grid.SetRow((FrameworkElement)(object)val67, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val67);
			}
			if (list.Count > 3)
			{
				Border val68 = new Border();
				val68.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val68).Margin = new Thickness(1.0);
				val68.BorderThickness = new Thickness(1.0);
				Border val69 = val68;
				val69.Child = (UIElement)(object)list[3];
				Grid.SetColumn((FrameworkElement)(object)val69, 1);
				Grid.SetRow((FrameworkElement)(object)val69, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val69);
			}
			break;
		}
		case PrintLayout.SextupleLandscape:
		{
			Border val34 = new Border();
			val34.BorderBrush = (Brush)(object)Brushes.Black;
			((FrameworkElement)val34).Margin = new Thickness(1.0);
			val34.BorderThickness = new Thickness(1.0);
			Border val35 = val34;
			val35.Child = (UIElement)(object)list[0];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val35);
			if (list.Count > 1)
			{
				Border val36 = new Border();
				val36.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val36).Margin = new Thickness(1.0);
				val36.BorderThickness = new Thickness(1.0);
				Border val37 = val36;
				val37.Child = (UIElement)(object)list[1];
				Grid.SetColumn((FrameworkElement)(object)val37, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val37);
			}
			if (list.Count > 2)
			{
				Border val38 = new Border();
				val38.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val38).Margin = new Thickness(1.0);
				val38.BorderThickness = new Thickness(1.0);
				Border val39 = val38;
				val39.Child = (UIElement)(object)list[2];
				Grid.SetColumn((FrameworkElement)(object)val39, 2);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val39);
			}
			if (list.Count > 3)
			{
				Border val40 = new Border();
				val40.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val40).Margin = new Thickness(1.0);
				val40.BorderThickness = new Thickness(1.0);
				Border val41 = val40;
				val41.Child = (UIElement)(object)list[3];
				Grid.SetRow((FrameworkElement)(object)val41, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val41);
			}
			if (list.Count > 4)
			{
				Border val42 = new Border();
				val42.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val42).Margin = new Thickness(1.0);
				val42.BorderThickness = new Thickness(1.0);
				Border val43 = val42;
				val43.Child = (UIElement)(object)list[4];
				Grid.SetColumn((FrameworkElement)(object)val43, 1);
				Grid.SetRow((FrameworkElement)(object)val43, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val43);
			}
			if (list.Count > 5)
			{
				Border val44 = new Border();
				val44.BorderBrush = (Brush)(object)Brushes.Black;
				((FrameworkElement)val44).Margin = new Thickness(1.0);
				val44.BorderThickness = new Thickness(1.0);
				Border val45 = val44;
				val45.Child = (UIElement)(object)list[5];
				Grid.SetColumn((FrameworkElement)(object)val45, 2);
				Grid.SetRow((FrameworkElement)(object)val45, 1);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val4).Children).Add((UIElement)(object)val45);
			}
			break;
		}
		}
		pageVisual = val2;
		return activityImages.Current != null;
	}

	private static BitmapImage BitmapImageFromByteArray(byte[] data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		BitmapImage val = new BitmapImage();
		using MemoryStream source = new MemoryStream(data);
		((BitmapSource)val).SetSource((Stream)source);
		return val;
	}

	public static void OnEndPrint(string activityImagesFolder)
	{
		try
		{
			foreach (string item in Directory.EnumerateFiles(activityImagesFolder))
			{
				File.Delete(item);
			}
			Directory.Delete(activityImagesFolder);
		}
		catch
		{
		}
	}

	public static List<int> ParseSpecificPages(ICreatePrintImage studioWindow, string pages)
	{
		return studioWindow?.ParseSpecificPages(pages);
	}
}
