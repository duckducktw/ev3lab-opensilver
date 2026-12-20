using System;

namespace NationalInstruments.Controls.Internal;

internal interface INumericTextBoxOperations<TData>
{
	bool IsDefined(TData value);

	string ToString(TData value, string format, IFormatProvider formatProvider);

	TData ParseFormattedValue(string input);
}
