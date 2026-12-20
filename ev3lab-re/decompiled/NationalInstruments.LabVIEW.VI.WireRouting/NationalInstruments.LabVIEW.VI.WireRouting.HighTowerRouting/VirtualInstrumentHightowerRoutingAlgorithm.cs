using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.WireRouting.HighTowerRouting;

namespace NationalInstruments.LabVIEW.VI.WireRouting.HighTowerRouting;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IWireRoutingAlgorithm))]
[WiringMetadata("VirtualInstrumentManhattanRoutingAlgorithm", 1)]
public class VirtualInstrumentHightowerRoutingAlgorithm : HightowerRoutingAlgorithm, IWireRoutingAlgorithm
{
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override void EvaluateStructBounds(Structure structure, List<Rect> bounds, Diagram diagram)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		if (structure is CaseStructure)
		{
			CaseStructure caseStructure = structure as CaseStructure;
			Rect bounds2 = caseStructure.Bounds;
			Rect userSelectorRect = caseStructure.UserSelectorRect;
			userSelectorRect.X += bounds2.X;
			userSelectorRect.Y += bounds2.Y;
			bounds.Add(userSelectorRect);
			bounds.Add(bounds2);
		}
		else if (structure is FlatSequence)
		{
			FlatSequence flatSequence = structure as FlatSequence;
			IList<NestedDiagram> nestedDiagrams = flatSequence.NestedDiagrams;
			Rect item = default;
			foreach (NestedDiagram item2 in nestedDiagrams)
			{
				Rect bounds3 = item2.Bounds;
				double x = bounds3.X;
				Rect bounds4 = flatSequence.Bounds;
				bounds3.X = x + (bounds4.X - structure.InnerBorderThickness);
				double y = bounds3.Y;
				Rect bounds5 = flatSequence.Bounds;
				double y2 = bounds5.Y;
				Thickness outerBorderThickness = structure.OuterBorderThickness;
				bounds3.Y = y + (y2 - outerBorderThickness.Bottom);
				bounds3.Width += 2.0 * structure.InnerBorderThickness;
				double height = bounds3.Height;
				Thickness outerBorderThickness2 = structure.OuterBorderThickness;
				bounds3.Height = height + 2.0 * outerBorderThickness2.Bottom;
				if (item2 != diagram)
				{
					bounds.Add(bounds3);
				}
				else
				{
					item = bounds3;
				}
			}
			bounds.Add(item);
		}
		else
		{
			base.EvaluateStructBounds(structure, bounds, diagram);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Modeling.Diagram>", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override void InsertSequentialStructureBounds(Structure structure, List<Diagram> pathOfDiagrams, int i, Point offset)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Diagram diagram = pathOfDiagrams[i];
		if (!(structure is FlatSequence flatSequence))
		{
			return;
		}
		new List<Diagram>();
		IList<NestedDiagram> nestedDiagrams = flatSequence.NestedDiagrams;
		double x = offset.X;
		Rect bounds = diagram.Bounds;
		offset.X = x - bounds.X;
		double y = offset.Y;
		Rect bounds2 = diagram.Bounds;
		offset.Y = y - bounds2.Y;
		double num = double.MinValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MaxValue;
		foreach (NestedDiagram item in nestedDiagrams)
		{
			bool flag = false;
			foreach (Diagram pathOfDiagram in pathOfDiagrams)
			{
				if (pathOfDiagram == item)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Rect bounds3 = item.Bounds;
				num3 = Math.Min(num3, bounds3.X);
				num4 = Math.Min(num4, bounds3.Y);
				num2 = Math.Max(num2, bounds3.X + bounds3.Width);
				num = Math.Max(num, bounds3.Y + bounds3.Height);
			}
		}
		Rect val = new Rect(num3 + offset.X, num4 + offset.Y, num2 - num3, num - num4);
		Obstacles.Insert(val, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, reversed: true);
		CalculateDiagramBounds(val, force: false);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public override Point GetAdjustedOffsetforStructure(Point offset, Structure structure, Diagram diagram)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (structure is FlatSequence)
		{
			double x = offset.X;
			Rect bounds = diagram.Bounds;
			offset.X = x - bounds.X;
			double y = offset.Y;
			Rect bounds2 = diagram.Bounds;
			offset.Y = y - bounds2.Y;
			return offset;
		}
		return base.GetAdjustedOffsetforStructure(offset, structure, diagram);
	}
}
