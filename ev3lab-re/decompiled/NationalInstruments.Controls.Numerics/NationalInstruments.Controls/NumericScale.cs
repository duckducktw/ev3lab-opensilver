using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class NumericScale : RangeScale, INumericScale, IScale
{
	private static readonly DependencyProperty DataMapperProxyProperty;

	private static readonly DependencyProperty ScaleKindListenerProperty;

	private static readonly DependencyProperty MajorDivisionValuesProperty;

	private static readonly IGenericMaker<Func<Control, IDataMapper, IDataMapper>> _updateDataMapperProxyMaker;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericScale()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		_updateDataMapperProxyMaker = GenericMemberUtility.CreateMethodMaker<Control, IDataMapper, IDataMapper>(new Expression<Func<IDataMapper>>[1]
		{
			() => UpdateDataMapperProxy<object, object, Slider<object>>(null, null)
		});
		DataMapperProxyProperty = DependencyProperty.RegisterAttached("DataMapperProxy", typeof(IDataMapper), typeof(NumericScale), new PropertyMetadata((object)null));
		ScaleKindListenerProperty = DependencyProperty.RegisterAttached("ScaleKindListener", typeof(RangeScaleKind), typeof(NumericScale), new PropertyMetadata((object)null, (PropertyChangedCallback)ScaleKindListenerChanged));
		MajorDivisionValuesProperty = DependencyProperty.RegisterAttached("MajorDivisionValues", typeof(IList), typeof(NumericScale), new PropertyMetadata((object)null));
	}

	private static IDataMapper GetDataMapperProxy(Control element)
	{
		element.GuardParam<Control>("element").NotNull();
		return (IDataMapper)((DependencyObject)element).GetValue(DataMapperProxyProperty);
	}

	private static void SetDataMapperProxy(Control element, IDataMapper value)
	{
		element.GuardParam<Control>("element").NotNull();
		((DependencyObject)element).SetValue(DataMapperProxyProperty, (object)value);
	}

	private static RangeScaleKind GetScaleKindListener(Control element)
	{
		element.GuardParam<Control>("element").NotNull();
		return (RangeScaleKind)((DependencyObject)element).GetValue(ScaleKindListenerProperty);
	}

	private static void SetScaleKindListener(Control element, RangeScaleKind value)
	{
		element.GuardParam<Control>("element").NotNull();
		((DependencyObject)element).SetValue(ScaleKindListenerProperty, (object)value);
	}

	private static IList GetMajorDivisionValues(Control element)
	{
		element.GuardParam<Control>("element").NotNull();
		return (IList)((DependencyObject)element).GetValue(MajorDivisionValuesProperty);
	}

	private static void SetMajorDivisionValues(Control element, IList value)
	{
		element.GuardParam<Control>("element").NotNull();
		((DependencyObject)element).SetValue(MajorDivisionValuesProperty, (object)value);
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}

	public override IDataMapper GetDataMapper(object context)
	{
		Control value = context.GuardParam("context").NotNull().Is<Control>()
			.Value;
		return GetDataMapperProxy(value) ?? UpdateDataMapperProxy(value, null);
	}

	protected override bool IsVisible(ScalePresenter presenter)
	{
		if (!base.IsVisible(presenter))
		{
			return false;
		}
		RelativeLocation presenterLocation = NumericPointerScale.GetPresenterLocation((UIElement)(object)presenter);
		RelativeLocation primaryLocation = NumericPointerScale.GetPrimaryLocation(presenter);
		return primaryLocation.HasFlag(presenterLocation);
	}

	protected override void Present(ScalePresenter presenter)
	{
		base.Present(presenter);
		IRange range = NumericPointerScale.GetRange(presenter);
		presenter.GuardParam("presenter").Satisfies(range != null, "Scale presenter not initialized to display a " + typeof(NumericPointerScale).Name, new object[0]);
		Control context = presenter.Owner ?? NumericPointerScale.GetParentControl((UIElement)(object)presenter);
		bool isRangeEditable = NumericPointerScale.GetIsRangeEditable(presenter);
		IDataMapper dataMapper = GetDataMapper(context);
		IDataMapper dataMapper2 = Proxy.Unwrap(dataMapper);
		Present(range.DataType, presenter, dataMapper2, isRangeEditable);
	}

	protected override NotifyingCollection<TData> Present<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, bool isRangeEditable)
	{
		NotifyingCollection<TData> notifyingCollection = base.Present(presenter, dataMapper, isRangeEditable);
		Control element = presenter.Owner ?? NumericPointerScale.GetParentControl((UIElement)(object)presenter);
		SetMajorDivisionValues(element, notifyingCollection);
		return notifyingCollection;
	}

	protected virtual void OnDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		OnInvalidated(EventArgs.Empty);
	}

	public void CleanScale(object context)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		IDataMapper dataMapper = GetDataMapper(context);
		dataMapper.DataMapperChanged -= OnDataMapperChanged;
		FrameworkElement val = (FrameworkElement)context;
		((DependencyObject)val).ClearValue(DataMapperProxyProperty);
		((DependencyObject)val).ClearValue(ScaleKindListenerProperty);
	}

	public IList<TData> GetDivisions<TData>(object context)
	{
		Control value = context.GuardParam("context").NotNull().Is<Control>()
			.Value;
		IRangeDataMapper<TData> mapper = Proxy.UnwrapTo<IRangeDataMapper<TData>>(GetDataMapper(context));
		IList<TData> list = ((IList<TData>)GetMajorDivisionValues(value)) ?? MajorDivisions.Mode.GetDivisions(mapper, 2);
		IList<TData> subdivisions = MinorDivisions.Mode.GetSubdivisions(mapper, list);
		IOpComparison<TData> comparer = Default<TData>.Comparer;
		List<TData> list2 = new List<TData>();
		list2.AddRange(list);
		list2.AddRange(subdivisions);
		list2.Sort(comparer.Compare);
		return list2;
	}

	private static IDataMapper UpdateDataMapperProxy(Control owner, IDataMapper dataMapperProxy)
	{
		Type type = ((object)owner).GetType();
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(INumericPointerControl<, >), type);
		owner.GuardParam<Control>("context").Satisfies(assignedTypeArguments.Count > 0, "Owning control does not implement INumericPointerControl interface.", new object[0]);
		ReadOnlyCollection<Type> assignments = assignedTypeArguments[0].Assignments;
		Func<Control, IDataMapper, IDataMapper> func = _updateDataMapperProxyMaker.Make(assignments[0], assignments[1], type);
		return func(owner, dataMapperProxy);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Data mapper is owned by scale.")]
	private static IDataMapper UpdateDataMapperProxy<TValue, TOffset, TOwner>(TOwner owner, IDataMapperProxy<TValue> dataMapperProxy) where TOwner : INumericPointerControl<TValue, TOffset>
	{
		NumericScale numericScale = owner.Scale.AssertType<NumericScale>(new string[0]);
		IRangeDataMapper<TValue> rangeDataMapper = numericScale.ScaleKind.CreateDataMapper<TValue>();
		rangeDataMapper.Range = owner.Range;
		if (dataMapperProxy == null)
		{
			Control val = owner.AssertType<Control>(new string[0]);
			dataMapperProxy = Proxy.Create(rangeDataMapper);
			dataMapperProxy.DataMapperChanged += numericScale.OnDataMapperChanged;
			SetDataMapperProxy(val, dataMapperProxy);
			((FrameworkElement)val).SetBinding(ScaleKindListenerProperty, numericScale.CreateBinding(RangeScale.ScaleKindProperty));
		}
		else
		{
			dataMapperProxy.Update(rangeDataMapper);
		}
		return dataMapperProxy;
	}

	private static void ScaleKindListenerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Control val = d.AssertType<Control>(new string[0]);
		IDataMapper dataMapperProxy = GetDataMapperProxy(val);
		if (dataMapperProxy != null)
		{
			UpdateDataMapperProxy(val, dataMapperProxy);
		}
	}
}
