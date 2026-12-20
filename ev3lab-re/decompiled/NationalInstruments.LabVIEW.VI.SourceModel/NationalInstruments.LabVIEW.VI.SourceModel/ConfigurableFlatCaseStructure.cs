using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableFlatCaseStructure : ConfigurableCaseStructure, ISlaveSequenceTerminals
{
	public override NestedDiagramLayout NestedDiagramLayout => NestedDiagramLayout.Vertical;

	public override IEnumerable<NestedDiagram> VisibleNestedDiagrams => NestedDiagrams;

	public override NestedDiagram PrimaryNestedDiagram => NestedDiagrams.FirstOrDefault();

	public override CaseDiagram SelectedCase
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ConfigurableFlatCaseStructure()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		MinimumSize = new Size(120.0, 200.0);
		Size minimumSize = MinimumSize;
		Width = minimumSize.Width;
		Size minimumSize2 = MinimumSize;
		Height = minimumSize2.Height;
		OuterBorderThickness = new Thickness(10.0, 4.0, 10.0, 4.0);
	}

	internal override void ValidateSelectedCase()
	{
	}

	public override bool CheckView(ValidationContext context)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		if (NestedDiagrams.Count > 0 && context.State != ValidationState.PreCommit)
		{
			double height = Height;
			Thickness outerBorderThickness = OuterBorderThickness;
			double bottom = outerBorderThickness.Bottom;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			context.Assert(height == bottom + outerBorderThickness2.Top + InnerBorderThickness * (double)(NestedDiagrams.Count - 1) + NestedDiagrams.Sum((NestedDiagram d) => d.Height), "invalid height");
			IOrderedEnumerable<NestedDiagram> source = NestedDiagrams.OrderBy((NestedDiagram d) => d.Width);
			context.Assert(source.First().Width == source.Last().Width, "inconsistent diagram widths");
			double width = Width;
			Thickness outerBorderThickness3 = OuterBorderThickness;
			double left = outerBorderThickness3.Left;
			Thickness outerBorderThickness4 = OuterBorderThickness;
			context.Assert(width == left + outerBorderThickness4.Right + NestedDiagrams[0].Width, "invalid width");
		}
		return base.CheckView(context);
	}

	public override void EnsureView()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		CoreEnsureView();
		Thickness outerBorderThickness = OuterBorderThickness;
		double num = outerBorderThickness.Top;
		foreach (NestedDiagram nestedDiagram in NestedDiagrams)
		{
			nestedDiagram.Top = num;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			nestedDiagram.Left = outerBorderThickness2.Left;
			double width = Width;
			Thickness outerBorderThickness3 = OuterBorderThickness;
			double left = outerBorderThickness3.Left;
			Thickness outerBorderThickness4 = OuterBorderThickness;
			nestedDiagram.Width = width - (left + outerBorderThickness4.Right);
			num += nestedDiagram.Height + InnerBorderThickness;
		}
		double num2 = num - InnerBorderThickness;
		Thickness outerBorderThickness5 = OuterBorderThickness;
		num = num2 + outerBorderThickness5.Bottom;
		Height = num;
	}

	public void SnapSequenceNodesToCenter()
	{
		foreach (NestedDiagram nestedDiagram in NestedDiagrams)
		{
			((ConfigurableCaseDiagram)nestedDiagram).SnapSequenceNodesToCenter();
		}
	}

	public override void KeepSequenceTerminalsInLine()
	{
		SlaveSequenceLineBetweenFrames();
		base.KeepSequenceTerminalsInLine();
	}

	public void SlaveSequenceLineBetweenFrames()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = NestedDiagrams[0].Bounds;
		double bottom = bounds.Bottom;
		Rect bounds2 = NestedDiagrams[1].Bounds;
		int num = Convert.ToInt32(bottom + bounds2.Top) / 2;
		Point val = this.TransformPoint(new Point(0.0, (double)num), Diagram);
		double y = val.Y;
		PairedConfigurableMethodCall pairedConfigurableMethodCall = PairedConfigurableMethodCall;
		double num2 = PairedConfigurableMethodCall.Top + y;
		Point point = PairedConfigurableMethodCall.SequenceInTerminal.HotspotDiagramPoint.Point;
		SetPairedTopKeepingAwayFromTopAndBottom(pairedConfigurableMethodCall, num2 - point.Y);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableFlatCaseStructure(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public override NodeTerminal GetMasterSequenceTerminal(Node n)
	{
		if (n is SequenceNode)
		{
			ConfigurableCaseDiagram configurableCaseDiagram = (ConfigurableCaseDiagram)n.Diagram;
			if (configurableCaseDiagram.LeftSequenceNode != null)
			{
				return configurableCaseDiagram.LeftSequenceNode.SequenceTerminal;
			}
			return null;
		}
		return base.GetMasterSequenceTerminal(n);
	}
}
