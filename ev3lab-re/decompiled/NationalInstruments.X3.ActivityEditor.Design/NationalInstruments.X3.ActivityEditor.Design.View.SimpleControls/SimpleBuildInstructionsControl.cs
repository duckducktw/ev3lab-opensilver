using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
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
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleBuildInstructionsControl : UserControl, ISimpleControl, INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	private bool _editMode;

	private RevertToEmptyOrMediaControlButton _revertButton;

	public static readonly DependencyProperty WideControlChangedProperty = DependencyProperty.Register("WideControl", typeof(object), typeof(SimpleBuildInstructionsControl), new PropertyMetadata((PropertyChangedCallback)WideControlChanged));

	private bool _wideControl;

	public static readonly DependencyProperty CurrentImageFileNameProperty = DependencyProperty.Register("CurrentImageFileName", typeof(object), typeof(SimpleBuildInstructionsControl), new PropertyMetadata((PropertyChangedCallback)CurrentImageFileNameChanged));

	public static readonly DependencyProperty ImageFileNamesProperty = DependencyProperty.Register("ImageFileNames", typeof(object), typeof(SimpleBuildInstructionsControl), new PropertyMetadata((PropertyChangedCallback)ImageFileNamesChanged));































	[Import]
	public RelativePathSupport RelativePathSupport { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IClient Client { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public SimpleBuildInstructionsControl()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).SetBinding(CurrentImageFileNameProperty, new Binding("CurrentImageFileName"));
		((FrameworkElement)this).SetBinding(ImageFileNamesProperty, new Binding("ImageFileNames"));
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
		_editMode = editMode;
		if (editMode)
		{
			VisualStateManager.GoToState((Control)(object)this, "EditMode", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ViewMode", false);
		}
		UpdateScrollViewer();
		RefreshControl();
	}

	private static void WideControlChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		SimpleBuildInstructionsControl simpleBuildInstructionsControl = (SimpleBuildInstructionsControl)sender;
		if (e.NewValue != null)
		{
			simpleBuildInstructionsControl._wideControl = (bool)e.NewValue;
		}
		simpleBuildInstructionsControl.UpdateScrollViewer();
	}

	private void UpdateScrollViewer()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_wideControl)
		{
			_imageScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)1;
			_imageScrollViewer.VerticalScrollBarVisibility = (ScrollBarVisibility)1;
			((FrameworkElement)_imageScrollViewer).Margin = new Thickness(1.0);
		}
		else if (_editMode)
		{
			_imageScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			_imageScrollViewer.VerticalScrollBarVisibility = (ScrollBarVisibility)0;
			((FrameworkElement)_imageScrollViewer).Margin = new Thickness(1.0);
		}
		else
		{
			_imageScrollViewer.HorizontalScrollBarVisibility = (ScrollBarVisibility)0;
			_imageScrollViewer.VerticalScrollBarVisibility = (ScrollBarVisibility)0;
			((FrameworkElement)_imageScrollViewer).Margin = new Thickness(0.0);
		}
	}

	private static void CurrentImageFileNameChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		((SimpleBuildInstructionsControl)sender).RefreshControl();
	}

	private static void ImageFileNamesChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		((SimpleBuildInstructionsControl)sender).RefreshControl();
	}

	private void RefreshControl()
	{
		if (!(((FrameworkElement)this).DataContext is BuildInstructionsSimpleData buildInstructionsSimpleData))
		{
			return;
		}
		GuidedHelpViewModel guidedHelpViewModel = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this);
		if (guidedHelpViewModel == null)
		{
			return;
		}
		MediaDictionary mediaDictionary = guidedHelpViewModel.MediaDictionary;
		if (buildInstructionsSimpleData.CurrentImageFileName == null)
		{
			_image.Source = null;
		}
		else
		{
			string currentImageFileName = buildInstructionsSimpleData.CurrentImageFileName;
			if (currentImageFileName != null && mediaDictionary.FileKeyDictionary.ContainsKey(currentImageFileName))
			{
				byte[] fileData = mediaDictionary.GetFileData(currentImageFileName);
				if (fileData == null)
				{
					_image.Source = null;
					MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
				}
				else
				{
					using MemoryStream stream = new MemoryStream(fileData);
					BitmapImage source = VerifyFileHelper.CreateBitmap(stream, () =>
					{
						_image.Source = null;
						MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
					});
					_image.Source = (ImageSource)(object)source;
				}
			}
			else
			{
				_image.Source = null;
			}
		}
		string text = (buildInstructionsSimpleData.CurrentImageIndex + 1).ToString(CultureInfo.InvariantCulture);
		_currentSlideNumber.Text = text;
		_currentSlideNumber.SelectionStart = text.Length;
		_totalSlideCount.Text = buildInstructionsSimpleData.ImageFileNames.Count.ToString(CultureInfo.InvariantCulture);
		if (_editMode)
		{
			SetThumbnail(mediaDictionary, -2, _thumbnailImage0, _thumbnailGrid0);
			SetThumbnail(mediaDictionary, -1, _thumbnailImage1, _thumbnailGrid1);
			SetThumbnail(mediaDictionary, 0, _thumbnailImage2, _thumbnailGrid2);
			SetThumbnail(mediaDictionary, 1, _thumbnailImage3, _thumbnailGrid3);
			SetThumbnail(mediaDictionary, 2, _thumbnailImage4, _thumbnailGrid4);
			RefreshDotDotDots();
		}
	}

	private void RefreshDotDotDots()
	{
		((UIElement)_dotDotDotLeft).Opacity = 0.0;
		((UIElement)_dotDotDotRight).Opacity = 0.0;
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		int currentImageIndex = buildInstructionsSimpleData.CurrentImageIndex;
		if (currentImageIndex - 3 >= 0)
		{
			((UIElement)_dotDotDotLeft).Opacity = 1.0;
		}
		if (currentImageIndex + 3 < buildInstructionsSimpleData.ImageFileNames.Count)
		{
			((UIElement)_dotDotDotRight).Opacity = 1.0;
		}
	}

	private void SetThumbnail(MediaDictionary mediaDictionary, int indexOffset, Image imageControl, Grid grid)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		int num = buildInstructionsSimpleData.CurrentImageIndex + indexOffset;
		if (num >= 0 && num < buildInstructionsSimpleData.ImageFileNames.Count)
		{
			((UIElement)grid).Visibility = (Visibility)0;
			((UIElement)imageControl).Visibility = (Visibility)0;
			string text = buildInstructionsSimpleData.ImageFileNames[num];
			if (text != null && mediaDictionary.FileKeyDictionary.ContainsKey(text))
			{
				byte[] fileData = mediaDictionary.GetFileData(text);
				if (fileData != null)
				{
					using (MemoryStream stream = new MemoryStream(fileData))
					{
						BitmapImage source = VerifyFileHelper.CreateBitmap(stream, () =>
						{
							imageControl.Source = null;
						});
						imageControl.Source = (ImageSource)(object)source;
						return;
					}
				}
				imageControl.Source = null;
			}
			else
			{
				imageControl.Source = null;
			}
		}
		else
		{
			((UIElement)grid).Visibility = (Visibility)1;
			((UIElement)imageControl).Visibility = (Visibility)1;
		}
	}

	private void GoToThumbnail0_Click(object sender, RoutedEventArgs e)
	{
		GoToThumbnail(-2);
	}

	private void GoToThumbnail1_Click(object sender, RoutedEventArgs e)
	{
		GoToThumbnail(-1);
	}

	private void GoToThumbnail3_Click(object sender, RoutedEventArgs e)
	{
		GoToThumbnail(1);
	}

	private void GoToThumbnail4_Click(object sender, RoutedEventArgs e)
	{
		GoToThumbnail(2);
	}

	private void GoToThumbnail(int indexOffset)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		int num = buildInstructionsSimpleData.CurrentImageIndex + indexOffset;
		if (num >= 0 && num < buildInstructionsSimpleData.ImageFileNames.Count)
		{
			buildInstructionsSimpleData.CurrentImageIndex = num;
			GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)this);
		}
	}

	private void GoToThumbnailTypedIn()
	{
		if (((FrameworkElement)this).DataContext is BuildInstructionsSimpleData buildInstructionsSimpleData)
		{
			if (int.TryParse(_currentSlideNumber.Text, out var result) && result - 1 >= 0 && result - 1 < buildInstructionsSimpleData.ImageFileNames.Count)
			{
				result--;
				buildInstructionsSimpleData.CurrentImageIndex = result;
				GuidedHelpViewModel.UpdateThumbnail((DependencyObject)(object)this);
			}
			else
			{
				string text = (buildInstructionsSimpleData.CurrentImageIndex + 1).ToString(CultureInfo.InvariantCulture);
				_currentSlideNumber.Text = text;
				_currentSlideNumber.SelectionStart = text.Length;
			}
		}
	}

	private void LeftArrow_Click(object sender, RoutedEventArgs e)
	{
		GoToThumbnail(-1);
	}

	private void RightArrow_Click(object sender, RoutedEventArgs e)
	{
		GoToThumbnail(1);
	}

	private void _editOptions_MouseEnter(object sender, MouseEventArgs e)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		if (buildInstructionsSimpleData != null && buildInstructionsSimpleData.ImageFileNames.Count > 0)
		{
			((UIElement)_editOptionsStackPanel).Visibility = (Visibility)0;
		}
	}

	private void _editOptions_MouseMove(object sender, MouseEventArgs e)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		if (buildInstructionsSimpleData != null && buildInstructionsSimpleData.ImageFileNames.Count > 0)
		{
			((UIElement)_editOptionsStackPanel).Visibility = (Visibility)0;
		}
	}

	private void _editOptions_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)_editOptionsStackPanel).Visibility = (Visibility)1;
	}

	private void MoveImageLeft_Click(object sender, RoutedEventArgs e)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		if (buildInstructionsSimpleData == null)
		{
			return;
		}
		int currentImageIndex = buildInstructionsSimpleData.CurrentImageIndex;
		if (currentImageIndex <= 0)
		{
			return;
		}
		ObservableCollection<string> observableCollection = new ObservableCollection<string>();
		for (int i = 0; i < buildInstructionsSimpleData.ImageFileNames.Count; i++)
		{
			int index;
			if (i != currentImageIndex - 1)
			{
				index = ((i != currentImageIndex) ? i : (currentImageIndex - 1));
			}
			else
			{
				index = currentImageIndex;
			}
			string item = buildInstructionsSimpleData.ImageFileNames[index];
			observableCollection.Add(item);
		}
		buildInstructionsSimpleData.CurrentImageIndex = currentImageIndex - 1;
		buildInstructionsSimpleData.ImageFileNames = observableCollection;
	}

	private void MoveImageRight_Click(object sender, RoutedEventArgs e)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		int currentImageIndex = buildInstructionsSimpleData.CurrentImageIndex;
		if (currentImageIndex >= buildInstructionsSimpleData.ImageFileNames.Count - 1)
		{
			return;
		}
		ObservableCollection<string> observableCollection = new ObservableCollection<string>();
		for (int i = 0; i < buildInstructionsSimpleData.ImageFileNames.Count; i++)
		{
			int index;
			if (i != currentImageIndex)
			{
				index = ((i != currentImageIndex + 1) ? i : currentImageIndex);
			}
			else
			{
				index = currentImageIndex + 1;
			}
			string item = buildInstructionsSimpleData.ImageFileNames[index];
			observableCollection.Add(item);
		}
		buildInstructionsSimpleData.CurrentImageIndex = currentImageIndex + 1;
		buildInstructionsSimpleData.ImageFileNames = observableCollection;
	}

	private void DeleteImage_Click(object sender, RoutedEventArgs e)
	{
		BuildInstructionsSimpleData buildInstructionsSimpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		ObservableCollection<string> observableCollection = new ObservableCollection<string>();
		for (int i = 0; i < buildInstructionsSimpleData.ImageFileNames.Count; i++)
		{
			if (i != buildInstructionsSimpleData.CurrentImageIndex)
			{
				string item = buildInstructionsSimpleData.ImageFileNames[i];
				observableCollection.Add(item);
			}
		}
		if (observableCollection.Count == 0)
		{
			((UIElement)_editOptionsStackPanel).Visibility = (Visibility)1;
			buildInstructionsSimpleData.CurrentImageIndex = -1;
		}
		else if (buildInstructionsSimpleData.CurrentImageIndex >= observableCollection.Count)
		{
			buildInstructionsSimpleData.CurrentImageIndex = observableCollection.Count - 1;
		}
		buildInstructionsSimpleData.ImageFileNames = observableCollection;
	}

	private void Browse_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = true;
		ofd.Filter = FileFilters.Image;
		ofd.ShowDialog((bool result) =>
		{
			try
			{
				if (result)
				{
					((UIElement)_progressDialog).Visibility = (Visibility)0;
					MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
					BuildInstructionsSimpleData simpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
					ObservableCollection<string> imageFileNames = new ObservableCollection<string>();
					List<FileInfo> list = ofd.Files.ToList();
					for (int i = 0; i < list.Count; i++)
					{
						FileInfo file = list[i];
						byte[] data;
						using (FileStream fileStream = file.OpenRead())
						{
							using (BinaryReader binaryReader = new BinaryReader(fileStream))
							{
								data = binaryReader.ReadBytes((int)fileStream.Length);
							}
							fileStream.Close();
						}
						if (i == list.Count - 1)
						{
							VerifyFileHelper.CreateBitmapAndLimitDimensions(data, () =>
							{
								MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
								List<string> fileNamesToRemove = new List<string>();
								AsyncFileLoad(mediaDictionary, simpleData, imageFileNames, imageFailed: false, fileNamesToRemove, imageFileNames.GetEnumerator());
							}, (byte[] newData) =>
							{
								string item = mediaDictionary.AddFile(file.Name, newData);
								imageFileNames.Add(item);
								List<string> fileNamesToRemove = new List<string>();
								AsyncFileLoad(mediaDictionary, simpleData, imageFileNames, imageFailed: false, fileNamesToRemove, imageFileNames.GetEnumerator());
							});
						}
						else
						{
							VerifyFileHelper.CreateBitmapAndLimitDimensions(data, () =>
							{
								MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
							}, (byte[] newData) =>
							{
								string item = mediaDictionary.AddFile(file.Name, newData);
								imageFileNames.Add(item);
							});
						}
					}
				}
			}
			catch (Exception exception)
			{
				X3Log.DebugLog.ReportError(exception, "Error Loading Image File in the Activity Editor > SimpleBuildingInstructionControl");
				((UIElement)_progressDialog).Visibility = (Visibility)1;
			}
		});
	}

	private void AsyncFileLoad(MediaDictionary mediaDictionary, BuildInstructionsSimpleData simpleData, ObservableCollection<string> imageFileNames, bool imageFailed, List<string> fileNamesToRemove, IEnumerator<string> fileNameEnumerator)
	{
		if (!fileNameEnumerator.MoveNext())
		{
			FinishLoadingImages(simpleData, imageFileNames, imageFailed, fileNamesToRemove);
			return;
		}
		string current = fileNameEnumerator.Current;
		byte[] fileData = mediaDictionary.GetFileData(current);
		if (fileData == null)
		{
			fileNamesToRemove.Add(current);
			AsyncFileLoad(mediaDictionary, simpleData, imageFileNames, imageFailed: true, fileNamesToRemove, fileNameEnumerator);
			return;
		}
		using MemoryStream stream = new MemoryStream(fileData);
		string fn = current;
		VerifyFileHelper.CreateBitmap(stream, () =>
		{
			fileNamesToRemove.Add(fn);
			AsyncFileLoad(mediaDictionary, simpleData, imageFileNames, imageFailed: true, fileNamesToRemove, fileNameEnumerator);
		}, () =>
		{
			AsyncFileLoad(mediaDictionary, simpleData, imageFileNames, imageFailed, fileNamesToRemove, fileNameEnumerator);
		});
	}

	private void FinishLoadingImages(BuildInstructionsSimpleData simpleData, ObservableCollection<string> imageFileNames, bool imageFailed, List<string> fileNamesToRemove)
	{
		((UIElement)_progressDialog).Visibility = (Visibility)1;
		if (imageFailed)
		{
			MessageDialog.ShowError(MessagesWarningsErrors.BadImageFileError);
		}
		foreach (string item in fileNamesToRemove)
		{
			int num = -1;
			while ((num = imageFileNames.IndexOf(item)) >= 0)
			{
				imageFileNames[num] = null;
			}
		}
		foreach (string item2 in simpleData.ImageFileNames.Reverse())
		{
			imageFileNames.Insert(0, item2);
		}
		simpleData.ImageFileNames = imageFileNames;
		if (simpleData.CurrentImageIndex < 0)
		{
			simpleData.CurrentImageIndex = 0;
		}
	}

	private void SelectDiskImages_Click(object sender, RoutedEventArgs e)
	{
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
		BuildInstructionsSimpleData simpleData = (BuildInstructionsSimpleData)((FrameworkElement)this).DataContext;
		DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: true, DiskFileChildWindow.DiskFileType.Image, (string[] array) =>
		{
			if (array.Length > 0)
			{
				ObservableCollection<string> observableCollection = new ObservableCollection<string>();
				foreach (string imageFileName in simpleData.ImageFileNames)
				{
					observableCollection.Add(imageFileName);
				}
				foreach (string text in array)
				{
					string item = mediaDictionary.AddPath(Path.GetFileName(text), text);
					observableCollection.Add(item);
				}
				simpleData.ImageFileNames = observableCollection;
				if (simpleData.CurrentImageIndex < 0)
				{
					simpleData.CurrentImageIndex = 0;
				}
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

	private void _currentSlideNumber_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter)
		{
			GoToThumbnailTypedIn();
		}
	}

	private void _currentSlideNumber_LostFocus(object sender, RoutedEventArgs e)
	{
		GoToThumbnailTypedIn();
	}

	[DebuggerNonUserCode]
	static SimpleBuildInstructionsControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
	}
}
