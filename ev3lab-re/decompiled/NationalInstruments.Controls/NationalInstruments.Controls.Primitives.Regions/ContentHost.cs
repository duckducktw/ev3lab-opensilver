using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

[ContentProperty("Content")]
public sealed class ContentHost : RegionChild, IRegionLayoutSettingsProvider
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private DependencyPropertyListener[] _listeners;

	public static readonly DependencyProperty ContentProperty;

	public static readonly DependencyProperty ContentTemplateProperty;

	public static readonly DependencyProperty RegionProperty;

	public static readonly DependencyProperty RelativeWidthProperty;

	public static readonly DependencyProperty RelativeHeightProperty;

	public static readonly DependencyProperty RelativeHorizontalPositionProperty;

	public static readonly DependencyProperty RelativeVerticalPositionProperty;

	public static readonly DependencyProperty RelativeHorizontalAlignmentProperty;

	public static readonly DependencyProperty RelativeVerticalAlignmentProperty;

	public static readonly DependencyProperty RelativeOrientationProperty;

	public static readonly DependencyProperty PaddingProperty;

	public static readonly DependencyProperty OcclusionMarginProperty;

	public static readonly DependencyProperty LayoutOptionsProperty;

	private EventHandler<RegionLayoutInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	private bool _privateBackingFieldForProperty_LayoutOptions_RevertingDependencyPropertyChange_SL;

	protected override string ParentDefinition => Region;

	public object Content
	{
		get
		{
			return ((DependencyObject)this).GetValue(ContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentProperty, value);
		}
	}

	public DataTemplate ContentTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ContentTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ContentTemplateProperty, (object)value);
		}
	}

	public string Region
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(RegionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RegionProperty, (object)value);
		}
	}

	public double RelativeWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeWidthProperty, (object)value);
		}
	}

	public double RelativeHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeHeightProperty, (object)value);
		}
	}

	public double RelativeHorizontalPosition
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeHorizontalPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeHorizontalPositionProperty, (object)value);
		}
	}

	public double RelativeVerticalPosition
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RelativeVerticalPositionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeVerticalPositionProperty, (object)value);
		}
	}

	public RelativeAlignment RelativeHorizontalAlignment
	{
		get
		{
			return (RelativeAlignment)((DependencyObject)this).GetValue(RelativeHorizontalAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeHorizontalAlignmentProperty, (object)value);
		}
	}

	public RelativeAlignment RelativeVerticalAlignment
	{
		get
		{
			return (RelativeAlignment)((DependencyObject)this).GetValue(RelativeVerticalAlignmentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeVerticalAlignmentProperty, (object)value);
		}
	}

	public RelativeOrientation RelativeOrientation
	{
		get
		{
			return (RelativeOrientation)((DependencyObject)this).GetValue(RelativeOrientationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RelativeOrientationProperty, (object)value);
		}
	}

	public Thickness Padding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(PaddingProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(PaddingProperty, (object)value);
		}
	}

	public Thickness OcclusionMargin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(OcclusionMarginProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OcclusionMarginProperty, (object)value);
		}
	}

	public RegionLayoutOptions LayoutOptions
	{
		get
		{
			return (RegionLayoutOptions)((DependencyObject)this).GetValue(LayoutOptionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LayoutOptionsProperty, (object)value);
		}
	}

	public event EventHandler<RegionLayoutInvalidatedEventArgs> Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RegionLayoutInvalidatedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RegionLayoutInvalidatedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	public ContentHost()
	{
		InitializeSLDependencyPropertyListeners();
	}

	public ContentHost(object content)
		: this()
	{
		Content = content;
	}

	public override string ToString()
	{
		return "{0}: Content='{1}'".FormatWithCurrentCulture(((object)this).GetType().Name, Content);
	}

	protected override void InitializeElements(RegionChildLayoutInfo info)
	{
		UIElement presenter = (UIElement)(object)GetPresenter(info.Elements.FirstOrDefault());
		RegionGeometry childGeometry = info.ParentGeometry.GetChildGeometry(this);
		RegionElement newItem = new RegionElement(presenter, childGeometry);
		info.Elements.UpdateItem(0, newItem);
	}

	void IRegionLayoutSettingsProvider.Invalidate(RegionLayoutInvalidatedEventArgs e)
	{
		OnInvalidated(e);
	}

	private void Invalidate(RegionLayoutSettings property)
	{
		RegionLayoutInvalidatedEventArgs args = RegionLayoutInvalidatedEventArgs.GetArgs(property);
		OnInvalidated(args);
	}

	private ContentPresenter GetPresenter(RegionElement element)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		ContentPresenter val = element.GetValueOrDefault((RegionElement e) => e.Element.AssertType<ContentPresenter>(new string[0]));
		if (val == null)
		{
			val = new ContentPresenter();
			((FrameworkElement)val).SetBinding(ContentPresenter.ContentProperty, this.CreateBinding(ContentProperty));
			((FrameworkElement)val).SetBinding(ContentPresenter.ContentTemplateProperty, this.CreateBinding(ContentTemplateProperty));
		}
		return val;
	}

	private void InitializeSLDependencyPropertyListeners()
	{
		_listeners = RegionLayoutSettingsProvider.GetFrameworkElementLayoutPropertyListeners((FrameworkElement)(object)this, LayoutPropertyChanged);
	}

	private void LayoutPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		RegionLayoutSettings property = EnumUtility.Parse<RegionLayoutSettings>(e.PropertyName);
		Invalidate(property);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ContentHost()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		ContentProperty = DependencyProperty.Register("Content", typeof(object), typeof(ContentHost), new PropertyMetadata((object)null));
		ContentTemplateProperty = DependencyProperty.Register("ContentTemplate", typeof(DataTemplate), typeof(ContentHost), new PropertyMetadata((object)null));
		RegionProperty = RegionPanel.RegionProperty;
		RelativeWidthProperty = RegionPanel.RelativeWidthProperty;
		RelativeHeightProperty = RegionPanel.RelativeHeightProperty;
		RelativeHorizontalPositionProperty = RegionPanel.RelativeHorizontalPositionProperty;
		RelativeVerticalPositionProperty = RegionPanel.RelativeVerticalPositionProperty;
		RelativeHorizontalAlignmentProperty = RegionPanel.RelativeHorizontalAlignmentProperty;
		RelativeVerticalAlignmentProperty = RegionPanel.RelativeVerticalAlignmentProperty;
		RelativeOrientationProperty = RegionPanel.RelativeOrientationProperty;
		PaddingProperty = RegionPanel.PaddingProperty;
		OcclusionMarginProperty = RegionPanel.OcclusionMarginProperty;
		LayoutOptionsProperty = RegionPanel.LayoutOptionsProperty;
	}

	private static void LayoutOptionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ContentHost contentHost = (ContentHost)(object)d;
		if (!contentHost._privateBackingFieldForProperty_LayoutOptions_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<RegionLayoutOptions>(newValue))
			{
				contentHost._privateBackingFieldForProperty_LayoutOptions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)contentHost).SetValue(LayoutOptionsProperty, e.OldValue);
				contentHost._privateBackingFieldForProperty_LayoutOptions_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'LayoutOptions'.", newValue);
			}
		}
	}

	private void OnInvalidated(RegionLayoutInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RegionLayoutInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
