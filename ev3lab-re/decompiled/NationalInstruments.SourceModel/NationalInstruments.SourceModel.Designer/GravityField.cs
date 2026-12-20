using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public static class GravityField
{
	public static readonly double DefaultGravityDistance = 30.0;

	public static bool Gravitate(this IViewElement planet, IViewElement satellite, double distance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = planet.Bounds.Inflated(distance, distance);
		Rect rect2 = planet.Bounds.Inflated(-1.0 * distance, -1.0 * distance);
		if (!rect.IntersectsWith(satellite.Bounds) || rect2.Contains(satellite.Bounds))
		{
			return false;
		}
		Placement bestPlacementAlignment = DesignerNodeHelpers.GetBestPlacementAlignment(planet.Bounds, satellite.Bounds, out var distance2);
		if (distance2 < distance)
		{
			Point preferredRelativePosition = UIHelpers.GetPreferredRelativePosition(planet.Bounds, satellite.Bounds.Size(), bestPlacementAlignment, default, forceOffset: false);
			satellite.Left = preferredRelativePosition.X;
			satellite.Top = preferredRelativePosition.Y;
		}
		else
		{
			switch (bestPlacementAlignment)
			{
			case Placement.RightOfTopRight:
			case Placement.RightOfCenterRight:
			case Placement.RightOfBottomRight:
			{
				Rect bounds6 = planet.Bounds;
				satellite.Left = bounds6.Right;
				break;
			}
			case Placement.LeftOfTopLeft:
			case Placement.LeftOfCenterLeft:
			case Placement.LeftOfBottomLeft:
			{
				Rect bounds4 = planet.Bounds;
				double left = bounds4.Left;
				Rect bounds5 = satellite.Bounds;
				satellite.Left = left - bounds5.Width;
				break;
			}
			case Placement.AboveTopLeft:
			case Placement.AboveCenter:
			case Placement.AboveTopRight:
			{
				Rect bounds2 = planet.Bounds;
				double top = bounds2.Top;
				Rect bounds3 = satellite.Bounds;
				satellite.Top = top - bounds3.Height;
				break;
			}
			case Placement.BelowCenter:
			case Placement.BelowBottomLeft:
			case Placement.BelowBottomRight:
			{
				Rect bounds = planet.Bounds;
				satellite.Top = bounds.Bottom;
				break;
			}
			}
		}
		return true;
	}
}
