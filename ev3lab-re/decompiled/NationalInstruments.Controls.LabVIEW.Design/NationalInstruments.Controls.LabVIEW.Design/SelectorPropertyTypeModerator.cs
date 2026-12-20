using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.Controls.LabVIEW.Design;

internal class SelectorPropertyTypeModerator : IPropertyTypeModerator
{
	public string GetDefaultProperty()
	{
		return "SelectedIndex";
	}

	public IEnumerable<string> GetEntangledProperties(string propertyName)
	{
		return null;
	}

	public Type GetEntangledPropertyType(string propertyName, PropertyBindingBehavior newBehavior, string entangledPropertyName)
	{
		throw new NotSupportedException("This control has no entangled types.");
	}

	public PropertyBindingBehavior GetPreferredBehavior(string propertyName)
	{
		if (propertyName == "ItemsSource")
		{
			return new PropertyBindingBehavior(typeof(string).MakeArrayType(), adapt: false);
		}
		return null;
	}

	public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior newBehavior)
	{
		if (propertyName == "ItemsSource")
		{
			if (newBehavior.BufferSize == 1 && (object)newBehavior.DataType == typeof(string).MakeArrayType())
			{
				return PropertyTypeCompatibility.IsCompatible;
			}
			return PropertyTypeCompatibility.IsNotCompatible;
		}
		return PropertyTypeCompatibility.UseCurrentPropertyType;
	}
}
