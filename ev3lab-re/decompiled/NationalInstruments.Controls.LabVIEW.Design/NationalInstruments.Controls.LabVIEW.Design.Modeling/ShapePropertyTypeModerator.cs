using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

internal class ShapePropertyTypeModerator : IPropertyTypeModerator
{
	internal static ShapePropertyTypeModerator Singleton = new ShapePropertyTypeModerator();

	private ShapePropertyTypeModerator()
	{
	}

	public string GetDefaultProperty()
	{
		return string.Empty;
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
		if (propertyName == "StrokeDashArray")
		{
			return new PropertyBindingBehavior(typeof(double).MakeArrayType(), adapt: false);
		}
		return null;
	}

	public PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior newBehavior)
	{
		if (propertyName == "StrokeDashArray")
		{
			if (newBehavior.BufferSize == 1 && (object)newBehavior.DataType == typeof(double).MakeArrayType())
			{
				return PropertyTypeCompatibility.IsCompatible;
			}
			return PropertyTypeCompatibility.IsNotCompatible;
		}
		return PropertyTypeCompatibility.UseCurrentPropertyType;
	}
}
