using System;
using System.Collections;

namespace Microsoft.Silverlight.Testing;

public static class CodeCoverage
{
	private static BitArray _blocks = new BitArray(0);

	private static int _hitBlocks;

	public static int HitBlockCount => _blocks.Count;

	public static int BlockCount => _blocks.Count;

	public static void Visit(uint id)
	{
		if (_blocks.Length <= (int)id)
		{
			_blocks.Length = (int)(id + 1);
		}
		if (!_blocks[(int)id])
		{
			_hitBlocks++;
		}
		_blocks[(int)id] = true;
	}

	public static string GetCoverageData()
	{
		int num = _blocks.Length;
		int num2 = 8 - num % 8;
		if (num2 < 8)
		{
			_blocks.Length += num2;
			num += num2;
		}
		byte[] array = new byte[num / 8];
		for (int i = 0; i < num; i += 8)
		{
			byte b = 0;
			for (int j = 0; j < 8; j++)
			{
				if (_blocks[i + j])
				{
					b |= (byte)(1 << 7 - j);
				}
			}
			array[i / 8] = b;
		}
		return Convert.ToBase64String(array);
	}
}
