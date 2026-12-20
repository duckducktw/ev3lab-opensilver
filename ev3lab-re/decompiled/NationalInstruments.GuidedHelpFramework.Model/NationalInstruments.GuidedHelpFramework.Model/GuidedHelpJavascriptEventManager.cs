namespace NationalInstruments.GuidedHelpFramework.Model;

public class GuidedHelpJavascriptEventManager : WeakEventManagerBase<IGuidedHelpJavascript, GuidedHelpJavascriptEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is IGuidedHelpJavascript guidedHelpJavascript)
		{
			guidedHelpJavascript.GuidedHelpJavascript += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is IGuidedHelpJavascript guidedHelpJavascript)
		{
			guidedHelpJavascript.GuidedHelpJavascript -= DeliverEvent;
		}
	}
}
