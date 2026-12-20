using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public abstract class RangeScale : Scale
{
	private static IGenericMaker<Func<RangeScale, ScalePresenter, IDataMapper, bool, object>> _presentMaker;

	public static readonly DependencyProperty MajorDivisionsProperty;

	public static readonly DependencyProperty MinorDivisionsProperty;

	public static readonly DependencyProperty ScaleKindProperty;

	private bool _privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL;

	public RangeLabeledDivisions MajorDivisions
	{
		get
		{
			return (RangeLabeledDivisions)((DependencyObject)this).GetValue(MajorDivisionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MajorDivisionsProperty, (object)value);
		}
	}

	public RangeDivisions MinorDivisions
	{
		get
		{
			return (RangeDivisions)((DependencyObject)this).GetValue(MinorDivisionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinorDivisionsProperty, (object)value);
		}
	}

	public RangeScaleKind ScaleKind
	{
		get
		{
			return (RangeScaleKind)((DependencyObject)this).GetValue(ScaleKindProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleKindProperty, (object)value);
		}
	}

	protected virtual NotifyingCollection<TData> Present<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, bool isRangeEditable)
	{
		NotifyingCollection<TData> majorDivisions = MajorDivisions.GetValueOrDefault((RangeLabeledDivisions div) => div.Present(presenter, dataMapper, isRangeEditable));
		MinorDivisions.IfNotNull((RangeDivisions div) =>
		{
			div.Present(presenter, dataMapper, majorDivisions);
		});
		return majorDivisions;
	}

	protected void Present(Type dataType, ScalePresenter presenter, IDataMapper dataMapper, bool isRangeEditable)
	{
		dataType.GuardParam("dataType").NotNull();
		if (_presentMaker == null)
		{
			_presentMaker = GenericMemberUtility.CreateMethodMaker<RangeScale, ScalePresenter, IDataMapper, bool, object>(new Expression<Func<object>>[1]
			{
				() => Present<object>(null, null, null, isRangeEditable: false)
			});
		}
		Func<RangeScale, ScalePresenter, IDataMapper, bool, object> func = _presentMaker.Make(dataType);
		func(this, presenter, dataMapper, isRangeEditable);
	}

	protected override void Clean(ScalePresenter presenter)
	{
		base.Clean(presenter);
		MajorDivisions.IfNotNull((RangeLabeledDivisions div) =>
		{
			div.Clean(presenter);
		});
		MinorDivisions.IfNotNull((RangeDivisions div) =>
		{
			div.Clean(presenter);
		});
	}

	public override string ToString()
	{
		return "{0}: ScaleKind={1}".FormatWithCurrentCulture(((object)this).GetType().GetDisplayName(), ScaleKind);
	}

	private static object Present<TData>(RangeScale self, ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, bool isRangeEditable)
	{
		return self.Present(presenter, dataMapper, isRangeEditable);
	}

	private void OnMajorDivisionsChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	private void OnMinorDivisionsChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeScale()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		MajorDivisionsProperty = DependencyProperty.Register("MajorDivisions", typeof(RangeLabeledDivisions), typeof(RangeScale), new PropertyMetadata((object)new RangeLabeledDivisions().SafeFreeze(), (PropertyChangedCallback)MajorDivisionsChangedShim));
		MinorDivisionsProperty = DependencyProperty.Register("MinorDivisions", typeof(RangeDivisions), typeof(RangeScale), new PropertyMetadata((object)new RangeDivisions().SafeFreeze(), (PropertyChangedCallback)MinorDivisionsChangedShim));
		ScaleKindProperty = DependencyProperty.Register("ScaleKind", typeof(RangeScaleKind), typeof(RangeScale), new PropertyMetadata((object)RangeScaleKind.Linear, (PropertyChangedCallback)ScaleKindChangedShim));
	}

	private static void MajorDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScale rangeScale = (RangeScale)(object)d;
		if (!rangeScale._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScale.IsFrozen)
			{
				rangeScale._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScale).SetValue(MajorDivisionsProperty, e.OldValue);
				rangeScale._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL = false;
				rangeScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScale);
			}
			e.OldValue.SafeSubpropertyChanged(rangeScale.MajorDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(rangeScale.MajorDivisionsSubpropertyChanged_SL, subscribe: true);
			rangeScale.OnMajorDivisionsChanged();
			rangeScale.OnSubpropertyChanged();
		}
	}

	private void MajorDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnMajorDivisionsChanged();
		OnSubpropertyChanged();
	}

	private static void MinorDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScale rangeScale = (RangeScale)(object)d;
		if (!rangeScale._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScale.IsFrozen)
			{
				rangeScale._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScale).SetValue(MinorDivisionsProperty, e.OldValue);
				rangeScale._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL = false;
				rangeScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScale);
			}
			e.OldValue.SafeSubpropertyChanged(rangeScale.MinorDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(rangeScale.MinorDivisionsSubpropertyChanged_SL, subscribe: true);
			rangeScale.OnMinorDivisionsChanged();
			rangeScale.OnSubpropertyChanged();
		}
	}

	private void MinorDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnMinorDivisionsChanged();
		OnSubpropertyChanged();
	}

	protected virtual void OnScaleKindChanged(RangeScaleKind oldValue, RangeScaleKind newValue)
	{
	}

	private static void ScaleKindChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeScale rangeScale = (RangeScale)(object)d;
		if (!rangeScale._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL)
		{
			if (rangeScale.IsFrozen)
			{
				rangeScale._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScale).SetValue(ScaleKindProperty, e.OldValue);
				rangeScale._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL = false;
				rangeScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeScale);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<RangeScaleKind>(newValue))
			{
				rangeScale._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeScale).SetValue(ScaleKindProperty, e.OldValue);
				rangeScale._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'ScaleKind'.", newValue);
			}
			rangeScale.OnScaleKindChanged((RangeScaleKind)e.OldValue, (RangeScaleKind)e.NewValue);
			rangeScale.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		MajorDivisions.SafeFreeze();
		MinorDivisions.SafeFreeze();
	}
}
