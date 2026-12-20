namespace NationalInstruments.Controls.Internal;

internal interface IShiftableRenderTarget
{
	bool HasShifted { get; }

	void Shift(double horizontalRelativeDelta, double verticalRelativeDelta);
}
