using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Storage;

public partial class SaveDataDialog : BaseWindow, INotifyPropertyChanged
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Project _project;

	private IStorageManager _storageManager;

	private bool _canSubmit;

	private bool _hasInvalidName;

	private bool _hasTooLongName;





	public Action<bool, string> PromptComplete { get; set; }

	public SaveComplete SaveComplete { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<FileTypePattern> FileTypes { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	public bool CanSubmit
	{
		get
		{
			return _canSubmit;
		}
		set
		{
			_canSubmit = value;
			NotifyPropertyChanged("CanSubmit");
		}
	}

	public bool HasInvalidName
	{
		get
		{
			return _hasInvalidName;
		}
		set
		{
			_hasInvalidName = value;
			NotifyPropertyChanged("HasInvalidName");
		}
	}

	public bool HasTooLongName
	{
		get
		{
			return _hasTooLongName;
		}
		set
		{
			_hasTooLongName = value;
			NotifyPropertyChanged("HasTooLongName");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public string FullFilename
	{
		get
		{
			string text = _Name.Text;
			if (((Selector)_FileType).SelectedItem is FileTypePattern fileTypePattern && fileTypePattern.Extension != "*")
			{
				string text2 = "." + fileTypePattern.Extension;
				if (!text.EndsWith(text2, StringComparison.CurrentCultureIgnoreCase))
				{
					text += text2;
				}
			}
			return text;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public SaveDataDialog(string name, string pattern, IStorageManager storageManager, Project project)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		InitializeComponent();
		_project = project;
		_storageManager = storageManager;
		((UIElement)this).KeyUp += SaveDataDialog_KeyUp;
		_Name.TextChanged += _Name_TextChanged;
		_Name.Text = name;
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		FileTypes = FileTypePattern.CreateList(pattern, showAllFilesOption: true);
		((ItemsControl)_FileType).ItemsSource = FileTypes;
		((Selector)_FileType).SelectionChanged += _FileType_SelectionChanged;
		if (FileTypes.Count > 0)
		{
			((Selector)_FileType).SelectedIndex = 0;
		}
		((Control)_Name).Focus();
		_Name.SelectAll();
		ValidateName();
	}

	private void _FileType_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ValidateName();
	}

	private void ValidateName()
	{
		string fullFilename = FullFilename;
		StoragePathValidationResult storagePathValidationResult = _storageManager.ValidateStoragePath(fullFilename);
		HasInvalidName = storagePathValidationResult == StoragePathValidationResult.InvalidPath;
		HasTooLongName = storagePathValidationResult == StoragePathValidationResult.PathTooLong;
		CanSubmit = !HasInvalidName && !HasTooLongName;
	}

	private void _Name_TextChanged(object sender, TextChangedEventArgs e)
	{
		ValidateName();
	}

	private void SaveDataDialog_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			e.Handled = true;
			OnOK(this, (RoutedEventArgs)(object)e);
		}
	}

	private void OnOK(object sender, RoutedEventArgs e)
	{
		if (CanSubmit)
		{
			DialogOK = true;
			Close();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
