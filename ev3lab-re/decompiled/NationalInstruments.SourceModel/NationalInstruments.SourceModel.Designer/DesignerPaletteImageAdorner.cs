using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

public class DesignerPaletteImageAdorner : Adorner
{
	private const double MaxWidthHeight = 32.0;

	private Image _image;

	private Point _offset;

	private VisualCollection _visualChildren;

	private Size _availableSize = new Size(32.0, 32.0);

	private bool _firstMeasure = true;

	public Point Position
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _offset;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_offset = value;
			UpdatePosition();
		}
	}

	protected override int VisualChildrenCount => _visualChildren.Count;

	public DesignerPaletteImageAdorner(UIElement adornedElement)
		: base(adornedElement)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_image = new Image();
		_visualChildren.Add((UIElement)(object)_image);
	}

	private void UpdatePosition()
	{
		if (((FrameworkElement)this).Parent is AdornerLayer adornerLayer)
		{
			adornerLayer.Update(AdornedElement);
		}
	}

	public void SetImagePath(string imagePath)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Uri result = null;
		if (Uri.TryCreate(imagePath, UriKind.RelativeOrAbsolute, out result))
		{
			BitmapImage source = new BitmapImage(result);
			_image.Source = (ImageSource)(object)source;
			_image.Stretch = (Stretch)0;
			_firstMeasure = true;
		}
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (_firstMeasure)
		{
			_firstMeasure = false;
			((UIElement)_image).Measure(availableSize);
			Size desiredSize = ((UIElement)_image).DesiredSize;
			if (!(desiredSize.Width > 32.0))
			{
				Size desiredSize2 = ((UIElement)_image).DesiredSize;
				if (!(desiredSize2.Height > 32.0))
				{
					_availableSize = ((UIElement)_image).DesiredSize;
					goto IL_0096;
				}
			}
			_image.Stretch = (Stretch)2;
			_availableSize = new Size(32.0, 32.0);
		}
		goto IL_0096;
		IL_0096:
		((UIElement)_image).Measure(_availableSize);
		return ((UIElement)_image).DesiredSize;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_image).Arrange(new Rect(_offset, _availableSize));
		return finalSize;
	}
}
