using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public abstract class PixelGridBase<T> : IReadOnlyPixelGrid<T>, IDisposable
{
	protected const int PixelMargin = 1;

	protected const int PixelSize = 3;

	protected const int PixelGroupSize = 16;

	protected readonly T[,] grid;

	protected bool hasUnreportedChanges;

	protected int suspendCount;

	public int Width { get; protected set; }

	public int Height { get; protected set; }

	public T this[int x, int y]
	{
		get
		{
			return grid[x, y];
		}
		set
		{
			if (x >= 0 && x < Width && y >= 0 && y < Height)
			{
				grid[x, y] = value;
				hasUnreportedChanges = true;
				if (suspendCount == 0)
				{
					OnChanged();
				}
			}
		}
	}

	public T this[PointInt point]
	{
		get
		{
			return this[point.X, point.Y];
		}
		set
		{
			this[point.X, point.Y] = value;
		}
	}

	public event Action<PixelGridBase<T>> Changed;

	public IDisposable Suspend()
	{
		Interlocked.Increment(ref suspendCount);
		return this;
	}

	void IDisposable.Dispose()
	{
		if (Interlocked.Decrement(ref suspendCount) == 0 && hasUnreportedChanges)
		{
			OnChanged();
		}
	}

	protected void OnChanged()
	{
		hasUnreportedChanges = false;
		if (Changed != null)
		{
			Changed(this);
		}
	}

	public PixelGridBase(int w, int h)
	{
		grid = new T[w, h];
		Width = w;
		Height = h;
	}

	public void SetAll(T color)
	{
		using (Suspend())
		{
			for (int i = 0; i < Width; i++)
			{
				for (int j = 0; j < Height; j++)
				{
					this[i, j] = color;
				}
			}
		}
	}

	public void SetSubImage(PixelGridBase<T> pic, int offsetX, int offsetY)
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
					this[i, j] = pic[i - offsetX, j - offsetY];
				}
			}
		}
	}

	public void DrawRect(int x, int y, int width, int height, T color, PenSize penSize)
	{
		using (Suspend())
		{
			if (width < 0)
			{
				x += width;
				width *= -1;
			}
			if (height < 0)
			{
				y += height;
				height *= -1;
			}
			int num = x + width;
			int num2 = y + height;
			int num3 = Math.Min(num, Width - 1);
			int num4 = Math.Min(num2, Height - 1);
			int num5 = Math.Max(x, 0);
			int num6 = Math.Max(y, 0);
			if (y >= 0)
			{
				for (int i = num5; i <= num3; i++)
				{
					fillKernelCenteredOnPoint(i, y, penSize, color);
				}
			}
			if (num2 < Height)
			{
				for (int j = num5; j <= num3; j++)
				{
					fillKernelCenteredOnPoint(j, num2, penSize, color);
				}
			}
			if (x >= 0)
			{
				for (int k = num6 + 1; k < num4; k++)
				{
					fillKernelCenteredOnPoint(x, k, penSize, color);
				}
			}
			if (num < Width)
			{
				for (int l = num6 + 1; l < num4; l++)
				{
					fillKernelCenteredOnPoint(num, l, penSize, color);
				}
			}
		}
	}

	public void FillRect(int x, int y, int width, int height, T color)
	{
		using (Suspend())
		{
			if (width < 0)
			{
				x += width;
				width *= -1;
			}
			if (height < 0)
			{
				y += height;
				height *= -1;
			}
			int num = Math.Min(x + width, Width - 1);
			int num2 = Math.Min(y + height, Height - 1);
			x = Math.Max(x, 0);
			y = Math.Max(y, 0);
			for (int i = x; i <= num; i++)
			{
				for (int j = y; j <= num2; j++)
				{
					this[i, j] = color;
				}
			}
		}
	}

	public void DrawEllipse(int left, int top, int width, int height, T color, PenSize penSize)
	{
		using (Suspend())
		{
			if (width == 0 || height == 0)
			{
				DrawLine(left, top, left + width, top + height, color, penSize);
				return;
			}
			if (width < 0)
			{
				left += width;
				width *= -1;
			}
			if (height < 0)
			{
				top += height;
				height *= -1;
			}
			int num = left + width;
			int num2 = top + height;
			Math.Min(num, Width - 1);
			Math.Min(num2, Height - 1);
			Math.Max(left, 0);
			Math.Max(top, 0);
			double num3 = (double)height / 2.0;
			double num4 = (double)width / 2.0;
			double num5 = (double)left + num4 + 0.5;
			double num6 = (double)top + num3 + 0.5;
			int num7 = (int)(num4 * num4 / Math.Sqrt(num3 * num3 + num4 * num4) + num5);
			int num8 = left + num - num7;
			for (int i = num8; i <= num7; i++)
			{
				double num9 = ((double)i + 0.5 - num5) / num4;
				if (num9 > 1.0)
				{
					num9 = 1.0;
				}
				int num10 = (int)(num3 * Math.Sqrt(1.0 - num9 * num9) + num6);
				fillKernelCenteredOnPoint(i, num10, penSize, color);
				fillKernelCenteredOnPoint(i, num2 - num10 + top, penSize, color);
			}
			int num11 = (int)(num3 * num3 / Math.Sqrt(num3 * num3 + num4 * num4) + num6);
			int num12 = top + num2 - num11;
			for (int j = num12; j <= num11; j++)
			{
				double num13 = ((double)j + 0.5 - num6) / num3;
				if (num13 > 1.0)
				{
					num13 = 1.0;
				}
				int num14 = (int)(num4 * Math.Sqrt(1.0 - num13 * num13) + num5);
				fillKernelCenteredOnPoint(num14, j, penSize, color);
				fillKernelCenteredOnPoint(left - num14 + num, j, penSize, color);
			}
		}
	}

	public void FillEllipse(int left, int top, int width, int height, T color, PenSize penSize)
	{
		using (Suspend())
		{
			if (width == 0 || height == 0)
			{
				DrawLine(left, top, left + width, top + height, color, penSize);
				return;
			}
			if (width < 0)
			{
				left += width;
				width *= -1;
			}
			if (height < 0)
			{
				top += height;
				height *= -1;
			}
			int num = left + width;
			int num2 = top + height;
			Math.Min(num, Width - 1);
			Math.Min(num2, Height - 1);
			Math.Max(left, 0);
			Math.Max(top, 0);
			double num3 = (double)height / 2.0;
			double num4 = (double)width / 2.0;
			double num5 = (double)left + num4 + 0.5;
			double num6 = (double)top + num3 + 0.5;
			for (int i = left; i <= num; i++)
			{
				double num7 = ((double)i + 0.5 - num5) / num4;
				if (num7 > 1.0)
				{
					num7 = 1.0;
				}
				int num8 = (int)(num3 * Math.Sqrt(1.0 - num7 * num7) + num6);
				int num9 = num2 - num8 + top;
				for (int j = num9; j <= num8; j++)
				{
					this[i, j] = color;
				}
			}
			int num10 = (int)(num3 * num3 / Math.Sqrt(num3 * num3 + num4 * num4) + num6);
			int num11 = top + num2 - num10;
			for (int k = num11; k <= num10; k++)
			{
				double num12 = ((double)k + 0.5 - num6) / num3;
				if (num12 > 1.0)
				{
					num12 = 1.0;
				}
				int num13 = (int)(num4 * Math.Sqrt(1.0 - num12 * num12) + num5);
				int num14 = left - num13 + num;
				for (int l = num14; l <= num13; l++)
				{
					this[l, k] = color;
				}
			}
		}
	}

	public void DrawString(string s, int x, int y, int size, int factor, double threshold, T color)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		using (Suspend())
		{
			TextBlock val = new TextBlock();
			((FrameworkElement)val).FlowDirection = (FlowDirection)0;
			TextBlock val2 = val;
			val2.FontSize = size;
			val2.FontFamily = new FontFamily("Verdana");
			val2.Text = s;
			WriteableBitmap val3 = new WriteableBitmap((int)((FrameworkElement)val2).ActualWidth, (int)((FrameworkElement)val2).ActualHeight);
			val3.Render((UIElement)(object)val2, (Transform)new RotateTransform());
			val3.Invalidate();
			for (int i = 0; i <= ((BitmapSource)val3).PixelWidth - factor; i += factor)
			{
				for (int j = 1; j <= ((BitmapSource)val3).PixelHeight - factor; j += factor)
				{
					double num = 0.0;
					for (int k = 0; k < factor; k++)
					{
						for (int l = 0; l < factor; l++)
						{
							double num2 = (double)((val3.Pixels[(j + l) * ((BitmapSource)val3).PixelWidth + i + k] >> 24) & 0x7F) / 128.0;
							num += num2;
						}
					}
					double num3 = num / (double)factor / (double)factor;
					if (num3 > threshold && i / factor + x < Width && j / factor + y < Height)
					{
						this[i / factor + x, j / factor + y] = color;
					}
				}
			}
		}
	}

	public void DrawPoint(int x, int y, T color, PenSize penSize)
	{
		using (Suspend())
		{
			fillKernelCenteredOnPoint(x, y, penSize, color);
		}
	}

	public void DrawLine(int x0, int y0, int x1, int y1, T color, PenSize penSize)
	{
		using (Suspend())
		{
			int num = x1 - x0;
			int num2 = y1 - y0;
			if (num == 0 && num2 == 0)
			{
				DrawPoint(x0, y0, color, penSize);
			}
			else if (Math.Abs(num) > Math.Abs(num2))
			{
				if (num < 0)
				{
					int num3 = x1;
					x1 = x0;
					x0 = num3;
					num3 = y1;
					y1 = y0;
					y0 = num3;
				}
				double num4 = (double)num2 / (double)num;
				double num5 = (double)y0 + 0.5;
				for (int i = x0; i <= x1; i++)
				{
					fillKernelCenteredOnPoint(i, (int)num5, penSize, color);
					num5 += num4;
				}
			}
			else
			{
				if (num2 < 0)
				{
					int num6 = x1;
					x1 = x0;
					x0 = num6;
					num6 = y1;
					y1 = y0;
					y0 = num6;
				}
				double num7 = (double)num / (double)num2;
				double num8 = (double)x0 + 0.5;
				for (int j = y0; j <= y1; j++)
				{
					fillKernelCenteredOnPoint((int)num8, j, penSize, color);
					num8 += num7;
				}
			}
		}
	}

	protected void fillKernelCenteredOnPoint(int x, int y, PenSize size, T color)
	{
		if (size == PenSize.Small)
		{
			this[x, y] = color;
			return;
		}
		int num = (int)size / 2;
		int num2 = x - num;
		int num3 = y - num;
		for (int i = num2; i < (int)(num2 + size); i++)
		{
			for (int j = num3; j < (int)(num3 + size); j++)
			{
				if ((i - x) * (i - x) + (j - y) * (j - y) < num * num)
				{
					this[i, j] = color;
				}
			}
		}
	}

	public void BrushfireFill(int x, int y, T color)
	{
		T val = this[x, y];
		if (color.Equals(val))
		{
			return;
		}
		using (Suspend())
		{
			Queue<Tuple<int, int>> queue = new Queue<Tuple<int, int>>();
			ConditionalEnqueue(queue, x, y, color, val);
			while (queue.Count > 0)
			{
				Tuple<int, int> tuple = queue.Dequeue();
				int item = tuple.Item1;
				int item2 = tuple.Item2;
				if (item > 0)
				{
					ConditionalEnqueue(queue, item - 1, item2, color, val);
				}
				if (item < Width - 1)
				{
					ConditionalEnqueue(queue, item + 1, item2, color, val);
				}
				if (item2 > 0)
				{
					ConditionalEnqueue(queue, item, item2 - 1, color, val);
				}
				if (item2 < Height - 1)
				{
					ConditionalEnqueue(queue, item, item2 + 1, color, val);
				}
			}
		}
	}

	protected void ConditionalEnqueue(Queue<Tuple<int, int>> q, int x, int y, T newColor, T oldColor)
	{
		if (this[x, y].Equals(oldColor))
		{
			this[x, y] = newColor;
			q.Enqueue(new Tuple<int, int>(x, y));
		}
	}

	public abstract ImageSource ToDesignImage(ImageSource source, Color onColor, Color offColor, Color borderColor, out int bitmapWidth, out int bitmapHeight);

	public abstract ImageSource ToDesignImage(ImageSource source, Color offColor, Color borderColor, int w, int h, int startx, int starty, out int bitmapWidth, out int bitmapHeight);

	public abstract ImageSource ToPreviewImage(ImageSource source, Color onColor, Color offColor);

	public static int ArgbToPArgbInt32(Color color)
	{
		int a = color.A;
		int num = a * color.R / 255;
		int num2 = a * color.G / 255;
		int num3 = a * color.B / 255;
		return (a << 24) | (num << 16) | (num2 << 8) | num3;
	}

	public static Color PArgbInt32ToArgb(int color)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return Color.FromArgb((byte)((color >> 24) & 0xFF), (byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF));
	}
}
