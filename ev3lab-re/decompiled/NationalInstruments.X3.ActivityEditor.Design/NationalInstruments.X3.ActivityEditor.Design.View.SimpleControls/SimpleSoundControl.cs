using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.Model.SimpleData;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces.View;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class SimpleSoundControl : UserControl, ISimpleControl, IPartImportsSatisfiedNotification
{











	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public SimpleSoundControl()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		InitializeComponent();
		ResetSoundSource();
		((FrameworkElement)this).DataContextChanged += SimpleVideoControl_DataContextChanged;
		((FrameworkElement)this).Loaded += SimpleSoundControl_FirstLoaded;
	}

	public void OnImportsSatisfied()
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			((UIElement)DiskBrowseButton).Visibility = (Visibility)0;
			((UIElement)BrowseButton).Visibility = (Visibility)1;
		}
	}

	private void SimpleSoundControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SimpleSoundControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private void SimpleVideoControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != null)
		{
			ResetSoundSource();
		}
	}

	public void SetMode(bool editMode)
	{
		if (editMode)
		{
			VisualStateManager.GoToState((Control)(object)this, "EditMode", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "ViewMode", false);
		}
	}

	private void ResetSoundSource()
	{
		if (((FrameworkElement)this).DataContext is SoundSimpleData { SoundFileName: not null } soundSimpleData)
		{
			_videoControl.SetVideoSource(GetSoundStream(soundSimpleData.SoundFileName));
		}
		else
		{
			_videoControl.ClearOverlayImageAndVideoSource();
		}
	}

	private Stream GetSoundStream(string soundFileName)
	{
		MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
		if (!string.IsNullOrEmpty(soundFileName) && mediaDictionary.FileKeyDictionary.ContainsKey(soundFileName))
		{
			return mediaDictionary.GetFileStream(soundFileName);
		}
		return null;
	}

	private void SelectSound_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = false;
		ofd.Filter = FileFilters.Sound;
		ofd.ShowDialog((bool result) =>
		{
			string soundFileName = null;
			try
			{
				if (!result)
				{
					return;
				}
				byte[] data;
				using (FileStream fileStream = ofd.File.OpenRead())
				{
					using (BinaryReader binaryReader = new BinaryReader(fileStream))
					{
						data = binaryReader.ReadBytes((int)fileStream.Length);
					}
					fileStream.Close();
				}
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
				soundFileName = mediaDictionary.AddFile(ofd.File.Name, data);
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading Sound File in the Activity Editor > SimpleSoundControl" + ex);
			}
			SoundSimpleData soundSimpleData = (SoundSimpleData)((FrameworkElement)this).DataContext;
			soundSimpleData.SoundFileName = soundFileName;
			ResetSoundSource();
		});
	}

	private void SelectDiskSound_Click(object sender, RoutedEventArgs e)
	{
		SoundSimpleData simpleData = (SoundSimpleData)((FrameworkElement)this).DataContext;
		DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Sound, (string[] array) =>
		{
			if (array.Length > 0)
			{
				string text = array[0];
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>((FrameworkElement)(object)this).MediaDictionary;
				string soundFileName = mediaDictionary.AddPath(Path.GetFileName(text), text);
				simpleData.SoundFileName = soundFileName;
				ResetSoundSource();
			}
		});
		diskFileChildWindow.Show();
	}

}
