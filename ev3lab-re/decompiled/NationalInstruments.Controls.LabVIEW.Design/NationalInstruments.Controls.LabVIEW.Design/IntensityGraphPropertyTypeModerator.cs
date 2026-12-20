using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class IntensityGraphPropertyTypeModerator : IPropertyTypeModerator
{
	public string GetDefaultProperty()
	{
		return "DataSource";
	}

	public PropertyBindingBehavior GetPreferredBehavior(string propertyName)
	{
		if (propertyName == "DataSource")
		{
			return new PropertyBindingBehavior(typeof(double).MakeArrayType(2), adapt: true, 1);
		}
		return null;
	}

	public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior behavior)
	{
		if (propertyName == "DataSource")
		{
			Type dataType = behavior.DataType;
			if (behavior.BufferSize > 1 || !dataType.IsArray || dataType.GetArrayRank() != 2)
			{
				return PropertyTypeCompatibility.IsNotCompatible;
			}
			dataType = dataType.GetElementType();
			if (!CheckElementType(dataType))
			{
				return PropertyTypeCompatibility.IsNotCompatible;
			}
			return PropertyTypeCompatibility.IsCompatible;
		}
		return PropertyTypeCompatibility.UseCurrentPropertyType;
	}

	private bool CheckElementType(Type elementType)
	{
		if (elementType.IsValueType)
		{
			object source = Activator.CreateInstance(elementType);
			if (DataConverter.CanConvert(source, typeof(double)))
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<string> GetEntangledProperties(string propertyName)
	{
		return null;
	}

	public Type GetEntangledPropertyType(string propertyName, PropertyBindingBehavior newBehavior, string entangledPropertyName)
	{
		throw new NotSupportedException("This controls supports no entangled properties");
	}
}
