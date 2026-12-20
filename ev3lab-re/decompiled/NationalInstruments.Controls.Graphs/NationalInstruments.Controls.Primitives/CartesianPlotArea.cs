using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class CartesianPlotArea : PlotArea
{
	public static readonly DependencyProperty PhosphorColorRampProperty;

	private RenderArea _privateBackingFieldForProperty_AboveRenderAreaValue;

	private RenderArea _privateBackingFieldForProperty_BelowRenderAreaValue;

	private DataPlotArea _privateBackingFieldForProperty_DataPlotAreaValue;

	[Category("Graph")]
	public ColorRamp PhosphorColorRamp
	{
		get
		{
			return (ColorRamp)((DependencyObject)this).GetValue(PhosphorColorRampProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PhosphorColorRampProperty, (object)value);
		}
	}

	private RenderArea AboveRenderAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_AboveRenderAreaValue, null))
			{
				AboveRenderAreaValue = new CartesianRenderArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_AboveRenderAreaValue;
		}
		set
		{
			if (!EqualityComparer<RenderArea>.Default.Equals(_privateBackingFieldForProperty_AboveRenderAreaValue, value))
			{
				_privateBackingFieldForProperty_AboveRenderAreaValue = value;
			}
		}
	}

	private RenderArea BelowRenderAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_BelowRenderAreaValue, null))
			{
				BelowRenderAreaValue = new CartesianRenderArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_BelowRenderAreaValue;
		}
		set
		{
			if (!EqualityComparer<RenderArea>.Default.Equals(_privateBackingFieldForProperty_BelowRenderAreaValue, value))
			{
				_privateBackingFieldForProperty_BelowRenderAreaValue = value;
			}
		}
	}

	private DataPlotArea DataPlotAreaValue
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DataPlotAreaValue, null))
			{
				DataPlotAreaValue = new CartesianDataPlotArea((Control)(object)this);
			}
			return _privateBackingFieldForProperty_DataPlotAreaValue;
		}
		set
		{
			if (!EqualityComparer<DataPlotArea>.Default.Equals(_privateBackingFieldForProperty_DataPlotAreaValue, value))
			{
				_privateBackingFieldForProperty_DataPlotAreaValue = value;
			}
		}
	}

	protected override RenderArea AboveRenderArea => AboveRenderAreaValue;

	protected override RenderArea BelowRenderArea => BelowRenderAreaValue;

	protected override DataPlotArea DataPlotArea => DataPlotAreaValue;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CartesianPlotArea()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		PhosphorColorRampProperty = DependencyProperty.Register("PhosphorColorRamp", typeof(ColorRamp), typeof(CartesianPlotArea), new PropertyMetadata((object)null, (PropertyChangedCallback)PhosphorColorRampChangedShim));
	}

	public CartesianPlotArea()
	{
		base.DefaultStyleKey = typeof(CartesianPlotArea);
	}

	private static void PhosphorColorRampChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CartesianPlotArea cartesianPlotArea = (CartesianPlotArea)(object)d;
		object objA = ((DependencyObject)cartesianPlotArea).ReadLocalValue(PhosphorColorRampProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(cartesianPlotArea.PhosphorColorRampSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(cartesianPlotArea.PhosphorColorRampSubpropertyChanged_SL, subscribe: true);
		cartesianPlotArea.OnPhosphorColorRampChanged();
	}

	private void PhosphorColorRampSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnPhosphorColorRampChanged();
	}

	private void OnPhosphorColorRampChanged()
	{
		DataPlotArea.IfNotNull((DataPlotArea dataArea) =>
		{
			dataArea.PhosphorColorRamp = PhosphorColorRamp;
		});
	}
}
