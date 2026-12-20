using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.ProjectOrigin;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.PluginInterfaces.View;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleVideoControl : UserControl, ISimpleControl, IPartImportsSatisfiedNotification
{
	private bool _thumbnailMakingMode;
















	[Import]
	public RelativePathSupport RelativePathSupport { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IClient Client { get; set; }

	public SimpleVideoControl()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		InitializeComponent();
		Uri uri = new Uri("NationalInstruments.X3.ActivityEditor.Design;component/View/SimpleControls/Resources/video-thumbnail-icon.png", UriKind.Relative);
		using (Stream stream = Application.GetResourceStream(uri).Result.Stream)
		{
			BitmapImage source = VerifyFileHelper.CreateBitmap(stream, () =>
			{
			});
			_fakeThumbnailImage.Source = (ImageSource)(object)source;
		}
		ResetVideoSource();
		((FrameworkElement)this).Loaded += SimpleVideoControl_FirstLoaded;
		((FrameworkElement)this).DataContextChanged += SimpleVideoControl_DataContextChanged;
	}

	public void OnImportsSatisfied()
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			((UIElement)DiskBrowseButton).Visibility = (Visibility)0;
			((UIElement)DiskImageOverlayBrowseButton).Visibility = (Visibility)0;
			((UIElement)BrowseButton).Visibility = (Visibility)1;
			((UIElement)ImageOverlayBrowseButton).Visibility = (Visibility)1;
		}
	}

	private void SimpleVideoControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SimpleVideoControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			_videoControl.DisplayDebuggingInfo = ConfigTokens.DeveloperMode;
			if (VisualTreeWalker.FindAncestorOrSelfDataContextOfType<FakeViewModelForThumbnail>((FrameworkElement)(object)this) != null)
			{
				_thumbnailMakingMode = true;
				return;
			}
			((UIElement)_fakeThumbnailImage).Visibility = (Visibility)1;
			((UIElement)_mainGrid).Visibility = (Visibility)0;
		}
	}

	private void SimpleVideoControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null && !_thumbnailMakingMode)
		{
			ResetVideoSource();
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

	private void ResetVideoSource()
	{
		if (_thumbnailMakingMode)
		{
			return;
		}
		VideoSimpleData videoSimpleData = ((FrameworkElement)this).DataContext as VideoSimpleData;
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
		if (guidedHelpViewModel == null)
		{
			if (videoSimpleData != null && videoSimpleData.ImageOverlayFileName != null)
			{
				_videoControl.SetImageOverlay(GetImageData(videoSimpleData.ImageOverlayFileName));
				((UIElement)_fakeThumbnailImage).Visibility = (Visibility)1;
				((UIElement)_mainGrid).Visibility = (Visibility)0;
			}
		}
		else if (videoSimpleData == null || (videoSimpleData.VideoFileName == null && videoSimpleData.ImageOverlayFileName == null))
		{
			_videoControl.ClearOverlayImageAndVideoSource();
		}
		else if (videoSimpleData.VideoFileName == null && videoSimpleData.ImageOverlayFileName != null)
		{
			_videoControl.SetImageOverlay(GetImageData(videoSimpleData.ImageOverlayFileName));
		}
		else if (videoSimpleData.VideoFileName != null && videoSimpleData.ImageOverlayFileName == null)
		{
			_videoControl.ClearOverlayImageAndVideoSource();
			_videoControl.Internal.VideoOpenedOrFailed += _videoControl_VideoOpened;
			_videoControl.SetVideoSource(GetVideoStream(videoSimpleData.VideoFileName));
		}
		else
		{
			_videoControl.Internal.VideoOpenedOrFailed += _videoControl_VideoOpened;
			_videoControl.SetVideoSourceImageAndOverlay(GetVideoStream(videoSimpleData.VideoFileName), GetImageData(videoSimpleData.ImageOverlayFileName));
		}
	}

	private void _videoControl_VideoOpened(object sender, EventArgs e)
	{
		_videoControl.Internal.VideoOpenedOrFailed -= _videoControl_VideoOpened;
		GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)this);
		((UIElement)LayoutRoot).UpdateLayout();
	}

	private byte[] GetImageData(string imageFileName)
	{
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
		if (!string.IsNullOrEmpty(imageFileName) && mediaDictionary.FileKeyDictionary.ContainsKey(imageFileName))
		{
			return mediaDictionary.GetFileData(imageFileName);
		}
		return null;
	}

	private Stream GetVideoStream(string videoFileName)
	{
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
		if (!string.IsNullOrEmpty(videoFileName) && mediaDictionary.FileKeyDictionary.ContainsKey(videoFileName))
		{
			return mediaDictionary.GetFileStream(videoFileName);
		}
		return null;
	}

	private void SelectVideo_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.Video;
		ofd.ShowDialog((bool result) =>
		{
			string videoFileName = null;
			try
			{
				if (!result)
				{
					return;
				}
				byte[] data;
				using (FileStream fileStream = ofd.File.OpenRead())
				{
					using (BinaryReader binaryReader = new BinaryReader(fileStream))
					{
						data = binaryReader.ReadBytes((int)fileStream.Length);
					}
					fileStream.Close();
				}
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
				videoFileName = mediaDictionary.AddFile(ofd.File.Name, data);
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Video File in the Activity Editor > SimpleVideoControl" + ex);
			}
			VideoSimpleData videoSimpleData = (VideoSimpleData)((FrameworkElement)this).DataContext;
			videoSimpleData.VideoFileName = videoFileName;
			ResetVideoSource();
		});
	}

	private void SelectImageOverlay_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.Image;
		ofd.ShowDialog((bool result) =>
		{
			string fileName = null;
			try
			{
				if (result)
				{
					byte[] data;
					using (FileStream fileStream = ofd.File.OpenRead())
					{
						using (BinaryReader binaryReader = new BinaryReader(fileStream))
						{
							data = binaryReader.ReadBytes((int)fileStream.Length);
						}
						fileStream.Close();
					}
					VerifyFileHelper.CreateBitmapAndLimitDimensions(data, () =>
					{
						MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
						ResetVideoSource();
					}, (byte[] newData) =>
					{
						MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
						fileName = mediaDictionary.AddFile(ofd.File.Name, newData);
						VideoSimpleData videoSimpleData = (VideoSimpleData)((FrameworkElement)this).DataContext;
						videoSimpleData.ImageOverlayFileName = fileName;
						ResetVideoSource();
					});
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Video File in the Activity Editor > SimpleVideoControl" + ex);
				ResetVideoSource();
			}
		});
	}

	private void SelectDiskVideo_Click(object sender, RoutedEventArgs e)
	{
		VideoSimpleData simpleData = (VideoSimpleData)((FrameworkElement)this).DataContext;
		DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Video, (string[] array) =>
		{
			if (array.Length > 0)
			{
				string text = array[0];
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
				string videoFileName = mediaDictionary.AddPath(Path.GetFileName(text), text);
				simpleData.VideoFileName = videoFileName;
				ResetVideoSource();
			}
		});
		diskFileChildWindow.Show();
	}

	private void SelectDiskImageOverlay_Click(object sender, RoutedEventArgs e)
	{
		VideoSimpleData simpleData = (VideoSimpleData)((FrameworkElement)this).DataContext;
		DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Image, (string[] array) =>
		{
			if (array.Length > 0)
			{
				string text = array[0];
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
				string imageOverlayFileName = mediaDictionary.AddPath(Path.GetFileName(text), text);
				simpleData.ImageOverlayFileName = imageOverlayFileName;
				ResetVideoSource();
			}
		});
		diskFileChildWindow.Show();
	}

}
