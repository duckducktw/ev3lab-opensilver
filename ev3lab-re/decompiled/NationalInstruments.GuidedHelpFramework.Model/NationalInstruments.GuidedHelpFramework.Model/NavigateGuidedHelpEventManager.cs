namespace NationalInstruments.GuidedHelpFramework.Model;

public class NavigateGuidedHelpEventManager : WeakEventManagerBase<INavigateGuidedHelp, NavigateGuidedHelpEventManager>
{
	protected override void StartListening(object source)
	{
		if (source is INavigateGuidedHelp navigateGuidedHelp)
		{
			navigateGuidedHelp.NavigateGuidedHelp += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is INavigateGuidedHelp navigateGuidedHelp)
		{
			navigateGuidedHelp.NavigateGuidedHelp -= DeliverEvent;
		}
	}
}
