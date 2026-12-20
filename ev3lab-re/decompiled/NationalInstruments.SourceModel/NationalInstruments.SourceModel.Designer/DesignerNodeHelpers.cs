using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public static class DesignerNodeHelpers
{
	private class HitTestHelper
	{
		private HitTestResult _result;

		public HitTestResult Result => _result;

		public HitTestResultBehavior PanelFromPositionCallback(HitTestResult result)
		{
			_result = result;
			return HitTestResultBehavior.Stop;
		}

		public HitTestResultBehavior FrameworkElementFromPositionCallback(HitTestResult result)
		{
			_result = result;
			return HitTestResultBehavior.Stop;
		}
	}

	internal static readonly DependencyProperty AdornerCreationStoryboard = DependencyProperty.RegisterAttached("AdornerCreationStoryboard", typeof(Storyboard), typeof(DesignerNodeHelpers), (PropertyMetadata)null);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "a", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public static Rect CreateNormalizedRect(Point a, Point b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Rect result = default;
		result.X = Math.Min(a.X, b.X);
		result.Width = Math.Abs(b.X - a.X);
		result.Y = Math.Min(a.Y, b.Y);
		result.Height = Math.Abs(b.Y - a.Y);
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can't use the base type because Silverlight requires the child type")]
	public static GeneralTransform GetAdornerTransform(UIElement adornerChild, UIElement element)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		try
		{
			return element.TransformToVisual(adornerChild);
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentException)
		{
		}
		return (GeneralTransform)new ScaleTransform();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can't use the base type because Silverlight requires the child type")]
	public static GeneralTransform GetAdornerTransform(Adorner adorner, UIElement element)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		try
		{
			return GetAdornerTransformUnsafe(adorner, element);
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentException)
		{
		}
		return (GeneralTransform)new ScaleTransform();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can't use the base type because Silverlight requires the child type")]
	public static GeneralTransform GetAdornerTransformUnsafe(Adorner adorner, UIElement element)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)adorner);
		AdornerLayer adornerLayer2 = AdornerLayer.GetAdornerLayer(element);
		if (adornerLayer2 != adornerLayer)
		{
			return (GeneralTransform)new ScaleTransform();
		}
		Transform val = (Transform)element.TransformToVisual((UIElement)(object)adorner);
		Rect uIElementRect = GetUIElementRect(element, (FrameworkElement)(object)adorner);
		TranslateTransform val2 = new TranslateTransform();
		val2.X = uIElementRect.Left;
		val2.Y = uIElementRect.Top;
		TransformGroup val3 = new TransformGroup();
		((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add(val);
		return (GeneralTransform)(object)val3;
	}

	public static IViewElement GetViewElement(DependencyObject visual)
	{
		visual = (DependencyObject)(object)GetSelectableElement(visual);
		return GetNonInheritedInterface<IViewElement>(visual);
	}

	public static IViewElement GetNonInheritedViewElement(DependencyObject visual)
	{
		return GetNonInheritedInterface<IViewElement>(visual);
	}

	public static FrameworkElement GetRootElement(DependencyObject source)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner(source);
		if (designer != null)
		{
			Element modelForVisual = GetModelForVisual((DependencyObject)(object)designer.EditPanel);
			if (modelForVisual != null)
			{
				return designer.TryGetVisualForModel(modelForVisual);
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static bool GetFavorChildSelection(DependencyObject d)
	{
		IViewElement nonInheritedInterface = GetNonInheritedInterface<IViewElement>(d);
		if (nonInheritedInterface != null)
		{
			return nonInheritedInterface.FavorChildSelection;
		}
		if (d is IDesignerTool)
		{
			return true;
		}
		return false;
	}

	public static FrameworkElement GetSelectableElement(DependencyObject toTest)
	{
		for (DependencyObject val = toTest; val != null; val = VisualTreeWalker.GetParent(val))
		{
			FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			if (val2 != null)
			{
				if (GetNonInheritedInterface<ISelectableItem>((DependencyObject)(object)val2) != null)
				{
					return val2;
				}
				IViewElement nonInheritedViewElement = GetNonInheritedViewElement(val);
				if (nonInheritedViewElement != null)
				{
					if (nonInheritedViewElement.Selectable)
					{
						return val2;
					}
					if (nonInheritedViewElement.FavorChildSelection)
					{
						return null;
					}
				}
			}
		}
		return null;
	}

	public static T GetNonInheritedInterface<T>(DependencyObject visual) where T : class
	{
		if (visual == null)
		{
			return null;
		}
		if (visual is T result)
		{
			return result;
		}
		if (ElementViewModel.GetViewModel(visual) is T result2)
		{
			return result2;
		}
		return GetNonInheritedModelForVisual(visual) as T;
	}

	public static ITextEditable GetNonInheritedITextEditable(DependencyObject visual)
	{
		return GetNonInheritedInterface<ITextEditable>(visual);
	}

	public static ITextEditable GetITextEditable(DependencyObject visual)
	{
		DependencyObject val = null;
		DependencyObject val2 = visual;
		ITextEditable textEditable = null;
		while (val2 != null)
		{
			val = VisualTreeWalker.GetParent(val2);
			textEditable = GetNonInheritedITextEditable(val2);
			if (textEditable != null || GetFavorChildSelection(val2))
			{
				break;
			}
			val2 = val;
		}
		return textEditable;
	}

	public static FrameworkElement GetEditableTextElement(FrameworkElement toTest)
	{
		FrameworkElement val = null;
		FrameworkElement val2;
		for (val2 = toTest; val2 != null; val2 = val)
		{
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val2);
			val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
			ITextEditable nonInheritedITextEditable = GetNonInheritedITextEditable((DependencyObject)(object)val2);
			IViewElement nonInheritedInterface = GetNonInheritedInterface<IViewElement>((DependencyObject)(object)val2);
			if (nonInheritedITextEditable != null && nonInheritedITextEditable.CanEditText(toTest))
			{
				break;
			}
			if (nonInheritedInterface != null && nonInheritedInterface.FavorChildSelection)
			{
				val2 = null;
				break;
			}
		}
		return val2;
	}

	public static FrameworkElement GetResizableElement(FrameworkElement toTest, FrameworkElement selectedItem)
	{
		return GetResizableElement(toTest, selectedItem, ignoreSelectable: false);
	}

	public static FrameworkElement GetResizableElement(FrameworkElement toTest, FrameworkElement selectedItem, bool ignoreSelectable)
	{
		for (DependencyObject val = (DependencyObject)(object)toTest; val != null; val = VisualTreeWalker.GetParent(val))
		{
			IViewElement nonInheritedViewElement = GetNonInheritedViewElement(val);
			if (nonInheritedViewElement != null && nonInheritedViewElement.Resizable)
			{
				return (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			}
			if (!ignoreSelectable)
			{
				if (nonInheritedViewElement != null && nonInheritedViewElement.Selectable)
				{
					return null;
				}
				if ((object)val == selectedItem)
				{
					return null;
				}
			}
		}
		return null;
	}

	public static Element GetModelForVisual(DependencyObject visualElement)
	{
		if (visualElement == null)
		{
			return null;
		}
		for (DependencyObject val = visualElement; val != null; val = VisualTreeWalker.GetParent(val))
		{
			Element nonInheritedModelForVisual = GetNonInheritedModelForVisual(val);
			if (nonInheritedModelForVisual != null)
			{
				return nonInheritedModelForVisual;
			}
		}
		return null;
	}

	public static Element GetNonInheritedModelForVisual(DependencyObject visualElement)
	{
		if (visualElement == null)
		{
			return null;
		}
		if (visualElement.GetValue(DesignerNodeProperties.LocalModelElementProperty) is Element result)
		{
			return result;
		}
		if (visualElement.GetValue(DesignerNodeProperties.ModelElementProperty) is Element result2)
		{
			return result2;
		}
		return null;
	}

	public static FrameworkElement ModeledVisualFromElement(FrameworkElement visual)
	{
		FrameworkElement val = visual;
		if (GetNonInheritedModelForVisual((DependencyObject)(object)visual) is XamlElement xamlElement)
		{
			object obj = xamlElement.ProxiedObjectFromReference(visual);
			val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
			if (val != null)
			{
				return val;
			}
		}
		return visual;
	}

	public static DependencyObject GetEditingElementForVisual(DependencyObject visual)
	{
		DependencyObject val = visual;
		if (GetModelForVisual(visual) is XamlElement xamlElement)
		{
			object obj = xamlElement.EditingElementFromReference(visual);
			val = (DependencyObject)((obj is DependencyObject) ? obj : null);
			if (val != null)
			{
				return val;
			}
		}
		return visual;
	}

	public static IEnumerable<FrameworkElement> ModeledVisualsFromElements(IEnumerable<FrameworkElement> visuals)
	{
		return visuals.Select((FrameworkElement current) => ModeledVisualFromElement(current));
	}

	public static IEnumerable<Element> GetModelsForVisuals(this IEnumerable<FrameworkElement> visualElements)
	{
		if (visualElements == null)
		{
			return new List<Element>();
		}
		return visualElements.Select((FrameworkElement fe) => GetModelForVisual((DependencyObject)(object)fe));
	}

	public static Rect GetElementRect(UIElement element)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Rect result = default;
		Element modelForVisual = GetModelForVisual((DependencyObject)(object)element);
		if (modelForVisual is IViewElement viewElement)
		{
			result.X = viewElement.Left;
			result.Y = viewElement.Top;
			result.Width = viewElement.Width;
			result.Height = viewElement.Height;
		}
		else if (modelForVisual is Wire wire)
		{
			result = wire.Bounds;
		}
		else
		{
			result = GetUIElementRect(element);
			Point val = DesignerSurfaceProperties.TranslateToModelPosition(GetParentPanel((DependencyObject)(object)element), new Point(result.Left, result.Top));
			result.X = val.X;
			result.Y = val.Y;
		}
		return result;
	}

	public static Rect GetUIElementRect(UIElement element)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetUIElementRect(element, (FrameworkElement)(object)GetParentPanel((DependencyObject)(object)element));
	}

	public static Rect GetUIElementRect(UIElement element, FrameworkElement forWho)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return UIHelpers.GetVisualRect(element, forWho);
	}

	public static Panel GetParentPanel(DependencyObject child)
	{
		if (child == null)
		{
			return null;
		}
		while (true)
		{
			DependencyObject parent = VisualTreeWalker.GetParent(child);
			FrameworkElement val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
			if (val == null)
			{
				break;
			}
			Panel val2 = (Panel)(object)((val is Panel) ? val : null);
			if (val2 != null && GetFavorChildSelection((DependencyObject)(object)val2))
			{
				return val2;
			}
			child = (DependencyObject)(object)val;
		}
		return null;
	}

	private static HitTestFilterBehavior IgnoreHitTestInvisibleFilter(DependencyObject target)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null && !val.IsHitTestVisible)
		{
			return HitTestFilterBehavior.ContinueSkipSelf;
		}
		return HitTestFilterBehavior.Continue;
	}

	public static Panel DiagramPanelFromPosition(DependencyObject reference, UIPosition position)
	{
		Panel val = PanelFromPosition(reference, position, null);
		while (val != null && !(((FrameworkElement)val).DataContext is Diagram))
		{
			val = GetParentPanel((DependencyObject)(object)val);
		}
		return val;
	}

	public static Panel PanelFromPosition(DependencyObject reference, Point position, HitTestFilterCallback filter)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		PointHitTestParameters hitTestParameters = new PointHitTestParameters(position);
		HitTestHelper hitTestHelper = new HitTestHelper();
		HitTestFilterCallback hitTestFilterCallback = filter;
		if (hitTestFilterCallback == null)
		{
			hitTestFilterCallback = IgnoreHitTestInvisibleFilter;
		}
		DesignerUIHelpers.HitTest(reference, hitTestFilterCallback, hitTestHelper.PanelFromPositionCallback, hitTestParameters);
		if (hitTestHelper.Result == null)
		{
			Panel val = (Panel)(object)((reference is Panel) ? reference : null);
			if (val != null)
			{
				Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)val, (FrameworkElement)(object)val);
				if (visualRect.Contains(position))
				{
					return val;
				}
			}
			return null;
		}
		DependencyObject visualHit = hitTestHelper.Result.VisualHit;
		Panel val2 = (Panel)(object)((visualHit is Panel) ? visualHit : null);
		if (val2 != null && GetFavorChildSelection((DependencyObject)(object)val2))
		{
			return val2;
		}
		DependencyObject visualHit2 = hitTestHelper.Result.VisualHit;
		return GetParentPanel((visualHit2 is FrameworkElement) ? visualHit2 : null);
	}

	public static Panel PanelFromPosition(DependencyObject reference, UIPosition position, HitTestFilterCallback filter)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return PanelFromPosition(reference, position.GetPosition((UIElement)(FrameworkElement)reference), filter);
	}

	public static void SetElementPosition(FrameworkElement element, Point topLeft)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!DesignerNodeProperties.GetMoveable((DependencyObject)(object)element))
		{
			return;
		}
		IViewElement viewElement = GetViewElement((DependencyObject)(object)element);
		if (viewElement != null)
		{
			viewElement.Left = topLeft.X;
			viewElement.Top = topLeft.Y;
			return;
		}
		Panel parentPanel = GetParentPanel((DependencyObject)(object)element);
		if (element is ISelectableSubItems selectableSubItems)
		{
			Rect elementRect = GetElementRect((UIElement)(object)element);
			selectableSubItems.MoveDelta(topLeft.X - elementRect.Left, topLeft.Y - elementRect.Top, round: false);
		}
		else if (parentPanel is Canvas)
		{
			Canvas.SetLeft((UIElement)(object)element, topLeft.X);
			Canvas.SetTop((UIElement)(object)element, topLeft.Y);
		}
		else
		{
			element.Margin = new Thickness(topLeft.X, topLeft.Y, 0.0, 0.0);
		}
	}

	public static void SetElementSize(FrameworkElement element, Size newSize)
	{
		IViewElement viewElement = element as IViewElement;
		if (viewElement == null)
		{
			viewElement = GetModelForVisual((DependencyObject)(object)element) as IViewElement;
		}
		newSize.Width = Math.Max(element.MinWidth, newSize.Width);
		newSize.Height = Math.Max(element.MinHeight, newSize.Height);
		if (viewElement != null)
		{
			viewElement.Width = newSize.Width;
			viewElement.Height = newSize.Height;
		}
		else
		{
			element.Width = newSize.Width;
			element.Height = newSize.Height;
		}
		Panel parentPanel = GetParentPanel((DependencyObject)(object)element);
		if (!(parentPanel is OffsetCanvas))
		{
			((UIElement)parentPanel).InvalidateMeasure();
			((UIElement)parentPanel).InvalidateArrange();
		}
	}

	public static void SetElementRect(FrameworkElement element, Rect newRect)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IViewElement viewElement = element as IViewElement;
		if (viewElement == null)
		{
			viewElement = GetModelForVisual((DependencyObject)(object)element) as IViewElement;
		}
		if (viewElement != null)
		{
			viewElement.Bounds = newRect;
			return;
		}
		SetElementPosition(element, new Point(newRect.Left, newRect.Top));
		element.Width = newRect.Width;
		element.Height = newRect.Height;
	}

	private static DependencyObject GetDependencyObjectAtPosition(UIElement reference, UIPosition uiPosition, HitTestFilterCallback filter)
	{
		return GetDependencyObjectNearPosition(reference, uiPosition, filter, 0.0);
	}

	private static DependencyObject GetDependencyObjectNearPosition(UIElement reference, UIPosition uiPosition, HitTestFilterCallback filter, double threshold)
	{
		HitTestHelper hitTestHelper = new HitTestHelper();
		HitTestFilterCallback hitTestFilterCallback = filter;
		if (hitTestFilterCallback == null)
		{
			hitTestFilterCallback = IgnoreHitTestInvisibleFilter;
		}
		HitTestParameters hitTestParameters = CreateHitTestParameters(reference, uiPosition, threshold);
		DesignerUIHelpers.HitTest((DependencyObject)(object)reference, hitTestFilterCallback, hitTestHelper.FrameworkElementFromPositionCallback, hitTestParameters);
		if (hitTestHelper.Result == null)
		{
			return null;
		}
		return hitTestHelper.Result.VisualHit;
	}

	private static HitTestParameters CreateHitTestParameters(UIElement reference, UIPosition uiPosition, double threshold)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		HitTestParameters hitTestParameters = null;
		if (threshold == 0.0)
		{
			return new PointHitTestParameters(uiPosition.GetPosition(reference));
		}
		Rect rect = new Rect(uiPosition.GetPosition(reference), new Size(0.0, 0.0));
		rect = rect.Inflated(threshold, threshold);
		return CreateHitTestParameters(rect);
	}

	private static HitTestParameters CreateHitTestParameters(Rect hitTestRect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		HitTestParameters hitTestParameters = null;
		return new RectHitTestParameters(hitTestRect);
	}

	public static bool HitTestVisual(UIElement visual, UIPosition topLeft, UIPosition bottomRight, HitTestFilterCallback filter)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		HitTestHelper hitTestHelper = new HitTestHelper();
		HitTestFilterCallback hitTestFilterCallback = filter;
		if (hitTestFilterCallback == null)
		{
			hitTestFilterCallback = IgnoreHitTestInvisibleFilter;
		}
		Rect hitTestRect = new Rect(topLeft.GetPosition(visual), bottomRight.GetPosition(visual));
		HitTestParameters hitTestParameters = CreateHitTestParameters(hitTestRect);
		DesignerUIHelpers.HitTest((DependencyObject)(object)visual, hitTestFilterCallback, hitTestHelper.FrameworkElementFromPositionCallback, hitTestParameters);
		if (hitTestHelper.Result == null)
		{
			return false;
		}
		if ((object)visual != hitTestHelper.Result.VisualHit)
		{
			return ((DependencyObject)(object)visual).IsAncestorOf(hitTestHelper.Result.VisualHit);
		}
		return true;
	}

	public static FrameworkElement GetFrameworkElementAtPosition(UIElement reference, UIPosition position, HitTestFilterCallback filter)
	{
		return GetFrameworkElementNearPosition(reference, position, filter, 0.0);
	}

	public static FrameworkElement GetFrameworkElementAtPosition(UIElement reference, Point position, HitTestFilterCallback filter)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetFrameworkElementAtPosition(reference, new UIPosition(reference, position), filter);
	}

	public static FrameworkElement GetFrameworkElementNearPosition(UIElement reference, Point position, HitTestFilterCallback filter, double threshold)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetFrameworkElementNearPosition(reference, new UIPosition(reference, position), filter, threshold);
	}

	public static FrameworkElement GetFrameworkElementNearPosition(UIElement reference, UIPosition position, HitTestFilterCallback filter, double threshold)
	{
		DependencyObject dependencyObjectNearPosition = GetDependencyObjectNearPosition(reference, position, filter, threshold);
		if (dependencyObjectNearPosition == null)
		{
			return null;
		}
		dependencyObjectNearPosition = (DependencyObject)(object)PlatformSupport.GetVisualAboveTarget(dependencyObjectNearPosition);
		FrameworkElement val = (FrameworkElement)(object)((dependencyObjectNearPosition is FrameworkElement) ? dependencyObjectNearPosition : null);
		while (val == null && dependencyObjectNearPosition != null)
		{
			dependencyObjectNearPosition = VisualTreeWalker.GetParent(dependencyObjectNearPosition);
			val = (FrameworkElement)(object)((dependencyObjectNearPosition is FrameworkElement) ? dependencyObjectNearPosition : null);
		}
		return val;
	}

	public static bool IsInvalidBoundingRect(Rect rect)
	{
		if (rect.Top.IsNanOrInf() || rect.Left.IsNanOrInf() || rect.Width.IsNanOrInf() || rect.Height.IsNanOrInf())
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static bool IsNanOrInf(this double d)
	{
		if (double.IsNaN(d) || double.IsInfinity(d))
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "propertyName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "DifferencesbetweenSL/WPF")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "property", Justification = "TODO")]
	public static void ApplyDoubleAnimation(UIElement element, double finalValue, int duration, DependencyProperty property, string propertyName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		DoubleAnimationUsingKeyFrames val = new DoubleAnimationUsingKeyFrames();
		SplineDoubleKeyFrame val2 = new SplineDoubleKeyFrame();
		((DoubleKeyFrame)val2).KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds((double)duration));
		((DoubleKeyFrame)val2).Value = finalValue;
		val2.KeySpline = new KeySpline();
		val2.KeySpline.ControlPoint1 = new Point(0.0, 0.0);
		val2.KeySpline.ControlPoint2 = new Point(1.0, 0.0);
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val2);
		Storyboard val3 = new Storyboard();
		((PresentationFrameworkCollection<Timeline>)(object)val3.Children).Add((Timeline)(object)val);
		Storyboard.SetTarget((Timeline)(object)val, (DependencyObject)(object)element);
		Storyboard.SetTargetProperty((Timeline)(object)val, new PropertyPath(propertyName, new object[0]));
		val3.Begin();
	}

	internal static Storyboard GetAdornerCreationStoryboard(DependencyObject d)
	{
		object value = d.GetValue(AdornerCreationStoryboard);
		return (Storyboard)((value is Storyboard) ? value : null);
	}

	internal static void SetAdornerCreationStoryboard(DependencyObject d, Storyboard storyboard)
	{
		d.SetValue(AdornerCreationStoryboard, (object)storyboard);
	}

	public static void ApplyAdornerCreateAnimation(UIElement adorner)
	{
		ApplyAdornerCreateAnimation(adorner, 300.0);
	}

	public static void ApplyAdornerCreateAnimation(UIElement adorner, double duration)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		adorner.Opacity = 0.0;
		DoubleAnimationUsingKeyFrames val = new DoubleAnimationUsingKeyFrames();
		SplineDoubleKeyFrame val2 = new SplineDoubleKeyFrame();
		((DoubleKeyFrame)val2).KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(duration));
		((DoubleKeyFrame)val2).Value = 1.0;
		val2.KeySpline = new KeySpline();
		val2.KeySpline.ControlPoint1 = new Point(0.0, 0.0);
		val2.KeySpline.ControlPoint2 = new Point(1.0, 0.0);
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val2);
		Storyboard val3 = new Storyboard();
		((PresentationFrameworkCollection<Timeline>)(object)val3.Children).Add((Timeline)(object)val);
		Storyboard.SetTarget((Timeline)(object)val, (DependencyObject)(object)adorner);
		Storyboard.SetTargetProperty((Timeline)(object)val, new PropertyPath("Opacity", new object[0]));
		SetAdornerCreationStoryboard((DependencyObject)(object)adorner, val3);
		val3.Begin();
	}

	public static void CancelAdornerCreateAnimation(UIElement adorner)
	{
		Storyboard adornerCreationStoryboard = GetAdornerCreationStoryboard((DependencyObject)(object)adorner);
		if (adornerCreationStoryboard != null)
		{
			SetAdornerCreationStoryboard((DependencyObject)(object)adorner, null);
			adornerCreationStoryboard.Stop();
		}
		adorner.Opacity = 1.0;
	}

	private static Timeline CreateFlashElementTimeline(Rect visualRect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		DoubleAnimationUsingKeyFrames val = new DoubleAnimationUsingKeyFrames();
		SplineDoubleKeyFrame val2 = new SplineDoubleKeyFrame();
		((DoubleKeyFrame)val2).KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(250.0));
		if (visualRect.Width > 100.0 && visualRect.Height > 100.0)
		{
			((DoubleKeyFrame)val2).Value = 1.1;
		}
		else
		{
			((DoubleKeyFrame)val2).Value = 1.3;
		}
		val2.KeySpline = new KeySpline();
		val2.KeySpline.ControlPoint1 = new Point(0.0, 0.0);
		val2.KeySpline.ControlPoint2 = new Point(0.875, 1.0);
		SplineDoubleKeyFrame val3 = new SplineDoubleKeyFrame();
		((DoubleKeyFrame)val3).KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(500.0));
		((DoubleKeyFrame)val3).Value = 1.0;
		val3.KeySpline = new KeySpline();
		val3.KeySpline.ControlPoint1 = new Point(0.125, 0.0);
		val3.KeySpline.ControlPoint2 = new Point(0.875, 1.0);
		SplineDoubleKeyFrame val4 = new SplineDoubleKeyFrame();
		((DoubleKeyFrame)val4).KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(750.0));
		if (visualRect.Width > 100.0 && visualRect.Height > 100.0)
		{
			((DoubleKeyFrame)val4).Value = 1.1;
		}
		else
		{
			((DoubleKeyFrame)val4).Value = 1.3;
		}
		val4.KeySpline = new KeySpline();
		val4.KeySpline.ControlPoint1 = new Point(0.0, 0.0);
		val4.KeySpline.ControlPoint2 = new Point(0.875, 1.0);
		SplineDoubleKeyFrame val5 = new SplineDoubleKeyFrame();
		((DoubleKeyFrame)val5).KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(1000.0));
		((DoubleKeyFrame)val5).Value = 1.0;
		val5.KeySpline = new KeySpline();
		val5.KeySpline.ControlPoint1 = new Point(0.125, 0.0);
		val5.KeySpline.ControlPoint2 = new Point(0.875, 1.0);
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val2);
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val3);
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val4);
		((PresentationFrameworkCollection<DoubleKeyFrame>)(object)val.KeyFrames).Add((DoubleKeyFrame)(object)val5);
		return (Timeline)(object)val;
	}

	public static void FlashFrameworkElement(FrameworkElement frameworkElement, Action flashComplete)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected Obj, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		Transform renderTransform = ((UIElement)frameworkElement).RenderTransform;
		TransformGroup group = (TransformGroup)(object)((renderTransform is TransformGroup) ? renderTransform : null);
		Transform renderTransform2 = ((UIElement)frameworkElement).RenderTransform;
		MatrixTransform val = (MatrixTransform)(object)((renderTransform2 is MatrixTransform) ? renderTransform2 : null);
		if (group == null && ((UIElement)frameworkElement).RenderTransform != null)
		{
			if (val == null)
			{
				return;
			}
			Matrix matrix = val.Matrix;
			if (!matrix.IsIdentity)
			{
				return;
			}
		}
		Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(frameworkElement, null);
		Storyboard flashStoryboard = new Storyboard();
		Timeline val2 = CreateFlashElementTimeline(visualBoundingRect);
		Timeline val3 = CreateFlashElementTimeline(visualBoundingRect);
		((PresentationFrameworkCollection<Timeline>)(object)flashStoryboard.Children).Add(val2);
		((PresentationFrameworkCollection<Timeline>)(object)flashStoryboard.Children).Add(val3);
		ScaleTransform transform = new ScaleTransform();
		transform.CenterX = visualBoundingRect.Width / 2.0;
		transform.CenterY = visualBoundingRect.Height / 2.0;
		Storyboard.SetTarget(val2, (DependencyObject)(object)frameworkElement);
		Storyboard.SetTarget(val3, (DependencyObject)(object)frameworkElement);
		if (group != null)
		{
			((PresentationFrameworkCollection<Transform>)(object)group.Children).Add((Transform)(object)transform);
			string text = "(UIElement.RenderTransform).(TransformGroup.Children)[";
			text += ((PresentationFrameworkCollection<Transform>)(object)group.Children).IndexOf((Transform)(object)transform).ToString(CultureInfo.InvariantCulture);
			text += "].(ScaleTransform.Scale";
			Storyboard.SetTargetProperty(val2, new PropertyPath(text + "X)", new object[0]));
			Storyboard.SetTargetProperty(val3, new PropertyPath(text + "Y)", new object[0]));
			((Timeline)flashStoryboard).Completed += (object sender, EventArgs e) =>
			{
				flashStoryboard.Stop();
				((PresentationFrameworkCollection<Transform>)(object)group.Children).Remove((Transform)(object)transform);
				if (flashComplete != null)
				{
					flashComplete();
				}
			};
		}
		else
		{
			Storyboard.SetTargetProperty(val2, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)", new object[0]));
			Storyboard.SetTargetProperty(val3, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleY)", new object[0]));
			((UIElement)frameworkElement).RenderTransform = (Transform)(object)transform;
			((Timeline)flashStoryboard).Completed += (object sender, EventArgs e) =>
			{
				flashStoryboard.Stop();
				((UIElement)frameworkElement).RenderTransform = null;
				if (flashComplete != null)
				{
					flashComplete();
				}
			};
		}
		flashStoryboard.Begin();
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "Really not that big a deal.")]
	public static Placement GetBestPlacementAlignment(Rect first, Rect second, out double distance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Placement result = Placement.AboveTopLeft;
		Point preferredRelativePosition = UIHelpers.GetPreferredRelativePosition(first, second.Size(), Placement.AboveTopLeft, default, forceOffset: false);
		distance = DistanceBetweenPoints(preferredRelativePosition, second.TopLeft());
		Placement[] array = new Placement[11]
		{
			Placement.AboveCenter,
			Placement.AboveTopRight,
			Placement.BelowBottomLeft,
			Placement.BelowBottomRight,
			Placement.BelowCenter,
			Placement.RightOfBottomRight,
			Placement.RightOfCenterRight,
			Placement.RightOfTopRight,
			Placement.LeftOfBottomLeft,
			Placement.LeftOfCenterLeft,
			Placement.LeftOfTopLeft
		};
		Placement[] array2 = array;
		foreach (Placement placement in array2)
		{
			preferredRelativePosition = UIHelpers.GetPreferredRelativePosition(first, second.Size(), placement, default, forceOffset: false);
			double num = DistanceBetweenPoints(preferredRelativePosition, second.TopLeft());
			if (num < distance)
			{
				result = placement;
				distance = num;
			}
		}
		return result;
	}

	public static double DistanceBetweenPoints(Point one, Point two)
	{
		return Math.Sqrt(Math.Pow(one.X - two.X, 2.0) + Math.Pow(one.Y - two.Y, 2.0));
	}

	public static IDesignerParent GetNonInheritedDesignerParent(DependencyObject visualElement)
	{
		return GetNonInheritedInterface<IDesignerParent>(visualElement);
	}

	public static bool IsVisibleDesignerParent(IDesignerParent parent, bool interactive)
	{
		if (parent != null)
		{
			ReparentingStyle reparentingStyle = parent.ReparentingStyle;
			if (!interactive || reparentingStyle == ReparentingStyle.Interactive)
			{
				return true;
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "interactive", Justification = "TODO")]
	public static DesignerParentInfo GetDesignerParent(UIPosition position, FrameworkElement reference, bool interactive)
	{
		FrameworkElement val = GetFrameworkElementAtPosition((UIElement)(object)reference, position, null);
		if (val == null)
		{
			val = reference;
		}
		return GetDesignerParent(val, interactive: true);
	}

	public static DesignerParentInfo GetDesignerParent(FrameworkElement toTest, bool interactive)
	{
		IDesignerParent designerParent = null;
		DependencyObject val = (DependencyObject)(object)toTest;
		DesignerParentInfo result = null;
		while (val != null)
		{
			designerParent = GetNonInheritedDesignerParent(val);
			if (IsVisibleDesignerParent(designerParent, interactive))
			{
				result = new DesignerParentInfo((FrameworkElement)(object)((val is FrameworkElement) ? val : null));
				break;
			}
			val = VisualTreeWalker.GetParent(val);
		}
		return result;
	}

	public static DesignerParentInfo GetCurrentDesignerParent(DesignerEditControl editControl, Element element)
	{
		editControl.VerifyArgumentIsNotNull("editControl");
		IDesignerParent designerParent = null;
		FrameworkElement val = editControl.TryGetVisualForModel(element.Parent);
		if (val != null)
		{
			designerParent = GetNonInheritedDesignerParent((DependencyObject)(object)val);
		}
		if (designerParent == null)
		{
			val = editControl.TryGetVisualForModel(element);
			if (val != null)
			{
				DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)val);
				val = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
				designerParent = GetNonInheritedDesignerParent((DependencyObject)(object)val);
			}
		}
		if (designerParent == null)
		{
			Element parent2 = element.Parent;
			while (parent2 != null && val == null)
			{
				val = editControl.TryGetVisualForModel(parent2);
				parent2 = parent2.Parent;
			}
			if (val != null)
			{
				designerParent = GetNonInheritedDesignerParent((DependencyObject)(object)val);
			}
		}
		if (designerParent != null)
		{
			return new DesignerParentInfo(designerParent, editControl);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparentable", Justification = "TODO")]
	public static bool GetReparentable(DependencyObject visual)
	{
		if (visual is ISelectableSubItems selectableSubItems)
		{
			return selectableSubItems.Reparentable;
		}
		return GetViewElement(visual)?.Reparentable ?? false;
	}

	public static bool GetCanDelete(DependencyObject visual)
	{
		IElementViewModel nonInheritedInterface = GetNonInheritedInterface<IElementViewModel>(visual);
		if (nonInheritedInterface != null)
		{
			if (nonInheritedInterface.Element != null)
			{
				return nonInheritedInterface.Element.CanDelete;
			}
			return true;
		}
		return true;
	}

	public static bool GetCanCopy(DependencyObject visual)
	{
		return GetNonInheritedInterface<IElementViewModel>(visual)?.CanCopy ?? true;
	}

	public static bool GetResizable(DependencyObject visual)
	{
		if (GetModelForVisual(visual) is IViewElement viewElement)
		{
			return viewElement.Resizable;
		}
		return false;
	}
}
