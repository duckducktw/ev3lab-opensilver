using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Web.Projects;

public partial class RenameProjectDialog : BaseWindow, INotifyPropertyChanged
{
	private ICompositionHost _host;

	private IStorageManager _storageManager;

	private bool _canSubmit;

	private bool _hasInvalidName;

	private bool _hasTooLongName;




	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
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

	public string ProjectFileName => _ProjectName.Text.AddPathExtensionIfNeeded(Project.GetFileNamePattern(_host));

	public IStorageManager StorageManager => _storageManager;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public RenameProjectDialog(string projectName, IStorageManager storageManager, ICompositionHost host)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		InitializeComponent();
		_host = host;
		_storageManager = storageManager;
		((UIElement)this).KeyUp += RenameProjectDialog_KeyUp;
		_ProjectName.TextChanged += _ProjectName_TextChanged;
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		((Control)_ProjectName).Focus();
		if (!string.IsNullOrEmpty(projectName))
		{
			_ProjectName.Text = projectName;
			_ProjectName.SelectAll();
			CanSubmit = true;
		}
		else
		{
			CanSubmit = false;
		}
	}

	private void ValidateName()
	{
		string text = _ProjectName.Text;
		text = text.AddPathExtensionIfNeeded(Project.GetFileNamePattern(_host));
		StoragePathValidationResult storagePathValidationResult = _storageManager.ValidateStoragePath(text);
		HasInvalidName = storagePathValidationResult == StoragePathValidationResult.InvalidPath;
		HasTooLongName = storagePathValidationResult == StoragePathValidationResult.PathTooLong;
		CanSubmit = !HasInvalidName && !HasTooLongName;
	}

	private void _ProjectName_TextChanged(object sender, TextChangedEventArgs e)
	{
		ValidateName();
	}

	private void RenameProjectDialog_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			e.Handled = true;
			OnOK(sender, (RoutedEventArgs)(object)e);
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
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
