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
using NationalInstruments.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View;

public partial class DataLogUploaderChildWindow : UserControl, IToolChildWindowContent, IWeakEventListener
{
	private DeviceFolderInfoViewModel _projectsFolder;

	private ObservableCollection<FileFolderLinearViewModel> _linearFileFolderList;

	private ToolChildWindow _parentChildWindow;

	private bool _maxExperimentsImportLimitReached;

	private Dictionary<string, bool> _minimizedDictionary;

	private Dictionary<string, bool> _minimizedSDDictionary;

	private string _currentComputerPath;

	public static readonly DependencyProperty CurrentStorageLocationProperty = DependencyProperty.Register("CurrentStorageLocation", typeof(FileStorageLocation), typeof(DataLogUploaderChildWindow), new PropertyMetadata((PropertyChangedCallback)CurrentStorageLocationChanged));

	public static readonly DependencyProperty IsSDCardPresentProperty = DependencyProperty.Register("IsSDCardPresent", typeof(bool), typeof(DataLogUploaderChildWindow), new PropertyMetadata((object)true, (PropertyChangedCallback)OnIsSDCardPresentChanged));

	private FileFolderLinearViewModel _currentDisplayedGraph;

	private bool _refreshing;

	private FileStorageLocation _previousStorageLocation;

	private bool _isSelectionSaved;

	private string _savedSelectionFolderName;

	private string _savedSelectionFileName;

	private Action _tempAction1;

	private Action _tempAction2;























	[Import]
	public IClient Client { get; set; }

	[Import]
	public DeviceViewModel DeviceViewModel { get; set; }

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

	[Import]
	public ModeSelectorModel ModeSelectorModel { get; set; }

	private ChartCollection<double, double>[] _chartCollections { get; set; }

	private static void CurrentStorageLocationChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		DataLogUploaderChildWindow dataLogUploaderChildWindow = (DataLogUploaderChildWindow)sender;
		dataLogUploaderChildWindow.Refresh((FileStorageLocation)e.NewValue);
		dataLogUploaderChildWindow.ClearGraph();
	}

	private static void OnIsSDCardPresentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DataLogUploaderChildWindow dataLogUploaderChildWindow = (DataLogUploaderChildWindow)(object)d;
		bool flag = (bool)e.NewValue;
		if (!flag && dataLogUploaderChildWindow.CurrentStorageLocation == FileStorageLocation.SDCard)
		{
			dataLogUploaderChildWindow._linearFileFolderList.Clear();
			dataLogUploaderChildWindow.ClearGraph();
		}
		if (flag && dataLogUploaderChildWindow.CurrentStorageLocation == FileStorageLocation.SDCard && !dataLogUploaderChildWindow._refreshing)
		{
			dataLogUploaderChildWindow.Refresh(dataLogUploaderChildWindow.CurrentStorageLocation);
		}
	}

	public void SetupContent(ToolChildWindow childWindow)
	{
		_parentChildWindow = childWindow;
		_parentChildWindow.Title = NationalInstruments.X3.Localization.DeviceManager.DataLogFileManagerTitle;
	}

	public DataLogUploaderChildWindow()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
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
		DisableButtons();
		((FrameworkElement)this).Loaded += DataLogUploaderChildWindow_FirstLoaded;
	}

	private void DataLogUploaderChildWindow_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= DataLogUploaderChildWindow_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((FrameworkElement)this).DataContext = DeviceViewModel;
			_currentComputerPath = Client.ComputeInitialDirectoryOrGuaranteedFallback(null);
			Path.Text = _currentComputerPath;
			PropertyChangedEventManager.AddListener(ViewModel, this, string.Empty);
			((FrameworkElement)this).Unloaded += DataLogUploaderChildWindow_Unloaded;
			Refresh(CurrentStorageLocation);
			ClearGraph();
		}
	}

	private void DataLogUploaderChildWindow_Unloaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Unloaded -= DataLogUploaderChildWindow_Unloaded;
		X3Log.DebugLog.Assert(ViewModel != null, "Warning: ViewModel should not be null in DataLogUploaderChildWindow_Unloaded");
		PropertyChangedEventManager.RemoveListener(ViewModel, this, string.Empty);
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void DeleteButton_Click(object sender, RoutedEventArgs e)
	{
		FileFolderLinearViewModel fileFolderLinearViewModel = FileList.DataGrid.SelectedItem as FileFolderLinearViewModel;
		if (!(fileFolderLinearViewModel is FolderLinearViewModel) && fileFolderLinearViewModel is FileLinearViewModel)
		{
			FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)fileFolderLinearViewModel;
			DeleteFile(fileLinearViewModel.Parent.DeviceFileFolderInfo.Name);
		}
	}

	private void DeleteFile(string filePath)
	{
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserDeleting);
		ClearGraph();
		ViewModel.DeleteFileOrFolder(CurrentStorageLocation, filePath, (bool success) =>
		{
			if (success)
			{
				Refresh(CurrentStorageLocation);
			}
			else
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserDeleteFileFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					DeleteFile(filePath);
				}, () =>
				{
					Refresh(CurrentStorageLocation);
				});
			}
		});
	}

	private void DeleteAllButton_Click(object sender, RoutedEventArgs e)
	{
		FileFolderLinearViewModel fileFolderLinearViewModel = FileList.DataGrid.SelectedItem as FileFolderLinearViewModel;
		if (fileFolderLinearViewModel is FolderLinearViewModel)
		{
			FolderLinearViewModel folder = (FolderLinearViewModel)fileFolderLinearViewModel;
			DeleteAll(folder);
		}
		else
		{
			_ = fileFolderLinearViewModel is FileLinearViewModel;
		}
	}

	private void DeleteAll(FolderLinearViewModel folder)
	{
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserDeletingAll);
		ClearGraph();
		IEnumerator<DeviceFileInfoViewModel> files = folder.Parent.Files.Where((DeviceFileInfoViewModel a) => a.Name.EndsWith(".rdf", StringComparison.OrdinalIgnoreCase)).GetEnumerator();
		Action deleteFile = null;
		deleteFile = () =>
		{
			files.MoveNext();
			DeviceFileInfoViewModel current = files.Current;
			if (current != null)
			{
				ViewModel.DeleteFileOrFolder(CurrentStorageLocation, current.DeviceFileFolderInfo.Name, (bool success) =>
				{
					if (success)
					{
						deleteFile();
					}
					else
					{
						ShowError(MessagesWarningsErrors.MemoryBrowserDeleteFileFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
						{
							DeleteAll(folder);
						}, () =>
						{
							Refresh(CurrentStorageLocation);
						});
					}
				});
			}
			else
			{
				Refresh(CurrentStorageLocation);
			}
		};
		deleteFile();
	}

	private void ImportButton_Click(object sender, RoutedEventArgs e)
	{
		if (_maxExperimentsImportLimitReached)
		{
			MessageDialog.ShowWarning(MessagesWarningsErrors.DatalogImportLargeFileWarning);
		}
		if (FileList.DataGrid.SelectedItem is FileLinearViewModel)
		{
			FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)FileList.DataGrid.SelectedItem;
			DeviceFileInfoViewModel parent = fileLinearViewModel.Parent;
			if (parent == null)
			{
				return;
			}
			string name = parent.DeviceFileFolderInfo.Name;
			if (name != null)
			{
				DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
				if (dataLogExperimentView != null)
				{
					ImportDatalogFile(CurrentStorageLocation, name, dataLogExperimentView);
				}
			}
		}
		else if (FileList.DataGrid.SelectedItem is DiskFileLinearViewModel)
		{
			DiskFileLinearViewModel vm = (DiskFileLinearViewModel)FileList.DataGrid.SelectedItem;
			DataLoggingPortal dataLogExperimentView2 = GetDataLogExperimentView();
			if (dataLogExperimentView2 != null)
			{
				ImportFileFromDisk(vm, dataLogExperimentView2);
			}
		}
	}

	private void ImportFileFromDisk(DiskFileLinearViewModel vm, DataLoggingPortal dataloggerView)
	{
		byte[] array = null;
		bool flag = false;
		try
		{
			array = File.ReadAllBytes(vm.FilePath);
		}
		catch (Exception exception)
		{
			X3Log.DebugLog.ReportError(exception, "Error Loading DataLog File");
			ShowError(MessagesWarningsErrors.MemoryBrowserDownloadFileReadFromDiskFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
			{
				ImportFileFromDisk(vm, dataloggerView);
			}, () =>
			{
			});
			flag = true;
		}
		if (!flag && array != null)
		{
			dataloggerView.ViewModel.DataService.ParseImportedDatalogFile(array);
		}
	}

	private void ImportDatalogFile(FileStorageLocation storageLocation, string fileName, DataLoggingPortal dataloggerView)
	{
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserImportingFile);
		dataloggerView.ViewModel.DataService.ImportDatalogFile(storageLocation, fileName, (bool brickSuccess, bool? softwareImportSuccess) =>
		{
			if (!brickSuccess)
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserImportingFileFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					ImportDatalogFile(storageLocation, fileName, dataloggerView);
				}, () =>
				{
					HideWaitingDialog();
				});
			}
			else if (!softwareImportSuccess.Value)
			{
				ShowError(MessagesWarningsErrors.MemoryBrowserImportingFileSoftwareFailed, GeneralEditor.RetryButton, GeneralEditor.CancelButton, () =>
				{
					ImportDatalogFile(storageLocation, fileName, dataloggerView);
				}, () =>
				{
					HideWaitingDialog();
				});
			}
			else
			{
				HideWaitingDialog();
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
			if (CurrentStorageLocation != FileStorageLocation.Computer)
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
		_projectsFolder = new DeviceFolderInfoViewModel
		{
			Name = NationalInstruments.X3.Localization.DeviceManager.ProjectsFolderName,
			Minimized = false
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
				if (array.Length != 3 || array[0] != "Projects" || !array[2].EndsWith(".rdf", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string name = array[2];
				string text = array[1];
				int fileSize = item.FileSize;
				if (!(text == "SD_Card"))
				{
					if (array.Length > 1 && array[^2] != string.Empty)
					{
						text = array[^2];
					}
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
			}
		}
		ClearLinearList();
		CreateLinearList(_projectsFolder);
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
		foreach (DeviceFolderInfoViewModel folder in rootFolder.Folders)
		{
			_linearFileFolderList.Add(new FolderLinearViewModel(folder, 0));
			if (folder.Minimized)
			{
				continue;
			}
			foreach (DeviceFileInfoViewModel file in folder.Files)
			{
				_linearFileFolderList.Add(new FileLinearViewModel(file, 1));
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
		bool flag = !clickedFolder.Parent.Minimized;
		clickedFolder.Parent.Minimized = flag;
		UpdateMinimizedDictionary(clickedFolder.Name, flag);
		if (clickedFolder.TabCount != 0)
		{
			return;
		}
		if (flag)
		{
			int num = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a == clickedFolder);
			int num2 = num + 1;
			while (num2 < _linearFileFolderList.Count && _linearFileFolderList[num2] is FileLinearViewModel)
			{
				_linearFileFolderList.RemoveAt(num2);
			}
			return;
		}
		int num3 = _linearFileFolderList.FindIndex((FileFolderLinearViewModel a) => a == clickedFolder);
		foreach (DeviceFileInfoViewModel file in clickedFolder.Parent.Files)
		{
			_linearFileFolderList.Insert(++num3, new FileLinearViewModel(file, 1));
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
		_graphDate.Text = string.Empty;
		if (FileList.DataGrid.SelectedItem is FileLinearViewModel)
		{
			UpdateGraph((FileLinearViewModel)FileList.DataGrid.SelectedItem);
		}
		else if (FileList.DataGrid.SelectedItem is DiskFileLinearViewModel)
		{
			UpdateGraph((DiskFileLinearViewModel)FileList.DataGrid.SelectedItem);
		}
		UpdateButtons();
	}

	private void UpdateGraph(FileLinearViewModel fileLinearViewModel)
	{
		((UIElement)_graphMessageBorder).Visibility = (Visibility)0;
		_graphMessage.Text = MessagesWarningsErrors.DataLogImportGraphLoadingMessage;
		_currentDisplayedGraph = fileLinearViewModel;
		ViewModel.UploadFile(CurrentStorageLocation, fileLinearViewModel.Parent.DeviceFileFolderInfo.Name, saveToDisk: false, (bool brickSuccess, bool? fileIOSuccses, byte[] importedFile) =>
		{
			if (!brickSuccess)
			{
				_graphMessage.Text = MessagesWarningsErrors.DataLogImportGraphLoadingMessage;
			}
			else if (brickSuccess && fileIOSuccses.Value)
			{
				((UIElement)_graphMessageBorder).Visibility = (Visibility)1;
				LoadGraphData(importedFile);
			}
		});
	}

	private void UpdateGraph(DiskFileLinearViewModel diskFileLinearViewModel)
	{
		((UIElement)_graphMessageBorder).Visibility = (Visibility)0;
		_graphMessage.Text = MessagesWarningsErrors.DataLogImportGraphLoadingMessage;
		_currentDisplayedGraph = diskFileLinearViewModel;
		try
		{
			byte[] data = File.ReadAllBytes(diskFileLinearViewModel.FilePath);
			((UIElement)_graphMessageBorder).Visibility = (Visibility)1;
			LoadGraphData(data);
		}
		catch
		{
		}
	}

	private void ClearGraph()
	{
		if (MyGraph != null)
		{
			MyGraph.DataSource = null;
			MyGraph.Plots.Clear();
		}
	}

	private void LoadGraphData(byte[] data)
	{
		_maxExperimentsImportLimitReached = false;
		ClearGraph();
		ParsedDatalogFile parsedDatalogFile = new ParsedDatalogFile();
		try
		{
			using MemoryStream stream = new MemoryStream(data);
			using DatalogFileReader datalogFileReader = new DatalogFileReader(stream, 1024);
			while (datalogFileReader.PeekChar() != -1 && !_maxExperimentsImportLimitReached)
			{
				ParsedDatalogFileHeaderSection parsedDatalogFileHeaderSection = DataLogExperimentDataService.ReadHeaderSection(datalogFileReader);
				DateTime timeStamp = parsedDatalogFileHeaderSection.TimeStamp;
				if (timeStamp.Ticks != new DateTime(1970, 1, 1, 0, 0, 0, 0).Ticks)
				{
					_graphDate.Text = timeStamp.ToString("MMMM dd, yyyy") + " " + timeStamp.ToLongTimeString();
					_currentDisplayedGraph.DateCreated = timeStamp;
				}
				ParsedDatalogFileDataSection data2 = DataLogExperimentDataService.ReadDataSection(datalogFileReader, parsedDatalogFileHeaderSection);
				if (parsedDatalogFile.Experiments.Count < 15)
				{
					parsedDatalogFile.AddExperiment(new ParsedDatalogFileExperimentSection(parsedDatalogFileHeaderSection, data2));
				}
				else
				{
					_maxExperimentsImportLimitReached = true;
				}
			}
			CreateDatasetPreview(parsedDatalogFile);
		}
		catch
		{
			_graphDate.Text = string.Empty;
			_graphMessage.Text = MessagesWarningsErrors.DataLogImportGraphLoadFailedError;
			((UIElement)_graphMessageBorder).Visibility = (Visibility)0;
		}
	}

	public void CreateDatasetPreview(ParsedDatalogFile parsedDatalogFile)
	{
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected Obj, but got Unknown
		if (parsedDatalogFile == null)
		{
			return;
		}
		_chartCollections = new ChartCollection<double, double>[parsedDatalogFile.NumberOfDatasets];
		for (int i = 0; i < _chartCollections.Count(); i++)
		{
			_chartCollections[i] = new ChartCollection<double, double>(parsedDatalogFile.MaxDatasetSize);
		}
		for (int j = 0; j < parsedDatalogFile.AllDatasets.Count; j++)
		{
			_chartCollections[j].Append(parsedDatalogFile.AllDatasets[j].XValues, parsedDatalogFile.AllDatasets[j].YValues);
		}
		foreach (ParsedDatalogFileExperimentSection experiment in parsedDatalogFile.Experiments)
		{
			if (!experiment.IsValid)
			{
				continue;
			}
			if (((DoubleAxis)MyGraph.Axes[0]).Range.Maximum < experiment.CalculatedDuration)
			{
				((DoubleAxis)MyGraph.Axes[0]).Range = new Range<double>(0.0, experiment.CalculatedDuration);
			}
			for (int k = 0; k < experiment.HeaderSection.Sensors.Length; k++)
			{
				Plot plot = new Plot();
				BlockDefinition sensorBlockDefinition = GetSensorBlockDefinition(experiment.HeaderSection.Sensors[k]);
				if (sensorBlockDefinition != null)
				{
					double rangeMin = sensorBlockDefinition.HardwareModeInfo.RangeMin;
					double rangeMax = sensorBlockDefinition.HardwareModeInfo.RangeMax;
					DataLoggingPortal dataLogExperimentView = GetDataLogExperimentView();
					DatalogExpPortConfigInfo configInfofromBlockDefinition = dataLogExperimentView.ViewModel.DataService.GetConfigInfofromBlockDefinition(sensorBlockDefinition);
					Brush val = (Brush)(object)((configInfofromBlockDefinition == null) ? ColorHelpers.ConvertHexStringToSolidColorBrush(sensorBlockDefinition.PolyGroup.Hardware.EV3PlotColor) : ColorHelpers.ConvertHexStringToSolidColorBrush(configInfofromBlockDefinition.SelectedPlotColor));
					LinePlotRenderer linePlotRenderer = new LinePlotRenderer();
					linePlotRenderer.StrokeThickness = 2.0;
					linePlotRenderer.Stroke = val;
					PointPlotRenderer pointPlotRenderer = new PointPlotRenderer();
					pointPlotRenderer.Size = new Size(3.0, 3.0);
					pointPlotRenderer.StrokeThickness = 2.0;
					pointPlotRenderer.Shape = PointShape.Ellipse;
					pointPlotRenderer.Fill = val;
					pointPlotRenderer.StrokeLineJoin = (PenLineJoin)1;
					if (experiment.DataSection.Datasets[k].Size == 1)
					{
						pointPlotRenderer.Stroke = val;
						pointPlotRenderer.Stroke.Opacity = 1.0;
					}
					else
					{
						pointPlotRenderer.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
						pointPlotRenderer.Stroke.Opacity = 0.0;
					}
					PlotRendererGroup plotRendererGroup = new PlotRendererGroup();
					plotRendererGroup.PlotRenderers.Add(linePlotRenderer);
					plotRendererGroup.PlotRenderers.Add(pointPlotRenderer);
					plot.Renderer = plotRendererGroup;
					plot.VerticalScale = CreateAxis(rangeMin, rangeMax, (Orientation)0, val);
				}
				MyGraph.Plots.Add(plot);
			}
		}
		MyGraph.DataSource = _chartCollections;
	}

	private BlockDefinition GetSensorBlockDefinition(string sensorHeader)
	{
		string[] array = sensorHeader.Split(new char[1] { '_' });
		if (array.Count() == 3)
		{
			_ = array[0];
			string hardwareModeInfoName = array[1];
			_ = array[2];
			ModeSelectorCategory modeSelectorCategory = ModeSelectorModel.ModeSelectorCategories.Where((ModeSelectorCategory t) => t.Name == "Datalogger").FirstOrDefault();
			ModeSelectorBlock modeSelectorBlock = modeSelectorCategory.Categories.SelectMany((ModeSelectorCategory t) => t.AllBlocks.Where((ModeSelectorBlock block) => (block.BlockDefinition.HardwareModeInfo != null && (block.BlockDefinition.HardwareModeInfo.Name == hardwareModeInfoName || block.BlockDefinition.HardwareModeInfo.AlternativeName == hardwareModeInfoName)) ? true : false)).FirstOrDefault();
			if (modeSelectorBlock != null)
			{
				return modeSelectorBlock.BlockDefinition;
			}
		}
		return null;
	}

	private static DoubleAxis CreateAxis(double min, double max, Orientation orientation, Brush color)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		DoubleAxis doubleAxis = new DoubleAxis();
		doubleAxis.Range = new Range<double>(min, max);
		doubleAxis.Adjuster = RangeAdjuster.None;
		doubleAxis.Orientation = orientation;
		doubleAxis.LabelVisibility = (Visibility)1;
		doubleAxis.MajorGridLines = new GridLines();
		doubleAxis.MajorGridLines.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
		return doubleAxis;
	}

	private void DisableButtons()
	{
		((Control)ImportButton).IsEnabled = false;
		((Control)DeleteButton).IsEnabled = false;
		((Control)DeleteAllButton).IsEnabled = false;
	}

	private void UpdateButtons()
	{
		DisableButtons();
		if (FileList.DataGrid.SelectedItems.Count != 1)
		{
			return;
		}
		object selectedItem = FileList.DataGrid.SelectedItem;
		if (selectedItem is DiskFileLinearViewModel)
		{
			((Control)ImportButton).IsEnabled = true;
		}
		else if (selectedItem is FolderLinearViewModel)
		{
			FolderLinearViewModel folderLinearViewModel = (FolderLinearViewModel)selectedItem;
			if (folderLinearViewModel.TabCount == 0)
			{
				((Control)DeleteAllButton).IsEnabled = !folderLinearViewModel.ReadOnly;
			}
		}
		else
		{
			FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)selectedItem;
			((Control)DeleteButton).IsEnabled = !fileLinearViewModel.ReadOnly;
			((Control)ImportButton).IsEnabled = true;
		}
	}

	private void BrowseButton_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.InitialDirectory = _currentComputerPath;
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.DataLog;
		ofd.ShowDialog((bool result) =>
		{
			try
			{
				if (result)
				{
					UpdateDiskFileList(System.IO.Path.GetDirectoryName(ofd.File.FullName));
					FileList.DataGrid.SelectedItem = _linearFileFolderList.Where((FileFolderLinearViewModel a) => a.Name == ofd.File.Name).Single();
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading DataLog File Folder" + ex);
			}
		});
	}

	private void UpdateDiskFileList(string defaultDirectory)
	{
		Path.Text = (_currentComputerPath = defaultDirectory);
		if (!Directory.Exists(defaultDirectory))
		{
			return;
		}
		_linearFileFolderList.Clear();
		foreach (string item in Directory.EnumerateFiles(defaultDirectory))
		{
			if (System.IO.Path.GetExtension(item) == ".rdf")
			{
				_linearFileFolderList.Add(new DiskFileLinearViewModel(System.IO.Path.GetFileName(item), item));
			}
		}
	}

	private void ClearControl()
	{
		ClearLinearList();
		BrickName.Text = MessagesWarningsErrors.NoBrickDetected;
	}

	private void Refresh(FileStorageLocation storageLocation)
	{
		if (storageLocation == FileStorageLocation.Computer)
		{
			((UIElement)_computerBrowseGrid).Visibility = (Visibility)0;
			if (ViewModel.IsDeviceSelected)
			{
				BrickName.Text = ViewModel.Name;
			}
			else
			{
				ClearControl();
			}
			UpdateDiskFileList(_currentComputerPath);
			return;
		}
		if (!ViewModel.IsDeviceSelected)
		{
			((UIElement)_computerBrowseGrid).Visibility = (Visibility)1;
			ClearControl();
			return;
		}
		((UIElement)_computerBrowseGrid).Visibility = (Visibility)1;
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
				int tabCount = 0;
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
		_savedSelectionFolderName = null;
		_savedSelectionFileName = null;
	}

	private void SaveSelection()
	{
		_isSelectionSaved = false;
		_savedSelectionFolderName = null;
		_savedSelectionFileName = null;
		object selectedItem = FileList.DataGrid.SelectedItem;
		if (selectedItem != null)
		{
			_isSelectionSaved = true;
			if (selectedItem is FolderLinearViewModel)
			{
				FolderLinearViewModel folderLinearViewModel = (FolderLinearViewModel)selectedItem;
				_savedSelectionFolderName = folderLinearViewModel.Name;
			}
			else if (selectedItem is FileLinearViewModel)
			{
				FileLinearViewModel fileLinearViewModel = (FileLinearViewModel)selectedItem;
				_savedSelectionFolderName = fileLinearViewModel.Parent.DeviceFileFolderInfo.Name.Split(new char[1] { '/' })[1];
				_savedSelectionFileName = fileLinearViewModel.Name;
			}
		}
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

	private void ShowError(string error, string button1Text, string button2Text, Action action1, Action action2)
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

	private DataLoggingPortal GetDataLogExperimentView()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return ((DataLogExperimentDocumentEditControl)editor).DataLoggingPortal;
				}
			}
		}
		return null;
	}

	[DebuggerNonUserCode]
	static DataLogUploaderChildWindow()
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
