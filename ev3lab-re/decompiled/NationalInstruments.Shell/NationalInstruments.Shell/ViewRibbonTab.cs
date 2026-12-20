using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Divelements.SandRibbon;
using NationalInstruments.Composition;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class ViewRibbonTab : NationalInstruments.ShellControls.Ribbon.RibbonTab, IPartImportsSatisfiedNotification
{
	private bool _initializedToolWindows;

	private bool _registered;

	private bool _didInitialize;











	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public ViewRibbonTab()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += HandleLoaded;
		InitializeComponent();
	}

	public void OnImportsSatisfied()
	{
		if (!_registered)
		{
			_registered = true;
			DocumentManager.OpenDocuments.CollectionChanged += OpenDocuments_CollectionChanged;
		}
		if (!_didInitialize)
		{
			_didInitialize = true;
			IApplicationFeatureSet exportedValueOrDefault = Host.GetExportedValueOrDefault<IApplicationFeatureSet>();
			if (exportedValueOrDefault != null && exportedValueOrDefault.SingleDocumentEditor)
			{
				RemoveGroup(_windowGroup);
			}
		}
	}

	private void OpenDocuments_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			foreach (Document newItem in e.NewItems)
			{
				RibbonMenuItem ribbonMenuItem2 = new RibbonMenuItem();
				ribbonMenuItem2.CommandParameter = newItem;
				ribbonMenuItem2.Command = ShellCommands.SwitchToDocument;
				Binding val = new Binding("DirtyDocumentName");
				((FrameworkElement)ribbonMenuItem2).DataContext = newItem;
				((FrameworkElement)ribbonMenuItem2).SetBinding(Divelements.SandRibbon.MenuItem.TextProperty, val);
				ribbonMenuItem2.Image = newItem.SmallDocumentIcon;
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_switchDocumentButton.Popup).Items).Add((object)ribbonMenuItem2);
			}
			break;
		case NotifyCollectionChangedAction.Remove:
			foreach (Document oldItem in e.OldItems)
			{
				ItemCollection items = ((ItemsControl)_switchDocumentButton.Popup).Items;
				foreach (RibbonMenuItem item in (PresentationFrameworkCollection<object>)(object)items)
				{
					if (((FrameworkElement)item).DataContext == oldItem)
					{
						((PresentationFrameworkCollection<object>)(object)((ItemsControl)_switchDocumentButton.Popup).Items).Remove((object)item);
						break;
					}
				}
			}
			break;
		}
		bool isEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_switchDocumentButton.Popup).Items).Count != 0;
		((Control)_switchDocumentButton).IsEnabled = isEnabled;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (_initializedToolWindows)
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return;
		}
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		if (!(exportedValue.ActiveRootVisual is StudioWindow studioWindow))
		{
			return;
		}
		_initializedToolWindows = true;
		List<RibbonMenuItem> list = new List<RibbonMenuItem>();
		if (studioWindow.FeatureSet != null)
		{
			FrameworkElement welcomeWindowContent = studioWindow.FeatureSet.GetWelcomeWindowContent();
			if (welcomeWindowContent != null)
			{
				RibbonMenuItem ribbonMenuItem = new RibbonMenuItem();
				ribbonMenuItem.Header = WelcomeRootWindow.WWName;
				ribbonMenuItem.Command = studioWindow.GetCommandForWindow(WelcomeRootWindow.WelcomeWindowID);
				ribbonMenuItem.Image = null;
				list.Add(ribbonMenuItem);
			}
		}
		foreach (Lazy<IToolWindowType, IToolWindowTypeInfo> toolWindowType in studioWindow.ToolWindowTypes)
		{
			if (studioWindow.FeatureSet == null || studioWindow.FeatureSet.AllowToolWindow(toolWindowType.Metadata))
			{
				RibbonMenuItem ribbonMenuItem2 = new RibbonMenuItem();
				ribbonMenuItem2.Header = toolWindowType.Metadata.Name;
				ribbonMenuItem2.Command = studioWindow.GetCommandForWindow(new Guid(toolWindowType.Metadata.UniqueID));
				ribbonMenuItem2.Image = null;
				list.Add(ribbonMenuItem2);
			}
		}
		list = list.OrderBy((RibbonMenuItem x) => x.Header).ToList();
		foreach (RibbonMenuItem item in list)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_viewPanesDropDown).Items).Add((object)item);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_newTab.Command = DocumentCommands.NewTab;
		_closeButton.Command = ShellCommands.Close;
		_closeAllButton.Command = ShellCommands.CloseAll;
		_closeAllButCurrentButton.Command = ShellCommands.CloseAllButCurrent;
		_splitButton.Command = ShellCommands.SplitTab;
		_resetWorkspaceButton.Command = ShellCommands.ResetWorkspace;
		((UIElement)_splitButton).Visibility = (Visibility)1;
		((UIElement)_newTab).Visibility = (Visibility)1;
	}

}
