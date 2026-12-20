using System;
using System.Collections.Generic;

namespace NationalInstruments.PropertyEditing.Design;

public interface ITypeBasedPropertyValueEditorMetadataView
{
	IEnumerable<Type> SupportedPropertyType { get; }
}
