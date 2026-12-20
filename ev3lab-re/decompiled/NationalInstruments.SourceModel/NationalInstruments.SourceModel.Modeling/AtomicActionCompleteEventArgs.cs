using System;

namespace NationalInstruments.SourceModel.Modeling;

public class AtomicActionCompleteEventArgs : EventArgs
{
	public const int StandardPassReact = 0;

	public const int StandardPassCleanup = 1;

	public const int StandardPassFinalize = 2;

	private bool _needsAnotherPass;

	public int Pass { get; private set; }

	public bool NeedsAnotherPass
	{
		get
		{
			return _needsAnotherPass;
		}
		set
		{
			if (value)
			{
				_needsAnotherPass = value;
			}
		}
	}

	public AtomicActionCompleteEventArgs(int pass)
	{
		Pass = pass;
		_needsAnotherPass = false;
	}
}
