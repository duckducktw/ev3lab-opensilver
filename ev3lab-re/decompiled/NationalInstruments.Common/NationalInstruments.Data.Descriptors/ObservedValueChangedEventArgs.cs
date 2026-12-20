using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Descriptors;

public sealed class ObservedValueChangedEventArgs : EventArgs
{
	private readonly ReadOnlyCollection<IBuffer> _buffers;

	public ReadOnlyCollection<IBuffer> Buffers => _buffers;

	public ObservedValueChangedEventArgs(IList<IBuffer> buffers)
	{
		buffers.GuardParam("buffers").NotNull().NotEmpty()
			.NoNullElements();
		_buffers = buffers.ToReadOnlyCollection();
	}
}
