using System.Windows;

namespace NationalInstruments;

public class SizeChangedEventManager : WeakEventManagerBase<FrameworkElement, SizeChangedEventManager>
{
	protected override void StartListening(object source)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)((source is FrameworkElement) ? source : null);
		if (val != null)
		{
			val.SizeChanged += DeliverEvent;
		}
	}

	protected override void StopListening(object source)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)((source is FrameworkElement) ? source : null);
		if (val != null)
		{
			val.SizeChanged -= DeliverEvent;
		}
	}
}
