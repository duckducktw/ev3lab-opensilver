using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.Core;
using NationalInstruments.Shell.Resources;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class StudioRibbonApplicationMenu : ApplicationPopup
{
	public static readonly DependencyProperty DocumentManagerProperty = DependencyProperty.Register("DocumentManager", typeof(DocumentManager), typeof(StudioRibbonApplicationMenu), (PropertyMetadata)null);


















	private DocumentManager DocumentManager
	{
		get
		{
			return ((DependencyObject)this).GetValue(DocumentManagerProperty) as DocumentManager;
		}
		set
		{
			((DependencyObject)this).SetValue(DocumentManagerProperty, (object)value);
		}
	}

	private void InitThemeStyle()
	{
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(ApplicationPopup));
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OK to fail and go on")]
	private void MenuItem_Activate(object sender, ActivateEventArgs e)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Divelements.SandRibbon.MenuItem menuItem = sender as Divelements.SandRibbon.MenuItem;
		switch (menuItem.Text)
		{
		case "Import":
			ShellCommands.ImportDocument.Execute(null, null);
			break;
		case "Export":
			DocumentCommands.ExportDocument.Execute(null, null);
			break;
		case "Open Project":
			ShellCommands.OpenProject.Execute(null, null);
			break;
		case "Export Project":
			ShellCommands.ExportProject.Execute(null, null);
			break;
		case "Install Locally...":
			if ((int)Application.Current.InstallState == 0)
			{
				Application.Current.Install();
			}
			else
			{
				NIMessageBox.Show("The Application is already installed");
			}
			break;
		case "Exit":
			try
			{
				Application.Current.MainWindow.Close();
				break;
			}
			catch (Exception)
			{
				break;
			}
		}
	}

	public StudioRibbonApplicationMenu()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitThemeStyle();
		((FrameworkElement)this).Loaded += StudioRibbonApplicationMenu_Loaded;
		InitializeComponent();
		_openMenuItem.Command = ShellCommands.Open;
		_saveAllMenuItem.Command = ShellCommands.SaveAll;
		_saveMenuItem.Command = DocumentCommands.SaveDocument;
		_saveAsMenuItem.Command = DocumentCommands.SaveAs;
		_saveProjectAsMenuItem.Command = ShellCommands.SaveProjectAs;
		_newProjectMenuItem.Command = ShellCommands.NewProject;
		_closeProjectMenuItem.Command = ShellCommands.CloseProject;
		_manageProjectMenuItem.Command = ShellCommands.ManageProjects;
		_preferencesMenuItem.Command = ShellCommands.Options;
		_exportMenuItem.Command = DocumentCommands.ExportDocument;
		_importProjectMenuItem.Command = ShellCommands.ImportProject;
		_importProjectMenuItem.Text = NationalInstruments.Shell.Resources.StudioRibbonApplicationMenu.ThisComputer;
	}

	private void StudioRibbonApplicationMenu_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Invalid comparison between Unknown and I4
		if (DocumentManager != null)
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return;
		}
		DocumentManager = (DocumentManager)editSite.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
		foreach (DocumentManager.CreateNewRibbonCommand item in DocumentManager.CreateNewCommands.Reverse())
		{
			PlatformApplicationMenuItem platformApplicationMenuItem = new PlatformApplicationMenuItem();
			platformApplicationMenuItem.Command = item;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_newMenuRoot).Items).Insert(1, (object)platformApplicationMenuItem);
		}
		foreach (DocumentManager.OpenProjectCommand item2 in DocumentManager.OpenProjectCommands.Reverse())
		{
			PlatformApplicationMenuItem platformApplicationMenuItem2 = new PlatformApplicationMenuItem();
			platformApplicationMenuItem2.Command = item2;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_openProjectRoot).Items).Insert(1, (object)platformApplicationMenuItem2);
		}
		if ((int)Application.Current.InstallState == 2)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_optionsMenu.Popup).Items).Remove((object)_installMenuItem);
		}
		if (!Application.Current.IsRunningOutOfBrowser)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Remove((object)_exitMenuItem);
		}
	}

}
