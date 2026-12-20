namespace NationalInstruments.Controls.Internal;

internal interface IRangedNumeric<TData>
{
	Range<TData> Range { get; set; }

	TData Minimum { get; set; }

	TData Maximum { get; set; }
}
