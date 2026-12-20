using System;
using System.Collections.Generic;
using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class GraphPropertyTypeModerator : IPropertyTypeModerator
{
	private bool ChartMode { get; set; }

	public GraphPropertyTypeModerator(bool chartMode)
	{
		ChartMode = chartMode;
	}

	public string GetDefaultProperty()
	{
		return "DataSource";
	}

	public PropertyBindingBehavior GetPreferredBehavior(string propertyName)
	{
		if (propertyName == "DataSource")
		{
			if (ChartMode)
			{
				return new PropertyBindingBehavior(typeof(double), adapt: true, 1024);
			}
			return new PropertyBindingBehavior(typeof(double).MakeArrayType(), adapt: true, 1);
		}
		return null;
	}

	public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior behavior)
	{
		if (propertyName == "DataSource")
		{
			Type type = behavior.DataType;
			if (type.IsArray)
			{
				if (type.GetArrayRank() > 2)
				{
					return PropertyTypeCompatibility.IsNotCompatible;
				}
				type = type.GetElementType();
			}
			else if (behavior.BufferSize <= 1)
			{
				return PropertyTypeCompatibility.IsNotCompatible;
			}
			if (!CheckElementType(type))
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
			if (!ChartMode && DataConverter.CanConvert(source, typeof(Point)))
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
