using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class RangeDivisionsPresenter<TData> : ScaleDivisionsPresenter<TData>
{
	private readonly bool _isMajor;

	private ScaleDivisions _privateBackingFieldForProperty_ScaleDivisions;

	private NotifyingCollection<TData> _privateBackingFieldForProperty_DependentDivisions;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	private static readonly DependencyProperty TickShapeProperty;

	private ScaleDivisions ScaleDivisions
	{
		get
		{
			return _privateBackingFieldForProperty_ScaleDivisions;
		}
		set
		{
			if (!EqualityComparer<ScaleDivisions>.Default.Equals(_privateBackingFieldForProperty_ScaleDivisions, value))
			{
				_privateBackingFieldForProperty_ScaleDivisions = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "This property is meant to be set")]
	private NotifyingCollection<TData> DependentDivisions
	{
		get
		{
			return _privateBackingFieldForProperty_DependentDivisions;
		}
		set
		{
			if (!EqualityComparer<NotifyingCollection<TData>>.Default.Equals(_privateBackingFieldForProperty_DependentDivisions, value))
			{
				_privateBackingFieldForProperty_DependentDivisions = value;
			}
		}
	}

	public RangeDivisionsPresenter(bool isMajor)
		: base(isMajor ? "MajorTicks" : "MinorTicks")
	{
		_isMajor = isMajor;
	}

	public void UpdateSettings(ScaleDivisions scaleDivisions, NotifyingCollection<TData> dependentDivisions, IRangeDataMapper<TData> dataMapper, RangeDivisionsMode mode)
	{
		UpdateSettings(dataMapper, mode);
		ScaleDivisions = scaleDivisions;
		DependentDivisions = dependentDivisions;
	}

	protected override IList<TData> GetDivisions(RegionChildLayoutInfo info)
	{
		if (!_isMajor)
		{
			return Mode.GetSubdivisions(DataMapper, DependentDivisions);
		}
		return DependentDivisions;
	}

	protected override void UpdateVisual(int index, TData division, ScalePresenter presenter, ref UIElement visual)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		TickShape tickMark = ScaleDivisions.TickMark;
		if (visual == null || GetTickShape(visual) != tickMark)
		{
			visual = (UIElement)(object)tickMark.CreateTickMark(ScaleDivisions.TickSize, ScaleDivisions.TickBrush);
			RegionPanel.SetRelativeOrientation(visual, RelativeOrientation.Perpendicular);
			RegionPanel.SetRelativeHorizontalAlignment(visual, RelativeAlignment.Center);
			RegionPanel.SetOcclusionMargin(visual, new Thickness(0.0, -1.0, 0.0, -1.0));
			RegionPanel.SetZIndex(visual, _isMajor ? (-1) : (-2));
			SetTickShape(visual, tickMark);
		}
		ScaleDivisions.SetTickBindings(visual, presenter);
		base.UpdateVisual(index, division, presenter, ref visual);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RangeDivisionsPresenter()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TickShapeProperty = DependencyProperty.RegisterAttached("TickShape", typeof(TickShape), typeof(RangeDivisionsPresenter<TData>), new PropertyMetadata((object)null));
	}

	private static TickShape GetTickShape(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (TickShape)((DependencyObject)element).GetValue(TickShapeProperty);
	}

	private static void SetTickShape(UIElement element, TickShape value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(TickShapeProperty, (object)value);
	}
}
