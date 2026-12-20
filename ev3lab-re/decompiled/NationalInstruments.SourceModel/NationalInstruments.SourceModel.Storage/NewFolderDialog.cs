using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.SourceModel.Storage;

public partial class NewFolderDialog : BaseWindow
{
	private string _rootDirectory;




	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public bool Canceled { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public string FolderName { get; private set; }

	public NewFolderDialog(string rootDirectory)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		_rootDirectory = rootDirectory;
		InitializeComponent();
		((FrameworkElement)this).Loaded += HandleLoaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		((Control)_folderNameControl).Focus();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Wereportingexceptionintototheuser")]
	private void HandleOK(object sender, RoutedEventArgs e)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		string text = _folderNameControl.Text;
		if (string.IsNullOrEmpty(text))
		{
			NIMessageBox.Show("Please enter a new directory name");
			((Control)_folderNameControl).Focus();
			return;
		}
		if (text.LastIndexOfAny(Path.GetInvalidPathChars()) != -1)
		{
			NIMessageBox.Show("Directory contains invalid characters");
			((Control)_folderNameControl).Focus();
			return;
		}
		string path = Path.Combine(_rootDirectory, text);
		if (Directory.Exists(path))
		{
			NIMessageBox.Show("The specified directory already exists");
			((Control)_folderNameControl).Focus();
			return;
		}
		try
		{
			Directory.CreateDirectory(path);
		}
		catch (Exception ex)
		{
			NIMessageBox.Show("Directory creation failed: " + ex.Message);
			((Control)_folderNameControl).Focus();
			return;
		}
		FolderName = text;
		Canceled = false;
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void HandleCancel(object sender, RoutedEventArgs e)
	{
		Canceled = true;
		Close();
	}

}
