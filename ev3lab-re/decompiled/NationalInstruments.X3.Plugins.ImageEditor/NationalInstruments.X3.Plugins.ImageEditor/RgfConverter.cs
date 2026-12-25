using System.Collections;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class RgfConverter
{
	public static byte[] ToRgf(byte[] data)
	{
		try
		{
			int num = (data[21] << 24) | (data[20] << 16) | (data[19] << 8) | data[18];
			int num2 = (data[25] << 24) | (data[24] << 16) | (data[23] << 8) | data[22];
			int num3 = (data[13] << 24) | (data[12] << 16) | (data[11] << 8) | data[10];
			int num4 = num2 * (num / 8 + ((num % 8 != 0) ? 1 : 0));
			byte[] array = new byte[num4 + 2];
			array[0] = (byte)num;
			array[1] = (byte)num2;
			BitArray bitArray = new BitArray(num4 * 8);
			int num5 = (4 - num * 3 % 4) % 4;
			int num6 = 0;
			int num7 = 0;
			for (int num8 = num2 - 1; num8 >= 0; num8--)
			{
				num6 = num3 + num8 * (num * 3 + num5);
				for (int i = 0; i < num; i++)
				{
					if (data[num6] == 0 && data[num6 + 1] == 0 && data[num6 + 2] == 0)
					{
						bitArray[num7] = true;
					}
					else
					{
						bitArray[num7] = false;
					}
					num6 += 3;
					num7++;
				}
				num7 += num7 % 8;
			}
			bitArray.CopyTo(array, 2);
			return array;
		}
		catch
		{
			return data;
		}
	}

	public static WriteableBitmap ToBitmap(byte[] rgfData)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int num = rgfData[0];
		int num2 = rgfData[1];
		BitArray bitArray = new BitArray(rgfData.Skip(2).ToArray());
		WriteableBitmap val = new WriteableBitmap(num, num2);
		int num3 = 0;
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				Color color = (bitArray[num3] ? Colors.Black : Colors.White);
				val.Pixels[j + i * num] = PixelGridBase<PixelState>.ArgbToPArgbInt32(color);
				num3++;
			}
			if (num3 % 8 != 0)
			{
				num3 += 8 - num3 % 8;
			}
		}
		return val;
	}
}
