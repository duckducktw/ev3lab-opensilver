using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Core.ValueConverters;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.X3VI.Design.View.Lobby;
using NationalInstruments.X3.X3VI.Design.View.OverlayHelp;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.X3VI.Design.View.App;

public partial class RootView : UserControl
{









	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	public ContextHelpControl ContextHelpWindow { get; private set; }

	public bool GlassVisible
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)SheetOfGlassRoot).Visibility == 0;
		}
	}

	public RootViewModel ViewModel => ((FrameworkElement)this).DataContext as RootViewModel;

	public RootView()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).DragEnter += new System.Windows.DragEventHandler(HandleNativeDragEnter);
		((UIElement)this).DragOver += new System.Windows.DragEventHandler(HandleNativeDragOver);
		((UIElement)this).DragLeave += new System.Windows.DragEventHandler(HandleNativeDragLeave);
		((UIElement)this).Drop += new System.Windows.DragEventHandler(HandleNativeDrop);
		((UIElement)this).AllowDrop = true;
		((FrameworkElement)this).Loaded += RootView_FirstLoaded;
		ContextHelpWindow = new ContextHelpControl();
	}

	private void HandleNativeDrop(object sender, System.Windows.DragEventArgs e)
	{
	}

	private void HandleNativeDragLeave(object sender, System.Windows.DragEventArgs e)
	{
	}

	private void HandleNativeDragOver(object sender, System.Windows.DragEventArgs e)
	{
	}

	private void HandleNativeDragEnter(object sender, System.Windows.DragEventArgs e)
	{
	}

	private void NewProjectButton_Click(object sender, RoutedEventArgs e)
	{
		if (MultiProjectSupport != null)
		{
			MultiProjectSupport.CreateNewProgrammingProject();
		}
	}

	private void RootView_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= RootView_FirstLoaded;
		((Control)_focusable).Focus();
		if (ViewModel != null)
		{
			if (ViewModel.HostWrapper.Host.CompositionContainer.GetExportedValue<ConfigTokens>().DeveloperMode)
			{
				((UIElement)GarbageCollect).Visibility = (Visibility)0;
			}
			ViewModel.HostWrapper.Host.CompositionContainer.SatisfyImportsOnce(this);
			ViewModel.HostWrapper.Host.CompositionContainer.SatisfyImportsOnce(ContextHelpWindow);
		}
		ImageButton imageButton = VisualTreeWalker.FindVisualChild<ImageButton>((DependencyObject)(object)Part_topLevelNavigation, (Func<ImageButton, bool>)((ImageButton a) => ((FrameworkElement)a).Name == "OverlayHelpButton"));
		ToolTipService.SetToolTip((DependencyObject)(object)imageButton, (object)MenuStrings.HelpShowOverlayHelp);
		((ButtonBase)imageButton).Click += OpenOverlayHelpButtonClick;
		DependencyProperty visibilityProperty = UIElement.VisibilityProperty;
		Binding val = new Binding();
		val.Source = ViewModel;
		val.Path = new PropertyPath("CanDisplayOverlayHelp", new object[0]);
		val.Mode = (BindingMode)1;
		val.UpdateSourceTrigger = (UpdateSourceTrigger)1;
		val.Converter = (IValueConverter)(object)new System.Windows.Controls.BooleanToVisibilityConverter();
		BindingOperations.SetBinding((DependencyObject)(object)imageButton, visibilityProperty, (BindingBase)(object)val);
		Button val2 = VisualTreeWalker.FindVisualChild<Button>((DependencyObject)(object)Part_topLevelNavigation, (Func<Button, bool>)((Button a) => ((FrameworkElement)a).Name == "NewProjectButton"));
		ToolTipService.SetToolTip((DependencyObject)(object)val2, (object)GeneralEditor.TooltipNewProject);
		NationalInstruments.X3.X3VI.Design.View.OverlayHelp.OverlayHelp.SetId((DependencyObject)(object)val2, 101);
		((ButtonBase)val2).Click += NewProjectButton_Click;
	}

	private void OpenOverlayHelpButtonClick(object sender, RoutedEventArgs e)
	{
		OverlayHelpControl.Show((Part_topLevelNavigation.SelectedContent is NationalInstruments.X3.X3VI.Design.View.Lobby.Lobby) ? OverlayHelpLocation.Lobby : OverlayHelpLocation.Editor);
	}

	private X3StudioWindow X3StudioWindowFromTabItem(TabItem tabItem)
	{
		if (((ContentControl)tabItem).Content is AdornerDecorator adornerDecorator)
		{
			return adornerDecorator.Child as X3StudioWindow;
		}
		return null;
	}

	private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (Application.Current.RootVisual == null)
		{
			return;
		}
		foreach (object removedItem in e.RemovedItems)
		{
			X3StudioWindowFromTabItem((TabItem)removedItem)?.RevokeRootVisualAttachment();
		}
		foreach (object addedItem in e.AddedItems)
		{
			X3StudioWindow x3StudioWindow = X3StudioWindowFromTabItem((TabItem)addedItem);
			if (x3StudioWindow != null)
			{
				x3StudioWindow.AttachToRootVisual();
				x3StudioWindow.PropertyChanged -= ViewModel.ActiveDocumentChanged;
				x3StudioWindow.PropertyChanged += ViewModel.ActiveDocumentChanged;
			}
		}
	}

	private void GarbageCollect_Click(object sender, RoutedEventArgs e)
	{
		GC.Collect();
	}

	private void LayoutRoot_OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((UIElement)OverlayHelpControl.OverlayHelpRoot).Visibility == 0)
		{
			OverlayHelpControl.Close();
		}
	}

}
