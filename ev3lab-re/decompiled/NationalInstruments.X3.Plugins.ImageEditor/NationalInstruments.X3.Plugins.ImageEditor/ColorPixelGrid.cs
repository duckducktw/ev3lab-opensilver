using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class ColorPixelGrid : PixelGridBase<Color>
{
	public ColorPixelGrid(int w, int h)
		: base(w, h)
	{
	}

	public ColorPixelGrid(WriteableBitmap image, int w, float aspectRatio)
		: base(w, (int)((float)w / aspectRatio))
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)w / aspectRatio;
		WriteableBitmap val = WriteableBitmapExtensions.Resize(image, w, (int)num, WriteableBitmapExtensions.Interpolation.Bilinear);
		using (Suspend())
		{
			for (int i = 0; i < ((BitmapSource)val).PixelWidth; i++)
			{
				for (int j = 0; j < ((BitmapSource)val).PixelHeight; j++)
				{
					base[i, j] = PixelGridBase<Color>.PArgbInt32ToArgb(val.Pixels[i + j * ((BitmapSource)val).PixelWidth]);
				}
			}
		}
	}

	public ColorPixelGrid Clone()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ColorPixelGrid colorPixelGrid = new ColorPixelGrid(Width, Height);
		using (colorPixelGrid.Suspend())
		{
			for (int i = 0; i < Width; i++)
			{
				for (int j = 0; j < Height; j++)
				{
					colorPixelGrid[i, j] = base[i, j];
				}
			}
			return colorPixelGrid;
		}
	}

	public void DrawImage(ColorPixelGrid pic, int offsetX, int offsetY)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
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
					Color value = pic[i - offsetX, j - offsetY];
					base[i, j] = value;
				}
			}
		}
	}

	public override ImageSource ToDesignImage(ImageSource source, Color offColor, Color borderColor, int wDestinationGrid, int hDestinationGrid, int startx, int starty, out int bitmapWidth, out int bitmapHeight)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		bitmapWidth = 3 * wDestinationGrid + (wDestinationGrid - 1);
		bitmapHeight = 3 * hDestinationGrid + (hDestinationGrid - 1);
		WriteableBitmap val = (WriteableBitmap)(object)((source is WriteableBitmap) ? source : null);
		if (val == null)
		{
			val = new WriteableBitmap(bitmapWidth, bitmapHeight);
		}
		PixelGridBase<Color>.ArgbToPArgbInt32(offColor);
		int num = PixelGridBase<Color>.ArgbToPArgbInt32(borderColor);
		for (int i = 0; i < wDestinationGrid; i++)
		{
			for (int j = 0; j < hDestinationGrid; j++)
			{
				int num2 = i - startx;
				int num3 = j - starty;
				Color color;
				if ((num2 >= Width || num3 >= Height) && i < wDestinationGrid && j < hDestinationGrid)
				{
					color = offColor;
				}
				else
				{
					if (num2 >= Width || num3 >= Height)
					{
						continue;
					}
					color = ((num2 >= 0 && num3 >= 0) ? grid[num2, num3] : offColor);
				}
				for (int k = 0; k < 3; k++)
				{
					for (int l = 0; l < 3; l++)
					{
						int num4 = i * 4 + k;
						int num5 = j * 4 + l;
						int num6 = num4 + num5 * bitmapWidth;
						val.Pixels[num6] = PixelGridBase<Color>.ArgbToPArgbInt32(color);
					}
				}
			}
		}
		for (int m = 1; m < wDestinationGrid / 16; m++)
		{
			int num7 = m * 16 * 3 + m * 16 - 1;
			for (int n = 0; n < bitmapHeight; n++)
			{
				val.Pixels[num7 + n * bitmapWidth] = num;
			}
		}
		for (int num8 = 1; num8 < hDestinationGrid / 16; num8++)
		{
			int num9 = num8 * 16 * 3 + num8 * 16 - 1;
			for (int num10 = 0; num10 < bitmapWidth; num10++)
			{
				val.Pixels[num10 + num9 * bitmapWidth] = num;
			}
		}
		return (ImageSource)(object)val;
	}

	public ImageSource ToThresholdImage(ImageSource source, Color onColor, Color offColor, Color borderColor, int wDestinationGrid, int hDestinationGrid, int startx, int starty, float threshold, out int bitmapWidth, out int bitmapHeight)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		bitmapWidth = 3 * wDestinationGrid + (wDestinationGrid - 1);
		bitmapHeight = 3 * hDestinationGrid + (hDestinationGrid - 1);
		WriteableBitmap val = (WriteableBitmap)(object)((source is WriteableBitmap) ? source : null);
		if (val == null)
		{
			val = new WriteableBitmap(bitmapWidth, bitmapHeight);
		}
		PixelGridBase<Color>.ArgbToPArgbInt32(offColor);
		PixelGridBase<Color>.ArgbToPArgbInt32(onColor);
		int num = PixelGridBase<Color>.ArgbToPArgbInt32(borderColor);
		for (int i = 0; i < wDestinationGrid; i++)
		{
			for (int j = 0; j < hDestinationGrid; j++)
			{
				int num2 = i - startx;
				int num3 = j - starty;
				Color color;
				if ((num2 >= Width || num3 >= Height) && i < wDestinationGrid && j < hDestinationGrid)
				{
					color = offColor;
				}
				else
				{
					if (num2 >= Width || num3 >= Height)
					{
						continue;
					}
					if (num2 >= 0 && num3 >= 0)
					{
						color = ((SimpleThreshold(threshold, grid[num2, num3]) == PixelState.On) ? onColor : offColor);
					}
					else
					{
						color = offColor;
					}
				}
				for (int k = 0; k < 3; k++)
				{
					for (int l = 0; l < 3; l++)
					{
						int num4 = i * 4 + k;
						int num5 = j * 4 + l;
						int num6 = num4 + num5 * bitmapWidth;
						val.Pixels[num6] = PixelGridBase<Color>.ArgbToPArgbInt32(color);
					}
				}
			}
		}
		for (int m = 1; m < wDestinationGrid / 16; m++)
		{
			int num7 = m * 16 * 3 + m * 16 - 1;
			for (int n = 0; n < bitmapHeight; n++)
			{
				val.Pixels[num7 + n * bitmapWidth] = num;
			}
		}
		for (int num8 = 1; num8 < hDestinationGrid / 16; num8++)
		{
			int num9 = num8 * 16 * 3 + num8 * 16 - 1;
			for (int num10 = 0; num10 < bitmapWidth; num10++)
			{
				val.Pixels[num10 + num9 * bitmapWidth] = num;
			}
		}
		return (ImageSource)(object)val;
	}

	public PixelGrid ToPixelGrid(float threshold, int wDest, int hDest, int startx, int starty)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		PixelGrid pixelGrid = new PixelGrid(wDest, hDest);
		for (int i = 0; i < wDest; i++)
		{
			for (int j = 0; j < hDest; j++)
			{
				int num = i - startx;
				int num2 = j - starty;
				PixelState value;
				if ((num >= Width || num2 >= Height) && i < wDest && j < hDest)
				{
					value = PixelState.Off;
				}
				else
				{
					if (num >= Width || num2 >= Height)
					{
						continue;
					}
					value = ((num >= 0 && num2 >= 0) ? SimpleThreshold(threshold, grid[num, num2]) : PixelState.Off);
				}
				pixelGrid[i, j] = value;
			}
		}
		return pixelGrid;
	}

	public override ImageSource ToPreviewImage(ImageSource source, Color onColor, Color offColor)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		WriteableBitmap val = (WriteableBitmap)(((object)((source is WriteableBitmap) ? source : null)) ?? ((object)new WriteableBitmap(Width, Height)));
		for (int i = 0; i < Width; i++)
		{
			for (int j = 0; j < Height; j++)
			{
				Color color = grid[i, j];
				int num = i + j * Width;
				val.Pixels[num] = PixelGridBase<Color>.ArgbToPArgbInt32(color);
			}
		}
		return (ImageSource)(object)val;
	}

	public override ImageSource ToDesignImage(ImageSource source, Color onColor, Color offColor, Color borderColor, out int bitmapWidth, out int bitmapHeight)
	{
		throw new NotImplementedException();
	}

	private PixelState SimpleThreshold(float threshold, Color input)
	{
		int num = (int)(threshold * 255f);
		int num2 = num * num;
		int num3 = 3 * num2;
		int num4 = input.R * input.R + input.G * input.G + input.B * input.B;
		if (num4 <= num3)
		{
			return PixelState.On;
		}
		return PixelState.Off;
	}
}
