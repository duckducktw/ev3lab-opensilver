using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Modeling;

public static class IViewDiagramHelpers
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Iwantdiagram.")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static Point FindOpenSpace(this IViewDiagram diagram, IViewElement element, RelativeLocation toLook)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = element.Bounds;
		double x = bounds.X;
		Rect bounds2 = element.Bounds;
		double y = bounds2.Y;
		Rect location = element.Bounds;
		double num = 14.0;
		int num2 = 0;
		int num3 = 1;
		int num4 = 0;
		bool flag = (toLook & RelativeLocation.Left) != 0;
		bool flag2 = (toLook & RelativeLocation.Right) != 0;
		bool flag3 = (toLook & RelativeLocation.Above) != 0;
		bool flag4 = (toLook & RelativeLocation.Below) != 0;
		RelativeLocation relativeLocation = RelativeLocation.Above;
		if (!flag3)
		{
			if (flag4)
			{
				relativeLocation = RelativeLocation.Below;
			}
			else
			{
				relativeLocation = ((!flag) ? RelativeLocation.Right : RelativeLocation.Left);
			}
		}
		while ((!flag && !(location.X >= x)) || (!flag2 && !(location.X <= x)) || (!flag3 && !(location.Y >= y)) || (!flag4 && !(location.Y <= y)) || diagram.HitTest(location).Any((IViewElement other) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return other != element && other.Bounds.Overlaps(location);
		}))
		{
			num2++;
			bool flag5 = num2 == num3;
			if (flag5)
			{
				num2 = 0;
				num4++;
			}
			if (num4 == 2)
			{
				num3++;
				num4 = 0;
			}
			switch (relativeLocation)
			{
			case RelativeLocation.Left:
			{
				ref Rect reference4 = ref location;
				reference4.X -= num;
				if (flag5)
				{
					relativeLocation = RelativeLocation.Above;
				}
				break;
			}
			case RelativeLocation.Above:
			{
				ref Rect reference2 = ref location;
				reference2.Y -= num;
				if (flag5)
				{
					relativeLocation = RelativeLocation.Right;
				}
				break;
			}
			case RelativeLocation.Right:
			{
				ref Rect reference3 = ref location;
				reference3.X += num;
				if (flag5)
				{
					relativeLocation = RelativeLocation.Below;
				}
				break;
			}
			case RelativeLocation.Below:
			{
				ref Rect reference = ref location;
				reference.Y += num;
				if (flag5)
				{
					relativeLocation = RelativeLocation.Left;
				}
				break;
			}
			}
		}
		return new Point(location.X, location.Y);
	}
}
