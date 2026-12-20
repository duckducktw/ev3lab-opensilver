using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PropertyEditing.Design;

public interface IAttributeTableBuilder
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	bool ContainsAttributesForType(Type t);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	AttributeTable BuildTableForType(Type t);
}
