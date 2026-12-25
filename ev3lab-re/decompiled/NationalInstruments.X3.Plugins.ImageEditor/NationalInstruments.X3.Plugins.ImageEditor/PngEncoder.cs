using System;
using System.IO;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PngEncoder
{
	private const int _ADLER32_BASE = 65521;

	private const int _MAXBLOCK = 65535;

	private static byte[] _HEADER = new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 };

	private static byte[] _IHDR = new byte[4] { 73, 72, 68, 82 };

	private static byte[] _GAMA = new byte[4] { 103, 65, 77, 65 };

	private static byte[] _IDAT = new byte[4] { 73, 68, 65, 84 };

	private static byte[] _IEND = new byte[4] { 73, 69, 78, 68 };

	private static byte[] _4BYTEDATA;

	private static byte[] _ARGB;

	private static uint[] _crcTable;

	private static bool _crcTableComputed;

	public static MemoryStream Encode(byte[] data, int width, int height)
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(_HEADER, 0, _HEADER.Length);
		byte[] bytes = BitConverter.GetBytes(width);
		_ARGB[0] = bytes[3];
		_ARGB[1] = bytes[2];
		_ARGB[2] = bytes[1];
		_ARGB[3] = bytes[0];
		bytes = BitConverter.GetBytes(height);
		_ARGB[4] = bytes[3];
		_ARGB[5] = bytes[2];
		_ARGB[6] = bytes[1];
		_ARGB[7] = bytes[0];
		WriteChunk(memoryStream, _IHDR, _ARGB);
		bytes = BitConverter.GetBytes(100000);
		_4BYTEDATA[0] = bytes[3];
		_4BYTEDATA[1] = bytes[2];
		_4BYTEDATA[2] = bytes[1];
		_4BYTEDATA[3] = bytes[0];
		WriteChunk(memoryStream, _GAMA, _4BYTEDATA);
		uint num = (uint)(width * 4 + 1);
		uint num2 = num * (uint)height;
		uint value = ComputeAdler32(data);
		MemoryStream memoryStream2 = new MemoryStream();
		uint num3 = 65535 / num;
		uint num4 = num3 * num;
		uint num5 = num2;
		uint num6 = ((num2 % num4 != 0) ? (num2 / num4 + 1) : (num2 / num4));
		memoryStream2.WriteByte(120);
		memoryStream2.WriteByte(218);
		for (uint num7 = 0u; num7 < num6; num7++)
		{
			ushort num8 = (ushort)((num5 < num4) ? num5 : num4);
			if (num8 == num5)
			{
				memoryStream2.WriteByte(1);
			}
			else
			{
				memoryStream2.WriteByte(0);
			}
			memoryStream2.Write(BitConverter.GetBytes(num8), 0, 2);
			memoryStream2.Write(BitConverter.GetBytes((ushort)(~num8)), 0, 2);
			memoryStream2.Write(data, (int)(num7 * num4), num8);
			num5 -= num4;
		}
		WriteReversedBuffer(memoryStream2, BitConverter.GetBytes(value));
		memoryStream2.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[memoryStream2.Length];
		memoryStream2.Read(array, 0, (int)memoryStream2.Length);
		WriteChunk(memoryStream, _IDAT, array);
		WriteChunk(memoryStream, _IEND, new byte[0]);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	private static void WriteReversedBuffer(Stream stream, byte[] data)
	{
		int num = data.Length;
		byte[] array = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = data[num - i - 1];
		}
		stream.Write(array, 0, num);
	}

	private static void WriteChunk(Stream stream, byte[] type, byte[] data)
	{
		int num = type.Length;
		byte[] array = new byte[type.Length + data.Length];
		for (int i = 0; i < type.Length; i++)
		{
			array[i] = type[i];
		}
		for (int i = 0; i < data.Length; i++)
		{
			array[i + num] = data[i];
		}
		WriteReversedBuffer(stream, BitConverter.GetBytes(data.Length));
		stream.Write(array, 0, array.Length);
		WriteReversedBuffer(stream, BitConverter.GetBytes(GetCRC(array)));
	}

	private static void MakeCRCTable()
	{
		for (int i = 0; i < 256; i++)
		{
			uint num = (uint)i;
			for (int j = 0; j < 8; j++)
			{
				num = (((num & 1) == 0) ? (num >> 1) : (0xEDB88320u ^ (num >> 1)));
			}
			_crcTable[i] = num;
		}
		_crcTableComputed = true;
	}

	private static uint UpdateCRC(uint crc, byte[] buf, int len)
	{
		uint num = crc;
		if (!_crcTableComputed)
		{
			MakeCRCTable();
		}
		for (int i = 0; i < len; i++)
		{
			num = _crcTable[(num ^ buf[i]) & 0xFF] ^ (num >> 8);
		}
		return num;
	}

	private static uint GetCRC(byte[] buf)
	{
		return UpdateCRC(uint.MaxValue, buf, buf.Length) ^ 0xFFFFFFFFu;
	}

	private static uint ComputeAdler32(byte[] buf)
	{
		uint num = 1u;
		uint num2 = 0u;
		int num3 = buf.Length;
		for (int i = 0; i < num3; i++)
		{
			num = (num + buf[i]) % 65521;
			num2 = (num2 + num) % 65521;
		}
		return (num2 << 16) + num;
	}

	static PngEncoder()
	{
		byte[] array = new byte[4];
		_4BYTEDATA = array;
		_ARGB = new byte[13]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 8, 6,
			0, 0, 0
		};
		_crcTable = new uint[256];
		_crcTableComputed = false;
	}
}
