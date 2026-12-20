using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Shell.Resources;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.Shell;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public partial class MultipleSaveAsDialog : BaseWindow, INotifyPropertyChanged
{
	public static readonly DependencyProperty UnsavedItemsProperty = DependencyProperty.Register("UnsavedItems", typeof(ObservableCollection<SaveDocumentItem>), typeof(MultipleSaveAsDialog), new PropertyMetadata((PropertyChangedCallback)null));

	private Project _project;

	private IStorageManager _tempStorageManager;

	private bool _hasInvalidName;

	private bool _hasTooLongName;

	private bool _hasDuplicateName;

	private bool _invalidSaveLocation;

	private bool _saveInProgress;

	private List<Lazy<IStorageType, IStorageTypeInfo>> _filteredStorageTypes;










	[Import]
	public ICompositionHost Host { get; set; }

	[Import(AllowDefault = true)]
	public IApplicationFeatureSet AppPersonality { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IStorageType, IStorageTypeInfo>> StorageTypes { get; set; }

	private DocumentManager DocumentManager => (DocumentManager)Host.GetExportedValue<IDocumentManager>();

	private string ProjectStorageDirectory
	{
		get
		{
			string text = null;
			if (IsProjectNamed)
			{
				text = _project.StoragePath;
			}
			else if (!string.IsNullOrEmpty(GetTextBoxText(_projectStorageName)))
			{
				text = GetTextBoxText(_projectStorageName);
			}
			if (StorageManager.ValidateStoragePath(text) == StoragePathValidationResult.NoError)
			{
				text = StorageManager.GetDirectory(text);
			}
			return text;
		}
	}

	private Brush StandardTextboxBrush { get; set; }

	private Brush StandardErrorTextboxBrush { get; set; }

	private IEnumerable<TextBox> UnsavedItemsTextBoxes { get; set; }

	private IEnumerable<IReferencedFileProjectItem> SavedProjectItems { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<Lazy<IStorageType, IStorageTypeInfo>> FilteredStorageTypes
	{
		get
		{
			return _filteredStorageTypes;
		}
		set
		{
			_filteredStorageTypes = value;
		}
	}

	public string ProjectStoragePath => _project.StoragePath;

	public IStorageManager StorageManager
	{
		get
		{
			if (!string.IsNullOrEmpty(_project.StoragePath))
			{
				return _project.StorageManager;
			}
			return _tempStorageManager;
		}
		set
		{
			if (string.IsNullOrEmpty(_project.StoragePath))
			{
				_tempStorageManager = value;
				return;
			}
			throw new InvalidOperationException(NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Error_CannotChangeStorageTypes);
		}
	}

	public string ProjectStorageLocationName
	{
		get
		{
			string result = string.Empty;
			IStorageType storageType = StorageManager.StorageType;
			if (StorageManager is ZipStorageManager)
			{
				storageType = ((ZipStorageManager)StorageManager).BackingStorageManager.StorageType;
			}
			Lazy<IStorageType, IStorageTypeInfo> lazy = StorageTypes.Where((Lazy<IStorageType, IStorageTypeInfo> pair) => pair.Value == storageType).FirstOrDefault();
			if (lazy != null)
			{
				result = lazy.Metadata.Name;
			}
			return result;
		}
	}

	public string ProjectSaveFormatName
	{
		get
		{
			string result = string.Empty;
			ProjectSaveFormatOption projectSaveFormatOption = ((!(StorageManager is ZipStorageManager)) ? ProjectSaveFormatOption.SaveFormats.Where((ProjectSaveFormatOption o) => o.SaveFormat == ProjectSaveFormat.LooseFiles).FirstOrDefault() : ProjectSaveFormatOption.SaveFormats.Where((ProjectSaveFormatOption o) => o.SaveFormat == ProjectSaveFormat.SingleFileZip).FirstOrDefault());
			if (projectSaveFormatOption != null)
			{
				result = projectSaveFormatOption.Description;
			}
			return result;
		}
	}

	public bool ZipBackingStorageSupportsFileBrowsing
	{
		get
		{
			if (StorageManager is ZipStorageManager { BackingStorageManager: not null } zipStorageManager)
			{
				return zipStorageManager.BackingStorageManager.SupportsFileBrowsing;
			}
			return false;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public string ZipBackingStorageFilename
	{
		get
		{
			if (StorageManager is ZipStorageManager zipStorageManager)
			{
				return zipStorageManager.BackingStorageFilename;
			}
			return string.Empty;
		}
	}

	public bool SingleFileZip => StorageManager is ZipStorageManager;

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public bool SingleFileZipNonForcedFilename
	{
		get
		{
			if (StorageManager is ZipStorageManager zipStorageManager)
			{
				if (zipStorageManager.BackingStorageManager != null)
				{
					return string.IsNullOrEmpty(zipStorageManager.BackingStorageManager.SingleFileZipFilename);
				}
				return true;
			}
			return false;
		}
	}

	public bool SingleFileZipWithOptions
	{
		get
		{
			if (SingleFileZip && _projectStorageType != null)
			{
				return ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_projectStorageType).Items).Count > 1;
			}
			return false;
		}
	}

	public bool HasSaveOptions
	{
		get
		{
			if (_projectStorageType != null)
			{
				return ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_projectStorageType).Items).Count > 1;
			}
			return false;
		}
	}

	public bool SupportsFileBrowsing
	{
		get
		{
			if (StorageManager == null)
			{
				return false;
			}
			return StorageManager.SupportsFileBrowsing;
		}
	}

	public bool IsProjectNamed => !string.IsNullOrEmpty(_project.StoragePath);

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "UnNamed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "UnNamed", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Un", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Un", Justification = "TODO")]
	public bool IsProjectUnNamed => string.IsNullOrEmpty(_project.StoragePath);

	public bool ShowNamedProjectPanel
	{
		get
		{
			if (DocumentManager.EnableProjectSupport)
			{
				return IsProjectNamed;
			}
			return false;
		}
	}

	public bool ShowUnnamedProjectPanel
	{
		get
		{
			if (DocumentManager.EnableProjectSupport)
			{
				return IsProjectUnNamed;
			}
			return false;
		}
	}

	public string ErrorMessage
	{
		get
		{
			if (HasInvalidSaveLocation)
			{
				return NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Error_MustSaveInMyDocuments;
			}
			if (HasTooLongName)
			{
				return NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Error_NameTooLong;
			}
			if (HasInvalidName)
			{
				return NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Error_InvalidName;
			}
			if (HasDuplicateName)
			{
				return NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Error_DuplicateName;
			}
			return string.Empty;
		}
	}

	public bool SaveInProgress
	{
		get
		{
			return _saveInProgress;
		}
		private set
		{
			_saveInProgress = value;
			NotifyPropertyChanged("SaveInProgress");
			NotifyPropertyChanged("CanSubmit");
		}
	}

	public bool CanSubmit
	{
		get
		{
			if (!HasError || !DocumentManager.EnableProjectSupport)
			{
				return !SaveInProgress;
			}
			return false;
		}
	}

	public bool HasError
	{
		get
		{
			if (!HasDuplicateName && !HasInvalidName && !HasTooLongName)
			{
				return HasInvalidSaveLocation;
			}
			return true;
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
			NotifyPropertyChanged("HasError");
			NotifyPropertyChanged("CanSubmit");
			NotifyPropertyChanged("ErrorMessage");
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
			NotifyPropertyChanged("HasError");
			NotifyPropertyChanged("CanSubmit");
			NotifyPropertyChanged("ErrorMessage");
		}
	}

	public bool HasDuplicateName
	{
		get
		{
			return _hasDuplicateName;
		}
		set
		{
			_hasDuplicateName = value;
			NotifyPropertyChanged("HasDuplicateName");
			NotifyPropertyChanged("HasError");
			NotifyPropertyChanged("CanSubmit");
			NotifyPropertyChanged("ErrorMessage");
		}
	}

	public bool HasInvalidSaveLocation
	{
		get
		{
			return _invalidSaveLocation;
		}
		set
		{
			_invalidSaveLocation = value;
			NotifyPropertyChanged("HasInvalidSaveLocation");
			NotifyPropertyChanged("HasError");
			NotifyPropertyChanged("CanSubmit");
			NotifyPropertyChanged("ErrorMessage");
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<SaveDocumentItem> UnsavedItems
	{
		get
		{
			return ((DependencyObject)this).GetValue(UnsavedItemsProperty) as ObservableCollection<SaveDocumentItem>;
		}
		set
		{
			((DependencyObject)this).SetValue(UnsavedItemsProperty, (object)value);
		}
	}

	public bool Canceled { get; set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public MultipleSaveAsDialog()
	{
		InitializeComponent();
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		InitializeUnsavedItemsTextBoxes();
		IEnumerable<TextBox> unsavedItemsTextBoxes = UnsavedItemsTextBoxes;
		if (unsavedItemsTextBoxes != null)
		{
			ValidateNames();
			if (IsProjectNamed)
			{
				((Control)unsavedItemsTextBoxes.First()).Focus();
				unsavedItemsTextBoxes.First().SelectAll();
			}
			((FrameworkElement)this).LayoutUpdated -= HandleLayoutUpdated;
		}
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			DoSave();
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	public void Initialize(Project project, IEnumerable<IReferencedFileProjectItem> items)
	{
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected Obj, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected Obj, but got Unknown
		_project = project;
		HasInvalidSaveLocation = false;
		if (FilteredStorageTypes == null)
		{
			FilteredStorageTypes = new List<Lazy<IStorageType, IStorageTypeInfo>>();
			foreach (Lazy<IStorageType, IStorageTypeInfo> storageType in StorageTypes)
			{
				bool flag = true;
				if (AppPersonality != null)
				{
					flag = AppPersonality.AllowStorageManager(storageType.Metadata);
				}
				if (flag)
				{
					FilteredStorageTypes.Add(storageType);
				}
			}
		}
		FilteredStorageTypes.Sort((Lazy<IStorageType, IStorageTypeInfo> x, Lazy<IStorageType, IStorageTypeInfo> y) => x.Metadata.Weight.CompareTo(y.Metadata.Weight));
		((ItemsControl)_projectStorageLocation).ItemsSource = FilteredStorageTypes;
		if (FilteredStorageTypes.Count > 0 && IsProjectUnNamed)
		{
			((Selector)_projectStorageLocation).SelectedIndex = 0;
		}
		SavedProjectItems = from item in _project.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>()
			where !string.IsNullOrEmpty(item.StoragePath)
			select item;
		UnsavedItems = SaveDocumentItem.InitializeItems(items, DocumentManager);
		_projectStorageName.Text = Project.UntitledProjectName;
		UpdateProjectStoragePathWithFileExtension();
		((Control)this).TabNavigation = (KeyboardNavigationMode)1;
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		Canceled = true;
		UnsavedItemsTextBoxes = null;
		foreach (SaveDocumentItem unsavedItem in UnsavedItems)
		{
			UpdateStoragePathWithFileExtension(unsavedItem);
			unsavedItem.PropertyChanged += OnUnsavedItemPropertyChanged;
		}
		if (IsProjectUnNamed)
		{
			UpdateProjectStoragePathWithFileExtension();
			((UIElement)_projectStorageName).GotFocus += OnTextBoxGotFocus;
			((UIElement)_projectStorageName).LostFocus += OnProjectStorageNameLostFocus;
			((UIElement)_projectStorageZipName).LostFocus += OnProjectStorageZipNameLostFocus;
		}
		if (IsProjectUnNamed)
		{
			((Control)_projectStorageName).Focus();
			_projectStorageName.SelectAll();
		}
		if (UnsavedItems != null && Enumerable.Count(UnsavedItems) > 0)
		{
			((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		}
		else
		{
			((UIElement)_documentsHeader).Visibility = (Visibility)1;
			((UIElement)_documentsViewer).Visibility = (Visibility)1;
			ValidateNames();
		}
		((UIElement)this).KeyDown += HandleKeyDown;
	}

	private void OnTextBoxGotFocus(object sender, RoutedEventArgs e)
	{
		object originalSource = e.OriginalSource;
		TextBox val = (TextBox)((originalSource is TextBox) ? originalSource : null);
		if (val != null)
		{
			val.SelectAll();
		}
	}

	private void InitializeUnsavedItemsTextBoxes()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		if (UnsavedItemsTextBoxes != null)
		{
			return;
		}
		TextBox val = UIHelpers.FindVisualChild<TextBox>(_listBox.ItemContainerGenerator.ContainerFromIndex(0));
		if (val == null)
		{
			val = _projectStorageName;
		}
		StandardTextboxBrush = ((Control)val).BorderBrush;
		StandardErrorTextboxBrush = (Brush)new SolidColorBrush(Colors.Red);
		List<TextBox> list = new List<TextBox>(UnsavedItems.Count);
		for (int i = 0; i < UnsavedItems.Count; i++)
		{
			TextBox val2 = UIHelpers.FindVisualChild<TextBox>(_listBox.ItemContainerGenerator.ContainerFromIndex(i));
			if (val2 != null)
			{
				list.Add(val2);
			}
		}
		if (list.Count > 0)
		{
			UnsavedItemsTextBoxes = list;
		}
	}

	private void OnProjectStorageNameLostFocus(object sender, RoutedEventArgs e)
	{
		UpdateProjectStoragePathWithFileExtension();
	}

	private void OnProjectStorageZipNameLostFocus(object sender, RoutedEventArgs e)
	{
		UpdateProjectStorageZipPathWithFileExtension();
	}

	private void ValidateNames()
	{
		HasInvalidName = false;
		HasTooLongName = false;
		HasDuplicateName = false;
		HasInvalidSaveLocation = false;
		if (!DocumentManager.EnableProjectSupport)
		{
			return;
		}
		InitializeUnsavedItemsTextBoxes();
		if (IsProjectUnNamed)
		{
			if (SingleFileZip)
			{
				string path = GetTextBoxText(_projectStorageZipName).AddPathExtensionIfNeeded(Project.GetSingleFileZipFileNamePattern(Host));
				ValidateTextBoxPath(((ZipStorageManager)StorageManager).BackingStorageManager, _projectStorageZipName, path);
			}
			string path2 = GetTextBoxText(_projectStorageName).AddPathExtensionIfNeeded(Project.GetFileNamePattern(Host));
			ValidateTextBoxPath(StorageManager, _projectStorageName, path2);
		}
		if (UnsavedItemsTextBoxes != null)
		{
			foreach (TextBox unsavedItemsTextBox in UnsavedItemsTextBoxes)
			{
				SaveDocumentItem saveDocumentItem = ((FrameworkElement)unsavedItemsTextBox).DataContext as SaveDocumentItem;
				string path3 = GetTextBoxText(unsavedItemsTextBox).AddPathExtensionIfNeeded(saveDocumentItem.FileFilter);
				ValidateTextBoxPath(StorageManager, unsavedItemsTextBox, path3);
			}
		}
		if (HasError || UnsavedItemsTextBoxes == null)
		{
			return;
		}
		bool flag = false;
		List<string> list = new List<string>(UnsavedItems.Count);
		foreach (TextBox unsavedItemsTextBox2 in UnsavedItemsTextBoxes)
		{
			SaveDocumentItem saveDocumentItem2 = ((FrameworkElement)unsavedItemsTextBox2).DataContext as SaveDocumentItem;
			string storagePath = GetTextBoxText(unsavedItemsTextBox2).AddPathExtensionIfNeeded(saveDocumentItem2.FileFilter);
			string fileName = StorageManager.GetFileName(storagePath);
			bool flag2 = list.Contains(fileName, StringComparer.OrdinalIgnoreCase);
			list.Add(fileName);
			if (!flag2)
			{
				foreach (IReferencedFileProjectItem savedProjectItem in SavedProjectItems)
				{
					string fileName2 = StorageManager.GetFileName(savedProjectItem.StoragePath);
					if (string.Compare(fileName2, fileName, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag2 = true;
						break;
					}
				}
			}
			SetClearTextBoxErrorBorder(unsavedItemsTextBox2, flag2);
			flag |= flag2;
		}
		HasDuplicateName = flag;
	}

	private void SetClearTextBoxErrorBorder(TextBox textBox, bool hasError)
	{
		Brush val = (hasError ? StandardErrorTextboxBrush : StandardTextboxBrush);
		if (((Control)textBox).BorderBrush != val)
		{
			((Control)textBox).BorderBrush = val;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string GetTextBoxText(TextBox textBox)
	{
		string text = textBox.Text;
		if (text == null)
		{
			text = string.Empty;
		}
		return text.Trim();
	}

	private void ValidateTextBoxPath(IStorageManager storageManager, TextBox box, string path)
	{
		StoragePathValidationResult storagePathValidationResult = storageManager.ValidateStoragePath(path);
		switch (storagePathValidationResult)
		{
		case StoragePathValidationResult.InvalidLocation:
			_ = HasInvalidSaveLocation;
			HasInvalidSaveLocation = true;
			break;
		case StoragePathValidationResult.InvalidPath:
			_ = HasInvalidName;
			HasInvalidName = true;
			break;
		case StoragePathValidationResult.PathTooLong:
			_ = HasTooLongName;
			HasTooLongName = true;
			break;
		}
		SetClearTextBoxErrorBorder(box, storagePathValidationResult != StoragePathValidationResult.NoError);
	}

	private void OnProjectZipNameChanged(object sender, TextChangedEventArgs e)
	{
		ValidateNames();
	}

	private void OnProjectNameChanged(object sender, TextChangedEventArgs e)
	{
		ValidateNames();
	}

	private void OnUnnamedItemsNameChanged(object sender, TextChangedEventArgs e)
	{
		ValidateNames();
	}

	private void OnProjectStorageTypeChanged(object sender, SelectionChangedEventArgs e)
	{
		((Control)_projectStorageName).Focus();
		if (((Selector)_projectStorageType).SelectedItem is ProjectSaveFormatOption projectSaveFormatOption)
		{
			if (projectSaveFormatOption.SaveFormat == ProjectSaveFormat.LooseFiles && StorageManager is ZipStorageManager)
			{
				StorageManager = ((ZipStorageManager)StorageManager).BackingStorageManager;
			}
			else if (projectSaveFormatOption.SaveFormat == ProjectSaveFormat.SingleFileZip)
			{
				StorageManager = InitZipStorageManager(StorageManager);
			}
		}
		NotifyPropertyChanged("SupportsFileBrowsing");
		NotifyPropertyChanged("SingleFileZip");
		NotifyPropertyChanged("SingleFileZipNonForcedFilename");
		NotifyPropertyChanged("SingleFileZipWithOptions");
		NotifyPropertyChanged("ZipBackingStorageSupportsFileBrowsing");
	}

	private ZipStorageManager InitZipStorageManager(IStorageManager backingStorageManager)
	{
		ZipStorageManager zipStorageManager = Host.CreateInstance<ZipStorageManager>();
		if (backingStorageManager != null)
		{
			zipStorageManager.BackingStorageManager = backingStorageManager;
			if (!string.IsNullOrEmpty(zipStorageManager.BackingStorageManager.SingleFileZipFilename))
			{
				_projectStorageZipName.Text = zipStorageManager.BackingStorageManager.SingleFileZipFilename;
				((Control)_projectStorageZipName).IsEnabled = false;
				return zipStorageManager;
			}
		}
		if (string.IsNullOrEmpty(_projectStorageZipName.Text))
		{
			_projectStorageZipName.Text = Project.UntitledProjectName;
			UpdateProjectStorageZipPathWithFileExtension();
		}
		((Control)_projectStorageZipName).IsEnabled = true;
		return zipStorageManager;
	}

	private void UpdateValidStorageTypes(IStorageManager storageManager)
	{
		ProjectSaveFormatOption selectedItem = ((Selector)_projectStorageType).SelectedItem as ProjectSaveFormatOption;
		ProjectSaveFormat formats = ProjectSaveFormat.Any;
		Lazy<IStorageType, IStorageTypeInfo> lazy = StorageTypes.Where((Lazy<IStorageType, IStorageTypeInfo> pair) => pair.Value == storageManager.StorageType).FirstOrDefault();
		if (lazy != null && AppPersonality != null)
		{
			formats = AppPersonality.GetProjectSaveFormats(lazy.Metadata);
		}
		IEnumerable<ProjectSaveFormatOption> itemsSource = ProjectSaveFormatOption.SaveFormats.Where((ProjectSaveFormatOption option) => (formats & option.SaveFormat) == option.SaveFormat);
		((ItemsControl)_projectStorageType).ItemsSource = itemsSource;
		NotifyPropertyChanged("HasSaveOptions");
		NotifyPropertyChanged("SingleFileZipWithOptions");
		((Selector)_projectStorageType).SelectedItem = selectedItem;
		if (((Selector)_projectStorageType).SelectedItem == null && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_projectStorageType).Items).Count > 0)
		{
			((Selector)_projectStorageType).SelectedItem = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_projectStorageType).Items)[0];
		}
	}

	private void OnProjectStorageLocationChanged(object sender, SelectionChangedEventArgs e)
	{
		((Control)_projectStorageName).Focus();
		if (((Selector)((sender is ComboBox) ? sender : null)).SelectedItem is Lazy<IStorageType, IStorageTypeInfo> lazy)
		{
			IStorageManager storageManager = lazy.Value.CreateStorageManager();
			UpdateValidStorageTypes(storageManager);
			if (SingleFileZip)
			{
				ZipStorageManager zipStorageManager = InitZipStorageManager(storageManager);
				storageManager.Initialize(_project);
				zipStorageManager.Initialize(_project);
				StorageManager = zipStorageManager;
			}
			else
			{
				StorageManager = storageManager;
				StorageManager.Initialize(_project);
			}
			NotifyPropertyChanged("SupportsFileBrowsing");
			NotifyPropertyChanged("SingleFileZip");
			NotifyPropertyChanged("SingleFileZipNonForcedFilename");
			NotifyPropertyChanged("SingleFileZipWithOptions");
			NotifyPropertyChanged("ZipBackingStorageSupportsFileBrowsing");
		}
	}

	private void OnSave(object sender, RoutedEventArgs e)
	{
		DoSave();
	}

	internal void DoSave()
	{
		InitializeUnsavedItemsTextBoxes();
		if (UnsavedItemsTextBoxes != null)
		{
			foreach (TextBox unsavedItemsTextBox in UnsavedItemsTextBoxes)
			{
				SaveDocumentItem saveDocumentItem = ((FrameworkElement)unsavedItemsTextBox).DataContext as SaveDocumentItem;
				if (saveDocumentItem.StoragePath != GetTextBoxText(unsavedItemsTextBox))
				{
					saveDocumentItem.StoragePath = GetTextBoxText(unsavedItemsTextBox);
				}
				UpdateStoragePathWithFileExtension(saveDocumentItem);
			}
		}
		if (IsProjectUnNamed)
		{
			UpdateProjectStoragePathWithFileExtension();
		}
		if (SingleFileZip)
		{
			UpdateProjectStorageZipPathWithFileExtension();
		}
		ValidateNames();
		if (!CanSubmit || !PromptToOverwriteExisting())
		{
			return;
		}
		SaveInProgress = true;
		if (IsProjectUnNamed)
		{
			IStorageManager storageManager = StorageManager;
			_project.UpdateStorageManager(storageManager, migrateProjectItems: true);
			_project.StoragePath = GetTextBoxText(_projectStorageName);
			if (SingleFileZip)
			{
				ZipStorageManager zipStorageManager = (ZipStorageManager)StorageManager;
				zipStorageManager.BackingStorageFilename = GetTextBoxText(_projectStorageZipName);
				zipStorageManager.SetZipStorage(null);
				zipStorageManager.BackingStorageManager.InitializeStorage(((DependencyObject)this).Dispatcher, FinishOnSave);
			}
			else
			{
				_project.StorageManager.InitializeStorage(((DependencyObject)this).Dispatcher, FinishOnSave);
			}
		}
		else
		{
			FinishOnSave(null);
		}
	}

	internal bool PromptToOverwriteExisting()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		bool result = true;
		if (StorageManager.SupportsFileBrowsing)
		{
			string text = string.Empty;
			bool flag = false;
			int num = 0;
			if (IsProjectUnNamed && StorageManager.FileExists(GetTextBoxText(_projectStorageName), ProjectStorageDirectory))
			{
				text = text + GetTextBoxText(_projectStorageName) + "\n";
				num++;
			}
			foreach (SaveDocumentItem unsavedItem in UnsavedItems)
			{
				if (!StorageManager.FileExists(unsavedItem.StoragePath, ProjectStorageDirectory))
				{
					continue;
				}
				if (num > 10)
				{
					if (!flag)
					{
						text += "...\n";
					}
				}
				else
				{
					text = text + unsavedItem.StoragePath + "\n";
				}
				num++;
			}
			if (!string.IsNullOrEmpty(text))
			{
				string messageBoxText = string.Format(Thread.CurrentThread.CurrentCulture, NationalInstruments.Shell.Resources.MultipleSaveAsDialog.ConfirmOverwriteMessage, new object[1] { text });
				if ((int)NIMessageBox.Show(messageBoxText, NationalInstruments.Shell.Resources.MultipleSaveAsDialog.ConfirmSaveAsTitle, (MessageBoxButton)1) == 2)
				{
					result = false;
				}
			}
		}
		return result;
	}

	private void FinishOnSave(Exception e)
	{
		if (e == null)
		{
			foreach (SaveDocumentItem unsavedItem in UnsavedItems)
			{
				unsavedItem.Document.StoragePath = unsavedItem.StoragePath;
			}
			Canceled = false;
			Close();
		}
		else
		{
			_project.StoragePath = null;
		}
		SaveInProgress = false;
	}

	private void OnUnsavedItemPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "StoragePath")
		{
			UpdateStoragePathWithFileExtension((SaveDocumentItem)sender);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateStoragePathWithFileExtension(SaveDocumentItem item)
	{
		string text = item.StoragePath.AddPathExtensionIfNeeded(item.FileFilter);
		if (text != item.StoragePath)
		{
			item.StoragePath = text;
		}
	}

	private void UpdateProjectStoragePathWithFileExtension()
	{
		string textBoxText = GetTextBoxText(_projectStorageName);
		textBoxText = textBoxText.AddPathExtensionIfNeeded(Project.GetFileNamePattern(Host));
		if (textBoxText != GetTextBoxText(_projectStorageName))
		{
			_projectStorageName.Text = textBoxText;
		}
	}

	private void UpdateProjectStorageZipPathWithFileExtension()
	{
		string textBoxText = GetTextBoxText(_projectStorageZipName);
		textBoxText = textBoxText.AddPathExtensionIfNeeded(Project.GetSingleFileZipFileNamePattern(Host));
		if (textBoxText != GetTextBoxText(_projectStorageZipName))
		{
			_projectStorageZipName.Text = textBoxText;
		}
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OnBrowse(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SaveDocumentItem saveItem = (SaveDocumentItem)((FrameworkElement)sender).DataContext;
		PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions((Envoy)saveItem.Document);
		promptForStorageNameOptions.InitialDirectory = ProjectStorageDirectory;
		promptForStorageNameOptions.OpenStream = false;
		promptForStorageNameOptions.MultiSelect = false;
		promptForStorageNameOptions.Title = NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Title;
		promptForStorageNameOptions.PromptForOpen = false;
		promptForStorageNameOptions.Pattern = DocumentManager.GetDocumentFilenameFilter(DocumentManager.GetDocumentTypeInfo(((Envoy)saveItem.Document).DocumentTypeIdentifier));
		PromptForStorageNameOptions options = promptForStorageNameOptions;
		StorageManager.PromptForStorageName(options, ((DependencyObject)this).Dispatcher, (IEnumerable<FileStreamInfo> fileInfo, Exception errorInfo) =>
		{
			if (errorInfo == null && fileInfo != null)
			{
				saveItem.StoragePath = fileInfo.First().StorageName;
			}
		});
	}

	private void OnProjectBrowse(object sender, RoutedEventArgs e)
	{
		PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions(_project);
		promptForStorageNameOptions.OpenStream = false;
		promptForStorageNameOptions.MultiSelect = false;
		promptForStorageNameOptions.Title = NationalInstruments.Shell.Resources.MultipleSaveAsDialog.Title;
		promptForStorageNameOptions.PromptForOpen = false;
		promptForStorageNameOptions.Pattern = Project.GetFileNamePattern(Host);
		promptForStorageNameOptions.ForProject = true;
		PromptForStorageNameOptions options = promptForStorageNameOptions;
		StorageManager.PromptForStorageName(options, ((DependencyObject)this).Dispatcher, (IEnumerable<FileStreamInfo> fileInfo, Exception errorInfo) =>
		{
			if (errorInfo == null && fileInfo != null)
			{
				_projectStorageName.Text = fileInfo.First().StorageName;
			}
		});
	}

	private void OnProjectZipBrowse(object sender, RoutedEventArgs e)
	{
		PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions(null);
		promptForStorageNameOptions.OpenStream = false;
		promptForStorageNameOptions.MultiSelect = false;
		promptForStorageNameOptions.Title = "Save As";
		promptForStorageNameOptions.PromptForOpen = false;
		promptForStorageNameOptions.Pattern = Project.GetSingleFileZipFileNamePattern(Host);
		PromptForStorageNameOptions options = promptForStorageNameOptions;
		((ZipStorageManager)StorageManager).BackingStorageManager.PromptForStorageName(options, ((DependencyObject)this).Dispatcher, (IEnumerable<FileStreamInfo> fileInfo, Exception errorInfo) =>
		{
			if (errorInfo == null && fileInfo != null)
			{
				_projectStorageZipName.Text = fileInfo.First().StorageName;
			}
		});
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	[DebuggerNonUserCode]
	static MultipleSaveAsDialog()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
