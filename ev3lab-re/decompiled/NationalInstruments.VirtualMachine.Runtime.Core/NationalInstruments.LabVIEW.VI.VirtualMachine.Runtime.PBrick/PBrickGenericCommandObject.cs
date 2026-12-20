using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public class PBrickGenericCommandObject : BinaryWriter
{
	internal MemoryStream _Stream;

	public PBrickGenericCommandObject()
	{
		_Stream = new MemoryStream();
		OutStream = _Stream;
	}

	public byte[] ToArray()
	{
		return _Stream.ToArray();
	}
}
