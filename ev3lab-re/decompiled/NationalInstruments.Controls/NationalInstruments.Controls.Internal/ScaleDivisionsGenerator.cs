using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class ScaleDivisionsGenerator<TData> : DependencyObject, IFreezable
{
	private const int TickLineGroup = -2;

	private const int TickLabelGroup = -1;

	private List<TextBox> _markerList = new List<TextBox>();

	private List<UIElement> _tickList = new List<UIElement>();

	private ReadOnlyCollection<TextBox> _readOnlyMarkers;

	private ReadOnlyCollection<UIElement> _readOnlyTicks;

	private TextBox _minMarker;

	private TextBox _maxMarker;

	private int _actualCount = 2;

	private List<TData> _visualSubdivisions;

	private readonly ObservableCollection<UIElement> _privateBackingFieldForProperty_GeneratedItems;

	private bool _privateBackingFieldForProperty_IsRangeEditable;

	private IWeakEventListener<IDataMapper> _privateBackingFieldForProperty_DataMapperChangedListener;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	internal static readonly DependencyProperty SubdivisionsProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty DependentDivisionsProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ScaleProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty GeneratorHostProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty ScaleDivisionsProperty;

	private bool _privateBackingFieldForProperty_Subdivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_DependentDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_GeneratorHost_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_ScaleDivisions_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	public int ActualCount
	{
		get
		{
			return _actualCount;
		}
		private set
		{
			if (_actualCount != value)
			{
				_actualCount = value;
				Invalidate();
			}
		}
	}

	protected ReadOnlyCollection<TextBox> MarkerList => _readOnlyMarkers;

	protected ReadOnlyCollection<UIElement> TickList => _readOnlyTicks;

	protected List<TData> VisualSubdivisions => _visualSubdivisions;

	public ObservableCollection<UIElement> GeneratedItems => _privateBackingFieldForProperty_GeneratedItems;

	public bool IsRangeEditable
	{
		get
		{
			return _privateBackingFieldForProperty_IsRangeEditable;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_IsRangeEditable, value))
			{
				bool privateBackingFieldForProperty_IsRangeEditable = _privateBackingFieldForProperty_IsRangeEditable;
				_privateBackingFieldForProperty_IsRangeEditable = value;
				IsRangeEditableChanged(privateBackingFieldForProperty_IsRangeEditable);
			}
		}
	}

	private IWeakEventListener<IDataMapper> DataMapperChangedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DataMapperChangedListener, null))
			{
				DataMapperChangedListener = WeakEvent.CreateDataMapperChangedListener(RegenerateItems);
			}
			return _privateBackingFieldForProperty_DataMapperChangedListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IDataMapper>>.Default.Equals(_privateBackingFieldForProperty_DataMapperChangedListener, value))
			{
				_privateBackingFieldForProperty_DataMapperChangedListener = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "This property is meant to be set")]
	internal NotifyingCollection<TData> Subdivisions
	{
		get
		{
			return (NotifyingCollection<TData>)((DependencyObject)this).GetValue(SubdivisionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SubdivisionsProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "This property is meant to be set")]
	public NotifyingCollection<TData> DependentDivisions
	{
		get
		{
			return (NotifyingCollection<TData>)((DependencyObject)this).GetValue(DependentDivisionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DependentDivisionsProperty, (object)value);
		}
	}

	public IRangeDataMapper<TData> Scale
	{
		get
		{
			return (IRangeDataMapper<TData>)((DependencyObject)this).GetValue(ScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleProperty, (object)value);
		}
	}

	public ScalePresenter GeneratorHost
	{
		get
		{
			return (ScalePresenter)((DependencyObject)this).GetValue(GeneratorHostProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GeneratorHostProperty, (object)value);
		}
	}

	public ScaleDivisions ScaleDivisions
	{
		get
		{
			return (ScaleDivisions)((DependencyObject)this).GetValue(ScaleDivisionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleDivisionsProperty, (object)value);
		}
	}

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	private void InitializeInstance()
	{
		Subdivisions = new NotifyingCollection<TData>();
		_visualSubdivisions = new List<TData>();
		_minMarker = CreateTickLabel();
		_maxMarker = CreateTickLabel();
		((UIElement)_minMarker).Opacity = 0.0;
		((UIElement)_maxMarker).Opacity = 0.0;
		GeneratedItems.Add((UIElement)(object)_maxMarker);
		GeneratedItems.Add((UIElement)(object)_minMarker);
		_readOnlyMarkers = new ReadOnlyCollection<TextBox>(_markerList);
		_readOnlyTicks = new ReadOnlyCollection<UIElement>(_tickList);
	}

	public void Invalidate()
	{
		RegenerateItems(divisionsChanged: false);
		HideNonVisibleVisuals();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void IsRangeEditableChanged(bool oldValue)
	{
		RegenerateItems(divisionsChanged: false);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "oldDivisions", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newDivisions", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "TODO (jmeyer): review when graph is refactored")]
	private void OnScaleDivisionsChanged(ScaleDivisions oldDivisions, ScaleDivisions newDivisions)
	{
		RegenerateItems(divisionsChanged: true);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "DependentDivisions are owned by another generator on the same presenter.")]
	private void OnDependentDivisionsChanged(NotifyingCollection<TData> oldDivisons, NotifyingCollection<TData> newDivisions)
	{
		if (!object.ReferenceEquals(oldDivisons, newDivisions))
		{
			oldDivisons.IfNotNull((NotifyingCollection<TData> a) =>
			{
				a.CollectionChanging -= DependentDivisionsCollectionChanging;
			});
			newDivisions.IfNotNull((NotifyingCollection<TData> a) =>
			{
				a.CollectionChanging += DependentDivisionsCollectionChanging;
			});
			Invalidate();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "DependentDivisions are owned by another generator on the same presenter.")]
	private void OnSubdivisionsChanged(NotifyingCollection<TData> oldDivisons, NotifyingCollection<TData> newDivisions)
	{
		if (!object.ReferenceEquals(oldDivisons, newDivisions))
		{
			oldDivisons.IfNotNull((NotifyingCollection<TData> a) =>
			{
				a.CollectionChanging -= SubdivisionsCollectionChanging;
			});
			newDivisions.IfNotNull((NotifyingCollection<TData> a) =>
			{
				a.CollectionChanging += SubdivisionsCollectionChanging;
			});
			Invalidate();
		}
	}

	private void DependentDivisionsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		if (e.NewItems.Count > 0)
		{
			Invalidate();
		}
	}

	private void SubdivisionsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		if (e.NewItems.Count > 0)
		{
			GenerateVisuals(divisionsChanged: true);
			HideNonVisibleVisuals();
		}
	}

	private void OnDependentScaleDivisionsChanged()
	{
		RegenerateItems(divisionsChanged: false);
	}

	private void RegenerateItems(object sender, EventArgs e)
	{
		Invalidate();
	}

	protected virtual void RegenerateItems(bool divisionsChanged)
	{
		IRangeDataMapper<TData> scale = Scale;
		ScaleDivisions scaleDivisions = ScaleDivisions;
		if (scale != null && scaleDivisions != null)
		{
			bool flag = scaleDivisions is ScaleLabeledDivisions;
			bool flag2 = flag;
			IList<TData> list = (flag ? ((RangeLabeledDivisions)ScaleDivisions).Mode.GetDivisions(scale, ActualCount) : ((RangeDivisions)ScaleDivisions).Mode.GetSubdivisions(scale, DependentDivisions));
			if (!flag2 && flag)
			{
				_minMarker.Text = list[0].ToString();
				_maxMarker.Text = list[list.Count - 1].ToString();
				list = ((RangeLabeledDivisions)ScaleDivisions).Mode.GetDivisions(scale, ActualCount);
			}
			_visualSubdivisions = list.Where(scale.Contains).ToList();
			if (ScaleDivisions is RangeLabeledDivisions)
			{
				_visualSubdivisions.Insert(0, scale.Range.Minimum);
				_visualSubdivisions.Add(scale.Range.Maximum);
			}
			Subdivisions.ReplaceAll(list);
		}
	}

	protected virtual void GenerateVisuals(bool divisionsChanged)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Visibility tickVisibility = ScaleDivisions.TickVisibility;
		Math.Max(1, VisualSubdivisions.Count - 1);
		for (int i = 0; i < VisualSubdivisions.Count; i++)
		{
			TData value = VisualSubdivisions[i];
			double relativePosition = Scale.Map(value);
			FrameworkElement tickMark = GetTickMark(divisionsChanged, i, relativePosition);
			((UIElement)tickMark).Visibility = tickVisibility;
			ScaleDivisions.SetTickBindings((UIElement)(object)tickMark, GeneratorHost);
		}
	}

	protected virtual void HideNonVisibleVisuals()
	{
		if (VisualSubdivisions == null || VisualSubdivisions.IsEmpty())
		{
			return;
		}
		if (ScaleDivisions is ScaleLabeledDivisions)
		{
			Enumerable.Range(VisualSubdivisions.Count, _markerList.Count - VisualSubdivisions.Count).ForEach((int i) =>
			{
				((UIElement)_markerList[i]).Visibility = (Visibility)1;
			});
		}
		Enumerable.Range(VisualSubdivisions.Count, _tickList.Count - VisualSubdivisions.Count).ForEach((int i) =>
		{
			_tickList[i].Visibility = (Visibility)1;
		});
	}

	protected FrameworkElement GetTickMark(bool divisionsChanged, int tickIndex, double relativePosition)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val;
		if (tickIndex >= _tickList.Count)
		{
			val = (FrameworkElement)(object)ScaleDivisions.TickMark.CreateTickMark(ScaleDivisions.TickSize, ScaleDivisions.TickBrush);
			_tickList.Add((UIElement)(object)val);
			EdgeRegion.SetGroup((UIElement)(object)val, -2);
			EdgeRegion.SetRelativeOrientation((UIElement)(object)val, RelativeOrientation.Perpendicular);
			EdgeRegion.SetRelativePosition((UIElement)(object)val, relativePosition);
			GeneratedItems.Add((UIElement)(object)val);
		}
		else
		{
			val = _tickList[tickIndex].AssertType<FrameworkElement>(new string[0]);
			((UIElement)val).Visibility = (Visibility)0;
			EdgeRegion.SetRelativePosition((UIElement)(object)val, relativePosition);
			if (divisionsChanged)
			{
				ScaleDivisions.SetTickBindings((UIElement)(object)val, GeneratorHost);
			}
		}
		return val;
	}

	protected TextBox GetTickLabel(bool divisionsChanged, int labelIndex, double relativePosition)
	{
		TextBox val;
		if (labelIndex >= _markerList.Count)
		{
			val = CreateTickLabel();
			_markerList.Add(val);
			EdgeRegion.SetRelativePosition((UIElement)(object)val, relativePosition);
			GeneratedItems.Add((UIElement)(object)val);
		}
		else
		{
			val = _markerList[labelIndex];
			((UIElement)val).Visibility = (Visibility)0;
			EdgeRegion.SetRelativePosition((UIElement)(object)val, relativePosition);
		}
		return val;
	}

	protected void SetMinMarkerText(string text)
	{
		_minMarker.Text = text;
	}

	protected void SetMaxMarkerText(string text)
	{
		_maxMarker.Text = text;
	}

	private static TextBox CreateTickLabel()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		TextBox val = new TextBox();
		EdgeRegion.SetGroup((UIElement)(object)val, -1);
		((Control)val).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		((Control)val).BorderBrush = (Brush)new SolidColorBrush(Colors.Transparent);
		return val;
	}

	protected static string GetSubdivisionString(object subdivision)
	{
		string text = ((subdivision != null) ? subdivision.ToString() : string.Empty);
		int num = text.IndexOf(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator, StringComparison.CurrentCulture);
		int num2 = num + 2;
		if (num > 0 && num2 < text.Length)
		{
			text = text.Substring(0, num2);
		}
		return text;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public UIElement GetMinMarker()
	{
		return (UIElement)(object)_minMarker;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public UIElement GetMaxMarker()
	{
		return (UIElement)(object)_maxMarker;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ScaleDivisionsGenerator()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		SubdivisionsProperty = DependencyProperty.Register("Subdivisions", typeof(NotifyingCollection<TData>), typeof(ScaleDivisionsGenerator<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)SubdivisionsChangedShim));
		DependentDivisionsProperty = DependencyProperty.Register("DependentDivisions", typeof(NotifyingCollection<TData>), typeof(ScaleDivisionsGenerator<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)DependentDivisionsChangedShim));
		ScaleProperty = DependencyProperty.Register("Scale", typeof(IRangeDataMapper<TData>), typeof(ScaleDivisionsGenerator<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)ScaleChangedShim));
		GeneratorHostProperty = DependencyProperty.Register("GeneratorHost", typeof(ScalePresenter), typeof(ScaleDivisionsGenerator<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)GeneratorHostChangedShim));
		ScaleDivisionsProperty = DependencyProperty.Register("ScaleDivisions", typeof(ScaleDivisions), typeof(ScaleDivisionsGenerator<TData>), new PropertyMetadata((object)null, (PropertyChangedCallback)ScaleDivisionsChangedShim));
	}

	public ScaleDivisionsGenerator()
	{
		_privateBackingFieldForProperty_GeneratedItems = new ObservableCollection<UIElement>();
		InitializeInstance();
	}

	private static void SubdivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisionsGenerator<TData> scaleDivisionsGenerator = (ScaleDivisionsGenerator<TData>)(object)d;
		if (!scaleDivisionsGenerator._privateBackingFieldForProperty_Subdivisions_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisionsGenerator.IsFrozen)
			{
				scaleDivisionsGenerator._privateBackingFieldForProperty_Subdivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisionsGenerator).SetValue(SubdivisionsProperty, e.OldValue);
				scaleDivisionsGenerator._privateBackingFieldForProperty_Subdivisions_RevertingDependencyPropertyChange_SL = false;
				scaleDivisionsGenerator.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisionsGenerator);
			}
			e.OldValue.SafeSubpropertyChanged(scaleDivisionsGenerator.SubdivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleDivisionsGenerator.SubdivisionsSubpropertyChanged_SL, subscribe: true);
			scaleDivisionsGenerator.OnSubdivisionsChanged((NotifyingCollection<TData>)e.OldValue, (NotifyingCollection<TData>)e.NewValue);
			scaleDivisionsGenerator.OnSubpropertyChanged();
		}
	}

	private void SubdivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		NotifyingCollection<TData> subdivisions = Subdivisions;
		OnSubdivisionsChanged(subdivisions, subdivisions);
		OnSubpropertyChanged();
	}

	private static void DependentDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisionsGenerator<TData> scaleDivisionsGenerator = (ScaleDivisionsGenerator<TData>)(object)d;
		if (!scaleDivisionsGenerator._privateBackingFieldForProperty_DependentDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisionsGenerator.IsFrozen)
			{
				scaleDivisionsGenerator._privateBackingFieldForProperty_DependentDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisionsGenerator).SetValue(DependentDivisionsProperty, e.OldValue);
				scaleDivisionsGenerator._privateBackingFieldForProperty_DependentDivisions_RevertingDependencyPropertyChange_SL = false;
				scaleDivisionsGenerator.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisionsGenerator);
			}
			e.OldValue.SafeSubpropertyChanged(scaleDivisionsGenerator.DependentDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleDivisionsGenerator.DependentDivisionsSubpropertyChanged_SL, subscribe: true);
			scaleDivisionsGenerator.OnDependentDivisionsChanged((NotifyingCollection<TData>)e.OldValue, (NotifyingCollection<TData>)e.NewValue);
			scaleDivisionsGenerator.OnSubpropertyChanged();
		}
	}

	private void DependentDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		NotifyingCollection<TData> dependentDivisions = DependentDivisions;
		OnDependentDivisionsChanged(dependentDivisions, dependentDivisions);
		OnSubpropertyChanged();
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisionsGenerator<TData> scaleDivisionsGenerator = (ScaleDivisionsGenerator<TData>)(object)d;
		if (!scaleDivisionsGenerator._privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisionsGenerator.IsFrozen)
			{
				scaleDivisionsGenerator._privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisionsGenerator).SetValue(ScaleProperty, e.OldValue);
				scaleDivisionsGenerator._privateBackingFieldForProperty_Scale_RevertingDependencyPropertyChange_SL = false;
				scaleDivisionsGenerator.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisionsGenerator);
			}
			e.OldValue.SafeSubpropertyChanged(scaleDivisionsGenerator.ScaleSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleDivisionsGenerator.ScaleSubpropertyChanged_SL, subscribe: true);
			scaleDivisionsGenerator.OnSubpropertyChanged();
		}
	}

	private void ScaleSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void GeneratorHostChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisionsGenerator<TData> scaleDivisionsGenerator = (ScaleDivisionsGenerator<TData>)(object)d;
		if (!scaleDivisionsGenerator._privateBackingFieldForProperty_GeneratorHost_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisionsGenerator.IsFrozen)
			{
				scaleDivisionsGenerator._privateBackingFieldForProperty_GeneratorHost_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisionsGenerator).SetValue(GeneratorHostProperty, e.OldValue);
				scaleDivisionsGenerator._privateBackingFieldForProperty_GeneratorHost_RevertingDependencyPropertyChange_SL = false;
				scaleDivisionsGenerator.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisionsGenerator);
			}
			scaleDivisionsGenerator.OnSubpropertyChanged();
		}
	}

	private static void ScaleDivisionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ScaleDivisionsGenerator<TData> scaleDivisionsGenerator = (ScaleDivisionsGenerator<TData>)(object)d;
		if (!scaleDivisionsGenerator._privateBackingFieldForProperty_ScaleDivisions_RevertingDependencyPropertyChange_SL)
		{
			if (scaleDivisionsGenerator.IsFrozen)
			{
				scaleDivisionsGenerator._privateBackingFieldForProperty_ScaleDivisions_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)scaleDivisionsGenerator).SetValue(ScaleDivisionsProperty, e.OldValue);
				scaleDivisionsGenerator._privateBackingFieldForProperty_ScaleDivisions_RevertingDependencyPropertyChange_SL = false;
				scaleDivisionsGenerator.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", scaleDivisionsGenerator);
			}
			e.OldValue.SafeSubpropertyChanged(scaleDivisionsGenerator.ScaleDivisionsSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(scaleDivisionsGenerator.ScaleDivisionsSubpropertyChanged_SL, subscribe: true);
			scaleDivisionsGenerator.OnScaleDivisionsChanged((ScaleDivisions)e.OldValue, (ScaleDivisions)e.NewValue);
			scaleDivisionsGenerator.OnSubpropertyChanged();
		}
	}

	private void ScaleDivisionsSubpropertyChanged_SL(object sender, EventArgs e)
	{
		ScaleDivisions scaleDivisions = ScaleDivisions;
		OnScaleDivisionsChanged(scaleDivisions, scaleDivisions);
		OnSubpropertyChanged();
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	private void FreezeProperties()
	{
		Subdivisions.SafeFreeze();
		DependentDivisions.SafeFreeze();
		Scale.SafeFreeze();
		ScaleDivisions.SafeFreeze();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	private void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
