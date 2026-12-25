using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public static class WaveformPainter
{
	private const int background = -16777216;

	private const int selected = -16747754;

	private const int unselected = -9211021;

	private static Color GradientStart;

	private static Color GradientEnd;

	private static Color[] colorLUT;

	static WaveformPainter()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		GradientStart = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		GradientEnd = Color.FromArgb(byte.MaxValue, byte.MaxValue, (byte)0, (byte)0);
		string arg = typeof(SoundEditor).Assembly.FullName.Split(new char[1] { ',' })[0];
		BitmapImage val = new BitmapImage();
		val.CreateOptions = (BitmapCreateOptions)0;
		val.ImageOpened += img_ImageOpened;
		val.UriSource = new Uri($"/{arg};component/Resources/colorTex.png", UriKind.Relative);
	}

	private static void img_ImageOpened(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		WriteableBitmap val = new WriteableBitmap((BitmapSource)sender);
		colorLUT = new Color[((BitmapSource)val).PixelWidth];
		int num = 0;
		int num2 = 0;
		while (num2 < ((BitmapSource)val).PixelWidth)
		{
			ref Color reference = ref colorLUT[num2];
			reference = ConvertFromPremultipliedAlpha(val.Pixels[num2]);
			num2++;
			num++;
		}
	}

	private static void EnsureColorLut()
	{
		if (colorLUT != null && colorLUT.Length > 0)
		{
			return;
		}
		colorLUT = new Color[64];
		for (int i = 0; i < colorLUT.Length; i++)
		{
			float t = i / (float)(colorLUT.Length - 1);
			colorLUT[i] = Color.FromArgb(255, (byte)(20 + 235 * t), (byte)(180 - 120 * t), (byte)(255 - 200 * t));
		}
	}

	public static void DrawWaveform(this WriteableBitmap image, RangeFinder buffer, int start, int end, double selectionStart, double selectionEnd)
	{
		EnsureColorLut();
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		long num = end - start;
		int pixelWidth = ((BitmapSource)image).PixelWidth;
		int pixelHeight = ((BitmapSource)image).PixelHeight;
		int val = 0;
		int val2 = pixelHeight;
		int num2 = 65536;
		for (int i = 0; i < pixelWidth; i++)
		{
			for (int j = 0; j < pixelHeight; j++)
			{
				image.Pixels[i + j * pixelWidth] = -16777216;
			}
			long num3 = i * num / pixelWidth + start;
			long num4 = Math.Max((i + 1) * num / pixelWidth + start - 1, num3);
			MinMax minMax = buffer.GetMinMax((int)num3, (int)num4);
			int val3 = (int)minMax.Min * pixelHeight / num2;
			int val4 = (int)minMax.Max * pixelHeight / num2;
			val3 = Math.Min(val2, val3);
			val4 = Math.Max(val, val4);
			val2 = val4;
			val = val3;
			if (val3 > 0)
			{
				val3--;
			}
			int num5 = (val4 - val3) / 2;
			if (num5 == 0)
			{
				num5++;
			}
			for (int k = val3; k <= val4; k++)
			{
				float num7;
				if (k < val3 + num5)
				{
					float num6 = (float)(k - val3) / (float)num5;
					num7 = (1f - num6) * (float)colorLUT.Length;
				}
				else if (k > val3 + num5)
				{
					float num6 = (float)(val4 - k) / (float)num5;
					num7 = (1f - num6) * (float)colorLUT.Length;
				}
				else
				{
					num7 = 0f;
				}
				Color color = colorLUT[(int)Math.Min(Math.Floor(num7), colorLUT.Length - 1)];
				int num8 = ConvertToPremultipliedAlpha(color);
				image.Pixels[i + k * pixelWidth] = num8;
			}
		}
	}

	public static void UpdateSelection(this WriteableBitmap image, double selectionStart, double selectionEnd)
	{
		int pixelWidth = ((BitmapSource)image).PixelWidth;
		int pixelHeight = ((BitmapSource)image).PixelHeight;
		for (int i = 0; i < pixelWidth; i++)
		{
			int num = (((double)i > selectionStart * (double)pixelWidth && (double)i < selectionEnd * (double)pixelWidth) ? (-16747754) : (-9211021));
			for (int j = 0; j < pixelHeight; j++)
			{
				if (image.Pixels[i + j * pixelWidth] != -16777216)
				{
					image.Pixels[i + j * pixelWidth] = num;
				}
			}
		}
	}

	public static void ClearWaveform(this WriteableBitmap image)
	{
		int pixelWidth = ((BitmapSource)image).PixelWidth;
		int pixelHeight = ((BitmapSource)image).PixelHeight;
		for (int i = 0; i < pixelWidth; i++)
		{
			for (int j = 0; j < pixelHeight; j++)
			{
				image.Pixels[i + j * pixelWidth] = -16777216;
			}
		}
	}

	private static int ConvertToPremultipliedAlpha(Color color)
	{
		return (color.A << 24) + (color.R << 16) + (color.G << 8) + color.B;
	}

	private static Color ConvertFromPremultipliedAlpha(int color)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return Color.FromArgb((byte)((color >> 24) & 0xFF), (byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF));
	}
}
