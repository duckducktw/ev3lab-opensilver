using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

public static class DesignerNodeProperties
{
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty ShowTerminalsProperty = DependencyProperty.RegisterAttached("ShowTerminals", typeof(bool), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[PropertyUsage(ModelUsage.ModelOnly, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty UseAdornerThumbsProperty = DependencyProperty.RegisterAttached("UseAdornerThumbs", typeof(bool), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None));

	[PropertyUsage(ModelUsage.ModelOnly, XamlUsage.None)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty MoveableProperty = DependencyProperty.RegisterAttached("Moveable", typeof(bool), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[PropertyUsage(ModelUsage.ModelOnly, XamlUsage.DesignOnly)]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scaleable", Justification = "TODO")]
	public static readonly DependencyProperty ScaleableProperty = DependencyProperty.RegisterAttached("Scaleable", typeof(bool), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty RotationAngleProperty = DependencyProperty.RegisterAttached("RotationAngle", typeof(double), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty ScaleProperty = DependencyProperty.RegisterAttached("Scale", typeof(double), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty SnapToProperty = DependencyProperty.RegisterAttached("SnapTo", typeof(bool), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty SnapToGridOffsetProperty = DependencyProperty.RegisterAttached("SnapToGridOffset", typeof(Point), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)new Point(0.0, 0.0), FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty ModelElementProperty = DependencyProperty.RegisterAttached("ModelElement", typeof(Element), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty LocalModelElementProperty = DependencyProperty.RegisterAttached("LocalModelElement", typeof(Element), typeof(DesignerNodeProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty SelectionTargetProperty = DependencyProperty.RegisterAttached("SelectionTarget", typeof(FrameworkElement), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty ParameterDirectionProperty = DependencyProperty.RegisterAttached("ParameterDirection", typeof(string), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.None)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty BaseNameProperty = DependencyProperty.RegisterAttached("BaseName", typeof(string), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[PropertyUsage(ModelUsage.ModelOnly, XamlUsage.None)]
	public static readonly DependencyProperty NoSaveProperty = DependencyProperty.RegisterAttached("NoSave", typeof(bool), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.None)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty PlacementHelperProperty = DependencyProperty.RegisterAttached("PlacementHelper", typeof(string), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty DesignWidthProperty = DependencyProperty.RegisterAttached("DesignWidth", typeof(double), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty DesignHeightProperty = DependencyProperty.RegisterAttached("DesignHeight", typeof(double), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty LeftPlacementOffsetProperty = DependencyProperty.RegisterAttached("LeftPlacementOffset", typeof(double), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty TopPlacementOffsetProperty = DependencyProperty.RegisterAttached("TopPlacementOffset", typeof(double), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty FacadeProperty = DependencyProperty.RegisterAttached("Facade", typeof(string), typeof(DesignerNodeProperties), (PropertyMetadata)null);

	public static bool GetUseAdornerThumbs(DependencyObject element)
	{
		return (bool)element.GetValue(UseAdornerThumbsProperty);
	}

	public static void SetUseAdornerThumbs(DependencyObject element, bool useThumbs)
	{
		element.SetValue(UseAdornerThumbsProperty, (object)useThumbs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scaleable", Justification = "TODO")]
	public static bool GetScaleable(DependencyObject element)
	{
		return (bool)element.GetValue(ScaleableProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scaleable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "scaleable", Justification = "TODO")]
	public static void SetScaleable(DependencyObject element, bool scaleable)
	{
		element.SetValue(ScaleableProperty, (object)scaleable);
	}

	public static bool GetShowTerminals(DependencyObject element)
	{
		return (bool)element.GetValue(ShowTerminalsProperty);
	}

	public static void SetShowTerminals(DependencyObject element, bool show)
	{
		element.SetValue(ShowTerminalsProperty, (object)show);
	}

	public static Point GetSnapToGridOffset(DependencyObject element)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (Point)element.GetValue(SnapToGridOffsetProperty);
	}

	public static void SetSnapToGridOffset(DependencyObject element, Point offset)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		element.SetValue(SnapToGridOffsetProperty, (object)offset);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static Element GetModelElement(DependencyObject d)
	{
		return d.GetInheritedValue(ModelElementProperty) as Element;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetModelElement(DependencyObject d, Element modelElement)
	{
		d.SetValue(ModelElementProperty, (object)modelElement);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static Element GetLocalModelElement(DependencyObject d)
	{
		return d.GetValue(LocalModelElementProperty) as Element;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetLocalModelElement(DependencyObject d, Element modelElement)
	{
		d.SetValue(LocalModelElementProperty, (object)modelElement);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static FrameworkElement GetSelectionTarget(DependencyObject d)
	{
		object value = d.GetValue(SelectionTargetProperty);
		return (FrameworkElement)((value is FrameworkElement) ? value : null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetSelectionTarget(DependencyObject d, FrameworkElement target)
	{
		d.SetValue(SelectionTargetProperty, (object)target);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static string GetParameterDirection(DependencyObject d)
	{
		return d.GetValue(ParameterDirectionProperty) as string;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetParameterDirection(DependencyObject d, string target)
	{
		d.SetValue(ParameterDirectionProperty, (object)target);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static bool GetMoveable(DependencyObject d)
	{
		return (bool)d.GetValue(MoveableProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetMoveable(DependencyObject d, bool moveable)
	{
		d.SetValue(MoveableProperty, (object)moveable);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static bool GetSnapTo(DependencyObject d)
	{
		return (bool)d.GetValue(SnapToProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetSnapTo(DependencyObject d, bool snapTo)
	{
		d.SetValue(SnapToProperty, (object)snapTo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static bool GetNoSave(DependencyObject d)
	{
		return (bool)d.GetValue(NoSaveProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetNoSave(DependencyObject d, bool noSave)
	{
		d.SetValue(NoSaveProperty, (object)noSave);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static string GetPlacementHelper(DependencyObject d)
	{
		return (string)d.GetValue(PlacementHelperProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetPlacementHelper(DependencyObject d, string placementHelper)
	{
		d.SetValue(PlacementHelperProperty, (object)placementHelper);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static string GetBaseName(DependencyObject d)
	{
		return (string)d.GetValue(BaseNameProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetBaseName(DependencyObject d, string baseName)
	{
		d.SetValue(BaseNameProperty, (object)baseName);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static double GetDesignWidth(DependencyObject d)
	{
		return (double)d.GetValue(DesignWidthProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetDesignWidth(DependencyObject d, double designWidth)
	{
		d.SetValue(DesignWidthProperty, (object)designWidth);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static double GetDesignHeight(DependencyObject d)
	{
		return (double)d.GetValue(DesignHeightProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetDesignHeight(DependencyObject d, double designHeight)
	{
		d.SetValue(DesignHeightProperty, (object)designHeight);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static string GetFacade(DependencyObject d)
	{
		return (string)d.GetValue(FacadeProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetFacade(DependencyObject d, string facade)
	{
		d.SetValue(FacadeProperty, (object)facade);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static double GetLeftPlacementOffset(DependencyObject d)
	{
		return (double)d.GetValue(LeftPlacementOffsetProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetLeftPlacementOffset(DependencyObject d, double offset)
	{
		d.SetValue(FacadeProperty, (object)offset);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static double GetTopPlacementOffset(DependencyObject d)
	{
		return (double)d.GetValue(TopPlacementOffsetProperty);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public static void SetTopPlacementOffset(DependencyObject d, double offset)
	{
		d.SetValue(TopPlacementOffsetProperty, (object)offset);
	}

	static DesignerNodeProperties()
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
	}
}
