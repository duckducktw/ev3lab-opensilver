using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ImageTools;
using ImageTools.Filtering;
using ImageTools.IO;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.App;

namespace NationalInstruments.X3.TestApp;

public partial class Page : UserControl, IFullScreenVideo, IPage, IRootView, IShowX3Dialog, IDebugAssertLog, IGetContextHelpWindow, IHaveGlassSheet, IHaveImageLoader
{
	public RootView RootView => _rootView;
	public Grid FullScreenVideoGrid => _fullScreenVideoGrid;








	public ChildWindow ContextHelpWindow
	{
		get
		{
			if (RootView != null)
			{
				return RootView.ContextHelpWindow;
			}
			return null;
		}
	}

	public bool IsGlassShown => RootView.GlassVisible;

	public event EventHandler<EventArgs> RootAppLostFocus;

	public Page()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).LostFocus += Page_LostFocus;
		((UIElement)this).MouseRightButtonDown += Page_MouseRightButtonDown;
	}

	private void Page_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void Page_LostFocus(object sender, RoutedEventArgs e)
	{
		RaiseRootAppLostFocus();
	}

	private void RaiseRootAppLostFocus()
	{
		if (RootAppLostFocus != null)
		{
			RootAppLostFocus(this, new EventArgs());
		}
	}

	public void ShowErrorDialog(ErrorType errorType)
	{
		string message = string.Empty;
		switch (errorType)
		{
		case ErrorType.GenericError:
			message = MessagesWarningsErrors.GenericError + " || " + NIMessageBox.LastMessage;
			break;
		case ErrorType.BadImageError:
			message = MessagesWarningsErrors.BadImageFileError;
			break;
		case ErrorType.BadVideoError:
			message = MessagesWarningsErrors.BadVideoFileError;
			break;
		case ErrorType.BadSoundError:
			message = MessagesWarningsErrors.BadSoundFileError;
			break;
		case ErrorType.NoVideoError:
			message = MessagesWarningsErrors.NoVideoError;
			break;
		case ErrorType.NoSoundError:
			message = MessagesWarningsErrors.NoSoundError;
			break;
		}
		MessageDialog.ShowError(message);
	}

	public void ShowCrashDialog(string pathToCrashLog, Action action)
	{
		MessageDialog.ShowError(MessagesWarningsErrors.CrashLogMessage + Environment.NewLine + pathToCrashLog, GeneralEditor.OkButton, action);
	}

	public void DebugLogAssert(bool assertion, string message)
	{
		X3Log.DebugLog.Assert(assertion, message);
	}

	public byte[] ResizeImage(BitmapImage image)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WriteableBitmap bitmap = new WriteableBitmap((BitmapSource)(object)image);
		ExtendedImage image2 = bitmap.ToImage();
		using (MemoryStream memoryStream = new MemoryStream())
		{
			ReadOnlyCollection<IImageEncoder> availableEncoders = Encoders.GetAvailableEncoders();
			IImageEncoder imageEncoder = availableEncoders.FirstOrDefault((IImageEncoder enc) => enc.IsSupportedFileExtension("JPG"));
			if (imageEncoder != null)
			{
				try
				{
					image2 = Resize(image2, 1920, 1080);
					imageEncoder.Encode(image2, memoryStream);
					return memoryStream.ToArray();
				}
				catch
				{
					return null;
				}
			}
		}
		return null;
	}

	private static ExtendedImage Resize(ExtendedImage image, int maxWidth, int maxHeight)
	{
		if (image.PixelWidth <= maxWidth && image.PixelHeight <= maxHeight)
		{
			return image;
		}
		double num = Math.Min((double)maxWidth / (double)image.PixelWidth, (double)maxHeight / (double)image.PixelHeight);
		return ExtendedImage.Resize(image, (int)((double)image.PixelWidth * num), (int)((double)image.PixelHeight * num), new NearestNeighborResizer());
	}

	public void LoadImage(BitmapImage image)
	{
		_imageLoader.Source = (ImageSource)(object)image;
		((UIElement)_imageLoader).UpdateLayout();
	}

}
