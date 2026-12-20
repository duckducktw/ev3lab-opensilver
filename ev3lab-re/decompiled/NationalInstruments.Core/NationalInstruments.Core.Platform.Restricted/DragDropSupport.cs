using System;
using System.Windows;
using System.Windows.Documents;

namespace NationalInstruments.Core.Platform.Restricted;

public static class DragDropSupport
{
	private static ContentAdorner _dragAdorner;

	public static bool InDragDrop { get; internal set; }

	public static FrameworkElement DragDropVisual { get; set; }

	public static void PlatformDoDragDrop(DependencyObject dragSource, object data, DragDropEffects allowedEffects, Action<DragDropEffects> dragComplete)
	{
		bool savedRootAllowsDrop = DragDrop.GetAllowDrop((DependencyObject)(object)UIHelpers.RootVisual);
		DragDrop.AllowDrop((DependencyObject)(object)UIHelpers.RootVisual, value: true);
		DragDrop.DoDragDrop(dragSource, data, allowedEffects, (DragDropEffects e) =>
		{
			DragDropComplete(e, savedRootAllowsDrop, dragComplete);
		});
		DragDrop.AddPreviewDragOverHandler((DependencyObject)(object)UIHelpers.RootVisual, HandlePreviewDragOver);
	}

	private static void DragDropComplete(DragDropEffects effects, bool savedRootAllowsDrop, Action<DragDropEffects> dragComplete)
	{
		if (UIHelpers.RootVisual != null)
		{
			DragDrop.AllowDrop((DependencyObject)(object)UIHelpers.RootVisual, savedRootAllowsDrop);
		}
		if (_dragAdorner != null)
		{
			AdornerLayer.GetAdornerLayer((UIElement)(object)_dragAdorner).Remove(_dragAdorner);
			_dragAdorner = null;
		}
		DragDropVisual = null;
		dragComplete?.Invoke(effects);
		InDragDrop = false;
	}

	private static void HandlePreviewDragOver(object sender, DragEventArgs e)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement dragDropVisual = DragDropVisual;
		UIElement rootVisual = UIHelpers.RootVisual;
		FrameworkElement val = (FrameworkElement)(object)((rootVisual is FrameworkElement) ? rootVisual : null);
		object source = e.Source;
		FrameworkElement val2 = (FrameworkElement)((source is FrameworkElement) ? source : null);
		if (val == null || val2 == null)
		{
			return;
		}
		if (dragDropVisual != null)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)val2);
			if (adornerLayer != null)
			{
				if (_dragAdorner == null)
				{
					_dragAdorner = new ContentAdorner((UIElement)(object)val, dragDropVisual);
					((UIElement)_dragAdorner).IsHitTestVisible = false;
					adornerLayer.Add(_dragAdorner);
				}
				else if (_dragAdorner.Child != dragDropVisual)
				{
					_dragAdorner.Child = dragDropVisual;
				}
				_dragAdorner.Position = e.GetPosition(_dragAdorner.AdornedElement);
			}
		}
		else if (_dragAdorner != null)
		{
			AdornerLayer.GetAdornerLayer((UIElement)(object)_dragAdorner).Remove(_dragAdorner);
			_dragAdorner = null;
		}
	}
}
