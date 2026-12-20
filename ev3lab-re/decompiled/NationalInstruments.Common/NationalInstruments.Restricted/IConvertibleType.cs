using System;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IConvertibleType
{
	bool CanConvertTo(Type targetType);

	object ConvertTo(Type targetType);
}
