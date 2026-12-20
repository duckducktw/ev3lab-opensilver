using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls;

namespace NationalInstruments.SourceModel.Storage;

[TemplatePart(Name = "Part_FileNameBox", Type = typeof(TextBox))]
[TemplatePart(Name = "Part_NewFolderButton", Type = typeof(PopupButton))]
[TemplatePart(Name = "Part_NavigateUpButton", Type = typeof(PopupButton))]
[TemplatePart(Name = "Part_FilterCombo", Type = typeof(ComboBox))]
[TemplatePart(Name = "Part_FileList", Type = typeof(ListBox))]
public class MyDocumentsFileControl : Control
{
	private string _filter;

	private TextBox _fileNameBox;

	private PopupButton _newFolderButton;

	private PopupButton _navigateUpButton;

	private ComboBox _filterCombo;

	private List<string> _filterPatters;

	private int _filterPatternIndex;

	private ListBox _fileListBox;

	public string Filter
	{
		get
		{
			return _filter;
		}
		set
		{
			_filter = value;
			UpdateFilter();
		}
	}

	public string InitialDirectory { get; set; }

	public string FullFileName
	{
		get
		{
			FolderInfo folderInfo = (FolderInfo)((FrameworkElement)this).DataContext;
			string text = _fileNameBox.Text;
			string empty = string.Empty;
			if (Path.IsPathRooted(text))
			{
				return text;
			}
			return Path.Combine(folderInfo.FolderPath, text);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<EventArgs> FileDoubleClick;

	public MyDocumentsFileControl()
	{
		base.DefaultStyleKey = typeof(MyDocumentsFileControl);
		_filterPatters = new List<string> { "*.*" };
		_filterPatternIndex = 0;
	}

	public bool ValidateName(bool saveDialog)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		string text = _fileNameBox.Text;
		if (string.IsNullOrEmpty(text))
		{
			NIMessageBox.Show("You must specify a filename");
			((Control)_fileNameBox).Focus();
			return false;
		}
		if (text.LastIndexOfAny(Path.GetInvalidPathChars()) != -1)
		{
			MessageBox.Show("Filename contains invalid characters");
			((Control)_fileNameBox).Focus();
			return false;
		}
		string fullFileName = FullFileName;
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		if (!fullFileName.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
		{
			NIMessageBox.Show("Selected path must be in My Documents");
			((Control)_fileNameBox).Focus();
			return false;
		}
		if (saveDialog)
		{
			if (File.Exists(fullFileName) && (int)NIMessageBox.Show("The file exists do you want to replace it?", "Save As", (MessageBoxButton)1) == 2)
			{
				return false;
			}
		}
		else if (!File.Exists(fullFileName))
		{
			NIMessageBox.Show("The file does not exist");
			((Control)_fileNameBox).Focus();
			return false;
		}
		return true;
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_fileNameBox = (TextBox)base.GetTemplateChild("Part_FileNameBox");
		_newFolderButton = (PopupButton)(object)base.GetTemplateChild("Part_NewFolderButton");
		_navigateUpButton = (PopupButton)(object)base.GetTemplateChild("Part_NavigateUpButton");
		_filterCombo = (ComboBox)base.GetTemplateChild("Part_FilterCombo");
		_fileListBox = (ListBox)base.GetTemplateChild("Part_FileList");
		((ButtonBase)_navigateUpButton).Click += HandleNavigateUp;
		((ButtonBase)_newFolderButton).Click += HandleNewFolder;
		((Selector)_fileListBox).SelectionChanged += HandleFileListBoxSelectionChanged;
		((UIElement)_fileListBox).KeyDown += HandleFileListBoxKeyDown;
		((Selector)_filterCombo).SelectionChanged += HandleFilterComboSelectionChanged;
		UpdateFilter();
		if (!string.IsNullOrEmpty(InitialDirectory))
		{
			SetCurrentFolder(InitialDirectory, takeFocus: false);
		}
		else
		{
			SetCurrentFolder(FileStorageManager.DefaultInitialDirectory, takeFocus: false);
		}
		((Control)_fileNameBox).Focus();
	}

	private void HandleFilterComboSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		_filterPatternIndex = ((Selector)_filterCombo).SelectedIndex;
		FolderInfo folderInfo = (FolderInfo)((FrameworkElement)this).DataContext;
		if (folderInfo != null)
		{
			SetCurrentFolder(folderInfo.FolderPath);
		}
	}

	private void HandleFileListBoxKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3 || (int)e.Key == 9)
		{
			if (((Selector)_fileListBox).SelectedItem is FolderItemInfo { IsFile: false } folderItemInfo)
			{
				NavigateToFolder(folderItemInfo.Name);
			}
			e.Handled = true;
		}
		else if ((int)e.Key == 1)
		{
			NavigateUp();
			e.Handled = true;
		}
	}

	private void HandleFileListBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)_fileListBox).SelectedItem != null)
		{
			FolderItemInfo folderItemInfo = (FolderItemInfo)((Selector)_fileListBox).SelectedItem;
			if (folderItemInfo.IsFile)
			{
				SelectFile(folderItemInfo.Name);
			}
		}
	}

	private void UpdateFilter()
	{
		if (string.IsNullOrEmpty(_filter) || _filterCombo == null)
		{
			return;
		}
		string[] array = _filter.Split(new char[1] { '|' });
		IEnumerable<string> enumerable = array.Step(0, array.Length - 1, 2);
		_filterPatters = new List<string>(array.Step(1, array.Length - 1, 2));
		foreach (string item in enumerable)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_filterCombo).Items).Add((object)item);
		}
		if (enumerable.Count() > 0)
		{
			((Selector)_filterCombo).SelectedIndex = 0;
		}
		_filterPatternIndex = 0;
		FolderInfo folderInfo = (FolderInfo)((FrameworkElement)this).DataContext;
		if (folderInfo != null)
		{
			SetCurrentFolder(folderInfo.FolderPath);
		}
	}

	internal void SelectFile(string file)
	{
		_fileNameBox.Text = file;
	}

	internal void FileDoubleClicked(string file)
	{
		SelectFile(file);
		if (FileDoubleClick != null)
		{
			FileDoubleClick(this, new EventArgs());
		}
	}

	internal void NavigateToFolder(string p)
	{
		FolderInfo folderInfo = (FolderInfo)((FrameworkElement)this).DataContext;
		SetCurrentFolder(Path.Combine(folderInfo.FolderPath, p));
	}

	private void HandleNewFolder(object sender, RoutedEventArgs e)
	{
		FolderInfo current = (FolderInfo)((FrameworkElement)this).DataContext;
		NewFolderDialog dialog = new NewFolderDialog(current.FolderPath);
		dialog.ShowModal((DependencyObject)(object)this, (BaseWindow w, object _) =>
		{
			if (!dialog.Canceled)
			{
				SetCurrentFolder(current.FolderPath);
			}
		}, null);
	}

	private void HandleNavigateUp(object sender, RoutedEventArgs e)
	{
		NavigateUp();
	}

	private void NavigateUp()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		FolderInfo folderInfo = (FolderInfo)((FrameworkElement)this).DataContext;
		if (folderInfo.FolderPath != folderPath)
		{
			string fileName = Path.GetFileName(folderInfo.FolderPath);
			string text = folderInfo.FolderPath.Substring(0, folderInfo.FolderPath.Length - fileName.Length);
			text = text.TrimEnd(Path.GetInvalidPathChars());
			text = text.TrimEnd(new char[1] { Path.DirectorySeparatorChar });
			text = text.TrimEnd(new char[1] { Path.AltDirectorySeparatorChar });
			SetCurrentFolder(text);
		}
	}

	private void SetCurrentFolder(string path)
	{
		SetCurrentFolder(path, takeFocus: true);
	}

	private void SetCurrentFolder(string path, bool takeFocus)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		if (!Directory.Exists(path))
		{
			NIMessageBox.Show("The folder no longer exists.", "Error", (MessageBoxButton)0);
			while (!Directory.Exists(path))
			{
				path = Path.GetDirectoryName(path);
			}
		}
		((Control)_navigateUpButton).IsEnabled = path != folderPath;
		((FrameworkElement)this).DataContext = new FolderInfo(path, _filterPatters[_filterPatternIndex]);
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_fileListBox).Items).Count > 0)
		{
			((Selector)_fileListBox).SelectedIndex = 0;
		}
		if (takeFocus)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)_fileListBox).Focus();
			}));
		}
	}

	internal void SaveSettings()
	{
		if (((FrameworkElement)this).DataContext is FolderInfo folderInfo)
		{
			FileStorageManager.LastDefaultInitialDirectory = folderInfo.FolderPath;
		}
	}
}
