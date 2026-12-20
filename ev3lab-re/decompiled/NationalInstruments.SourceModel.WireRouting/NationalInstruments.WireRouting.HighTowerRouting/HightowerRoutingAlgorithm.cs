using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IWireRoutingAlgorithm))]
[WiringMetadata("PlatformFrameworkManhattanRoutingAlgorithm", 0)]
public class HightowerRoutingAlgorithm : IWireRoutingAlgorithm
{
	private bool _selectSourceEscapePoint = true;

	private int _numberOfRoutesFound;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	internal int SessionId;

	private List<Point> _routedBendPoints = new List<Point>();

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal BackgroundWorker Worker { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private string Name { get; set; }

	public Obstacles Obstacles { get; private set; }

	public HightowerRouter AutoRouter { get; private set; }

	internal List<RoutingLineSegment>[] RoutingLineSegments { get; set; }

	internal PriorityEscapeQ SourceEscapeQ { get; private set; }

	internal PriorityEscapeQ DestinationEscapeQ { get; private set; }

	private double CalculatedDiagramBoundsLeft { get; set; }

	private double CalculatedDiagramBoundsTop { get; set; }

	private double CalculatedDiagramBoundsRight { get; set; }

	private double CalculatedDiagramBoundsBottom { get; set; }

	internal SeedPointInfo SourceSeedPointInfo { get; set; }

	internal SeedPointInfo DestinationSeedPointInfo { get; set; }

	public HightowerRoutingAlgorithm()
	{
		Name = "DiagramSDKRoutingAlgorithm";
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void InitializeAlgorithm(IWireAutoRouter autoRouter)
	{
		HightowerRouter autoRouter2 = (HightowerRouter)autoRouter;
		AutoRouter = autoRouter2;
		if (RoutingLineSegments == null)
		{
			RoutingLineSegments = new List<RoutingLineSegment>[4];
		}
		int num = 0;
		if (AutoRouter.ReUseSourceRoutingLines && SourceEscapeQ != null)
		{
			num = 2;
		}
		else
		{
			SourceEscapeQ = new PriorityEscapeQ();
			AutoRouter.ReUseSourceRoutingLines = false;
		}
		for (int i = num; i < 4; i++)
		{
			RoutingLineSegments[i] = new List<RoutingLineSegment>();
		}
		DestinationEscapeQ = new PriorityEscapeQ();
	}

	internal void EvaluateObstacles()
	{
		if (Obstacles == null)
		{
			Obstacles = new Obstacles(AutoRouter);
			AutoRouter.ObstaclesEvaluated = false;
		}
		if (!AutoRouter.ObstaclesEvaluated)
		{
			EvaluateObstaclesfromStartToEndDiagram();
			AutoRouter.ObstaclesEvaluated = true;
		}
		else
		{
			InsertDiagramBounds(AutoRouter.StartWire.Diagram);
			Obstacles.FilterFaces(!AutoRouter.ObstaclesEvaluated);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "diagram", Justification = "TODO")]
	private void InsertDiagramBounds(Diagram diagram)
	{
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		Diagram rootDiagram = AutoRouter.StartDiagram.RootDiagram;
		if (!AutoRouter.ObstaclesEvaluated)
		{
			double calculatedDiagramBoundsLeft = CalculatedDiagramBoundsLeft;
			Point startPoint = AutoRouter.StartPoint;
			CalculatedDiagramBoundsLeft = Math.Min(calculatedDiagramBoundsLeft, startPoint.X);
			double calculatedDiagramBoundsRight = CalculatedDiagramBoundsRight;
			Point startPoint2 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsRight = Math.Max(calculatedDiagramBoundsRight, startPoint2.X);
			double calculatedDiagramBoundsBottom = CalculatedDiagramBoundsBottom;
			Point startPoint3 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsBottom = Math.Max(calculatedDiagramBoundsBottom, startPoint3.Y);
			double calculatedDiagramBoundsTop = CalculatedDiagramBoundsTop;
			Point startPoint4 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsTop = Math.Min(calculatedDiagramBoundsTop, startPoint4.Y);
			double calculatedDiagramBoundsLeft2 = CalculatedDiagramBoundsLeft;
			Point endPoint = AutoRouter.EndPoint;
			CalculatedDiagramBoundsLeft = Math.Min(calculatedDiagramBoundsLeft2, endPoint.X);
			double calculatedDiagramBoundsRight2 = CalculatedDiagramBoundsRight;
			Point endPoint2 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsRight = Math.Max(calculatedDiagramBoundsRight2, endPoint2.X);
			double calculatedDiagramBoundsBottom2 = CalculatedDiagramBoundsBottom;
			Point endPoint3 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsBottom = Math.Max(calculatedDiagramBoundsBottom2, endPoint3.Y);
			double calculatedDiagramBoundsTop2 = CalculatedDiagramBoundsTop;
			Point endPoint4 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsTop = Math.Min(calculatedDiagramBoundsTop2, endPoint4.Y);
			GrowOutermostBounds(rootDiagram);
			Rect r = new Rect(CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsTop, CalculatedDiagramBoundsRight - CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsBottom - CalculatedDiagramBoundsTop);
			Obstacles.Insert(r, rootDiagram.Identifier);
		}
		else
		{
			double x = Obstacles.LeftFaces.First().X;
			Point startPoint5 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsLeft = Math.Min(x, startPoint5.X);
			double x2 = Obstacles.RightFaces.Last().X;
			Point startPoint6 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsRight = Math.Max(x2, startPoint6.X);
			double y = Obstacles.BottomFaces.Last().Y;
			Point startPoint7 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsBottom = Math.Max(y, startPoint7.Y);
			double y2 = Obstacles.TopFaces.First().Y;
			Point startPoint8 = AutoRouter.StartPoint;
			CalculatedDiagramBoundsTop = Math.Min(y2, startPoint8.Y);
			double x3 = Obstacles.LeftFaces.First().X;
			Point endPoint5 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsLeft = Math.Min(x3, endPoint5.X);
			double x4 = Obstacles.RightFaces.Last().X;
			Point endPoint6 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsRight = Math.Max(x4, endPoint6.X);
			double y3 = Obstacles.BottomFaces.Last().Y;
			Point endPoint7 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsBottom = Math.Max(y3, endPoint7.Y);
			double y4 = Obstacles.TopFaces.First().Y;
			Point endPoint8 = AutoRouter.EndPoint;
			CalculatedDiagramBoundsTop = Math.Min(y4, endPoint8.Y);
			GrowOutermostBounds(rootDiagram);
			Obstacles.LeftFaces[Obstacles.LeftFaces.Count - 1].UpdateFaceWithCoordinates(CalculatedDiagramBoundsRight, CalculatedDiagramBoundsTop, CalculatedDiagramBoundsBottom);
			Obstacles.RightFaces[0].UpdateFaceWithCoordinates(CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsTop, CalculatedDiagramBoundsBottom);
			Obstacles.TopFaces[Obstacles.TopFaces.Count - 1].UpdateFaceWithCoordinates(CalculatedDiagramBoundsBottom, CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsRight);
			Obstacles.BottomFaces[0].UpdateFaceWithCoordinates(CalculatedDiagramBoundsTop, CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsRight);
		}
		Rect endBoundsRectangle = new Rect(CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsTop, CalculatedDiagramBoundsRight - CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsBottom - CalculatedDiagramBoundsTop);
		SourceEscapeQ.ReCalculatePriority(AutoRouter, endBoundsRectangle);
	}

	private void GrowOutermostBounds(Diagram rootDiagram)
	{
		if (AutoRouter.StartDiagram == rootDiagram || AutoRouter.EndDiagram == rootDiagram)
		{
			CalculatedDiagramBoundsLeft -= AutoRouter.Options.OuterBoundsCushion;
			CalculatedDiagramBoundsTop -= AutoRouter.Options.OuterBoundsCushion;
			CalculatedDiagramBoundsRight += AutoRouter.Options.OuterBoundsCushion;
			CalculatedDiagramBoundsBottom += AutoRouter.Options.OuterBoundsCushion;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal virtual void EvaluateObstaclesfromStartToEndDiagram()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		Obstacles.Clear();
		CalculatedDiagramBoundsLeft = double.MaxValue;
		CalculatedDiagramBoundsRight = double.MinValue;
		CalculatedDiagramBoundsTop = double.MaxValue;
		CalculatedDiagramBoundsBottom = double.MinValue;
		List<Diagram> pathToDiagram = AutoRouter.StartDiagram.GetPathToDiagram(AutoRouter.EndDiagram);
		Diagram rootDiagram = AutoRouter.StartDiagram.RootDiagram;
		Structure structure = null;
		for (int i = 0; i < pathToDiagram.Count; i++)
		{
			Diagram diagram = pathToDiagram[i];
			Structure structure2 = structure;
			NestedDiagram nestedDiagram = diagram as NestedDiagram;
			structure = nestedDiagram?.Structure;
			Structure structure3 = null;
			if (i < Enumerable.Count(pathToDiagram) - 1 && !pathToDiagram[i + 1].IsAncestorOf(diagram))
			{
				structure3 = ((NestedDiagram)pathToDiagram[i + 1]).Structure;
			}
			Point offset = diagram.TransformPoint(default, rootDiagram);
			if (structure != null)
			{
				Point adjustedOffsetforStructure = GetAdjustedOffsetforStructure(offset, structure, diagram);
				foreach (BorderNode borderNode in structure.BorderNodes)
				{
					Obstacles.Insert(borderNode, adjustedOffsetforStructure);
					CalculateDiagramBounds(borderNode, adjustedOffsetforStructure);
				}
			}
			if (nestedDiagram != null)
			{
				Obstacles.InsertTunnelOpenings(nestedDiagram, offset);
			}
			foreach (Node node in diagram.Nodes)
			{
				if (node != structure3 && node != structure2)
				{
					Rect r = ((node is Structure structure4) ? Obstacles.Insert(structure4, offset) : Obstacles.Insert(node, offset));
					CalculateDiagramBounds(r, force: false);
					continue;
				}
				Structure ownerStructure = (Structure)node;
				Diagram structureDiagram = ((node != structure3) ? pathToDiagram[i - 1] : pathToDiagram[i + 1]);
				InsertStructureObstacles(ownerStructure, structureDiagram, offset);
				CalculateDiagramBounds(node, offset);
			}
			if (structure != null && structure == structure3 && structure != structure2)
			{
				InsertSequentialStructureBounds(structure, pathToDiagram, i, offset);
				double x = offset.X;
				Rect bounds = diagram.Bounds;
				double num = x - bounds.X;
				Rect bounds2 = structure.Bounds;
				double num2 = num - bounds2.X;
				double y = offset.Y;
				Rect bounds3 = diagram.Bounds;
				double num3 = y - bounds3.Y;
				Rect bounds4 = structure.Bounds;
				Point offset2 = new Point(num2, num3 - bounds4.Y);
				CalculateDiagramBounds((Node)structure, offset2);
			}
			foreach (Wire wire in diagram.Wires)
			{
				CalculateDiagramBounds(wire, offset);
				InsertWireObstacles(wire, offset);
			}
		}
		Structure structure5 = null;
		if (pathToDiagram.Count > 1)
		{
			int count = pathToDiagram.Count;
			if (pathToDiagram[0].IsAncestorOf(pathToDiagram[1]) && pathToDiagram[0] != rootDiagram)
			{
				structure5 = (Structure)pathToDiagram[0].Parent;
			}
			else if (pathToDiagram[count - 1].IsAncestorOf(pathToDiagram[count - 2]) && pathToDiagram[count - 1] != rootDiagram)
			{
				structure5 = (Structure)pathToDiagram[count - 1].Parent;
			}
		}
		else if (pathToDiagram.Count == 1 && pathToDiagram[0] != rootDiagram)
		{
			structure5 = (Structure)pathToDiagram[0].Parent;
		}
		if (structure5 != null)
		{
			Rect innerStructureBounds = GetInnerStructureBounds(structure5, rootDiagram);
			Obstacles.Insert(innerStructureBounds, 1, 1, TunnelableWeight.Opaque, reversed: true);
			CalculateDiagramBounds(innerStructureBounds, force: true);
		}
		InsertDiagramBounds(AutoRouter.StartWire.Diagram);
		Obstacles.BackupFaces();
	}

	protected virtual void InsertStructureObstacles(Structure ownerStructure, Diagram structureDiagram, Point offset)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		List<Rect> bounds = new List<Rect>();
		EvaluateStructBounds(ownerStructure, bounds, structureDiagram);
		Obstacles.InsertStructureBorderObstacles(bounds, ownerStructure.OuterBorderThickness, offset, ownerStructure.Identifier);
	}

	protected virtual void InsertWireObstacles(Wire wire, Point offset)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = wire.Identifier == AutoRouter.StartWire.Identifier;
		bool flag2 = flag || (AutoRouter.EndWire != null && wire.Identifier == AutoRouter.EndWire.Identifier);
		if (!flag2)
		{
			Obstacles.Insert(wire, offset, joints: true, segments: false, flag2, null);
		}
		if (!flag)
		{
			Obstacles.Insert(wire, offset, joints: false, segments: true, flag2, null);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Rect GetInnerStructureBounds(Structure owner, Diagram rootDiagram)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Point val = owner.Diagram.TransformPoint(default, rootDiagram);
		Rect bounds = owner.Bounds;
		Thickness outerBorderThickness = owner.OuterBorderThickness;
		bounds.X += val.X + outerBorderThickness.Left;
		bounds.Y += val.Y + outerBorderThickness.Top;
		bounds.Width -= outerBorderThickness.Right;
		bounds.Height -= outerBorderThickness.Bottom;
		return bounds;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Offsetfor", Justification = "TODO")]
	public virtual Point GetAdjustedOffsetforStructure(Point offset, Structure owner, Diagram diagram)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		double x = offset.X;
		Rect bounds = diagram.Bounds;
		double num = x - bounds.X;
		double y = offset.Y;
		Rect bounds2 = diagram.Bounds;
		return new Point(num, y - bounds2.Y);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "i", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public virtual void InsertSequentialStructureBounds(Structure owner, List<Diagram> pathOfDiagrams, int i, Point offset)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public virtual void EvaluateStructBounds(Structure structure, List<Rect> bounds, Diagram diagram)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		bounds.Add(structure.Bounds);
	}

	private void CalculateDiagramBounds(Node node, Point offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CalculateDiagramBounds(node.Bounds, offset);
	}

	private void CalculateDiagramBounds(BorderNode node, Point offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CalculateDiagramBounds(node.Bounds, offset);
	}

	private void CalculateDiagramBounds(Rect r, Point offset)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		r.X += offset.X;
		r.Y += offset.Y;
		CalculateDiagramBounds(r, force: false);
	}

	private void CalculateDiagramBounds(Wire wire, Point offset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		double calculatedDiagramBoundsLeft = CalculatedDiagramBoundsLeft;
		double x = offset.X;
		Rect bounds = wire.Bounds;
		CalculatedDiagramBoundsLeft = Math.Min(calculatedDiagramBoundsLeft, x + bounds.Left);
		double calculatedDiagramBoundsRight = CalculatedDiagramBoundsRight;
		double x2 = offset.X;
		Rect bounds2 = wire.Bounds;
		CalculatedDiagramBoundsRight = Math.Max(calculatedDiagramBoundsRight, x2 + bounds2.Right);
		double calculatedDiagramBoundsTop = CalculatedDiagramBoundsTop;
		double y = offset.Y;
		Rect bounds3 = wire.Bounds;
		CalculatedDiagramBoundsTop = Math.Min(calculatedDiagramBoundsTop, y + bounds3.Top);
		double calculatedDiagramBoundsBottom = CalculatedDiagramBoundsBottom;
		double y2 = offset.Y;
		Rect bounds4 = wire.Bounds;
		CalculatedDiagramBoundsBottom = Math.Max(calculatedDiagramBoundsBottom, y2 + bounds4.Bottom);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	public void CalculateDiagramBounds(Rect r, bool force)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (force)
		{
			Point startPoint = AutoRouter.StartPoint;
			double x = startPoint.X;
			Point endPoint = AutoRouter.EndPoint;
			double val = Math.Min(x, endPoint.X);
			Point startPoint2 = AutoRouter.StartPoint;
			double x2 = startPoint2.X;
			Point endPoint2 = AutoRouter.EndPoint;
			double val2 = Math.Max(x2, endPoint2.X);
			Point startPoint3 = AutoRouter.StartPoint;
			double y = startPoint3.Y;
			Point endPoint3 = AutoRouter.EndPoint;
			double val3 = Math.Min(y, endPoint3.Y);
			Point startPoint4 = AutoRouter.StartPoint;
			double y2 = startPoint4.Y;
			Point endPoint4 = AutoRouter.EndPoint;
			double val4 = Math.Max(y2, endPoint4.Y);
			CalculatedDiagramBoundsLeft = Math.Min(r.X, val);
			CalculatedDiagramBoundsRight = Math.Max(r.Right, val2);
			CalculatedDiagramBoundsTop = Math.Min(r.Top, val3);
			CalculatedDiagramBoundsBottom = Math.Max(r.Bottom, val4);
		}
		else
		{
			CalculatedDiagramBoundsLeft = Math.Min(r.Left, CalculatedDiagramBoundsLeft);
			CalculatedDiagramBoundsRight = Math.Max(r.Right, CalculatedDiagramBoundsRight);
			CalculatedDiagramBoundsTop = Math.Min(r.Top, CalculatedDiagramBoundsTop);
			CalculatedDiagramBoundsBottom = Math.Max(r.Bottom, CalculatedDiagramBoundsBottom);
		}
	}

	public void RouteWire()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SourceSeedPointInfo = new SeedPointInfo();
		DestinationSeedPointInfo = new SeedPointInfo();
		EvaluateObstacles();
		FindSeedPointAndHintDirections(AutoRouter.StartDiagramOffset, AutoRouter.EndDiagramOffset);
		EnsureSeedPointsWithinBounds();
		EnsureValidityOfMainSeedPointDirection();
		int maxTimeToRun = AutoRouter.Options.MaxTimeToRun;
		CalculateEscapePointsAndRoute(maxTimeToRun);
	}

	private void EnsureSeedPointsWithinBounds()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		double num = Obstacles.RightFaces[0].ConstantCoordinate;
		double num2 = Obstacles.BottomFaces[0].ConstantCoordinate;
		double num3 = Obstacles.LeftFaces[Obstacles.LeftFaces.Count - 1].ConstantCoordinate;
		double num4 = Obstacles.TopFaces[Obstacles.TopFaces.Count - 1].ConstantCoordinate;
		foreach (SeedPoint seedPoint in SourceSeedPointInfo.SeedPoints)
		{
			double val = num;
			Point point = seedPoint.Point;
			num = Math.Min(val, point.X);
			double val2 = num2;
			Point point2 = seedPoint.Point;
			num2 = Math.Min(val2, point2.Y);
			double val3 = num3;
			Point point3 = seedPoint.Point;
			num3 = Math.Max(val3, point3.X);
			double val4 = num4;
			Point point4 = seedPoint.Point;
			num4 = Math.Max(val4, point4.Y);
		}
		foreach (SeedPoint seedPoint2 in DestinationSeedPointInfo.SeedPoints)
		{
			double val5 = num;
			Point point5 = seedPoint2.Point;
			num = Math.Min(val5, point5.X);
			double val6 = num2;
			Point point6 = seedPoint2.Point;
			num2 = Math.Min(val6, point6.Y);
			double val7 = num3;
			Point point7 = seedPoint2.Point;
			num3 = Math.Max(val7, point7.X);
			double val8 = num4;
			Point point8 = seedPoint2.Point;
			num4 = Math.Max(val8, point8.Y);
		}
		Obstacles.LeftFaces[Obstacles.LeftFaces.Count - 1].UpdateFaceWithCoordinates(num3, num2, num4);
		Obstacles.RightFaces[0].UpdateFaceWithCoordinates(num, num2, num4);
		Obstacles.TopFaces[Obstacles.TopFaces.Count - 1].UpdateFaceWithCoordinates(num4, num, num3);
		Obstacles.BottomFaces[0].UpdateFaceWithCoordinates(num2, num, num3);
	}

	private void EnsureValidityOfMainSeedPointDirection()
	{
		SeedPoint value = SourceSeedPointInfo.SeedPoints[0];
		SeedPoint value2 = DestinationSeedPointInfo.SeedPoints[0];
		bool flag = value.Hint == LineListType.InvalidDirection;
		bool flag2 = value2.Hint == LineListType.InvalidDirection;
		if (flag && flag2)
		{
			value.Hint = LineListType.DestinationHorizontal;
			value2.Hint = LineListType.DestinationVertical;
		}
		else if (flag2)
		{
			value2.Hint = SourceSeedPointInfo.SeedPoints[0].Hint.GetOtherList();
		}
		else if (flag)
		{
			value.Hint = DestinationSeedPointInfo.SeedPoints[0].Hint.GetOtherList();
		}
		SourceSeedPointInfo.SeedPoints[0] = value;
		DestinationSeedPointInfo.SeedPoints[0] = value2;
	}

	private void CalculateEscapePointsAndRoute(int time)
	{
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		RoutingLineSegment sourceLineSegment = null;
		RoutingLineSegment destinationLineSegment = null;
		LineListType sourceLineList = LineListType.InvalidDirection;
		LineListType destinationLineList = LineListType.InvalidDirection;
		SeedPointInfo sourceSeedPointInfo = SourceSeedPointInfo;
		SeedPointInfo destinationSeedPointInfo = DestinationSeedPointInfo;
		List<RoutingLineSegment> list = new List<RoutingLineSegment>();
		List<LineListType> list2 = new List<LineListType>();
		for (int i = 0; i < sourceSeedPointInfo.SeedPoints.Count; i++)
		{
			list2.Add((!sourceSeedPointInfo.SeedPoints[i].Hint.IsHorizontalList()) ? LineListType.SourceVertical : LineListType.SourceHorizontal);
			RoutingLineSegment routingLineSegment = new RoutingLineSegment();
			list.Add(routingLineSegment);
			CreateInitialLineSegmentAndEscapePoints(sourceSeedPointInfo.SeedPoints[i], list2[i], destinationSeedPointInfo, (i != 0) ? AutoRouter.Options.AlternateSeedPointPenalty : 0, routingLineSegment, Enumerable.Count(RoutingLineSegments[(int)list2[i]]), source: true);
			RoutingLineSegments[(int)list2[i]].Add(list[i]);
		}
		List<RoutingLineSegment> list3 = new List<RoutingLineSegment>();
		List<LineListType> list4 = new List<LineListType>();
		for (int j = 0; j < destinationSeedPointInfo.SeedPoints.Count; j++)
		{
			list4.Add(destinationSeedPointInfo.SeedPoints[j].Hint.IsHorizontalList() ? LineListType.DestinationHorizontal : LineListType.DestinationVertical);
			RoutingLineSegment routingLineSegment2 = new RoutingLineSegment();
			list3.Add(routingLineSegment2);
			CreateInitialLineSegmentAndEscapePoints(destinationSeedPointInfo.SeedPoints[j], list4[j], sourceSeedPointInfo, (j != 0) ? AutoRouter.Options.AlternateSeedPointPenalty : 0, routingLineSegment2, Enumerable.Count(RoutingLineSegments[(int)list4[j]]), source: false);
			RoutingLineSegments[(int)list4[j]].Add(list3[j]);
		}
		_numberOfRoutesFound = 0;
		bool flag = false;
		double previousScore = 0.0;
		for (int k = 0; k < destinationSeedPointInfo.SeedPoints.Count; k++)
		{
			RoutingLineSegment newLineSegment = list3[k];
			flag = NewLineFormsBetterRoute(newLineSegment, list4[k], flag, ref previousScore, ref sourceLineSegment, ref sourceLineList, ref destinationLineSegment, ref destinationLineList, isRecursiveCall: false) || flag;
		}
		if (Thread.CurrentThread == AutoRouter.BackGroundWorkerThread && AutoRouter.Worker.CancellationPending)
		{
			return;
		}
		bool flag2 = IterateThroughEscapePointQueue(ref sourceLineSegment, ref sourceLineList, ref destinationLineSegment, ref destinationLineList, time, flag, previousScore);
		if (Thread.CurrentThread == AutoRouter.BackGroundWorkerThread && AutoRouter.Worker.CancellationPending)
		{
			return;
		}
		if (flag2)
		{
			SetRouterFromIntersectingLines(sourceSeedPointInfo.HotPoint, sourceLineSegment, sourceLineList, destinationSeedPointInfo.HotPoint, destinationLineSegment, destinationLineList, _routedBendPoints);
		}
		else
		{
			SetRouterForDefaultRoute(_routedBendPoints);
		}
		lock (AutoRouter.RoutedBendPointsUpdationLock)
		{
			if (AutoRouter.SessionId == SessionId)
			{
				AutoRouter.RoutedBendPoints.Clear();
				AutoRouter.RoutedBendPoints.AddRange(_routedBendPoints);
			}
		}
	}

	private void SetRouterForDefaultRoute(List<Point> newJointPoints)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		newJointPoints.Clear();
		newJointPoints.Add(AutoRouter.StartPoint);
		if (AutoRouter.EndDirection.IsWireDirectionHorizontal())
		{
			Point endPoint = AutoRouter.EndPoint;
			double x = endPoint.X;
			Point startPoint = AutoRouter.StartPoint;
			newJointPoints.Add(new Point(x, startPoint.Y));
		}
		else
		{
			Point startPoint2 = AutoRouter.StartPoint;
			double x2 = startPoint2.X;
			Point endPoint2 = AutoRouter.EndPoint;
			newJointPoints.Add(new Point(x2, endPoint2.Y));
		}
		newJointPoints.Add(AutoRouter.EndPoint);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sourceHotPoint", Justification = "TODO")]
	private void SetRouterFromIntersectingLines(Point sourceHotPoint, RoutingLineSegment sourceLineSegment, LineListType sourceLineSegmentList, Point destinationHotPoint, RoutingLineSegment destinationLineSegment, LineListType destinationLineSegmentList, List<Point> bendPoints)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		Point val = default;
		bendPoints.Clear();
		if (sourceLineSegmentList.IsHorizontalList())
		{
			Point generationPoint = sourceLineSegment.GenerationPoint;
			val.Y = generationPoint.Y;
			Point generationPoint2 = destinationLineSegment.GenerationPoint;
			val.X = generationPoint2.X;
		}
		else
		{
			Point generationPoint3 = sourceLineSegment.GenerationPoint;
			val.X = generationPoint3.X;
			Point generationPoint4 = destinationLineSegment.GenerationPoint;
			val.Y = generationPoint4.Y;
		}
		RoutingLineSegment routingLineSegment = sourceLineSegment;
		LineListType lineListType = sourceLineSegmentList;
		while (routingLineSegment.GenerationLineIndex >= 0)
		{
			if (bendPoints.Count == 0 || bendPoints.First() != routingLineSegment.GenerationPoint)
			{
				bendPoints.Insert(0, routingLineSegment.GenerationPoint);
			}
			routingLineSegment = RoutingLineSegments[(int)lineListType.GetOtherList()][routingLineSegment.GenerationLineIndex];
			lineListType = lineListType.GetOtherList();
		}
		if (bendPoints.Count == 0 || bendPoints.First() != routingLineSegment.GenerationPoint)
		{
			bendPoints.Insert(0, routingLineSegment.GenerationPoint);
		}
		if (AutoRouter.Purpose == WireRoutingPurpose.Preview)
		{
			EnsureStartPoints(bendPoints);
		}
		if (bendPoints.Count == 0 || bendPoints.Last() != val)
		{
			bendPoints.Add(val);
		}
		routingLineSegment = destinationLineSegment;
		lineListType = destinationLineSegmentList;
		while (routingLineSegment.GenerationLineIndex >= 0)
		{
			if (bendPoints.Last() != routingLineSegment.GenerationPoint)
			{
				bendPoints.Add(routingLineSegment.GenerationPoint);
			}
			routingLineSegment = RoutingLineSegments[(int)lineListType.GetOtherList()][routingLineSegment.GenerationLineIndex];
			lineListType = lineListType.GetOtherList();
		}
		if (bendPoints.Last() != routingLineSegment.GenerationPoint)
		{
			bendPoints.Add(routingLineSegment.GenerationPoint);
		}
		EnsureEndPoints(destinationHotPoint, bendPoints, routingLineSegment, lineListType);
		bendPoints.NormalizeBends();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "destinationHotPoint", Justification = "TODO")]
	private void EnsureEndPoints(Point destinationHotPoint, List<Point> bendPoints, RoutingLineSegment iteratorLineSegment, LineListType iteratorLineSegmentList)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (AutoRouter.Options.ConsiderJointPointsAsEndSeedPoints && bendPoints.Any() && bendPoints.Last() != AutoRouter.EndPoint)
		{
			bendPoints.AddRange(AutoRouter.EndWire.TracePathBetweenPoints(bendPoints.Last(), AutoRouter.EndPoint));
		}
		AddAdditionalEndPoints(AutoRouter.EndPoint, bendPoints, iteratorLineSegment, iteratorLineSegmentList, source: false);
	}

	private void EnsureStartPoints(List<Point> bendPoints)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (bendPoints.Count == 0)
		{
			bendPoints.Add(AutoRouter.StartPoint);
		}
		else
		{
			if (!(bendPoints.First() != AutoRouter.StartPoint))
			{
				return;
			}
			if (AutoRouter.Options.ConsiderJointPointsAsStartSeedPoints)
			{
				bendPoints.InsertRange(0, AutoRouter.StartWire.TracePathBetweenPoints(AutoRouter.StartPoint, bendPoints.First()));
				return;
			}
			if (bendPoints.Count > 1)
			{
				Point val = bendPoints[0];
				double y = val.Y;
				Point val2 = bendPoints[1];
				bool flag = WireJoint.JointEqual(y, val2.Y);
				Point value = bendPoints[0];
				if (flag)
				{
					Point startPoint = AutoRouter.StartPoint;
					value.X = startPoint.X;
				}
				else
				{
					Point startPoint2 = AutoRouter.StartPoint;
					value.Y = startPoint2.Y;
				}
				bendPoints[0] = value;
			}
			bendPoints.Insert(0, AutoRouter.StartPoint);
		}
	}

	private bool IterateThroughEscapePointQueue(ref RoutingLineSegment sourceLine, ref LineListType sourceLineList, ref RoutingLineSegment destinationLine, ref LineListType destinationLineList, int time, bool routeFound, double previousScore)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		Point val = default;
		LineListType newLineSegmentListType = LineListType.InvalidDirection;
		DateTime utcNow = DateTime.UtcNow;
		_selectSourceEscapePoint = true;
		while (SourceEscapeQ.Count() > 0 && DestinationEscapeQ.Count() > 0 && utcNow.ElapsedMilliseconds() < time && (Thread.CurrentThread != AutoRouter.BackGroundWorkerThread || !AutoRouter.Worker.CancellationPending) && _numberOfRoutesFound < AutoRouter.Options.MaxNumberOfRoutesToBeFound)
		{
			RoutingLineSegment routingLineSegment = new RoutingLineSegment();
			EscapePoint escapePoint = (_selectSourceEscapePoint ? SourceEscapeQ.Pop() : DestinationEscapeQ.Pop());
			_selectSourceEscapePoint = !_selectSourceEscapePoint;
			List<RoutingLineSegment>[] routingLineSegments = RoutingLineSegments;
			int num = AddNewLine(escapePoint, routingLineSegment, escapePoint.Location, escapePoint.GeneratingLineIndex, escapePoint.LineListTypeToBeGenerated, Obstacles, ref newLineSegmentListType, routingLineSegments);
			if (num >= 0)
			{
				bool withinSegmentLimits = false;
				Point val2 = AdjustEscapePoint(routingLineSegment, routingLineSegment.StartPoint, floor: false, useBackCrossings: true, ref withinSegmentLimits);
				int numberOfCrossings = routingLineSegment.NumCrossings(val2);
				if (withinSegmentLimits)
				{
					InsertEscapePoint(val2, num, numberOfCrossings, escapePoint, adjustPoint: false, 0.0);
				}
				val2 = AdjustEscapePoint(routingLineSegment, routingLineSegment.StartPoint, floor: true, useBackCrossings: false, ref withinSegmentLimits);
				numberOfCrossings = routingLineSegment.NumCrossings(routingLineSegment.EndPoint);
				if (withinSegmentLimits)
				{
					InsertEscapePoint(routingLineSegment.EndPoint, num, numberOfCrossings, escapePoint, adjustPoint: false, 0.0);
				}
				RoutingLineSegment routingLineSegment2 = RoutingLineSegments[(int)escapePoint.LineListTypeToBeGenerated][escapePoint.GeneratingLineIndex];
				if (escapePoint.LineListTypeToBeGenerated.IsHorizontalList())
				{
					VerticalFace verticalFace = Obstacles.RightFaces[routingLineSegment2.StartPointObstacle];
					InsertEscapePointVerticalFace(escapePoint, routingLineSegment, num, verticalFace);
					verticalFace = Obstacles.LeftFaces[routingLineSegment2.EndPointObstacle];
					InsertEscapePointVerticalFace(escapePoint, routingLineSegment, num, verticalFace);
				}
				else
				{
					HorizontalFace horizontalFace = Obstacles.BottomFaces[routingLineSegment2.StartPointObstacle];
					InsertEscapePointHorizontalFace(escapePoint, routingLineSegment, num, horizontalFace);
					horizontalFace = Obstacles.TopFaces[routingLineSegment2.EndPointObstacle];
					InsertEscapePointHorizontalFace(escapePoint, routingLineSegment, num, horizontalFace);
				}
				double y2;
				if (!routingLineSegment.SelfList.IsHorizontalList())
				{
					Point startPoint = routingLineSegment.StartPoint;
					double y = startPoint.Y;
					Point endPoint = routingLineSegment.EndPoint;
					y2 = Math.Ceiling((y + endPoint.Y) / 2.0);
				}
				else
				{
					Point startPoint2 = routingLineSegment.StartPoint;
					y2 = startPoint2.Y;
				}
				val.Y = y2;
				double x2;
				if (routingLineSegment.SelfList.IsHorizontalList())
				{
					Point startPoint3 = routingLineSegment.StartPoint;
					double x = startPoint3.X;
					Point endPoint2 = routingLineSegment.EndPoint;
					x2 = Math.Ceiling((x + endPoint2.X) / 2.0);
				}
				else
				{
					Point startPoint4 = routingLineSegment.StartPoint;
					x2 = startPoint4.X;
				}
				val.X = x2;
				val = SnapLineToGrid(routingLineSegment, val);
				numberOfCrossings = routingLineSegment.NumCrossings(val);
				InsertEscapePoint(val, num, numberOfCrossings, escapePoint, adjustPoint: true, 0.0);
				routeFound = NewLineFormsBetterRoute(routingLineSegment, newLineSegmentListType, routeFound, ref previousScore, ref sourceLine, ref sourceLineList, ref destinationLine, ref destinationLineList, isRecursiveCall: false) || routeFound;
			}
		}
		return routeFound;
	}

	private void InsertEscapePointVerticalFace(EscapePoint escapePoint, RoutingLineSegment newLineSegment, int newLineSegmentIndex, VerticalFace verticalFace)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		if (verticalFace.Tunnelable == TunnelableWeight.TunnelEntryOnly)
		{
			double yTop = verticalFace.YTop;
			Point startPoint = newLineSegment.StartPoint;
			double top = Math.Max(yTop, startPoint.Y);
			double yBottom = verticalFace.YBottom;
			Point endPoint = newLineSegment.EndPoint;
			double bottom = Math.Min(yBottom, endPoint.Y);
			Point generationPoint = newLineSegment.GenerationPoint;
			InsertTunnelOpeningsInVerticalObstacles(escapePoint, newLineSegment, newLineSegmentIndex, top, bottom, generationPoint.Y);
			Point endPoint2 = AutoRouter.EndPoint;
			double y = endPoint2.Y;
			Size gridSize = AutoRouter.Options.GridSize;
			if (y.IsTunnelablePosition(gridSize.Height))
			{
				Point endPoint3 = AutoRouter.EndPoint;
				InsertTunnelOpeningsInVerticalObstacles(escapePoint, newLineSegment, newLineSegmentIndex, top, bottom, endPoint3.Y);
			}
		}
		bool withinSegmentLimits = false;
		double yTop2 = verticalFace.YTop;
		Point startPoint2 = newLineSegment.StartPoint;
		if (yTop2 > startPoint2.Y)
		{
			Point val = newLineSegment.StartPoint;
			val.Y = verticalFace.YTop - 1.0;
			val = AdjustEscapePoint(newLineSegment, val, floor: true, useBackCrossings: true, ref withinSegmentLimits);
			if (withinSegmentLimits)
			{
				int numberOfCrossings = newLineSegment.NumCrossings(val);
				InsertEscapePoint(val, newLineSegmentIndex, numberOfCrossings, escapePoint, adjustPoint: true, 0.0);
			}
		}
		double yBottom2 = verticalFace.YBottom;
		Point endPoint4 = newLineSegment.EndPoint;
		if (yBottom2 < endPoint4.Y)
		{
			Point val2 = newLineSegment.EndPoint;
			val2.Y = verticalFace.YBottom + 1.0;
			val2 = AdjustEscapePoint(newLineSegment, val2, floor: false, useBackCrossings: false, ref withinSegmentLimits);
			if (withinSegmentLimits)
			{
				int numberOfCrossings2 = newLineSegment.NumCrossings(val2);
				InsertEscapePoint(val2, newLineSegmentIndex, numberOfCrossings2, escapePoint, adjustPoint: true, 0.0);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "4#", Justification = "TODO")]
	protected Point AdjustEscapePoint(RoutingLineSegment newLineSegment, Point point, bool floor, bool useBackCrossings, ref bool withinSegmentLimits)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		point = point.RoundToGrid(newLineSegment, floor, AutoRouter, out withinSegmentLimits);
		if (AutoRouter.Options.PreventWireOverlap)
		{
			point = GetNewPointIfOverlappingWithTranslucentObstacle(point, newLineSegment, useBackCrossings, floor, out withinSegmentLimits);
		}
		return point;
	}

	private Point GetNewPointIfOverlappingWithTranslucentObstacle(Point point, RoutingLineSegment newLineSegment, bool useBackCrossigs, bool floor, out bool withinSegmentLimits)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Point result = point;
		List<CrossingCoordinate> list = (useBackCrossigs ? newLineSegment.BackCrossingsList : newLineSegment.ForwardCrossingsList);
		if (list.Count > 0)
		{
			bool flag = newLineSegment.SelfList.IsHorizontalList();
			int num = (flag ? AutoRouter.Options.WireHorizontalCushion : AutoRouter.Options.WireVerticalCushion);
			double coordinate = (flag ? point.X : point.Y);
			int wireThickness = checked(num * 2);
			_ = AutoRouter.Options.GridSize;
			object obj;
			if (!useBackCrossigs)
			{
				IComparer<CrossingCoordinate> comparer = new ForwardCrossingsComparer();
				obj = comparer;
			}
			else
			{
				obj = new BackCrossingsComparer();
			}
			IComparer<CrossingCoordinate> comparer2 = (IComparer<CrossingCoordinate>)obj;
			int num2 = list.BinarySearch(new CrossingCoordinate(coordinate), comparer2);
			if (num2 < 0)
			{
				num2 = ~num2;
			}
			result = MovePointIfThereIsACrossing(num2, point, list, num, wireThickness, coordinate, floor, useBackCrossigs, flag);
		}
		double y = result.Y;
		Point startPoint = newLineSegment.StartPoint;
		double y2 = startPoint.Y;
		Point endPoint = newLineSegment.EndPoint;
		withinSegmentLimits = y.IsInBetween(y2, endPoint.Y);
		return result;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "useBackCrossings", Justification = "TODO")]
	private Point MovePointIfThereIsACrossing(int index, Point point, List<CrossingCoordinate> crossingsList, int wireObstacleCushion, int wireThickness, double coordinate, bool floor, bool useBackCrossings, bool hoizontalSegment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Point returnPoint = point;
		if (!floor)
		{
			return CeilPointIfThereIsACrossing(index, crossingsList, wireObstacleCushion, wireThickness, coordinate, hoizontalSegment, returnPoint);
		}
		return FloorPointIfThereIsACrossing(index, crossingsList, wireObstacleCushion, wireThickness, coordinate, hoizontalSegment, returnPoint);
	}

	private Point FloorPointIfThereIsACrossing(int index, List<CrossingCoordinate> crossingsList, int wireObstacleCushion, int wireThickness, double coordinate, bool hoizontalSegment, Point returnPoint)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (index == 0)
		{
			CrossingCoordinate current = crossingsList[index];
			if (!IsPointOverlappingCurrentObstacle(coordinate, current, wireObstacleCushion))
			{
				return returnPoint;
			}
		}
		if (index == crossingsList.Count)
		{
			CrossingCoordinate current = crossingsList[index - 1];
			if (!IsPointOverlappingCurrentObstacle(coordinate, current, wireObstacleCushion))
			{
				return returnPoint;
			}
			index--;
		}
		while (index >= 0)
		{
			CrossingCoordinate current = crossingsList[index];
			CrossingCoordinate crossingCoordinate = ((index != 0) ? crossingsList[index - 1] : new CrossingCoordinate(current.StartCoordinate - (double)wireThickness - (double)wireObstacleCushion));
			if (EndOfNewWire(coordinate, wireObstacleCushion) <= current.StartCoordinate && StartOfNewWire(coordinate, wireObstacleCushion) >= crossingCoordinate.EndCoordinate)
			{
				returnPoint = MovePointToCoordinate(coordinate, hoizontalSegment, returnPoint);
				break;
			}
			if (EndOfNewWire(coordinate, wireObstacleCushion) > current.StartCoordinate)
			{
				coordinate = current.StartCoordinate - (double)wireObstacleCushion;
				continue;
			}
			index--;
			coordinate = crossingCoordinate.StartCoordinate - (double)wireObstacleCushion;
		}
		return returnPoint;
	}

	private Point CeilPointIfThereIsACrossing(int index, List<CrossingCoordinate> crossingsList, int wireObstacleCushion, int wireThickness, double coordinate, bool hoizontalSegment, Point returnPoint)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (index == 0)
		{
			CrossingCoordinate current = crossingsList[index];
			if (!IsPointOverlappingCurrentObstacle(coordinate, current, wireObstacleCushion))
			{
				return returnPoint;
			}
		}
		if (index == crossingsList.Count)
		{
			CrossingCoordinate current = crossingsList[index - 1];
			if (IsPointOverlappingCurrentObstacle(coordinate, current, wireObstacleCushion))
			{
				returnPoint = MovePointToCoordinate(current.EndCoordinate + (double)wireObstacleCushion, hoizontalSegment, returnPoint);
			}
			return returnPoint;
		}
		if (index != 0)
		{
			index--;
		}
		while (index < crossingsList.Count)
		{
			CrossingCoordinate current = crossingsList[index];
			CrossingCoordinate crossingCoordinate = ((index != crossingsList.Count - 1) ? crossingsList[index + 1] : new CrossingCoordinate(current.EndCoordinate + (double)wireThickness));
			if (StartOfNewWire(coordinate, wireObstacleCushion) >= current.EndCoordinate && (index == crossingsList.Count || EndOfNewWire(coordinate, wireObstacleCushion) <= crossingCoordinate.StartCoordinate))
			{
				returnPoint = MovePointToCoordinate(coordinate, hoizontalSegment, returnPoint);
				break;
			}
			if (StartOfNewWire(coordinate, wireObstacleCushion) < current.EndCoordinate)
			{
				coordinate = current.EndCoordinate + (double)wireObstacleCushion;
				continue;
			}
			index++;
			coordinate = crossingCoordinate.EndCoordinate + (double)wireObstacleCushion;
		}
		return returnPoint;
	}

	private static Point MovePointToCoordinate(double coordinate, bool changeXCoordinate, Point point)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (changeXCoordinate)
		{
			point.X = coordinate;
		}
		else
		{
			point.Y = coordinate;
		}
		return point;
	}

	private bool IsPointOverlappingCurrentObstacle(double coordinate, CrossingCoordinate current, double wireObstacleCushion)
	{
		if (EndOfNewWire(coordinate, wireObstacleCushion) > current.StartCoordinate && StartOfNewWire(coordinate, wireObstacleCushion) < current.EndCoordinate)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double StartOfNewWire(double coordinate, double wireObstacleCushion)
	{
		return coordinate - wireObstacleCushion;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double EndOfNewWire(double coordinate, double wireObstacleCushion)
	{
		return coordinate + wireObstacleCushion;
	}

	private void InsertTunnelOpeningsInVerticalObstacles(EscapePoint escapePoint, RoutingLineSegment newLineSegment, int newLineSegmentIndex, double top, double bottom, double startPoint)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Size gridSize = AutoRouter.Options.GridSize;
		double height = gridSize.Height;
		double num = height;
		double num2 = startPoint.SnapToTunnelablePosition(height);
		Point startPoint2 = newLineSegment.StartPoint;
		int num3 = AutoRouter.Options.MaxTunnelEscapePoints;
		while (num3 > 0 && num2 > top && num2 < bottom)
		{
			startPoint2.Y = num2;
			int numberOfCrossings = newLineSegment.NumCrossings(startPoint2);
			InsertEscapePoint(startPoint2, newLineSegmentIndex, numberOfCrossings, escapePoint, adjustPoint: true, 0.0);
			num2 -= num;
			num3--;
		}
		num2 = startPoint.SnapToTunnelablePosition(height) + num;
		num3 = AutoRouter.Options.MaxTunnelEscapePoints;
		while (num3 > 0 && num2 > top && num2 < bottom)
		{
			startPoint2.Y = num2;
			int numberOfCrossings2 = newLineSegment.NumCrossings(startPoint2);
			InsertEscapePoint(startPoint2, newLineSegmentIndex, numberOfCrossings2, escapePoint, adjustPoint: true, 0.0);
			num2 += num;
			num3--;
		}
	}

	private void InsertEscapePointHorizontalFace(EscapePoint escapePoint, RoutingLineSegment newLineSegment, int newLineSegmentIndex, HorizontalFace horizontalFace)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		if (horizontalFace.Tunnelable == TunnelableWeight.TunnelEntryOnly)
		{
			double xLeft = horizontalFace.XLeft;
			Point startPoint = newLineSegment.StartPoint;
			double left = Math.Max(xLeft, startPoint.X);
			double xRight = horizontalFace.XRight;
			Point endPoint = newLineSegment.EndPoint;
			double right = Math.Min(xRight, endPoint.X);
			Point generationPoint = newLineSegment.GenerationPoint;
			InsertTunnelOpeningsInHorizontalObstacles(escapePoint, newLineSegment, newLineSegmentIndex, left, right, generationPoint.X);
			Point endPoint2 = AutoRouter.EndPoint;
			double x = endPoint2.X;
			Size gridSize = AutoRouter.Options.GridSize;
			if (x.IsTunnelablePosition(gridSize.Width))
			{
				Point endPoint3 = AutoRouter.EndPoint;
				InsertTunnelOpeningsInHorizontalObstacles(escapePoint, newLineSegment, newLineSegmentIndex, left, right, endPoint3.X);
			}
		}
		bool withinSegmentLimits = false;
		double xLeft2 = horizontalFace.XLeft;
		Point startPoint2 = newLineSegment.StartPoint;
		if (xLeft2 > startPoint2.X)
		{
			Point val = newLineSegment.StartPoint;
			val.X = horizontalFace.XLeft - 1.0;
			val = AdjustEscapePoint(newLineSegment, val, floor: true, useBackCrossings: true, ref withinSegmentLimits);
			if (withinSegmentLimits)
			{
				int numberOfCrossings = newLineSegment.NumCrossings(val);
				InsertEscapePoint(val, newLineSegmentIndex, numberOfCrossings, escapePoint, adjustPoint: true, 0.0);
			}
		}
		double xRight2 = horizontalFace.XRight;
		Point endPoint4 = newLineSegment.EndPoint;
		if (xRight2 < endPoint4.X)
		{
			Point val2 = newLineSegment.EndPoint;
			val2.X = horizontalFace.XRight + 1.0;
			val2 = AdjustEscapePoint(newLineSegment, val2, floor: false, useBackCrossings: false, ref withinSegmentLimits);
			if (withinSegmentLimits)
			{
				int numberOfCrossings2 = newLineSegment.NumCrossings(val2);
				InsertEscapePoint(val2, newLineSegmentIndex, numberOfCrossings2, escapePoint, adjustPoint: true, 0.0);
			}
		}
	}

	private void InsertTunnelOpeningsInHorizontalObstacles(EscapePoint escapePoint, RoutingLineSegment newLineSegment, int newLineSegmentIndex, double left, double right, double startPoint)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Size gridSize = AutoRouter.Options.GridSize;
		double width = gridSize.Width;
		double num = width;
		double num2 = startPoint.SnapToTunnelablePosition(width);
		Point startPoint2 = newLineSegment.StartPoint;
		int num3 = AutoRouter.Options.MaxTunnelEscapePoints;
		while (num3 > 0 && num2 > left && num2 < right)
		{
			startPoint2.X = num2;
			int numberOfCrossings = newLineSegment.NumCrossings(startPoint2);
			InsertEscapePoint(startPoint2, newLineSegmentIndex, numberOfCrossings, escapePoint, adjustPoint: true, 0.0);
			num2 -= num;
			num3--;
		}
		num2 = startPoint.SnapToTunnelablePosition(width) + num;
		num3 = AutoRouter.Options.MaxTunnelEscapePoints;
		while (num3 > 0 && num2 > left && num2 < right)
		{
			startPoint2.X = num2;
			int numberOfCrossings2 = newLineSegment.NumCrossings(startPoint2);
			InsertEscapePoint(startPoint2, newLineSegmentIndex, numberOfCrossings2, escapePoint, adjustPoint: true, 0.0);
			num2 += num;
			num3--;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "adjustPoint", Justification = "TODO")]
	private EscapePoint InsertEscapePoint(Point point, int sourceLineIndex, int numberOfCrossings, EscapePoint previousPoint, bool adjustPoint, double weight)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (point == previousPoint.Location)
		{
			return null;
		}
		EscapePoint escapePoint = new EscapePoint(point, previousPoint.Goals, previousPoint.LineListTypeToBeGenerated.GetOtherList(), sourceLineIndex, Scorer.DistanceScore(point, previousPoint.Location) + previousPoint.PathLength, previousPoint.BendsCount + 1, previousPoint.CrossingCount + numberOfCrossings, previousPoint.Penalty, weight, AutoRouter);
		if (escapePoint.LineListTypeToBeGenerated.IsSourceList())
		{
			SourceEscapeQ.EnQueue(escapePoint);
		}
		else
		{
			DestinationEscapeQ.EnQueue(escapePoint);
		}
		return escapePoint;
	}

	private bool NewLineFormsBetterRoute(RoutingLineSegment newLineSegment, LineListType newLineListType, bool isRoutePresent, ref double previousScore, ref RoutingLineSegment sourceLineSegment, ref LineListType sourceLineList, ref RoutingLineSegment destinationLineSegment, ref LineListType destinationLineList, bool isRecursiveCall)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		LineListType lineListType = newLineListType.IntersectList();
		List<RoutingLineSegment> list = RoutingLineSegments[(int)lineListType];
		foreach (RoutingLineSegment item in list)
		{
			if (!newLineSegment.DoesIntersect(item))
			{
				continue;
			}
			if (!isRoutePresent)
			{
				previousScore = double.MinValue;
			}
			double num = Scorer.CalculateScoreOfLine(AutoRouter, RoutingLineSegments, newLineSegment, newLineListType, item, lineListType);
			if (num > previousScore)
			{
				if (newLineListType.IsSourceList())
				{
					destinationLineSegment = item;
					destinationLineList = lineListType;
				}
				else
				{
					sourceLineSegment = item;
					sourceLineList = lineListType;
				}
				isRoutePresent = true;
				previousScore = num;
				flag = true;
			}
			if (++_numberOfRoutesFound > AutoRouter.Options.MaxNumberOfRoutesToBeFound)
			{
				break;
			}
		}
		if (flag)
		{
			if (newLineListType.IsSourceList())
			{
				sourceLineSegment = newLineSegment;
				sourceLineList = newLineListType;
			}
			else
			{
				destinationLineSegment = newLineSegment;
				destinationLineList = newLineListType;
			}
			if (isRecursiveCall)
			{
				return flag;
			}
			if (AutoRouter.Options.AlgorithmWorksBackwards)
			{
				RoutingLineSegment routingLineSegment = sourceLineSegment;
				LineListType lineListType2 = sourceLineList;
				RoutingLineSegment routingLineSegment2 = destinationLineSegment;
				LineListType lineListType3 = destinationLineList;
				for (int i = 0; i < 2; i++)
				{
					RoutingLineSegment lineOut = ((i == 0) ? routingLineSegment : routingLineSegment2);
					LineListType startLineType = ((i == 0) ? lineListType2 : lineListType3);
					RoutingLineSegment routingLineSegment3 = ((i == 0) ? routingLineSegment2 : routingLineSegment);
					LineListType lineListType4 = ((i == 0) ? lineListType3 : lineListType2);
					RouteIterator routeIterator = new RouteIterator(lineOut, ref startLineType, RoutingLineSegments);
					do
					{
						Point intersectionPoint = routingLineSegment3.GetIntersectionPoint(lineListType4, lineOut);
						List<RoutingLineSegment> lineSegments = RoutingLineSegments[(int)lineListType4];
						int generatingLineIndex = lineSegments.FindLineWithGenerationPoint(routingLineSegment3.GenerationPoint, lineListType4);
						RoutingLineSegment routingLineSegment4 = new RoutingLineSegment();
						LineListType newLineSegmentListType = LineListType.InvalidDirection;
						if (AddNewLine(null, routingLineSegment4, intersectionPoint, generatingLineIndex, lineListType4, Obstacles, ref newLineSegmentListType, RoutingLineSegments) < 0)
						{
							break;
						}
						NewLineFormsBetterRoute(routingLineSegment4, newLineSegmentListType, isRoutePresent, ref previousScore, ref sourceLineSegment, ref sourceLineList, ref destinationLineSegment, ref destinationLineList, isRecursiveCall: true);
						routingLineSegment3 = routingLineSegment4;
						lineListType4 = newLineSegmentListType;
					}
					while (routeIterator.MoveTowardsEndPoint(ref lineOut, ref startLineType));
				}
			}
		}
		return flag;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "lineList", Justification = "TODO")]
	private int AddNewLine(EscapePoint escapePoint, RoutingLineSegment lineSegment, Point generatingPoint, int generatingLineIndex, LineListType listType, Obstacles obstacles, ref LineListType newLineSegmentListType, List<RoutingLineSegment>[] lineList)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		listType = listType.GetOtherList();
		List<RoutingLineSegment> lineSegments = RoutingLineSegments[(int)listType];
		int num = lineSegments.FindLineWithGenerationPoint(generatingPoint, listType);
		if (num >= 0)
		{
			return -1;
		}
		lineSegment.ScoreData.Initialized = false;
		lineSegment.GenerationPoint = generatingPoint;
		lineSegment.GenerationLineIndex = generatingLineIndex;
		newLineSegmentListType = listType;
		lineSegment.SelfList = newLineSegmentListType;
		List<CrossingCoordinate> list = (lineSegment.ForwardCrossingsList = new List<CrossingCoordinate>());
		List<CrossingCoordinate> crossingsList = list;
		List<CrossingCoordinate> list3 = (lineSegment.BackCrossingsList = new List<CrossingCoordinate>());
		List<CrossingCoordinate> crossingsList2 = list3;
		int obstacleIndex = 0;
		int obstacleIndex2 = 0;
		bool flag = false;
		bool flag2 = false;
		if (listType.IsHorizontalList())
		{
			lineSegment.StartPoint = obstacles.RayLeft(generatingPoint, ref obstacleIndex, crossingsList2);
			lineSegment.EndPoint = obstacles.RayRight(generatingPoint, ref obstacleIndex2, crossingsList);
			flag = obstacleIndex >= 0;
			flag2 = obstacleIndex2 < obstacles.LeftFaces.Count;
		}
		else
		{
			lineSegment.StartPoint = obstacles.RayUp(generatingPoint, ref obstacleIndex, crossingsList2);
			lineSegment.EndPoint = obstacles.RayDown(generatingPoint, ref obstacleIndex2, crossingsList);
			flag = obstacleIndex >= 0;
			flag2 = obstacleIndex2 < obstacles.TopFaces.Count;
		}
		if (!flag || !flag2)
		{
			return -1;
		}
		lineSegment.StartPointObstacle = obstacleIndex;
		lineSegment.EndPointObstacle = obstacleIndex2;
		Point startPoint = lineSegment.StartPoint;
		double x = startPoint.X;
		Point endPoint = lineSegment.EndPoint;
		if (x == endPoint.X)
		{
			Point startPoint2 = lineSegment.StartPoint;
			double y = startPoint2.Y;
			Point endPoint2 = lineSegment.EndPoint;
			if (y == endPoint2.Y)
			{
				lineSegment.BackCrossingsList.Clear();
				lineSegment.ForwardCrossingsList.Clear();
				return -1;
			}
		}
		num = RoutingLineSegments[(int)listType].Count;
		RoutingLineSegments[(int)listType].Add(lineSegment);
		if (escapePoint != null)
		{
			lineSegment.Weight = escapePoint.Weight;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "generatingPoint", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void CreateInitialLineSegmentAndEscapePoints(SeedPoint seedPoint, LineListType direction, SeedPointInfo goals, int penalty, RoutingLineSegment line, int lineIndex, bool source)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		line.ScoreData.Initialized = false;
		line.GenerationPoint = seedPoint.Point;
		line.GenerationLineIndex = -1;
		line.GeneratingPointLocation = seedPoint.Location;
		line.SelfList = direction;
		List<CrossingCoordinate> list = new List<CrossingCoordinate>();
		List<CrossingCoordinate> list2 = new List<CrossingCoordinate>();
		int obstacleIndex = line.StartPointObstacle;
		int obstacleIndex2 = line.EndPointObstacle;
		if (!direction.IsHorizontalList())
		{
			line.StartPoint = Obstacles.RayUp(seedPoint.Point, ref obstacleIndex, list);
			line.EndPoint = Obstacles.RayDown(seedPoint.Point, ref obstacleIndex2, list2);
		}
		else
		{
			line.StartPoint = Obstacles.RayLeft(seedPoint.Point, ref obstacleIndex, list);
			line.EndPoint = Obstacles.RayRight(seedPoint.Point, ref obstacleIndex2, list2);
		}
		line.BackCrossingsList = list;
		line.ForwardCrossingsList = list2;
		line.StartPointObstacle = obstacleIndex;
		line.EndPointObstacle = obstacleIndex2;
		GenerateEscapePointsOnInitialLine(seedPoint, direction, goals, penalty, line, lineIndex, source);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "generatingPoint", Justification = "TODO")]
	public virtual void GenerateEscapePointsOnInitialLine(SeedPoint seedPoint, LineListType direction, SeedPointInfo goals, int penalty, RoutingLineSegment line, int lineIndex, bool source)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_08da: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0750: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		bool possibleWithinLimits = false;
		Point point = line.GenerationPoint.RoundToGrid(line, floor: true, AutoRouter, out possibleWithinLimits);
		point = AdjustToHaveMinimumStub(line, point, ref possibleWithinLimits, source);
		EscapePoint escapePoint = null;
		if (possibleWithinLimits && AutoRouter.Purpose != WireRoutingPurpose.PreviewToggle)
		{
			escapePoint = InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, 0, penalty, 0);
		}
		Point val = line.StartPoint;
		double x = val.X;
		Point generationPoint = line.GenerationPoint;
		double val2 = Math.Abs(x - generationPoint.X);
		Point generationPoint2 = line.GenerationPoint;
		double y = generationPoint2.Y;
		Point startPoint = line.StartPoint;
		double num = Math.Max(val2, Math.Abs(y - startPoint.Y));
		Point endPoint = line.EndPoint;
		double x2 = endPoint.X;
		Point generationPoint3 = line.GenerationPoint;
		double val3 = Math.Abs(x2 - generationPoint3.X);
		Point generationPoint4 = line.GenerationPoint;
		double y2 = generationPoint4.Y;
		Point endPoint2 = line.EndPoint;
		if (num > Math.Max(val3, Math.Abs(y2 - endPoint2.Y)))
		{
			point = AdjustEscapePoint(line, line.StartPoint, floor: false, useBackCrossings: true, ref possibleWithinLimits);
			point = AdjustToHaveMinimumStub(line, point, ref possibleWithinLimits, source);
			if (possibleWithinLimits)
			{
				Point startPoint2 = line.StartPoint;
				double x3 = startPoint2.X;
				Point point2 = seedPoint.Point;
				if (x3 == point2.X)
				{
					Point startPoint3 = line.StartPoint;
					double y3 = startPoint3.Y;
					Point point3 = seedPoint.Point;
					if (y3 == point3.Y)
					{
						goto IL_0188;
					}
				}
				int numberOfCrossings = line.NumCrossings(line.StartPoint);
				InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings, penalty, 0);
			}
			goto IL_0188;
		}
		point = AdjustEscapePoint(line, line.EndPoint, floor: true, useBackCrossings: false, ref possibleWithinLimits);
		point = AdjustToHaveMinimumStub(line, point, ref possibleWithinLimits, source);
		if (possibleWithinLimits)
		{
			Point endPoint3 = line.EndPoint;
			double x4 = endPoint3.X;
			Point point4 = seedPoint.Point;
			if (x4 == point4.X)
			{
				Point endPoint4 = line.EndPoint;
				double x5 = endPoint4.X;
				Point point5 = seedPoint.Point;
				if (x5 == point5.Y)
				{
					goto IL_02b5;
				}
			}
			int numberOfCrossings2 = line.NumCrossings(line.EndPoint);
			InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings2, penalty, 0);
		}
		goto IL_02b5;
		IL_0346:
		Point startPoint4 = line.StartPoint;
		double x6 = startPoint4.X;
		Point endPoint5 = line.EndPoint;
		if (x6 == endPoint5.X)
		{
			Point startPoint5 = line.StartPoint;
			double y4 = startPoint5.Y;
			Point endPoint6 = line.EndPoint;
			if (y4 == endPoint6.Y)
			{
				return;
			}
		}
		Point val4 = default;
		Point startPoint6 = line.StartPoint;
		double y5 = startPoint6.Y;
		Point endPoint7 = line.EndPoint;
		val4.Y = (y5 + endPoint7.Y) / 2.0;
		Point startPoint7 = line.StartPoint;
		double x7 = startPoint7.X;
		Point endPoint8 = line.EndPoint;
		val4.X = (x7 + endPoint8.X) / 2.0;
		val4 = SnapLineToGrid(line, val4);
		int numberOfCrossings3 = line.NumCrossings(val4);
		int weight = -1;
		InsertInitialEscapePoint(val4, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings3, penalty, weight);
		Point startPoint8 = AutoRouter.StartPoint;
		double x8 = startPoint8.X;
		Point endPoint9 = AutoRouter.EndPoint;
		double x9 = endPoint9.X;
		Point startPoint9 = AutoRouter.StartPoint;
		double x10 = startPoint9.X;
		Point endPoint10 = AutoRouter.EndPoint;
		double p = (x10 + endPoint10.X) / 2.0;
		Size gridSize = AutoRouter.Options.GridSize;
		double num2 = SnapPointToGrid(x8, x9, p, gridSize.Width);
		Point startPoint10 = AutoRouter.StartPoint;
		double y6 = startPoint10.Y;
		Point endPoint11 = AutoRouter.EndPoint;
		double y7 = endPoint11.Y;
		Point startPoint11 = AutoRouter.StartPoint;
		double y8 = startPoint11.Y;
		Point endPoint12 = AutoRouter.EndPoint;
		double p2 = (y8 + endPoint12.Y) / 2.0;
		Size gridSize2 = AutoRouter.Options.GridSize;
		double num3 = SnapPointToGrid(y6, y7, p2, gridSize2.Height);
		Point val5 = new Point(num2, num3);
		if (direction.IsHorizontalList())
		{
			Point val6 = new Point(val5.X, val4.Y);
			Point point6 = val6;
			val = line.GenerationPoint;
			bool floor = val.X > val6.X;
			val = line.GenerationPoint;
			val6 = AdjustEscapePoint(line, point6, floor, val.X < val6.X, ref possibleWithinLimits);
			double x11 = val5.X;
			val = line.StartPoint;
			double x12 = val.X;
			val = line.EndPoint;
			if (x11.IsInBetween(x12, val.X))
			{
				numberOfCrossings3 = line.NumCrossings(val6);
				InsertInitialEscapePoint(val6, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings3, penalty, weight);
			}
			val = line.GenerationPoint;
			double x13 = val.X;
			val = line.StartPoint;
			double num4 = Math.Abs(x13 - val.X);
			gridSize = AutoRouter.Options.GridSize;
			if (num4 > gridSize.Width * 4.0)
			{
				val = line.StartPoint;
				double x14 = val.X;
				val = line.GenerationPoint;
				double x15 = val.X;
				val = line.StartPoint;
				double x16 = val.X;
				val = line.GenerationPoint;
				double p3 = (x16 + val.X) / 2.0;
				gridSize = AutoRouter.Options.GridSize;
				num2 = SnapPointToGrid(x14, x15, p3, gridSize.Width);
				double num5 = num2;
				val = line.GenerationPoint;
				Point val7 = new Point(num5, val.Y);
				Point point7 = val7;
				val = line.GenerationPoint;
				bool floor2 = val.X > val7.X;
				val = line.GenerationPoint;
				val7 = AdjustEscapePoint(line, point7, floor2, val.X < val6.X, ref possibleWithinLimits);
				if (possibleWithinLimits)
				{
					InsertInitialEscapePoint(val7, goals, lineIndex, direction, seedPoint.Point, line.NumCrossings(val7), penalty, weight);
				}
			}
			val = line.GenerationPoint;
			double x17 = val.X;
			val = line.EndPoint;
			double num6 = Math.Abs(x17 - val.X);
			gridSize = AutoRouter.Options.GridSize;
			if (num6 > gridSize.Width * 4.0)
			{
				val = line.GenerationPoint;
				double x18 = val.X;
				val = line.EndPoint;
				double x19 = val.X;
				val = line.GenerationPoint;
				double x20 = val.X;
				val = line.EndPoint;
				double p4 = (x20 + val.X) / 2.0;
				gridSize = AutoRouter.Options.GridSize;
				num2 = SnapPointToGrid(x18, x19, p4, gridSize.Width);
				double num7 = num2;
				val = line.GenerationPoint;
				Point val8 = new Point(num7, val.Y);
				Point point8 = val8;
				val = line.GenerationPoint;
				bool floor3 = val.X > val8.X;
				val = line.GenerationPoint;
				val8 = AdjustEscapePoint(line, point8, floor3, val.X < val6.X, ref possibleWithinLimits);
				if (possibleWithinLimits)
				{
					InsertInitialEscapePoint(val8, goals, lineIndex, direction, seedPoint.Point, line.NumCrossings(val8), penalty, weight);
				}
			}
			return;
		}
		Point val9 = new Point(val4.X, val5.Y);
		Point point9 = val9;
		val = line.GenerationPoint;
		bool floor4 = val.Y > val9.Y;
		val = line.GenerationPoint;
		val9 = AdjustEscapePoint(line, point9, floor4, val.Y < val9.Y, ref possibleWithinLimits);
		double y9 = val5.Y;
		val = line.StartPoint;
		double y10 = val.Y;
		val = line.EndPoint;
		if (y9.IsInBetween(y10, val.Y))
		{
			numberOfCrossings3 = line.NumCrossings(val9);
			InsertInitialEscapePoint(val9, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings3, penalty, weight);
		}
		val = line.GenerationPoint;
		double y11 = val.Y;
		val = line.StartPoint;
		double num8 = Math.Abs(y11 - val.Y);
		gridSize = AutoRouter.Options.GridSize;
		if (num8 > gridSize.Height * 4.0)
		{
			val = line.StartPoint;
			double y12 = val.Y;
			val = line.GenerationPoint;
			double y13 = val.Y;
			val = line.StartPoint;
			double y14 = val.Y;
			val = line.GenerationPoint;
			double p5 = (y14 + val.Y) / 2.0;
			gridSize = AutoRouter.Options.GridSize;
			num3 = SnapPointToGrid(y12, y13, p5, gridSize.Height);
			val = line.GenerationPoint;
			Point val10 = new Point(val.X, num3);
			Point point10 = val10;
			val = line.GenerationPoint;
			bool floor5 = val.Y > val10.Y;
			val = line.GenerationPoint;
			val10 = AdjustEscapePoint(line, point10, floor5, val.Y < val9.Y, ref possibleWithinLimits);
			if (possibleWithinLimits)
			{
				InsertInitialEscapePoint(val10, goals, lineIndex, direction, seedPoint.Point, line.NumCrossings(val10), penalty, weight);
			}
		}
		val = line.GenerationPoint;
		double y15 = val.Y;
		val = line.EndPoint;
		double num9 = Math.Abs(y15 - val.Y);
		gridSize = AutoRouter.Options.GridSize;
		if (num9 > gridSize.Height * 4.0)
		{
			val = line.GenerationPoint;
			double y16 = val.Y;
			val = line.EndPoint;
			double y17 = val.Y;
			val = line.GenerationPoint;
			double y18 = val.Y;
			val = line.EndPoint;
			double p6 = (y18 + val.Y) / 2.0;
			gridSize = AutoRouter.Options.GridSize;
			num3 = SnapPointToGrid(y16, y17, p6, gridSize.Height);
			val = line.GenerationPoint;
			Point val11 = new Point(val.X, num3);
			Point point11 = val11;
			val = line.GenerationPoint;
			bool floor6 = val.Y > val11.Y;
			val = line.GenerationPoint;
			val11 = AdjustEscapePoint(line, point11, floor6, val.Y < val9.Y, ref possibleWithinLimits);
			if (possibleWithinLimits)
			{
				InsertInitialEscapePoint(val11, goals, lineIndex, direction, seedPoint.Point, line.NumCrossings(val11), penalty, weight);
			}
		}
		return;
		IL_0188:
		point = AdjustEscapePoint(line, line.EndPoint, floor: true, useBackCrossings: false, ref possibleWithinLimits);
		point = AdjustToHaveMinimumStub(line, point, ref possibleWithinLimits, source);
		if (possibleWithinLimits)
		{
			Point endPoint13 = line.EndPoint;
			double x21 = endPoint13.X;
			Point point12 = seedPoint.Point;
			if (x21 == point12.X)
			{
				Point endPoint14 = line.EndPoint;
				double x22 = endPoint14.X;
				Point point13 = seedPoint.Point;
				if (x22 == point13.Y)
				{
					goto IL_0346;
				}
			}
			int numberOfCrossings4 = line.NumCrossings(line.EndPoint);
			InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings4, penalty, 0);
		}
		goto IL_0346;
		IL_02b5:
		point = AdjustEscapePoint(line, line.StartPoint, floor: false, useBackCrossings: true, ref possibleWithinLimits);
		point = AdjustToHaveMinimumStub(line, point, ref possibleWithinLimits, source);
		if (possibleWithinLimits)
		{
			Point startPoint12 = line.StartPoint;
			double x23 = startPoint12.X;
			Point point14 = seedPoint.Point;
			if (x23 == point14.X)
			{
				Point startPoint13 = line.StartPoint;
				double y19 = startPoint13.Y;
				Point point15 = seedPoint.Point;
				if (y19 == point15.Y)
				{
					goto IL_0346;
				}
			}
			int numberOfCrossings5 = line.NumCrossings(line.StartPoint);
			InsertInitialEscapePoint(point, goals, lineIndex, direction, seedPoint.Point, numberOfCrossings5, penalty, 0);
		}
		goto IL_0346;
	}

	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "2#", Justification = "TODO")]
	protected Point AdjustToHaveMinimumStub(RoutingLineSegment segment, Point point, ref bool withinSegmentLimits, bool source)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		Size gridSize = AutoRouter.Options.GridSize;
		if (source && !AutoRouter.IsBranchingOperation && SourceSeedPointInfo.SeedPoints.Count == 1)
		{
			switch (AutoRouter.StartDirection)
			{
			case WireRouteDirections.East:
			{
				double x2 = point.X;
				Point startPoint2 = AutoRouter.StartPoint;
				point.X = ((x2 > startPoint2.X + gridSize.Width) ? point.X : (point.X + gridSize.Width));
				break;
			}
			case WireRouteDirections.West:
			{
				double x = point.X;
				Point startPoint = AutoRouter.StartPoint;
				point.X = ((x < startPoint.X - gridSize.Width) ? point.X : (point.X - gridSize.Width));
				break;
			}
			}
		}
		else if (!source && AutoRouter.EndWire == null && DestinationSeedPointInfo.SeedPoints.Count == 1)
		{
			switch (AutoRouter.EndDirection)
			{
			case WireRouteDirections.East:
			{
				double x4 = point.X;
				Point endPoint2 = AutoRouter.EndPoint;
				point.X = ((x4 > endPoint2.X + gridSize.Width) ? point.X : (point.X + gridSize.Width));
				break;
			}
			case WireRouteDirections.West:
			{
				double x3 = point.X;
				Point endPoint = AutoRouter.EndPoint;
				point.X = ((x3 < endPoint.X - gridSize.Width) ? point.X : (point.X - gridSize.Width));
				break;
			}
			}
		}
		double x5 = point.X;
		Point startPoint3 = segment.StartPoint;
		double x6 = startPoint3.X;
		Point endPoint3 = segment.EndPoint;
		withinSegmentLimits = x5.IsInBetween(x6, endPoint3.X);
		return point;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	protected double SnapPointToGrid(double p1, double p2, double p, double gridSize)
	{
		if (AutoRouter.Options.SnapWiresToGrid && Math.Abs(p1 - p2) > gridSize * 2.0)
		{
			double num = Math.Floor(p / gridSize) * gridSize;
			double num2 = Math.Ceiling(p / gridSize) * gridSize;
			p = ((Math.Abs(num - p) < Math.Abs(num2 - p)) ? num : num2);
		}
		return p;
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "midPoint", Justification = "TODO")]
	protected Point SnapLineToGrid(RoutingLineSegment line, Point midPoint)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if (line.SelfList.IsHorizontalList())
		{
			double x = midPoint.X;
			Point generationPoint = line.GenerationPoint;
			double x2;
			if (!(x < generationPoint.X))
			{
				Point generationPoint2 = line.GenerationPoint;
				x2 = generationPoint2.X;
			}
			else
			{
				Point startPoint = line.StartPoint;
				x2 = startPoint.X;
			}
			double p = x2;
			double x3 = midPoint.X;
			Point generationPoint3 = line.GenerationPoint;
			double x4;
			if (!(x3 < generationPoint3.X))
			{
				Point endPoint = line.EndPoint;
				x4 = endPoint.X;
			}
			else
			{
				Point generationPoint4 = line.GenerationPoint;
				x4 = generationPoint4.X;
			}
			double p2 = x4;
			double x5 = midPoint.X;
			Size gridSize = AutoRouter.Options.GridSize;
			midPoint.X = SnapPointToGrid(p, p2, x5, gridSize.Width);
		}
		else
		{
			double y = midPoint.Y;
			Point generationPoint5 = line.GenerationPoint;
			double y2;
			if (!(y < generationPoint5.Y))
			{
				Point generationPoint6 = line.GenerationPoint;
				y2 = generationPoint6.Y;
			}
			else
			{
				Point startPoint2 = line.StartPoint;
				y2 = startPoint2.Y;
			}
			double p3 = y2;
			double y3 = midPoint.Y;
			Point generationPoint7 = line.GenerationPoint;
			double y4;
			if (!(y3 < generationPoint7.Y))
			{
				Point endPoint2 = line.EndPoint;
				y4 = endPoint2.Y;
			}
			else
			{
				Point generationPoint8 = line.GenerationPoint;
				y4 = generationPoint8.Y;
			}
			double p4 = y4;
			double y5 = midPoint.Y;
			Size gridSize2 = AutoRouter.Options.GridSize;
			midPoint.Y = SnapPointToGrid(p3, p4, y5, gridSize2.Height);
		}
		return midPoint;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private bool SourceDestinationDirectionMismatch()
	{
		bool flag = AutoRouter.StartDirection.IsWireDirectionHorizontal();
		bool flag2 = AutoRouter.StartDirection.IsWireDirectionVertical();
		bool flag3 = AutoRouter.EndDirection.IsWireDirectionHorizontal();
		bool flag4 = AutoRouter.EndDirection.IsWireDirectionVertical();
		if ((!flag || !flag2) && (!flag3 || !flag4))
		{
			if (flag)
			{
				return flag4;
			}
			return false;
		}
		return true;
	}

	protected virtual EscapePoint InsertInitialEscapePoint(Point point, SeedPointInfo goals, int sourceLineIndex, LineListType sourceLineList, Point initialPoint, int numberOfCrossings, int penalty, int weight)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		EscapePoint escapePoint = new EscapePoint(point, goals, sourceLineList, sourceLineIndex, Scorer.DistanceScore(point, initialPoint), 0, numberOfCrossings, penalty, weight, AutoRouter);
		if (escapePoint.LineListTypeToBeGenerated.IsSourceList())
		{
			SourceEscapeQ.EnQueue(escapePoint);
		}
		else
		{
			DestinationEscapeQ.EnQueue(escapePoint);
		}
		return escapePoint;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "source", Justification = "TODO")]
	private static void AddAdditionalEndPoints(Point hotPoint, List<Point> bendPoints, RoutingLineSegment lineSegment, LineListType lineSegmentListType, bool source)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!bendPoints.Any() || bendPoints.Last() != hotPoint)
		{
			Point val = hotPoint;
			if (lineSegmentListType.IsHorizontalList())
			{
				Point generationPoint = lineSegment.GenerationPoint;
				val.Y = generationPoint.Y;
			}
			else
			{
				Point generationPoint2 = lineSegment.GenerationPoint;
				val.X = generationPoint2.X;
			}
			if (bendPoints.Count == 0 || bendPoints.Last() != val)
			{
				bendPoints.Add(val);
			}
			if (bendPoints.Last() != hotPoint)
			{
				bendPoints.Add(hotPoint);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void CalculateSeedPointsOnWireJoints(IEnumerable<JointInfo> jointsEnumerable, SeedPointInfo seedPoints, WireRouteDirections directions)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		List<JointInfo> list = jointsEnumerable.ToList();
		foreach (JointInfo item3 in list)
		{
			bool flag = directions.IsWireDirectionHorizontal();
			bool flag2 = directions.IsWireDirectionVertical();
			Point point = item3.Point;
			if (flag2)
			{
				SeedPoint item = new SeedPoint
				{
					Hint = LineListType.SourceVertical,
					Point = point,
					Location = PointLocation.OnWireJoint
				};
				seedPoints.SeedPoints.Add(item);
			}
			if (flag)
			{
				SeedPoint item2 = new SeedPoint
				{
					Hint = LineListType.SourceHorizontal,
					Point = point,
					Location = PointLocation.OnWireJoint
				};
				seedPoints.SeedPoints.Add(item2);
			}
		}
	}

	private void FindSeedPointAndHintDirections(Point startOffset, Point endOffset)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		Point startPoint = AutoRouter.StartPoint;
		double x = startPoint.X;
		Point endPoint = AutoRouter.EndPoint;
		Math.Min(x, endPoint.X);
		Point startPoint2 = AutoRouter.StartPoint;
		double x2 = startPoint2.X;
		Point endPoint2 = AutoRouter.EndPoint;
		Math.Max(x2, endPoint2.X);
		Size gridSize = AutoRouter.Options.GridSize;
		Point endPoint3 = AutoRouter.EndPoint;
		double num = endPoint3.X;
		Point endPoint4 = AutoRouter.EndPoint;
		double num2 = endPoint4.Y;
		Point startPoint3 = AutoRouter.StartPoint;
		double x3 = startPoint3.X;
		Point endPoint5 = AutoRouter.EndPoint;
		if (x3 < endPoint5.X)
		{
			num -= gridSize.Width;
		}
		Point startPoint4 = AutoRouter.StartPoint;
		double y = startPoint4.Y;
		Point endPoint6 = AutoRouter.EndPoint;
		if (y < endPoint6.Y)
		{
			num2 -= gridSize.Height;
		}
		Rect endRect = default;
		ref Rect reference = ref endRect;
		reference = new Rect(num, num2, gridSize.Width, gridSize.Height);
		Point startPoint5 = AutoRouter.StartPoint;
		double num3 = startPoint5.X;
		Point startPoint6 = AutoRouter.StartPoint;
		double num4 = startPoint6.Y;
		Point startPoint7 = AutoRouter.StartPoint;
		double x4 = startPoint7.X;
		Point endPoint7 = AutoRouter.EndPoint;
		if (x4 > endPoint7.X)
		{
			num3 -= gridSize.Width;
		}
		Point startPoint8 = AutoRouter.StartPoint;
		double y2 = startPoint8.Y;
		Point endPoint8 = AutoRouter.EndPoint;
		if (y2 > endPoint8.Y)
		{
			num4 -= gridSize.Height;
		}
		Rect startRect = default;
		ref Rect reference2 = ref startRect;
		reference2 = new Rect(num3, num4, gridSize.Width, gridSize.Height);
		FindMainSeedPointAndHint(DestinationSeedPointInfo, endOffset, AutoRouter.EndTerminal, source: false);
		FindMainSeedPointAndHint(SourceSeedPointInfo, startOffset, AutoRouter.StartTerminal, source: true);
		if (AutoRouter.Options.ConsiderJointPointsAsEndSeedPoints)
		{
			Diagram diagram = AutoRouter.EndWire.Diagram;
			_ = diagram.RootDiagram;
			IEnumerable<JointInfo> jointsEnumerable = AutoRouter.EndWire.Joints.Where((JointInfo j) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				return j.IsAValidEndJoint(endRect, AutoRouter);
			});
			CalculateSeedPointsOnWireJoints(jointsEnumerable, DestinationSeedPointInfo, AutoRouter.EndDirection);
			DestinationSeedPointInfo.Sort(AutoRouter.EndPoint);
		}
		if (AutoRouter.Options.ConsiderJointPointsAsStartSeedPoints)
		{
			IEnumerable<JointInfo> jointsEnumerable2 = AutoRouter.StartWire.Joints.Where((JointInfo j) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return j.IsAValidStartJoint(startRect, endRect, AutoRouter);
			});
			CalculateSeedPointsOnWireJoints(jointsEnumerable2, SourceSeedPointInfo, AutoRouter.StartDirection);
			SourceSeedPointInfo.Sort(AutoRouter.StartPoint);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void FindMainSeedPointAndHint(SeedPointInfo routePoints, Point offset, Terminal terminal, bool source)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		Point val = default;
		LineListType lineListType = LineListType.InvalidDirection;
		if (terminal != null && (!source || IsStartPointTerminalPoint(offset)))
		{
			Point val2 = (source ? AutoRouter.StartTerminalHotPoint : AutoRouter.EndTerminalHotPoint);
			val2.X = offset.X + val2.X;
			val2.Y = offset.Y + val2.Y;
			routePoints.HotPoint = val2;
			val = val2;
			WireRouteDirections direction = (source ? AutoRouter.StartDirection : AutoRouter.EndDirection);
			lineListType = ((!direction.IsWireDirectionHorizontal()) ? (source ? LineListType.SourceVertical : LineListType.DestinationVertical) : ((!source) ? LineListType.DestinationHorizontal : LineListType.SourceHorizontal));
			AdjustForTermBoundsAndWhisker(terminal, ref val, ref lineListType, offset, source);
			val = AdjustSeedPointOverlapWithObstacle(val, terminal);
			routePoints.SeedPoints.Add(new SeedPoint
			{
				Hint = lineListType,
				Point = val,
				Location = PointLocation.OnTerminal
			});
			if (!source && AutoRouter.EndDirection == WireRouteDirections.Any)
			{
				routePoints.SeedPoints.Add(new SeedPoint
				{
					Hint = lineListType.GetOtherList(),
					Point = val,
					Location = PointLocation.OnTerminal
				});
			}
			return;
		}
		val = (source ? AutoRouter.StartPoint : AutoRouter.EndPoint);
		val = AdjustSeedPointOverlapWithObstacle(val);
		WireRouteDirections direction2 = (source ? AutoRouter.StartDirection : AutoRouter.EndDirection);
		if (direction2.IsWireDirectionHorizontal())
		{
			lineListType = ((!source) ? LineListType.DestinationHorizontal : LineListType.SourceHorizontal);
			routePoints.HotPoint = val;
			routePoints.SeedPoints.Add(new SeedPoint
			{
				Hint = lineListType,
				Point = val,
				Location = PointLocation.OutSide
			});
			if (!source && AutoRouter.Purpose == WireRoutingPurpose.PreviewToggle && AutoRouter.StartDiagram != AutoRouter.EndDiagram)
			{
				RoutingLineSegment line = AutoRouter.CreateRoutingLineSegment(routePoints.SeedPoints[0].Point, horizontal: false, new Point(CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsTop), new Point(CalculatedDiagramBoundsRight, CalculatedDiagramBoundsBottom));
				bool possibleWithinLimits = true;
				Point val3 = val.RoundToGrid(line, floor: true, AutoRouter, out possibleWithinLimits);
				if (possibleWithinLimits && val3 != val)
				{
					routePoints.SeedPoints.Add(new SeedPoint
					{
						Hint = lineListType,
						Point = val3,
						Location = PointLocation.OutSide
					});
				}
				Point val4 = val.RoundToGrid(line, floor: false, AutoRouter, out possibleWithinLimits);
				if (possibleWithinLimits && val4 != val)
				{
					routePoints.SeedPoints.Add(new SeedPoint
					{
						Hint = lineListType,
						Point = val4,
						Location = PointLocation.OutSide
					});
				}
			}
		}
		if (direction2.IsWireDirectionVertical())
		{
			lineListType = (source ? LineListType.SourceVertical : LineListType.DestinationVertical);
			routePoints.HotPoint = val;
			routePoints.SeedPoints.Add(new SeedPoint
			{
				Hint = lineListType,
				Point = val,
				Location = PointLocation.OutSide
			});
			if (!source && AutoRouter.Purpose == WireRoutingPurpose.PreviewToggle && AutoRouter.StartDiagram != AutoRouter.EndDiagram)
			{
				RoutingLineSegment line2 = AutoRouter.CreateRoutingLineSegment(routePoints.SeedPoints[0].Point, horizontal: true, new Point(CalculatedDiagramBoundsLeft, CalculatedDiagramBoundsTop), new Point(CalculatedDiagramBoundsRight, CalculatedDiagramBoundsBottom));
				Point val5 = val.RoundToGrid(line2, floor: true, AutoRouter, out var possibleWithinLimits2);
				if (possibleWithinLimits2 && val5 != val)
				{
					routePoints.SeedPoints.Add(new SeedPoint
					{
						Hint = lineListType,
						Point = val5,
						Location = PointLocation.OutSide
					});
				}
				Point val6 = val.RoundToGrid(line2, floor: false, AutoRouter, out possibleWithinLimits2);
				if (possibleWithinLimits2 && val6 != val)
				{
					routePoints.SeedPoints.Add(new SeedPoint
					{
						Hint = lineListType,
						Point = val6,
						Location = PointLocation.OutSide
					});
				}
			}
		}
		if (routePoints.SeedPoints.Count == 0)
		{
			lineListType = ((!source) ? LineListType.DestinationHorizontal : LineListType.SourceHorizontal);
			routePoints.HotPoint = val;
			routePoints.SeedPoints.Add(new SeedPoint
			{
				Hint = lineListType,
				Point = val,
				Location = PointLocation.OutSide
			});
		}
	}

	private bool IsStartPointTerminalPoint(Point offset)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Point startTerminalHotPoint = AutoRouter.StartTerminalHotPoint;
		Point startPoint = AutoRouter.StartPoint;
		startTerminalHotPoint.X += offset.X;
		startTerminalHotPoint.Y += offset.Y;
		if (WireJoint.JointEqual(startPoint.X, startTerminalHotPoint.X))
		{
			return WireJoint.JointEqual(startPoint.Y, startTerminalHotPoint.Y);
		}
		return false;
	}

	public virtual Point AdjustSeedPointOverlapWithObstacle(Point mainSeedPoint)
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
			Point val2 = Obstacles.AdjustPointIfOverlapWithObstacle(val, list[i], floor, iterateAllObstacles: false);
			if (val2 != val)
			{
				num++;
				mainSeedPoint = val2;
				break;
			}
		}
		return mainSeedPoint;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected virtual Point AdjustSeedPointOverlapWithObstacle(Point mainSeedPoint, Terminal terminal)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = null;
		if (terminal is WireableTerminal)
		{
			wireableTerminal = (WireableTerminal)terminal;
		}
		else if (terminal is WireTerminal)
		{
			WireTerminal wireTerminal = terminal as WireTerminal;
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
		mainSeedPoint = Obstacles.AdjustPointIfOverlapWithObstacle(mainSeedPoint, faceListType, floor, iterateAllObstacles: false);
		return mainSeedPoint;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void AdjustForTermBoundsAndWhisker(Terminal terminal, ref Point seedPoint, ref LineListType hint, Point offset, bool source)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = null;
		double whiskerDistanceX = AutoRouter.Options.WhiskerDistanceX;
		double whiskerDistanceY = AutoRouter.Options.WhiskerDistanceY;
		if (terminal is WireableTerminal)
		{
			wireableTerminal = (WireableTerminal)terminal;
		}
		else if (terminal is WireTerminal)
		{
			WireTerminal wireTerminal = terminal as WireTerminal;
			wireableTerminal = wireTerminal.ConnectedWireableTerminal;
		}
		Rect bounds;
		if (wireableTerminal.Parent is Node node)
		{
			bounds = node.Bounds;
			bounds.X += offset.X;
			bounds.Y += offset.Y;
		}
		else
		{
			BorderNode borderNode = wireableTerminal.Parent as BorderNode;
			Structure structure = borderNode.Parent as Structure;
			Diagram diagram = structure.Diagram;
			Rect bounds2 = structure.Bounds;
			double x = bounds2.X;
			Rect bounds3 = structure.Bounds;
			Point val = diagram.TransformPoint(new Point(x, bounds3.Y), structure.Diagram.RootDiagram);
			bounds = borderNode.Bounds;
			bounds.X += val.X;
			bounds.Y += val.Y;
		}
		switch (wireableTerminal.Side)
		{
		case TerminalSide.Right:
			seedPoint.X = bounds.Right + whiskerDistanceX;
			if (!AutoRouter.Options.FollowUserDirection)
			{
				hint = ((!source) ? LineListType.DestinationHorizontal : LineListType.SourceHorizontal);
			}
			break;
		case TerminalSide.Left:
			seedPoint.X = bounds.Left - whiskerDistanceX;
			if (!AutoRouter.Options.FollowUserDirection)
			{
				hint = ((!source) ? LineListType.DestinationHorizontal : LineListType.SourceHorizontal);
			}
			break;
		case TerminalSide.Top:
			seedPoint.Y = bounds.Top - whiskerDistanceY;
			if (!AutoRouter.Options.FollowUserDirection)
			{
				hint = (source ? LineListType.SourceVertical : LineListType.DestinationVertical);
			}
			break;
		case TerminalSide.Bottom:
			seedPoint.Y = bounds.Bottom + whiskerDistanceY;
			if (!AutoRouter.Options.FollowUserDirection)
			{
				hint = (source ? LineListType.SourceVertical : LineListType.DestinationVertical);
			}
			break;
		}
	}
}
