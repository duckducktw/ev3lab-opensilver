using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_EndcapRotateTransform", Type = typeof(RotateTransform))]
[TemplatePart(Name = "PART_FillPath", Type = typeof(PathFigure))]
[TemplatePart(Name = "PART_FillArc", Type = typeof(ArcSegment))]
public class LVRadialProgressBar : LVProgressBar
{
	private RotateTransform _privateBackingFieldForProperty_EndcapRotateTransform;

	private PathFigure _privateBackingFieldForProperty_FillPath;

	private ArcSegment _privateBackingFieldForProperty_FillArc;

	protected RotateTransform EndcapRotateTransform => _privateBackingFieldForProperty_EndcapRotateTransform;

	protected PathFigure FillPath => _privateBackingFieldForProperty_FillPath;

	protected ArcSegment FillArc => _privateBackingFieldForProperty_FillArc;

	public void UpdateCapAndFill()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (FillArc != null && FillPath != null)
		{
			double num2 = ((RangeBase)this).Value / (((RangeBase)this).Maximum - ((RangeBase)this).Minimum) * 360.0;
			if (num2 > 359.999)
			{
				num2 = 359.999;
			}
			if (!double.IsNaN(num2) && EndcapRotateTransform != null)
			{
				EndcapRotateTransform.Angle = num2;
			}
			num = num2 - 90.0;
			num = num * Math.PI / 180.0;
			if (!double.IsNaN(num))
			{
				Point point = new Point(0.0, 0.0);
				Point startPoint = FillPath.StartPoint;
				double x = startPoint.X;
				Size size = FillArc.Size;
				point.X = x + size.Width * Math.Cos(num);
				Point startPoint2 = FillPath.StartPoint;
				double y = startPoint2.Y;
				Size size2 = FillArc.Size;
				point.Y = y + size2.Height * Math.Sin(num);
				FillArc.Point = point;
				FillArc.IsLargeArc = ((RangeBase)this).Value >= (((RangeBase)this).Minimum + ((RangeBase)this).Maximum) / 2.0;
			}
		}
	}

	protected override void OnValueChanged(double oldValue, double newValue)
	{
		UpdateCapAndFill();
		base.OnValueChanged(oldValue, newValue);
	}

	private void InitializeTemplateParts()
	{
		UpdateCapAndFill();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LVRadialProgressBar()
	{
	}

	public LVRadialProgressBar()
	{
		base.DefaultStyleKey = typeof(LVRadialProgressBar);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_ = EndcapRotateTransform;
		DependencyObject templateChild = base.GetTemplateChild("PART_EndcapRotateTransform");
		_privateBackingFieldForProperty_EndcapRotateTransform = (RotateTransform)(object)((templateChild is RotateTransform) ? templateChild : null);
		_ = FillPath;
		DependencyObject templateChild2 = base.GetTemplateChild("PART_FillPath");
		_privateBackingFieldForProperty_FillPath = (PathFigure)(object)((templateChild2 is PathFigure) ? templateChild2 : null);
		_ = FillArc;
		DependencyObject templateChild3 = base.GetTemplateChild("PART_FillArc");
		_privateBackingFieldForProperty_FillArc = (ArcSegment)(object)((templateChild3 is ArcSegment) ? templateChild3 : null);
		InitializeTemplateParts();
	}
}
