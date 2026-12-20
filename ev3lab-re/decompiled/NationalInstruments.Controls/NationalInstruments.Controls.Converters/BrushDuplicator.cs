using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.Controls.Converters;

public sealed class BrushDuplicator : IValueConverter
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "This class is stateless and therefore immutable")]
	private static readonly BrushDuplicator _duplicatorInstance = new BrushDuplicator();

	public static BrushDuplicator Instance => _duplicatorInstance;

	public static object Convert(object value)
	{
		if (TryCopyBrush(value, out var brush))
		{
			return brush;
		}
		return null;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value);
	}

	private static bool TryCopyBrush(object original, out Brush brush)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush val = (SolidColorBrush)((original is SolidColorBrush) ? original : null);
		if (val != null)
		{
			SolidColorBrush val2 = new SolidColorBrush();
			val2.Color = val.Color;
			((Brush)val2).Opacity = ((Brush)val).Opacity;
			((Brush)val2).RelativeTransform = ((Brush)val).RelativeTransform;
			((Brush)val2).Transform = ((Brush)val).Transform;
			brush = (Brush)(object)val2;
			return true;
		}
		LinearGradientBrush val3 = (LinearGradientBrush)((original is LinearGradientBrush) ? original : null);
		if (val3 != null)
		{
			LinearGradientBrush val4 = new LinearGradientBrush();
			((GradientBrush)val4).ColorInterpolationMode = ((GradientBrush)val3).ColorInterpolationMode;
			val4.EndPoint = val3.EndPoint;
			((GradientBrush)val4).GradientStops = CopyGradientStops(((GradientBrush)val3).GradientStops);
			((GradientBrush)val4).MappingMode = ((GradientBrush)val3).MappingMode;
			((Brush)val4).Opacity = ((Brush)val3).Opacity;
			((Brush)val4).RelativeTransform = ((Brush)val3).RelativeTransform;
			((GradientBrush)val4).SpreadMethod = ((GradientBrush)val3).SpreadMethod;
			val4.StartPoint = val3.StartPoint;
			((Brush)val4).Transform = ((Brush)val3).Transform;
			brush = (Brush)(object)val4;
			return true;
		}
		RadialGradientBrush val5 = (RadialGradientBrush)((original is RadialGradientBrush) ? original : null);
		if (val5 != null)
		{
			RadialGradientBrush val6 = new RadialGradientBrush();
			val6.Center = val5.Center;
			((GradientBrush)val6).ColorInterpolationMode = ((GradientBrush)val5).ColorInterpolationMode;
			val6.GradientOrigin = val5.GradientOrigin;
			((GradientBrush)val6).GradientStops = CopyGradientStops(((GradientBrush)val5).GradientStops);
			((GradientBrush)val6).MappingMode = ((GradientBrush)val5).MappingMode;
			((Brush)val6).Opacity = ((Brush)val5).Opacity;
			val6.RadiusX = val5.RadiusX;
			val6.RadiusY = val5.RadiusY;
			((Brush)val6).RelativeTransform = ((Brush)val5).RelativeTransform;
			((GradientBrush)val6).SpreadMethod = ((GradientBrush)val5).SpreadMethod;
			((Brush)val6).Transform = ((Brush)val5).Transform;
			brush = (Brush)(object)val6;
			return true;
		}
		brush = null;
		return false;
	}

	private static GradientStopCollection CopyGradientStops(GradientStopCollection oldStops)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		GradientStopCollection val = new GradientStopCollection();
		foreach (GradientStop item in (PresentationFrameworkCollection<GradientStop>)(object)oldStops)
		{
			GradientStop val2 = new GradientStop();
			val2.Color = item.Color;
			val2.Offset = item.Offset;
			((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		}
		return val;
	}
}
