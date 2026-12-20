using System.Collections.Generic;
using System.Windows.Controls;

namespace System.Windows.Documents;

public class AdornerLayer : Panel
{
	private Dictionary<Adorner, Adorner> _adorners;

	internal AdornerDecorator Decorator { get; set; }

	internal bool IsLoaded => Decorator.IsLoaded;

	public static AdornerLayer GetAdornerLayer(UIElement visual)
	{
		return AdornerHelper.GetAdornerDecorator(visual)?.AdornerLayer;
	}

	internal AdornerLayer(AdornerDecorator decorator)
	{
		Decorator = decorator;
		_adorners = new Dictionary<Adorner, Adorner>();
		((UIElement)this).Clip = null;
	}

	public void Add(Adorner adorner)
	{
		if (!_adorners.ContainsKey(adorner))
		{
			adorner.AddChildren();
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)adorner);
			_adorners.Add(adorner, adorner);
			((UIElement)this).InvalidateArrange();
		}
	}

	public Adorner[] GetAdorners(UIElement test)
	{
		List<Adorner> list = new List<Adorner>();
		foreach (KeyValuePair<Adorner, Adorner> adorner in _adorners)
		{
			if (adorner.Key.AdornedElement == test)
			{
				list.Add(adorner.Key);
			}
		}
		return list.ToArray();
	}

	public void Remove(Adorner adorner)
	{
		if (_adorners.ContainsKey(adorner))
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)adorner);
			_adorners.Remove(adorner);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)adorner).Children).Clear();
		}
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<Adorner, Adorner> adorner in _adorners)
		{
			((UIElement)adorner.Value).Measure(availableSize);
		}
		return default;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<Adorner, Adorner> adorner in _adorners)
		{
			_ = adorner.Value.AdornedElement;
			((UIElement)adorner.Value).Arrange(new Rect(new Point(0.0, 0.0), finalSize));
		}
		return finalSize;
	}

	public void Update(UIElement element)
	{
		Adorner[] adorners = GetAdorners(element);
		if (adorners != null && adorners.Length > 0)
		{
			Adorner[] array = adorners;
			foreach (Adorner adorner in array)
			{
				((UIElement)adorner).InvalidateArrange();
			}
		}
	}
}
