using System.Text;

namespace FluxJpeg.Core;

internal class JpegHeader
{
	public byte Marker;

	public byte[] Data;

	internal bool IsJFIF = false;

	public new string ToString => Encoding.UTF8.GetString(Data, 0, Data.Length);
}
