using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.App;
using NationalInstruments.X3.X3VI.Design.View.Lobby;
using NationalInstruments.X3.X3VI.Design.View.OverlayHelp;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.App;

[Export(typeof(ITopLevelProjectProvider))]
[PartMetadata("ForRootCatalog", null)]
[Export]
public class RootViewModel : IPartImportsSatisfiedNotification, ITopLevelProjectProvider, INotifyPropertyChanged
{
	public const string CanDisplayOverlayHelpPropertyName = "CanDisplayOverlayHelp";

	public const string RootViewSelectedTabPropertyName = "RootViewSelectedTab";

	public const string EditorDisabledPropertyName = "EditorDisabled";

	public const string EditorLoadingPropertyName = "EditorLoading";

	public const string ActiveProjectPropertyName = "ActiveProject";

	public const string ActiveX3ProjectInstancePropertyName = "ActiveX3ProjectInstance";

	private Action _actionWhenEditorReadyToShowDialogs;

	private ProjectTabItem _lobbyTab;

	private ProjectTabItem _rootViewSelectedTab;

	private bool _editorDisabled;

	private bool _editorLoading = true;

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public RootCompositionHostWrapper HostWrapper { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public ObservableCollection<ProjectTabItem> RootViewTabs { get; set; }

	public bool EditorShuttingDown { get; set; }

	public bool CanDisplayOverlayHelp
	{
		get
		{
			if (ConfigTokens.EducationVersion)
			{
				if (((ContentControl)RootViewSelectedTab).Content is Lobby)
				{
					return true;
				}
				if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)RootViewSelectedTab))
				{
					return false;
				}
				DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)RootViewSelectedTab);
				if (editSite.UserInterface.ActiveDocument is VIDocument)
				{
					return true;
				}
			}
			return false;
		}
	}

	public ProjectTabItem RootViewSelectedTab
	{
		get
		{
			return _rootViewSelectedTab;
		}
		set
		{
			if (_rootViewSelectedTab != value)
			{
				_rootViewSelectedTab = value;
				NotifyPropertyChanged("RootViewSelectedTab");
				NotifyPropertyChanged("ActiveProject");
				NotifyPropertyChanged("ActiveX3ProjectInstance");
				NotifyPropertyChanged("CanDisplayOverlayHelp");
			}
		}
	}

	public bool EditorDisabled
	{
		get
		{
			return _editorDisabled;
		}
		set
		{
			if (_editorDisabled != value)
			{
				_editorDisabled = value;
				NotifyPropertyChanged("EditorDisabled");
			}
		}
	}

	public bool EditorLoading
	{
		get
		{
			return _editorLoading;
		}
		set
		{
			if (_editorLoading != value)
			{
				X3Log.DebugLog.WriteLine("Editor load completed");
				_editorLoading = value;
				NotifyPropertyChanged("EditorLoading");
			}
		}
	}

	public Project ActiveProject
	{
		get
		{
			if (ActiveX3ProjectInstance != null)
			{
				return ActiveX3ProjectInstance.DocumentManager.ActiveProject;
			}
			return null;
		}
	}

	public X3ProjectInstance ActiveX3ProjectInstance => _rootViewSelectedTab.X3ProjectInstance;

	public event PropertyChangedEventHandler PropertyChanged;

	public void SetActionWhenEditorReadyToShowDialogs(Action actionWhenEditorReadyToShowDialogs)
	{
		X3Log.DebugLog.Assert(_actionWhenEditorReadyToShowDialogs == null, "_actionWhenEditorReadyToShowDialogs is already set");
		_actionWhenEditorReadyToShowDialogs = actionWhenEditorReadyToShowDialogs;
	}

	public void InvokeActionWhenEditorReadyToShowDialogs()
	{
		if (_actionWhenEditorReadyToShowDialogs != null)
		{
			_actionWhenEditorReadyToShowDialogs();
			_actionWhenEditorReadyToShowDialogs = null;
		}
	}

	public void OnImportsSatisfied()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		MultiProjectSupport.OpenedProjects.CollectionChanged += OpenedProjects_CollectionChanged;
		MultiProjectSupport.X3ProjectInstanceReady += MultiProjectSupport_X3ProjectInstanceReady;
		RootViewTabs = new ObservableCollection<ProjectTabItem>();
		_lobbyTab = new ProjectTabItem(null);
		_lobbyTab.HeaderImageSourceSelected = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/project-tab-home-icon-selected.png", UriKind.Relative));
		_lobbyTab.HeaderImageSourceUnselected = (ImageSource)new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/project-tab-home-icon.png", UriKind.Relative));
		((FrameworkElement)_lobbyTab).Loaded += LobbyTab_Loaded;
		Lobby content = new Lobby();
		((ContentControl)_lobbyTab).Content = content;
		RootViewTabs.Add(_lobbyTab);
		RootViewSelectedTab = _lobbyTab;
	}

	public void ActiveDocumentChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActiveDocument")
		{
			NotifyPropertyChanged("CanDisplayOverlayHelp");
		}
	}

	private void LobbyTab_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		ProjectTabItem projectTabItem = (ProjectTabItem)sender;
		((FrameworkElement)projectTabItem).Loaded -= LobbyTab_Loaded;
		ToolTipService.SetToolTip((DependencyObject)(object)projectTabItem, (object)GeneralEditor.TooltipLobby);
		projectTabItem.HeaderLobbyText = GeneralEditor.TooltipLobby;
		NationalInstruments.X3.X3VI.Design.View.OverlayHelp.OverlayHelp.SetId((DependencyObject)(object)projectTabItem, 301);
	}

	private void MultiProjectSupport_X3ProjectInstanceReady(object sender, X3ProjectInstanceReadyEventArgs e)
	{
		ProjectTabItem projectTabItem = RootViewTabs.Where((ProjectTabItem t) => t.X3ProjectInstance == e.X3ProjectInstance).FirstOrDefault();
		if (projectTabItem != null)
		{
			RootViewSelectedTab = projectTabItem;
		}
	}

	private void OpenedProjects_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			int num = 0;
			{
				foreach (object newItem in e.NewItems)
				{
					X3ProjectInstance x3ProjectInstance = (X3ProjectInstance)newItem;
					ProjectTabItem projectTabItem2 = new ProjectTabItem(x3ProjectInstance);
					TabItemHeader tabItemHeader2 = new TabItemHeader();
					IDocumentManager exportedValue = projectTabItem2.X3ProjectInstance.GetExportedValue<IDocumentManager>();
					DependencyProperty textProperty = TabItemHeader.TextProperty;
					Binding val = new Binding("ProjectFileName");
					val.Source = newItem;
					((FrameworkElement)tabItemHeader2).SetBinding(textProperty, val);
					DependencyProperty toolTipProperty = ToolTipService.ToolTipProperty;
					Binding val2 = new Binding("ProjectFilePath");
					val2.Source = newItem;
					((FrameworkElement)tabItemHeader2).SetBinding(toolTipProperty, val2);
					string text = "ActiveProject.TransactionManager.IsDirty";
					DependencyProperty dirtyDotVisibilityProperty = TabItemHeader.DirtyDotVisibilityProperty;
					Binding val3 = new Binding(text);
					val3.Source = exportedValue;
					val3.Converter = (IValueConverter)(object)new System.Windows.Controls.BooleanToVisibilityConverter();
					((FrameworkElement)tabItemHeader2).SetBinding(dirtyDotVisibilityProperty, val3);
					tabItemHeader2.Click += _editorTabItemHeader_Click;
					projectTabItem2.Header = tabItemHeader2;
					((ContentControl)projectTabItem2).Content = x3ProjectInstance.AdornerDecorator;
					RootViewTabs.Insert(e.NewStartingIndex + num + 1, projectTabItem2);
					num++;
				}
				break;
			}
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (object item in e.OldItems)
			{
				ObservableCollection<ProjectTabItem> rootViewTabs = RootViewTabs;
				Func<ProjectTabItem, bool> predicate = (ProjectTabItem t) => t.X3ProjectInstance == item;
				ProjectTabItem projectTabItem = rootViewTabs.Where(predicate).FirstOrDefault();
				if (projectTabItem == null)
				{
					X3Log.DebugLog.Assert(condition: false, " Can't find tabitem for studiowindow");
					continue;
				}
				if (projectTabItem.Header is TabItemHeader tabItemHeader)
				{
					((DependencyObject)tabItemHeader).ClearValue(TabItemHeader.TextProperty);
					((DependencyObject)tabItemHeader).ClearValue(ToolTipService.ToolTipProperty);
					((DependencyObject)tabItemHeader).ClearValue(TabItemHeader.DirtyDotVisibilityProperty);
					tabItemHeader.Click -= _editorTabItemHeader_Click;
				}
				RootViewTabs.Remove(projectTabItem);
				((ContentControl)projectTabItem).Content = null;
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
			X3Log.DebugLog.Assert(condition: false, " RootViewModel Replace not supported");
			break;
		case NotifyCollectionChangedAction.Reset:
			X3Log.DebugLog.Assert(condition: false, " RootViewModel Reset not supported");
			break;
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	private void _editorTabItemHeader_Click(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		ProjectTabItem projectTabItem = VisualTreeWalker.FindAncestorOrSelfOfType<ProjectTabItem>((DependencyObject)sender);
		if (projectTabItem != null)
		{
			MultiProjectSupport.CloseProject(projectTabItem.X3ProjectInstance, SavePromptOption.Prompt, null);
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, " projectTabItem shouldn't be null here.");
		}
	}

	protected void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public T GetActiveX3ProjectInstanceExportedValue<T>()
	{
		if (ActiveX3ProjectInstance != null)
		{
			return ActiveX3ProjectInstance.GetExportedValue<T>();
		}
		return default;
	}
}
