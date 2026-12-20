using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.Core;

public class BitmapRender
{
	private WriteableBitmap _bmp;

	private int _width;

	private int _height;

	public WriteableBitmap Bitmap => _bmp;

	private BitmapRender(int width, int height)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		_width = width;
		_height = height;
		_bmp = new WriteableBitmap(width, height);
	}

	private static Tuple<int, int> BestGuessBounds(FrameworkElement element)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Size renderSize = ((UIElement)element).RenderSize;
		return new Tuple<int, int>((int)renderSize.Width, (int)renderSize.Height);
	}

	private void PrepareElementAndRender(FrameworkElement toRender, Panel layoutRoot)
	{
		if (layoutRoot != null)
		{
			bool flag = false;
			try
			{
				((PresentationFrameworkCollection<UIElement>)(object)layoutRoot.Children).Add((UIElement)(object)toRender);
				flag = true;
				((UIElement)layoutRoot).UpdateLayout();
				_bmp.Render((UIElement)(object)toRender, (Transform)null);
				_bmp.Invalidate();
				return;
			}
			finally
			{
				if (flag)
				{
					((PresentationFrameworkCollection<UIElement>)(object)layoutRoot.Children).Remove((UIElement)(object)toRender);
				}
			}
		}
		_bmp.Render((UIElement)(object)toRender, (Transform)null);
		_bmp.Invalidate();
	}

	public static Image CreateImageReplacement(FrameworkElement toRender, Panel layoutRoot)
	{
		BitmapRender bitmapRender = CreateBitmapRenderFromElement(toRender, layoutRoot);
		return bitmapRender.CreateImage();
	}

	public static BitmapRender CreateBitmapRenderFromElement(FrameworkElement toRender, Panel layoutRoot)
	{
		Tuple<int, int> tuple = BestGuessBounds(toRender);
		BitmapRender bitmapRender = new BitmapRender(tuple.Item1, tuple.Item2);
		bitmapRender.PrepareElementAndRender(toRender, layoutRoot);
		return bitmapRender;
	}

	public Image CreateImage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Image val = new Image();
		val.Source = (ImageSource)(object)Bitmap;
		((FrameworkElement)val).Width = _width;
		((FrameworkElement)val).Height = _height;
		val.Stretch = (Stretch)0;
		return val;
	}
}
