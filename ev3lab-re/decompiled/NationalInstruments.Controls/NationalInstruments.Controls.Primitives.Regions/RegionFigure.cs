using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionFigure : RegionShape
{
	public static readonly DependencyProperty RelativeWidthProperty;

	public static readonly DependencyProperty RelativeHeightProperty;

	public static readonly DependencyProperty RelativeHorizontalPositionProperty;

	public static readonly DependencyProperty RelativeVerticalPositionProperty;

	public static readonly DependencyProperty RelativeHorizontalAlignmentProperty;

	public static readonly DependencyProperty RelativeVerticalAlignmentProperty;

	public double RelativeWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeWidthProperty, (object)value);
		}
	}

	public double RelativeHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeHeightProperty, (object)value);
		}
	}

	public double RelativeHorizontalPosition
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeHorizontalPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeHorizontalPositionProperty, (object)value);
		}
	}

	public double RelativeVerticalPosition
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeVerticalPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeVerticalPositionProperty, (object)value);
		}
	}

	public RelativeAlignment RelativeHorizontalAlignment
	{
		get
		{
			return (RelativeAlignment)((DependencyObject)this).GetValue(RelativeHorizontalAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeHorizontalAlignmentProperty, (object)value);
		}
	}

	public RelativeAlignment RelativeVerticalAlignment
	{
		get
		{
			return (RelativeAlignment)((DependencyObject)this).GetValue(RelativeVerticalAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeVerticalAlignmentProperty, (object)value);
		}
	}

	protected override void GetPoints(out Point start, out Point[] points)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		double relativeHorizontalPosition = RelativeHorizontalPosition;
		double relativeVerticalPosition = RelativeVerticalPosition;
		double num = relativeHorizontalPosition + RelativeWidth;
		double num2 = relativeVerticalPosition + RelativeHeight;
		if (double.IsNaN(num))
		{
			num = relativeHorizontalPosition + 1.0;
		}
		if (double.IsNaN(num2))
		{
			num2 = relativeVerticalPosition + 1.0;
		}
		start = new Point(relativeHorizontalPosition, relativeVerticalPosition);
		points = new Point[4]
		{
			new Point(num, relativeVerticalPosition),
			new Point(num, num2),
			new Point(relativeHorizontalPosition, num2),
			start
		};
	}

	public override string ToString()
	{
		return "RegionFigure: {1}{0}{2}{0} {3}{0}{4}".FormatWithCurrentCulture(ConversionUtility.GetListSeparator(null), RelativeHorizontalPosition, RelativeVerticalPosition, RelativeWidth, RelativeHeight);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionFigure()
	{
		RelativeWidthProperty = RegionPanel.RelativeWidthProperty;
		RelativeHeightProperty = RegionPanel.RelativeHeightProperty;
		RelativeHorizontalPositionProperty = RegionPanel.RelativeHorizontalPositionProperty;
		RelativeVerticalPositionProperty = RegionPanel.RelativeVerticalPositionProperty;
		RelativeHorizontalAlignmentProperty = RegionPanel.RelativeHorizontalAlignmentProperty;
		RelativeVerticalAlignmentProperty = RegionPanel.RelativeVerticalAlignmentProperty;
	}
}
