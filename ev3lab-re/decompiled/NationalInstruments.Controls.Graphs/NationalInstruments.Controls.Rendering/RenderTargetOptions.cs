using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public sealed class RenderTargetOptions
{
	private readonly RenderTargetOption[] _options;

	private readonly DependencyObject _owner;

	private Dictionary<RenderTargetOptionsProperty, object> _propertyValues;

	private Dictionary<RenderTargetOptionsSetting, object> _settingsValues;

	internal static readonly Color FallbackColor = Colors.Black;

	private Dictionary<RenderTargetOptionsProperty, DependencyPropertyListener> _listeners;

	private Color? _fillColor;

	private Color? _strokeColor;

	public DependencyObject Owner => _owner;

	public Color FillColor
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (!_fillColor.HasValue)
			{
				_fillColor = GetColor(GetValue<Brush>(RenderTargetOptionsProperty.Fill));
			}
			return _fillColor.Value;
		}
	}

	public Color StrokeColor
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (!_strokeColor.HasValue)
			{
				_strokeColor = GetColor(GetValue<Brush>(RenderTargetOptionsProperty.Stroke));
			}
			return _strokeColor.Value;
		}
	}

	private Dictionary<RenderTargetOptionsProperty, object> PropertyValues
	{
		get
		{
			if (_propertyValues == null)
			{
				_propertyValues = _options.Where((RenderTargetOption option) => option.Property != (RenderTargetOptionsProperty)(-1)).ToDictionary((RenderTargetOption option) => option.Property, (RenderTargetOption option) => option.Value);
			}
			return _propertyValues;
		}
	}

	private Dictionary<RenderTargetOptionsSetting, object> SettingsValues
	{
		get
		{
			if (_settingsValues == null)
			{
				_settingsValues = _options.Where((RenderTargetOption option) => option.Setting != null).ToDictionary((RenderTargetOption option) => option.Setting, (RenderTargetOption option) => option.Value);
			}
			return _settingsValues;
		}
	}

	public RenderTargetOptions(DependencyObject owner, params RenderTargetOption[] options)
	{
		options.GuardParam("options").NotNull().NoNullElements();
		_owner = owner;
		_options = options;
	}

	public void SetPropertiesAndCallbacks(Shape shape)
	{
		if (shape != null)
		{
			_options.ForEach((RenderTargetOption option) =>
			{
				option.Set(shape, _owner);
			});
		}
	}

	public void RemoveBindingsAndCallbacks(Shape shape)
	{
		if (shape != null)
		{
			_options.ForEach((RenderTargetOption opt) =>
			{
				opt.Clear(shape);
			});
		}
	}

	public T GetSetting<T>(RenderTargetOptionsSetting setting)
	{
		if (!SettingsValues.TryGetValue(setting, out var value))
		{
			value = setting.DefaultValue;
		}
		return (T)value;
	}

	private static Color GetColor(Brush brush)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush val = (SolidColorBrush)(object)((brush is SolidColorBrush) ? brush : null);
		GradientBrush val2 = (GradientBrush)(object)((brush is GradientBrush) ? brush : null);
		Color color;
		if (val != null)
		{
			GraphPhosphorMode phosphorMode = Graph.GetPhosphorMode(val);
			if (phosphorMode == GraphPhosphorMode.Immediate)
			{
				return PhosphorEffect.ImmediateColor;
			}
			color = val.Color;
			switch (phosphorMode)
			{
			case GraphPhosphorMode.Deferred:
				color = PhosphorEffect.ConvertToFirstFrameColor(color);
				break;
			case GraphPhosphorMode.None:
				PreMultiply(ref color);
				break;
			}
		}
		else if (val2 != null)
		{
			GradientStopCollection gradientStops = val2.GradientStops;
			color = ((gradientStops == null || ((PresentationFrameworkCollection<GradientStop>)(object)gradientStops).Count <= 0) ? FallbackColor : ((PresentationFrameworkCollection<GradientStop>)(object)gradientStops)[0].Color);
		}
		else
		{
			color = FallbackColor;
		}
		return color;
	}

	internal static void PreMultiply(ref Color color)
	{
		byte a = color.A;
		color.R = (byte)(color.R * a / 255);
		color.G = (byte)(color.G * a / 255);
		color.B = (byte)(color.B * a / 255);
	}

	private void CachedPropertyChanged(RenderTargetOptionsProperty propertyEnum)
	{
		_listeners.Remove(propertyEnum);
		switch (propertyEnum)
		{
		case RenderTargetOptionsProperty.Fill:
			_fillColor = null;
			break;
		case RenderTargetOptionsProperty.Stroke:
			_strokeColor = null;
			break;
		default:
			propertyEnum.GuardParam("propertyEnum").EnumIsDefined();
			break;
		case RenderTargetOptionsProperty.Stretch:
		case RenderTargetOptionsProperty.StrokeDashArray:
		case RenderTargetOptionsProperty.StrokeDashCap:
		case RenderTargetOptionsProperty.StrokeDashOffset:
		case RenderTargetOptionsProperty.StrokeEndLineCap:
		case RenderTargetOptionsProperty.StrokeLineJoin:
		case RenderTargetOptionsProperty.StrokeMiterLimit:
		case RenderTargetOptionsProperty.StrokeStartLineCap:
		case RenderTargetOptionsProperty.StrokeThickness:
			break;
		}
	}

	internal T GetValue<T>(RenderTargetOptionsProperty propertyEnum)
	{
		if (PropertyValues.TryGetValue(propertyEnum, out var value))
		{
			DependencyProperty val = (DependencyProperty)((value is DependencyProperty) ? value : null);
			if (val == null)
			{
				return (T)value;
			}
			if (_listeners == null)
			{
				_listeners = new Dictionary<RenderTargetOptionsProperty, DependencyPropertyListener>();
			}
			DependencyPropertyListener dependencyPropertyListener = new DependencyPropertyListener(_owner, val.GetName(((object)_owner).GetType()));
			dependencyPropertyListener.Changed += (object sender, DependencyPropertyListenerChangedEventArgs args) =>
			{
				CachedPropertyChanged(propertyEnum);
			};
			_listeners.Add(propertyEnum, dependencyPropertyListener);
			return (T)_owner.GetValue(val);
		}
		return default;
	}

	static RenderTargetOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
