using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class FlatSequence : Structure
{
	public override NestedDiagramLayout NestedDiagramLayout => NestedDiagramLayout.Horizontal;

	public override IEnumerable<NestedDiagram> VisibleNestedDiagrams => NestedDiagrams;

	public override bool Resizable => true;

	public FlatSequenceDiagram AddFrame(int index)
	{
		FlatSequenceDiagram flatSequenceDiagram = new FlatSequenceDiagram();
		NestedDiagrams.Insert(index, flatSequenceDiagram);
		return flatSequenceDiagram;
	}

	public FlatSequenceDiagram AddFrameBefore(int index)
	{
		FlatSequenceDiagram flatSequenceDiagram = new FlatSequenceDiagram();
		NestedDiagrams.Insert(index, flatSequenceDiagram);
		Left -= flatSequenceDiagram.Width + InnerBorderThickness;
		Width += flatSequenceDiagram.Width + InnerBorderThickness;
		return flatSequenceDiagram;
	}

	[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow", MessageId = "index+1", Justification = "Will never get diagram with that many cases")]
	public FlatSequenceDiagram AddFrameAfter(int index)
	{
		return AddFrame(index + 1);
	}

	public void DeleteFrame(int index)
	{
		NestedDiagrams[index].Delete();
	}

	public void RemoveFrame(int index)
	{
		NestedDiagrams.RemoveAt(index);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public override IBorderNodeGuide GetGuide(BorderNode borderNode)
	{
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		if (borderNode.Relationship == BorderNodeRelationship.AncestorToDescendant && borderNode.Multiplicity == BorderNodeMultiplicity.OneToOne)
		{
			NestedDiagram nestedDiagram = borderNode.PrimaryInnerTerminals.First().Diagram as NestedDiagram;
			Thickness outerBorderThickness = OuterBorderThickness;
			if (IsFirstNestedDiagram(nestedDiagram) && IsLastNestedDiagram(nestedDiagram))
			{
				return new RectangleGuide(new Rect(0.0, 0.0, Width, Height), RectangleSides.All, BorderNodeDocking.None, outerBorderThickness, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return node.Bounds;
				}));
			}
			if (IsFirstNestedDiagram(nestedDiagram))
			{
				outerBorderThickness.Right = 0.0;
				Rect bounds = nestedDiagram.Bounds;
				return new RectangleGuide(new Rect(0.0, 0.0, bounds.Right, Height), RectangleSides.Top | RectangleSides.Left | RectangleSides.Bottom, BorderNodeDocking.None, outerBorderThickness, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return node.Bounds;
				}));
			}
			if (IsLastNestedDiagram(nestedDiagram))
			{
				outerBorderThickness.Left = 0.0;
				Rect bounds2 = nestedDiagram.Bounds;
				double left = bounds2.Left;
				double width = Width;
				Rect bounds3 = nestedDiagram.Bounds;
				return new RectangleGuide(new Rect(left, 0.0, width - bounds3.Left, Height), RectangleSides.Top | RectangleSides.Bottom | RectangleSides.Right, BorderNodeDocking.None, outerBorderThickness, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return node.Bounds;
				}));
			}
			outerBorderThickness.Left = 0.0;
			outerBorderThickness.Right = 0.0;
			Rect bounds4 = nestedDiagram.Bounds;
			return new RectangleGuide(new Rect(bounds4.Left, 0.0, bounds4.Width, Height), RectangleSides.Top | RectangleSides.Bottom, BorderNodeDocking.None, outerBorderThickness, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return node.Bounds;
			}));
		}
		if (borderNode.Relationship == BorderNodeRelationship.SiblingToSibling && borderNode.Multiplicity == BorderNodeMultiplicity.OneToOne)
		{
			IEnumerable<BorderNodeTerminal> primarySiblingTerminals = borderNode.PrimarySiblingTerminals;
			IEnumerable<Diagram> source = primarySiblingTerminals.Select((BorderNodeTerminal t) => t.Diagram);
			IOrderedEnumerable<Diagram> orderedEnumerable = source.OrderBy((Diagram d) => d.Left);
			IEnumerator<Diagram> enumerator = orderedEnumerable.GetEnumerator();
			enumerator.MoveNext();
			Diagram current = enumerator.Current;
			enumerator.MoveNext();
			Diagram current2 = enumerator.Current;
			Rect bounds5 = current.Bounds;
			double right = bounds5.Right;
			Rect bounds6 = current2.Bounds;
			double left2 = bounds6.Left;
			Rect bounds7 = current.Bounds;
			double num = right + (left2 - bounds7.Right) / 2.0 - borderNode.Width / 2.0;
			Rect bounds8 = current.Bounds;
			double top = bounds8.Top;
			double width2 = borderNode.Width;
			Rect bounds9 = current.Bounds;
			return new RectangleGuide(new Rect(num, top, width2, bounds9.Height), RectangleSides.All, BorderNodeDocking.VerticalSplitter, default, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return node.Bounds;
			}));
		}
		return new RectangleGuide(new Rect(0.0, 0.0, Width, Height), RectangleSides.All, BorderNodeDocking.None, OuterBorderThickness, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return node.Bounds;
		}));
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "FlatSequence", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "FlatSequenceDiagrams", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NestedDiagrams", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNodes", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "FlatSequenceTunnel", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "FlatSequenceDiagram", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(NestedDiagrams.Count > 0, "invalid NestedDiagrams.Count; cannot have 0 diagrams in a flat sequence");
		foreach (BorderNode borderNode in BorderNodes)
		{
			context.Assert(borderNode is FlatSequenceTunnel, "invalid BorderNode; FlatSequence.BorderNodes must derive from FlatSequenceTunnel");
			context.Assert(borderNode.Terminals.Count == 2, "invalid BorderNode, doesn't have two terminals");
			if (Parent is Diagram)
			{
				context.Assert((borderNode.Relationship == BorderNodeRelationship.AncestorToDescendant && borderNode.PrimaryOuterTerminal.Diagram == Diagram && NestedDiagrams.Contains((NestedDiagram)borderNode.PrimaryInnerTerminals.First().Diagram)) || (borderNode.Relationship == BorderNodeRelationship.SiblingToSibling && NestedDiagrams.Contains((NestedDiagram)borderNode.PrimarySiblingTerminals.First().Diagram) && NestedDiagrams.Contains((NestedDiagram)borderNode.PrimarySiblingTerminals.Last().Diagram) && borderNode.PrimarySiblingTerminals.First().Diagram != borderNode.PrimarySiblingTerminals.Last().Diagram), "invalid BorderNode, FlatSequence.BorderNodes[*].Terminals must be in the FlatSequence and a FlatSequenceDiagram or in two different FlatSequenceDiagrams");
			}
		}
		return base.CheckModel(context);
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
			double width = Width;
			Thickness outerBorderThickness = OuterBorderThickness;
			double right = outerBorderThickness.Right;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			context.Assert(width == right + outerBorderThickness2.Left + InnerBorderThickness * (double)(NestedDiagrams.Count - 1) + NestedDiagrams.Sum((NestedDiagram d) => d.Width), "invalid width");
			IOrderedEnumerable<NestedDiagram> source = NestedDiagrams.OrderBy((NestedDiagram d) => d.Height);
			context.Assert(source.First().Height == source.Last().Height, "inconsistent diagram heights");
			double height = Height;
			Thickness outerBorderThickness3 = OuterBorderThickness;
			double top = outerBorderThickness3.Top;
			Thickness outerBorderThickness4 = OuterBorderThickness;
			context.Assert(height == top + outerBorderThickness4.Bottom + NestedDiagrams[0].Height, "invalid height");
		}
		return base.CheckView(context);
	}

	public override void EnsureView()
	{
		base.EnsureView();
		RelayoutFlatSequenceNestedDiagrams();
	}

	internal void RelayoutFlatSequenceNestedDiagrams()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Thickness outerBorderThickness = OuterBorderThickness;
		double num = outerBorderThickness.Left;
		foreach (NestedDiagram nestedDiagram in NestedDiagrams)
		{
			nestedDiagram.Left = num;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			nestedDiagram.Top = outerBorderThickness2.Top;
			double height = Height;
			Thickness outerBorderThickness3 = OuterBorderThickness;
			double top = outerBorderThickness3.Top;
			Thickness outerBorderThickness4 = OuterBorderThickness;
			nestedDiagram.Height = Math.Max(height - (top + outerBorderThickness4.Bottom), 0.0);
			num += nestedDiagram.Width + InnerBorderThickness;
		}
		double num2 = num - InnerBorderThickness;
		Thickness outerBorderThickness5 = OuterBorderThickness;
		num = num2 + outerBorderThickness5.Right;
		Width = num;
	}

	public override Tunnel MakeDefaultTunnel(Diagram startDiagram, Diagram endDiagram, Wire wire)
	{
		return MakeTunnel<FlatSequenceTunnel>(startDiagram, endDiagram);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitFlatSequence(this);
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
}
