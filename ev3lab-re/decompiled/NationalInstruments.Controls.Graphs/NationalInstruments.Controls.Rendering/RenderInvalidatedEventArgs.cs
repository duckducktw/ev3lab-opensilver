using System;

namespace NationalInstruments.Controls.Rendering;

public sealed class RenderInvalidatedEventArgs : EventArgs
{
	private static readonly RenderInvalidatedEventArgs _visualChangeInstance = new RenderInvalidatedEventArgs(RenderInvalidatedReason.VisualChange);

	private static readonly RenderInvalidatedEventArgs _positionalChangeInstance = new RenderInvalidatedEventArgs(RenderInvalidatedReason.PositionalChange);

	private static readonly RenderInvalidatedEventArgs _visualAndPositionalChangeInstance = new RenderInvalidatedEventArgs(RenderInvalidatedReason.VisualAndPositionalChange);

	private readonly RenderInvalidatedReason _reason;

	public static RenderInvalidatedEventArgs VisualChange => _visualChangeInstance;

	public static RenderInvalidatedEventArgs PositionalChange => _positionalChangeInstance;

	public static RenderInvalidatedEventArgs VisualAndPositionalChange => _visualAndPositionalChangeInstance;

	public RenderInvalidatedReason Reason => _reason;

	public override string ToString()
	{
		return typeof(RenderInvalidatedEventArgs).Name + ": Reason=" + Reason;
	}

	private RenderInvalidatedEventArgs(RenderInvalidatedReason reason)
	{
		_reason = reason;
	}
}
