namespace NationalInstruments.Controls.Internal;

internal interface IDeferredRenderTarget
{
	bool CanDraw { get; }

	void BeginDraw();

	void EndDraw();
}
