using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.Web.StorageServices;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.Projects;

public partial class ConfirmProjectDeleteDialog : BaseWindow
{
	private IProjectProvider _projectProvider;

	private ProjectMetadata _projectMetadata;

	private ICompositionHost _host;








	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	public ConfirmProjectDeleteDialog(ICompositionHost host, IProjectProvider projectProvider, ProjectMetadata metadata)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).KeyUp += ConfirmProjectDeleteDialog_KeyUp;
		_host = host;
		_projectProvider = projectProvider;
		_projectMetadata = metadata;
		Title = (Title ?? string.Empty) + metadata.ProjectName;
		_projectProvider.GetItemsCompleted += _projectProvider_GetItemsCompleted;
		_projectProvider.GetItemsAsync();
		Closing += OnClosing;
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		_progressBar.IsIndeterminate = false;
	}

	private void ConfirmProjectDeleteDialog_KeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			e.Handled = true;
			OnDelete(this, (RoutedEventArgs)(object)e);
		}
	}

	private void ShowItemPanel()
	{
		((UIElement)_loadingPanel).Visibility = (Visibility)1;
		_progressBar.IsIndeterminate = false;
		((UIElement)_projectItemsPanel).Visibility = (Visibility)0;
	}

	private void _projectProvider_GetItemsCompleted(object sender, GetItemsCompletedEventArgs e)
	{
		if (e.Error == null)
		{
			List<string> list = (from metadata in e.GetItems()
				orderby metadata.Id
				select metadata.Id).ToList();
			if (list.Count == 1 && list[0] == "Project.zip")
			{
				_projectProvider.ReadItemAsync("Project.zip", (ReadItemCompletedEventArgs args) =>
				{
					ShowItemPanel();
					if (args.Error == null)
					{
						ZipStorageManager zipStorageManager = _host.CreateInstance<ZipStorageManager>();
						zipStorageManager.SetZipStorage(args.Stream);
						args.Stream.Dispose();
						List<string> list2 = zipStorageManager.Filenames.ToList();
						zipStorageManager.Dispose();
						list2.Sort();
						if (list2.Contains(_projectMetadata.RootItem))
						{
							list2.Remove(_projectMetadata.RootItem);
							list2.Insert(0, _projectMetadata.RootItem);
						}
						((ItemsControl)_projectItems).ItemsSource = list2;
					}
				});
			}
			else
			{
				ShowItemPanel();
				if (list.Contains(_projectMetadata.RootItem))
				{
					list.Remove(_projectMetadata.RootItem);
					list.Insert(0, _projectMetadata.RootItem);
				}
				((ItemsControl)_projectItems).ItemsSource = list;
			}
		}
		else
		{
			ShowItemPanel();
		}
	}

	private void OnDelete(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

}
