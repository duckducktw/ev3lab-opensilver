namespace NationalInstruments.GuidedHelpFramework.Model;

public class GuidedHelpStateChangedEventManager : WeakEventManagerBase<IGuidedHelpStateChanged, GuidedHelpStateChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is IGuidedHelpStateChanged guidedHelpStateChanged)
		{
			guidedHelpStateChanged.GuidedHelpStateChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is IGuidedHelpStateChanged guidedHelpStateChanged)
		{
			guidedHelpStateChanged.GuidedHelpStateChanged -= DeliverEvent;
		}
	}
}
