using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

internal class x5a5dcc307520b657
{
	private RibbonPopup xd70b090e3181abff;

	private Splitter xfd19ec6de263b535;

	private Gallery x6c097f5d71523427;

	private Size x181ccade01284151;

	private Size x5611c1ae169c96bb;

	private Point x2016d7c00aaa0985;

	public Splitter xada728eaff923b85
	{
		get
		{
			return xfd19ec6de263b535;
		}
		set
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected Obj, but got Unknown
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected Obj, but got Unknown
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Expected Obj, but got Unknown
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected Obj, but got Unknown
			if (value != xfd19ec6de263b535)
			{
				if (xfd19ec6de263b535 != null)
				{
					xfd19ec6de263b535.xe7b96db1194cce56 -= xa26e7c3871940978;
					xfd19ec6de263b535.DragStarted -= x4aaca2014021a6cf;
					xfd19ec6de263b535.DragDelta -= x75772296601d4520;
					xfd19ec6de263b535.DragCompleted -= x6b094947df39b386;
				}
				xfd19ec6de263b535 = value;
				if (xfd19ec6de263b535 != null)
				{
					xfd19ec6de263b535.xe7b96db1194cce56 += xa26e7c3871940978;
					xfd19ec6de263b535.DragStarted += x4aaca2014021a6cf;
					xfd19ec6de263b535.DragDelta += x75772296601d4520;
					xfd19ec6de263b535.DragCompleted += x6b094947df39b386;
				}
			}
		}
	}

	public x5a5dcc307520b657(RibbonPopup popup)
	{
		xd70b090e3181abff = popup;
	}

	private void x6b094947df39b386(object xe0292b9ed559da7d, DragCompletedEventArgs xfbf34718e704c6bc)
	{
		x6c097f5d71523427 = null;
	}

	private void x75772296601d4520(object xe0292b9ed559da7d, DragDeltaEventArgs xfbf34718e704c6bc)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (x6c097f5d71523427 != null)
		{
			ref Point reference = ref x2016d7c00aaa0985;
			reference.X += xfbf34718e704c6bc.HorizontalChange;
			ref Point reference2 = ref x2016d7c00aaa0985;
			reference2.Y += xfbf34718e704c6bc.VerticalChange;
			Point val = x2016d7c00aaa0985;
			if (x181ccade01284151.Height + val.Y > x5611c1ae169c96bb.Height)
			{
				val.Y = x5611c1ae169c96bb.Height - x181ccade01284151.Height;
			}
			if (x181ccade01284151.Height + val.Y < x6c097f5d71523427.MinimumViewportHeight)
			{
				val.Y = x6c097f5d71523427.MinimumViewportHeight - x181ccade01284151.Height;
			}
			if (x181ccade01284151.Width + val.X > x5611c1ae169c96bb.Width)
			{
				val.X = x5611c1ae169c96bb.Width - x181ccade01284151.Width;
			}
			if (x181ccade01284151.Width + val.X < x6c097f5d71523427.MinimumViewportWidth)
			{
				val.X = x6c097f5d71523427.MinimumViewportWidth - x181ccade01284151.Width;
			}
			xd23b8482d6752be1(x181ccade01284151.Height + val.Y);
			if (xd70b090e3181abff.ResizeMode == GalleryResizeMode.HorizontalAndVertical)
			{
				xc3b029c24eb1ab25(x181ccade01284151.Width + val.X);
			}
			((UIElement)xd70b090e3181abff).UpdateLayout();
		}
	}

	private void xc3b029c24eb1ab25(double x9c79b5ad7b769b12)
	{
		if (x6c097f5d71523427 is RibbonGallery ribbonGallery)
		{
			ribbonGallery.PopupViewportWidth = x9c79b5ad7b769b12;
		}
		else
		{
			x6c097f5d71523427.ViewportWidth = x9c79b5ad7b769b12;
		}
	}

	private void xd23b8482d6752be1(double x9c79b5ad7b769b12)
	{
		if (x6c097f5d71523427 is RibbonGallery ribbonGallery)
		{
			ribbonGallery.PopupViewportHeight = x9c79b5ad7b769b12;
		}
		else
		{
			x6c097f5d71523427.ViewportHeight = x9c79b5ad7b769b12;
		}
	}

	private double xa5ce1b6b36f017f5()
	{
		if (x6c097f5d71523427 is RibbonGallery ribbonGallery)
		{
			return ribbonGallery.PopupViewportWidth;
		}
		return x6c097f5d71523427.ViewportWidth;
	}

	private double xcf7a84237608819a()
	{
		if (x6c097f5d71523427 is RibbonGallery ribbonGallery)
		{
			return ribbonGallery.PopupViewportHeight;
		}
		return x6c097f5d71523427.ViewportHeight;
	}

	private void x4aaca2014021a6cf(object xe0292b9ed559da7d, DragStartedEventArgs xfbf34718e704c6bc)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		if (xd70b090e3181abff.ResizeMode != GalleryResizeMode.None)
		{
			x6c097f5d71523427 = x98eca9d5e72bc7ef();
		}
		else
		{
			x6c097f5d71523427 = null;
		}
		if (x6c097f5d71523427 != null)
		{
			Gallery gallery = x6c097f5d71523427;
			double maximumViewportWidth = x6c097f5d71523427.MaximumViewportWidth;
			Size renderSize = Application.Current.RootVisual.RenderSize;
			gallery.MaximumViewportWidth = Math.Min(maximumViewportWidth, renderSize.Width * 0.67);
			Gallery gallery2 = x6c097f5d71523427;
			double maximumViewportWidth2 = x6c097f5d71523427.MaximumViewportWidth;
			Size renderSize2 = Application.Current.RootVisual.RenderSize;
			gallery2.MaximumViewportHeight = Math.Min(maximumViewportWidth2, renderSize2.Height * 0.67);
			x5611c1ae169c96bb = new Size(x6c097f5d71523427.MaximumViewportWidth, x6c097f5d71523427.MaximumViewportHeight);
			x181ccade01284151 = new Size(xa5ce1b6b36f017f5(), xcf7a84237608819a());
			UIElement val = (UIElement)VisualTreeHelper.GetParent((DependencyObject)(object)xd70b090e3181abff);
			Size renderSize3 = val.RenderSize;
			double height = renderSize3.Height;
			GeneralTransform val2 = ((UIElement)xd70b090e3181abff).TransformToVisual(val);
			Size renderSize4 = ((UIElement)xd70b090e3181abff).RenderSize;
			Point val3 = val2.Transform(new Point(0.0, renderSize4.Height));
			double num = height - val3.Y;
			if (num >= 0.0)
			{
				x5611c1ae169c96bb.Height = Math.Min(x5611c1ae169c96bb.Height, x181ccade01284151.Height + num);
			}
			Size renderSize5 = val.RenderSize;
			double width = renderSize5.Width;
			GeneralTransform val4 = ((UIElement)xd70b090e3181abff).TransformToVisual(val);
			Size renderSize6 = ((UIElement)xd70b090e3181abff).RenderSize;
			Point val5 = val4.Transform(new Point(renderSize6.Width, 0.0));
			num = width - val5.X;
			if (num >= 0.0)
			{
				x5611c1ae169c96bb.Width = Math.Min(x5611c1ae169c96bb.Width, x181ccade01284151.Width + num);
			}
			x2016d7c00aaa0985 = new Point(0.0, 0.0);
		}
	}

	private Gallery x98eca9d5e72bc7ef()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		foreach (UIElement item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)xd70b090e3181abff).Items)
		{
			UIElement val = item;
			if (val is Gallery result)
			{
				return result;
			}
		}
		return xd70b090e3181abff.xbf67b2300c37ccd6 as Gallery;
	}

	private void xa26e7c3871940978(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		xfd19ec6de263b535.x1f9e4fc6efbdfe39 = Application.Current.RootVisual;
	}
}
