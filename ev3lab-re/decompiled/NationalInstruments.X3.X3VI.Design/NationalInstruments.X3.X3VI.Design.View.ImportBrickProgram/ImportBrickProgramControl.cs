using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.ImportBrickProgram;

public partial class ImportBrickProgramControl : UserControl, IToolChildWindowContent, IPartImportsSatisfiedNotification, IWeakEventListener
{
	private ToolChildWindow _parentChildWindow;








	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ImportOnBrickProgramHelper ImportOnBrickProgramHelper { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public DeviceViewModel DeviceViewModel { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	public ImportBrickProgramControl()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		InitializeComponent();
		_statusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserRefreshingMessage);
		((Control)ImportButton).IsEnabled = false;
		((Selector)_fileListBox).SelectionChanged += _fileListBox_SelectionChanged;
		((FrameworkElement)this).Loaded += ImportBrickProgramControl_Loaded;
	}

	private void _fileListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)_fileListBox).SelectedItem != null)
		{
			((Control)ImportButton).IsEnabled = true;
		}
		else
		{
			((Control)ImportButton).IsEnabled = false;
		}
	}

	private void ImportBrickProgramControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			PropertyChangedEventManager.AddListener(DeviceViewModel, this, string.Empty);
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = MessagesWarningsErrors.ImportBrickProgramTitle;
	}

	public void OnImportsSatisfied()
	{
		Refresh();
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void Import_Click(object sender, RoutedEventArgs e)
	{
		if (((Selector)_fileListBox).SelectedItem is ImportBrickProgramViewModel vm)
		{
			Import(vm);
		}
	}

	private void Import(ImportBrickProgramViewModel vm)
	{
		_parentChildWindow.HasCloseButton = false;
		((Control)ImportButton).IsEnabled = false;
		((Control)CloseButton).IsEnabled = false;
		_statusTextBlock.Text = string.Format(GeneralDialogs.BlockImportStateImporting, vm.Name);
		DeviceViewModel.UploadFile(FileStorageLocation.Brick, vm.BrickPath, saveToDisk: false, (bool brickSuccess, bool? fileIOSuccses, byte[] data) =>
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Expected Obj, but got Unknown
			if (brickSuccess)
			{
				string fileName = vm.Name;
				Document document = NewDocumentHelper.CreateAndName(DocumentManager, "X3VIDocument", ref fileName, null, Host, persistent: true);
				try
				{
					using (MemoryStream s = new MemoryStream(data))
					{
						ImportOnBrickProgramHelper.ImportOnBrickProgram(s, ((VIDocument)document).VirtualInstrument.BlockDiagram);
					}
					_statusTextBlock.Text = GeneralDialogs.BlockImportStateImportSuccessful;
				}
				catch (Exception exception)
				{
					X3Log.DebugLog.ReportError(exception, "Importing brick program to EV3 Program failed");
					_statusTextBlock.Text = GeneralDialogs.BlockImportStateImportCompletedWithErrors;
				}
				document.DocumentManager.EditDocument(document, activateExisting: true);
				DispatcherTimer val = new DispatcherTimer();
				val.Interval = TimeSpan.FromSeconds(2.0);
				DispatcherTimer timer = val;
				timer.Tick += (object obj, EventArgs e) =>
				{
					X3VIDocument x3VIDocument = document as X3VIDocument;
					BlockDiagram blockDiagram = x3VIDocument.X3VIDiagramControl.BlockDiagram;
					(from a in blockDiagram.Children
						where a is StartBlock
						select (StartBlock)a).Single();
					ImportOnBrickProgramHelper.RetractAllWires(blockDiagram);
					_parentChildWindow.HasCloseButton = true;
					((Control)ImportButton).IsEnabled = ((Selector)_fileListBox).SelectedItem != null;
					((Control)CloseButton).IsEnabled = true;
					HideWaitingDialog();
					timer.Stop();
				};
				timer.Start();
			}
			else
			{
				MessageDialog.ShowError(MessagesWarningsErrors.MemoryBrowserUploadBrickFailed, GeneralEditor.RetryButton, () =>
				{
					Import(vm);
				}, GeneralEditor.CancelButton, () =>
				{
				}, () =>
				{
				});
				_statusTextBlock.Text = GeneralDialogs.BlockImportStateImportCompletedWithErrors;
				_parentChildWindow.HasCloseButton = true;
				((Control)ImportButton).IsEnabled = ((Selector)_fileListBox).SelectedItem != null;
				((Control)CloseButton).IsEnabled = true;
				HideWaitingDialog();
			}
		});
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender == DeviceViewModel)
		{
			ViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ConnectedDevice")
		{
			if (DeviceViewModel.IsDeviceSelected)
			{
				Refresh();
			}
			else
			{
				ClearControl();
			}
		}
		else if (e.PropertyName == "Files")
		{
			if (DeviceViewModel.IsDeviceSelected)
			{
				UpdateFileList();
			}
			else
			{
				ClearControl();
			}
		}
	}

	private void ClearControl()
	{
		((ItemsControl)_fileListBox).ItemsSource = null;
	}

	private void UpdateFileList()
	{
		List<ImportBrickProgramViewModel> list = new List<ImportBrickProgramViewModel>();
		IOrderedEnumerable<DeviceFileFolderInfo> orderedEnumerable = DeviceViewModel.Files.OrderBy((DeviceFileFolderInfo a) => a.Name);
		foreach (DeviceFileFolderInfo item in orderedEnumerable)
		{
			string[] array = item.Name.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 3)
			{
				_ = array[2];
				string text = array[1];
				_ = item.FileSize;
				if (!(text == "SD_Card") && !(text != "BrkProg_SAVE"))
				{
					list.Add(new ImportBrickProgramViewModel(item.Name));
				}
			}
		}
		((ItemsControl)_fileListBox).ItemsSource = list;
	}

	private void Refresh()
	{
		ShowWaitingDialog(MessagesWarningsErrors.MemoryBrowserRefreshingMessage);
		DeviceViewModel.ListFiles(FileStorageLocation.Brick, (bool a) =>
		{
			if (!a)
			{
				MessageDialog.ShowError(MessagesWarningsErrors.MemoryBrowserFailedToRefresh, GeneralEditor.RetryButton, () =>
				{
					Refresh();
				}, GeneralEditor.CancelButton, () =>
				{
					ClearControl();
				}, () =>
				{
					ClearControl();
				});
			}
			HideWaitingDialog();
		});
	}

	private void ShowWaitingDialog(string message)
	{
		((UIElement)_progressDialog).Visibility = (Visibility)0;
		_progressDialog.Text = message;
	}

	private void HideWaitingDialog()
	{
		((UIElement)_progressDialog).Visibility = (Visibility)1;
		_progressDialog.Text = string.Empty;
	}

}
