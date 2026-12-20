using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using NationalInstruments.Core;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.Control")]
public class ControlModelElement : FrontPanelModelElement, IProvidePropertyBindingBehavior
{
	private class ControlPropertyTypeModerator : IPropertyTypeModerator
	{
		private readonly Type _typeOfTData;

		private readonly IEnumerable<Type> _adaptableTypes;

		private readonly IEnumerable<string> _entangledProperties;

		private string _defaultProperty;

		public string GetDefaultProperty()
		{
			return _defaultProperty;
		}

		public ControlPropertyTypeModerator(Type typeOfTData, string defaultProperty, IEnumerable<Type> adaptableTypes, IEnumerable<string> entangledProperties)
		{
			_typeOfTData = typeOfTData;
			_adaptableTypes = adaptableTypes;
			_entangledProperties = entangledProperties;
			_defaultProperty = defaultProperty;
		}

		private PropertyInfo FindPropertyByName(Type type, string propertyName)
		{
			return ReflectionHelpers.GetPropertyForType(type, propertyName);
		}

		public PropertyBindingBehavior GetPreferredBehavior(string propertyName)
		{
			PropertyInfo propertyInfo = FindPropertyByName(_typeOfTData, propertyName);
			return ((object)propertyInfo != null) ? new PropertyBindingBehavior(propertyInfo.PropertyType) : null;
		}

		public IEnumerable<string> GetEntangledProperties(string propertyName)
		{
			if (_entangledProperties != null && _entangledProperties.Contains(propertyName))
			{
				return _entangledProperties;
			}
			return null;
		}

		public Type FindAdaptation(string propertyName, Type newType)
		{
			if (_adaptableTypes != null)
			{
				foreach (Type adaptableType in _adaptableTypes)
				{
					PropertyInfo propertyInfo = FindPropertyByName(adaptableType, propertyName);
					if ((object)propertyInfo != null && (object)propertyInfo.PropertyType == newType)
					{
						return adaptableType;
					}
				}
			}
			return null;
		}

		public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior newBehavior)
		{
			if (_adaptableTypes == null)
			{
				return PropertyTypeCompatibility.UseCurrentPropertyType;
			}
			if (newBehavior.BufferSize > 1)
			{
				return PropertyTypeCompatibility.IsNotCompatible;
			}
			Type type = FindAdaptation(propertyName, newBehavior.DataType);
			if ((object)type == null)
			{
				return PropertyTypeCompatibility.UseCurrentPropertyType;
			}
			return PropertyTypeCompatibility.IsCompatible;
		}

		public Type GetEntangledPropertyType(string propertyName, PropertyBindingBehavior newBehavior, string entangledPropertyName)
		{
			Type type = FindAdaptation(propertyName, newBehavior.DataType);
			return FindPropertyByName(type, entangledPropertyName)?.PropertyType;
		}
	}

	private abstract class ValueHelper
	{
		public abstract object ConvertRange(object propertyValue, bool sourceAllowsInfinity, bool targetAllowsInfinity);

		public abstract object ConvertValue(object propertyValue, bool sourceAllowsInfinity, bool targetAllowsInfinity);

		public abstract object ConvertInterval(object propertyValue);
	}

	private class ValueHelper<TSource, TTarget> : ValueHelper
	{
		private static IDataTypeDescriptor<TSource> _descriptorSource;

		private static IDataTypeDescriptor<TTarget> _descriptorTarget;

		private static IDataTypeDescriptor<TSource> DescriptorSource
		{
			get
			{
				if (_descriptorSource == null)
				{
					_descriptorSource = DataTypeDescriptors.GetDescriptorInstance<TSource>();
				}
				return _descriptorSource;
			}
		}

		private static IDataTypeDescriptor<TTarget> DescriptorTarget
		{
			get
			{
				if (_descriptorTarget == null)
				{
					_descriptorTarget = DataTypeDescriptors.GetDescriptorInstance<TTarget>();
				}
				return _descriptorTarget;
			}
		}

		public override object ConvertRange(object propertyValue, bool sourceAllowsInfinity, bool targetAllowsInfinity)
		{
			Range<TSource> range = (Range<TSource>)propertyValue;
			IOpComparison<TSource> compareOp = DescriptorSource as IOpComparison<TSource>;
			bool extremeMinimum = IsExtremeMinimum(sourceAllowsInfinity, range.Minimum, compareOp);
			bool extremeMaximum = IsExtremeMaximum(sourceAllowsInfinity, range.Maximum, compareOp);
			TTarget val = CalculateNewMinimum(targetAllowsInfinity, range.Minimum, extremeMinimum);
			TTarget val2 = CalculateNewMaximum(targetAllowsInfinity, range.Maximum, extremeMaximum);
			IOpComparison<TTarget> opComparison = DescriptorTarget as IOpComparison<TTarget>;
			if (opComparison.Compare(val, val2) >= 0)
			{
				return null;
			}
			Range<TTarget> range2 = new Range<TTarget>(val, val2);
			return range2;
		}

		public override object ConvertValue(object propertyValue, bool sourceAllowsInfinity, bool targetAllowsInfinity)
		{
			TSource val = (TSource)propertyValue;
			IOpComparison<TSource> compareOp = DescriptorSource as IOpComparison<TSource>;
			bool flag = IsExtremeMinimum(sourceAllowsInfinity, val, compareOp);
			bool flag2 = !flag && IsExtremeMaximum(sourceAllowsInfinity, val, compareOp);
			if (flag)
			{
				return CalculateNewMinimum(targetAllowsInfinity, val, flag);
			}
			if (flag2)
			{
				return CalculateNewMaximum(targetAllowsInfinity, val, flag2);
			}
			return Convert(val);
		}

		public override object ConvertInterval(object propertyValue)
		{
			TSource oldValue = (TSource)propertyValue;
			TTarget val = Convert(oldValue);
			IOpNumeric<TTarget> opNumeric = DescriptorTarget as IOpNumeric<TTarget>;
			if (DescriptorTarget is IOpComparison<TTarget> opComparison && opNumeric != null && opComparison.Compare(val, opNumeric.Zero) == 0)
			{
				return opNumeric.One;
			}
			return val;
		}

		private static TSource Round(TSource oldValue)
		{
			IOpContinuous<TSource> opContinuous = DescriptorSource as IOpContinuous<TSource>;
			IOpContinuous<TTarget> opContinuous2 = DescriptorTarget as IOpContinuous<TTarget>;
			if (opContinuous != null && opContinuous2 == null)
			{
				return opContinuous.Round(oldValue);
			}
			return oldValue;
		}

		private static TTarget Convert(TSource oldValue)
		{
			IOpConversion<TSource, TTarget> opConversion = (DescriptorSource as IOpConversion<TSource, TTarget>) ?? (DescriptorTarget as IOpConversion<TSource, TTarget>);
			TTarget result = default;
			if (opConversion != null)
			{
				opConversion.TryConvert(Round(oldValue), out result);
			}
			else
			{
				IOpConversion<TSource, string> opConversion2 = DescriptorSource as IOpConversion<TSource, string>;
				IOpFormat<TTarget> opFormat = DescriptorTarget as IOpFormat<TTarget>;
				if (opConversion2 != null && opFormat != null)
				{
					opConversion2.TryConvert(Round(oldValue), out var result2);
					try
					{
						result = opFormat.Parse(result2, null, null);
						return result;
					}
					catch (OverflowException)
					{
						if (DescriptorTarget is IOpBounded<TTarget> opBounded)
						{
							return (DescriptorSource is IOpSigned<TSource> opSigned && opSigned.Sign(oldValue) < 0) ? opBounded.MinValue : opBounded.MaxValue;
						}
					}
				}
			}
			return result;
		}

		private static TTarget CalculateNewMinimum(bool targetAllowsInfinity, TSource oldMinimum, bool extremeMinimum)
		{
			IOpInfinity<TTarget> opInfinity = DescriptorTarget as IOpInfinity<TTarget>;
			IOpSigned<TTarget> opSigned = DescriptorTarget as IOpSigned<TTarget>;
			IOpBounded<TTarget> opBounded = DescriptorTarget as IOpBounded<TTarget>;
			if (extremeMinimum && targetAllowsInfinity && opInfinity != null && opSigned != null)
			{
				return opSigned.Negate(opInfinity.Infinity);
			}
			if (extremeMinimum && opBounded != null)
			{
				return opBounded.MinValue;
			}
			return Convert(oldMinimum);
		}

		private static TTarget CalculateNewMaximum(bool targetAllowsInfinity, TSource oldMaximum, bool extremeMaximum)
		{
			IOpInfinity<TTarget> opInfinity = DescriptorTarget as IOpInfinity<TTarget>;
			IOpBounded<TTarget> opBounded = DescriptorTarget as IOpBounded<TTarget>;
			if (extremeMaximum && targetAllowsInfinity && opInfinity != null)
			{
				return opInfinity.Infinity;
			}
			if (extremeMaximum && opBounded != null)
			{
				return opBounded.MaxValue;
			}
			return Convert(oldMaximum);
		}

		private static bool IsExtremeMinimum(bool sourceAllowsInfinity, TSource oldMinimum, IOpComparison<TSource> compareOp)
		{
			bool result = false;
			IOpInfinity<TSource> opInfinity = compareOp as IOpInfinity<TSource>;
			IOpSigned<TSource> opSigned = compareOp as IOpSigned<TSource>;
			if (sourceAllowsInfinity && opInfinity != null && opSigned != null)
			{
				result = compareOp.Compare(oldMinimum, opSigned.Negate(opInfinity.Infinity)) == 0;
			}
			else if (compareOp is IOpBounded<TSource> opBounded)
			{
				result = compareOp.Compare(oldMinimum, opBounded.MinValue) == 0;
			}
			return result;
		}

		private static bool IsExtremeMaximum(bool sourceAllowsInfinity, TSource oldMaximum, IOpComparison<TSource> compareOp)
		{
			bool result = false;
			IOpInfinity<TSource> opInfinity = compareOp as IOpInfinity<TSource>;
			if (sourceAllowsInfinity && opInfinity != null)
			{
				result = compareOp.Compare(oldMaximum, opInfinity.Infinity) == 0;
			}
			else if (compareOp is IOpBounded<TSource> opBounded)
			{
				result = compareOp.Compare(oldMaximum, opBounded.MaxValue) == 0;
			}
			return result;
		}
	}

	private static readonly PropertyIdentifier _interactionModeId = new PropertyIdentifier("InteractionMode");

	private bool _moderatorCached;

	private ControlPropertyTypeModerator _moderator;

	private readonly object _lockObject = new object();

	public IAdaptableControlsRegistry Registry { get; set; }

	public virtual IPropertyTypeModerator CreateModerator()
	{
		lock (_lockObject)
		{
			if (_moderatorCached)
			{
				return _moderator;
			}
			if (Registry == null)
			{
				return null;
			}
			Type reflectedType = ReflectedType;
			string text = null;
			object[] customAttributes = reflectedType.GetCustomAttributes(typeof(DefaultPropertyAttribute), inherit: true);
			if (customAttributes.Length > 0)
			{
				text = ((DefaultPropertyAttribute)customAttributes[0]).Name;
			}
			Collection<Type> adaptableTypes = Registry.GetAdaptableTypes(ReflectedType);
			IEnumerable<string> entangledProperties = null;
			if (adaptableTypes != null)
			{
				entangledProperties = DataTypeChangeHelper.GetEntangledProperties(adaptableTypes);
			}
			if (text == null && adaptableTypes == null)
			{
				_moderator = null;
			}
			else
			{
				_moderator = new ControlPropertyTypeModerator(ReflectedType, text, adaptableTypes, entangledProperties);
			}
			_moderatorCached = true;
		}
		return _moderator;
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		Type type = ReflectedType;
		if (propertyType != null)
		{
			Type compiledType = propertyType.CompiledType;
			if ((object)compiledType != null && CreateModerator() is ControlPropertyTypeModerator controlPropertyTypeModerator)
			{
				Type type2 = controlPropertyTypeModerator.FindAdaptation(propertyName.Name, compiledType);
				type = type2 ?? type;
			}
		}
		return type;
	}

	protected override bool TryConvertPropertyValue(object propertyValue, PropertyIdentifier property, Type destinationType, XamlElement source, out object newValue)
	{
		bool flag = property.FullName == "Minimum" || property.FullName == "Maximum";
		bool flag2 = property.FullName == "Interval";
		if (flag || flag2)
		{
			Type type = propertyValue.GetType();
			Type type2 = typeof(ValueHelper<, >).MakeGenericType(type, destinationType);
			if (Activator.CreateInstance(type2) is ValueHelper valueHelper)
			{
				newValue = null;
				if (flag)
				{
					newValue = valueHelper.ConvertValue(propertyValue, GenericTypeHelper.TypeInheritsFromAnyGenericDefinition(source.ReflectedType, typeof(NumericTextBox<>)), GenericTypeHelper.TypeInheritsFromAnyGenericDefinition(ReflectedType, typeof(NumericTextBox<>)));
				}
				else if (flag2)
				{
					newValue = valueHelper.ConvertInterval(propertyValue);
				}
				return newValue != null;
			}
		}
		return base.TryConvertPropertyValue(propertyValue, property, destinationType, source, out newValue);
	}

	public override bool? IsControl()
	{
		if (PropertyExists(_interactionModeId))
		{
			if (IsValuePropertySet(_interactionModeId))
			{
				int num = (int)GetValueProperty(_interactionModeId);
				return num != 0;
			}
			return true;
		}
		return null;
	}

	public override bool SwitchControlAndIndicator(bool toIndicator)
	{
		Type propertyType = GetPropertyType(_interactionModeId);
		int num = 0;
		if (!toIndicator)
		{
			int num2 = 1;
			while (Enum.IsDefined(propertyType, num2))
			{
				num += num2;
				num2 *= 2;
			}
		}
		SetValueProperty(_interactionModeId, Enum.ToObject(propertyType, (object)num));
		return true;
	}
}
