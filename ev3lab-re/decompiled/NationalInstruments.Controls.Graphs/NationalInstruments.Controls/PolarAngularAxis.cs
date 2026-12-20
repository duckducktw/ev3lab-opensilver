using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class PolarAngularAxis : Scale, IGraphChild
{
	private static readonly Func<IRangeDataMapper<double>> _createDataMapper;

	private AngularScaleDivisionsGenerator _majorDivisionsGenerator;

	private AngularScaleDivisionsGenerator _minorDivisionsGenerator;

	private CollectionViewSynchronizer _synchronizer;

	private IRangeDataMapper<double> _dataMapper;

	private ISupportChildren _parent;

	private GridLinesRenderer<double> _gridLinesRenderer;

	public static readonly DependencyProperty MajorDivisionsProperty;

	public static readonly DependencyProperty MinorDivisionsProperty;

	public static readonly DependencyProperty MajorGridLinesProperty;

	public static readonly DependencyProperty ScaleKindProperty;

	private bool _privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL;

	internal AngularScaleDivisionsGenerator MajorDivisionsGenerator => _majorDivisionsGenerator;

	internal AngularScaleDivisionsGenerator MinorDivisionsGenerator => _minorDivisionsGenerator;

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

	public AngularScaleKind ScaleKind
	{
		get
		{
			return (AngularScaleKind)((DependencyObject)this).GetValue(ScaleKindProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleKindProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public PolarAngularAxis()
	{
		_synchronizer = new CollectionViewSynchronizer();
		_dataMapper = _createDataMapper();
		_dataMapper.RangeAdjuster = RangeAdjuster.None;
		_dataMapper.Range = ScaleKind.Range;
		_majorDivisionsGenerator = new AngularScaleDivisionsGenerator
		{
			Scale = _dataMapper,
			ScaleDivisions = MajorDivisions,
			TickSymbol = ScaleKind.TickSymbol,
			IsRangeEditable = false
		};
		_minorDivisionsGenerator = new AngularScaleDivisionsGenerator
		{
			Scale = _dataMapper,
			ScaleDivisions = MinorDivisions,
			IsRangeEditable = false,
			DependentDivisions = _majorDivisionsGenerator.Subdivisions
		};
	}

	private void SetupGridLines()
	{
		_gridLinesRenderer = MajorGridLines.GetRenderer(_dataMapper, drawMinimumGridLine: true, drawMaximumGridLine: false);
		_gridLinesRenderer.AxisOrientation = (Orientation)0;
	}

	private void OnMajorDivisionsChanged()
	{
		_majorDivisionsGenerator.ScaleDivisions = MajorDivisions;
		OnInvalidated(EventArgs.Empty);
	}

	private void OnMinorDivisionsChanged()
	{
		_minorDivisionsGenerator.ScaleDivisions = MinorDivisions;
		OnInvalidated(EventArgs.Empty);
	}

	private void OnMajorGridLinesChanged()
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
		}
	}

	public override IDataMapper GetDataMapper(object context)
	{
		context.GuardParam("context").NotNull();
		return _dataMapper;
	}

	protected override void Present(ScalePresenter presenter)
	{
		presenter.GuardParam("presenter").NotNull();
		_majorDivisionsGenerator.GeneratorHost = presenter;
		_minorDivisionsGenerator.GeneratorHost = presenter;
		if (_synchronizer.SourceFactory == null)
		{
			_synchronizer.SourceFactory = new CompositeCollection
			{
				new CollectionContainer
				{
					Collection = _minorDivisionsGenerator.GeneratedItems
				},
				new CollectionContainer
				{
					Collection = _majorDivisionsGenerator.GeneratedItems
				}
			};
			_synchronizer.TargetCollection = (IList)((Panel)presenter).Children;
		}
		_majorDivisionsGenerator.Invalidate();
		if (_gridLinesRenderer != null)
		{
			_gridLinesRenderer.Subdivisions = _majorDivisionsGenerator.Subdivisions;
		}
		_minorDivisionsGenerator.Invalidate();
	}

	protected override void Clean(ScalePresenter presenter)
	{
		presenter.GuardParam("presenter").NotNull();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)presenter).Children).Clear();
	}

	private void OnScaleKindChanged()
	{
		_dataMapper.Range = ScaleKind.Range;
		_majorDivisionsGenerator.SetTickSymbol(ScaleKind.TickSymbol);
	}

	public void SetTickLabelDecimalPlaces(int decimalPlaces)
	{
		_majorDivisionsGenerator.TickLabelDecimalPlaces = decimalPlaces;
	}

	internal void SetTickSymbol(string tickLabel)
	{
		_majorDivisionsGenerator.SetTickSymbol(tickLabel);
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
	static PolarAngularAxis()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		_createDataMapper = GenericMemberUtility.CreateTypeMaker<IRangeDataMapper<double>>(new Type[1] { typeof(LinearRangeDataMapper<, , >) }).Make(typeof(double));
		MajorDivisionsProperty = DependencyProperty.Register("MajorDivisions", typeof(RangeLabeledDivisions), typeof(PolarAngularAxis), new PropertyMetadata((object)new RangeLabeledDivisions
		{
			Mode = RangeDivisionsMode.CreateCountMode(9)
		}.SafeFreeze(), (PropertyChangedCallback)MajorDivisionsChangedShim));
		MinorDivisionsProperty = DependencyProperty.Register("MinorDivisions", typeof(RangeDivisions), typeof(PolarAngularAxis), new PropertyMetadata((object)new RangeDivisions
		{
			Mode = RangeDivisionsMode.CreateCountMode(4)
		}.SafeFreeze(), (PropertyChangedCallback)MinorDivisionsChangedShim));
		MajorGridLinesProperty = DependencyProperty.Register("MajorGridLines", typeof(GridLines), typeof(PolarAngularAxis), new PropertyMetadata((object)new GridLines().SafeFreeze(), (PropertyChangedCallback)MajorGridLinesChangedShim));
		ScaleKindProperty = DependencyProperty.Register("ScaleKind", typeof(AngularScaleKind), typeof(PolarAngularAxis), new PropertyMetadata((object)AngularScaleKind.Degrees, (PropertyChangedCallback)ScaleKindChangedShim));
	}

	protected virtual void OnMajorDivisionsChanged(RangeLabeledDivisions oldValue, RangeLabeledDivisions newValue)
	{
		OnMajorDivisionsChanged();
	}

	private static void MajorDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarAngularAxis polarAngularAxis = (PolarAngularAxis)(object)d;
		if (!polarAngularAxis._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (polarAngularAxis.IsFrozen)
			{
				polarAngularAxis._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarAngularAxis).SetValue(MajorDivisionsProperty, e.OldValue);
				polarAngularAxis._privateBackingFieldForProperty_MajorDivisions_RevertingDependencyPropertyChange_SL = false;
				polarAngularAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarAngularAxis);
			}
			e.OldValue.SafeSubpropertyChanged(polarAngularAxis.MajorDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(polarAngularAxis.MajorDivisionsSubpropertyChanged_SL, subscribe: true);
			polarAngularAxis.OnMajorDivisionsChanged((RangeLabeledDivisions)e.OldValue, (RangeLabeledDivisions)e.NewValue);
			polarAngularAxis.OnSubpropertyChanged();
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
		OnMinorDivisionsChanged();
	}

	private static void MinorDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarAngularAxis polarAngularAxis = (PolarAngularAxis)(object)d;
		if (!polarAngularAxis._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (polarAngularAxis.IsFrozen)
			{
				polarAngularAxis._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarAngularAxis).SetValue(MinorDivisionsProperty, e.OldValue);
				polarAngularAxis._privateBackingFieldForProperty_MinorDivisions_RevertingDependencyPropertyChange_SL = false;
				polarAngularAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarAngularAxis);
			}
			e.OldValue.SafeSubpropertyChanged(polarAngularAxis.MinorDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(polarAngularAxis.MinorDivisionsSubpropertyChanged_SL, subscribe: true);
			polarAngularAxis.OnMinorDivisionsChanged((RangeDivisions)e.OldValue, (RangeDivisions)e.NewValue);
			polarAngularAxis.OnSubpropertyChanged();
		}
	}

	private void MinorDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		RangeDivisions minorDivisions = MinorDivisions;
		OnMinorDivisionsChanged(minorDivisions, minorDivisions);
		OnSubpropertyChanged();
	}

	private static void MajorGridLinesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarAngularAxis polarAngularAxis = (PolarAngularAxis)(object)d;
		if (!polarAngularAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL)
		{
			if (polarAngularAxis.IsFrozen)
			{
				polarAngularAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarAngularAxis).SetValue(MajorGridLinesProperty, e.OldValue);
				polarAngularAxis._privateBackingFieldForProperty_MajorGridLines_RevertingDependencyPropertyChange_SL = false;
				polarAngularAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarAngularAxis);
			}
			e.OldValue.SafeSubpropertyChanged(polarAngularAxis.MajorGridLinesSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(polarAngularAxis.MajorGridLinesSubpropertyChanged_SL, subscribe: true);
			polarAngularAxis.OnMajorGridLinesChanged();
			polarAngularAxis.OnSubpropertyChanged();
		}
	}

	private void MajorGridLinesSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnMajorGridLinesChanged();
		OnSubpropertyChanged();
	}

	private static void ScaleKindChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PolarAngularAxis polarAngularAxis = (PolarAngularAxis)(object)d;
		if (!polarAngularAxis._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL)
		{
			if (polarAngularAxis.IsFrozen)
			{
				polarAngularAxis._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)polarAngularAxis).SetValue(ScaleKindProperty, e.OldValue);
				polarAngularAxis._privateBackingFieldForProperty_ScaleKind_RevertingDependencyPropertyChange_SL = false;
				polarAngularAxis.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", polarAngularAxis);
			}
			polarAngularAxis.OnScaleKindChanged();
			polarAngularAxis.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		MajorDivisions.SafeFreeze();
		MinorDivisions.SafeFreeze();
		MajorGridLines.SafeFreeze();
	}
}
