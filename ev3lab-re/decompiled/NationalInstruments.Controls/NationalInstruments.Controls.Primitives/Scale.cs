using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class Scale : DependencyObject, IScale, IFreezable
{
	public static readonly DependencyProperty VisibilityProperty;

	public static readonly DependencyProperty LabelProperty;

	public static readonly DependencyProperty LabelTemplateProperty;

	public static readonly DependencyProperty LabelOrientationProperty;

	public static readonly DependencyProperty LabelVisibilityProperty;

	public static readonly DependencyProperty BaselineStrokeProperty;

	public static readonly DependencyProperty BaselineStrokeThicknessProperty;

	private static readonly DependencyProperty PresentVisualsProperty;

	private EventHandler _privateBackingFieldForEvent_Invalidated;

	private bool _privateBackingFieldForProperty_Visibility_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Label_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelTemplate_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_BaselineStroke_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_BaselineStrokeThickness_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public Visibility Visibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(VisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(VisibilityProperty, (object)value);
		}
	}

	public object Label
	{
		get
		{
			return ((DependencyObject)this).GetValue(LabelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelProperty, value);
		}
	}

	public DataTemplate LabelTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(LabelTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelTemplateProperty, (object)value);
		}
	}

	public RelativeOrientation LabelOrientation
	{
		get
		{
			return (RelativeOrientation)((DependencyObject)this).GetValue(LabelOrientationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelOrientationProperty, (object)value);
		}
	}

	public Visibility LabelVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(LabelVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(LabelVisibilityProperty, (object)value);
		}
	}

	public Brush BaselineStroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BaselineStrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BaselineStrokeProperty, (object)value);
		}
	}

	public double BaselineStrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(BaselineStrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BaselineStrokeThicknessProperty, (object)value);
		}
	}

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	public event EventHandler Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	public abstract IDataMapper GetDataMapper(object context);

	void IScale.Present(ScalePresenter presenter)
	{
		if (IsVisible(presenter))
		{
			Present(presenter);
		}
		else
		{
			Clean(presenter);
		}
	}

	void IScale.Clean(ScalePresenter presenter)
	{
		Clean(presenter);
	}

	protected virtual bool IsVisible(ScalePresenter presenter)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		presenter.GuardParam("presenter").NotNull();
		return (int)Visibility == 0;
	}

	protected virtual void Present(ScalePresenter presenter)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		presenter.GuardParam("presenter").NotNull();
		Tuple<EdgeDefinition, UIElementHost, RegionLine> presentVisuals = GetPresentVisuals(presenter);
		if (presentVisuals == null)
		{
			EdgeDefinition edgeDefinition = new EdgeDefinition();
			((FrameworkElement)edgeDefinition).Name = "ScaleLabel";
			edgeDefinition.Parent = "MajorLabels";
			EdgeDefinition edgeDefinition2 = edgeDefinition;
			UIElementHost uIElementHost = new UIElementHost();
			RegionLine regionLine = new RegionLine();
			presentVisuals = Tuple.Create(edgeDefinition2, uIElementHost, regionLine);
			ContentPresenter val = (ContentPresenter)(object)(uIElementHost.Child = (UIElement)new ContentPresenter());
			RegionPanel.SetRegion((UIElement)(object)val, "ScaleLabel");
			RegionPanel.SetRelativeHorizontalPosition((UIElement)(object)val, 0.5);
			RegionPanel.SetRelativeHorizontalAlignment((UIElement)(object)val, RelativeAlignment.Center);
			RegionPanel.SetLayoutOptions((UIElement)(object)val, RegionLayoutOptions.ClipLayout);
			((FrameworkElement)val).SetBinding(ContentPresenter.ContentProperty, this.CreateBinding(LabelProperty));
			((FrameworkElement)val).SetBinding(UIElement.VisibilityProperty, this.CreateBinding(LabelVisibilityProperty));
			((FrameworkElement)val).SetBinding(ContentPresenter.ContentTemplateProperty, this.CreateBinding(LabelTemplateProperty));
			((FrameworkElement)val).SetBinding(RegionPanel.RelativeOrientationProperty, this.CreateBinding(LabelOrientationProperty));
			((FrameworkElement)regionLine).SetBinding(RegionShape.StrokeProperty, this.CreateBinding(BaselineStrokeProperty));
			((FrameworkElement)regionLine).SetBinding(RegionShape.StrokeThicknessProperty, this.CreateBinding(BaselineStrokeThicknessProperty));
			presenter.LayoutDefinitions.Add(edgeDefinition2);
			presenter.RegionChildren.Add(uIElementHost);
			presenter.RegionChildren.Add(regionLine);
			SetPresentVisuals(presenter, presentVisuals);
		}
	}

	protected virtual void Clean(ScalePresenter presenter)
	{
		presenter.GuardParam("presenter").NotNull();
		Tuple<EdgeDefinition, UIElementHost, RegionLine> presentVisuals = GetPresentVisuals(presenter);
		if (presentVisuals != null)
		{
			EdgeDefinition item = presentVisuals.Item1;
			UIElementHost item2 = presentVisuals.Item2;
			RegionLine item3 = presentVisuals.Item3;
			((DependencyObject)presenter).ClearValue(PresentVisualsProperty);
			presenter.RegionChildren.Remove(item3);
			presenter.RegionChildren.Remove(item2);
			presenter.LayoutDefinitions.Remove(item);
		}
	}

	private void OnVisibilityChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Scale()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_0174: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected Obj, but got Unknown
		PresentVisualsProperty = DependencyProperty.RegisterAttached("PresentVisuals", typeof(Tuple<EdgeDefinition, UIElementHost, RegionLine>), typeof(Scale), new PropertyMetadata((object)null));
		VisibilityProperty = DependencyProperty.Register("Visibility", typeof(Visibility), typeof(Scale), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)VisibilityChangedShim));
		LabelProperty = DependencyProperty.Register("Label", typeof(object), typeof(Scale), new PropertyMetadata((object)null, (PropertyChangedCallback)LabelChangedShim));
		LabelTemplateProperty = DependencyProperty.Register("LabelTemplate", typeof(DataTemplate), typeof(Scale), new PropertyMetadata((object)null, (PropertyChangedCallback)LabelTemplateChangedShim));
		LabelOrientationProperty = DependencyProperty.Register("LabelOrientation", typeof(RelativeOrientation), typeof(Scale), new PropertyMetadata((object)RelativeOrientation.Natural, (PropertyChangedCallback)LabelOrientationChangedShim));
		LabelVisibilityProperty = DependencyProperty.Register("LabelVisibility", typeof(Visibility), typeof(Scale), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)LabelVisibilityChangedShim));
		BaselineStrokeProperty = DependencyProperty.Register("BaselineStroke", typeof(Brush), typeof(Scale), new PropertyMetadata((object)new SolidColorBrush(Colors.Black), (PropertyChangedCallback)BaselineStrokeChangedShim));
		BaselineStrokeThicknessProperty = DependencyProperty.Register("BaselineStrokeThickness", typeof(double), typeof(Scale), new PropertyMetadata((object)1.0, (PropertyChangedCallback)BaselineStrokeThicknessChangedShim));
	}

	private static void VisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_Visibility_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_Visibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(VisibilityProperty, e.OldValue);
				scale._privateBackingFieldForProperty_Visibility_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			scale.OnVisibilityChanged();
			scale.OnSubpropertyChanged();
		}
	}

	private static void LabelChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_Label_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_Label_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(LabelProperty, e.OldValue);
				scale._privateBackingFieldForProperty_Label_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			scale.OnSubpropertyChanged();
		}
	}

	private static void LabelTemplateChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_LabelTemplate_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_LabelTemplate_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(LabelTemplateProperty, e.OldValue);
				scale._privateBackingFieldForProperty_LabelTemplate_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			scale.OnSubpropertyChanged();
		}
	}

	private static void LabelOrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(LabelOrientationProperty, e.OldValue);
				scale._privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			scale.OnSubpropertyChanged();
		}
	}

	private static void LabelVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(LabelVisibilityProperty, e.OldValue);
				scale._privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			scale.OnSubpropertyChanged();
		}
	}

	private static void BaselineStrokeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_BaselineStroke_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_BaselineStroke_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(BaselineStrokeProperty, e.OldValue);
				scale._privateBackingFieldForProperty_BaselineStroke_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			e.OldValue.SafeSubpropertyChanged(scale.BaselineStrokeSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scale.BaselineStrokeSubpropertyChanged_SL, subscribe: true);
			scale.OnSubpropertyChanged();
		}
	}

	private void BaselineStrokeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void BaselineStrokeThicknessChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Scale scale = (Scale)(object)d;
		if (!scale._privateBackingFieldForProperty_BaselineStrokeThickness_RevertingDependencyPropertyChange_SL)
		{
			if (scale.IsFrozen)
			{
				scale._privateBackingFieldForProperty_BaselineStrokeThickness_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scale).SetValue(BaselineStrokeThicknessProperty, e.OldValue);
				scale._privateBackingFieldForProperty_BaselineStrokeThickness_RevertingDependencyPropertyChange_SL = false;
				scale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scale);
			}
			scale.OnSubpropertyChanged();
		}
	}

	protected virtual void OnInvalidated(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	private static Tuple<EdgeDefinition, UIElementHost, RegionLine> GetPresentVisuals(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (Tuple<EdgeDefinition, UIElementHost, RegionLine>)((DependencyObject)element).GetValue(PresentVisualsProperty);
	}

	private static void SetPresentVisuals(ScalePresenter element, Tuple<EdgeDefinition, UIElementHost, RegionLine> value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(PresentVisualsProperty, (object)value);
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	protected virtual void FreezeProperties()
	{
		BaselineStroke.SafeFreeze<Brush>();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
