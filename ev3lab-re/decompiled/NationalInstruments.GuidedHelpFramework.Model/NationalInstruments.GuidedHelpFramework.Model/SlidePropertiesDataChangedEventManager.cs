namespace NationalInstruments.GuidedHelpFramework.Model;

public class SlidePropertiesDataChangedEventManager : WeakEventManagerBase<ISlidePropertiesDataChanged, SlidePropertiesDataChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ISlidePropertiesDataChanged slidePropertiesDataChanged)
		{
			slidePropertiesDataChanged.SlidePropertiesDataChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ISlidePropertiesDataChanged slidePropertiesDataChanged)
		{
			slidePropertiesDataChanged.SlidePropertiesDataChanged -= DeliverEvent;
		}
	}
}
