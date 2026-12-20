using System;

namespace NationalInstruments.Core;

public sealed class DisposeAction : IDisposable
{
	private readonly Action _disposalAction;

	public static readonly DisposeAction DisabledInstance = new DisposeAction(null);

	public bool Enabled => _disposalAction != null;

	public Action DisposalAction => _disposalAction;

	public DisposeAction(Action disposalAction)
	{
		_disposalAction = disposalAction;
	}

	public void Dispose()
	{
		if (_disposalAction != null)
		{
			_disposalAction();
		}
	}
}
