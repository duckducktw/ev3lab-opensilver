using System;
using System.IO;
using System.Linq;
using System.Text;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogFileReader(Stream stream, int bufferSize) : BinaryReader(stream)
{
	private const int BufferSize = 1024;

	private char[] _lineBuffer = new char[1024];

	public string ReadHeaderLine()
	{
		int num = 0;
		char[] array = new char[2];
		StringBuilder stringBuilder = null;
		bool flag = false;
		while (base.Read(array, 0, 2) > 0)
		{
			if (array[1] == '\r')
			{
				_lineBuffer[num++] = array[0];
				base.ReadChar();
				flag = true;
			}
			else if (array[0] == '\r')
			{
				flag = true;
			}
			else
			{
				_lineBuffer[num] = array[0];
				_lineBuffer[num + 1] = array[1];
				num += 2;
				if (num >= 1024)
				{
					stringBuilder = new StringBuilder(1104);
					stringBuilder.Append(_lineBuffer, 0, 1024);
					num = 0;
				}
			}
			if (!flag)
			{
				continue;
			}
			if (stringBuilder == null)
			{
				if (num > 0)
				{
					return new string(_lineBuffer, 0, num);
				}
				return string.Empty;
			}
			if (num > 0)
			{
				stringBuilder.Append(_lineBuffer, 0, num);
			}
			return stringBuilder.ToString();
		}
		if (stringBuilder != null)
		{
			if (num > 0)
			{
				stringBuilder.Append(_lineBuffer, 0, num);
			}
			return stringBuilder.ToString();
		}
		if (num > 0)
		{
			return new string(_lineBuffer, 0, num);
		}
		return null;
	}

	public double[] ReadDataSample(int numberOfColumns)
	{
		int num = 0;
		byte[] second = new byte[4] { 255, 255, 255, 255 };
		double[] array = new double[numberOfColumns];
		for (int i = 0; i < numberOfColumns; i++)
		{
			byte[] array2 = base.ReadBytes(4);
			if (array2.Length == 0)
			{
				return null;
			}
			if (Enumerable.SequenceEqual(array2, second))
			{
				num++;
			}
			else
			{
				array[i] = BitConverter.ToSingle(array2, 0);
				num = 0;
			}
			if (num == 2)
			{
				return null;
			}
		}
		return array;
	}
}
