using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal interface INumericCoercionModeOperations<TValue, TOffset>
{
	TValue DefaultBasis { get; }

	bool IsValidBasis(TValue basis);

	TValue CoerceValueToInterval(INumericControl<TValue, TOffset> context, TValue value, TValue basis);
}
