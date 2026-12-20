using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class TimelineViewerAxis : RangeScale
{
	public static readonly DependencyProperty RangeProperty;

	public static readonly DependencyProperty IsInvertedProperty;

	public static readonly DependencyProperty MajorGridLinesProperty;

	public static readonly DependencyProperty InteractionModeProperty;

	private IDataMapperProxy<double> _privateBackingFieldForProperty_DataMapperProxy;

	private bool _privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL;

	private ISupportChildren _parent;

	private Orientation _orientation = (Orientation)1;

	private RangeAdjuster _adjuster = RangeAdjuster.FitLoosely;

	private GridLinesRenderer<double> _gridLinesRenderer;

	public Range<double> Range
	{
		get
		{
			return (Range<double>)((DependencyObject)this).GetValue(RangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeProperty, (object)value);
		}
	}

	public bool IsInverted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsInvertedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsInvertedProperty, (object)value);
		}
	}

	public GridLines MajorGridLines
	{
		get
		{
			return (GridLines)((DependencyObject)this).GetValue(MajorGridLinesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MajorGridLinesProperty, (object)value);
		}
	}

	public ScaleInteractionMode InteractionMode
	{
		get
		{
			return (ScaleInteractionMode)((DependencyObject)this).GetValue(InteractionModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InteractionModeProperty, (object)value);
		}
	}

	private IDataMapperProxy<double> DataMapperProxy
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DataMapperProxy, null))
			{
				DataMapperProxy = CreateDataMapperProxy();
			}
			return _privateBackingFieldForProperty_DataMapperProxy;
		}
		set
		{
			if (!EqualityComparer<IDataMapperProxy<double>>.Default.Equals(_privateBackingFieldForProperty_DataMapperProxy, value))
			{
				_privateBackingFieldForProperty_DataMapperProxy = value;
			}
		}
	}

	private IRangeDataMapper<double> DataMapper
	{
		get
		{
			return DataMapperProxy.DataMapper.AssertType<IRangeDataMapper<double>>(new string[0]);
		}
		set
		{
			value.IsInverted = IsInverted;
			value.RangeAdjuster = _adjuster;
			value.Range = Range;
			DataMapperProxy.Update(value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static TimelineViewerAxis()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		RangeProperty = DependencyProperty.Register("Range", typeof(Range<double>), typeof(TimelineViewerAxis), new PropertyMetadata((object)Default<double>.Range, (PropertyChangedCallback)RangeChangedShim));
		IsInvertedProperty = DependencyProperty.Register("IsInverted", typeof(bool), typeof(TimelineViewerAxis), new PropertyMetadata((object)false, (PropertyChangedCallback)IsInvertedChangedShim));
		MajorGridLinesProperty = DependencyProperty.Register("MajorGridLines", typeof(GridLines), typeof(TimelineViewerAxis), new PropertyMetadata((object)new GridLines().SafeFreeze(), (PropertyChangedCallback)MajorGridLinesChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(ScaleInteractionMode), typeof(TimelineViewerAxis), new PropertyMetadata((object)ScaleInteractionMode.EditRange, (PropertyChangedCallback)InteractionModeChangedShim));
	}

	private static void RangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerAxis timelineViewerAxis = (TimelineViewerAxis)(object)d;
		if (!timelineViewerAxis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL)
		{
			if (timelineViewerAxis.IsFrozen)
			{
				timelineViewerAxis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)timelineViewerAxis).SetValue(RangeProperty, e.OldValue);
				timelineViewerAxis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = false;
				timelineViewerAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", timelineViewerAxis);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotEmptyRange<double>(newValue))
			{
				timelineViewerAxis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)timelineViewerAxis).SetValue(RangeProperty, e.OldValue);
				timelineViewerAxis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Range'.", newValue);
			}
			timelineViewerAxis.OnRangeChanged();
			timelineViewerAxis.OnSubpropertyChanged();
		}
	}

	private static void IsInvertedChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerAxis timelineViewerAxis = (TimelineViewerAxis)(object)d;
		if (!timelineViewerAxis._privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL)
		{
			if (timelineViewerAxis.IsFrozen)
			{
				timelineViewerAxis._privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)timelineViewerAxis).SetValue(IsInvertedProperty, e.OldValue);
				timelineViewerAxis._privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL = false;
				timelineViewerAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", timelineViewerAxis);
			}
			timelineViewerAxis.OnIsInvertedChanged();
			timelineViewerAxis.OnSubpropertyChanged();
		}
	}

	private static void MajorGridLinesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerAxis timelineViewerAxis = (TimelineViewerAxis)(object)d;
		if (!timelineViewerAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL)
		{
			if (timelineViewerAxis.IsFrozen)
			{
				timelineViewerAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)timelineViewerAxis).SetValue(MajorGridLinesProperty, e.OldValue);
				timelineViewerAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = false;
				timelineViewerAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", timelineViewerAxis);
			}
			e.OldValue.SafeSubpropertyChanged(timelineViewerAxis.MajorGridLinesSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(timelineViewerAxis.MajorGridLinesSubpropertyChanged_SL, subscribe: true);
			timelineViewerAxis.OnMajorGridLinesChanged();
			timelineViewerAxis.OnSubpropertyChanged();
		}
	}

	private void MajorGridLinesSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnMajorGridLinesChanged();
		OnSubpropertyChanged();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		TimelineViewerAxis timelineViewerAxis = (TimelineViewerAxis)(object)d;
		if (!timelineViewerAxis._privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL)
		{
			if (timelineViewerAxis.IsFrozen)
			{
				timelineViewerAxis._privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)timelineViewerAxis).SetValue(InteractionModeProperty, e.OldValue);
				timelineViewerAxis._privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL = false;
				timelineViewerAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", timelineViewerAxis);
			}
			timelineViewerAxis.OnInteractionModeChanged();
			timelineViewerAxis.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		MajorGridLines.SafeFreeze();
	}

	public TimelineViewerAxis()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public TimelineViewerAxis(object label)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Label = label;
	}

	public IDataMapper<double> GetDataMapper()
	{
		return DataMapperProxy;
	}

	public override IDataMapper GetDataMapper(object context)
	{
		context.GuardParam("context").NotNull();
		return DataMapperProxy;
	}

	protected override void Present(ScalePresenter presenter)
	{
		base.Present(presenter);
		NotifyingCollection<double> notifyingCollection = Present(presenter, DataMapper, InteractionMode.HasFlag(ScaleInteractionMode.EditRange));
		if (notifyingCollection != null && _gridLinesRenderer != null)
		{
			_gridLinesRenderer.Subdivisions = notifyingCollection;
		}
	}

	protected override void Clean(ScalePresenter presenter)
	{
		base.Clean(presenter);
	}

	public override string ToString()
	{
		string format = ((Label == null) ? "{0}: Range=[{2}]" : "{0}: Label={1}, Range=[{2}]");
		return format.FormatWithCurrentCulture(((object)this).GetType().GetDisplayName(), Label, Range);
	}

	public void RegisterTimelineViewerParent(ISupportChildren parent)
	{
		_parent.GuardValue("this").ParentNotRegistered();
		_parent = parent;
		UpdateGridLinesRenderer(add: true);
	}

	public void UnregisterTimelineViewerParent(ISupportChildren parent)
	{
		parent.GuardParam("parent").NotNull();
		_parent.GuardValue("this").SameParentRegistered(parent);
		UpdateGridLinesRenderer(add: false);
		_parent = null;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "DataMapper is owned by axis.")]
	private IDataMapperProxy<double> CreateDataMapperProxy()
	{
		IRangeDataMapper<double> value = ScaleKind.CreateDataMapper<double>();
		IDataMapperProxy<double> dataMapperProxy = Proxy.Create(value);
		dataMapperProxy.DataMapperChanged += OnDataMapperChanged;
		return dataMapperProxy;
	}

	private void OnDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		Range = DataMapper.Range;
	}

	private bool CanAcceptRange(Range<double> range)
	{
		return DataMapper.CanAcceptRange(range);
	}

	private void UpdateGridLinesRenderer(bool add)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_gridLinesRenderer != null)
		{
			_gridLinesRenderer.Subdivisions = null;
			_parent.RemoveDependentChild(_gridLinesRenderer);
			_gridLinesRenderer = null;
		}
		if (add && MajorGridLines != null)
		{
			_gridLinesRenderer = MajorGridLines.GetRenderer(DataMapperProxy, drawMinimumGridLine: true, drawMaximumGridLine: true);
			_gridLinesRenderer.AxisOrientation = _orientation;
			_parent.AddDependentChild(_gridLinesRenderer);
		}
	}

	private void InvalidateGridlines()
	{
		if (_parent != null)
		{
			UpdateGridLinesRenderer(add: true);
		}
		OnInvalidated(EventArgs.Empty);
	}

	private void OnMajorGridLinesChanged()
	{
		InvalidateGridlines();
	}

	private void OnShowEdgeGridlinesChanged()
	{
		InvalidateGridlines();
	}

	private void OnInteractionModeChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	private void OnIsInvertedChanged()
	{
		DataMapper.IsInverted = IsInverted;
		OnInvalidated(EventArgs.Empty);
	}

	private void OnRangeChanged()
	{
		DataMapper.Range = Range;
		OnInvalidated(EventArgs.Empty);
	}

	protected override void OnScaleKindChanged(RangeScaleKind oldValue, RangeScaleKind newValue)
	{
		base.OnScaleKindChanged(oldValue, newValue);
		DataMapperProxy.Update(ScaleKind.CreateDataMapper<double>());
		OnInvalidated(EventArgs.Empty);
	}
}
