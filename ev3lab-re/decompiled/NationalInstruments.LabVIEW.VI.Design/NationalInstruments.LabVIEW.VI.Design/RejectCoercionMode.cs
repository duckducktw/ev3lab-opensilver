using NationalInstruments.Controls;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.LabVIEW.VI.Design;

public class RejectCoercionMode : NumericCoercionMode
{
	protected override TValue CoerceValueCore<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value)
	{
		if (context.ActualRange.Contains(value))
		{
			return value;
		}
		return context.CoercedValue;
	}
}
