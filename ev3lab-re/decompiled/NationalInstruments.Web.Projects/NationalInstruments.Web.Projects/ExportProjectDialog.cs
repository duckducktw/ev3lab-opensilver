using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.Projects;

public partial class ExportProjectDialog : BaseWindow
{
	private IProjectProvider _provider;

	private byte[] _zipBytes;

	private Stream _zipStream;








	[Import]
	public WebProjectErrorHelper ErrorHelper { get; set; }

	public ExportProjectDialog()
	{
		InitializeComponent();
		Closing += OnClosing;
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		_progressBar.IsIndeterminate = false;
	}

	public void Initialize(IProjectProvider provider)
	{
		_provider = provider;
		_provider.ReadItemCompleted += _provider_ReadItemCompleted;
		_provider.ReadItemAsync("Project.zip");
	}

	private void _provider_ReadItemCompleted(object sender, ReadItemCompletedEventArgs e)
	{
		if (e.Error == null)
		{
			OnGotProjectZip(e.Stream, null, null);
			return;
		}
		_provider.ExportToZipCompleted += _provider_ExportToZipCompleted;
		_provider.ExportToZipAsync();
	}

	private void _provider_ExportToZipCompleted(object sender, ExportToZipCompletedEventArgs e)
	{
		OnGotProjectZip(null, e.GetZip(), e.Error);
	}

	private void OnGotProjectZip(Stream zipStream, byte[] zipBytes, Exception error)
	{
		((UIElement)_buildingPanel).Visibility = (Visibility)1;
		_progressBar.IsIndeterminate = false;
		if (error == null)
		{
			_zipStream = zipStream;
			_zipBytes = zipBytes;
			((UIElement)_finishedPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_errorPanel).Visibility = (Visibility)0;
			ErrorHelper.GetErrorMessage(error);
			((FrameworkElement)_errorPanel).DataContext = error;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void SaveProjectAndClose()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		SaveFileDialog val = new SaveFileDialog();
		val.Filter = "ZIP File (*.zip)|*.zip";
		if (!val.ShowDialog().Value)
		{
			return;
		}
		Close();
		try
		{
			using Stream stream = val.OpenFile();
			if (_zipStream != null)
			{
				_zipStream.CopyTo(stream);
			}
			else
			{
				stream.Write(_zipBytes, 0, _zipBytes.Length);
			}
		}
		catch (DirectoryNotFoundException ex)
		{
			NIMessageBox.Show(ex.Message, "Error Saving File", (MessageBoxButton)0);
		}
		catch (IOException ex2)
		{
			NIMessageBox.Show(ex2.Message, "Error Saving File", (MessageBoxButton)0);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnSave(object sender, RoutedEventArgs e)
	{
		SaveProjectAndClose();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
