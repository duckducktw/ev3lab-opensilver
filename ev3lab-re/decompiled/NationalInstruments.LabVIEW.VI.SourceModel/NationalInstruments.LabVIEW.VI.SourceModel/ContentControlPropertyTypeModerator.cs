using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ContentControlPropertyTypeModerator : IPropertyTypeModerator
{
	private bool IsButton { get; set; }

	public ContentControlPropertyTypeModerator(bool isButton)
	{
		IsButton = isButton;
	}

	public string GetDefaultProperty()
	{
		return "Value";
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
		if (propertyName == "Content")
		{
			return new PropertyBindingBehavior(typeof(string), adapt: false);
		}
		if (!IsButton || propertyName != "Value")
		{
			return null;
		}
		return new PropertyBindingBehavior(typeof(bool), adapt: false, 1, latched: true);
	}

	public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior newBehavior)
	{
		if (propertyName == "Content")
		{
			if (newBehavior.BufferSize <= 1 && (object)newBehavior.DataType == typeof(string))
			{
				return PropertyTypeCompatibility.IsCompatible;
			}
			return PropertyTypeCompatibility.IsNotCompatible;
		}
		return PropertyTypeCompatibility.UseCurrentPropertyType;
	}
}
