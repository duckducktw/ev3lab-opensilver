using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.GuidedHelpFramework.Model;

public static class ImageHelper
{
	public const int ImageNotFoundHeight = 20;

	public const int ImageNotFoundWidth = 20;

	private static BitmapImage _imageNotFound = new BitmapImage(new Uri("/NationalInstruments.GuidedHelpFramework.Model;component/Resources/ImageNotFound.png", UriKind.RelativeOrAbsolute));

	public static BitmapImage ImageNotFound => _imageNotFound;

	public static BitmapImage ConvertBase64ToImage(string base64)
	{
		if (!string.IsNullOrEmpty(base64))
		{
			try
			{
				byte[] data = Convert.FromBase64String(base64);
				return BitmapImageFromByteArray(data);
			}
			catch
			{
			}
		}
		return null;
	}

	public static Image MakeImageNotFoundImage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Image val = new Image();
		val.Source = (ImageSource)(object)ImageNotFound;
		((FrameworkElement)val).Height = 20.0;
		((FrameworkElement)val).Width = 20.0;
		return val;
	}

	public static BitmapImage BitmapImageFromByteArray(byte[] data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		BitmapImage val = new BitmapImage();
		using MemoryStream source = new MemoryStream(data);
		((BitmapSource)val).SetSource((Stream)source);
		return val;
	}

	public static Size EnsureImageMaxSize(BitmapImage image, double maxWidth, double maxHeight)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return EnsureMaxSize(((BitmapSource)image).PixelWidth, ((BitmapSource)image).PixelHeight, maxWidth, maxHeight);
	}

	public static Size EnsureMaxSize(int currentWidth, int currentHeight, double maxWidth, double maxHeight)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((double)currentWidth < maxWidth && (double)currentHeight < maxHeight)
		{
			return new Size((double)currentWidth, (double)currentHeight);
		}
		return StretchToFitRetainRatio(currentWidth, currentHeight, maxWidth, maxHeight);
	}

	public static Size StretchToFitRetainRatio(int currentWidth, int currentHeight, double newWidth, double newHeight)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		double num = newWidth / (double)currentWidth;
		double num2 = newHeight / (double)currentHeight;
		double num3 = ((num < num2) ? num : num2);
		return new Size(num3 * (double)currentWidth, num3 * (double)currentHeight);
	}

	static ImageHelper()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
	}
}
