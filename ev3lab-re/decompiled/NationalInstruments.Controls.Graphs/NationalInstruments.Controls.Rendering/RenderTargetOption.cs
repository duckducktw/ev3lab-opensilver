using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public abstract class RenderTargetOption
{
	private class BindingImpl : RenderTargetOption
	{
		private readonly RenderTargetOptionsProperty _targetProperty;

		private readonly DependencyProperty _shapeProperty;

		private readonly DependencyProperty _sourceProperty;

		internal override RenderTargetOptionsProperty Property => _targetProperty;

		internal override object Value => _sourceProperty;

		internal BindingImpl(RenderTargetOptionsProperty targetProperty, DependencyProperty sourceProperty)
		{
			_targetProperty = targetProperty;
			_shapeProperty = ShapePropertyMap[targetProperty];
			_sourceProperty = sourceProperty;
		}

		internal override void Clear(Shape shape)
		{
			((DependencyObject)shape).ClearValue(_shapeProperty);
		}

		internal override void Set(Shape shape, DependencyObject source)
		{
			Binding binding = GetBinding(source);
			((FrameworkElement)shape).SetBinding(_shapeProperty, binding);
		}

		private Binding GetBinding(DependencyObject source)
		{
			Type type = ((object)source).GetType();
			Binding val = source.CreateBinding(_sourceProperty.GetName(type));
			Type propertyType = _sourceProperty.GetPropertyType(type);
			if (propertyType.Equals(typeof(DoubleCollection)))
			{
				val.Converter = (IValueConverter)(object)DoubleCollectionDuplicator.Instance;
			}
			else if (propertyType.IsAssignableFrom(typeof(Brush)))
			{
				val.Converter = (IValueConverter)(object)BrushDuplicator.Instance;
			}
			return val;
		}
	}

	private class ValueImpl : RenderTargetOption
	{
		private readonly RenderTargetOptionsProperty _targetProperty;

		private readonly DependencyProperty _shapeProperty;

		private readonly object _value;

		internal override RenderTargetOptionsProperty Property => _targetProperty;

		internal override object Value => _value;

		internal ValueImpl(RenderTargetOptionsProperty targetProperty, object value)
		{
			_targetProperty = targetProperty;
			_shapeProperty = ShapePropertyMap[targetProperty];
			_value = value;
		}

		internal override void Clear(Shape shape)
		{
			((DependencyObject)shape).ClearValue(_shapeProperty);
		}

		internal override void Set(Shape shape, DependencyObject source)
		{
			object finalValue = GetFinalValue();
			((DependencyObject)shape).SetValue(_shapeProperty, finalValue);
		}

		private object GetFinalValue()
		{
			object result = _value;
			if (_value is DoubleCollection)
			{
				result = DoubleCollectionDuplicator.Convert(_value);
			}
			else if (_value is Brush)
			{
				result = BrushDuplicator.Convert(_value);
			}
			return result;
		}
	}

	private class EventImpl : RenderTargetOption
	{
		private readonly RenderTargetOptionsEvent _eventType;

		private readonly EventHandler _callback;

		internal override object Value => null;

		internal EventImpl(RenderTargetOptionsEvent eventType, EventHandler callback)
		{
			_eventType = eventType;
			_callback = callback;
		}

		internal override void Clear(Shape shape)
		{
			_eventType.UnregisterEventHandler(shape, _callback);
		}

		internal override void Set(Shape shape, DependencyObject source)
		{
			_eventType.RegisterEventHandler(shape, _callback);
		}
	}

	private class SettingImpl : RenderTargetOption
	{
		private readonly RenderTargetOptionsSetting _setting;

		private readonly object _value;

		internal override RenderTargetOptionsSetting Setting => _setting;

		internal override object Value => _value;

		internal SettingImpl(RenderTargetOptionsSetting setting, object value)
		{
			_setting = setting;
			_value = value;
		}

		internal override void Clear(Shape shape)
		{
		}

		internal override void Set(Shape shape, DependencyObject source)
		{
		}
	}

	internal const RenderTargetOptionsProperty InvalidProperty = (RenderTargetOptionsProperty)(-1);

	private static Dictionary<RenderTargetOptionsProperty, DependencyProperty> _shapePropertyMap;

	internal virtual RenderTargetOptionsProperty Property => (RenderTargetOptionsProperty)(-1);

	internal virtual RenderTargetOptionsSetting Setting => null;

	internal abstract object Value { get; }

	internal static Dictionary<RenderTargetOptionsProperty, DependencyProperty> ShapePropertyMap
	{
		get
		{
			if (_shapePropertyMap == null)
			{
				_shapePropertyMap = ((IEnumerable<RenderTargetOptionsProperty>)EnumUtility.GetValues<RenderTargetOptionsProperty>()).ToDictionary((Func<RenderTargetOptionsProperty, RenderTargetOptionsProperty>)((RenderTargetOptionsProperty propertyEnum) => propertyEnum), (Func<RenderTargetOptionsProperty, DependencyProperty>)((RenderTargetOptionsProperty propertyEnum) =>
				{
					//IL_0030: Unknown result type (might be due to invalid IL or missing references)
					//IL_0036: Expected Obj, but got Unknown
					string name = propertyEnum.ToString() + "Property";
					FieldInfo field2 = typeof(Shape).GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
					return (DependencyProperty)field2.GetValue(null);
				}));
			}
			return _shapePropertyMap;
		}
	}

	public static RenderTargetOption CreateBinding(RenderTargetOptionsProperty targetProperty, DependencyProperty sourceProperty)
	{
		return new BindingImpl(targetProperty, sourceProperty);
	}

	public static RenderTargetOption CreateValue(RenderTargetOptionsProperty targetProperty, object value)
	{
		return new ValueImpl(targetProperty, value);
	}

	public static RenderTargetOption CreateSetting(RenderTargetOptionsSetting setting, object value)
	{
		return new SettingImpl(setting, value);
	}

	public static RenderTargetOption CreateEvent(RenderTargetOptionsEvent @event, EventHandler callback)
	{
		return new EventImpl(@event, callback);
	}

	internal abstract void Clear(Shape shape);

	internal abstract void Set(Shape shape, DependencyObject source);

	internal RenderTargetOption()
	{
	}
}
