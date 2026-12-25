using System;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PixelGrid : PixelGridBase<PixelState>
{
	public PixelGrid(int w, int h)
		: base(w, h)
	{
	}

	public PixelGrid Clone()
	{
		PixelGrid pixelGrid = new PixelGrid(Width, Height);
		using (pixelGrid.Suspend())
		{
			for (int i = 0; i < Width; i++)
			{
				for (int j = 0; j < Height; j++)
				{
					pixelGrid[i, j] = base[i, j];
				}
			}
			return pixelGrid;
		}
	}

	public void Union(PixelGrid other)
	{
		if (Width != other.Width || Height != other.Height)
		{
			throw new ArgumentOutOfRangeException("PixelGrids must have same Width and Height to use Union");
		}
		using (Suspend())
		{
			for (int i = 0; i < Width; i++)
			{
				for (int j = 0; j < Height; j++)
				{
					if (other[i, j] == PixelState.On)
					{
						base[i, j] = other[i, j];
					}
				}
			}
		}
	}

	public void InvertColors()
	{
		using (Suspend())
		{
			for (int i = 0; i < Width; i++)
			{
				for (int j = 0; j < Height; j++)
				{
					if (base[i, j] == PixelState.On)
					{
						base[i, j] = PixelState.Off;
					}
					else if (base[i, j] == PixelState.Off)
					{
						base[i, j] = PixelState.On;
					}
				}
			}
		}
	}

	public void DrawImage(PixelGrid pic, int offsetX, int offsetY)
	{
		using (Suspend())
		{
			int num = Math.Max(offsetX, 0);
			int num2 = Math.Max(offsetY, 0);
			int num3 = Math.Min(Width, pic.Width + offsetX);
			int num4 = Math.Min(Height, pic.Height + offsetY);
			for (int i = num; i < num3; i++)
			{
				for (int j = num2; j < num4; j++)
				{
					PixelState pixelState = pic[i - offsetX, j - offsetY];
					if (pixelState != PixelState.Transparent)
					{
						base[i, j] = pixelState;
					}
				}
			}
		}
	}

	public override ImageSource ToDesignImage(ImageSource source, Color onColor, Color offColor, Color borderColor, out int bitmapWidth, out int bitmapHeight)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		bitmapWidth = 3 * Width + (Width - 1);
		bitmapHeight = 3 * Height + (Height - 1);
		bool flag = false;
		WriteableBitmap val = (WriteableBitmap)(object)((source is WriteableBitmap) ? source : null);
		if (val == null)
		{
			val = new WriteableBitmap(bitmapWidth, bitmapHeight);
			flag = true;
		}
		int num = PixelGridBase<PixelState>.ArgbToPArgbInt32(onColor);
		int num2 = PixelGridBase<PixelState>.ArgbToPArgbInt32(offColor);
		int num3 = PixelGridBase<PixelState>.ArgbToPArgbInt32(borderColor);
		for (int i = 0; i < Width; i++)
		{
			for (int j = 0; j < Height; j++)
			{
				PixelState pixelState = grid[i, j];
				if (pixelState == PixelState.Transparent)
				{
					continue;
				}
				for (int k = 0; k < 3; k++)
				{
					for (int l = 0; l < 3; l++)
					{
						int num4 = i * 4 + k;
						int num5 = j * 4 + l;
						int num6 = num4 + num5 * bitmapWidth;
						val.Pixels[num6] = ((pixelState == PixelState.On) ? num : num2);
					}
				}
			}
		}
		if (!flag)
		{
			return (ImageSource)(object)val;
		}
		for (int m = 1; m < Width / 16; m++)
		{
			int num7 = m * 16 * 3 + m * 16 - 1;
			for (int n = 0; n < bitmapHeight; n++)
			{
				val.Pixels[num7 + n * bitmapWidth] = num3;
			}
		}
		for (int num8 = 1; num8 < Height / 16; num8++)
		{
			int num9 = num8 * 16 * 3 + num8 * 16 - 1;
			for (int num10 = 0; num10 < bitmapWidth; num10++)
			{
				val.Pixels[num10 + num9 * bitmapWidth] = num3;
			}
		}
		return (ImageSource)(object)val;
	}

	public override ImageSource ToPreviewImage(ImageSource source, Color onColor, Color offColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		WriteableBitmap val = (WriteableBitmap)(((object)((source is WriteableBitmap) ? source : null)) ?? ((object)new WriteableBitmap(Width, Height)));
		int num = PixelGridBase<PixelState>.ArgbToPArgbInt32(onColor);
		int num2 = PixelGridBase<PixelState>.ArgbToPArgbInt32(offColor);
		for (int i = 0; i < Width; i++)
		{
			for (int j = 0; j < Height; j++)
			{
				PixelState pixelState = grid[i, j];
				if (pixelState != PixelState.Transparent)
				{
					int num3 = i + j * Width;
					val.Pixels[num3] = ((pixelState == PixelState.On) ? num : num2);
				}
			}
		}
		return (ImageSource)(object)val;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Height; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('\n');
			}
			for (int j = 0; j < Width; j++)
			{
				stringBuilder.Append((char)(base[j, i] + 48));
			}
		}
		return stringBuilder.ToString();
	}

	public override ImageSource ToDesignImage(ImageSource source, Color offColor, Color borderColor, int w, int h, int startx, int starty, out int bitmapWidth, out int bitmapHeight)
	{
		throw new NotImplementedException();
	}
}
