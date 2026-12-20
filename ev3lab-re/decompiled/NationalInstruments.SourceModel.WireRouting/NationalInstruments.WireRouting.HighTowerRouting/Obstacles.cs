using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

public class Obstacles
{
	private List<VerticalFace> AllLeftFaces { get; set; }

	private List<VerticalFace> AllRightFaces { get; set; }

	private List<HorizontalFace> AllTopFaces { get; set; }

	private List<HorizontalFace> AllBottomFaces { get; set; }

	internal List<VerticalFace> LeftFaces { get; private set; }

	internal List<VerticalFace> RightFaces { get; private set; }

	internal List<HorizontalFace> TopFaces { get; private set; }

	internal List<HorizontalFace> BottomFaces { get; private set; }

	internal HightowerRouter AutoRouter { get; private set; }

	private WireSegmentInfo EndWireSegment { get; set; }

	private void Insert(Rect outerRectangle, Rect innerRectangle, int horizontalCushion, int verticalCushion, TunnelableWeight tunnelable, int weight, string ownerId)
	{
		outerRectangle.X -= (double)horizontalCushion;
		checked
		{
			outerRectangle.Width += (double)(2 * horizontalCushion);
			outerRectangle.Y -= (double)verticalCushion;
			outerRectangle.Height += (double)(2 * verticalCushion);
		}
		int num = (int)(innerRectangle.X - outerRectangle.X);
		int num2 = (int)(outerRectangle.Right - innerRectangle.Right);
		int num3 = (int)(innerRectangle.Y - outerRectangle.Y);
		int num4 = (int)(outerRectangle.Bottom - innerRectangle.Bottom);
		VerticalFace item = new VerticalFace(outerRectangle.Left, outerRectangle.Top, outerRectangle.Bottom, outerRectangle.Width, num, tunnelable, weight, ownerId);
		VerticalFace item2 = new VerticalFace(outerRectangle.Right - (double)num2, outerRectangle.Top, outerRectangle.Bottom, outerRectangle.Width, num2, tunnelable, weight, ownerId);
		HorizontalFace item3 = new HorizontalFace(outerRectangle.Top, outerRectangle.Left, outerRectangle.Right, outerRectangle.Height, num3, tunnelable, weight, ownerId);
		HorizontalFace item4 = new HorizontalFace(outerRectangle.Bottom - (double)num4, outerRectangle.Left, outerRectangle.Right, outerRectangle.Height, num4, tunnelable, weight, ownerId);
		LeftFaces.Add(item);
		RightFaces.Add(item2);
		TopFaces.Add(item3);
		BottomFaces.Add(item4);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Rect ConstructValidRectangle(WireJoint joint)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Rect(joint.X, joint.Y, 0.0, 0.0);
	}

	private double RayBack<T>(double rayStartCoordinate, double rayConstCoordinate, List<T> faceList, ref int obstacleIndex, List<CrossingCoordinate> crossingsList)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		num = FindFaceIndex(rayStartCoordinate, rayConstCoordinate, faceList, forward: false);
		Face face = null;
		Face face2 = null;
		while (num >= 0)
		{
			face = ListRetrieveElement(faceList, num);
			if (rayConstCoordinate >= face.End1 && rayConstCoordinate <= face.End2 && rayStartCoordinate >= face.ConstantCoordinate)
			{
				break;
			}
			num--;
		}
		Face face3 = face;
		Size gridSize = AutoRouter.Options.GridSize;
		if (face3.IsTunnelable(rayConstCoordinate, gridSize.Width) && num > 0)
		{
			if (crossingsList != null && face.Tunnelable == TunnelableWeight.Translucent)
			{
				CrossingCoordinate item = new CrossingCoordinate(face);
				crossingsList.Insert(0, item);
			}
			bool flag = false;
			int num2 = num;
			while (!flag && num2 > 0)
			{
				for (num2--; num2 >= 0; num2--)
				{
					face2 = ListRetrieveElement(faceList, num2);
					if (face2.End1 <= rayConstCoordinate && rayConstCoordinate <= face2.End2)
					{
						break;
					}
				}
				num = num2;
				face = face2;
				if (crossingsList != null && face.Tunnelable == TunnelableWeight.Translucent)
				{
					CrossingCoordinate item2 = new CrossingCoordinate(face);
					crossingsList.Insert(0, item2);
				}
				Face face4 = face2;
				Size gridSize2 = AutoRouter.Options.GridSize;
				if (!face4.IsTunnelable(rayConstCoordinate, gridSize2.Width) || num2 == 0)
				{
					flag = true;
				}
			}
		}
		obstacleIndex = num;
		if (face.ConstantCoordinate + face.FrontCushion < rayStartCoordinate)
		{
			return face.ConstantCoordinate + face.FrontCushion;
		}
		return rayStartCoordinate;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Face ListRetrieveElement<T>(List<T> faceList, int i)
	{
		return faceList[i] as Face;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "rayConstCoord", Justification = "TODO")]
	private int FindFaceIndex<T>(double rayStartCoord, double rayConstCoord, List<T> faceList, bool forward)
	{
		int count = faceList.Count;
		Face face = null;
		int i = ListBinSearch(faceList, rayStartCoord);
		if (i < 0)
		{
			i = -i - 1;
			if (i == count || (i > 0 && !forward))
			{
				i--;
			}
		}
		else if (forward)
		{
			while (i > 0)
			{
				int i2 = i - 1;
				face = ListRetrieveElement(faceList, i2);
				if (face.ConstantCoordinate != rayStartCoord)
				{
					break;
				}
				i--;
			}
		}
		else
		{
			for (; i < count - 1; i++)
			{
				int i3 = i + 1;
				face = ListRetrieveElement(faceList, i3);
				if (face.ConstantCoordinate != rayStartCoord)
				{
					break;
				}
			}
		}
		if (i >= 0)
		{
		}
		return i;
	}

	private double RayForward<T>(double rayStartCoordinate, double rayConstCoordinate, List<T> faceList, ref int obstacleIndex, List<CrossingCoordinate> crossingsList)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int count = faceList.Count;
		num = FindFaceIndex(rayStartCoordinate, rayConstCoordinate, faceList, forward: true);
		Face face = null;
		Face face2 = null;
		for (; num <= count - 1; num++)
		{
			face = ListRetrieveElement(faceList, num);
			if (rayConstCoordinate >= face.End1 && rayConstCoordinate <= face.End2 && rayStartCoordinate <= face.ConstantCoordinate)
			{
				break;
			}
		}
		Face face3 = face;
		Size gridSize = AutoRouter.Options.GridSize;
		if (face3.IsTunnelable(rayConstCoordinate, gridSize.Width) && num < count - 1)
		{
			if (crossingsList != null && face.Tunnelable == TunnelableWeight.Translucent)
			{
				CrossingCoordinate item = new CrossingCoordinate(face);
				crossingsList.Add(item);
			}
			bool flag = false;
			int i = num;
			while (!flag && i < count - 1)
			{
				for (i++; i < count; i++)
				{
					face2 = ListRetrieveElement(faceList, i);
					if (rayConstCoordinate >= face2.End1 && rayConstCoordinate <= face2.End2 && rayStartCoordinate <= face.ConstantCoordinate)
					{
						break;
					}
				}
				num = i;
				face = face2;
				if (crossingsList != null && face.Tunnelable == TunnelableWeight.Translucent)
				{
					CrossingCoordinate item2 = new CrossingCoordinate(face);
					crossingsList.Add(item2);
				}
				Face face4 = face2;
				Size gridSize2 = AutoRouter.Options.GridSize;
				if (!face4.IsTunnelable(rayConstCoordinate, gridSize2.Width) || i == count - 1)
				{
					flag = true;
				}
			}
		}
		obstacleIndex = num;
		if (face.ConstantCoordinate > rayStartCoordinate)
		{
			return face.ConstantCoordinate;
		}
		return rayStartCoordinate;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void Insert(Rect rectangle, Thickness thickness, string ownerId)
	{
		int num = (int)thickness.Right;
		int num2 = (int)thickness.Bottom;
		VerticalFace item = new VerticalFace(rectangle.Left, rectangle.Top, rectangle.Bottom, rectangle.Width, (int)thickness.Left, TunnelableWeight.Transparent, 0, ownerId);
		VerticalFace item2 = new VerticalFace(rectangle.Right - (double)num, rectangle.Top, rectangle.Bottom, rectangle.Width, num, TunnelableWeight.Transparent, 0, ownerId);
		HorizontalFace item3 = new HorizontalFace(rectangle.Top, rectangle.Left, rectangle.Right, rectangle.Height, (int)thickness.Top, TunnelableWeight.Transparent, 0, ownerId);
		HorizontalFace item4 = new HorizontalFace(rectangle.Bottom - (double)num2, rectangle.Left, rectangle.Right, rectangle.Height, num2, TunnelableWeight.Transparent, 0, ownerId);
		LeftFaces.Add(item);
		RightFaces.Add(item2);
		TopFaces.Add(item3);
		BottomFaces.Add(item4);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "thickness", Justification = "TODO")]
	private void InsertCorners(Rect rect, Thickness thickness, string ownerId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		Size gridSize = AutoRouter.Options.GridSize;
		double num = gridSize.Width * 2.0;
		Size gridSize2 = AutoRouter.Options.GridSize;
		double num2 = gridSize2.Height * 2.0;
		Rect rectangle = new Rect(rect.Left, rect.Top, num, num2);
		Rect rectangle2 = new Rect(rect.Right - num, rect.Top, num, num2);
		Rect rectangle3 = new Rect(rect.Left, rect.Bottom - num2, num, num2);
		Rect rectangle4 = new Rect(rect.Right - num, rect.Bottom - num2, num, num2);
		Insert(rectangle, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, reversed: false, ownerId);
		Insert(rectangle2, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, reversed: false, ownerId);
		Insert(rectangle3, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, reversed: false, ownerId);
		Insert(rectangle4, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, reversed: false, ownerId);
		Rect rectangle5 = new Rect(rect.Left, rect.Top, num, rect.Height);
		Rect rectangle6 = new Rect(rect.Right - num, rect.Top, num, rect.Height);
		Rect rectangle7 = new Rect(rect.Left, rect.Top, rect.Width, num2);
		Rect rectangle8 = new Rect(rect.Left, rect.Bottom - num2, rect.Width, num2);
		Insert(rectangle5, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Translucent, 5, reversed: false, ownerId);
		Insert(rectangle6, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Translucent, 5, reversed: false, ownerId);
		Insert(rectangle7, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Translucent, 5, reversed: false, ownerId);
		Insert(rectangle8, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Translucent, 5, reversed: false, ownerId);
	}

	private void AdjustPointIfOverlapWithBackObstacle<T>(double constantCoordinate, ref double variableCoordinate, List<T> faceList, bool floor, int cushion, bool iterateAllObstacles)
	{
		int i = 0;
		_ = faceList.Count;
		if (floor)
		{
			for (i = ((!iterateAllObstacles) ? FindFaceIndex(variableCoordinate, constantCoordinate, faceList, forward: false) : (faceList.Count - 1)); i >= 0; i--)
			{
				Face face = ListRetrieveElement(faceList, i);
				if (constantCoordinate.IsInBetween(face.End1, face.End2) && variableCoordinate.IsInBetween(face.ConstantCoordinate, face.ConstantCoordinate + face.FrontCushion) && face.Tunnelable != TunnelableWeight.TunnelEntryOnly)
				{
					variableCoordinate = face.ConstantCoordinate - (double)cushion;
					if (!iterateAllObstacles)
					{
						break;
					}
				}
			}
			return;
		}
		if (!iterateAllObstacles)
		{
			i = FindFaceIndex(variableCoordinate, constantCoordinate, faceList, forward: false);
		}
		for (; i < faceList.Count; i++)
		{
			Face face2 = ListRetrieveElement(faceList, i);
			if (constantCoordinate.IsInBetween(face2.End1, face2.End2) && variableCoordinate.IsInBetween(face2.ConstantCoordinate, face2.ConstantCoordinate + face2.FrontCushion) && face2.Tunnelable != TunnelableWeight.TunnelEntryOnly)
			{
				variableCoordinate = face2.ConstantCoordinate + face2.FrontCushion + (double)cushion;
				if (!iterateAllObstacles)
				{
					break;
				}
			}
		}
	}

	private void AdjustPointIfOverlapWithForwardObstacle<T>(double constantCoordinate, ref double variableCoordinate, List<T> faceList, bool floor, int cushion, bool iterateAllObstacles)
	{
		int i = 0;
		_ = faceList.Count;
		if (floor)
		{
			for (i = ((!iterateAllObstacles) ? FindFaceIndex(variableCoordinate, constantCoordinate, faceList, forward: false) : (faceList.Count - 1)); i >= 0; i--)
			{
				Face face = ListRetrieveElement(faceList, i);
				if (constantCoordinate.IsInBetween(face.End1, face.End2) && variableCoordinate.IsInBetween(face.ConstantCoordinate, face.ConstantCoordinate + face.FrontCushion))
				{
					variableCoordinate = face.ConstantCoordinate - (double)cushion;
					if (!iterateAllObstacles)
					{
						break;
					}
				}
			}
			return;
		}
		if (!iterateAllObstacles)
		{
			i = FindFaceIndex(variableCoordinate, constantCoordinate, faceList, forward: false);
		}
		for (; i < faceList.Count; i++)
		{
			Face face2 = ListRetrieveElement(faceList, i);
			if (constantCoordinate.IsInBetween(face2.End1, face2.End2) && variableCoordinate.IsInBetween(face2.ConstantCoordinate, face2.ConstantCoordinate + face2.FrontCushion))
			{
				variableCoordinate = face2.ConstantCoordinate + face2.FrontCushion + (double)cushion;
				if (!iterateAllObstacles)
				{
					break;
				}
			}
		}
	}

	internal Rect Insert(Node node, Point offset)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		IList<WireableTerminal> wireableTerminals = node.WireableTerminals;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		if (AutoRouter.Options.ProvideSpaceForUnconnectedTerminals)
		{
			foreach (WireableTerminal item in wireableTerminals)
			{
				if (!item.Connected)
				{
					if (item.Side == TerminalSide.Right)
					{
						num++;
					}
					else if (item.Side == TerminalSide.Left)
					{
						num2++;
					}
					else if (item.Side == TerminalSide.Top)
					{
						num3++;
					}
					else
					{
						num4++;
					}
				}
			}
		}
		double val = num2 * 3.0;
		Size gridSize = AutoRouter.Options.GridSize;
		num2 = Math.Min(val, gridSize.Width * 2.0);
		double val2 = num * 3.0;
		Size gridSize2 = AutoRouter.Options.GridSize;
		num = Math.Min(val2, gridSize2.Width * 2.0);
		double val3 = num3 * 3.0;
		Size gridSize3 = AutoRouter.Options.GridSize;
		num3 = Math.Min(val3, gridSize3.Height * 2.0);
		double val4 = num4 * 3.0;
		Size gridSize4 = AutoRouter.Options.GridSize;
		num4 = Math.Min(val4, gridSize4.Height * 2.0);
		Rect bounds = node.Bounds;
		Rect bounds2 = node.Bounds;
		bounds.X += offset.X - num2;
		bounds.Y += offset.Y - num3;
		bounds2.X += offset.X;
		bounds2.Y += offset.Y;
		bounds.Width += num + num2;
		bounds.Height += num3 + num4;
		Insert(bounds, bounds2, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, node.Identifier);
		return bounds;
	}

	internal void InsertTunnelOpenings(NestedDiagram diagram, Point offset)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (AutoRouter.Options.SnapTunnelsToGrid)
		{
			Rect bounds = diagram.Bounds;
			bounds.X = offset.X;
			bounds.Y = offset.Y;
			Insert(bounds, 1, 1, TunnelableWeight.TunnelEntryOnly, 0, reversed: false, diagram.Identifier);
			Insert(bounds, 1, 1, TunnelableWeight.TunnelEntryOnly, 0, reversed: true, diagram.Identifier);
		}
	}

	internal Rect Insert(Structure structure, Point offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = structure.Bounds;
		Rect bounds2 = structure.Bounds;
		bounds.X += offset.X;
		bounds.Y += offset.Y;
		double x = bounds2.X;
		double x2 = offset.X;
		Thickness outerBorderThickness = structure.OuterBorderThickness;
		bounds2.X = x + (x2 + outerBorderThickness.Left);
		double y = bounds2.Y;
		double y2 = offset.Y;
		Thickness outerBorderThickness2 = structure.OuterBorderThickness;
		bounds2.Y = y + (y2 + outerBorderThickness2.Top);
		double width = bounds2.Width;
		Thickness outerBorderThickness3 = structure.OuterBorderThickness;
		bounds2.Width = width - outerBorderThickness3.Right;
		double height = bounds2.Height;
		Thickness outerBorderThickness4 = structure.OuterBorderThickness;
		bounds2.Height = height - outerBorderThickness4.Bottom;
		Insert(bounds, bounds2, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, structure.Identifier);
		return bounds;
	}

	public void Insert(Wire wire, Point offset, bool joints, bool segments, bool checkOverlap, IEnumerable<WireSegment> nonObstructingSegments)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		if (joints)
		{
			List<WireJoint> list = new List<WireJoint>();
			if (nonObstructingSegments != null && nonObstructingSegments.Count() > 0)
			{
				foreach (WireSegment nonObstructingSegment in nonObstructingSegments)
				{
					list.Add(nonObstructingSegment.FirstJoint);
					list.Add(nonObstructingSegment.SecondJoint);
				}
			}
			list.Distinct();
			foreach (WireJoint joint in wire.Joints)
			{
				if (!list.Contains(joint))
				{
					Rect rectangle = ConstructValidRectangle(joint);
					rectangle.X += offset.X;
					rectangle.Y += offset.Y;
					InsertSameObstacleInMultipleLists(rectangle, AutoRouter.Options.WireHorizontalCushion, AutoRouter.Options.WireVerticalCushion, 0, horizontalSegment: false, wire.Identifier, isJoint: true);
				}
			}
		}
		if (!segments)
		{
			return;
		}
		foreach (WireSegment segment in wire.Segments)
		{
			Rect bounds = segment.Bounds;
			bounds.X += offset.X;
			bounds.Y += offset.Y;
			if ((nonObstructingSegments == null || !nonObstructingSegments.Contains(segment)) && (!checkOverlap || !bounds.Contains(AutoRouter.StartPoint) || !bounds.Contains(AutoRouter.EndPoint)))
			{
				InsertSameObstacleInMultipleLists(bounds, AutoRouter.Options.WireHorizontalCushion, AutoRouter.Options.WireVerticalCushion, 1, segment.Orientation == SpatialOrientation.Horizontal, wire.Identifier, isJoint: false);
			}
		}
	}

	internal void InsertFilteredEndWireSegments()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		if (AutoRouter.EndWire == null)
		{
			return;
		}
		WireInfo endWire = AutoRouter.EndWire;
		_ = endWire.Diagram.RootDiagram;
		Point val = AutoRouter.EndWire.Diagram.TransformPoint(default, AutoRouter.EndWire.Diagram.RootDiagram);
		foreach (WireSegmentInfo segment in endWire.Segments)
		{
			Point point = segment.SecondJoint.Point;
			Point point2 = segment.FirstJoint.Point;
			int num = 2;
			Rect rectangle = new Rect(Math.Min(point.X, point2.X) - (double)num, Math.Min(point.Y, point2.Y) - (double)num, Math.Abs(point.X - point2.X) + (double)(2 * num), Math.Abs(point.Y - point2.Y) + (double)(2 * num));
			rectangle.X += val.X;
			rectangle.Y += val.Y;
			if (!rectangle.Contains(AutoRouter.StartPoint) && !rectangle.Contains(AutoRouter.EndPoint))
			{
				Insert(rectangle, AutoRouter.Options.WireHorizontalCushion, AutoRouter.Options.WireVerticalCushion, TunnelableWeight.Translucent, 20, reversed: false, endWire.Identifier);
			}
		}
	}

	internal void Insert(BorderNode borderNode, Point offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = borderNode.Bounds;
		bounds.X += offset.X;
		bounds.Y += offset.Y;
		int num = ((borderNode.Docking == BorderNodeDocking.Left || borderNode.Docking == BorderNodeDocking.Right) ? 3 : 0);
		int num2 = ((borderNode.Docking == BorderNodeDocking.Top || borderNode.Docking == BorderNodeDocking.Bottom) ? 3 : 0);
		Insert(bounds, AutoRouter.Options.BlockHorizontalCushion + num2, AutoRouter.Options.BlockVerticalCushion + num, TunnelableWeight.Opaque, 0, reversed: false, borderNode.Identifier);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal void Insert(Diagram diagram, Point offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = diagram.Bounds;
		bounds.X += offset.X;
		bounds.Y += offset.Y;
		Insert(bounds, AutoRouter.Options.BlockHorizontalCushion, AutoRouter.Options.BlockVerticalCushion, TunnelableWeight.Opaque, 0, reversed: false, diagram.Identifier);
	}

	internal void Insert(Rect r, string ownerId)
	{
		VerticalFace item = new VerticalFace(r.Right, r.Top, r.Bottom, 5.0, AutoRouter.Options.WireHorizontalCushion, TunnelableWeight.Opaque, 0, ownerId);
		LeftFaces.Add(item);
		VerticalFace item2 = new VerticalFace(r.Left, r.Top, r.Bottom, 5.0, AutoRouter.Options.WireHorizontalCushion, TunnelableWeight.Opaque, 0, ownerId);
		RightFaces.Add(item2);
		HorizontalFace item3 = new HorizontalFace(r.Bottom, r.Left, r.Right, 5.0, AutoRouter.Options.WireVerticalCushion, TunnelableWeight.Opaque, 0, ownerId);
		TopFaces.Add(item3);
		HorizontalFace item4 = new HorizontalFace(r.Top, r.Left, r.Right, 5.0, AutoRouter.Options.WireHorizontalCushion, TunnelableWeight.Opaque, 0, ownerId);
		BottomFaces.Add(item4);
	}

	internal void Sort()
	{
		LeftFaces.Sort();
		RightFaces.Sort();
		TopFaces.Sort();
		BottomFaces.Sort();
	}

	internal Point RayLeft(Point escapePoint, ref int obstacleIndex, List<CrossingCoordinate> crossingsList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<VerticalFace> rightFaces = RightFaces;
		int obstacleIndex2 = 0;
		Point result = default;
		result.X = RayBack(escapePoint.X, escapePoint.Y, rightFaces, ref obstacleIndex2, crossingsList);
		result.Y = escapePoint.Y;
		obstacleIndex = obstacleIndex2;
		return result;
	}

	internal Point RayUp(Point escapePoint, ref int obstacleIndex, List<CrossingCoordinate> crossingsList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<HorizontalFace> bottomFaces = BottomFaces;
		int obstacleIndex2 = 0;
		Point result = default;
		result.Y = RayBack(escapePoint.Y, escapePoint.X, bottomFaces, ref obstacleIndex2, crossingsList);
		result.X = escapePoint.X;
		obstacleIndex = obstacleIndex2;
		return result;
	}

	internal Point RayRight(Point escapePoint, ref int obstacleIndex, List<CrossingCoordinate> crossingsList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<VerticalFace> leftFaces = LeftFaces;
		int obstacleIndex2 = 0;
		Point result = default;
		result.X = RayForward(escapePoint.X, escapePoint.Y, leftFaces, ref obstacleIndex2, crossingsList);
		result.Y = escapePoint.Y;
		obstacleIndex = obstacleIndex2;
		return result;
	}

	internal Point RayDown(Point escapePoint, ref int obstacleIndex, List<CrossingCoordinate> crossingsList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<HorizontalFace> topFaces = TopFaces;
		int obstacleIndex2 = 0;
		Point result = default;
		result.Y = RayForward(escapePoint.Y, escapePoint.X, topFaces, ref obstacleIndex2, crossingsList);
		result.X = escapePoint.X;
		obstacleIndex = obstacleIndex2;
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal int ListBinSearch<T>(List<T> faceList, double rayStartCoordinate)
	{
		if ((object)faceList.GetType() == typeof(List<HorizontalFace>))
		{
			List<HorizontalFace> list = faceList as List<HorizontalFace>;
			HorizontalFace horizontalFace = new HorizontalFace();
			horizontalFace.Y = rayStartCoordinate;
			return list.BinarySearch(horizontalFace);
		}
		List<VerticalFace> list2 = faceList as List<VerticalFace>;
		VerticalFace verticalFace = new VerticalFace();
		verticalFace.X = rayStartCoordinate;
		return list2.BinarySearch(verticalFace);
	}

	internal void InsertStructureBorderObstacles(List<Rect> bounds, Thickness thickness, Point offset, string ownerId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < bounds.Count; i++)
		{
			Rect val = bounds[i];
			val.X += offset.X;
			val.Y += offset.Y;
			if (i == bounds.Count - 1)
			{
				InsertCorners(val, thickness, ownerId);
			}
			else
			{
				Insert(val, AutoRouter.Options.BlockHorizontalCushion + (int)thickness.Right, AutoRouter.Options.BlockVerticalCushion + (int)thickness.Bottom, TunnelableWeight.Opaque, 0, reversed: false, ownerId);
			}
		}
	}

	public Point AdjustPointIfOverlapWithObstacle(Point seedPoint, FaceList faceListType, bool floor, bool iterateAllObstacles)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		double variableCoordinate;
		double num;
		if (faceListType == FaceList.Left || faceListType == FaceList.Right)
		{
			variableCoordinate = seedPoint.X;
			num = seedPoint.Y;
		}
		else
		{
			variableCoordinate = seedPoint.Y;
			num = seedPoint.X;
		}
		switch (faceListType)
		{
		case FaceList.Left:
		{
			List<VerticalFace> leftFaces = LeftFaces;
			AdjustPointIfOverlapWithBackObstacle(num, ref variableCoordinate, leftFaces, floor, AutoRouter.Options.WireVerticalCushion, iterateAllObstacles);
			break;
		}
		case FaceList.Right:
		{
			List<VerticalFace> rightFaces = RightFaces;
			AdjustPointIfOverlapWithForwardObstacle(num, ref variableCoordinate, rightFaces, floor, AutoRouter.Options.WireVerticalCushion, iterateAllObstacles);
			break;
		}
		case FaceList.Top:
		{
			List<HorizontalFace> topFaces = TopFaces;
			AdjustPointIfOverlapWithBackObstacle(num, ref variableCoordinate, topFaces, floor, AutoRouter.Options.WireHorizontalCushion, iterateAllObstacles);
			break;
		}
		case FaceList.Bottom:
		{
			List<HorizontalFace> bottomFaces = BottomFaces;
			AdjustPointIfOverlapWithForwardObstacle(num, ref variableCoordinate, bottomFaces, floor, AutoRouter.Options.WireHorizontalCushion, iterateAllObstacles);
			break;
		}
		}
		if (faceListType == FaceList.Left || faceListType == FaceList.Right)
		{
			seedPoint.X = variableCoordinate;
			seedPoint.Y = num;
		}
		else
		{
			seedPoint.Y = variableCoordinate;
			seedPoint.X = num;
		}
		return seedPoint;
	}

	internal void Clear()
	{
		LeftFaces.Clear();
		RightFaces.Clear();
		TopFaces.Clear();
		BottomFaces.Clear();
	}

	internal void BackupFaces()
	{
		AllLeftFaces = LeftFaces.ToList();
		AllRightFaces = RightFaces.ToList();
		AllTopFaces = TopFaces.ToList();
		AllBottomFaces = BottomFaces.ToList();
		FilterFaces(ignoreCopy: true);
		Sort();
	}

	internal void FilterFaces(bool ignoreCopy)
	{
		if (EndWireSegment == AutoRouter.EndWireSegment)
		{
			return;
		}
		if (AutoRouter.EndWire != null)
		{
			string endingWireId = AutoRouter.EndWire.Identifier;
			LeftFaces = AllLeftFaces.Where((VerticalFace f) => f.OwnerId != endingWireId).ToList();
			RightFaces = AllRightFaces.Where((VerticalFace f) => f.OwnerId != endingWireId).ToList();
			TopFaces = AllTopFaces.Where((HorizontalFace f) => f.OwnerId != endingWireId).ToList();
			BottomFaces = AllBottomFaces.Where((HorizontalFace f) => f.OwnerId != endingWireId).ToList();
			InsertFilteredEndWireSegments();
			Sort();
		}
		else if (!ignoreCopy)
		{
			LeftFaces = AllLeftFaces.ToList();
			RightFaces = AllRightFaces.ToList();
			TopFaces = AllTopFaces.ToList();
			BottomFaces = AllBottomFaces.ToList();
			Sort();
		}
		EndWireSegment = AutoRouter.EndWireSegment;
	}

	public Obstacles(HightowerRouter autoRouter)
	{
		LeftFaces = new List<VerticalFace>();
		RightFaces = new List<VerticalFace>();
		TopFaces = new List<HorizontalFace>();
		BottomFaces = new List<HorizontalFace>();
		AllLeftFaces = new List<VerticalFace>();
		AllRightFaces = new List<VerticalFace>();
		AllTopFaces = new List<HorizontalFace>();
		AllBottomFaces = new List<HorizontalFace>();
		AutoRouter = autoRouter;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tunnelable", Justification = "TODO")]
	public void Insert(Rect rectangle, int horizontalCushion, int verticalCushion, TunnelableWeight tunnelable, int weight, bool reversed, string ownerId)
	{
		rectangle.X -= (double)horizontalCushion;
		checked
		{
			rectangle.Width += (double)(2 * horizontalCushion);
			rectangle.Y -= (double)verticalCushion;
			rectangle.Height += (double)(2 * verticalCushion);
			VerticalFace item = new VerticalFace(rectangle.Left, rectangle.Top, rectangle.Bottom, rectangle.Width, horizontalCushion, tunnelable, weight, ownerId);
			VerticalFace item2 = new VerticalFace(rectangle.Right - (double)horizontalCushion, rectangle.Top, rectangle.Bottom, rectangle.Width, horizontalCushion, tunnelable, weight, ownerId);
			HorizontalFace item3 = new HorizontalFace(rectangle.Top, rectangle.Left, rectangle.Right, rectangle.Height, verticalCushion, tunnelable, weight, ownerId);
			HorizontalFace item4 = new HorizontalFace(rectangle.Bottom - (double)verticalCushion, rectangle.Left, rectangle.Right, rectangle.Height, verticalCushion, tunnelable, weight, ownerId);
			if (!reversed)
			{
				LeftFaces.Add(item);
				RightFaces.Add(item2);
				TopFaces.Add(item3);
				BottomFaces.Add(item4);
			}
			else
			{
				LeftFaces.Add(item2);
				RightFaces.Add(item);
				TopFaces.Add(item4);
				BottomFaces.Add(item3);
			}
		}
	}

	public void InsertSameObstacleInMultipleLists(Rect rectangle, int horizontalCushion, int verticalCushion, int weight, bool horizontalSegment, string ownerId, bool isJoint)
	{
		rectangle.X -= (double)horizontalCushion;
		checked
		{
			rectangle.Width += (double)(2 * horizontalCushion);
			rectangle.Y -= (double)verticalCushion;
			rectangle.Height += (double)(2 * verticalCushion);
			if (isJoint)
			{
				VerticalFace item = new VerticalFace(rectangle.X, rectangle.Top, rectangle.Bottom, rectangle.Width, rectangle.Width, TunnelableWeight.Opaque, weight, ownerId);
				HorizontalFace item2 = new HorizontalFace(rectangle.Top, rectangle.Left, rectangle.Right, rectangle.Height, rectangle.Height, TunnelableWeight.Opaque, weight, ownerId);
				TopFaces.Add(item2);
				BottomFaces.Add(item2);
				LeftFaces.Add(item);
				RightFaces.Add(item);
			}
			else if (horizontalSegment)
			{
				HorizontalFace item3 = new HorizontalFace(rectangle.Top, rectangle.Left, rectangle.Right, rectangle.Height, rectangle.Height, TunnelableWeight.Translucent, weight, ownerId);
				TopFaces.Add(item3);
				BottomFaces.Add(item3);
			}
			else
			{
				VerticalFace item4 = new VerticalFace(rectangle.Left, rectangle.Top, rectangle.Bottom, rectangle.Width, rectangle.Width, TunnelableWeight.Translucent, weight, ownerId);
				LeftFaces.Add(item4);
				RightFaces.Add(item4);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tunnelable", Justification = "TODO")]
	public void Insert(Rect rectangle, int horizontalCushion, int verticalCushion, TunnelableWeight tunnelable, bool reversed)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Insert(rectangle, horizontalCushion, verticalCushion, tunnelable, 1, reversed, string.Empty);
	}
}
