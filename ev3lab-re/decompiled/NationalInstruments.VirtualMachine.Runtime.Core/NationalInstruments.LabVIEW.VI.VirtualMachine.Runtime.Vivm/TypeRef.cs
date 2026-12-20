using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "TODO")]
public struct TypeRef
{
	private int _offset;

	public int Offset => _offset;

	public TypeRef(int offset)
	{
		_offset = offset;
	}
}
