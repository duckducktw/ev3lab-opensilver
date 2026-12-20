using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class RightShiftRegisterGuide : IBorderNodeGuide
{
	private Rect _rect;

	private RightShiftRegister _rightRegister;

	private IEnumerable<Rect> _avoidRects;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	public RightShiftRegisterGuide(Rect r, RightShiftRegister rightRegister, Thickness border, IEnumerable<Rect> avoidRects)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_rect = r;
		ref Rect rect = ref _rect;
		rect.Y += border.Top;
		_rect.Height = Math.Max(_rect.Height - border.Top - border.Bottom, 0.0);
		_rightRegister = rightRegister;
		_avoidRects = avoidRects;
		if (_avoidRects == null)
		{
			_avoidRects = new List<Rect>();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public BorderNodeGeometry ConstrainBounds(BorderNodeGeometry geom)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		Thickness outerBorderThickness = _rightRegister.Structure.OuterBorderThickness;
		double num = Math.Max(outerBorderThickness.Top, _rightRegister.Top);
		double height = _rightRegister.LeftShiftRegister.Height;
		if (num + height > _rightRegister.Structure.Height - outerBorderThickness.Bottom)
		{
			num = _rightRegister.Structure.Height - outerBorderThickness.Bottom - height;
		}
		Rect val = new Rect(_rightRegister.Left, num, _rightRegister.Width, _rightRegister.Height);
		Rect val2 = new Rect(0.0, num, _rightRegister.Width, height);
		double num2 = 7.0;
		Rect val3 = val;
		Rect leftRect = val2;
		Rect val4 = val;
		Rect leftRect2 = val2;
		while (true)
		{
			if (IsGood(leftRect, val3))
			{
				val = val3;
				break;
			}
			if (IsGood(leftRect2, val4))
			{
				val = val4;
				break;
			}
			if (!IsInBounds(leftRect, val3) && !IsInBounds(leftRect2, val4))
			{
				break;
			}
			val3.Y -= num2;
			leftRect.Y -= num2;
			val4.Y += num2;
			leftRect2.Y += num2;
		}
		num = val.Top;
		return new BorderNodeGeometry(val, BorderNodeDocking.Right);
	}

	private bool IsInBounds(Rect leftRect, Rect rightRect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (_rect.Contains(leftRect))
		{
			return _rect.Contains(rightRect);
		}
		return false;
	}

	private bool IsGood(Rect leftRect, Rect rightRect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInBounds(leftRect, rightRect))
		{
			return false;
		}
		if (_avoidRects.Any((Rect r) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return r.Overlaps(rightRect) || r.Overlaps(leftRect);
		}))
		{
			return false;
		}
		return true;
	}

	public Rect EnforceDocking(BorderNodeGeometry geometry)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		Thickness outerBorderThickness = _rightRegister.Structure.OuterBorderThickness;
		double top = outerBorderThickness.Top;
		Rect bounds = geometry.Bounds;
		double num = Math.Max(top, bounds.Y);
		double val = num;
		double num2 = _rect.Bottom - outerBorderThickness.Bottom;
		Rect bounds2 = geometry.Bounds;
		num = Math.Min(val, num2 - bounds2.Height);
		switch (geometry.Docking)
		{
		case BorderNodeDocking.Left:
		{
			double num5 = num;
			Rect bounds6 = geometry.Bounds;
			double width3 = bounds6.Width;
			Rect bounds7 = geometry.Bounds;
			return new Rect(0.0, num5, width3, bounds7.Height);
		}
		case BorderNodeDocking.Right:
		{
			double width = _rect.Width;
			Rect bounds3 = geometry.Bounds;
			double num3 = width - bounds3.Width;
			double num4 = num;
			Rect bounds4 = geometry.Bounds;
			double width2 = bounds4.Width;
			Rect bounds5 = geometry.Bounds;
			return new Rect(num3, num4, width2, bounds5.Height);
		}
		default:
			return geometry.Bounds;
		}
	}
}
