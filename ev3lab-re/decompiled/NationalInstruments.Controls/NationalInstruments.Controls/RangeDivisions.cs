using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class RangeDivisions : ScaleDivisions
{
	public static readonly DependencyProperty ModeProperty;

	private static readonly DependencyProperty MinorDivisionsPresenterProperty;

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

	public virtual void Present<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, NotifyingCollection<TData> majorDivisions)
	{
		PresentCore(presenter, dataMapper, majorDivisions, Mode);
	}

	public virtual void Clean(ScalePresenter presenter)
	{
		presenter.GuardParam("presenter").NotNull();
		CleanCore(presenter);
	}

	internal void PresentCore<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, NotifyingCollection<TData> majorDivisions, RangeDivisionsMode mode)
	{
		presenter.GuardParam("presenter").NotNull();
		dataMapper.GuardParam("dataMapper").NotNull();
		RangeDivisionsPresenter<TData> rangeDivisionsPresenter = GetMinorDivisionsPresenter(presenter) as RangeDivisionsPresenter<TData>;
		if (rangeDivisionsPresenter == null)
		{
			CleanCore(presenter);
			rangeDivisionsPresenter = new RangeDivisionsPresenter<TData>(isMajor: false);
			presenter.LayoutDefinitions.Add(rangeDivisionsPresenter.Edge);
			presenter.RegionChildren.Add(rangeDivisionsPresenter);
			SetMinorDivisionsPresenter(presenter, rangeDivisionsPresenter);
		}
		rangeDivisionsPresenter.UpdateSettings(this, majorDivisions, dataMapper, mode);
	}

	private static void CleanCore(ScalePresenter presenter)
	{
		ScaleDivisionsPresenter minorDivisionsPresenter = GetMinorDivisionsPresenter(presenter);
		if (minorDivisionsPresenter != null)
		{
			((DependencyObject)presenter).ClearValue(MinorDivisionsPresenterProperty);
			presenter.RegionChildren.Remove(minorDivisionsPresenter);
			presenter.LayoutDefinitions.Remove(minorDivisionsPresenter.Edge);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeDivisions()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		MinorDivisionsPresenterProperty = DependencyProperty.RegisterAttached("MinorDivisionsPresenter", typeof(ScaleDivisionsPresenter), typeof(RangeDivisions), new PropertyMetadata((object)null));
		ModeProperty = DependencyProperty.Register("Mode", typeof(RangeDivisionsMode), typeof(RangeDivisions), new PropertyMetadata((object)RangeDivisionsMode.Auto, (PropertyChangedCallback)ModeChangedShim));
	}

	private static void ModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RangeDivisions rangeDivisions = (RangeDivisions)(object)d;
		if (!rangeDivisions._privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL)
		{
			if (rangeDivisions.IsFrozen)
			{
				rangeDivisions._privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)rangeDivisions).SetValue(ModeProperty, e.OldValue);
				rangeDivisions._privateBackingFieldForProperty_Mode_RevertingDependencyPropertyChange_SL = false;
				rangeDivisions.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", rangeDivisions);
			}
			rangeDivisions.OnSubpropertyChanged();
		}
	}

	private static ScaleDivisionsPresenter GetMinorDivisionsPresenter(ScalePresenter element)
	{
		element.GuardParam("element").NotNull();
		return (ScaleDivisionsPresenter)((DependencyObject)element).GetValue(MinorDivisionsPresenterProperty);
	}

	private static void SetMinorDivisionsPresenter(ScalePresenter element, ScaleDivisionsPresenter value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(MinorDivisionsPresenterProperty, (object)value);
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}
}
