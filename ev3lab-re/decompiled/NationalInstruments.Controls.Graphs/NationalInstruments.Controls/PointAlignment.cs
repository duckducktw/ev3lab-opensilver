using System;
using System.ComponentModel;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Primitives.Regions;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<PointAlignment>))]
public abstract class PointAlignment : EnumObject
{
	private sealed class AutoPointAlignment : PointAlignment
	{
		public override string Name => "Auto";

		internal override void PositionOnRegion(FrameworkElement elementToPosition, Point relativeCenter, double horizontalOffset, double verticalOffset)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			HorizontalAlignment horizontalAlignment = (HorizontalAlignment)((relativeCenter.X <= 0.5) ? 2 : 0);
			VerticalAlignment verticalAlignment = (VerticalAlignment)((!(relativeCenter.Y <= 0.5)) ? 2 : 0);
			PositionOnRegion(elementToPosition, relativeCenter, horizontalOffset, verticalOffset, horizontalAlignment, verticalAlignment);
		}
	}

	private sealed class NonePointAlignment : PointAlignment
	{
		public override string Name => "None";

		internal override void PositionOnRegion(FrameworkElement elementToPosition, Point relativeCenter, double horizontalOffset, double verticalOffset)
		{
		}
	}

	private sealed class PositionedPointAlignment : PointAlignment
	{
		private readonly string _name;

		private readonly HorizontalAlignment _horizontalAlignment;

		private readonly VerticalAlignment _verticalAlignment;

		public override string Name => _name;

		internal PositionedPointAlignment(string name, HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			_name = name;
			_horizontalAlignment = horizontalAlignment;
			_verticalAlignment = verticalAlignment;
		}

		internal override void PositionOnRegion(FrameworkElement elementToPosition, Point relativeCenter, double horizontalOffset, double verticalOffset)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			PositionOnRegion(elementToPosition, relativeCenter, horizontalOffset, verticalOffset, _horizontalAlignment, _verticalAlignment);
		}
	}

	private static readonly PointAlignment _autoInstance = new AutoPointAlignment();

	private static readonly PointAlignment _noneInstance = new NonePointAlignment();

	private static readonly PointAlignment _topLeftInstance = new PositionedPointAlignment("TopLeft", (HorizontalAlignment)0, (VerticalAlignment)0);

	private static readonly PointAlignment _topCenterInstance = new PositionedPointAlignment("TopCenter", (HorizontalAlignment)1, (VerticalAlignment)0);

	private static readonly PointAlignment _topRightInstance = new PositionedPointAlignment("TopRight", (HorizontalAlignment)2, (VerticalAlignment)0);

	private static readonly PointAlignment _middleLeftInstance = new PositionedPointAlignment("MiddleLeft", (HorizontalAlignment)0, (VerticalAlignment)1);

	private static readonly PointAlignment _middleCenterInstance = new PositionedPointAlignment("MiddleCenter", (HorizontalAlignment)1, (VerticalAlignment)1);

	private static readonly PointAlignment _middleRightInstance = new PositionedPointAlignment("MiddleRight", (HorizontalAlignment)2, (VerticalAlignment)1);

	private static readonly PointAlignment _bottomLeftInstance = new PositionedPointAlignment("BottomLeft", (HorizontalAlignment)0, (VerticalAlignment)2);

	private static readonly PointAlignment _bottomCenterInstance = new PositionedPointAlignment("BottomCenter", (HorizontalAlignment)1, (VerticalAlignment)2);

	private static readonly PointAlignment _bottomRightInstance = new PositionedPointAlignment("BottomRight", (HorizontalAlignment)2, (VerticalAlignment)2);

	public sealed override Type UnderlyingType => typeof(PointAlignment);

	public static PointAlignment Auto => _autoInstance;

	public static PointAlignment None => _noneInstance;

	public static PointAlignment TopLeft => _topLeftInstance;

	public static PointAlignment TopCenter => _topCenterInstance;

	public static PointAlignment TopRight => _topRightInstance;

	public static PointAlignment MiddleLeft => _middleLeftInstance;

	public static PointAlignment MiddleCenter => _middleCenterInstance;

	public static PointAlignment MiddleRight => _middleRightInstance;

	public static PointAlignment BottomLeft => _bottomLeftInstance;

	public static PointAlignment BottomCenter => _bottomCenterInstance;

	public static PointAlignment BottomRight => _bottomRightInstance;

	internal abstract void PositionOnRegion(FrameworkElement elementToPosition, Point relativeCenter, double horizontalOffset, double verticalOffset);

	private static void PositionOnRegion(FrameworkElement elementToPosition, Point relativeCenter, double horizontalOffset, double verticalOffset, HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		elementToPosition.Margin = new Thickness(horizontalOffset, verticalOffset, horizontalOffset, verticalOffset);
		RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)elementToPosition, relativeCenter.X);
		RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)elementToPosition, GetRelativeAlignment(horizontalAlignment));
		RegionPanel.SetRelativeVerticalPosition((UIElement)(object)elementToPosition, relativeCenter.Y);
		RegionPanel.SetRelativeVerticalAlignment((UIElement)(object)elementToPosition, GetRelativeAlignment(verticalAlignment));
	}

	private static RelativeAlignment GetRelativeAlignment(HorizontalAlignment alignment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return ((int)alignment) switch
		{
			0 => RelativeAlignment.Far, 
			2 => RelativeAlignment.Near, 
			_ => RelativeAlignment.Center, 
		};
	}

	private static RelativeAlignment GetRelativeAlignment(VerticalAlignment alignment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return ((int)alignment) switch
		{
			2 => RelativeAlignment.Far, 
			0 => RelativeAlignment.Near, 
			_ => RelativeAlignment.Center, 
		};
	}
}
