using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using ImageTools;
using ImageTools.IO;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleWebcamControl : UserControl, ISimpleControl, INotifyPropertyChanged
{
	public static readonly DependencyProperty ImageFileNameProperty = DependencyProperty.Register("ImageFileName", typeof(string), typeof(SimpleWebcamControl), new PropertyMetadata((PropertyChangedCallback)ImageFileNameChanged));

	private bool _startVideoCapture;

	private bool _timerOn;
















	[Import]
	public WebcamSingleton WebcamSingleton { get; set; }

	private WebcamSimpleData ViewModel => (WebcamSimpleData)((FrameworkElement)this).DataContext;

	public event PropertyChangedEventHandler PropertyChanged;

	public SimpleWebcamControl()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(ImageFileNameProperty, new Binding("ImageFileName"));
		((FrameworkElement)this).Loaded += SimpleWebcamControl_FirstLoaded;
		((FrameworkElement)this).Unloaded += SimpleWebcamControl_Unloaded;
		((FrameworkElement)this).LayoutUpdated += SimpleWebcamControl_LayoutUpdated;
	}

	private void SimpleWebcamControl_Unloaded(object sender, RoutedEventArgs e)
	{
		if (WebcamSingleton != null)
		{
			WebcamSingleton.Stop((FrameworkElement)(object)this);
		}
	}

	private void SimpleWebcamControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SimpleWebcamControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private static void ImageFileNameChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		SimpleWebcamControl simpleWebcamControl = (SimpleWebcamControl)sender;
		simpleWebcamControl.ImageFileNameChanged(e.NewValue as string);
	}

	private void ImageFileNameChanged(string fileName)
	{
		if (fileName == null)
		{
			_image.Source = null;
			return;
		}
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
		if (guidedHelpViewModel != null && guidedHelpViewModel.MediaDictionary.ContainsKey(fileName))
		{
			byte[] fileData = guidedHelpViewModel.MediaDictionary.GetFileData(fileName);
			if (fileData != null)
			{
				using (MemoryStream stream = new MemoryStream(fileData))
				{
					BitmapImage source = VerifyFileHelper.CreateBitmap(stream, () =>
					{
						_image.Source = null;
						ViewModel.ImageFileName = null;
						MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
					});
					_image.Source = (ImageSource)(object)source;
					return;
				}
			}
			_image.Source = null;
			ViewModel.ImageFileName = null;
			MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
		}
		else
		{
			_image.Source = null;
			MessageDialog.ShowError(MessagesWarningsErrors.ActivityImageNotFoundInProjectError);
		}
	}

	public void SetMode(bool editMode)
	{
		if (editMode)
		{
			VisualStateManager.GoToState((Control)(object)this, "EditMode", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ViewMode", false);
		}
	}

	private void StartVideoCapture_Click(object sender, RoutedEventArgs e)
	{
		if (!_startVideoCapture)
		{
			if (WebcamSingleton.HasSource)
			{
				StartVideoCapture();
				return;
			}
			_startVideoCapture = true;
			((UIElement)_connectingToCameraMessageBox).Visibility = (Visibility)0;
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
			((UIElement)this).UpdateLayout();
		}
	}

	private void SimpleWebcamControl_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		if (_startVideoCapture && !_timerOn)
		{
			_timerOn = true;
			DispatcherTimer val = new DispatcherTimer();
			val.Interval = new TimeSpan(0, 0, 0, 0, 35);
			val.Tick += DisplayMessageTimer_Tick;
			val.Start();
		}
	}

	private void DisplayMessageTimer_Tick(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DispatcherTimer val = (DispatcherTimer)sender;
		val.Tick -= DisplayMessageTimer_Tick;
		val.Stop();
		StartVideoCapture();
		_timerOn = false;
		_startVideoCapture = false;
	}

	private void StartVideoCapture()
	{
		bool flag = WebcamSingleton.StartWebcam((FrameworkElement)(object)this);
		((UIElement)_connectingToCameraMessageBox).Visibility = (Visibility)1;
		if (!flag)
		{
			((UIElement)_errorGrid).Visibility = (Visibility)0;
			((UIElement)_webcamGrid).Visibility = (Visibility)1;
			((UIElement)_webcamBusyIndicator).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_errorGrid).Visibility = (Visibility)1;
			((UIElement)_webcamGrid).Visibility = (Visibility)0;
			((UIElement)_webcamBusyIndicator).Visibility = (Visibility)0;
			((Shape)_videoRect).Fill = (Brush)(object)WebcamSingleton.VideoBrush;
		}
	}

	private void _errorOkButton_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)_webcamBusyIndicator).Visibility = (Visibility)1;
	}

	private void _takeSnapshot_Click(object sender, RoutedEventArgs e)
	{
		if (WebcamSingleton.TakeSnapshot(Capture_CaptureImageCompleted, Capture_CaptureFailed))
		{
			((UIElement)_webcamBusyIndicator).Visibility = (Visibility)1;
		}
	}

	private void Capture_CaptureImageCompleted(object sender, CaptureImageCompletedEventArgs e)
	{
		if (!((AsyncCompletedEventArgs)(object)e).Cancelled && ((AsyncCompletedEventArgs)(object)e).Error == null)
		{
			WriteableBitmap result = e.Result;
			ExtendedImage image = result.ToImage();
			using MemoryStream memoryStream = new MemoryStream();
			ReadOnlyCollection<IImageEncoder> availableEncoders = Encoders.GetAvailableEncoders();
			IImageEncoder imageEncoder = availableEncoders.FirstOrDefault((IImageEncoder enc) => enc.IsSupportedFileExtension("PNG"));
			if (imageEncoder != null)
			{
				try
				{
					image = ActivityControl.Resize(image, 1920, 1080);
					imageEncoder.Encode(image, memoryStream);
					string fileName = "Webcam-" + string.Format(X3Localizer.Culture, "{0:u}", new object[1] { DateTime.Now }).Replace(':', '_') + ".PNG";
					MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
					((WebcamSimpleData)((FrameworkElement)this).DataContext).ImageFileName = mediaDictionary.AddFile(fileName, memoryStream.ToArray());
				}
				catch
				{
					MessageDialog.ShowError(MessagesWarningsErrors.GenericError);
					((WebcamSimpleData)((FrameworkElement)this).DataContext).ImageFileName = null;
				}
			}
			else
			{
				((WebcamSimpleData)((FrameworkElement)this).DataContext).ImageFileName = null;
			}
		}
		WebcamSingleton.RemoveHandlers(Capture_CaptureImageCompleted, Capture_CaptureFailed);
		WebcamSingleton.Stop((FrameworkElement)(object)this);
	}

	private void Capture_CaptureFailed(object sender, ExceptionRoutedEventArgs e)
	{
		WebcamSingleton.RemoveHandlers(Capture_CaptureImageCompleted, Capture_CaptureFailed);
		WebcamSingleton.Stop((FrameworkElement)(object)this);
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	[DebuggerNonUserCode]
	static SimpleWebcamControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
