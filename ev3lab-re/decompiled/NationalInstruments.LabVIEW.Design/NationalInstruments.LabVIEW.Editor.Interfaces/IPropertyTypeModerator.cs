using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public interface IPropertyTypeModerator
{
	PropertyBindingBehavior GetPreferredBehavior(string propertyName);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	string GetDefaultProperty();

	PropertyTypeCompatibility IsCompatibleBehavior(string propertyName, PropertyBindingBehavior newBehavior);

	IEnumerable<string> GetEntangledProperties(string propertyName);

	Type GetEntangledPropertyType(string propertyName, PropertyBindingBehavior newBehavior, string entangledPropertyName);
}
