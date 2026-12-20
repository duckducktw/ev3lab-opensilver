using System;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

internal static class TheCLRRuntime
{
	internal static EventHandler<VIActivationEventArg> VIActivationEventHandler;

	internal static void OnVIActivated(string viName, bool activated)
	{
		EventHandler<VIActivationEventArg> vIActivationEventHandler = VIActivationEventHandler;
		if (vIActivationEventHandler != null)
		{
			ExecutionHelper.UIDispatcher.BeginInvoke((Delegate)vIActivationEventHandler, new object[2]
			{
				null,
				new VIActivationEventArg(null, viName, activated)
			});
		}
	}
}
