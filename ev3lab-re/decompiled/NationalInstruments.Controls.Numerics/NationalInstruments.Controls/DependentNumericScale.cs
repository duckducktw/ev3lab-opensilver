using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class DependentNumericScale : Scale
{
	public static readonly DependencyProperty MajorDivisionsProperty;

	public static readonly DependencyProperty MinorDivisionsProperty;

	public static readonly DependencyProperty MapProperty;

	public static readonly DependencyProperty LabelBrushProperty;

	private bool _privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Map_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL;

	private static readonly IGenericMaker<Func<object, ScaleToScaleMap, IDataMapper>> _dataMapperGetter;

	private static readonly IGenericMaker<Func<DependentNumericScale, ScalePresenter, object>> _presentMaker;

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

	public ScaleToScaleMap Map
	{
		get
		{
			return (ScaleToScaleMap)((DependencyObject)this).GetValue(MapProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MapProperty, (object)value);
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

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static DependentNumericScale()
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		_dataMapperGetter = GenericMemberUtility.CreateMethodMaker<object, ScaleToScaleMap, IDataMapper>(new Expression<Func<IDataMapper>>[1]
		{
			() => GetDataMapper<object>(null, null)
		});
		_presentMaker = GenericMemberUtility.CreateMethodMaker<DependentNumericScale, ScalePresenter, object>(new Expression<Func<object>>[1]
		{
			() => Present<object>(null, null)
		});
		MajorDivisionsProperty = DependencyProperty.Register("MajorDivisions", typeof(RangeLabeledDivisions), typeof(DependentNumericScale), new PropertyMetadata((object)new RangeLabeledDivisions().SafeFreeze(), (PropertyChangedCallback)MajorDivisionsChangedShim));
		MinorDivisionsProperty = DependencyProperty.Register("MinorDivisions", typeof(RangeDivisions), typeof(DependentNumericScale), new PropertyMetadata((object)new RangeDivisions().SafeFreeze(), (PropertyChangedCallback)MinorDivisionsChangedShim));
		MapProperty = DependencyProperty.Register("Map", typeof(ScaleToScaleMap), typeof(DependentNumericScale), new PropertyMetadata((object)ScaleToScaleMap.CreateConstantFactor("1"), (PropertyChangedCallback)MapChangedShim));
		LabelBrushProperty = DependencyProperty.Register("LabelBrush", typeof(Brush), typeof(DependentNumericScale), new PropertyMetadata((object)null, (PropertyChangedCallback)LabelBrushChangedShim));
	}

	protected virtual void OnMajorDivisionsChanged(RangeLabeledDivisions oldValue, RangeLabeledDivisions newValue)
	{
	}

	private static void MajorDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DependentNumericScale dependentNumericScale = (DependentNumericScale)(object)d;
		if (!dependentNumericScale._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (dependentNumericScale.IsFrozen)
			{
				dependentNumericScale._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)dependentNumericScale).SetValue(MajorDivisionsProperty, e.OldValue);
				dependentNumericScale._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL = false;
				dependentNumericScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", dependentNumericScale);
			}
			e.OldValue.SafeSubpropertyChanged(dependentNumericScale.MajorDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(dependentNumericScale.MajorDivisionsSubpropertyChanged_SL, subscribe: true);
			dependentNumericScale.OnMajorDivisionsChanged((RangeLabeledDivisions)e.OldValue, (RangeLabeledDivisions)e.NewValue);
			dependentNumericScale.OnSubpropertyChanged();
		}
	}

	private void MajorDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		RangeLabeledDivisions majorDivisions = MajorDivisions;
		OnMajorDivisionsChanged(majorDivisions, majorDivisions);
		OnSubpropertyChanged();
	}

	protected virtual void OnMinorDivisionsChanged(RangeDivisions oldValue, RangeDivisions newValue)
	{
	}

	private static void MinorDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DependentNumericScale dependentNumericScale = (DependentNumericScale)(object)d;
		if (!dependentNumericScale._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (dependentNumericScale.IsFrozen)
			{
				dependentNumericScale._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)dependentNumericScale).SetValue(MinorDivisionsProperty, e.OldValue);
				dependentNumericScale._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL = false;
				dependentNumericScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", dependentNumericScale);
			}
			e.OldValue.SafeSubpropertyChanged(dependentNumericScale.MinorDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(dependentNumericScale.MinorDivisionsSubpropertyChanged_SL, subscribe: true);
			dependentNumericScale.OnMinorDivisionsChanged((RangeDivisions)e.OldValue, (RangeDivisions)e.NewValue);
			dependentNumericScale.OnSubpropertyChanged();
		}
	}

	private void MinorDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		RangeDivisions minorDivisions = MinorDivisions;
		OnMinorDivisionsChanged(minorDivisions, minorDivisions);
		OnSubpropertyChanged();
	}

	private static void MapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DependentNumericScale dependentNumericScale = (DependentNumericScale)(object)d;
		if (!dependentNumericScale._privateBackingFieldForProperty_Map_RevertingDependencyPropertyChange_SL)
		{
			if (dependentNumericScale.IsFrozen)
			{
				dependentNumericScale._privateBackingFieldForProperty_Map_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)dependentNumericScale).SetValue(MapProperty, e.OldValue);
				dependentNumericScale._privateBackingFieldForProperty_Map_RevertingDependencyPropertyChange_SL = false;
				dependentNumericScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", dependentNumericScale);
			}
			dependentNumericScale.OnMapChanged();
			dependentNumericScale.OnSubpropertyChanged();
		}
	}

	private static void LabelBrushChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DependentNumericScale dependentNumericScale = (DependentNumericScale)(object)d;
		if (!dependentNumericScale._privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL)
		{
			if (dependentNumericScale.IsFrozen)
			{
				dependentNumericScale._privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)dependentNumericScale).SetValue(LabelBrushProperty, e.OldValue);
				dependentNumericScale._privateBackingFieldForProperty_LabelBrush_RevertingDependencyPropertyChange_SL = false;
				dependentNumericScale.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", dependentNumericScale);
			}
			e.OldValue.SafeSubpropertyChanged(dependentNumericScale.LabelBrushSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(dependentNumericScale.LabelBrushSubpropertyChanged_SL, subscribe: true);
			dependentNumericScale.OnSubpropertyChanged();
		}
	}

	private void LabelBrushSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		MajorDivisions.SafeFreeze();
		MinorDivisions.SafeFreeze();
		LabelBrush.SafeFreeze<Brush>();
	}

	public override IDataMapper GetDataMapper(object context)
	{
		context.GuardParam("context").NotNull();
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(INumericPointerControl<, >), context.GetType());
		Type type = assignedTypeArguments[0].Assignments[0];
		Func<object, ScaleToScaleMap, IDataMapper> func = _dataMapperGetter.Make(type);
		return func(context, Map);
	}

	protected override bool IsVisible(ScalePresenter presenter)
	{
		if (!base.IsVisible(presenter))
		{
			return false;
		}
		RelativeLocation presenterLocation = NumericPointerScale.GetPresenterLocation((UIElement)(object)presenter);
		RelativeLocation primaryLocation = NumericPointerScale.GetPrimaryLocation(presenter);
		RelativeLocation relativeLocation = primaryLocation ^ RelativeLocation.NearAndFar;
		if (relativeLocation != RelativeLocation.NearAndFar)
		{
			return relativeLocation.HasFlag(presenterLocation);
		}
		return false;
	}

	protected override void Present(ScalePresenter presenter)
	{
		base.Present(presenter);
		IRange range = NumericPointerScale.GetRange(presenter);
		presenter.GuardParam("presenter").Satisfies(range != null, "Scale presenter not initialized to display a " + typeof(NumericPointerScale).Name, new object[0]);
		Func<DependentNumericScale, ScalePresenter, object> func = _presentMaker.Make(range.DataType);
		func(this, presenter);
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

	protected void OnMapChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	private static IDataMapper GetDataMapper<TData>(object ownerControl, ScaleToScaleMap map)
	{
		INumericPointerControl<TData, TData> numericPointerControl = (INumericPointerControl<TData, TData>)ownerControl;
		IDataMapper dataMapper = numericPointerControl.Scale.GetDataMapper(numericPointerControl);
		IRangeDataMapper<TData> primaryMapper = Proxy.UnwrapTo<IRangeDataMapper<TData>>(dataMapper);
		IRangeDataMapper<TData> value = map.CreateDependentMapper(primaryMapper, isPrimaryInverted: false);
		return Proxy.Create(value);
	}

	private static object Present<TData>(DependentNumericScale scale, ScalePresenter presenter)
	{
		Control context = presenter.Owner ?? NumericPointerScale.GetParentControl((UIElement)(object)presenter);
		bool isRangeEditable = NumericPointerScale.GetIsRangeEditable(presenter);
		IRangeDataMapper<TData> dataMapper = Proxy.UnwrapTo<IRangeDataMapper<TData>>(scale.GetDataMapper(context));
		NotifyingCollection<TData> subdivisions = scale.MajorDivisions.GetValueOrDefault((RangeLabeledDivisions div) => div.Present(presenter, dataMapper, isRangeEditable));
		scale.MinorDivisions.IfNotNull((RangeDivisions div) =>
		{
			div.Present(presenter, dataMapper, subdivisions);
		});
		return null;
	}
}
