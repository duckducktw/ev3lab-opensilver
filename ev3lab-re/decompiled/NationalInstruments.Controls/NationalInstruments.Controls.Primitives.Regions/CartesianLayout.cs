using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class CartesianLayout : RegionLayout
{
	public static readonly DependencyProperty LayoutModeProperty;

	public static readonly DependencyProperty AspectRatioProperty;

	private bool _privateBackingFieldForProperty_LayoutMode_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL;

	public CartesianLayoutMode LayoutMode
	{
		get
		{
			return (CartesianLayoutMode)((DependencyObject)this).GetValue(LayoutModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LayoutModeProperty, (object)value);
		}
	}

	public double AspectRatio
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(AspectRatioProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AspectRatioProperty, (object)value);
		}
	}

	public override RegionGeometry CreateRootGeometry(IRegionLayoutSettingsProvider layoutSettings)
	{
		return new CartesianGeometry(layoutSettings, LayoutMode, AspectRatio);
	}

	private static bool AspectRatioValidate(object value)
	{
		double num = value.AssertType<double>(new string[0]);
		if (!double.IsNaN(num))
		{
			return num > 0.0;
		}
		return true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CartesianLayout()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		LayoutModeProperty = DependencyProperty.Register("LayoutMode", typeof(CartesianLayoutMode), typeof(CartesianLayout), new PropertyMetadata((object)CartesianLayoutMode.Normal, (PropertyChangedCallback)LayoutModeChangedShim));
		AspectRatioProperty = DependencyProperty.Register("AspectRatio", typeof(double), typeof(CartesianLayout), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)AspectRatioChangedShim));
	}

	private static void LayoutModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CartesianLayout cartesianLayout = (CartesianLayout)(object)d;
		if (!cartesianLayout._privateBackingFieldForProperty_LayoutMode_RevertingDependencyPropertyChange_SL)
		{
			if (cartesianLayout.IsFrozen)
			{
				cartesianLayout._privateBackingFieldForProperty_LayoutMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cartesianLayout).SetValue(LayoutModeProperty, e.OldValue);
				cartesianLayout._privateBackingFieldForProperty_LayoutMode_RevertingDependencyPropertyChange_SL = false;
				cartesianLayout.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", cartesianLayout);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<CartesianLayoutMode>(newValue))
			{
				cartesianLayout._privateBackingFieldForProperty_LayoutMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cartesianLayout).SetValue(LayoutModeProperty, e.OldValue);
				cartesianLayout._privateBackingFieldForProperty_LayoutMode_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'LayoutMode'.", newValue);
			}
			cartesianLayout.OnSubpropertyChanged();
		}
	}

	private static void AspectRatioChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CartesianLayout cartesianLayout = (CartesianLayout)(object)d;
		if (!cartesianLayout._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL)
		{
			if (cartesianLayout.IsFrozen)
			{
				cartesianLayout._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cartesianLayout).SetValue(AspectRatioProperty, e.OldValue);
				cartesianLayout._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL = false;
				cartesianLayout.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", cartesianLayout);
			}
			object newValue = e.NewValue;
			if (!AspectRatioValidate(newValue))
			{
				cartesianLayout._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)cartesianLayout).SetValue(AspectRatioProperty, e.OldValue);
				cartesianLayout._privateBackingFieldForProperty_AspectRatio_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'AspectRatio'.", newValue);
			}
			cartesianLayout.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
