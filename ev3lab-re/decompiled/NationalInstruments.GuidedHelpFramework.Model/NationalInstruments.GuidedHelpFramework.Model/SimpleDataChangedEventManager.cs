using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class SimpleDataChangedEventManager : WeakEventManagerBase<ISimpleDataChanged, SimpleDataChangedEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is ISimpleDataChanged simpleDataChanged)
		{
			simpleDataChanged.SimpleDataChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is ISimpleDataChanged simpleDataChanged)
		{
			simpleDataChanged.SimpleDataChanged -= DeliverEvent;
		}
	}
}
