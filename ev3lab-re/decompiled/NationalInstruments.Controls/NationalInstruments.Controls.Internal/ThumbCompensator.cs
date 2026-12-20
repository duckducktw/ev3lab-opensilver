using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class ThumbCompensator
{
	private readonly double _xOffset;

	private readonly double _yOffset;

	private readonly double _zoomFactor;

	public ThumbCompensator(Thumb thumb)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		thumb.GuardParam<Thumb>("thumb").NotNull();
		DependencyObject parent = ((FrameworkElement)thumb).Parent;
		UIElement val = (UIElement)(object)((parent is UIElement) ? parent : null);
		val.GuardValue<UIElement>("thumb.Parent").NotNull();
		_zoomFactor = Application.Current.Host.Content.ZoomFactor;
		GeneralTransform inverse = val.TransformToVisual((UIElement)null).Inverse;
		MatrixTransform val2 = (MatrixTransform)(object)((inverse is MatrixTransform) ? inverse : null);
		if (val2 != null)
		{
			Matrix matrix = val2.Matrix;
			_xOffset = matrix.OffsetX;
			_yOffset = matrix.OffsetY;
		}
	}

	public Point GetPosition(double horizontalOffset, double verticalOffset)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(horizontalOffset, verticalOffset);
		double num = (val.X - _xOffset) * _zoomFactor + _xOffset;
		double num2 = (val.Y - _yOffset) * _zoomFactor + _yOffset;
		return new Point(num, num2);
	}

	public Point AdjustPosition(Point lastPosition, double horizontalChange, double verticalChange)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(horizontalChange, verticalChange);
		double num = lastPosition.X + val.X * _zoomFactor;
		double num2 = lastPosition.Y + val.Y * _zoomFactor;
		return new Point(num, num2);
	}
}
