using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class BitmapEncoder
{
	private WriteableBitmap bmp;

	public BitmapEncoder(FrameworkElement element)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		bmp = new WriteableBitmap((int)element.ActualWidth, (int)element.ActualHeight);
		bmp.Render((UIElement)(object)element, (Transform)new ScaleTransform());
		bmp.Invalidate();
	}

	public BitmapEncoder(BitmapSource bitmap)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		bmp = new WriteableBitmap(bitmap);
	}

	public BitmapEncoder(WriteableBitmap bitmap)
	{
		bmp = bitmap;
	}

	public byte[] GetBitmapData()
	{
		List<byte> list = new List<byte>();
		List<byte> list2 = new List<byte>();
		WriteRowsToBytes(list2);
		int count = list2.Count;
		int num = 54;
		list.Add(66);
		list.Add(77);
		list.AddRange(GenerateLittleEndianNumberOfLength(num + count, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(0, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(54, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(40, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(((BitmapSource)bmp).PixelWidth, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(((BitmapSource)bmp).PixelHeight, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(1, 2));
		list.AddRange(GenerateLittleEndianNumberOfLength(24, 2));
		list.AddRange(GenerateLittleEndianNumberOfLength(0, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(count, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(2835, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(2835, 4));
		list.AddRange(GenerateLittleEndianNumberOfLength(0, 8));
		list.AddRange(list2);
		return list.ToArray();
	}

	private void WriteRowsToBytes(List<byte> bytes)
	{
		for (int num = ((BitmapSource)bmp).PixelHeight - 1; num >= 0; num--)
		{
			WriteRowToBytes(num, bytes);
		}
	}

	private void WriteRowToBytes(int y, List<byte> bytes)
	{
		int pixelWidth = ((BitmapSource)bmp).PixelWidth;
		for (int i = 0; i < pixelWidth; i++)
		{
			int num = bmp.Pixels[pixelWidth * y + i];
			byte item = (byte)((num >> 16) & 0xFF);
			byte item2 = (byte)((num >> 8) & 0xFF);
			byte item3 = (byte)(num & 0xFF);
			bytes.Add(item3);
			bytes.Add(item2);
			bytes.Add(item);
		}
		int length = (4 - pixelWidth * 3 % 4) % 4;
		bytes.AddRange(GenerateBlankBytes(length));
	}

	private IList<byte> GenerateBlankBytes(int length)
	{
		List<byte> list = new List<byte>();
		for (int i = 0; i < length; i++)
		{
			list.Add(0);
		}
		return list;
	}

	private IList<byte> GenerateLittleEndianNumberOfLength(int value, int length)
	{
		IList<byte> list = new List<byte>();
		for (int i = 0; i < length; i++)
		{
			if (value == 0)
			{
				break;
			}
			byte item = (byte)(value & 0xFF);
			value >>= 8;
			list.Add(item);
		}
		while (list.Count < length)
		{
			list.Add(0);
		}
		return list;
	}
}
