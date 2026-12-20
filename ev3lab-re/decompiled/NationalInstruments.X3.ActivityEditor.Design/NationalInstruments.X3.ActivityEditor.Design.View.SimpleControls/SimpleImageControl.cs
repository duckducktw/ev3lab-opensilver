using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.ProjectOrigin;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleImageControl : UserControl, ISimpleControl, INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	private RevertToEmptyOrMediaControlButton _revertButton;

	public static readonly DependencyProperty ImageFileNameProperty = DependencyProperty.Register("ImageFileName", typeof(string), typeof(SimpleImageControl), new PropertyMetadata((PropertyChangedCallback)ImageKeyChanged));

	public static readonly DependencyProperty WideControlChangedProperty = DependencyProperty.Register("WideControl", typeof(object), typeof(SimpleImageControl), new PropertyMetadata((PropertyChangedCallback)WideControlChanged));













	[Import]
	public RelativePathSupport RelativePathSupport { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IClient Client { get; set; }

	private ImageSimpleData ViewModel => (ImageSimpleData)((FrameworkElement)this).DataContext;

	public event PropertyChangedEventHandler PropertyChanged;

	public SimpleImageControl()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(ImageFileNameProperty, new Binding("ImageFileName"));
		((FrameworkElement)this).SetBinding(WideControlChangedProperty, new Binding("WideControl"));
		((FrameworkElement)_imageScrollViewer).LayoutUpdated += _richTextBox_LayoutUpdated;
	}

	public void OnImportsSatisfied()
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			((UIElement)DiskBrowseButton).Visibility = (Visibility)0;
			((UIElement)BrowseButton).Visibility = (Visibility)1;
		}
	}

	private void _richTextBox_LayoutUpdated(object sender, EventArgs e)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (_revertButton == null)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)
			{
				if (item is RevertToEmptyOrMediaControlButton)
				{
					_revertButton = (RevertToEmptyOrMediaControlButton)(object)item;
					break;
				}
			}
		}
		if (_revertButton == null)
		{
			return;
		}
		if (_imageScrollViewer.ScrollableHeight > 0.0)
		{
			Thickness margin = ((FrameworkElement)_revertButton).Margin;
			if (margin.Right != 17.0)
			{
				((FrameworkElement)_revertButton).Margin = new Thickness(0.0, 0.0, 17.0, 0.0);
			}
		}
		else
		{
			Thickness margin2 = ((FrameworkElement)_revertButton).Margin;
			if (margin2.Right != 0.0)
			{
				((FrameworkElement)_revertButton).Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			}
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

	private static void ImageKeyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		SimpleImageControl simpleImageControl = (SimpleImageControl)sender;
		simpleImageControl.ImageFileNameChanged(e.NewValue as string);
	}

	private void ImageFileNameChanged(string fileName)
	{
		if (fileName == null)
		{
			_image.Source = null;
			return;
		}
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
		if (guidedHelpViewModel != null)
		{
			if (!guidedHelpViewModel.MediaDictionary.ContainsKey(fileName))
			{
				return;
			}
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

	private static void WideControlChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		SimpleImageControl simpleImageControl = (SimpleImageControl)sender;
		if (e.NewValue == null)
		{
			simpleImageControl._imageScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			simpleImageControl._imageScrollViewer.VerticalScrollBarVisibility = (ScrollBarVisibility)0;
			((FrameworkElement)simpleImageControl._imageScrollViewer).Margin = new Thickness(0.0);
		}
		else if ((bool)e.NewValue)
		{
			simpleImageControl._imageScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)1;
			simpleImageControl._imageScrollViewer.VerticalScrollBarVisibility = (ScrollBarVisibility)1;
			((FrameworkElement)simpleImageControl._imageScrollViewer).Margin = new Thickness(1.0);
		}
		else
		{
			simpleImageControl._imageScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			simpleImageControl._imageScrollViewer.VerticalScrollBarVisibility = (ScrollBarVisibility)0;
			((FrameworkElement)simpleImageControl._imageScrollViewer).Margin = new Thickness(0.0);
		}
	}

	private void Browse_Click(object sender, RoutedEventArgs e)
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
					}, (byte[] newData) =>
					{
						MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
						fileName = mediaDictionary.AddFile(ofd.File.Name, newData);
						ImageSimpleData imageSimpleData = (ImageSimpleData)((FrameworkElement)this).DataContext;
						imageSimpleData.ImageFileName = fileName;
					});
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Image File in the Activity Editor > SimpleImageControl" + ex);
			}
		});
	}

	private void SelectDiskImage_Click(object sender, RoutedEventArgs e)
	{
		ImageSimpleData simpleData = (ImageSimpleData)((FrameworkElement)this).DataContext;
		DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Image, (string[] array) =>
		{
			if (array.Length > 0)
			{
				string text = array[0];
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
				string imageFileName = mediaDictionary.AddPath(Path.GetFileName(text), text);
				simpleData.ImageFileName = imageFileName;
			}
		});
		diskFileChildWindow.Show();
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	[DebuggerNonUserCode]
	static SimpleImageControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
