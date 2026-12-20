using System;
using System.Collections;
using System.Diagnostics;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal sealed class BufferDebugView
{
	private readonly IBuffer _buffer;

	public Unit Unit => _buffer.Unit;

	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TraitSet Traits => _buffer.Traits;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public Array Items => CollectionDebugView.GetItems(_buffer.AssertType<IEnumerable>(new string[0]), _buffer.DataType);

	public BufferDebugView(IBuffer buffer)
	{
		_buffer = buffer;
	}
}
