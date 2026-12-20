using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Divelements.SandRibbon.Primitives;

public class TitleAligner : Panel
{
	private x094a1501bb843061[] x7206b0b6cfb8aad1 = new x094a1501bb843061[0];

	private Ribbon x7dbf5865e0ab6623;

	private double xa4afd910afbc1df6;

	internal double xc8a7b7ce5c5279ee
	{
		get
		{
			return xa4afd910afbc1df6;
		}
		set
		{
			if (value != xa4afd910afbc1df6)
			{
				xa4afd910afbc1df6 = value;
				((UIElement)this).InvalidateArrange();
			}
		}
	}

	internal Ribbon xcf8c46153207efe3
	{
		get
		{
			return x7dbf5865e0ab6623;
		}
		set
		{
			if (value != x7dbf5865e0ab6623)
			{
				x7dbf5865e0ab6623 = value;
				((UIElement)this).InvalidateMeasure();
			}
		}
	}

	internal x094a1501bb843061[] x3d6273588d15c808
	{
		get
		{
			return x7206b0b6cfb8aad1;
		}
		set
		{
			if (!xa6e52fc7211d0734(x7206b0b6cfb8aad1, value))
			{
				x094a1501bb843061[] array = x7206b0b6cfb8aad1;
				foreach (x094a1501bb843061 x094a1501bb843062 in array)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)x094a1501bb843062.x61f6af75a30f0aec);
				}
				x7206b0b6cfb8aad1 = value;
				x094a1501bb843061[] array2 = x7206b0b6cfb8aad1;
				foreach (x094a1501bb843061 x094a1501bb843063 in array2)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)x094a1501bb843063.x61f6af75a30f0aec);
				}
			}
		}
	}

	static TitleAligner()
	{
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			ContentPresenter val = (ContentPresenter)(object)((item is ContentPresenter) ? item : null);
			if (val != null)
			{
				Size desiredSize = ((UIElement)val).DesiredSize;
				((UIElement)val).Arrange(new Rect(0.0, 0.0, desiredSize.Width, finalSize.Height));
			}
			if (item is WindowTitle x9ed294ca7c9b4d)
			{
				xa1e7245b7726c4a3(x9ed294ca7c9b4d, finalSize);
			}
			if (item is EditingContext editingContext)
			{
				x094a1501bb843061 x094a1501bb843062 = xd24a087ac2d0f464(editingContext);
				if (x094a1501bb843062 != null)
				{
					((UIElement)editingContext).Arrange(new Rect(x113fd581911745df(x094a1501bb843062.xff280531df9c976a), 0.0, x094a1501bb843062.x41291d9dc5534776 - x094a1501bb843062.xff280531df9c976a, finalSize.Height));
				}
			}
		}
		return finalSize;
	}

	private void xa1e7245b7726c4a3(WindowTitle x9ed294ca7c9b4d50, Size x559038a612e67522)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num7 = default;
		while (true)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				ContentPresenter val = (ContentPresenter)(object)((item is ContentPresenter) ? item : null);
				if (val != null)
				{
					Size desiredSize = ((UIElement)val).DesiredSize;
					num = desiredSize.Width;
					break;
				}
			}
			double num2 = 0.0;
			double num3 = 0.0;
			if (x3d6273588d15c808.Length != 0)
			{
				num2 = double.MaxValue;
				num3 = double.MinValue;
				x094a1501bb843061[] array = x3d6273588d15c808;
				int num4 = 0;
				while (num4 < array.Length)
				{
					x094a1501bb843061 x094a1501bb843062 = array[num4];
					double num5 = x113fd581911745df(x094a1501bb843062.xff280531df9c976a);
					if ((uint)num3 + (uint)num2 <= uint.MaxValue)
					{
						num2 = Math.Min(num2, num5);
						num3 = Math.Max(num3, num5 + (x094a1501bb843062.x41291d9dc5534776 - x094a1501bb843062.xff280531df9c976a));
						num4++;
						continue;
					}
					goto IL_00c6;
				}
			}
			if (x4b3733aafa96731e(x9ed294ca7c9b4d50, 0.0 - xc8a7b7ce5c5279ee, x559038a612e67522.Width, num2, num3, num, x559038a612e67522.Height) || x4b3733aafa96731e(x9ed294ca7c9b4d50, num, x559038a612e67522.Width, num2, num3, num, x559038a612e67522.Height))
			{
				break;
			}
			if (num2 == 0.0)
			{
				goto IL_0072;
			}
			goto IL_00b9;
			IL_00c6:
			double num6 = Math.Max(num2 - num, 0.0);
			num7 = x559038a612e67522.Width - num3;
			if (num7 > num6 && num7 > 0.0)
			{
				((UIElement)x9ed294ca7c9b4d50).Arrange(new Rect(num3, 0.0, num7, x559038a612e67522.Height));
			}
			else if (num6 > num7 && num6 > 0.0)
			{
				((UIElement)x9ed294ca7c9b4d50).Arrange(new Rect(num, 0.0, num6, x559038a612e67522.Height));
			}
			else
			{
				((UIElement)x9ed294ca7c9b4d50).Arrange(new Rect(0.0, 0.0, 0.0, 0.0));
			}
			break;
			IL_00b9:
			if (num3 == 0.0)
			{
				goto IL_0072;
			}
			goto IL_00c6;
			IL_0072:
			((UIElement)x9ed294ca7c9b4d50).Arrange(new Rect(num, 0.0, x559038a612e67522.Width - num, x559038a612e67522.Height));
			if ((uint)num7 - (uint)num7 > uint.MaxValue)
			{
				if (4u != 0)
				{
					continue;
				}
				goto IL_00b9;
			}
			break;
		}
	}

	private bool x4b3733aafa96731e(WindowTitle x9ed294ca7c9b4d50, double x0816239aeb5b0ebe, double x6e1f61e7850b397d, double x4d0070424b92ef41, double x3d6ad6ae12ca26e5, double x26ed6679073fab9c, double x4d5aabc7a55b12ba)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		double num = x0816239aeb5b0ebe + (x6e1f61e7850b397d - x0816239aeb5b0ebe) / 2.0;
		Size desiredSize = ((UIElement)x9ed294ca7c9b4d50).DesiredSize;
		double num2 = num - desiredSize.Width / 2.0;
		double num3 = x0816239aeb5b0ebe + (x6e1f61e7850b397d - x0816239aeb5b0ebe) / 2.0;
		Size desiredSize2 = ((UIElement)x9ed294ca7c9b4d50).DesiredSize;
		double num4 = num3 + desiredSize2.Width / 2.0;
		if (num2 < x26ed6679073fab9c)
		{
			return false;
		}
		if (x4d0070424b92ef41 != 0.0 && x3d6ad6ae12ca26e5 != 0.0 && ((num4 >= x4d0070424b92ef41 && num2 < x3d6ad6ae12ca26e5) || (num2 < x3d6ad6ae12ca26e5 && num4 > x4d0070424b92ef41)))
		{
			return false;
		}
		Size desiredSize3 = ((UIElement)x9ed294ca7c9b4d50).DesiredSize;
		((UIElement)x9ed294ca7c9b4d50).Arrange(new Rect(num2, 0.0, desiredSize3.Width, x4d5aabc7a55b12ba));
		return true;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		double val = double.MaxValue;
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item is EditingContext xa803e024d9e5680b)
			{
				x094a1501bb843061 x094a1501bb843062 = xd24a087ac2d0f464(xa803e024d9e5680b);
				if (x094a1501bb843062 != null)
				{
					val = Math.Min(val, x094a1501bb843062.xff280531df9c976a);
				}
			}
		}
		double num = 0.0;
		foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			ContentPresenter val2 = (ContentPresenter)(object)((item2 is ContentPresenter) ? item2 : null);
			if (val2 != null)
			{
				double num2 = Math.Max(Math.Min(val, availableSize.Width - 80.0), 0.0);
				((UIElement)val2).Measure(new Size(num2, availableSize.Height));
				Size desiredSize = ((UIElement)val2).DesiredSize;
				num = desiredSize.Width;
				break;
			}
		}
		Size result = new Size(num, 0.0);
		foreach (UIElement item3 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item3 is WindowTitle)
			{
				item3.Measure(new Size(availableSize.Width - num, availableSize.Height));
				double width = result.Width;
				Size desiredSize2 = item3.DesiredSize;
				result.Width = width + desiredSize2.Width;
				Size desiredSize3 = item3.DesiredSize;
				result.Height = desiredSize3.Height;
			}
			if (item3 is EditingContext editingContext)
			{
				x094a1501bb843061 x094a1501bb843063 = xd24a087ac2d0f464(editingContext);
				if (x094a1501bb843063 != null)
				{
					((UIElement)editingContext).Measure(new Size(x094a1501bb843063.x41291d9dc5534776 - x094a1501bb843063.xff280531df9c976a, availableSize.Height));
				}
			}
		}
		return result;
	}

	private double xc5a4350a19d9cf63(double xe955eedb8e354613)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (xcf8c46153207efe3 != null)
		{
			GeneralTransform val = ((UIElement)this).TransformToVisual((UIElement)(object)xcf8c46153207efe3);
			Point val2 = val.Transform(new Point(xe955eedb8e354613, 0.0));
			return val2.X;
		}
		return xe955eedb8e354613;
	}

	private double x113fd581911745df(double x3cdeabdf7c5afcfc)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (xcf8c46153207efe3 != null)
		{
			GeneralTransform val = xcf8c46153207efe3.x3d7c94f1351bc45d((UIElement)(object)this);
			if (val != null)
			{
				Point val2 = val.Transform(new Point(x3cdeabdf7c5afcfc, 0.0));
				return val2.X;
			}
		}
		return 0.0;
	}

	private x094a1501bb843061 xd24a087ac2d0f464(EditingContext xa803e024d9e5680b)
	{
		x094a1501bb843061[] array = x3d6273588d15c808;
		foreach (x094a1501bb843061 x094a1501bb843062 in array)
		{
			if (x094a1501bb843062.x61f6af75a30f0aec == xa803e024d9e5680b)
			{
				return x094a1501bb843062;
			}
		}
		return null;
	}

	private bool xa6e52fc7211d0734(x094a1501bb843061[] x01ec8535a377ff25, x094a1501bb843061[] xd33d41eb2f126cce)
	{
		if (x01ec8535a377ff25.Length != xd33d41eb2f126cce.Length)
		{
			return false;
		}
		for (int i = 0; i < x01ec8535a377ff25.Length; i++)
		{
			if (x01ec8535a377ff25[i].x61f6af75a30f0aec != xd33d41eb2f126cce[i].x61f6af75a30f0aec || x01ec8535a377ff25[i].xff280531df9c976a != xd33d41eb2f126cce[i].xff280531df9c976a || x01ec8535a377ff25[i].x41291d9dc5534776 != xd33d41eb2f126cce[i].x41291d9dc5534776)
			{
				return false;
			}
		}
		return true;
	}
}
