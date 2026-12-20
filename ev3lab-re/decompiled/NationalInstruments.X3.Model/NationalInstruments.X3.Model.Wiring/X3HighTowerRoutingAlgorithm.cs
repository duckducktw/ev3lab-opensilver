using System.Collections.Generic;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.WireRouting.HighTowerRouting;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Wiring;

public class X3HighTowerRoutingAlgorithm : HightowerRoutingAlgorithm, IWireRoutingAlgorithm
{
	private int _numberOfEscapePointsFromInitialLine = 5;

	private X3HighTowerRouter X3Router => AutoRouter as X3HighTowerRouter;

	public override void GenerateEscapePointsOnInitialLine(SeedPoint seedPoint, LineListType direction, SeedPointInfo goals, int penalty, RoutingLineSegment line, int lineIndex, bool source)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		if (!X3Router.TopBottomWiring)
		{
			base.GenerateEscapePointsOnInitialLine(seedPoint, direction, goals, penalty, line, lineIndex, source);
			return;
		}
		bool withinSegmentLimits = false;
		Point point = line.GenerationPoint;
		_ = AutoRouter.StartWire.OriginalWire;
		if (direction == LineListType.DestinationVertical || direction == LineListType.SourceVertical)
		{
			for (int i = 0; i < _numberOfEscapePointsFromInitialLine; i++)
			{
				point.Y += (double)(AutoRouter.Options.WireVerticalCushion * 2);
				point = AdjustEscapePoint(line, point, floor: false, useBackCrossings: false, ref withinSegmentLimits);
				if (withinSegmentLimits && AutoRouter.Purpose != WireRoutingPurpose.PreviewToggle)
				{
					InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, 0, penalty, 0);
				}
			}
			if (AutoRouter.StartDiagram != AutoRouter.EndDiagram)
			{
				base.GenerateEscapePointsOnInitialLine(seedPoint, direction, goals, penalty, line, lineIndex, source);
			}
			return;
		}
		base.GenerateEscapePointsOnInitialLine(seedPoint, direction, goals, penalty, line, lineIndex, source);
		point.X -= 25.0;
		point = AdjustEscapePoint(line, point, floor: false, useBackCrossings: false, ref withinSegmentLimits);
		if (withinSegmentLimits && AutoRouter.Purpose != WireRoutingPurpose.PreviewToggle)
		{
			InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, 0, penalty, -2);
		}
		point.X += 50.0;
		point = AdjustEscapePoint(line, point, floor: false, useBackCrossings: false, ref withinSegmentLimits);
		if (withinSegmentLimits && AutoRouter.Purpose != WireRoutingPurpose.PreviewToggle)
		{
			InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, 0, penalty, -2);
		}
	}

	protected override void InsertWireObstacles(Wire wire, Point offset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!X3Router.TopBottomWiring)
		{
			base.InsertWireObstacles(wire, offset);
		}
		else if (wire == AutoRouter.StartWire.OriginalWire)
		{
			IEnumerable<WireSegment> nonObstructingSegments = ((wire.SourceTerminal != null) ? wire.SourceTerminal.Joint : null)?.GetSegments();
			Obstacles.Insert(wire, offset, joints: true, segments: false, checkOverlap: false, nonObstructingSegments);
			Obstacles.Insert(wire, offset, joints: false, segments: true, checkOverlap: false, nonObstructingSegments);
		}
		else
		{
			base.InsertWireObstacles(wire, offset);
		}
	}

	protected override void InsertStructureObstacles(Structure structure, Diagram structureDiagram, Point offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = structure.Bounds;
		bounds.X += offset.X;
		bounds.Y += offset.Y;
		int blockHorizontalCushion = AutoRouter.Options.BlockHorizontalCushion;
		int blockVerticalCushion = AutoRouter.Options.BlockVerticalCushion;
		double left = bounds.Left;
		double top = bounds.Top;
		double width = bounds.Width;
		Thickness outerBorderThickness = structure.OuterBorderThickness;
		Rect rectangle = new Rect(left, top, width, outerBorderThickness.Top + structure.InnerBorderThickness);
		double left2 = bounds.Left;
		double top2 = bounds.Top;
		Thickness outerBorderThickness2 = structure.OuterBorderThickness;
		Rect rectangle2 = new Rect(left2, top2, outerBorderThickness2.Left + structure.InnerBorderThickness, bounds.Height + 40.0);
		double right = bounds.Right;
		double top3 = bounds.Top;
		Thickness outerBorderThickness3 = structure.OuterBorderThickness;
		Rect rectangle3 = new Rect(right, top3, outerBorderThickness3.Right + structure.InnerBorderThickness, bounds.Height + 40.0);
		double left3 = bounds.Left;
		double bottom = bounds.Bottom;
		double width2 = bounds.Width;
		Thickness outerBorderThickness4 = structure.OuterBorderThickness;
		Rect val = new Rect(left3, bottom, width2, outerBorderThickness4.Bottom + structure.InnerBorderThickness + 40.0);
		Obstacles.Insert(rectangle, blockHorizontalCushion, blockVerticalCushion, TunnelableWeight.Opaque, reversed: false);
		Obstacles.Insert(rectangle2, blockHorizontalCushion, blockVerticalCushion, TunnelableWeight.Opaque, reversed: false);
		Obstacles.Insert(rectangle3, blockHorizontalCushion, blockVerticalCushion, TunnelableWeight.Opaque, reversed: false);
		Obstacles.Insert(val, 0, 0, TunnelableWeight.Translucent, reversed: false);
		CalculateDiagramBounds(val, force: false);
	}

	public override Point AdjustSeedPointOverlapWithObstacle(Point mainSeedPoint)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		Point val = mainSeedPoint;
		List<FaceList> list = new List<FaceList>();
		list.Add(FaceList.Left);
		list.Add(FaceList.Right);
		list.Add(FaceList.Top);
		list.Add(FaceList.Bottom);
		for (int i = 0; i < 4; i++)
		{
			bool floor = true;
			if (i == 1 || i == 3)
			{
				floor = false;
			}
			Point val2 = Obstacles.AdjustPointIfOverlapWithObstacle(val, list[i], floor, iterateAllObstacles: true);
			if (val2 != val)
			{
				num++;
				mainSeedPoint = val2;
				break;
			}
		}
		return mainSeedPoint;
	}

	protected override Point AdjustSeedPointOverlapWithObstacle(Point mainSeedPoint, Terminal terminal)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = null;
		if (terminal is WireableTerminal)
		{
			wireableTerminal = (WireableTerminal)terminal;
		}
		else if (terminal is WireTerminal)
		{
			WireTerminal wireTerminal = terminal as WireTerminal;
			X3Log.DebugLog.Assert(wireTerminal.ConnectedWireableTerminal != null, "Warning: wireTerminal.ConnectedWireableTerminal == null in AdjustSeedPointOverlapWithObstacle");
			wireableTerminal = wireTerminal.ConnectedWireableTerminal;
		}
		FaceList faceListType = FaceList.Left;
		bool floor = true;
		switch (wireableTerminal.Side)
		{
		case TerminalSide.Left:
			faceListType = FaceList.Left;
			break;
		case TerminalSide.Right:
			faceListType = FaceList.Right;
			floor = false;
			break;
		case TerminalSide.Top:
			faceListType = FaceList.Top;
			break;
		case TerminalSide.Bottom:
			faceListType = FaceList.Bottom;
			floor = false;
			break;
		}
		mainSeedPoint = Obstacles.AdjustPointIfOverlapWithObstacle(mainSeedPoint, faceListType, floor, iterateAllObstacles: true);
		return mainSeedPoint;
	}
}
