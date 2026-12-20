using System;

namespace NationalInstruments;

public interface IIndicateDisposed : IDisposable
{
	bool IsDisposed
	{
		[AccessibleAfterDispose]
		get;
	}
}
