using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionLine : RegionShape
{
	public static readonly DependencyProperty FromProperty;

	public static readonly DependencyProperty ToProperty;

	public Point From
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Point)((DependencyObject)this).GetValue(FromProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FromProperty, (object)value);
		}
	}

	public Point To
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Point)((DependencyObject)this).GetValue(ToProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ToProperty, (object)value);
		}
	}

	protected override void GetPoints(out Point start, out Point[] points)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		start = From;
		points = new Point[1] { To };
	}

	public override string ToString()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return "RegionLine: From={0}, To={1}".FormatWithCurrentCulture(From, To);
	}

	private static void PointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionShape.LayoutSettingsChanged(d, RegionLayoutSettings.RelativeWidth | RegionLayoutSettings.RelativeHeight | RegionLayoutSettings.RelativeHorizontalPosition | RegionLayoutSettings.RelativeVerticalPosition);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionLine()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		FromProperty = DependencyProperty.Register("From", typeof(Point), typeof(RegionLine), new PropertyMetadata((object)new Point(0.0, 0.0), (PropertyChangedCallback)PointChanged));
		ToProperty = DependencyProperty.Register("To", typeof(Point), typeof(RegionLine), new PropertyMetadata((object)new Point(1.0, 0.0), (PropertyChangedCallback)PointChanged));
	}
}
