using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.Shell;

public partial class LoadingDocumentsDialog : BaseWindow
{
	private IStorageManager _storageManager;



	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	public IStorageManager StorageManager => _storageManager;

	public LoadingDocumentsDialog(IStorageManager storageManager)
	{
		InitializeComponent();
		_storageManager = storageManager;
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		_storageManager.PropertyChanged += OnStorageManagerPropertyChanged;
		Closing += OnClosing;
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		_storageManager.PropertyChanged -= OnStorageManagerPropertyChanged;
		_storageManager = null;
		_progressBar.IsIndeterminate = false;
	}

	private void OnStorageManagerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "OpenReadStreamQueueCount" && _storageManager.OpenReadStreamQueueCount == 0)
		{
			((DependencyObject)this).Dispatcher.PlatformBeginInvokeBackground(() =>
			{
				DialogOK = true;
				Close();
			});
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnCancel(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
