using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class RangeLabeledDivisions : ScaleLabeledDivisions
{
	public static readonly DependencyProperty ModeProperty;

	private static readonly DependencyProperty MajorDivisionsPresentersProperty;

	private bool _privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL;

	public RangeDivisionsMode Mode
	{
		get
		{
			return (RangeDivisionsMode)((DependencyObject)this).GetValue(ModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ModeProperty, (object)value);
		}
	}

	public virtual NotifyingCollection<TData> Present<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, bool isRangeEditable)
	{
		return PresentCore(presenter, dataMapper, isRangeEditable, Mode);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void Clean(ScalePresenter presenter)
	{
		presenter.GuardParam("presenter").NotNull();
		CleanCore(presenter);
	}

	internal NotifyingCollection<TData> PresentCore<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, bool isRangeEditable, RangeDivisionsMode mode)
	{
		presenter.GuardParam("presenter").NotNull();
		dataMapper.GuardParam("dataMapper").NotNull();
		Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter> majorDivisionsPresenters = GetMajorDivisionsPresenters(presenter);
		RangeLabeledDivisionsPresenter<TData> rangeLabeledDivisionsPresenter;
		RangeDivisionsPresenter<TData> rangeDivisionsPresenter;
		if (majorDivisionsPresenters == null)
		{
			CleanCore(presenter);
			rangeLabeledDivisionsPresenter = new RangeLabeledDivisionsPresenter<TData>();
			rangeDivisionsPresenter = new RangeDivisionsPresenter<TData>(isMajor: true);
			majorDivisionsPresenters = new Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter>(rangeLabeledDivisionsPresenter, rangeDivisionsPresenter);
			presenter.LayoutDefinitions.Add(rangeLabeledDivisionsPresenter.Edge);
			presenter.LayoutDefinitions.Add(rangeDivisionsPresenter.Edge);
			presenter.RegionChildren.Add(rangeLabeledDivisionsPresenter);
			presenter.RegionChildren.Add(rangeDivisionsPresenter);
			SetMajorDivisionsPresenters(presenter, majorDivisionsPresenters);
		}
		else
		{
			rangeLabeledDivisionsPresenter = (RangeLabeledDivisionsPresenter<TData>)majorDivisionsPresenters.Item1;
			rangeDivisionsPresenter = (RangeDivisionsPresenter<TData>)majorDivisionsPresenters.Item2;
		}
		NotifyingCollection<TData> divisions = rangeLabeledDivisionsPresenter.Divisions;
		rangeLabeledDivisionsPresenter.UpdateSettings(this, isRangeEditable, dataMapper, mode);
		rangeDivisionsPresenter.UpdateSettings(this, divisions, dataMapper, mode);
		return divisions;
	}

	private static void CleanCore(ScalePresenter presenter)
	{
		Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter> majorDivisionsPresenters = GetMajorDivisionsPresenters(presenter);
		if (majorDivisionsPresenters != null)
		{
			ScaleDivisionsPresenter item = majorDivisionsPresenters.Item1;
			ScaleDivisionsPresenter item2 = majorDivisionsPresenters.Item2;
			((DependencyObject)presenter).ClearValue(MajorDivisionsPresentersProperty);
			presenter.RegionChildren.Remove(item2);
			presenter.RegionChildren.Remove(item);
			presenter.LayoutDefinitions.Remove(item2.Edge);
			presenter.LayoutDefinitions.Remove(item.Edge);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeLabeledDivisions()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		MajorDivisionsPresentersProperty = DependencyProperty.RegisterAttached("MajorDivisionsPresenters", typeof(Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter>), typeof(RangeLabeledDivisions), new PropertyMetadata((object)null));
		ModeProperty = DependencyProperty.Register("Mode", typeof(RangeDivisionsMode), typeof(RangeLabeledDivisions), new PropertyMetadata((object)RangeDivisionsMode.Auto, (PropertyChangedCallback)ModeChangedShim));
	}

	private static void ModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeLabeledDivisions rangeLabeledDivisions = (RangeLabeledDivisions)(object)d;
		if (!rangeLabeledDivisions._privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL)
		{
			if (rangeLabeledDivisions.IsFrozen)
			{
				rangeLabeledDivisions._privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeLabeledDivisions).SetValue(ModeProperty, e.OldValue);
				rangeLabeledDivisions._privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL = false;
				rangeLabeledDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeLabeledDivisions);
			}
			rangeLabeledDivisions.OnSubpropertyChanged();
		}
	}

	private static Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter> GetMajorDivisionsPresenters(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter>)((DependencyObject)element).GetValue(MajorDivisionsPresentersProperty);
	}

	private static void SetMajorDivisionsPresenters(ScalePresenter element, Tuple<ScaleDivisionsPresenter, ScaleDivisionsPresenter> value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(MajorDivisionsPresentersProperty, (object)value);
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
