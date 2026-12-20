using System;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableStructureGuide : IBorderNodeGuide
{
	private Rect _rect;

	private Thickness _border;

	public ConfigurableStructureGuide(Rect rect, Thickness border)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_rect = rect;
		_border = border;
	}

	public BorderNodeGeometry ConstrainBounds(BorderNodeGeometry geometry)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return new BorderNodeGeometry(EnforceDocking(geometry), BorderNodeDocking.Bottom);
	}

	public Rect EnforceDocking(BorderNodeGeometry geometry)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		double left = _border.Left;
		Rect bounds = geometry.Bounds;
		double num = Math.Max(left, bounds.X);
		double val = num;
		double num2 = _rect.Right - _border.Right;
		Rect bounds2 = geometry.Bounds;
		num = Math.Min(val, num2 - bounds2.Width);
		double num3 = num;
		double num4 = _rect.Bottom - _border.Bottom / 2.0;
		Rect bounds3 = geometry.Bounds;
		double num5 = Math.Floor(num4 - bounds3.Height / 2.0 + WireJoint.JointDoubleEpsilon);
		Rect bounds4 = geometry.Bounds;
		double width = bounds4.Width;
		Rect bounds5 = geometry.Bounds;
		return new Rect(num3, num5, width, bounds5.Height);
	}
}
