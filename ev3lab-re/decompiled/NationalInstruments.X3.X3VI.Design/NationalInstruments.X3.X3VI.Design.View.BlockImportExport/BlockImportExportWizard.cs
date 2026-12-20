using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using ICSharpCode.SharpZipLib.Silverlight.Core;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.BlockImportExport;

public partial class BlockImportExportWizard : UserControl, IToolChildWindowContent, IPartImportsSatisfiedNotification
{
	private ToolChildWindow _parentChildWindow;

	private string _currentPath;

	private bool _loaded;

	private Action _tempAction1;

	private Action _tempAction2;





















	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	public BlockImportExportWizard()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		InitializeComponent();
		_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
		_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
		ImportDataGrid.SelectionChanged += ImportDataGrid_SelectionChanged;
		ManageDataGrid.SelectionChanged += ManageDataGrid_SelectionChanged;
		((FrameworkElement)this).Loaded += BlockImportExportWizard_Loaded;
	}

	private void EnableButtons()
	{
		if (_loaded)
		{
			((Control)ImportButton).IsEnabled = true;
			((Control)ExportButton).IsEnabled = true;
			((Control)RemoveButton).IsEnabled = true;
		}
	}

	private void DisableButtons()
	{
		if (_loaded)
		{
			((Control)ImportButton).IsEnabled = false;
			((Control)ExportButton).IsEnabled = false;
			((Control)RemoveButton).IsEnabled = false;
		}
	}

	private void ImportDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
		if (ImportDataGrid.SelectedIndex >= 0)
		{
			EnableButtons();
		}
		else
		{
			DisableButtons();
		}
	}

	private void ManageDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
		if (ManageDataGrid.SelectedIndex >= 0)
		{
			EnableButtons();
		}
		else
		{
			DisableButtons();
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = GeneralDialogs.BlockImportTitle;
	}

	private void BlockImportExportWizard_Loaded(object sender, RoutedEventArgs e)
	{
		_loaded = true;
		DisableButtons();
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			RefreshTabControl();
		}
	}

	public void OnImportsSatisfied()
	{
		_currentPath = Client.ComputeInitialDirectoryOrGuaranteedFallback(null);
		RefreshTabControl();
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

	private void Browse_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.ExportedBlock;
		ofd.InitialDirectory = _currentPath;
		ofd.ShowDialog((bool result) =>
		{
			try
			{
				if (!result)
				{
					return;
				}
				_currentPath = Path.GetDirectoryName(ofd.File.FullName);
				UpdateImportDataGrid();
				foreach (object item in ImportDataGrid.ItemsSource)
				{
					if (((BlockImportViewModel)item).Path == ofd.File.FullName)
					{
						ImportDataGrid.SelectedItem = item;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading DataLog File Folder" + ex);
			}
		});
	}

	private void Import_Click(object sender, RoutedEventArgs e)
	{
		if (ImportDataGrid.SelectedItem is BlockImportViewModel)
		{
			ImportBlock(overwrite: false);
		}
	}

	private void ImportBlock(bool overwrite)
	{
		try
		{
			if (ImportDataGrid.SelectedItem is BlockImportViewModel blockImportViewModel)
			{
				_importStatusTextBlock.Text = string.Format(GeneralDialogs.BlockImportStateImporting, blockImportViewModel.Name);
				FileStream file = File.OpenRead(blockImportViewModel.Path);
				using ZipFile zipFile = new ZipFile(file);
				if (!overwrite)
				{
					foreach (ZipEntry item in zipFile)
					{
						if (!item.IsFile)
						{
							continue;
						}
						string name = item.Name;
						string[] array = name.Split(new char[1] { '/' });
						if (array.Length != 2 || !(array[1].ToUpperInvariant() == "BLOCKS.XML"))
						{
							continue;
						}
						Stream inputStream = zipFile.GetInputStream(item);
						using MemoryStream memoryStream = new MemoryStream();
						byte[] buffer = new byte[4096];
						StreamUtils.Copy(inputStream, memoryStream, buffer);
						memoryStream.Position = 0L;
						XDocument xDocument = XDocument.Load(memoryStream);
						XElement xElement = xDocument.Element("EditorDefinitions").Elements("PolyGroups").Single();
						string value = xElement.Attribute("ModuleName").Value;
						string text = ((xElement.Attribute("ModuleVersion") == null) ? "?" : xElement.Attribute("ModuleVersion").Value);
						CheckBlockNameAndVersion(value, text, out var collisionFolder, out var oldVersion);
						if (collisionFolder == null)
						{
							continue;
						}
						ShowWarning(string.Format(MessagesWarningsErrors.BlockImportWarnOverwrite1, value, oldVersion, text), GeneralEditor.OkButton, GeneralEditor.CancelButton, () =>
						{
							bool flag = false;
							try
							{
								Directory.Delete(collisionFolder, recursive: true);
							}
							catch (Exception exception2)
							{
								flag = true;
								_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateImportCompletedWithErrors;
								X3Log.DebugLog.ReportError(exception2, MessagesWarningsErrors.BlockImportFailedError);
							}
							if (!flag)
							{
								ImportBlock(overwrite: true);
							}
						}, () =>
						{
						});
						return;
					}
				}
				foreach (ZipEntry item2 in zipFile)
				{
					if (item2.IsFile)
					{
						string name2 = item2.Name;
						Stream inputStream2 = zipFile.GetInputStream(item2);
						string path = Path.Combine(Client.AbsolutizePath(Pseudopaths.BlocksDirectory), name2);
						string directoryName = Path.GetDirectoryName(path);
						if (directoryName.Length > 0)
						{
							Directory.CreateDirectory(directoryName);
						}
						byte[] buffer2 = new byte[4096];
						using FileStream destination = File.Create(path);
						StreamUtils.Copy(inputStream2, destination, buffer2);
					}
				}
			}
			_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateImportSuccessful;
			MessageDialog.ShowMessage(GeneralDialogs.ChangeEffectiveOnEditorRestart);
		}
		catch (Exception exception)
		{
			_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateImportCompletedWithErrors;
			X3Log.DebugLog.ReportError(exception, MessagesWarningsErrors.BlockImportFailedError);
		}
	}

	private void CheckBlockNameAndVersion(string newModuleName, string newModuleVersion, out string collisionFolder, out string oldVersion)
	{
		collisionFolder = null;
		oldVersion = null;
		string path = Client.AbsolutizePath(Pseudopaths.BlocksDirectory);
		List<string> list = Directory.EnumerateDirectories(path).ToList();
		list.DeleteWhere((string t) => Path.GetFileName(t) == "LEGO");
		list.Select((string t) => Path.Combine(t, "blocks.xml"));
		foreach (string item in list)
		{
			try
			{
				string path2 = Path.Combine(item, "blocks.xml");
				if (!File.Exists(path2))
				{
					continue;
				}
				using Stream stream = Client.OpenRead(path2);
				XDocument xDocument = XDocument.Load(stream);
				XElement xElement = xDocument.Element("EditorDefinitions").Elements("PolyGroups").Single();
				string value = xElement.Attribute("ModuleName").Value;
				string text = ((xElement.Attribute("ModuleVersion") == null) ? "?" : xElement.Attribute("ModuleVersion").Value);
				if (newModuleName == value)
				{
					collisionFolder = item;
					oldVersion = text;
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void Export_Click(object sender, RoutedEventArgs e)
	{
		BlockManageViewModel vm = ManageDataGrid.SelectedItem as BlockManageViewModel;
		if (vm == null)
		{
			return;
		}
		_manageStatusTextBlock.Text = string.Format(GeneralDialogs.BlockImportStateExporting, vm.Name);
		X3SaveFileDialog sfd = new X3SaveFileDialog(Client);
		sfd.Filter = FileFilters.ExportedBlock;
		sfd.ShowDialog((bool result) =>
		{
			try
			{
				if (result)
				{
					Stream fileStream = sfd.OpenFile();
					WriteZipForExport(fileStream, vm.Directory);
					_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateExportSuccessful;
				}
				else
				{
					_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
				}
			}
			catch (Exception)
			{
				_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateExportCompletedWithErrors;
			}
		});
	}

	private void WriteZipForExport(Stream fileStream, string directoryPath)
	{
		try
		{
			string text = directoryPath.Split(new char[1] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries).Last();
			int startIndex = directoryPath.Length - text.Length;
			using (ZipOutputStream zipOutputStream = new ZipOutputStream(fileStream))
			{
				foreach (string item in Directory.EnumerateFiles(directoryPath, "*", SearchOption.AllDirectories))
				{
					FileInfo fileInfo = new FileInfo(item);
					string name = item.Substring(startIndex);
					name = ZipEntry.CleanName(name);
					ZipEntry zipEntry = new ZipEntry(name);
					zipEntry.DateTime = fileInfo.LastWriteTime;
					zipEntry.Size = fileInfo.Length;
					zipOutputStream.PutNextEntry(zipEntry);
					byte[] buffer = new byte[4096];
					using (FileStream source = File.OpenRead(item))
					{
						StreamUtils.Copy(source, zipOutputStream, buffer);
					}
					zipOutputStream.CloseEntry();
				}
				zipOutputStream.IsStreamOwner = true;
				zipOutputStream.Close();
			}
			_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateExportSuccessful;
		}
		catch (Exception exception)
		{
			_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateExportCompletedWithErrors;
			X3Log.DebugLog.ReportError(exception, "Failed to expore block.");
		}
	}

	private void Remove_Click(object sender, RoutedEventArgs e)
	{
		BlockManageViewModel vm = ManageDataGrid.SelectedItem as BlockManageViewModel;
		if (vm == null)
		{
			return;
		}
		ShowWarning(string.Format(MessagesWarningsErrors.BlockImportWarnDelete, vm.Name), GeneralEditor.OkButton, GeneralEditor.CancelButton, () =>
		{
			try
			{
				Directory.Delete(vm.Directory, recursive: true);
				UpdateManageDataGrid();
				_manageStatusTextBlock.Text = MessagesWarningsErrors.BlockImportRemoveSuccessful;
				MessageDialog.ShowMessage(GeneralDialogs.ChangeEffectiveOnEditorRestart);
			}
			catch (Exception exception)
			{
				X3Log.DebugLog.ReportError(exception, "Remove block failed.");
				UpdateManageDataGrid();
				_manageStatusTextBlock.Text = MessagesWarningsErrors.BlockImportRemoveCompletedWithErrors;
			}
		}, () =>
		{
		});
	}

	private void _tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		RefreshTabControl();
		DisableButtons();
	}

	private void RefreshTabControl()
	{
		if (_tabControl != null)
		{
			_importStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
			_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateIdle;
			string text = (string)((FrameworkElement)(TabItem)_tabControl.SelectedItem).Tag;
			((UIElement)_importGrid).Visibility = (Visibility)1;
			((UIElement)_exportGrid).Visibility = (Visibility)1;
			if (text == "Import")
			{
				((UIElement)_importGrid).Visibility = (Visibility)0;
				UpdateImportDataGrid();
			}
			else
			{
				((UIElement)_exportGrid).Visibility = (Visibility)0;
				UpdateManageDataGrid();
				_manageStatusTextBlock.Text = GeneralDialogs.BlockImportStateSearchComplete;
			}
		}
	}

	private void UpdateImportDataGrid()
	{
		IEnumerable<string> enumerable;
		try
		{
			enumerable = Directory.EnumerateFiles(_currentPath, "*.ev3b");
		}
		catch (Exception)
		{
			_currentPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			enumerable = Directory.EnumerateFiles(_currentPath, "*.ev3b");
		}
		List<BlockImportViewModel> list = new List<BlockImportViewModel>();
		foreach (string item in enumerable)
		{
			try
			{
				BlockImportViewModel blockImportViewModel = CreateImportViewModel(item);
				if (blockImportViewModel != null)
				{
					list.Add(blockImportViewModel);
				}
			}
			catch (Exception)
			{
			}
		}
		_filePathTextBlock.Text = _currentPath;
		ImportDataGrid.ItemsSource = list;
	}

	private BlockImportViewModel CreateImportViewModel(string filePath)
	{
		using (MemoryStream memoryStream = new MemoryStream())
		{
			FileStream file = File.OpenRead(filePath);
			using (ZipFile zipFile = new ZipFile(file))
			{
				foreach (ZipEntry item in zipFile)
				{
					if (item.IsFile)
					{
						string name = item.Name;
						string[] array = name.Split(new char[1] { '/' });
						if (array.Length == 2 && array[1].ToUpperInvariant() == "BLOCKS.XML")
						{
							Stream inputStream = zipFile.GetInputStream(item);
							byte[] buffer = new byte[4096];
							StreamUtils.Copy(inputStream, memoryStream, buffer);
							break;
						}
					}
				}
			}
			if (memoryStream.Length != 0)
			{
				memoryStream.Position = 0L;
				XDocument xDocument = XDocument.Load(memoryStream);
				XElement xElement = xDocument.Element("EditorDefinitions").Elements("PolyGroups").Single();
				string fileName = Path.GetFileName(filePath);
				string version = ((xElement.Attribute("ModuleVersion") == null) ? "?" : xElement.Attribute("ModuleVersion").Value);
				return new BlockImportViewModel(fileName, version, filePath);
			}
		}
		return null;
	}

	private void UpdateManageDataGrid()
	{
		List<BlockManageViewModel> list = new List<BlockManageViewModel>();
		string path = Client.AbsolutizePath(Pseudopaths.BlocksDirectory);
		List<string> list2 = Directory.EnumerateDirectories(path).ToList();
		list2.DeleteWhere((string t) => Path.GetFileName(t) == "LEGO");
		if (!ConfigTokens.DeveloperMode)
		{
			list2.DeleteWhere((string t) => Path.GetFileName(t).Equals("ThirdPartySample", StringComparison.Ordinal));
		}
		list2.Select((string t) => Path.Combine(t, "blocks.xml"));
		foreach (string item in list2)
		{
			try
			{
				string path2 = Path.Combine(item, "blocks.xml");
				if (File.Exists(path2))
				{
					using Stream stream = Client.OpenRead(path2);
					XDocument xDocument = XDocument.Load(stream);
					XElement xElement = xDocument.Element("EditorDefinitions").Elements("PolyGroups").Single();
					string value = xElement.Attribute("ModuleName").Value;
					string version = ((xElement.Attribute("ModuleVersion") == null) ? "?" : xElement.Attribute("ModuleVersion").Value);
					list.Add(new BlockManageViewModel(value, version, item));
				}
			}
			catch (Exception)
			{
			}
		}
		ManageDataGrid.ItemsSource = list;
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
		((UIElement)_statusGrid).Visibility = (Visibility)0;
		_statusTextBlock.Text = error;
		((ContentControl)_status1Button).Content = button1Text;
		((UIElement)_status2Button).Visibility = (Visibility)1;
		if (!string.IsNullOrEmpty(button1Text))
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

}
