using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class ProjectWindowControl : UserControl, IProvideToolWindowRibbonContent, IPartImportsSatisfiedNotification
{
	private ProjectViewModel _projectViewModel;

	private bool _hasLoaded;

	private bool _loaded;

	public static readonly RibbonCommand ProjectHighlightCommand = DocumentCommands.CreateRibbonCommand("Highlight Hierarchy", typeof(ProjectWindowControl), "Images/NewProject_32x32.png", "Images/NewProject_16x16.png");




	public Document SelectedDocument { get; set; }

	public SortedProjectItemsCollection SortedProjectItems
	{
		get
		{
			if (_projectViewModel != null)
			{
				return _projectViewModel.SortedProjectItems;
			}
			return null;
		}
	}

	[Import]
	public ICompositionHost Host { get; set; }

	public ProjectWindowControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		InitializeComponent();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal IEnumerable<Control> CreateProjectRibbonContent()
	{
		List<Control> list = new List<Control>();
		list.Add((Control)(object)new ProjectContextualGroup());
		return list;
	}

	internal IEnumerable<Control> CreateRibbonContent(SourceFileReference item)
	{
		List<Control> list = new List<Control>();
		if (item != null)
		{
			IDocumentManager exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<IDocumentManager>();
			Document document = null;
			try
			{
				document = exportedValue.BindDocument(item);
			}
			catch (ArgumentException)
			{
			}
			if (SelectedDocument != document)
			{
				if (SelectedDocument != null)
				{
					SelectedDocument.DisconnectProjectCommands((UIElement)(object)this);
				}
				SelectedDocument = document;
				if (SelectedDocument != null)
				{
					SelectedDocument.ConnectProjectCommands((UIElement)(object)this);
				}
			}
			if (document != null)
			{
				IEnumerable<Control> enumerable = document.CreateProjectRibbonContent();
				if (enumerable != null)
				{
					list.AddRange(enumerable);
				}
			}
			else
			{
				list.Add((Control)(object)new FallbackProjectRibbonGroup(item));
			}
		}
		return list;
	}

	private void UpdatedSelectedProjectRibbonTab()
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)this)?.RefreshToolWindowRibbonContextGroup();
	}

	public IEnumerable<Control> CreateRibbonContent()
	{
		if (!(_projectTree.SelectedItem is ProjectItemViewModel projectItemViewModel))
		{
			if (_projectTree.SelectedItem != null)
			{
				return CreateProjectRibbonContent();
			}
			return null;
		}
		SourceFileReference sourceFileReference = projectItemViewModel.ItemData as SourceFileReference;
		if (sourceFileReference != null && !sourceFileReference.ReferencedFileLoaded && !sourceFileReference.LastLoadFailed)
		{
			sourceFileReference.BeginGetSourceFile(((DependencyObject)this).Dispatcher, (SourceFile sourceFile, Exception e) =>
			{
				UpdatedSelectedProjectRibbonTab();
			});
			return null;
		}
		return CreateRibbonContent(sourceFileReference);
	}

	public void OnImportsSatisfied()
	{
		_projectViewModel = new ProjectViewModel(Host);
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
		DragDrop.AddDragOverHandler((DependencyObject)(object)this, OnDragOver);
		if (!_hasLoaded)
		{
			_hasLoaded = true;
			((FrameworkElement)this).DataContext = _projectViewModel;
		}
		_loaded = true;
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_loaded = false;
	}

	private void OnDragOver(object sender, NationalInstruments.Core.Platform.Restricted.DragEventArgs e)
	{
		e.Effects = DragDropEffects.Copy;
	}

	private void HandleSelectionChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (_loaded)
		{
			UpdatedSelectedProjectRibbonTab();
			ProjectItemViewModel selectedItem = e.NewValue as ProjectItemViewModel;
			_projectViewModel.UpdateProjectItemColors(selectedItem);
		}
	}

	private void HandleHighlightCommand(object sender, ExecutedRoutedEventArgs e)
	{
		RibbonToggleButton ribbonToggleButton = e.Source as RibbonToggleButton;
		if (ribbonToggleButton.IsChecked)
		{
			_projectViewModel.ColorsEnabled = true;
			_projectViewModel.UpdateProjectItemColors(_projectTree.SelectedItem as ProjectItemViewModel);
		}
		else
		{
			_projectViewModel.ColorsEnabled = false;
			_projectViewModel.ClearProjectItemColors();
		}
	}

}
