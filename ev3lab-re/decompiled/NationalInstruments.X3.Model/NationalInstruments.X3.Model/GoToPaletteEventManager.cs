namespace NationalInstruments.X3.Model;

public class GoToPaletteEventManager : WeakEventManagerBase<IGoToPalette, GoToPaletteEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is IGoToPalette goToPalette)
		{
			goToPalette.GoToPalette += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is IGoToPalette goToPalette)
		{
			goToPalette.GoToPalette -= DeliverEvent;
		}
	}
}
