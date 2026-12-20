using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.ProjectOrigin;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.PluginInterfaces.View;
using NationalInstruments.X3.X3VI.Design.View.VariablesConstants;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public partial class ProjectPropertiesControl : UserControl, IWeakEventListener, IPartImportsSatisfiedNotification
{
	private enum DialogFileType
	{
		Image,
		Video
	}

	private const string ProjectDescriptionFileName = "___ProjectDescription";

	private const string ProjectThumbnailImageFileName = "___ProjectThumbnail";

	private const string ProjectImageFileName = "___ProjectImage";

	private const string ProjectVideoFileName = "___ProjectVideo";

	private const string ProjectVideoOverlayImageFileName = "___ProjectVideoOverlayImage";

	private const string LinkProjectThumbnailImageFileName = "___LinkProjectThumbnail";

	private const string LinkProjectImageFileName = "___LinkProjectImage";

	private const string LinkProjectVideoFileName = "___LinkProjectVideo";

	private const string LinkProjectVideoOverlayImageFileName = "___LinkProjectVideoOverlayImage";

	private const string CopyPastePrefix = "ev3CopyPaste_2F5A6079-D977-436E-8804-AEC9FA6FC876";

	private bool _saveTitleChangesHandlerSet;

	private bool _saveDescriptionChangesHandlerSet;










































	[Import]
	public X3Editor X3Editor { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ProjectImportExport ProjectImportExport { get; set; }

	[Import]
	public RelativePathSupport RelativePathSupport { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	[Import]
	public ProjectMediaSizeHelper ProjectMediaSizeHelper { get; set; }

	public ProjectPageViewModel ViewModel => ((FrameworkElement)this).DataContext as ProjectPageViewModel;

	public ProjectPropertiesControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += ProjectPropertiesControl_FirstLoaded;
	}

	public void OnImportsSatisfied()
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			((UIElement)ThumbnailImageSelectorButton).Visibility = (Visibility)1;
			((UIElement)ImageSelectorButton).Visibility = (Visibility)1;
			((UIElement)VideoSelectorButton).Visibility = (Visibility)1;
			((UIElement)VideoImageOverlayButton).Visibility = (Visibility)1;
			((UIElement)LinkThumbnailImageSelectorButton).Visibility = (Visibility)0;
			((UIElement)LinkImageSelectorButton).Visibility = (Visibility)0;
			((UIElement)LinkVideoSelectorButton).Visibility = (Visibility)0;
			((UIElement)LinkVideoImageOverlayButton).Visibility = (Visibility)0;
		}
	}

	private void ProjectPropertiesControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= ProjectPropertiesControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			ICompositionHost host = editSite.Host;
			host.CompositionContainer.SatisfyImportsOnce(this);
			((FrameworkElement)this).DataContext = new ProjectPageViewModel(host);
			host.CompositionContainer.SatisfyImportsOnce(this);
			editSite.UserInterface.ActiveDocumentChanged += HandleActiveDocumentChanged;
			RefreshForNewProject();
			DocumentManager.PropertyChanged += DocumentManager_PropertyChanged;
			if (ConfigTokens.DeveloperMode)
			{
				TabItem tabItem = new TabItem();
				tabItem.Header = "All Files(Developer)";
				((FrameworkElement)tabItem).Tag = "AllDeveloper";
				((FrameworkElement)tabItem).Style = (Style)((FrameworkElement)this).Resources[(object)"DarkGreyTabItemStyle"];
				TabItem tabItem2 = tabItem;
				((ContentControl)tabItem2).Content = (object)new Grid();
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_tabControl).Items).Add((object)tabItem2);
			}
			if (ConfigTokens.EducationVersion)
			{
				((UIElement)_shareButton).Visibility = (Visibility)1;
			}
			VideoControl.DisplayDebuggingInfo = ConfigTokens.DeveloperMode;
		}
	}

	private void HandleActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		if (e.ActiveDocument == null)
		{
			RefreshTabControl();
		}
	}

	private void DocumentManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActiveProject" && DocumentManager.ActiveProject != null)
		{
			RefreshForNewProject();
		}
	}

	private void RefreshForNewProject()
	{
		RefreshTabControl();
		RefreshProjectPropertiesVisual();
		WeakEventManagerBase<ITransactionManager, TransactionStateChangedEventManager>.AddListener(DocumentManager.ActiveProject.TransactionManager, this);
	}

	private void RefreshProjectPropertiesVisual()
	{
		ProjectTitle.Text = string.Empty;
		ProjectDescription.Text = string.Empty;
		ProjectThumbnailImage.Source = null;
		((UIElement)ProjectThumbnailImage).Visibility = (Visibility)1;
		ProjectImage.Source = null;
		((UIElement)ProjectImage).Visibility = (Visibility)1;
		VideoControl.ClearOverlayImageAndVideoSource();
		((UIElement)VideoControl).Visibility = (Visibility)1;
		((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)0;
		((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
		((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
		((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)1;
		((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
		((UIElement)RemoveThumbnailImageButton).Visibility = (Visibility)1;
		((UIElement)RemoveImageVideoButton).Visibility = (Visibility)1;
		((UIElement)VideoImageOverlayButtonMouseOverGrid).Visibility = (Visibility)1;
		((UIElement)VideoImageOverlayButtonGrid).Visibility = (Visibility)1;
		LoadProjectTitle();
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectDescription"))
		{
			LoadProjectDescription();
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectThumbnail"))
		{
			LoadProjectThumbnail();
		}
		else if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectThumbnail"))
		{
			LoadLinkProjectThumbnail();
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectImage"))
		{
			LoadProjectImage();
		}
		else if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectImage"))
		{
			LoadLinkProjectImage();
		}
		else if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectVideo"))
		{
			LoadProjectVideo();
		}
		else if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectVideo"))
		{
			LoadLinkProjectVideo();
		}
	}

	private void LoadProjectTitle()
	{
		string projectTitle = CurrentProjectSupport.GetProjectTitle();
		if (projectTitle != null)
		{
			ProjectTitle.Text = projectTitle;
			ProjectTitle.SelectionStart = projectTitle.Length;
		}
	}

	private void LoadProjectDescription()
	{
		try
		{
			using MemoryStream stream = ArbitraryFileHelper.ReadFileFromProject("___ProjectDescription");
			using StreamReader streamReader = new StreamReader(stream);
			string text = streamReader.ReadToEnd();
			if (text != ProjectDescription.Text)
			{
				ProjectDescription.Text = text;
				ProjectDescription.SelectionStart = text.Length;
			}
		}
		catch (Exception)
		{
		}
	}

	private void LoadProjectThumbnail()
	{
		try
		{
			using MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject("___ProjectThumbnail");
			ProjectMediaSizeHelper.ProjectThumbnailSizeBytes = memoryStream.Length;
			BitmapImage source = VerifyFileHelper.CreateBitmap(memoryStream, () =>
			{
				ProjectThumbnailImage.Source = null;
				((UIElement)ProjectThumbnailImage).Visibility = (Visibility)1;
				((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)0;
				((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)1;
				MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
			});
			ProjectThumbnailImage.Source = (ImageSource)(object)source;
			((UIElement)ProjectThumbnailImage).Visibility = (Visibility)0;
			((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)0;
		}
		catch (Exception)
		{
			ProjectThumbnailImage.Source = null;
			((UIElement)ProjectThumbnailImage).Visibility = (Visibility)1;
			((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)1;
		}
	}

	private void LoadLinkProjectThumbnail()
	{
		try
		{
			using MemoryStream stream = ArbitraryFileHelper.ReadFileFromProject("___LinkProjectThumbnail");
			using StreamReader streamReader = new StreamReader(stream);
			string path = streamReader.ReadToEnd();
			string path2 = RelativePathSupport.AbsolutizeMediaDictionaryPath(path);
			using FileStream stream2 = File.OpenRead(path2);
			BitmapImage source = VerifyFileHelper.CreateBitmap(stream2, () =>
			{
				ProjectThumbnailImage.Source = null;
				((UIElement)ProjectThumbnailImage).Visibility = (Visibility)1;
				((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)0;
				((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)1;
				MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
			});
			ProjectThumbnailImage.Source = (ImageSource)(object)source;
			((UIElement)ProjectThumbnailImage).Visibility = (Visibility)0;
			((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)0;
		}
		catch (Exception)
		{
			ProjectThumbnailImage.Source = null;
			((UIElement)ProjectThumbnailImage).Visibility = (Visibility)1;
			((UIElement)ThumbnailImageSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)RemoveThumbnailImageButtonGrid).Visibility = (Visibility)1;
		}
	}

	private void LoadProjectImage()
	{
		try
		{
			using MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject("___ProjectImage");
			ProjectMediaSizeHelper.ProjectImageSizeBytes = memoryStream.Length;
			BitmapImage source = VerifyFileHelper.CreateBitmap(memoryStream, () =>
			{
				ProjectImage.Source = null;
				((UIElement)ProjectImage).Visibility = (Visibility)1;
				((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
				((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
				((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
				MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
			});
			ProjectImage.Source = (ImageSource)(object)source;
			((UIElement)ProjectImage).Visibility = (Visibility)0;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)0;
		}
		catch (Exception)
		{
			ProjectImage.Source = null;
			((UIElement)ProjectImage).Visibility = (Visibility)1;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
		}
	}

	private void LoadLinkProjectImage()
	{
		try
		{
			using MemoryStream stream = ArbitraryFileHelper.ReadFileFromProject("___LinkProjectImage");
			using StreamReader streamReader = new StreamReader(stream);
			string path = streamReader.ReadToEnd();
			string path2 = RelativePathSupport.AbsolutizeMediaDictionaryPath(path);
			using FileStream stream2 = File.OpenRead(path2);
			BitmapImage source = VerifyFileHelper.CreateBitmap(stream2, () =>
			{
				ProjectImage.Source = null;
				((UIElement)ProjectImage).Visibility = (Visibility)1;
				((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
				((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
				((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
				MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
			});
			ProjectImage.Source = (ImageSource)(object)source;
			((UIElement)ProjectImage).Visibility = (Visibility)0;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)0;
		}
		catch (Exception)
		{
			ProjectImage.Source = null;
			((UIElement)ProjectImage).Visibility = (Visibility)1;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
		}
	}

	private void LoadProjectVideo()
	{
		try
		{
			MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject("___ProjectVideoOverlayImage");
			if (memoryStream != null)
			{
				ProjectMediaSizeHelper.ProjectVideoOverlaySizeBytes = memoryStream.Length;
				VideoControl.SetImageOverlay(memoryStream.ToArray());
			}
			MemoryStream memoryStream2 = ArbitraryFileHelper.ReadFileFromProject("___ProjectVideo");
			ProjectMediaSizeHelper.ProjectVideoSizeBytes = memoryStream2.Length;
			VideoControl.SetVideoSource(memoryStream2);
			((UIElement)VideoControl).Visibility = (Visibility)0;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)0;
			((UIElement)VideoImageOverlayButtonGrid).Visibility = (Visibility)0;
		}
		catch (Exception)
		{
			VideoControl.SetImageOverlay(null);
			VideoControl.SetVideoSource(null);
			((UIElement)VideoControl).Visibility = (Visibility)1;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
			((UIElement)VideoImageOverlayButtonGrid).Visibility = (Visibility)1;
		}
	}

	private void LoadLinkProjectVideo()
	{
		try
		{
			if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectVideoOverlayImage"))
			{
				using MemoryStream stream = ArbitraryFileHelper.ReadFileFromProject("___LinkProjectVideoOverlayImage");
				using StreamReader streamReader = new StreamReader(stream);
				string path = streamReader.ReadToEnd();
				string path2 = RelativePathSupport.AbsolutizeMediaDictionaryPath(path);
				VideoControl.SetImageOverlay(File.ReadAllBytes(path2));
			}
			using (MemoryStream stream2 = ArbitraryFileHelper.ReadFileFromProject("___LinkProjectVideo"))
			{
				using StreamReader streamReader2 = new StreamReader(stream2);
				string path3 = streamReader2.ReadToEnd();
				string path4 = RelativePathSupport.AbsolutizeMediaDictionaryPath(path3);
				VideoControl.SetVideoSource(File.OpenRead(path4));
			}
			((UIElement)VideoControl).Visibility = (Visibility)0;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)1;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)0;
			((UIElement)VideoImageOverlayButtonGrid).Visibility = (Visibility)0;
		}
		catch (Exception)
		{
			VideoControl.SetImageOverlay(null);
			VideoControl.SetVideoSource(null);
			((UIElement)VideoControl).Visibility = (Visibility)1;
			((UIElement)ImageSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)VideoSelectorButtonStackPanel).Visibility = (Visibility)0;
			((UIElement)RemoveImageVideoButtonGrid).Visibility = (Visibility)1;
			((UIElement)VideoImageOverlayButtonGrid).Visibility = (Visibility)1;
		}
	}

	private void ProjectTitle_GotFocus(object sender, RoutedEventArgs e)
	{
		if (!_saveTitleChangesHandlerSet)
		{
			AddSaveTitleChangesHandler();
		}
	}

	private void AddSaveTitleChangesHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		_saveTitleChangesHandlerSet = true;
		UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_SaveTitleText), true);
		WeakEventManagerBase<IPage, RootAppLostFocusEventManager>.AddListener((IPage)UIHelpers.RootVisual, this);
	}

	private void RemoveSaveTitleChangesHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		_saveTitleChangesHandlerSet = false;
		UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_SaveTitleText));
		WeakEventManagerBase<IPage, RootAppLostFocusEventManager>.RemoveListener((IPage)UIHelpers.RootVisual, this);
	}

	private void OnAnyLeftClick_SaveTitleText(object sender, MouseButtonEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget != null && !((DependencyObject)(object)ProjectTitle).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
		{
			SaveTitleText();
			RemoveSaveTitleChangesHandler();
			if (FocusManager.GetFocusedElement() == ProjectTitle)
			{
				((Control)_invisTextBoxForFocus).Focus();
			}
		}
	}

	private void SaveTitleText()
	{
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectTitle"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___ProjectTitle");
		}
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(ProjectTitle.Text);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		ArbitraryFileHelper.AddFileToProject("___ProjectTitle", memoryStream);
	}

	private void ProjectDescription_GotFocus(object sender, RoutedEventArgs e)
	{
		if (!_saveDescriptionChangesHandlerSet)
		{
			AddSaveDescriptionChangesHandler();
		}
	}

	private void AddSaveDescriptionChangesHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		_saveDescriptionChangesHandlerSet = true;
		UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_SaveDescriptionText), true);
		WeakEventManagerBase<IPage, RootAppLostFocusEventManager>.AddListener((IPage)UIHelpers.RootVisual, this);
	}

	private void RemoveSaveDescriptionChangesHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		_saveDescriptionChangesHandlerSet = false;
		UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_SaveDescriptionText));
		WeakEventManagerBase<IPage, RootAppLostFocusEventManager>.RemoveListener((IPage)UIHelpers.RootVisual, this);
	}

	private void OnAnyLeftClick_SaveDescriptionText(object sender, MouseButtonEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget != null && !((DependencyObject)(object)ProjectDescription).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
		{
			SaveDescriptionText();
			RemoveSaveDescriptionChangesHandler();
			if (FocusManager.GetFocusedElement() == ProjectDescription)
			{
				((Control)_invisTextBoxForFocus).Focus();
			}
		}
	}

	private void SaveDescriptionText()
	{
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectDescription"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___ProjectDescription");
		}
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(ProjectDescription.Text);
		streamWriter.Flush();
		memoryStream.Position = 0L;
		ArbitraryFileHelper.AddFileToProject("___ProjectDescription", memoryStream);
	}

	private static void OpenFileDialogHelper(IClient client, DialogFileType fileType, Action<byte[]> callbackWithBytes)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(client);
		ofd.Multiselect = false;
		if (fileType == DialogFileType.Image)
		{
			ofd.Filter = FileFilters.Image;
		}
		else
		{
			ofd.Filter = FileFilters.Video;
		}
		ofd.ShowDialog((bool result) =>
		{
			byte[] array = null;
			try
			{
				if (result)
				{
					using FileStream fileStream = ofd.File.OpenRead();
					using (BinaryReader binaryReader = new BinaryReader(fileStream))
					{
						array = binaryReader.ReadBytes((int)fileStream.Length);
					}
					fileStream.Close();
				}
			}
			catch (Exception ex)
			{
				array = null;
				Console.Error.WriteLine("Error Loading Image File project properties page: " + ex);
			}
			if (fileType == DialogFileType.Image && array != null)
			{
				VerifyFileHelper.CreateBitmapAndLimitDimensions(array, () =>
				{
					MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
					callbackWithBytes(null);
				}, (byte[] newData) =>
				{
					callbackWithBytes(newData);
				});
			}
			else
			{
				callbackWithBytes(array);
			}
		});
	}

	private void ImageVideoSelectorClick(string fileName, string linkFileName, DialogFileType dialogFileType, long currentFileSize)
	{
		OpenFileDialogHelper(Client, dialogFileType, (byte[] data) =>
		{
			if (data != null)
			{
				if (!ConfigTokens.AllowOver30MB && ProjectMediaSizeHelper.MediaDictionarySize + ProjectMediaSizeHelper.ProjectPropertiesMediaSize - currentFileSize + data.Length > 31457280)
				{
					MessageDialog.ShowError(MessagesWarningsErrors.ProjectSizeError);
				}
				else
				{
					if (ArbitraryFileHelper.DoesFileExistInProject(fileName))
					{
						ArbitraryFileHelper.DeleteFileFromProject(fileName);
					}
					if (ArbitraryFileHelper.DoesFileExistInProject(linkFileName))
					{
						ArbitraryFileHelper.DeleteFileFromProject(linkFileName);
					}
					if (dialogFileType == DialogFileType.Image)
					{
						VerifyFileHelper.CreateBitmapAndLimitDimensions(data, () =>
						{
							MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
							RefreshProjectPropertiesVisual();
						}, (byte[] newData) =>
						{
							using (MemoryStream stream2 = new MemoryStream(newData))
							{
								ArbitraryFileHelper.AddFileToProject(fileName, stream2);
							}
							RefreshProjectPropertiesVisual();
						});
					}
					else
					{
						using (MemoryStream stream = new MemoryStream(data))
						{
							ArbitraryFileHelper.AddFileToProject(fileName, stream);
						}
						RefreshProjectPropertiesVisual();
					}
				}
			}
		});
	}

	private void LinkImageVideoSelectorClick(string fileName, string linkFileName, DialogFileType dialogFileType)
	{
		DiskFileChildWindow.DiskFileType diskFileType = ((dialogFileType != DialogFileType.Image) ? DiskFileChildWindow.DiskFileType.Video : DiskFileChildWindow.DiskFileType.Image);
		DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, diskFileType, (string[] array) =>
		{
			if (array.Length > 0 && !string.IsNullOrEmpty(array[0]))
			{
				string diskFileName = array[0];
				if (ArbitraryFileHelper.DoesFileExistInProject(fileName))
				{
					ArbitraryFileHelper.DeleteFileFromProject(fileName);
				}
				if (ArbitraryFileHelper.DoesFileExistInProject(linkFileName))
				{
					ArbitraryFileHelper.DeleteFileFromProject(linkFileName);
				}
				if (dialogFileType == DialogFileType.Image)
				{
					try
					{
						using MemoryStream stream = new MemoryStream(File.ReadAllBytes(RelativePathSupport.AbsolutizeMediaDictionaryPath(diskFileName)));
						VerifyFileHelper.CreateBitmap(stream, () =>
						{
							MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
							RefreshProjectPropertiesVisual();
						}, () =>
						{
							using (MemoryStream stream3 = new MemoryStream())
							{
								using StreamWriter streamWriter2 = new StreamWriter(stream3);
								streamWriter2.Write(diskFileName);
								streamWriter2.Flush();
								ArbitraryFileHelper.AddFileToProject(linkFileName, streamWriter2.BaseStream);
							}
							RefreshProjectPropertiesVisual();
						});
						return;
					}
					catch
					{
						RefreshProjectPropertiesVisual();
						return;
					}
				}
				using (MemoryStream stream2 = new MemoryStream())
				{
					using StreamWriter streamWriter = new StreamWriter(stream2);
					streamWriter.Write(diskFileName);
					streamWriter.Flush();
					ArbitraryFileHelper.AddFileToProject(linkFileName, streamWriter.BaseStream);
				}
				RefreshProjectPropertiesVisual();
			}
		});
		diskFileChildWindow.Show();
	}

	private void ThumbnailImageSelectorButton_Click(object sender, RoutedEventArgs e)
	{
		ImageVideoSelectorClick("___ProjectThumbnail", "___LinkProjectThumbnail", DialogFileType.Image, ProjectMediaSizeHelper.ProjectThumbnailSizeBytes);
	}

	private void LinkThumbnailImageSelectorButton_Click(object sender, RoutedEventArgs e)
	{
		LinkImageVideoSelectorClick("___ProjectThumbnail", "___LinkProjectThumbnail", DialogFileType.Image);
	}

	private void ImageSelectorButton_Click(object sender, RoutedEventArgs e)
	{
		ImageVideoSelectorClick("___ProjectImage", "___LinkProjectImage", DialogFileType.Image, ProjectMediaSizeHelper.ProjectImageSizeBytes);
	}

	private void LinkImageSelectorButton_Click(object sender, RoutedEventArgs e)
	{
		LinkImageVideoSelectorClick("___ProjectImage", "___LinkProjectImage", DialogFileType.Image);
	}

	private void VideoSelectorButton_Click(object sender, RoutedEventArgs e)
	{
		ImageVideoSelectorClick("___ProjectVideo", "___LinkProjectVideo", DialogFileType.Video, ProjectMediaSizeHelper.ProjectVideoSizeBytes);
	}

	private void LinkVideoSelectorButton_Click(object sender, RoutedEventArgs e)
	{
		LinkImageVideoSelectorClick("___ProjectVideo", "___LinkProjectVideo", DialogFileType.Video);
	}

	private void AddVideoOverlayImageButton_Click(object sender, RoutedEventArgs e)
	{
		ImageVideoSelectorClick("___ProjectVideoOverlayImage", "___LinkProjectVideoOverlayImage", DialogFileType.Image, ProjectMediaSizeHelper.ProjectVideoOverlaySizeBytes);
	}

	private void AddLinkVideoOverlayImageButton_Click(object sender, RoutedEventArgs e)
	{
		LinkImageVideoSelectorClick("___ProjectVideoOverlayImage", "___LinkProjectVideoOverlayImage", DialogFileType.Image);
	}

	private void RemoveThumbnailImageButton_Click(object sender, RoutedEventArgs e)
	{
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectThumbnail"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___ProjectThumbnail");
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectThumbnail"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___LinkProjectThumbnail");
		}
		RefreshProjectPropertiesVisual();
	}

	private void RemoveImageVideoButton_Click(object sender, RoutedEventArgs e)
	{
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectImage"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___ProjectImage");
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectVideo"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___ProjectVideo");
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectVideoOverlayImage"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___ProjectVideoOverlayImage");
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectImage"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___LinkProjectImage");
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectVideo"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___LinkProjectVideo");
		}
		if (ArbitraryFileHelper.DoesFileExistInProject("___LinkProjectVideoOverlayImage"))
		{
			ArbitraryFileHelper.DeleteFileFromProject("___LinkProjectVideoOverlayImage");
		}
		RefreshProjectPropertiesVisual();
	}

	private void ThumbnailImageGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)RemoveThumbnailImageButton).Visibility = (Visibility)0;
	}

	private void ThumbnailImageGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)RemoveThumbnailImageButton).Visibility = (Visibility)1;
	}

	private void ImageVideoGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)RemoveImageVideoButton).Visibility = (Visibility)0;
		((UIElement)VideoImageOverlayButtonMouseOverGrid).Visibility = (Visibility)0;
	}

	private void ImageVideoGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)RemoveImageVideoButton).Visibility = (Visibility)1;
		((UIElement)VideoImageOverlayButtonMouseOverGrid).Visibility = (Visibility)1;
	}

	private void ButtonDelete_Click(object sender, RoutedEventArgs e)
	{
		if (ViewModel.CurrentFileFilter == FileFilter.Variables)
		{
			DeleteVariable();
		}
		else
		{
			DeleteFile();
		}
	}

	private void DeleteVariable()
	{
		List<ProjectVariableViewModel> list = new List<ProjectVariableViewModel>();
		foreach (ProjectVariableViewModel selectedItem in DataGrid.SelectedItems)
		{
			list.Add(selectedItem);
		}
		foreach (ProjectVariableViewModel item in list)
		{
			ViewModel.DeleteVariable(item.Name);
		}
	}

	private void DeleteFile()
	{
		List<ProjectFileViewModel> list = new List<ProjectFileViewModel>();
		foreach (ProjectFileViewModel selectedItem in DataGrid.SelectedItems)
		{
			list.Add(selectedItem);
		}
		foreach (ProjectFileViewModel item in list)
		{
			ViewModel.DeleteFile(item.Name);
		}
	}

	private void ButtonCopy_Click(object sender, RoutedEventArgs e)
	{
		IEnumerable<Envoy> envoysToExport = GetEnvoysToExport();
		ProjectImportExport.ExportEnvoys(envoysToExport, dontZipSingleImageSoundFile: false, (bool s, Exception ex, string fileNameIfSingleImageSoundFile, MemoryStream ms) =>
		{
			using (ms)
			{
				if (s && ex == null && ms != null)
				{
					byte[] inArray = ms.ToArray();
					string text = Convert.ToBase64String(inArray);
					// OpenSilver/WASM port: use PlatformClipboard for browser in-memory clipboard support
					NationalInstruments.Core.Restricted.PlatformClipboard.SetText("ev3CopyPaste_2F5A6079-D977-436E-8804-AEC9FA6FC876" + text);
				}
			}
		});
	}

	private IEnumerable<Envoy> GetEnvoysToExport()
	{
		return from ProjectFileViewModel t in from object t in DataGrid.SelectedItems
				where t is ProjectFileViewModel
				select t
			where t.Envoy != null
			select t.Envoy;
	}

	private void ButtonPaste_Click(object sender, RoutedEventArgs e)
	{
		string text = NationalInstruments.Core.Restricted.PlatformClipboard.GetText() ?? string.Empty;
		if (text.StartsWith("ev3CopyPaste_2F5A6079-D977-436E-8804-AEC9FA6FC876"))
		{
			string s = text.Substring("ev3CopyPaste_2F5A6079-D977-436E-8804-AEC9FA6FC876".Length);
			byte[] buffer = Convert.FromBase64String(s);
			using MemoryStream value = new MemoryStream(buffer);
			Dictionary<string, Stream> dictionary = new Dictionary<string, Stream>();
			dictionary["copyPaste.ev3s"] = value;
			ProjectImportExport.ImportTopLevelStreams(dictionary);
			RefreshTabControl();
		}
	}

	private void ButtonImport_Click(object sender, RoutedEventArgs e)
	{
		ImportFile();
	}

	private void ButtonExport_Click(object sender, RoutedEventArgs e)
	{
		IEnumerable<Envoy> envoysToExport = from ProjectFileViewModel t in from object t in DataGrid.SelectedItems
				where t is ProjectFileViewModel
				select t
			where t.Envoy != null
			select t.Envoy;
		ProjectImportExport.ExportEnvoys(envoysToExport, dontZipSingleImageSoundFile: true, (bool s, Exception ex, string fileNameIfSingleImageSoundFile, MemoryStream ms) =>
		{
			if (s && ex == null && ms != null)
			{
				X3SaveFileDialog sfd = new X3SaveFileDialog(Client);
				if (fileNameIfSingleImageSoundFile != null)
				{
					string extension = Path.GetExtension(fileNameIfSingleImageSoundFile);
					if (extension.Equals(".rgf", StringComparison.OrdinalIgnoreCase))
					{
						sfd.Filter = FileFilters.BrickImageFile;
					}
					else
					{
						sfd.Filter = FileFilters.BrickSoundFile;
					}
					sfd.DefaultFileName = fileNameIfSingleImageSoundFile;
				}
				else
				{
					sfd.Filter = FileFilters.ExportableFile;
				}
				sfd.ShowDialog((bool result) =>
				{
					using (ms)
					{
						if (result)
						{
							using (Stream destination = sfd.OpenFile())
							{
								ms.Position = 0L;
								ms.CopyTo(destination);
								return;
							}
						}
					}
				});
			}
		});
	}

	private void ButtonAdd_Click(object sender, RoutedEventArgs e)
	{
		ShowAddVariableDialog();
	}

	private void ShowAddVariableDialog()
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		VariableCreator content = new VariableCreator(X3Type.X3Unknown);
		toolChildWindow.ShowAndInitWindow(content);
		toolChildWindow.Closed += (object tcwSender, EventArgs tcwEventArgs) =>
		{
			if (content.CreatedDatumName != null)
			{
				ViewModel.AddVariableViewModel(content.CreatedDatumName, content.CreatedDatumType);
			}
		};
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "We are giving a memory stream to someone else to own.")]
	[SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "It's fine.")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "It's fine.")]
	private void ImportFile()
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = true;
		ofd.Filter = FileFilters.ImportableFiles;
		ofd.ShowDialog((bool result) =>
		{
			try
			{
				if (!result)
				{
					return;
				}
				IEnumerable<string> enumerable = ofd.Files.Select((FileInfo t) => t.FullName);
				Dictionary<string, Stream> dictionary = new Dictionary<string, Stream>();
				List<Stream> list = new List<Stream>();
				try
				{
					foreach (string item in enumerable)
					{
						FileStream fileStream = File.OpenRead(item);
						list.Add(fileStream);
						dictionary[Path.GetFileName(item)] = fileStream;
					}
					ProjectImportExport.ImportTopLevelStreams(dictionary);
					RefreshTabControl();
				}
				finally
				{
					foreach (Stream item2 in list)
					{
						try
						{
							item2.Dispose();
						}
						catch (Exception)
						{
						}
					}
				}
			}
			catch (Exception ex2)
			{
				Console.Error.WriteLine("Error Loading File Project Properties Page" + ex2);
			}
		});
	}

	private void _tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		RefreshTabControl();
	}

	private void RefreshVisibleColumns(FileFilter fileFilter)
	{
		DataGridColumn dataGridColumn = DataGrid.Columns[0];
		DataGridColumn dataGridColumn2 = DataGrid.Columns[2];
		DataGridColumn dataGridColumn3 = DataGrid.Columns[3];
		switch (fileFilter)
		{
		case FileFilter.AllDeveloper:
		case FileFilter.Exportable:
		case FileFilter.Programs:
			dataGridColumn.Visibility = (Visibility)0;
			dataGridColumn.Width = new DataGridLength(50.0);
			dataGridColumn2.Visibility = (Visibility)0;
			dataGridColumn3.Visibility = (!ConfigTokens.TeacherVersion ? Visibility.Collapsed : Visibility.Visible);
			break;
		case FileFilter.MyBlocks:
			dataGridColumn.Visibility = (Visibility)1;
			dataGridColumn2.Visibility = (Visibility)0;
			dataGridColumn3.Visibility = (!ConfigTokens.TeacherVersion ? Visibility.Collapsed : Visibility.Visible);
			break;
		case FileFilter.Images:
		case FileFilter.Sounds:
			dataGridColumn.Visibility = (Visibility)1;
			dataGridColumn2.Visibility = (Visibility)1;
			dataGridColumn3.Visibility = (Visibility)1;
			break;
		case FileFilter.Variables:
			dataGridColumn.Visibility = (Visibility)0;
			dataGridColumn.Width = new DataGridLength(120.0);
			dataGridColumn2.Visibility = (Visibility)1;
			dataGridColumn3.Visibility = (Visibility)1;
			break;
		}
	}

	private void RefreshButtons(FileFilter fileFilter)
	{
		switch (fileFilter)
		{
		case FileFilter.AllDeveloper:
		case FileFilter.Exportable:
		case FileFilter.Programs:
		case FileFilter.Images:
		case FileFilter.Sounds:
		case FileFilter.MyBlocks:
			((UIElement)ButtonImport).Visibility = (Visibility)0;
			((UIElement)ButtonAdd).Visibility = (Visibility)1;
			((UIElement)ButtonExport).Visibility = (Visibility)0;
			((UIElement)ButtonCopy).Visibility = (Visibility)0;
			((UIElement)ButtonPaste).Visibility = (Visibility)0;
			break;
		case FileFilter.Variables:
			((UIElement)ButtonImport).Visibility = (Visibility)1;
			((UIElement)ButtonAdd).Visibility = (Visibility)0;
			((UIElement)ButtonExport).Visibility = (Visibility)1;
			((UIElement)ButtonCopy).Visibility = (Visibility)1;
			((UIElement)ButtonPaste).Visibility = (Visibility)1;
			break;
		}
		RefreshIsEnabledForExportCopyDeleteButtons();
	}

	private void RefreshTabControl()
	{
		FileFilter fileFilter = FileFilter.AllDeveloper;
		if (_tabControl != null && ViewModel != null)
		{
			string value = (string)((FrameworkElement)(TabItem)_tabControl.SelectedItem).Tag;
			fileFilter = (FileFilter)Enum.Parse(typeof(FileFilter), value, ignoreCase: true);
			ViewModel.Refresh(fileFilter);
			RefreshVisibleColumns(fileFilter);
			RefreshButtons(fileFilter);
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if (sender == DocumentManager.ActiveProject.TransactionManager)
		{
			HandleProjectTransactions((TransactionEventArgs)e);
		}
		else if (sender is IPage)
		{
			RootAppLostFocus();
		}
		return true;
	}

	private void RootAppLostFocus()
	{
		if (_saveTitleChangesHandlerSet)
		{
			SaveTitleText();
		}
		else if (_saveDescriptionChangesHandlerSet)
		{
			SaveDescriptionText();
		}
	}

	private void HandleProjectTransactions(TransactionEventArgs transactionEventArgs)
	{
		if (transactionEventArgs.Transactions.Where((TransactionItem t) => (t.TargetElement is SourceFileReference || (t.TargetElement is DefinitionReference && ((DefinitionReference)t.TargetElement).Definition is ExternalFileType)) && ((t is TypedPropertyTransactionItem<QualifiedName> && ((TypedPropertyTransactionItem<QualifiedName>)t).PropertyName == "Name") || (t is ParentChildTransactionItem && ((ParentChildTransactionItem)t).NewParent == null) || (t is ParentChildTransactionItem && ((ParentChildTransactionItem)t).OldParent == null))).Any())
		{
			RefreshTabControl();
		}
		if (transactionEventArgs.Transactions.Where((TransactionItem t) => t.TargetElement is ProjectOriginModel && t is TypedPropertyTransactionItem<string> && ((TypedPropertyTransactionItem<string>)t).PropertyName == "Origin").Any())
		{
			RefreshProjectPropertiesVisual();
		}
	}

	private void DataGrid_LeftMouseButtonDoubleClickedRow(object sender, RowItemEventArgs e)
	{
		if (e.RowItem is ProjectFileViewModel)
		{
			if (((ProjectFileViewModel)e.RowItem).IsDisallowedDatalog)
			{
				MessageDialog.ShowWarning(MLS.FeatureNotIncluded, GeneralEditor.MoreInformationLink, () =>
				{
				}, GeneralEditor.OkButton, null, null);
			}
			else
			{
				((ProjectFileViewModel)e.RowItem).Open();
			}
		}
	}

	private void DataGrid_EnterKeyDown(object sender, KeyEventArgs e)
	{
		if (sender is DataGrid && ((DataGrid)sender).SelectedItem is ProjectFileViewModel)
		{
			((ProjectFileViewModel)((DataGrid)sender).SelectedItem).Open();
		}
	}

	private void ShareProjectButton_Click(object sender, RoutedEventArgs e)
	{
		SaveIfNecessaryThenShare();
	}

	private void SaveIfNecessaryThenShare()
	{
		if (CurrentProjectSupport.X3ProjectInstance.IsDirty || CurrentProjectSupport.X3ProjectInstance.ProjectFilePath == null)
		{
			MessageDialog.ShowWarning(NationalInstruments.X3.Localization.ProjectProperties.SaveBeforeSharingPrompt, GeneralEditor.YesButton, () =>
			{
				CurrentProjectSupport.Save(promptForNewPath: false, (bool success, Exception errorInfo) =>
				{
					SaveIfNecessaryThenShare();
				});
			}, GeneralEditor.NoButton, null, null);
		}
		else
		{
			Client.IssueRequest(new ShareProjectRequest
			{
				ProjectPath = CurrentProjectSupport.X3ProjectInstance.ProjectFilePath,
				WebsiteUrl = ConfigItems.CommunityShareURL
			}, null);
		}
	}

	private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		RefreshIsEnabledForExportCopyDeleteButtons();
	}

	private void RefreshIsEnabledForExportCopyDeleteButtons()
	{
		bool isEnabled = DataGrid.SelectedItems.Count > 0;
		((Control)ButtonExport).IsEnabled = isEnabled;
		((Control)ButtonCopy).IsEnabled = isEnabled;
		((Control)ButtonDelete).IsEnabled = isEnabled;
	}

}
