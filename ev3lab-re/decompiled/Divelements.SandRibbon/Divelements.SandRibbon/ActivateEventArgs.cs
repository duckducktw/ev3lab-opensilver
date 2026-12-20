using System;

namespace Divelements.SandRibbon;

public class ActivateEventArgs : EventArgs
{
	private ActivationMethod x806626072f25a731;

	public ActivationMethod ActivationMethod => x806626072f25a731;

	internal ActivateEventArgs(ActivationMethod activationMethod)
	{
		x806626072f25a731 = activationMethod;
	}
}
