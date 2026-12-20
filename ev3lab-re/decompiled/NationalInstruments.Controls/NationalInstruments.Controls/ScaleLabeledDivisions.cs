using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class ScaleLabeledDivisions : ScaleDivisions
{
	public static readonly DependencyProperty LabelOrientationProperty;

	public static readonly DependencyProperty LabelVisibilityProperty;

	public static readonly DependencyProperty LabelBrushProperty;

	public static readonly DependencyProperty LabelPresenterProperty;

	private bool _privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelPresenter_RevertingDependencyPropertyChange_SL;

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

	public Brush LabelBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(LabelBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelBrushProperty, (object)value);
		}
	}

	public ValuePresenter LabelPresenter
	{
		get
		{
			return (ValuePresenter)((DependencyObject)this).GetValue(LabelPresenterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelPresenterProperty, (object)value);
		}
	}

	public virtual void SetLabelBindings(UIElement label, ScalePresenter presenter)
	{
		label.GuardParam<UIElement>("label").NotNull();
		BindingOperations.SetBinding((DependencyObject)(object)label, UIElement.VisibilityProperty, (BindingBase)(object)GetBinding(LabelVisibilityProperty.GetName(typeof(ScaleLabeledDivisions))));
		BindingOperations.SetBinding((DependencyObject)(object)label, RegionPanel.RelativeOrientationProperty, (BindingBase)(object)GetBinding(LabelOrientationProperty.GetName(typeof(ScaleLabeledDivisions))));
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ScaleLabeledDivisions()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		LabelOrientationProperty = DependencyProperty.Register("LabelOrientation", typeof(RelativeOrientation), typeof(ScaleLabeledDivisions), new PropertyMetadata((object)RelativeOrientation.None, (PropertyChangedCallback)LabelOrientationChangedShim));
		LabelVisibilityProperty = DependencyProperty.Register("LabelVisibility", typeof(Visibility), typeof(ScaleLabeledDivisions), new PropertyMetadata((object)(Visibility)0, (PropertyChangedCallback)LabelVisibilityChangedShim));
		LabelBrushProperty = DependencyProperty.Register("LabelBrush", typeof(Brush), typeof(ScaleLabeledDivisions), new PropertyMetadata((object)null, (PropertyChangedCallback)LabelBrushChangedShim));
		LabelPresenterProperty = DependencyProperty.Register("LabelPresenter", typeof(ValuePresenter), typeof(ScaleLabeledDivisions), new PropertyMetadata((object)null, (PropertyChangedCallback)LabelPresenterChangedShim));
	}

	private static void LabelOrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleLabeledDivisions scaleLabeledDivisions = (ScaleLabeledDivisions)(object)d;
		if (!scaleLabeledDivisions._privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL)
		{
			if (scaleLabeledDivisions.IsFrozen)
			{
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleLabeledDivisions).SetValue(LabelOrientationProperty, e.OldValue);
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelOrientation_RevertingDependencyPropertyChange_SL = false;
				scaleLabeledDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleLabeledDivisions);
			}
			scaleLabeledDivisions.OnSubpropertyChanged();
		}
	}

	private static void LabelVisibilityChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleLabeledDivisions scaleLabeledDivisions = (ScaleLabeledDivisions)(object)d;
		if (!scaleLabeledDivisions._privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL)
		{
			if (scaleLabeledDivisions.IsFrozen)
			{
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleLabeledDivisions).SetValue(LabelVisibilityProperty, e.OldValue);
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelVisibility_RevertingDependencyPropertyChange_SL = false;
				scaleLabeledDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleLabeledDivisions);
			}
			scaleLabeledDivisions.OnSubpropertyChanged();
		}
	}

	private static void LabelBrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleLabeledDivisions scaleLabeledDivisions = (ScaleLabeledDivisions)(object)d;
		if (!scaleLabeledDivisions._privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL)
		{
			if (scaleLabeledDivisions.IsFrozen)
			{
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleLabeledDivisions).SetValue(LabelBrushProperty, e.OldValue);
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL = false;
				scaleLabeledDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleLabeledDivisions);
			}
			e.OldValue.SafeSubpropertyChanged(scaleLabeledDivisions.LabelBrushSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleLabeledDivisions.LabelBrushSubpropertyChanged_SL, subscribe: true);
			scaleLabeledDivisions.OnSubpropertyChanged();
		}
	}

	private void LabelBrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void LabelPresenterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleLabeledDivisions scaleLabeledDivisions = (ScaleLabeledDivisions)(object)d;
		if (!scaleLabeledDivisions._privateBackingFieldForProperty_LabelPresenter_RevertingDependencyPropertyChange_SL)
		{
			if (scaleLabeledDivisions.IsFrozen)
			{
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelPresenter_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleLabeledDivisions).SetValue(LabelPresenterProperty, e.OldValue);
				scaleLabeledDivisions._privateBackingFieldForProperty_LabelPresenter_RevertingDependencyPropertyChange_SL = false;
				scaleLabeledDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleLabeledDivisions);
			}
			e.OldValue.SafeSubpropertyChanged(scaleLabeledDivisions.LabelPresenterSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleLabeledDivisions.LabelPresenterSubpropertyChanged_SL, subscribe: true);
			scaleLabeledDivisions.OnSubpropertyChanged();
		}
	}

	private void LabelPresenterSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		LabelBrush.SafeFreeze<Brush>();
		LabelPresenter.SafeFreeze();
	}
}
