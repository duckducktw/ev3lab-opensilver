using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class VIHierarchyRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{





	public VIHierarchyRibbonGroup()
	{
		InitializeComponent();
	}

	private VIDocument GetActiveDocument()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		return editSite.UserInterface.ActiveDocument as VIDocument;
	}

	private bool IsDocumentOpen(SourceFile source)
	{
		IDocumentManager exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<IDocumentManager>();
		if (source != null)
		{
			Document document = exportedValue.BindDocument(source);
			if (document != null && document.Editors.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void HandleCallersBeforeOpen(object sender, BeforeOpenEventArgs e)
	{
		if (e.Popup is NationalInstruments.ShellControls.Ribbon.RibbonPopup popup)
		{
			VIDocument activeDocument = GetActiveDocument();
			HashSet<SourceFile> callers = activeDocument.VirtualInstrument.GetCallers();
			PopulatePopup(popup, callers, activeDocument.SourceFile);
		}
	}

	private void HandleCalleesBeforeOpen(object sender, BeforeOpenEventArgs e)
	{
		if (e.Popup is NationalInstruments.ShellControls.Ribbon.RibbonPopup popup)
		{
			VIDocument activeDocument = GetActiveDocument();
			HashSet<SourceFile> callees = activeDocument.VirtualInstrument.GetCallees();
			PopulatePopup(popup, callees, activeDocument.SourceFile);
		}
	}

	private void PopulatePopup(NationalInstruments.ShellControls.Ribbon.RibbonPopup popup, IEnumerable<SourceFile> sourceFiles, SourceFile activeSourceFile)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)popup).Items).Clear();
		foreach (SourceFile item in sourceFiles.OrderBy((SourceFile x) => x.Envoy.Name.ToString()))
		{
			RibbonMenuItem ribbonMenuItem = new RibbonMenuItem();
			ribbonMenuItem.Activate += HandleMenuItemActivate;
			((ContentControl)ribbonMenuItem).Content = item;
			ribbonMenuItem.Text = item.Envoy.Name.ToString() + (item.Equals(activeSourceFile) ? " (Recursive)" : string.Empty);
			if (IsDocumentOpen(item))
			{
				((Control)ribbonMenuItem).FontWeight = FontWeights.Bold;
			}
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)popup).Items).Add((object)ribbonMenuItem);
		}
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)popup).Items).Count == 0)
		{
			RibbonMenuItem ribbonMenuItem2 = new RibbonMenuItem();
			ribbonMenuItem2.Text = "None";
			((Control)ribbonMenuItem2).FontStyle = FontStyles.Italic;
			((Control)ribbonMenuItem2).IsEnabled = false;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)popup).Items).Add((object)ribbonMenuItem2);
		}
	}

	private void HandleMenuItemActivate(object sender, ActivateEventArgs e)
	{
		IDocumentManager exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<IDocumentManager>();
		if (sender is RibbonMenuItem ribbonMenuItem)
		{
			Document document = exportedValue.BindDocument(((ContentControl)ribbonMenuItem).Content as SourceFile);
			if (document != null)
			{
				exportedValue.EditDocument(document, activateExisting: true);
			}
		}
	}

}
