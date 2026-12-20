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

public class Axis<TData> : RangeScale, ICartesianAxis, IScale, IGraphChild
{
	private ISupportChildren _parent;

	private GridLinesRenderer<TData> _gridLinesRenderer;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty OrientationProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RangeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty IsInvertedProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty AdjusterProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty LocationProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty MajorGridLinesProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty InteractionModeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty NameProperty;

	private IDataMapperProxy<TData> _privateBackingFieldForProperty_DataMapperProxy;

	private bool _privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Name_RevertingDependencyPropertyChange_SL;

	private IRangeDataMapper<TData> DataMapper
	{
		get
		{
			return DataMapperProxy.DataMapper.AssertType<IRangeDataMapper<TData>>(new string[0]);
		}
		set
		{
			value.IsInverted = IsInverted;
			value.RangeAdjuster = Adjuster;
			value.Range = Range;
			DataMapperProxy.Update(value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	public Range<TData> Range
	{
		get
		{
			return (Range<TData>)((DependencyObject)this).GetValue(RangeProperty);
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

	public RangeAdjuster Adjuster
	{
		get
		{
			return (RangeAdjuster)((DependencyObject)this).GetValue(AdjusterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AdjusterProperty, (object)value);
		}
	}

	public RelativeLocation Location
	{
		get
		{
			return (RelativeLocation)((DependencyObject)this).GetValue(LocationProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LocationProperty, (object)value);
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

	public string Name
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(NameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NameProperty, (object)value);
		}
	}

	private IDataMapperProxy<TData> DataMapperProxy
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
			if (!EqualityComparer<IDataMapperProxy<TData>>.Default.Equals(_privateBackingFieldForProperty_DataMapperProxy, value))
			{
				_privateBackingFieldForProperty_DataMapperProxy = value;
			}
		}
	}

	public Axis()
	{
	}

	public Axis(object label, Orientation orientation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Label = label;
		Orientation = orientation;
	}

	public IDataMapper<TData> GetDataMapper()
	{
		return DataMapperProxy;
	}

	public override IDataMapper GetDataMapper(object context)
	{
		context.GuardParam("context").NotNull();
		return DataMapperProxy;
	}

	protected override bool IsVisible(ScalePresenter presenter)
	{
		if (!base.IsVisible(presenter))
		{
			return false;
		}
		RelativeLocation targetLocation = Graph.GetTargetLocation(presenter);
		RelativeLocation location = Location;
		return location.HasFlag(targetLocation);
	}

	protected override void Present(ScalePresenter presenter)
	{
		base.Present(presenter);
		NotifyingCollection<TData> notifyingCollection = Present(presenter, DataMapper, InteractionMode.HasFlag(ScaleInteractionMode.EditRange));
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
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		string format = ((Label == null) ? "{0}: Orientation={2}, Range=[{3}]" : "{0}: Label={1}, Orientation={2}, Range=[{3}]");
		return format.FormatWithCurrentCulture(((object)this).GetType().GetDisplayName(), Label, Orientation, Range);
	}

	void IGraphChild.RegisterParent(IGraphBase parent)
	{
		RegisterParent(parent);
	}

	protected virtual void RegisterParent(IGraphBase parent)
	{
		Guard<ISupportChildren> guard = parent.GuardParam("parent").NotNull().Is<IQueryableGraph>()
			.Is<ISupportChildren>();
		_parent.GuardValue("this").ParentNotRegistered();
		_parent = guard.Value;
		UpdateGridLinesRenderer(add: true);
	}

	void IGraphChild.Initialize()
	{
		Initialize();
	}

	protected virtual void Initialize()
	{
	}

	void IGraphChild.UnregisterParent(IGraphBase parent)
	{
		UnregisterParent(parent);
	}

	protected virtual void UnregisterParent(IGraphBase parent)
	{
		parent.GuardParam("parent").NotNull();
		_parent.GuardValue("this").SameParentRegistered(parent as ISupportChildren);
		UpdateGridLinesRenderer(add: false);
		_parent = null;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "DataMapper is owned by axis.")]
	private IDataMapperProxy<TData> CreateDataMapperProxy()
	{
		IRangeDataMapper<TData> value = ScaleKind.CreateDataMapper<TData>();
		IDataMapperProxy<TData> dataMapperProxy = Proxy.Create(value);
		dataMapperProxy.DataMapperChanged += OnDataMapperChanged;
		return dataMapperProxy;
	}

	private void OnDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		Range = DataMapper.Range;
	}

	private bool CanAcceptRange(Range<TData> range)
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
			_gridLinesRenderer = MajorGridLines.GetRenderer(DataMapperProxy, drawMinimumGridLine: false, drawMaximumGridLine: false);
			_gridLinesRenderer.AxisOrientation = Orientation;
			_parent.AddDependentChild(_gridLinesRenderer);
		}
	}

	private void OnMajorGridLinesChanged()
	{
		if (_parent != null)
		{
			UpdateGridLinesRenderer(add: true);
		}
		OnInvalidated(EventArgs.Empty);
	}

	private void OnInteractionModeChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	private void OnLocationChanged()
	{
		OnInvalidated(EventArgs.Empty);
	}

	private void OnAdjusterChanged()
	{
		DataMapper.RangeAdjuster = Adjuster;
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
		DataMapperProxy.Update(ScaleKind.CreateDataMapper<TData>());
		OnInvalidated(EventArgs.Empty);
	}

	private static void OrientationChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Axis<TData> axis = (Axis<TData>)sender;
		if (axis._gridLinesRenderer != null)
		{
			axis._gridLinesRenderer.AxisOrientation = axis.Orientation;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Axis()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected Obj, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(Axis<TData>), new PropertyMetadata((object)(Orientation)0, (PropertyChangedCallback)OrientationChangedShim));
		RangeProperty = DependencyProperty.Register("Range", typeof(Range<TData>), typeof(Axis<TData>), new PropertyMetadata((object)Default<TData>.Range, (PropertyChangedCallback)RangeChangedShim));
		IsInvertedProperty = DependencyProperty.Register("IsInverted", typeof(bool), typeof(Axis<TData>), new PropertyMetadata((object)false, (PropertyChangedCallback)IsInvertedChangedShim));
		AdjusterProperty = DependencyProperty.Register("Adjuster", typeof(RangeAdjuster), typeof(Axis<TData>), new PropertyMetadata((object)RangeAdjuster.FitLoosely, (PropertyChangedCallback)AdjusterChangedShim));
		LocationProperty = DependencyProperty.Register("Location", typeof(RelativeLocation), typeof(Axis<TData>), new PropertyMetadata((object)RelativeLocation.Near, (PropertyChangedCallback)LocationChangedShim));
		MajorGridLinesProperty = DependencyProperty.Register("MajorGridLines", typeof(GridLines), typeof(Axis<TData>), new PropertyMetadata((object)new GridLines().SafeFreeze(), (PropertyChangedCallback)MajorGridLinesChangedShim));
		InteractionModeProperty = DependencyProperty.Register("InteractionMode", typeof(ScaleInteractionMode), typeof(Axis<TData>), new PropertyMetadata((object)ScaleInteractionMode.EditRange, (PropertyChangedCallback)InteractionModeChangedShim));
		NameProperty = DependencyProperty.Register("Name", typeof(string), typeof(Axis<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)NameChangedShim));
	}

	private static void OrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(OrientationProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			OrientationChanged(axis, e);
			axis.OnSubpropertyChanged();
		}
	}

	private static void RangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(RangeProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotEmptyRange<TData>(newValue))
			{
				axis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(RangeProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Range'.", newValue);
			}
			axis.OnRangeChanged();
			axis.OnSubpropertyChanged();
		}
	}

	private static void IsInvertedChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(IsInvertedProperty, e.OldValue);
				axis._privateBackingFieldForProperty_IsInverted_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			axis.OnIsInvertedChanged();
			axis.OnSubpropertyChanged();
		}
	}

	private static void AdjusterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(AdjusterProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<RangeAdjuster>(newValue))
			{
				axis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(AdjusterProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Adjuster'.", newValue);
			}
			axis.OnAdjusterChanged();
			axis.OnSubpropertyChanged();
		}
	}

	private static void LocationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(LocationProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Location_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			axis.OnLocationChanged();
			axis.OnSubpropertyChanged();
		}
	}

	private static void MajorGridLinesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(MajorGridLinesProperty, e.OldValue);
				axis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			e.OldValue.SafeSubpropertyChanged(axis.MajorGridLinesSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(axis.MajorGridLinesSubpropertyChanged_SL, subscribe: true);
			axis.OnMajorGridLinesChanged();
			axis.OnSubpropertyChanged();
		}
	}

	private void MajorGridLinesSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnMajorGridLinesChanged();
		OnSubpropertyChanged();
	}

	private static void InteractionModeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(InteractionModeProperty, e.OldValue);
				axis._privateBackingFieldForProperty_InteractionMode_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			axis.OnInteractionModeChanged();
			axis.OnSubpropertyChanged();
		}
	}

	private static void NameChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Axis<TData> axis = (Axis<TData>)(object)d;
		if (!axis._privateBackingFieldForProperty_Name_RevertingDependencyPropertyChange_SL)
		{
			if (axis.IsFrozen)
			{
				axis._privateBackingFieldForProperty_Name_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)axis).SetValue(NameProperty, e.OldValue);
				axis._privateBackingFieldForProperty_Name_RevertingDependencyPropertyChange_SL = false;
				axis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", axis);
			}
			axis.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		MajorGridLines.SafeFreeze();
	}
}
