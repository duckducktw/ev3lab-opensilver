using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

namespace NationalInstruments.X3.BrickServerShared;

[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class BinaryMessageBuilder
{
	private MemoryStream _mstream;

	private BinaryWriter _bstream;

	public BinaryMessageBuilder()
	{
		_mstream = new MemoryStream();
		_bstream = new BinaryWriter(_mstream);
	}

	public void Clear()
	{
		_bstream.Seek(0, SeekOrigin.Begin);
		_mstream.SetLength(4L);
		_bstream.Write(0);
	}

	public void Append(byte value)
	{
		_bstream.Write(value);
	}

	public void Append(int value)
	{
		_bstream.Write(value);
	}

	public void Append(string value)
	{
		Append(Encoding.UTF8.GetBytes(value));
	}

	public void Append(byte[] buffer)
	{
		_bstream.Write(buffer.Length);
		_bstream.Write(buffer);
	}

	public byte[] ToBytes()
	{
		int num = (int)_mstream.Length;
		_bstream.Seek(0, SeekOrigin.Begin);
		_bstream.Write(num - 4);
		return _mstream.ToArray();
	}
}
