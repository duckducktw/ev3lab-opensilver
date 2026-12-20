using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.LabVIEW.Design;

public class SimpleControlPropertyTypeModerator : IPropertyTypeModerator
{
	private string DefaultProperty { get; set; }

	private PropertyBindingBehavior DefaultPropertyBehavior { get; set; }

	public SimpleControlPropertyTypeModerator(string defaultProperty, PropertyBindingBehavior defaultPropertyBehavior)
	{
		DefaultProperty = defaultProperty;
		DefaultPropertyBehavior = defaultPropertyBehavior;
	}

	public string GetDefaultProperty()
	{
		return DefaultProperty;
	}

	public IEnumerable<string> GetEntangledProperties(string propertyName)
	{
		return null;
	}

	public Type GetEntangledPropertyType(string propertyName, PropertyBindingBehavior newBehavior, string entangledPropertyName)
	{
		throw new NotSupportedException("These controls have no entangled properties");
	}

	public PropertyBindingBehavior GetPreferredBehavior(string propertyName)
	{
		if (propertyName == DefaultProperty)
		{
			return DefaultPropertyBehavior;
		}
		return null;
	}

	public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior newBehavior)
	{
		return PropertyTypeCompatibility.UseCurrentPropertyType;
	}
}
