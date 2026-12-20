using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.PluginInterfaces;

public static class VerifyFileHelper
{
	public static BitmapImage CreateBitmap(Stream stream, Action onImageFailed)
	{
		return CreateBitmap(stream, onImageFailed, null);
	}

	public static BitmapImage CreateBitmap(Stream stream, Action onImageFailed, Action onImageSucceeded)
	{
		return CreateBitmapInternal(stream, null, onImageFailed, (byte[] emptyArray) =>
		{
			if (onImageSucceeded != null)
			{
				onImageSucceeded();
			}
		});
	}

	public static BitmapImage CreateBitmapAndLimitDimensions(byte[] data, Action onImageFailed, Action<byte[]> onImageSucceeded)
	{
		using MemoryStream imageDataStream = new MemoryStream(data);
		return CreateBitmapInternal(imageDataStream, data, onImageFailed, onImageSucceeded);
	}

	private static BitmapImage CreateBitmapInternal(Stream imageDataStream, byte[] imageData, Action onImageFailed, Action<byte[]> onImageSucceeded)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		byte[] originalDataToBeResized = imageData;
		RoutedEventHandler imageOpenedHandler = null;
		ExceptionRoutedEventHandler imageFailedHandler = null;
		imageOpenedHandler = (object s, RoutedEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			BitmapImage val4 = (BitmapImage)s;
			val4.ImageOpened -= imageOpenedHandler;
			val4.ImageFailed -= imageFailedHandler;
			if (onImageSucceeded != null)
			{
				onImageSucceeded(originalDataToBeResized);
			}
		};
		imageFailedHandler = (object s, ExceptionRoutedEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			BitmapImage val4 = (BitmapImage)s;
			val4.ImageOpened -= imageOpenedHandler;
			val4.ImageFailed -= imageFailedHandler;
			if (onImageFailed != null)
			{
				onImageFailed();
			}
		};
		if (imageData != null)
		{
			BitmapImage val = new BitmapImage();
			val.CreateOptions = (BitmapCreateOptions)0;
			BitmapImage image = val;
			((BitmapSource)image).SetSource(imageDataStream);
			byte[] array = null;
			if (((BitmapSource)image).PixelHeight > 1080 || ((BitmapSource)image).PixelWidth > 1920)
			{
				array = ((IHaveImageLoader)Application.Current.RootVisual).ResizeImage(image);
				if (array != null)
				{
					using MemoryStream source = new MemoryStream(array);
					originalDataToBeResized = array;
					BitmapImage val2 = new BitmapImage();
					val2.ImageOpened += imageOpenedHandler;
					val2.ImageFailed += imageFailedHandler;
					((BitmapSource)val2).SetSource((Stream)source);
					image = val2;
				}
				else
				{
					image.ImageOpened += imageOpenedHandler;
					image.ImageFailed += imageFailedHandler;
					((BitmapSource)image).SetSource(imageDataStream);
				}
			}
			else
			{
				image.ImageOpened += imageOpenedHandler;
				image.ImageFailed += imageFailedHandler;
				((BitmapSource)image).SetSource(imageDataStream);
			}
			((DependencyObject)Application.Current.RootVisual).Dispatcher.BeginInvoke((Action)(() =>
			{
				((IHaveImageLoader)Application.Current.RootVisual).LoadImage(image);
			}));
			return image;
		}
		BitmapImage val3 = new BitmapImage();
		val3.CreateOptions = (BitmapCreateOptions)0;
		BitmapImage image2 = val3;
		image2.ImageOpened += imageOpenedHandler;
		image2.ImageFailed += imageFailedHandler;
		((BitmapSource)image2).SetSource(imageDataStream);
		((DependencyObject)Application.Current.RootVisual).Dispatcher.BeginInvoke((Action)(() =>
		{
			((IHaveImageLoader)Application.Current.RootVisual).LoadImage(image2);
		}));
		return image2;
	}

	public static void SetMediaElementSource(MediaElement mediaElement, Stream stream, Action onMediaFailed)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		RoutedEventHandler mediaOpenedHandler = null;
		EventHandler<ExceptionRoutedEventArgs> mediaFailedHandler = null;
		mediaOpenedHandler = (object s, RoutedEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			MediaElement val = (MediaElement)s;
			val.MediaOpened -= mediaOpenedHandler;
			val.MediaFailed -= mediaFailedHandler;
		};
		mediaFailedHandler = (object s, ExceptionRoutedEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			MediaElement val = (MediaElement)s;
			val.MediaOpened -= mediaOpenedHandler;
			val.MediaFailed -= mediaFailedHandler;
			onMediaFailed();
		};
		mediaElement.MediaOpened += mediaOpenedHandler;
		mediaElement.MediaFailed += mediaFailedHandler;
		mediaElement.SetSource(stream);
	}
}
