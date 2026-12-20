using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class PolarRadiusAxis : RangeScale, IGraphChild
{
	private readonly MirroredPositiveDataMapper<double, double, DoubleDescriptor> _dataMapper = new MirroredPositiveDataMapper<double, double, DoubleDescriptor>();

	private ISupportChildren _parent;

	private readonly MirrorRangeDivisionsMode _majorMode;

	private readonly MirrorRangeDivisionsMode _minorMode;

	private GridLinesRenderer<double> _gridLinesRenderer;

	public static readonly DependencyProperty MajorGridLinesProperty;

	public static readonly DependencyProperty RadiusProperty;

	public static readonly DependencyProperty AdjusterProperty;

	private bool _privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Radius_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL;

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

	public double Radius
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RadiusProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RadiusProperty, (object)value);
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

	public PolarRadiusAxis()
	{
		_dataMapper.DataMapperChanged += DataMapperChanged;
		_majorMode = new MirrorRangeDivisionsMode(MajorDivisions.Mode);
		_minorMode = new MirrorRangeDivisionsMode(MinorDivisions.Mode);
	}

	private void SetupGridLines()
	{
		_gridLinesRenderer = MajorGridLines.GetRenderer(_dataMapper.UnderlyingDataMapper, drawMinimumGridLine: true, drawMaximumGridLine: true);
		_gridLinesRenderer.AxisOrientation = (Orientation)1;
	}

	private void DataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		Radius = _dataMapper.Maximum;
		UpdateRenderer();
	}

	public override IDataMapper GetDataMapper(object context)
	{
		context.GuardParam("context").NotNull();
		return _dataMapper.UnderlyingDataMapper;
	}

	private void OnRadiusChanged()
	{
		_dataMapper.Maximum = Radius;
		OnInvalidated(EventArgs.Empty);
	}

	private void OnMajorGridLinesChanged()
	{
		UpdateRenderer();
	}

	private void UpdateRenderer()
	{
		if (_parent != null)
		{
			if (_gridLinesRenderer != null)
			{
				_parent.RemoveDependentChild(_gridLinesRenderer);
			}
			if (MajorGridLines != null)
			{
				SetupGridLines();
				_parent.AddDependentChild(_gridLinesRenderer);
			}
			else
			{
				_gridLinesRenderer = null;
			}
		}
	}

	protected override void Present(ScalePresenter presenter)
	{
		base.Present(presenter);
		NotifyingCollection<Mirror<double>> notifyingCollection = Present(presenter, _dataMapper, isRangeEditable: true);
		if (notifyingCollection != null && _gridLinesRenderer != null)
		{
			NotifyingCollection<double> subdivisions = BuildUnmirroredData(notifyingCollection);
			_gridLinesRenderer.Subdivisions = subdivisions;
		}
	}

	protected override NotifyingCollection<TData> Present<TData>(ScalePresenter presenter, IRangeDataMapper<TData> dataMapper, bool isRangeEditable)
	{
		_majorMode.Update(MajorDivisions.Mode);
		_minorMode.Update(MinorDivisions.Mode);
		NotifyingCollection<TData> majorDivisions = MajorDivisions.GetValueOrDefault((RangeLabeledDivisions div) => div.PresentCore(presenter, dataMapper, isRangeEditable, _majorMode));
		MinorDivisions.IfNotNull((RangeDivisions div) =>
		{
			div.PresentCore(presenter, dataMapper, majorDivisions, _minorMode);
		});
		return majorDivisions;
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

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private NotifyingCollection<double> BuildUnmirroredData(NotifyingCollection<Mirror<double>> mirroredDataCollection)
	{
		NotifyingCollection<double> notifyingCollection = new NotifyingCollection<double>();
		for (int i = mirroredDataCollection.Count / 2; i < mirroredDataCollection.Count; i++)
		{
			notifyingCollection.Add(mirroredDataCollection[i].Value);
		}
		return notifyingCollection;
	}

	public void RegisterParent(IGraphBase parent)
	{
		Guard<PolarGraph> guard = parent.GuardParam("parent").NotNull().Is<PolarGraph>();
		_parent.GuardValue("this").ParentNotRegistered();
		_parent = guard.Value;
		if (MajorGridLines != null)
		{
			SetupGridLines();
			_parent.AddDependentChild(_gridLinesRenderer);
		}
	}

	public void Initialize()
	{
	}

	public void UnregisterParent(IGraphBase parent)
	{
		parent.GuardParam("parent").NotNull();
		_parent.GuardValue("this").SameParentRegistered(parent as PolarGraph);
		if (_gridLinesRenderer != null)
		{
			_gridLinesRenderer.Subdivisions = null;
			_parent.RemoveDependentChild(_gridLinesRenderer);
		}
		_parent = null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PolarRadiusAxis()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		MajorGridLinesProperty = DependencyProperty.Register("MajorGridLines", typeof(GridLines), typeof(PolarRadiusAxis), new PropertyMetadata((object)new GridLines().SafeFreeze(), (PropertyChangedCallback)MajorGridLinesChangedShim));
		RadiusProperty = DependencyProperty.Register("Radius", typeof(double), typeof(PolarRadiusAxis), new PropertyMetadata((object)10.0, (PropertyChangedCallback)RadiusChangedShim));
		AdjusterProperty = DependencyProperty.Register("Adjuster", typeof(RangeAdjuster), typeof(PolarRadiusAxis), new PropertyMetadata((object)RangeAdjuster.FitLoosely, (PropertyChangedCallback)AdjusterChangedShim));
	}

	private static void MajorGridLinesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarRadiusAxis polarRadiusAxis = (PolarRadiusAxis)(object)d;
		if (!polarRadiusAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL)
		{
			if (polarRadiusAxis.IsFrozen)
			{
				polarRadiusAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarRadiusAxis).SetValue(MajorGridLinesProperty, e.OldValue);
				polarRadiusAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = false;
				polarRadiusAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarRadiusAxis);
			}
			e.OldValue.SafeSubpropertyChanged(polarRadiusAxis.MajorGridLinesSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(polarRadiusAxis.MajorGridLinesSubpropertyChanged_SL, subscribe: true);
			polarRadiusAxis.OnMajorGridLinesChanged();
			polarRadiusAxis.OnSubpropertyChanged();
		}
	}

	private void MajorGridLinesSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnMajorGridLinesChanged();
		OnSubpropertyChanged();
	}

	private static void RadiusChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarRadiusAxis polarRadiusAxis = (PolarRadiusAxis)(object)d;
		if (!polarRadiusAxis._privateBackingFieldForProperty_Radius_RevertingDependencyPropertyChange_SL)
		{
			if (polarRadiusAxis.IsFrozen)
			{
				polarRadiusAxis._privateBackingFieldForProperty_Radius_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarRadiusAxis).SetValue(RadiusProperty, e.OldValue);
				polarRadiusAxis._privateBackingFieldForProperty_Radius_RevertingDependencyPropertyChange_SL = false;
				polarRadiusAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarRadiusAxis);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsGreaterThanZeroAndNotSpecialValue<double>(newValue))
			{
				polarRadiusAxis._privateBackingFieldForProperty_Radius_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarRadiusAxis).SetValue(RadiusProperty, e.OldValue);
				polarRadiusAxis._privateBackingFieldForProperty_Radius_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Radius'.", newValue);
			}
			polarRadiusAxis.OnRadiusChanged();
			polarRadiusAxis.OnSubpropertyChanged();
		}
	}

	private static void AdjusterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarRadiusAxis polarRadiusAxis = (PolarRadiusAxis)(object)d;
		if (!polarRadiusAxis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL)
		{
			if (polarRadiusAxis.IsFrozen)
			{
				polarRadiusAxis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarRadiusAxis).SetValue(AdjusterProperty, e.OldValue);
				polarRadiusAxis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = false;
				polarRadiusAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarRadiusAxis);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<RangeAdjuster>(newValue))
			{
				polarRadiusAxis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarRadiusAxis).SetValue(AdjusterProperty, e.OldValue);
				polarRadiusAxis._privateBackingFieldForProperty_Adjuster_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Adjuster'.", newValue);
			}
			polarRadiusAxis.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		MajorGridLines.SafeFreeze();
	}
}
