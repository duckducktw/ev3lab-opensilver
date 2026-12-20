namespace NationalInstruments.GuidedHelpFramework.Model;

public class SlideModelChangedEventManager : WeakEventManagerBase<ISlideModelChanged, SlideModelChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ISlideModelChanged slideModelChanged)
		{
			slideModelChanged.SlideModelChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ISlideModelChanged slideModelChanged)
		{
			slideModelChanged.SlideModelChanged -= DeliverEvent;
		}
	}
}
