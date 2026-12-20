using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Core.Platform.Restricted;

namespace System.Windows.Documents;

public class Adorner : Panel
{
	private UIElement _adornedElement;

	private bool _didLoaded;

	private Rect _boundingRect;

	public UIElement AdornedElement
	{
		get
		{
			return _adornedElement;
		}
		private set
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			if (_didLoaded && _adornedElement != null)
			{
				((FrameworkElement)_adornedElement).LayoutUpdated -= HandleLayoutUpdated;
				((FrameworkElement)_adornedElement).Unloaded -= HandleAdornedElementUnloaded;
			}
			_adornedElement = value;
			if (_didLoaded)
			{
				((FrameworkElement)_adornedElement).LayoutUpdated += HandleLayoutUpdated;
				((FrameworkElement)_adornedElement).Unloaded += HandleAdornedElementUnloaded;
			}
		}
	}

	protected virtual UIElement TrackingObject => _adornedElement;

	protected virtual int VisualChildrenCount => 0;

	public Adorner()
		: this(null)
	{
	}

	public Adorner(UIElement element)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		AdornedElement = element;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (!_didLoaded)
		{
			_didLoaded = true;
			if (_adornedElement != null)
			{
				((FrameworkElement)_adornedElement).LayoutUpdated += HandleLayoutUpdated;
				((FrameworkElement)_adornedElement).Unloaded += HandleAdornedElementUnloaded;
			}
		}
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (_didLoaded)
		{
			_didLoaded = false;
			if (_adornedElement != null)
			{
				((FrameworkElement)_adornedElement).LayoutUpdated -= HandleLayoutUpdated;
				((FrameworkElement)_adornedElement).Unloaded -= HandleAdornedElementUnloaded;
			}
		}
	}

	private void HandleAdornedElementUnloaded(object sender, RoutedEventArgs e)
	{
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
		if (adornerLayer != null && adornerLayer.IsLoaded)
		{
			adornerLayer.Remove(this);
		}
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)((UIElement)this).Visibility != 0)
			{
				return;
			}
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			if (adornerLayer != null)
			{
				Rect visualBoundingRectUnsafe = PlatformSupport.GetVisualBoundingRectUnsafe((FrameworkElement)TrackingObject, (FrameworkElement)(object)adornerLayer.Decorator);
				if (_boundingRect != visualBoundingRectUnsafe)
				{
					_boundingRect = visualBoundingRectUnsafe;
					Invalidate();
				}
			}
		}
		catch (ArgumentException)
		{
			HandleUnloaded(null, null);
		}
	}

	protected virtual void Invalidate()
	{
		((UIElement)this).InvalidateMeasure();
		((UIElement)this).InvalidateArrange();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			item.Measure(availableSize);
		}
		return base.MeasureOverride(availableSize);
	}

	internal void AddChildren()
	{
		int visualChildrenCount = VisualChildrenCount;
		for (int i = 0; i < visualChildrenCount; i++)
		{
			UIElement visualChild = GetVisualChild(i);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add(visualChild);
		}
	}

	public virtual GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	protected virtual UIElement GetVisualChild(int index)
	{
		return null;
	}
}
