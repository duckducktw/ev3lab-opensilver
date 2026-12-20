using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class StudioRibbonQuickAccessToolBar : QuickAccessToolBar
{
	private bool _initializedDynamicContent;







	public StudioRibbonQuickAccessToolBar()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		ApplyStyle();
		((FrameworkElement)this).Loaded += StudioRibbonQuickAccessToolBar_Loaded;
		InitializeComponent();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_saveButton.Command = DocumentCommands.SaveDocument;
		_saveAllButton.Command = ShellCommands.SaveAll;
		_runButton.Command = DocumentCommands.RunDocument;
		_undoButton.Command = DocumentCommands.Undo;
		_redoButton.Command = DocumentCommands.Redo;
	}

	private void StudioRibbonQuickAccessToolBar_Loaded(object sender, RoutedEventArgs e)
	{
		InitializeDynamicButtons();
	}

	private void InitializeDynamicButtons()
	{
		if (_initializedDynamicContent)
		{
			return;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return;
		}
		_initializedDynamicContent = true;
		DocumentManager documentManager = (DocumentManager)editSite.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
		int num = 1;
		foreach (DocumentManager.CreateNewRibbonCommand createNewCommand in documentManager.CreateNewCommands)
		{
			if (!(createNewCommand.DocumentTypeInfo.RelativeImportance > 0.5))
			{
				RibbonButton ribbonButton = RibbonButton.Create(RibbonItemSize.Small, createNewCommand);
				ToolTipService.SetToolTip((DependencyObject)(object)ribbonButton, (object)createNewCommand.LabelTitle);
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Insert(num, (object)ribbonButton);
				num++;
				continue;
			}
			break;
		}
	}

	private void ApplyStyle()
	{
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(QuickAccessToolBar));
	}

}
