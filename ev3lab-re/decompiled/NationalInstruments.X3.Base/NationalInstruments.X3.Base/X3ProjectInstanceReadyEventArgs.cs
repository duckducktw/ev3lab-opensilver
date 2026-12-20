using System;

namespace NationalInstruments.X3.Base;

public class X3ProjectInstanceReadyEventArgs : EventArgs
{
	public X3ProjectInstance X3ProjectInstance { get; private set; }

	public X3ProjectInstanceReadyEventArgs(X3ProjectInstance x3ProjectInstance)
	{
		X3ProjectInstance = x3ProjectInstance;
	}
}
