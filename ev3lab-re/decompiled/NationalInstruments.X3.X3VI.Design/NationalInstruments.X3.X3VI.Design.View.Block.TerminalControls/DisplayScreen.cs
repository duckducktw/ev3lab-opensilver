using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

internal class DisplayScreen
{
	private const int LightGrayBG = -2236963;

	private const int LightGreyGrid = -5592406;

	private const int Black = -16777216;

	private const int White = -1;

	private BitArray _imageBits;

	private int _screenWidth;

	private int _screenHeight;

	private bool _isEV3;

	private static Dictionary<DisplayFont, DisplayAdornerFont> _fontInfo = new Dictionary<DisplayFont, DisplayAdornerFont>
	{
		{
			DisplayFont.Normal,
			new NormalFont()
		},
		{
			DisplayFont.Small,
			new SmallFont()
		},
		{
			DisplayFont.Large,
			new LargeFont()
		},
		{
			DisplayFont.Tiny,
			new TinyFont()
		}
	};

	internal DisplayScreen(int width, int height, bool ev3)
	{
		_screenWidth = width;
		_screenHeight = height;
		_isEV3 = ev3;
		_imageBits = new BitArray(_screenWidth * _screenHeight, defaultValue: false);
	}

	internal void DrawScreenToWriteableBitmap(ref WriteableBitmap wb, bool colored, bool drawGrid)
	{
		int num = (colored ? (-16777216) : (-1));
		for (int i = 0; i < wb.Pixels.Length; i++)
		{
			bool flag = drawGrid && (i / _screenWidth % 10 == 9 || i % _screenWidth % 8 == 7);
			ref int reference = ref wb.Pixels[i];
			int num2;
			if (_imageBits[i])
			{
				num2 = num;
			}
			else
			{
				num2 = (flag ? (-5592406) : (-2236963));
			}
			reference = num2;
		}
	}

	internal void DLcdDrawPixel(int X0, int Y0)
	{
		if (X0 >= 0 && X0 < _screenWidth && Y0 >= 0 && Y0 < _screenHeight)
		{
			_imageBits[X0 + Y0 * _screenWidth] = true;
		}
	}

	internal void DLcdPlotPoints(int X0, int Y0, int X1, int Y1)
	{
		DLcdDrawPixel(X0 + X1, Y0 + Y1);
		DLcdDrawPixel(X0 - X1, Y0 + Y1);
		DLcdDrawPixel(X0 + X1, Y0 - Y1);
		DLcdDrawPixel(X0 - X1, Y0 - Y1);
		DLcdDrawPixel(X0 + Y1, Y0 + X1);
		DLcdDrawPixel(X0 - Y1, Y0 + X1);
		DLcdDrawPixel(X0 + Y1, Y0 - X1);
		DLcdDrawPixel(X0 - Y1, Y0 - X1);
	}

	internal void DLcdDrawCircle(int X0, int Y0, int R)
	{
		int i = 0;
		int num = R;
		int num2 = 3 - 2 * R;
		for (; i < num; i++)
		{
			DLcdPlotPoints(X0, Y0, i, num);
			if (num2 < 0)
			{
				num2 = num2 + 4 * i + 6;
				continue;
			}
			num2 = num2 + 4 * (i - num) + 10;
			num--;
		}
		DLcdPlotPoints(X0, Y0, i, num);
	}

	internal void DLcdPlotLines(int X0, int Y0, int X1, int Y1)
	{
		DLcdDrawLine(X0 - X1, Y0 + Y1, X0 + X1, Y0 + Y1);
		DLcdDrawLine(X0 - X1, Y0 - Y1, X0 + X1, Y0 - Y1);
		DLcdDrawLine(X0 - Y1, Y0 + X1, X0 + Y1, Y0 + X1);
		DLcdDrawLine(X0 - Y1, Y0 - X1, X0 + Y1, Y0 - X1);
	}

	internal void DLcdFillCircle(int X0, int Y0, int R)
	{
		int i = 0;
		int num = R;
		int num2 = 3 - 2 * R;
		for (; i < num; i++)
		{
			DLcdPlotLines(X0, Y0, i, num);
			if (num2 < 0)
			{
				num2 = num2 + 4 * i + 6;
				continue;
			}
			num2 = num2 + 4 * (i - num) + 10;
			num--;
		}
		DLcdPlotLines(X0, Y0, i, num);
	}

	internal void DLcdDrawLine(int X0, int Y0, int X1, int Y1)
	{
		int num;
		int num2;
		if (X0 < X1)
		{
			num = X1 - X0;
			num2 = 1;
		}
		else
		{
			num = X0 - X1;
			num2 = -1;
		}
		int num3;
		int num4;
		if (Y0 < Y1)
		{
			num3 = Y1 - Y0;
			num4 = 1;
		}
		else
		{
			num3 = Y0 - Y1;
			num4 = -1;
		}
		int num5 = num - num3;
		DLcdDrawPixel(X0, Y0);
		while (X0 != X1 || Y0 != Y1)
		{
			int num6 = num5 << 1;
			if (num6 > -num3)
			{
				num5 -= num3;
				X0 += num2;
			}
			if (num6 < num)
			{
				num5 += num;
				Y0 += num4;
			}
			DLcdDrawPixel(X0, Y0);
		}
	}

	internal void DLcdRect(int X0, int Y0, int X1, int Y1)
	{
		X1--;
		Y1--;
		DLcdDrawLine(X0, Y0, X0 + X1, Y0);
		DLcdDrawLine(X0 + X1, Y0, X0 + X1, Y0 + Y1);
		DLcdDrawLine(X0 + X1, Y0 + Y1, X0, Y0 + Y1);
		DLcdDrawLine(X0, Y0 + Y1, X0, Y0);
	}

	internal void DLcdFillRect(int X0, int Y0, int X1, int Y1)
	{
		int num = X0;
		int num2 = X0 + X1;
		int num3 = Y0 + Y1;
		while (Y0 < num3)
		{
			for (X0 = num; X0 < num2; X0++)
			{
				DLcdDrawPixel(X0, Y0);
			}
			Y0++;
		}
	}

	private bool DLcdCheckPixel(int X0, int Y0)
	{
		bool result = false;
		if (X0 >= 0 && X0 < _screenWidth && Y0 >= 0 && Y0 < _screenHeight)
		{
			result = _imageBits[X0 + Y0 * _screenWidth];
		}
		return result;
	}

	internal void DLcdDrawBitmap(int X0, int Y0, byte[] bitmap)
	{
		if (bitmap == null)
		{
			return;
		}
		int num = bitmap[0];
		int num2 = bitmap[1];
		int num3 = X0 + num;
		int num4 = ((!_isEV3) ? (Y0 + (64 - num2)) : Y0);
		if (num < 0 || num2 < 0)
		{
			return;
		}
		num = num + 7 >> 3 << 3;
		for (int i = 0; i < num2; i++)
		{
			int num5 = i * num / 8;
			int num6 = X0;
			for (int j = 0; j < num / 8; j++)
			{
				byte b = bitmap[num5 + j + 2];
				for (int k = 0; k < 8; k++)
				{
					if (num6 >= num3)
					{
						break;
					}
					if ((b & 1) != 0)
					{
						DLcdDrawPixel(num6, num4);
					}
					b >>= 1;
					num6++;
				}
			}
			num4++;
		}
	}

	private void DLcdDrawChar(bool Color, int X0, int Y0, DisplayFont Font, int Char)
	{
		int fontWidth = _fontInfo[Font].FontWidth;
		int fontHeight = _fontInfo[Font].FontHeight;
		if (Char < _fontInfo[Font].FontFirst || Char > _fontInfo[Font].FontLast)
		{
			return;
		}
		Char -= _fontInfo[Font].FontFirst;
		int num = Char % _fontInfo[Font].FontHorz * ((fontWidth + 7) / 8);
		num += Char / _fontInfo[Font].FontHorz * ((fontWidth + 7) / 8) * fontHeight * _fontInfo[Font].FontHorz;
		int num2 = X0 + fontWidth;
		if (Color)
		{
			for (int i = 0; i < fontHeight; i++)
			{
				int num3 = X0;
				for (int j = 0; j < (fontWidth + 7) / 8; j++)
				{
					byte b = _fontInfo[Font].FontBits[num + j];
					for (int k = 0; k < 8; k++)
					{
						if (num3 >= num2)
						{
							break;
						}
						if ((b & 1) == 0)
						{
							DLcdDrawPixel(num3, Y0);
						}
						b >>= 1;
						num3++;
					}
				}
				Y0++;
				num += (fontWidth + 7) / 8 * _fontInfo[Font].FontHorz;
			}
			return;
		}
		for (int i = 0; i < fontHeight; i++)
		{
			int num3 = X0;
			for (int j = 0; j < (fontWidth + 7) / 8; j++)
			{
				byte b = _fontInfo[Font].FontBits[num + j];
				for (int k = 0; k < 8; k++)
				{
					if (num3 >= num2)
					{
						break;
					}
					if ((b & 1) != 0)
					{
						DLcdDrawPixel(num3, Y0);
					}
					b >>= 1;
					num3++;
				}
			}
			Y0++;
			num += (fontWidth + 7) / 8 * _fontInfo[Font].FontHorz;
		}
	}

	internal void DLcdDrawText(bool Color, int X0, int Y0, DisplayFont Font, string text)
	{
		char[] array = text.ToCharArray();
		foreach (char c in array)
		{
			if (X0 < _screenWidth - _fontInfo[Font].FontWidth)
			{
				DLcdDrawChar(Color, X0, Y0, Font, c);
				X0 += _fontInfo[Font].FontWidth;
			}
		}
	}
}
