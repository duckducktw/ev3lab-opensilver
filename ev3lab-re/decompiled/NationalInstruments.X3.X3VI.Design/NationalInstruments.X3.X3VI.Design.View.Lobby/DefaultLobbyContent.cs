using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.X3VI.Design.View.Lobby;

public partial class DefaultLobbyContent : UserControl, IPartImportsSatisfiedNotification
{






	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IClient Client { get; set; }

	public DefaultLobbyContent()
	{
		InitializeComponent();
	}

	private void NewProgrammingButton_Click(object sender, RoutedEventArgs e)
	{
		X3Editor.CreateNewProgrammingProject();
	}

	private void NewDataloggingButton_Click(object sender, RoutedEventArgs e)
	{
		X3Editor.CreateNewDataloggingProject();
	}

	private void OpenRecentListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			X3Editor.OpenProject((string)e.AddedItems[0]);
			((Selector)RecentList).SelectedIndex = -1;
		}
	}

	private void OpenButton_Click(object sender, RoutedEventArgs e)
	{
		X3Editor.ShowOpenProjectDialog();
	}

	private void CreateNewListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			X3Editor.CreateNewProjectFromTemplate((string)e.AddedItems[0]);
			((Selector)InstalledList).SelectedIndex = -1;
		}
	}

	private void OpenPdfButton_Click(object sender, RoutedEventArgs e)
	{
		X3OpenFileDialog d = new X3OpenFileDialog(Client)
		{
			Filter = "PDF Files (*.pdf)|*.pdf"
		};
		d.ShowDialog((bool result) =>
		{
			if (result)
			{
				X3Editor.OpenPdf(d.File.FullName);
			}
		});
	}

	public void OnImportsSatisfied()
	{
		if (!X3Editor.AllowDatalogging() || !ConfigTokens.EducationVersion)
		{
			Grid.SetColumnSpan((FrameworkElement)(object)NewProgramming, 2);
			((UIElement)NewDatalogging).Visibility = (Visibility)1;
		}
		((FrameworkElement)this).DataContext = X3Editor;
		IEnumerable<string> itemsSource = null;
		if (Application.Current.IsRunningOutOfBrowser || OperatingSystem.IsBrowser())
		{
			List<string> templates = new List<string>();
			if (!string.IsNullOrEmpty(X3Editor.InternalProjectsRoot) && Directory.Exists(X3Editor.InternalProjectsRoot))
			{
				templates.AddRange(Directory.EnumerateFiles(X3Editor.InternalProjectsRoot, X3Editor.ProjectExtensionPattern, SearchOption.AllDirectories));
			}
			if (!string.IsNullOrEmpty(X3Editor.InstalledProjectsRoot) && Directory.Exists(X3Editor.InstalledProjectsRoot))
			{
				templates.AddRange(Directory.EnumerateFiles(X3Editor.InstalledProjectsRoot, X3Editor.ProjectExtensionPattern, SearchOption.AllDirectories));
			}
			itemsSource = templates;
		}
		((ItemsControl)InstalledList).ItemsSource = itemsSource;
	}

}
