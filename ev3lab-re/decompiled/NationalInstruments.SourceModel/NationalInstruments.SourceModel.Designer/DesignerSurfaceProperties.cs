using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

public static class DesignerSurfaceProperties
{
	public static readonly RoutedEvent DesignerSurfacePropertyChangedEvent = EventManager.RegisterRoutedEvent("DesignerSurfacePropertyChanged", RoutingStrategy.Bubble, typeof(EventHandler<DesignerSurfacePropertiesChangedEventArgs>), typeof(DesignerSurfaceProperties));

	public static readonly DependencyProperty AllowRotationProperty = DependencyProperty.RegisterAttached("AllowRotation", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty RuntimeViewProperty = DependencyProperty.RegisterAttached("RuntimeView", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty SupportsHierarchyProperty = DependencyProperty.RegisterAttached("SupportsHierarchy", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty NeededBoundsProperty = DependencyProperty.RegisterAttached("NeededBounds", typeof(Rect), typeof(DesignerSurfaceProperties), (PropertyMetadata)null);

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty CanSnapToObjectsProperty = DependencyProperty.RegisterAttached("CanSnapToObjects", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty SnapToObjectsProperty = DependencyProperty.RegisterAttached("SnapToObjects", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty ShowSnaplinesProperty = DependencyProperty.RegisterAttached("ShowSnaplines", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty CanSnapToGridProperty = DependencyProperty.RegisterAttached("CanSnapToGrid", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridlines", Justification = "TODO")]
	public static readonly DependencyProperty ShowGridlinesProperty = DependencyProperty.RegisterAttached("ShowGridlines", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty SnapToGridProperty = DependencyProperty.RegisterAttached("SnapToGrid", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.None)]
	public static readonly DependencyProperty SnapToGridSizeProperty = DependencyProperty.RegisterAttached("SnapToGridSize", typeof(Size), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)new Size(1.0, 1.0), FrameworkPropertyMetadataOptions.Inherits));

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridline", Justification = "TODO")]
	public static readonly DependencyProperty GridlineSpacingProperty = DependencyProperty.RegisterAttached("GridlineSpacing", typeof(Size), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)new Size(0.0, 0.0), FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty AllowContentControlReplacementProperty = DependencyProperty.RegisterAttached("AllowContentControlReplacement", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty WiringAdornerProvider = DependencyProperty.RegisterAttached("WiringAdornerProvider", typeof(IWiringAdornerProvider), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty CanOperateWithEditToolProperty = DependencyProperty.RegisterAttached("CanOperateWithEditTool", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty ShowControlAdornersProperty = DependencyProperty.RegisterAttached("ShowControlAdorners", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.None)]
	public static readonly DependencyProperty MinElementSizeProperty = DependencyProperty.RegisterAttached("MinElementSize", typeof(double), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(7.0, FrameworkPropertyMetadataOptions.Inherits));

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.None)]
	public static readonly DependencyProperty RoundDuringMovementProperty = DependencyProperty.RegisterAttached("RoundDuringMovement", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty FreezeDuringMovementProperty = DependencyProperty.RegisterAttached("FreezeDuringMovement", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HighlightDesignerParentsProperty = DependencyProperty.RegisterAttached("HighlightDesignerParents", typeof(bool), typeof(DesignerSurfaceProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.Inherits));

	public static void AddDesignerSurfacePropertyChangedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(DesignerSurfacePropertyChangedEvent, handler);
		}
	}

	public static void RemoveDesignerSurfacePropertyChangedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(DesignerSurfacePropertyChangedEvent, handler);
		}
	}

	public static bool GetRuntimeView(DependencyObject element)
	{
		return (bool)element.GetInheritedValue(RuntimeViewProperty);
	}

	public static void SetRuntimeView(DependencyObject element, bool runtime)
	{
		element.SetValue(RuntimeViewProperty, (object)runtime);
	}

	public static bool GetSupportsHierarchy(DependencyObject element)
	{
		return (bool)element.GetInheritedValue(SupportsHierarchyProperty);
	}

	public static void SetSupportsHierarchy(DependencyObject element, bool supportsHierarchy)
	{
		element.SetValue(SupportsHierarchyProperty, (object)supportsHierarchy);
	}

	public static Rect GetNeededBounds(DependencyObject source)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Rect? val = source.GetValue(NeededBoundsProperty) as Rect?;
		if (val.HasValue)
		{
			return val.Value;
		}
		return new Rect(0.0, 0.0, 0.0, 0.0);
	}

	public static void SetNeededBounds(DependencyObject target, Rect neededBounds)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		target.SetValue(NeededBoundsProperty, (object)neededBounds);
	}

	public static bool GetCanSnapToObjects(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(CanSnapToObjectsProperty);
	}

	public static void SetCanSnapToObjects(DependencyObject source, bool canSnap)
	{
		source.SetValue(CanSnapToObjectsProperty, (object)canSnap);
	}

	public static bool GetSnapToObjects(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(SnapToObjectsProperty);
	}

	public static void SetSnapToObjects(DependencyObject source, bool snap)
	{
		source.SetValue(SnapToObjectsProperty, (object)snap);
	}

	public static bool GetShowSnaplines(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(ShowSnaplinesProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SnapLines", Justification = "TODO")]
	public static void SetShowSnaplines(DependencyObject source, bool showSnapLines)
	{
		source.SetValue(ShowSnaplinesProperty, (object)showSnapLines);
	}

	public static bool GetCanSnapToGrid(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(CanSnapToGridProperty);
	}

	public static void SetCanSnapToGrid(DependencyObject source, bool canSnap)
	{
		source.SetValue(CanSnapToGridProperty, (object)canSnap);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridlines", Justification = "TODO")]
	public static bool GetShowGridlines(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(ShowGridlinesProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridlines", Justification = "TODO")]
	public static void SetShowGridlines(DependencyObject source, bool showGrid)
	{
		source.SetValue(ShowGridlinesProperty, (object)showGrid);
		FrameworkElement val = (FrameworkElement)(object)((source is FrameworkElement) ? source : null);
		if (val != null)
		{
			((UIElement)(object)val).RaiseEvent(new DesignerSurfacePropertiesChangedEventArgs("ShowGridlines", source));
		}
	}

	public static bool GetSnapToGrid(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(SnapToGridProperty);
	}

	public static void SetSnapToGrid(DependencyObject source, bool snapToGrid)
	{
		source.SetValue(SnapToGridProperty, (object)snapToGrid);
	}

	public static IWiringAdornerProvider GetWiringAdornerProvider(DependencyObject source)
	{
		return source.GetInheritedValue(WiringAdornerProvider) as IWiringAdornerProvider;
	}

	public static void SetWiringAdornerProvider(DependencyObject source, IWiringAdornerProvider provider)
	{
		source.SetValue(WiringAdornerProvider, (object)provider);
	}

	public static Size GetSnapToGridSize(DependencyObject source)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Size? val = source.GetInheritedValue(SnapToGridSizeProperty) as Size?;
		if (val.HasValue)
		{
			return val.Value;
		}
		return new Size(1.0, 1.0);
	}

	public static void SetSnapToGridSize(DependencyObject source, Size snapToGridSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		source.SetValue(SnapToGridSizeProperty, (object)snapToGridSize);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridline", Justification = "TODO")]
	public static void SetGridlineSpacing(DependencyObject source, Size spacing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		source.SetValue(GridlineSpacingProperty, (object)spacing);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Gridline", Justification = "TODO")]
	public static Size GetGridlineSpacing(DependencyObject source)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (Size)source.GetValue(GridlineSpacingProperty);
	}

	public static bool GetAllowContentControlReplacement(DependencyObject source)
	{
		bool? flag = source.GetInheritedValue(AllowContentControlReplacementProperty) as bool?;
		if (flag.HasValue)
		{
			return flag.Value;
		}
		return false;
	}

	public static void SetAllowContentControlReplacementProperty(DependencyObject source, bool allowContentControlReplacement)
	{
		source.SetValue(AllowContentControlReplacementProperty, (object)allowContentControlReplacement);
	}

	public static bool GetShowControlAdorners(DependencyObject source)
	{
		return (bool)source.GetValue(ShowControlAdornersProperty);
	}

	public static void SetShowControlAdorners(DependencyObject source, bool show)
	{
		source.SetValue(ShowControlAdornersProperty, (object)show);
	}

	public static double GetMinElementSize(DependencyObject source)
	{
		return (double)source.GetValue(MinElementSizeProperty);
	}

	public static void SetMinElementSize(DependencyObject source, double width)
	{
		source.SetValue(MinElementSizeProperty, (object)width);
	}

	public static bool GetRoundDuringMovement(DependencyObject source)
	{
		return (bool)source.GetValue(RoundDuringMovementProperty);
	}

	public static void SetRoundDuringMovement(DependencyObject source, bool round)
	{
		source.SetValue(RoundDuringMovementProperty, (object)round);
	}

	public static bool GetFreezeDuringMovement(DependencyObject source)
	{
		return (bool)source.GetValue(FreezeDuringMovementProperty);
	}

	public static void SetFreezeDuringMovement(DependencyObject source, bool freeze)
	{
		source.SetValue(FreezeDuringMovementProperty, (object)freeze);
	}

	public static bool GetHighlightDesignerParents(DependencyObject source)
	{
		return (bool)source.GetInheritedValue(HighlightDesignerParentsProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "val", Justification = "TODO")]
	public static void SetHighlightDesignerParents(DependencyObject source, bool val)
	{
		source.SetValue(HighlightDesignerParentsProperty, (object)val);
	}

	public static Point TranslateToModelPosition(Panel panel, Point position)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (panel is OffsetCanvas offsetCanvas)
		{
			double x = position.X;
			Point offset = offsetCanvas.Offset;
			position.X = x - offset.X;
			double y = position.Y;
			Point offset2 = offsetCanvas.Offset;
			position.Y = y - offset2.Y;
		}
		return position;
	}

	public static UIPosition TranslateToUIPosition(Panel panel, Point position)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (panel is OffsetCanvas offsetCanvas)
		{
			double x = position.X;
			Point offset = offsetCanvas.Offset;
			position.X = x + offset.X;
			double y = position.Y;
			Point offset2 = offsetCanvas.Offset;
			position.Y = y + offset2.Y;
		}
		return new UIPosition((UIElement)(object)panel, position);
	}

	public static Point RoundToGrid(DependencyObject reference, Point point, int gridMultiple)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		double x = point.X;
		double y = point.Y;
		RoundToGridCore(reference, gridMultiple, ref x, ref y, doPointFourNine: false);
		return new Point(x, y);
	}

	public static Size RoundToGrid(DependencyObject reference, Size size, int gridMultiple)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		double x = size.Width;
		double y = size.Height;
		RoundToGridCore(reference, gridMultiple, ref x, ref y, doPointFourNine: true);
		return new Size(x, y);
	}

	private static void RoundToGridCore(DependencyObject reference, int gridMultiple, ref double x, ref double y, bool doPointFourNine)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!GetSnapToGrid(reference))
		{
			return;
		}
		double num = (doPointFourNine ? 0.49 : 0.0);
		Size snapToGridSize = GetSnapToGridSize(reference);
		if (x != 0.0)
		{
			double num2 = snapToGridSize.Width * (double)gridMultiple;
			if (x < 0.0)
			{
				x = num2 * Math.Round(x / num2 - num);
			}
			else
			{
				x = num2 * Math.Round(x / num2 + num);
			}
		}
		if (y != 0.0)
		{
			double num3 = snapToGridSize.Height * (double)gridMultiple;
			if (y < 0.0)
			{
				y = num3 * Math.Round(y / num3 - num);
			}
			else
			{
				y = num3 * Math.Round(y / num3 + num);
			}
		}
	}

	public static bool GetCanOperateWithEditTool(DependencyObject reference)
	{
		return (bool)reference.GetInheritedValue(CanOperateWithEditToolProperty);
	}

	public static void SetCanOperateWithEditTool(DependencyObject reference, bool canOperate)
	{
		reference.SetValue(CanOperateWithEditToolProperty, (object)canOperate);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Infos", Justification = "TODO")]
	public static void ParentInfosToElement(IEnumerable<ReparentingInformation> infos, Element panel)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		IViewElement viewElement = panel as IViewElement;
		foreach (ReparentingInformation info in infos)
		{
			IViewElement viewElement2 = info.Element as IViewElement;
			Point val = default;
			if (viewElement2 != null && viewElement != null)
			{
				val = viewElement2.TransformPoint(default, viewElement);
			}
			if (!panel.Children.Contains(info.Element))
			{
				panel.Children.Add(info.Element);
			}
			if (viewElement2 != null && viewElement != null)
			{
				viewElement2.Top = val.Y;
				viewElement2.Left = val.X;
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "reparent", Justification = "TODO")]
	public static void MoveElementsOnPanel(IEnumerable<ReparentingInformation> reparentInfo)
	{
		ReparentingInformation reparentingInformation = reparentInfo.FirstOrDefault();
		if (reparentingInformation == null)
		{
			return;
		}
		UIPosition newPoint = reparentingInformation.NewPoint;
		_ = reparentingInformation.EditControl;
		Collection<FrameworkElement> collection = new Collection<FrameworkElement>();
		foreach (ReparentingInformation item2 in reparentInfo)
		{
			FrameworkElement item = (item = item2.VisualObject);
			collection.Add(item);
		}
		DesignerParentInfo designerParentInfo = new DesignerParentInfo(reparentingInformation.CurrentDesignerParent, reparentingInformation.EditControl);
		FrameworkElement visual = designerParentInfo.Visual;
		Panel val = (Panel)(object)((visual is Panel) ? visual : null);
		if (val != null && newPoint != null)
		{
			reparentingInformation.MovementContext.SnapHelper.SnapMoveElements(newPoint, val, collection, reparentingInformation.MovementContext.Options.MovementDirection);
		}
	}

	public static Point GetAsModelPosition(this UIPosition position, FrameworkElement reference)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return TranslateToModelPosition((Panel)(object)((reference is Panel) ? reference : null), position.GetPosition((UIElement)(object)reference));
	}

	static DesignerSurfaceProperties()
	{
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
	}
}
