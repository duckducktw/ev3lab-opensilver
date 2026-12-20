using System;
using System.Collections.Generic;

namespace NationalInstruments.PropertyEditing.Design;

public interface IConditionalPropertyValueEditorMetadataView
{
	IEnumerable<Type> SupportedPropertyType { get; }
}
