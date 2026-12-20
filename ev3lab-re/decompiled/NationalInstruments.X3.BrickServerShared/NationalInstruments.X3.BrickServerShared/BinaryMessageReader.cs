using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

namespace NationalInstruments.X3.BrickServerShared;

[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class BinaryMessageReader
{
	private MemoryStream _mstream;

	private BinaryReader _bstream;

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "bytes", Justification = "TODO")]
	public void Attach(byte[] bytes)
	{
		_mstream = new MemoryStream(bytes, 0, bytes.Length);
		_bstream = new BinaryReader(_mstream);
	}

	public void Detach()
	{
		_bstream = null;
		_mstream = null;
	}

	public byte[] ReadBytes()
	{
		int count = _bstream.ReadInt32();
		return _bstream.ReadBytes(count);
	}

	public string ReadString()
	{
		byte[] array = ReadBytes();
		return Encoding.UTF8.GetString(array, 0, array.Length);
	}

	public byte ReadByte()
	{
		return _bstream.ReadByte();
	}

	public int ReadInt32()
	{
		return _bstream.ReadInt32();
	}
}
