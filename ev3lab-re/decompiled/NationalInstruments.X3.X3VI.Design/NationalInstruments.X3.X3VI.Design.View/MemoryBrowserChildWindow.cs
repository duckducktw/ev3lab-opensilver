using System;
using System.Collections.Generic;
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
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View;

public partial class MemoryBrowserChildWindow : UserControl, IToolChildWindowContent, IWeakEventListener
{
	private DeviceFolderInfoViewModel _applicationsFolder;

	private DeviceFolderInfoViewModel _projectsFolder;

	private ObservableCollection<FileFolderLinearViewModel> _linearFileFolderList;

	private ToolChildWindow _parentChildWindow;

	private string _copyPath;

	private FileStorageLocation _copyStorageLocation;

	private bool _copyTypeFolder;

	private Dictionary<string, bool> _minimizedDictionary;

	private bool _applicationsMinimized = true;

	private bool _projectsMinimized;

	private Dictionary<string, bool> _minimizedSDDictionary;

	private bool _projectsSDMinimized;

	private bool _sdCardPresent;

	private bool _firstRefresh = true;

	public static readonly DependencyProperty CurrentStorageLocationProperty = DependencyProperty.Register("CurrentStorageLocation", typeof(FileStorageLocation), typeof(MemoryBrowserChildWindow), new PropertyMetadata((PropertyChangedCallback)CurrentStorageLocationChanged));

	public static readonly DependencyProperty IsSDCardPresentProperty = DependencyProperty.Register("IsSDCardPresent", typeof(bool), typeof(MemoryBrowserChildWindow), new PropertyMetadata((object)false, (PropertyChangedCallback)IsSDCardPresentChanged));

	private bool _refreshing;

	private FileStorageLocation _previousStorageLocation;

	private bool _isSelectionSaved;

	private bool _savedSelectionIsRootFolder;

	private string _savedSelectionFolderName;

	private string _savedSelectionFileName;

	private Action _tempAction1;

	private Action _tempAction2;
























	[Import]
	public DeviceViewModel DeviceViewModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	public DeviceViewModel ViewModel => (DeviceViewModel)((FrameworkElement)this).DataContext;

	public FileStorageLocation CurrentStorageLocation
	{
		get
		{
			return (FileStorageLocation)((DependencyObject)this).GetValue(CurrentStorageLocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CurrentStorageLocationProperty, (object)value);
		}
	}

	public bool IsSDCardPresent
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSDCardPresentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSDCardPresentProperty, (object)value);
		}
	}

	public ModalityState ModalityState => ModalityState.Modal;

	private static void CurrentStorageLocationChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		((MemoryBrowserChildWindow)sender).Refresh((FileStorageLocation)e.NewValue);
	}

	private static void IsSDCardPresentChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		MemoryBrowserChildWindow memoryBrowserChildWindow = (MemoryBrowserChildWindow)sender;
		memoryBrowserChildWindow._sdCardPresent = (bool)e.NewValue;
		if (!memoryBrowserChildWindow._sdCardPresent && !string.IsNullOrEmpty(memoryBrowserChildWindow._copyPath) && memoryBrowserChildWindow._copyStorageLocation == FileStorageLocation.SDCard)
		{
			memoryBrowserChildWindow._copyPath = null;
			memoryBrowserChildWindow.UpdateButtons();
		}
		if (!memoryBrowserChildWindow._sdCardPresent && memoryBrowserChildWindow.CurrentStorageLocation == FileStorageLocation.SDCard)
		{
			memoryBrowserChildWindow.ClearLinearList();
			memoryBrowserChildWindow.MemoryGraph.ApplicationsMemory = 0L;
			memoryBrowserChildWindow.MemoryGraph.ProjectsMemory = 0L;
			memoryBrowserChildWindow.MemoryGraph.FreeSpace = 0L;
			memoryBrowserChildWindow.MemoryGraph.Update();
			memoryBrowserChildWindow.CurrentStorageLocation = FileStorageLocation.Brick;
		}
		if (memoryBrowserChildWindow._sdCardPresent && memoryBrowserChildWindow.CurrentStorageLocation == FileStorageLocation.SDCard && !memoryBrowserChildWindow._refreshing)
		{
			memoryBrowserChildWindow.Refresh(memoryBrowserChildWindow.CurrentStorageLocation);
		}
	}

	public void SetupContent(ToolChildWindow childWindow)
	{
		_parentChildWindow = childWindow;
		_parentChildWindow.Title = NationalInstruments.X3.Localization.DeviceManager.MemoryBrowserWindowTitle;
	}

	public MemoryBrowserChildWindow()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		InitializeComponent();
		_linearFileFolderList = new ObservableCollection<FileFolderLinearViewModel>();
		FileList.DataGrid.ItemsSource = _linearFileFolderList;
		FileList.DataGrid.SelectionChanged += DataGrid_SelectionChanged;
		FileList.DataGrid.LeftMouseButtonDoubleClickedRow += DataGrid_LeftMouseButtonDoubleClickedRow;
		ClearControl();
		Binding val = new Binding("CurrentStorageLocation");
		val.Source = this;
		val.Mode = (BindingMode)3;
		((FrameworkElement)StorageLocationToggleControl).SetBinding(StorageLocationToggleControl.CurrentStorageLocationProperty, val);
		Binding val2 = new Binding("IsSDCardPresent");
		val2.Mode = (BindingMode)1;
		((FrameworkElement)this).SetBinding(IsSDCardPresentProperty, val2);
		_minimizedDictionary = new Dictionary<string, bool>();
		_minimizedSDDictionary = new Dictionary<string, bool>();
		((FrameworkElement)this).Loaded += MemoryBrowserChildWindow_FirstLoaded;
		((FrameworkElement)this).LayoutUpdated += MemoryBrowserChildWindow_LayoutUpdated;
		DisableButtons();
	}

	private void MemoryBrowserChildWindow_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= MemoryBrowserChildWindow_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((FrameworkElement)this).DataContext = DeviceViewModel;
			PropertyChangedEventManager.AddListener(ViewModel, this, string.Empty);
			((FrameworkElement)this).Unloaded += MemoryBrowserChildWindow_Unloaded;
			Refresh(CurrentStorageLocation);
		}
	}

	private void MemoryBrowserChildWindow_LayoutUpdated(object sender, EventArgs e)
	{
		if (((FrameworkElement)ButtonStackPanel).ActualWidth > 400.0)
		{
			((FrameworkElement)FileList).Width = ((FrameworkElement)ButtonStackPanel).ActualWidth;
		}
	}

	private void MemoryBrowserChildWindow_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Unloaded -= MemoryBrowserChildWindow_Unloaded;
		X3Log.DebugLog.Assert(ViewModel != null, "Warning: ViewModel should not be null in MemoryBrowserChildWindow_Unloaded");
		PropertyChangedEventManager.RemoveListener(ViewModel, this, string.Empty);
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void CopyButton_Click(object sender, RoutedEventArgs e)
	{
		FileFolderLinearViewModel fileFolderLinearViewModel = FileList.DataGrid.SelectedItem as FileFolderLinearViewModel;
		if (fileFolderLinearViewModel is FolderLinearViewModel)
		{
			_copyPath = "Projects/" + fileFolderLinearViewModel.Name;
			_copyStorageLocation = CurrentStorageLocation;
			_copyTypeFolder = true;
		}
		else if (fileFolderLinearViewModel is FileLinearViewModel)
		{
			FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)fileFolderLinearViewModel;
			_copyPath = fileLinearViewModel.Parent.DeviceFileFolderInfo.Name;
			_copyStorageLocation = CurrentStorageLocation;
			_copyTypeFolder = false;
		}
		UpdateButtons();
	}

	private void DeleteButton_Click(object sender, RoutedEventArgs e)
	{
		FileFolderLinearViewModel fileFolderLinearViewModel = FileList.DataGrid.SelectedItem as FileFolderLinearViewModel;
		if (fileFolderLinearViewModel is FolderLinearViewModel)
		{
			DeleteFileOrFolder(CurrentStorageLocation, "Projects/" + fileFolderLinearViewModel.Name);
		}
		else if (fileFolderLinearViewModel is FileLinearViewModel)
		{
			FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)fileFolderLinearViewModel;
			if (fileLinearViewModel.IsApplication)
			{
				string[] array = fileLinearViewModel.Parent.DeviceFileFolderInfo.Name.Split(new char[1] { '/' });
				string filePath = array[0] + "/" + array[1];
				DeleteFileOrFolder(CurrentStorageLocation, filePath);
			}
			else
			{
				DeleteFileOrFolder(CurrentStorageLocation, fileLinearViewModel.Parent.DeviceFileFolderInfo.Name);
			}
		}
	}

	private void DeleteFileOrFolder(FileStorageLocation storageLocation, string filePath)
	{
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserDeleting);
		ViewModel.DeleteFileOrFolder(storageLocation, filePath, (bool success) =>
		{
			if (success)
			{
				Refresh(CurrentStorageLocation);
			}
			else
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserDeleteFileFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					DeleteFileOrFolder(storageLocation, filePath);
				}, () =>
				{
					Refresh(CurrentStorageLocation);
				});
			}
		});
	}

	private void PasteButton_Click(object sender, RoutedEventArgs e)
	{
		if (!(FileList.DataGrid.SelectedItem is FolderLinearViewModel folderLinearViewModel))
		{
			return;
		}
		if (folderLinearViewModel.TabCount == 0)
		{
			string destinationPath = "Projects/";
			PasteFileOrFolder(isFolder: true, destinationPath);
			return;
		}
		bool isFolder = false;
		string destinationPath2;
		if (_copyTypeFolder)
		{
			destinationPath2 = "Projects/";
			isFolder = true;
		}
		else
		{
			destinationPath2 = "Projects/" + folderLinearViewModel.Name;
		}
		PasteFileOrFolder(isFolder, destinationPath2);
	}

	private void PasteFileOrFolder(bool isFolder, string destinationPath)
	{
		if (isFolder)
		{
			ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserPastingFolder);
		}
		else
		{
			ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserPastingFile);
		}
		destinationPath = GetUniquePath(_copyStorageLocation, _copyPath, destinationPath);
		PasteFileOrFolderInternal(isFolder, CurrentStorageLocation, destinationPath);
	}

	private void PasteFileOrFolderInternal(bool isFolder, FileStorageLocation destinationStorageLocation, string destinationPath)
	{
		ViewModel.CopyFileOrFolder(_copyStorageLocation, _copyPath, destinationStorageLocation, destinationPath, (bool success) =>
		{
			if (success)
			{
				Refresh(CurrentStorageLocation);
			}
			else
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserPasteFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					PasteFileOrFolder(isFolder, destinationPath);
				}, () =>
				{
					Refresh(CurrentStorageLocation);
				});
			}
		});
	}

	private string GetUniquePath(FileStorageLocation sourceStorageLocation, string sourcePath, string destinationPath)
	{
		string[] array = sourcePath.Split(new char[1] { '/' });
		string[] array2 = destinationPath.Split(new char[1] { '/' });
		if (array.Length == 2)
		{
			string text = array[1];
			if (text == "SD_Card")
			{
				text = "SD_Card_1";
			}
			string newFolderName = text;
			int num = 1;
			while (_projectsFolder.Folders.Where((DeviceFolderInfoViewModel a) => a.Name == newFolderName).Any())
			{
				newFolderName = text + "_" + num;
				num++;
			}
			return "Projects/" + newFolderName;
		}
		string text2 = array[2];
		string destinationFolder = array2[1];
		DeviceFolderInfoViewModel deviceFolderInfoViewModel = ListHelper.Find(_projectsFolder.Folders, (DeviceFolderInfoViewModel a) => a.Name == destinationFolder);
		string newFileName = text2;
		int num2 = 1;
		if (deviceFolderInfoViewModel != null)
		{
			while (deviceFolderInfoViewModel.Files.Where((DeviceFileInfoViewModel a) => a.Name == newFileName).Any())
			{
				newFileName = Path.GetFileNameWithoutExtension(text2) + "_" + num2 + Path.GetExtension(text2);
				num2++;
			}
		}
		return destinationPath + "/" + newFileName;
	}

	private void UploadButton_Click(object sender, RoutedEventArgs e)
	{
		if (FileList.DataGrid.SelectedItem is FileLinearViewModel { Parent: { } parent })
		{
			string name = parent.DeviceFileFolderInfo.Name;
			UploadFile(CurrentStorageLocation, name);
		}
	}

	private void UploadFile(FileStorageLocation storageLocation, string fileName)
	{
		if (fileName == null)
		{
			return;
		}
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserUploadingFile);
		ViewModel.UploadFile(storageLocation, fileName, saveToDisk: true, (bool brickSuccess, bool? fileIOSuccses, byte[] data) =>
		{
			if (!brickSuccess)
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserUploadBrickFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					UploadFile(storageLocation, fileName);
				}, () =>
				{
				});
			}
			else if (!fileIOSuccses.Value)
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserUploadFileIOFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					UploadFile(storageLocation, fileName);
				}, () =>
				{
				});
			}
			else if (brickSuccess && fileIOSuccses.Value)
			{
				HideWaitingDialog();
			}
		});
	}

	private void DownloadButton_Click(object sender, RoutedEventArgs e)
	{
		FolderLinearViewModel folder = FileList.DataGrid.SelectedItem as FolderLinearViewModel;
		if (folder == null && !(ViewModel.RuntimeType == "NXT"))
		{
			return;
		}
		X3OpenFileDialog dlg = new X3OpenFileDialog(Client);
		dlg.Filter = ((ViewModel.RuntimeType == "NXT") ? FileFilters.AllNXTFiles : FileFilters.AllBrickFiles);
		dlg.ShowDialog((bool result) =>
		{
			if (result)
			{
				byte[] data = null;
				try
				{
					using FileStream fileStream = dlg.File.OpenRead();
					using BinaryReader binaryReader = new BinaryReader(fileStream);
					data = binaryReader.ReadBytes((int)fileStream.Length);
				}
				catch (IOException)
				{
					ShowError(MessagesWarningsErrors.MemoryBrowserDownloadFileReadFromDiskFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
					{
						DownloadButton_Click(sender, e);
					}, () =>
					{
						Refresh(CurrentStorageLocation);
					});
					return;
				}
				string destinationFilePath = string.Empty;
				bool flag = false;
				if (ViewModel.RuntimeType == "NXT")
				{
					destinationFilePath = dlg.File.Name;
					flag = _linearFileFolderList.Where((FileFolderLinearViewModel a) => a.Name == dlg.File.Name).Any();
				}
				else if (ViewModel.RuntimeType == "PBR")
				{
					destinationFilePath = "Projects/" + folder.Name + "/" + dlg.File.Name;
					flag = folder.Parent.Files.Where((DeviceFileInfoViewModel a) => a.Name == dlg.File.Name).Any();
				}
				if (flag)
				{
					ShowWarning(MessagesWarningsErrors.MemoryBrowserFileExistsOnBrickOverwrite, GeneralEditor.OverwriteButton, GeneralEditor.CancelButton, () =>
					{
						DownloadFile(CurrentStorageLocation, destinationFilePath, data);
					}, () =>
					{
					});
				}
				else
				{
					DownloadFile(CurrentStorageLocation, destinationFilePath, data);
				}
			}
		});
	}

	private void DownloadFile(FileStorageLocation fileLocation, string destinationFilePath, byte[] data)
	{
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserDownloadingFile);
		ViewModel.DownloadFile(fileLocation, destinationFilePath, data, (bool success) =>
		{
			if (success)
			{
				Refresh(CurrentStorageLocation);
			}
			else
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserDownloadFileFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					DownloadFile(fileLocation, destinationFilePath, data);
				}, () =>
				{
					Refresh(CurrentStorageLocation);
				});
			}
		});
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender == ViewModel)
		{
			ViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ConnectedDevice")
		{
			if (ViewModel.IsDeviceSelected)
			{
				Refresh(CurrentStorageLocation);
			}
			else
			{
				ClearControl();
			}
		}
		else if (e.PropertyName == "Files")
		{
			if (ViewModel.IsDeviceSelected)
			{
				RefreshFileList();
			}
			else
			{
				ClearControl();
			}
		}
		else if (e.PropertyName == "Name")
		{
			if (ViewModel.IsDeviceSelected)
			{
				BrickName.Text = ViewModel.Name;
			}
			else
			{
				ClearControl();
			}
		}
	}

	private void RefreshFileList()
	{
		if (_firstRefresh)
		{
			_firstRefresh = false;
			FirstRefresh();
		}
		long applicationsMemory = 0L;
		long projectsMemory = 0L;
		ClearLinearList();
		if (ViewModel.RuntimeType == "PBR")
		{
			if (CurrentStorageLocation == FileStorageLocation.Brick)
			{
				_applicationsFolder = new DeviceFolderInfoViewModel
				{
					Name = NationalInstruments.X3.Localization.DeviceManager.ApplicationsFolderName,
					Minimized = _applicationsMinimized,
					ReadOnly = true
				};
			}
			_projectsFolder = new DeviceFolderInfoViewModel
			{
				Name = NationalInstruments.X3.Localization.DeviceManager.ProjectsFolderName,
				Minimized = ((CurrentStorageLocation == FileStorageLocation.Brick) ? _projectsMinimized : _projectsSDMinimized),
				ReadOnly = true
			};
			IOrderedEnumerable<DeviceFileFolderInfo> orderedEnumerable = ViewModel.Files.OrderBy((DeviceFileFolderInfo a) => a.Name);
			foreach (DeviceFileFolderInfo item in orderedEnumerable)
			{
				string[] array = item.Name.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 2 && array[0] == "Projects" && array[1] != "SD_Card")
				{
					MakeOrGetLinearFolderViewModel(array[1], _projectsFolder);
				}
				else
				{
					if (array.Length != 3)
					{
						continue;
					}
					string name = array[2];
					string text = array[1];
					int fileSize = item.FileSize;
					if (text == "SD_Card")
					{
						continue;
					}
					if (array[0] == "Projects")
					{
						projectsMemory += fileSize;
						DeviceFolderInfoViewModel deviceFolderInfoViewModel = MakeOrGetLinearFolderViewModel(text, _projectsFolder);
						if (item.ReadOnly)
						{
							deviceFolderInfoViewModel.ReadOnly = true;
						}
						deviceFolderInfoViewModel.Files.Add(new DeviceFileInfoViewModel
						{
							DeviceFileFolderInfo = item,
							Name = name,
							Size = fileSize
						});
					}
					else
					{
						X3Log.DebugLog.Assert(CurrentStorageLocation != FileStorageLocation.SDCard, "Warning: There should be no application folder on the SD Card");
						applicationsMemory += fileSize;
						_applicationsFolder.Files.Add(new DeviceFileInfoViewModel
						{
							DeviceFileFolderInfo = item,
							Name = item.Name,
							Size = fileSize
						});
					}
				}
			}
			if (CurrentStorageLocation == FileStorageLocation.Brick)
			{
				CreateLinearList(_applicationsFolder);
			}
			CreateLinearList(_projectsFolder);
		}
		else
		{
			IOrderedEnumerable<DeviceFileFolderInfo> orderedEnumerable2 = ViewModel.Files.OrderBy((DeviceFileFolderInfo a) => a.Name);
			foreach (DeviceFileFolderInfo item2 in orderedEnumerable2)
			{
				_linearFileFolderList.Add(new FileLinearViewModel(new DeviceFileInfoViewModel
				{
					DeviceFileFolderInfo = item2,
					Name = item2.Name,
					Size = item2.FileSize
				}, 2));
				projectsMemory += item2.FileSize;
			}
		}
		ViewModel.DeviceModel.UpdateStorageInfo((bool s) =>
		{
			if (CurrentStorageLocation == FileStorageLocation.Brick)
			{
				MemoryGraph.FreeSpace = (long)ViewModel.FlashFreeKb * 1024L;
				MemoryGraph.ProjectsMemory = projectsMemory;
				MemoryGraph.ApplicationsMemory = applicationsMemory;
			}
			else
			{
				MemoryGraph.FreeSpace = (long)ViewModel.SDFreeKb * 1024L;
				MemoryGraph.ProjectsMemory = (long)(ViewModel.SDTotalKb - ViewModel.SDFreeKb) * 1024L;
				MemoryGraph.ApplicationsMemory = 0L;
			}
			if (ViewModel.IsSDCardPresent)
			{
				ViewModel.FreeMemory = (long)ViewModel.SDFreeKb * 1024L;
				ViewModel.ProjectsMemory = (long)(ViewModel.SDTotalKb - ViewModel.SDFreeKb) * 1024L;
				ViewModel.ApplicationMemory = 0L;
			}
			else
			{
				ViewModel.FreeMemory = (long)ViewModel.FlashFreeKb * 1024L;
				ViewModel.ProjectsMemory = projectsMemory;
				ViewModel.ApplicationMemory = applicationsMemory;
			}
			MemoryGraph.Update();
		});
	}

	private void FirstRefresh()
	{
		ICompositionHost host = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host;
		X3ProjectInstance x3ProjectInstanceForHost = MultiProjectSupport.GetX3ProjectInstanceForHost(host);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(x3ProjectInstanceForHost.ProjectFileName);
		if (_sdCardPresent)
		{
			_minimizedSDDictionary.Add(fileNameWithoutExtension, value: false);
		}
		else
		{
			_minimizedDictionary.Add(fileNameWithoutExtension, value: false);
		}
	}

	private DeviceFolderInfoViewModel MakeOrGetLinearFolderViewModel(string parentFolderName, DeviceFolderInfoViewModel rootFolder)
	{
		DeviceFolderInfoViewModel deviceFolderInfoViewModel = rootFolder.Folders.Where((DeviceFolderInfoViewModel a) => a.Name == parentFolderName).FirstOrDefault();
		if (deviceFolderInfoViewModel == null)
		{
			DeviceFolderInfoViewModel deviceFolderInfoViewModel2 = new DeviceFolderInfoViewModel();
			deviceFolderInfoViewModel2.Name = parentFolderName;
			deviceFolderInfoViewModel2.Minimized = true;
			deviceFolderInfoViewModel = deviceFolderInfoViewModel2;
			if (CurrentStorageLocation == FileStorageLocation.Brick && _minimizedDictionary.ContainsKey(parentFolderName))
			{
				deviceFolderInfoViewModel.Minimized = _minimizedDictionary[parentFolderName];
			}
			if (CurrentStorageLocation == FileStorageLocation.SDCard && _minimizedSDDictionary.ContainsKey(parentFolderName))
			{
				deviceFolderInfoViewModel.Minimized = _minimizedSDDictionary[parentFolderName];
			}
			rootFolder.Folders.Add(deviceFolderInfoViewModel);
		}
		return deviceFolderInfoViewModel;
	}

	private void CreateLinearList(DeviceFolderInfoViewModel rootFolder)
	{
		_linearFileFolderList.Add(new FolderLinearViewModel(rootFolder, 0));
		if (rootFolder.Minimized)
		{
			return;
		}
		if (rootFolder.Name == NationalInstruments.X3.Localization.DeviceManager.ApplicationsFolderName)
		{
			foreach (DeviceFileInfoViewModel file in rootFolder.Files)
			{
				FileLinearViewModel fileLinearViewModel = new FileLinearViewModel(file, 1);
				fileLinearViewModel.IsApplication = true;
				FileLinearViewModel item = fileLinearViewModel;
				_linearFileFolderList.Add(item);
			}
			return;
		}
		foreach (DeviceFolderInfoViewModel folder in rootFolder.Folders)
		{
			_linearFileFolderList.Add(new FolderLinearViewModel(folder, 1));
			if (folder.Minimized)
			{
				continue;
			}
			foreach (DeviceFileInfoViewModel file2 in folder.Files)
			{
				_linearFileFolderList.Add(new FileLinearViewModel(file2, 2));
			}
		}
	}

	private void ClearLinearList()
	{
		_linearFileFolderList.Clear();
	}

	private void DataGrid_LeftMouseButtonDoubleClickedRow(object sender, RowItemEventArgs e)
	{
		FolderLinearViewModel clickedFolder = e.RowItem as FolderLinearViewModel;
		if (clickedFolder == null)
		{
			return;
		}
		if (clickedFolder.TabCount == 0)
		{
			bool flag = !clickedFolder.Parent.Minimized;
			clickedFolder.Parent.Minimized = flag;
			if (clickedFolder.Name == "Projects")
			{
				if (CurrentStorageLocation == FileStorageLocation.Brick)
				{
					_projectsMinimized = flag;
				}
				else
				{
					_projectsSDMinimized = flag;
				}
			}
			else
			{
				_applicationsMinimized = flag;
			}
		}
		else
		{
			bool minimized = !clickedFolder.Parent.Minimized;
			clickedFolder.Parent.Minimized = minimized;
			UpdateMinimizedDictionary(clickedFolder.Name, minimized);
		}
		if (clickedFolder.TabCount == 0)
		{
			if (!clickedFolder.Parent.Minimized)
			{
				int num = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a == clickedFolder);
				if (clickedFolder.Name == NationalInstruments.X3.Localization.DeviceManager.ApplicationsFolderName)
				{
					foreach (DeviceFileInfoViewModel file in clickedFolder.Parent.Files)
					{
						_linearFileFolderList.Insert(++num, new FileLinearViewModel(file, 1)
						{
							IsApplication = true
						});
					}
					return;
				}
				{
					foreach (DeviceFolderInfoViewModel folder in clickedFolder.Parent.Folders)
					{
						_linearFileFolderList.Insert(++num, new FolderLinearViewModel(folder, 1));
						if (folder.Minimized)
						{
							continue;
						}
						foreach (DeviceFileInfoViewModel file2 in folder.Files)
						{
							_linearFileFolderList.Insert(++num, new FileLinearViewModel(file2, 2));
						}
					}
					return;
				}
			}
			int num2 = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a == clickedFolder);
			int num3 = num2 + 1;
			while (num3 < _linearFileFolderList.Count)
			{
				FileFolderLinearViewModel fileFolderLinearViewModel = _linearFileFolderList[num3];
				if (fileFolderLinearViewModel.TabCount != 0)
				{
					_linearFileFolderList.RemoveAt(num3);
					continue;
				}
				break;
			}
		}
		else
		{
			if (clickedFolder.TabCount != 1)
			{
				return;
			}
			if (!clickedFolder.Parent.Minimized)
			{
				int num4 = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a == clickedFolder);
				{
					foreach (DeviceFileInfoViewModel file3 in clickedFolder.Parent.Files)
					{
						_linearFileFolderList.Insert(++num4, new FileLinearViewModel(file3, 2));
					}
					return;
				}
			}
			int num5 = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a == clickedFolder);
			int num6 = num5 + 1;
			while (num6 < _linearFileFolderList.Count && _linearFileFolderList[num6] is FileLinearViewModel)
			{
				_linearFileFolderList.RemoveAt(num6);
			}
		}
	}

	private void UpdateMinimizedDictionary(string folderName, bool minimized)
	{
		if (CurrentStorageLocation == FileStorageLocation.Brick)
		{
			if (_minimizedDictionary.ContainsKey(folderName))
			{
				_minimizedDictionary[folderName] = minimized;
			}
			else
			{
				_minimizedDictionary.Add(folderName, minimized);
			}
		}
		else if (_minimizedSDDictionary.ContainsKey(folderName))
		{
			_minimizedSDDictionary[folderName] = minimized;
		}
		else
		{
			_minimizedSDDictionary.Add(folderName, minimized);
		}
	}

	private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdateButtons();
	}

	private void DisableButtons()
	{
		((Control)CopyButton).IsEnabled = false;
		((Control)PasteButton).IsEnabled = false;
		((Control)DeleteButton).IsEnabled = false;
		((Control)UploadButton).IsEnabled = false;
		((Control)DownloadButton).IsEnabled = false;
	}

	private void UpdateButtons()
	{
		DisableButtons();
		if (FileList.DataGrid.SelectedItems.Count == 1)
		{
			object selectedItem = FileList.DataGrid.SelectedItem;
			if (selectedItem is FolderLinearViewModel)
			{
				FolderLinearViewModel folderLinearViewModel = (FolderLinearViewModel)selectedItem;
				if (folderLinearViewModel.TabCount == 0 && folderLinearViewModel.Name == "Projects")
				{
					((Control)PasteButton).IsEnabled = !string.IsNullOrEmpty(_copyPath) && _copyTypeFolder;
				}
				else if (folderLinearViewModel.TabCount == 1)
				{
					((Control)PasteButton).IsEnabled = !string.IsNullOrEmpty(_copyPath) && !_copyTypeFolder;
					((Control)CopyButton).IsEnabled = true;
					((Control)DeleteButton).IsEnabled = !folderLinearViewModel.ReadOnly;
					((Control)DownloadButton).IsEnabled = !folderLinearViewModel.ReadOnly;
				}
			}
			else
			{
				FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)selectedItem;
				if (fileLinearViewModel.Parent.DeviceFileFolderInfo.Name == "Projects/BrkProg_SAVE/Demo.rpf")
				{
					((Control)CopyButton).IsEnabled = true;
					((Control)UploadButton).IsEnabled = true;
				}
				else if (!fileLinearViewModel.IsApplication)
				{
					((Control)CopyButton).IsEnabled = true;
					((Control)DeleteButton).IsEnabled = !fileLinearViewModel.ReadOnly;
					((Control)UploadButton).IsEnabled = true;
				}
				else if (fileLinearViewModel.IsApplication)
				{
					((Control)DeleteButton).IsEnabled = !fileLinearViewModel.ReadOnly;
				}
			}
		}
		if (ViewModel.RuntimeType == "NXT")
		{
			((Control)DownloadButton).IsEnabled = true;
			((Control)CopyButton).IsEnabled = false;
			((Control)PasteButton).IsEnabled = false;
		}
	}

	private void ClearControl()
	{
		ClearLinearList();
		BrickName.Text = MessagesWarningsErrors.NoBrickDetected;
		MemoryGraph.FreeSpace = 0L;
		MemoryGraph.ApplicationsMemory = 0L;
		MemoryGraph.ProjectsMemory = 0L;
		MemoryGraph.Update();
	}

	private void Refresh(FileStorageLocation storageLocation)
	{
		if (!ViewModel.IsDeviceSelected)
		{
			ClearControl();
			return;
		}
		_refreshing = true;
		if (_previousStorageLocation == storageLocation)
		{
			SaveSelection();
		}
		_previousStorageLocation = storageLocation;
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserRefreshingMessage);
		ViewModel.ListFiles(storageLocation, (bool a) =>
		{
			if (!a)
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserFailedToRefresh, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					Refresh(storageLocation);
				}, () =>
				{
					ClearLinearList();
				});
			}
			BrickName.Text = ViewModel.Name;
			MemoryGraph.Update();
			HideWaitingDialog();
			RestoreSelection();
			_refreshing = false;
		});
	}

	private void RestoreSelection()
	{
		if (_isSelectionSaved)
		{
			if (_savedSelectionFileName == null)
			{
				int tabCount = ((!_savedSelectionIsRootFolder) ? 1 : 0);
				FileFolderLinearViewModel selectedItem = _linearFileFolderList.Where((FileFolderLinearViewModel a) => a.TabCount == tabCount && a.Name == _savedSelectionFolderName).SingleOrDefault();
				FileList.DataGrid.SelectedItem = selectedItem;
			}
			else
			{
				int num = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a.TabCount == 1 && a.Name == _savedSelectionFolderName);
				for (int num2 = num + 1; num2 < _linearFileFolderList.Count && _linearFileFolderList[num2] is FileLinearViewModel; num2++)
				{
					if (_linearFileFolderList[num2].Name == _savedSelectionFileName)
					{
						FileList.DataGrid.SelectedItem = _linearFileFolderList[num2];
					}
				}
			}
		}
		_isSelectionSaved = false;
		_savedSelectionIsRootFolder = false;
		_savedSelectionFolderName = null;
		_savedSelectionFileName = null;
	}

	private void SaveSelection()
	{
		_isSelectionSaved = false;
		_savedSelectionIsRootFolder = false;
		_savedSelectionFolderName = null;
		_savedSelectionFileName = null;
		object selectedItem = FileList.DataGrid.SelectedItem;
		if (selectedItem == null)
		{
			return;
		}
		_isSelectionSaved = true;
		if (selectedItem is FolderLinearViewModel)
		{
			FolderLinearViewModel folderLinearViewModel = (FolderLinearViewModel)selectedItem;
			_savedSelectionFolderName = folderLinearViewModel.Name;
			_savedSelectionIsRootFolder = folderLinearViewModel.TabCount == 0;
			return;
		}
		FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)selectedItem;
		string[] array = fileLinearViewModel.Parent.DeviceFileFolderInfo.Name.Split(new char[1] { '/' });
		if (array.Count() > 1)
		{
			_savedSelectionFolderName = array[1];
		}
		_savedSelectionFileName = fileLinearViewModel.Name;
	}

	private void ShowWaitingDialog(string message)
	{
		((UIElement)_progressBarGrid).Visibility = (Visibility)0;
		_progressBarStatus.Text = message;
	}

	private void HideWaitingDialog()
	{
		((UIElement)_progressBarGrid).Visibility = (Visibility)1;
		_progressBarStatus.Text = string.Empty;
	}

	private void ShowWarning(string error, string button1Text, string button2Text, Action action1, Action action2)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		_statusImage.Source = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/warning-icon.png", UriKind.Relative));
		ShowErrorInternal(error, button1Text, button2Text, action1, action2);
	}

	private void ShowError(string error, string button1Text, string button2Text, Action action1, Action action2)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		_statusImage.Source = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/error-icon.png", UriKind.Relative));
		ShowErrorInternal(error, button1Text, button2Text, action1, action2);
	}

	private void ShowErrorInternal(string error, string button1Text, string button2Text, Action action1, Action action2)
	{
		HideWaitingDialog();
		((UIElement)_statusGrid).Visibility = (Visibility)0;
		_statusTextBlock.Text = error;
		((ContentControl)_status1Button).Content = button1Text;
		((UIElement)_status2Button).Visibility = (Visibility)1;
		if (!string.IsNullOrEmpty(button2Text))
		{
			((ContentControl)_status2Button).Content = button2Text;
			((UIElement)_status2Button).Visibility = (Visibility)0;
		}
		_tempAction1 = action1;
		_tempAction2 = action2;
	}

	private void Status1_Click(object sender, RoutedEventArgs e)
	{
		Action tempAction = _tempAction1;
		HideError();
		tempAction();
	}

	private void Status2_Click(object sender, RoutedEventArgs e)
	{
		Action tempAction = _tempAction2;
		HideError();
		tempAction();
	}

	private void HideError()
	{
		((UIElement)_statusGrid).Visibility = (Visibility)1;
		_statusTextBlock.Text = string.Empty;
		((ContentControl)_status1Button).Content = string.Empty;
		((ContentControl)_status2Button).Content = string.Empty;
		_tempAction1 = null;
		_tempAction2 = null;
	}

	private List<DeviceFileFolderInfo> CreateTestFileList()
	{
		List<DeviceFileFolderInfo> list = new List<DeviceFileFolderInfo>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary["Projects/myVI/vi.rbf"] = 2048;
		dictionary["Applications/myVI/vi.rbf"] = 5928;
		dictionary["Projects/Tracer/robot.txt"] = 10;
		dictionary["Projects/Tracer/main.rbf"] = 1023;
		dictionary["Projects/Tracer/data.log"] = 1023;
		dictionary["Projects/Tracer/tracker.vix"] = 2093;
		dictionary["Applications/Tracer/tracer.rbf"] = 10293;
		dictionary["Projects/myVI/data_processing.rbf"] = 1028;
		dictionary["Applications/Old Tracer/tracer.rbf"] = 8273;
		dictionary["Applications/Old Tracer/data.log"] = 1023;
		foreach (string key in dictionary.Keys)
		{
			list.Add(new DeviceFileFolderInfo
			{
				Name = key,
				FileSize = dictionary[key]
			});
		}
		return list;
	}

	[DebuggerNonUserCode]
	static MemoryBrowserChildWindow()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
	}
}
