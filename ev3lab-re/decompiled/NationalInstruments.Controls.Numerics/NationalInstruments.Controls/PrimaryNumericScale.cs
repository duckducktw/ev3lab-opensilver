using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class PrimaryNumericScale : NumericScale
{
	public static readonly DependencyProperty DependentScaleProperty;

	private bool _privateBackingFieldForProperty_DependentScale_RevertingDependencyPropertyChange_SL;

	private static readonly DependencyProperty[] _presenterDependencyProperties;

	public DependentNumericScale DependentScale
	{
		get
		{
			return (DependentNumericScale)((DependencyObject)this).GetValue(DependentScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DependentScaleProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PrimaryNumericScale()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		_presenterDependencyProperties = new DependencyProperty[4]
		{
			NumericPointerScale.PrimaryLocationProperty,
			NumericPointerScale.RangeProperty,
			NumericPointerScale.IsRangeEditableProperty,
			ScalePresenter.ScaleProperty
		};
		DependentScaleProperty = DependencyProperty.Register("DependentScale", typeof(DependentNumericScale), typeof(PrimaryNumericScale), new PropertyMetadata((object)null, (PropertyChangedCallback)DependentScaleChangedShim));
	}

	protected virtual void OnDependentScaleChanged(DependentNumericScale oldValue, DependentNumericScale newValue)
	{
	}

	private static void DependentScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PrimaryNumericScale primaryNumericScale = (PrimaryNumericScale)(object)d;
		if (!primaryNumericScale._privateBackingFieldForProperty_DependentScale_RevertingDependencyPropertyChange_SL)
		{
			if (primaryNumericScale.IsFrozen)
			{
				primaryNumericScale._privateBackingFieldForProperty_DependentScale_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)primaryNumericScale).SetValue(DependentScaleProperty, e.OldValue);
				primaryNumericScale._privateBackingFieldForProperty_DependentScale_RevertingDependencyPropertyChange_SL = false;
				primaryNumericScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", primaryNumericScale);
			}
			e.OldValue.SafeSubpropertyChanged(primaryNumericScale.DependentScaleSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(primaryNumericScale.DependentScaleSubpropertyChanged_SL, subscribe: true);
			primaryNumericScale.OnDependentScaleChanged((DependentNumericScale)e.OldValue, (DependentNumericScale)e.NewValue);
			primaryNumericScale.OnSubpropertyChanged();
		}
	}

	private void DependentScaleSubpropertyChanged_SL(object sender, EventArgs e)
	{
		DependentNumericScale dependentScale = DependentScale;
		OnDependentScaleChanged(dependentScale, dependentScale);
		OnSubpropertyChanged();
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		DependentScale.SafeFreeze();
	}

	protected override bool IsVisible(ScalePresenter presenter)
	{
		if (!base.IsVisible(presenter))
		{
			return NumericPointerScale.GetPresenterLocation((UIElement)(object)presenter) == RelativeLocation.None;
		}
		return true;
	}

	protected override void Present(ScalePresenter presenter)
	{
		if (NumericPointerScale.GetPresenterLocation((UIElement)(object)presenter) == RelativeLocation.None)
		{
			if (presenter.RegionChildren.Count == 0)
			{
				CreateChildScalePresenters(presenter);
			}
			{
				foreach (ScalePresenter regionChild in presenter.RegionChildren)
				{
					Present(regionChild);
				}
				return;
			}
		}
		if (base.IsVisible(presenter))
		{
			base.Present(presenter);
		}
		else
		{
			base.Clean(presenter);
		}
		((IScale)DependentScale)?.Present(presenter);
	}

	protected override void Clean(ScalePresenter presenter)
	{
		presenter.GuardParam("presenter").NotNull();
		if (NumericPointerScale.GetPresenterLocation((UIElement)(object)presenter) == RelativeLocation.None)
		{
			foreach (ScalePresenter regionChild in presenter.RegionChildren)
			{
				Clean(regionChild);
			}
			presenter.RegionChildren.Clear();
			presenter.LayoutDefinitions.Clear();
		}
		else
		{
			base.Clean(presenter);
			((IScale)DependentScale)?.Clean(presenter);
		}
	}

	private static void CreateChildScalePresenters(ScalePresenter presenter)
	{
		Control val = presenter.Owner ?? NumericPointerScale.GetParentControl((UIElement)(object)presenter);
		ScalePresenter scalePresenter = new ScalePresenter();
		scalePresenter.Owner = val;
		ScalePresenter scalePresenter2 = scalePresenter;
		ScalePresenter scalePresenter3 = new ScalePresenter();
		scalePresenter3.Owner = val;
		ScalePresenter scalePresenter4 = scalePresenter3;
		RegionPanel.SetRegion((UIElement)(object)scalePresenter2, "PrimaryScale");
		RegionPanel.SetRegion((UIElement)(object)scalePresenter4, "DependentScale");
		NumericPointerScale.SetPresenterLocation((UIElement)(object)scalePresenter2, RelativeLocation.Near);
		NumericPointerScale.SetPresenterLocation((UIElement)(object)scalePresenter4, RelativeLocation.Far);
		EdgeDefinition edgeDefinition = new EdgeDefinition();
		((FrameworkElement)edgeDefinition).Name = "PrimaryScale";
		edgeDefinition.Parent = "DependentScale";
		EdgeDefinition item = edgeDefinition;
		EdgeDefinition edgeDefinition2 = new EdgeDefinition();
		((FrameworkElement)edgeDefinition2).Name = "DependentScale";
		EdgeDefinition item2 = edgeDefinition2;
		presenter.LayoutDefinitions.Add(item);
		presenter.LayoutDefinitions.Add(item2);
		presenter.RegionChildren.Add(scalePresenter4);
		presenter.RegionChildren.Add(scalePresenter2);
		BindIsRangeEditable(scalePresenter2, val);
		NumericPointerScale.SetIsRangeEditable(scalePresenter4, value: false);
		DependencyProperty[] presenterDependencyProperties = _presenterDependencyProperties;
		foreach (DependencyProperty val2 in presenterDependencyProperties)
		{
			BindingExpression bindingExpression = ((FrameworkElement)presenter).GetBindingExpression(val2);
			if (bindingExpression != null)
			{
				Binding parentBinding = bindingExpression.ParentBinding;
				PropertyPath path = parentBinding.Path;
				IValueConverter converter = parentBinding.Converter;
				Binding val3 = val.CreateBinding(path.Path, converter);
				((FrameworkElement)scalePresenter2).SetBinding(val2, val3);
				((FrameworkElement)scalePresenter4).SetBinding(val2, val3);
			}
		}
	}

	private static void BindIsRangeEditable(ScalePresenter primaryPresenter, Control owner)
	{
		MatchedValueConverter matchedValueConverter = new MatchedValueConverter();
		matchedValueConverter.ValueMatcher = new EnumFlagMatcher();
		matchedValueConverter.DefaultResult = false;
		MatchedValueConverter matchedValueConverter2 = matchedValueConverter;
		MatchPair matchPair = new MatchPair();
		matchPair.Value = NumericPointerInteractionModes.EditRange;
		matchPair.Result = true;
		MatchPair item = matchPair;
		matchedValueConverter2.Matches.Add(item);
		Binding val = owner.CreateBinding("InteractionMode", (IValueConverter)(object)matchedValueConverter2);
		((FrameworkElement)primaryPresenter).SetBinding(NumericPointerScale.IsRangeEditableProperty, val);
	}
}
