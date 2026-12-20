namespace NationalInstruments.X3.Base;

public class RootAppLostFocusEventManager : WeakEventManagerBase<IPage, RootAppLostFocusEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is IPage page)
		{
			page.RootAppLostFocus += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is IPage page)
		{
			page.RootAppLostFocus -= DeliverEvent;
		}
	}
}
