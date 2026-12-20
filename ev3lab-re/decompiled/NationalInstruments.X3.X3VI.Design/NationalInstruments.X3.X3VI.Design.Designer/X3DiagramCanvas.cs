using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design.Designer;

public class X3DiagramCanvas : DiagramCanvas, IDesignerParent
{
	public X3DiagramCanvasHelper X3DiagramCanvasHelper
	{
		get
		{
			if (DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this) is X3VIDiagramControl x3VIDiagramControl)
			{
				return x3VIDiagramControl.X3DiagramCanvasHelper;
			}
			return null;
		}
	}

	private bool GraphProgrammingDocument => ((X3VIDocument)DesignerEditControl.GetDesigner((DependencyObject)(object)this).DocumentEditor.EditorInfo.Document).IsGraphProgrammingDocument;

	public override ReparentingStyle ReparentingStyle => base.ReparentingStyle;

	public X3DiagramCanvas()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += X3DiagramCanvas_Loaded;
	}

	private void X3DiagramCanvas_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= X3DiagramCanvas_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	public override bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return base.CanAddChildren(infos);
	}

	public override bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return base.CanRemoveChildren(infos);
	}

	public override void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		using (IActiveTransaction transaction = X3DiagramCanvasHelper.BeginInnerTransactionIfNecessary(this, "AddChildren"))
		{
			base.AddChildren(infos);
			transaction.CheckNullCommit();
		}
		X3DiagramCanvasHelper.SetReparenting(reparenting: true);
	}

	public override void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		X3DiagramCanvasHelper.RemoveChildren(infos, this, GraphProgrammingDocument);
		base.RemoveChildren(infos);
		X3DiagramCanvasHelper.SetReparenting(reparenting: true);
	}

	public override void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
		base.FinishPlacement(infos);
		X3DiagramCanvasHelper.FinishPlacement();
	}

	public void CanceledTransactionFinishPlacement()
	{
		X3DiagramCanvasHelper.FinishPlacement();
	}

	public override void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		if (X3DiagramCanvasHelper.ShouldRun(this))
		{
			X3DiagramCanvasHelper.UpdatePositions(infos, this, GraphProgrammingDocument);
		}
		else
		{
			base.UpdatePositions(infos);
		}
		X3DiagramCanvasHelper.SetReparenting(reparenting: false);
	}
}
