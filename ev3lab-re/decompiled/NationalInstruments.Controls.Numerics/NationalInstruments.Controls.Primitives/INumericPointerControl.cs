namespace NationalInstruments.Controls.Primitives;

public interface INumericPointerControl<TValue, TOffset> : INumericControl<TValue, TOffset>
{
	Range<TValue> Range { get; set; }

	NumericPointerCoercionMode CoercionMode { get; set; }

	NumericPointerInteractionModes InteractionMode { get; set; }

	MechanicalAction MechanicalAction { get; set; }

	INumericScale Scale { get; set; }
}
