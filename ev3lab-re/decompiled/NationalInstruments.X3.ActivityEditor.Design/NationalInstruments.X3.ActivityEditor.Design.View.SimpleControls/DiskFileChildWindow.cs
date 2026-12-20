using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.ProjectOrigin;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public sealed partial class DiskFileChildWindow : X3ChildWindow, IPartImportsSatisfiedNotification
{
	public enum DiskFileType
	{
		Any,
		Video,
		Image,
		Sound
	}

	private bool _dialogActive;

	private Action<string[]> _finishedCallback;

	private bool _multiplePaths;

	private DiskFileType _diskFileType;









	[Import]
	public RelativePathSupport RelativePathSupport { get; set; }

	[Import]
	public ProjectOriginProvider ProjectOriginProvider { get; set; }

	[Import]
	public IClient Client { get; set; }

	private bool LocalizedFile => ((ToggleButton)_localizedCheckBox).IsChecked.Value;

	public override ModalityState ModalityState => ModalityState.Modal;

	public DiskFileChildWindow(bool multiplePaths, DiskFileType diskFileType, Action<string[]> finishedCallback)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		InitializeComponent();
		_diskFileType = diskFileType;
		_multiplePaths = multiplePaths;
		_finishedCallback = finishedCallback;
		_pathsListBox.SelectionMode = (SelectionMode)(_multiplePaths ? 2 : 0);
		((Selector)_pathsListBox).SelectionChanged += _pathsListBox_SelectionChanged;
		Title = MessagesWarningsErrors.GeneralDialogs_ChooseOnDiskFile;
		((FrameworkElement)this).Loaded += DiskFileChildWindow_FirstLoaded;
	}

	private void DiskFileChildWindow_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= DiskFileChildWindow_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public void OnImportsSatisfied()
	{
		UpdateFolder();
	}

	private void UpdateFolder()
	{
		string text = ((!LocalizedFile) ? RelativePathSupport.AbsolutizeMediaDictionaryPath(string.Empty) : RelativePathSupport.AbsolutizeMediaDictionaryPath("ev3localized://"));
		if (!ProjectOriginProvider.IsTemplate || text == null)
		{
			string message = string.Format(MessagesWarningsErrors.IncorrectProjectLocationToCreateLinks, Client.AbsolutizePath(Pseudopaths.ProjectsDirectory));
			MessageDialog.ShowWarning(message, GeneralEditor.OkButton, () =>
			{
				Close();
			});
			return;
		}
		_folderPathTextBox.Text = text;
		if (!Directory.Exists(text))
		{
			return;
		}
		IEnumerable<string> source = Directory.EnumerateFiles(text).Where((string a) =>
		{
			if (_diskFileType == DiskFileType.Any)
			{
				return true;
			}
			string extension = Path.GetExtension(a);
			if (_diskFileType == DiskFileType.Video)
			{
				return FileFilters.VideoExtensions.Contains(extension);
			}
			return (_diskFileType == DiskFileType.Image) ? FileFilters.ImageExtensions.Contains(extension) : FileFilters.SoundExtensions.Contains(extension);
		});
		((ItemsControl)_pathsListBox).ItemsSource = source.Select((string a) => Path.GetFileName(a));
	}

	public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
	{
		Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
		((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
	}

	private void _pathsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int count = _pathsListBox.SelectedItems.Count;
		if (count == 1)
		{
			string text = (LocalizedFile ? "ev3localized://" : string.Empty) + (string)((Selector)_pathsListBox).SelectedItem;
			_pathsTextBox.Text = text;
		}
		else if (count > 0)
		{
			string text2 = string.Empty;
			for (int i = 0; i < count; i++)
			{
				string text3 = (LocalizedFile ? "ev3localized://" : string.Empty) + (string)_pathsListBox.SelectedItems[i] + ((i < count - 1) ? ";" : string.Empty);
				text2 += text3;
			}
			_pathsTextBox.Text = text2;
		}
	}

	protected override void OnReallyShow()
	{
		base.OnReallyShow();
		_dialogActive = true;
	}

	protected override void OnReallyClosed()
	{
		base.OnReallyClosed();
		_dialogActive = false;
	}

	private void _doneButton_Click(object sender, RoutedEventArgs e)
	{
		if (_dialogActive)
		{
			_dialogActive = false;
			string[] obj = _pathsTextBox.Text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			_finishedCallback(obj);
			_finishedCallback = null;
			Close();
		}
	}

	private void _cancelButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void _localizedCheckBox_Checked(object sender, RoutedEventArgs e)
	{
		UpdateFolder();
	}

	private void _localizedCheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		UpdateFolder();
	}

}
