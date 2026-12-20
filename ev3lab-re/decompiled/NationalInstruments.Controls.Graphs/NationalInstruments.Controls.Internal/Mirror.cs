using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

[DataTypeDescriptor(typeof(MirrorDescriptor<, >))]
internal struct Mirror<TData>
{
	public TData Value { get; private set; }

	public bool IsMirrored { get; private set; }

	public Mirror(TData value, bool isMirrored)
	{
		this = default;
		Value = value;
		IsMirrored = isMirrored;
	}
}
