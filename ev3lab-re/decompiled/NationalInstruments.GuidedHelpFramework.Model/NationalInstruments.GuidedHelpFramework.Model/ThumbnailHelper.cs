using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.GuidedHelpFramework.Model;

public static class ThumbnailHelper
{
	public static BitmapSource CreateThumbnail(FrameworkElement visual, int thumbnailWidth, int thumbnailHeight)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		if (thumbnailWidth <= 0 || thumbnailHeight <= 0 || visual.ActualWidth == 0.0 || visual.ActualHeight == 0.0)
		{
			return null;
		}
		double num = Math.Min((double)thumbnailWidth / visual.ActualWidth, (double)thumbnailHeight / visual.ActualHeight);
		ScaleTransform val = new ScaleTransform();
		val.CenterX = 0.0;
		val.CenterY = 0.0;
		val.ScaleX = num;
		val.ScaleY = num;
		WriteableBitmap val2 = new WriteableBitmap((int)(visual.ActualWidth * num), (int)(visual.ActualHeight * num));
		val2.Render((UIElement)(object)visual, (Transform)(object)val);
		val2.Invalidate();
		return (BitmapSource)(object)val2;
	}
}
