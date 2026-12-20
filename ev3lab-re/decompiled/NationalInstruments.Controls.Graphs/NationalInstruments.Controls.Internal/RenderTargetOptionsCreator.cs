using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class RenderTargetOptionsCreator
{
	private readonly List<RenderTargetOption> _options = new List<RenderTargetOption>();

	internal RenderTargetOptionsCreator AddProperty(RenderTargetOptionsProperty targetProperty, DependencyProperty sourceProperty)
	{
		sourceProperty.GuardParam<DependencyProperty>("property").NotNull();
		_options.Add(RenderTargetOption.CreateBinding(targetProperty, sourceProperty));
		return this;
	}

	internal RenderTargetOptionsCreator AddValue(RenderTargetOptionsProperty targetProperty, object value)
	{
		value.GuardParam("value").NotNull().Satisfies(IsValidValueForProperty(targetProperty, value), "{0} not a valid instance of {1}", value, targetProperty);
		_options.Add(RenderTargetOption.CreateValue(targetProperty, value));
		return this;
	}

	internal RenderTargetOptionsCreator AddSetting(RenderTargetOptionsSetting setting, object value)
	{
		value.GuardParam("value").Satisfies(setting.IsValid(value), "{0} not a valid value for {1}", value, setting);
		_options.Add(RenderTargetOption.CreateSetting(setting, value));
		return this;
	}

	internal RenderTargetOptionsCreator AddCallback(RenderTargetOptionsEvent eventType, EventHandler callback)
	{
		callback.GuardParam("callback").NotNull();
		_options.Add(RenderTargetOption.CreateEvent(eventType, callback));
		return this;
	}

	internal RenderTargetOptions CreateOptions(DependencyObject source)
	{
		return CreateOptions(source, (RenderTargetOption[])null);
	}

	internal RenderTargetOptions CreateOptions(DependencyObject source, params RenderTargetOption[] additionalOptions)
	{
		RenderTargetOption[] options = ((additionalOptions == null) ? _options.ToArray() : _options.Concat(additionalOptions).ToArray());
		return new RenderTargetOptions(source, options);
	}

	private static bool IsValidValueForProperty(RenderTargetOptionsProperty propertyEnum, object value)
	{
		switch (propertyEnum)
		{
		case RenderTargetOptionsProperty.Cursor:
			return value is Cursor;
		case RenderTargetOptionsProperty.IsHitTestVisible:
			return value is bool;
		case RenderTargetOptionsProperty.Fill:
		case RenderTargetOptionsProperty.Stroke:
			return value is Brush;
		case RenderTargetOptionsProperty.Stretch:
			return value is Stretch;
		case RenderTargetOptionsProperty.StrokeDashArray:
			return value is DoubleCollection;
		case RenderTargetOptionsProperty.StrokeDashCap:
		case RenderTargetOptionsProperty.StrokeEndLineCap:
		case RenderTargetOptionsProperty.StrokeStartLineCap:
			return value is PenLineCap;
		case RenderTargetOptionsProperty.StrokeDashOffset:
		case RenderTargetOptionsProperty.StrokeMiterLimit:
		case RenderTargetOptionsProperty.StrokeThickness:
			return value is double;
		case RenderTargetOptionsProperty.StrokeLineJoin:
			return value is PenLineJoin;
		default:
			return false;
		}
	}
}
