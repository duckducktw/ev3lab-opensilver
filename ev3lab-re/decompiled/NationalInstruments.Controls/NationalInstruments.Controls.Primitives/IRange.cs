using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls.Primitives;

[TypeConverter(typeof(RangeConverter))]
public interface IRange : IFormattable
{
	Type DataType { get; }

	bool IsEmpty { get; }

	bool IsInfinite { get; }

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	object GetMinimum();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	object GetMaximum();
}
