using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class ConditionalPropertyValueEditor
{
	public PropertyValueEditor PropertyValueEditor { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public virtual bool SupportsPropertyType(Type t)
	{
		return false;
	}
}
