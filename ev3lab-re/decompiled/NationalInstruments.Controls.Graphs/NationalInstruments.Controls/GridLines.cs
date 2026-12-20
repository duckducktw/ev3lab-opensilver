using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class GridLines : DependencyObject, IFreezable
{
	private static readonly Color _defaultGridLineColor;

	private static readonly RenderTargetOptionsCreator _visualOptionsCreator;

	private RenderTargetOptions _options;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeDashArrayProperty;

	public static readonly DependencyProperty StrokeDashCapProperty;

	public static readonly DependencyProperty StrokeDashOffsetProperty;

	public static readonly DependencyProperty StrokeEndLineCapProperty;

	public static readonly DependencyProperty StrokeStartLineCapProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	private bool _privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	private RenderTargetOptions Options
	{
		get
		{
			if (_options == null)
			{
				_options = _visualOptionsCreator.CreateOptions((DependencyObject)(object)this);
			}
			return _options;
		}
	}

	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Matches existing Stroke property pattern.")]
	public DoubleCollection StrokeDashArray
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(StrokeDashArrayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashArrayProperty, (object)value);
		}
	}

	public PenLineCap StrokeDashCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeDashCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeDashCapProperty, (object)value);
		}
	}

	public double StrokeDashOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeDashOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashOffsetProperty, (object)value);
		}
	}

	public PenLineCap StrokeEndLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeEndLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeEndLineCapProperty, (object)value);
		}
	}

	public PenLineCap StrokeStartLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeStartLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeStartLineCapProperty, (object)value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeThicknessProperty, (object)value);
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

	private static void InitializeType()
	{
		_visualOptionsCreator.AddSetting(RenderTargetOptionsSetting.ZIndex, -10).AddSetting(RenderTargetOptionsSetting.EnableHitTesting, false).AddProperty(RenderTargetOptionsProperty.Stroke, StrokeProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashArray, StrokeDashArrayProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashCap, StrokeDashCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeDashOffset, StrokeDashOffsetProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeThickness, StrokeThicknessProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeStartLineCap, StrokeStartLineCapProperty)
			.AddProperty(RenderTargetOptionsProperty.StrokeEndLineCap, StrokeEndLineCapProperty);
	}

	public virtual GridLinesRenderer<TData> GetRenderer<TData>(IDataMapper<TData> dataMapper, bool drawMinimumGridLine, bool drawMaximumGridLine)
	{
		return new GridLinesRenderer<TData>(Options, dataMapper, drawMinimumGridLine, drawMaximumGridLine);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static GridLines()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0051: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected Obj, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		_defaultGridLineColor = Color.FromArgb((byte)64, (byte)0, (byte)0, (byte)176);
		_visualOptionsCreator = new RenderTargetOptionsCreator();
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(GridLines), new PropertyMetadata((object)new SolidColorBrush(_defaultGridLineColor), (PropertyChangedCallback)StrokeChangedShim));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(GridLines), new PropertyMetadata((object)null, (PropertyChangedCallback)StrokeDashArrayChangedShim));
		StrokeDashCapProperty = DependencyProperty.Register("StrokeDashCap", typeof(PenLineCap), typeof(GridLines), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeDashCapChangedShim));
		StrokeDashOffsetProperty = DependencyProperty.Register("StrokeDashOffset", typeof(double), typeof(GridLines), new PropertyMetadata((object)0.0, (PropertyChangedCallback)StrokeDashOffsetChangedShim));
		StrokeEndLineCapProperty = DependencyProperty.Register("StrokeEndLineCap", typeof(PenLineCap), typeof(GridLines), new PropertyMetadata((object)(PenLineCap)1, (PropertyChangedCallback)StrokeEndLineCapChangedShim));
		StrokeStartLineCapProperty = DependencyProperty.Register("StrokeStartLineCap", typeof(PenLineCap), typeof(GridLines), new PropertyMetadata((object)(PenLineCap)1, (PropertyChangedCallback)StrokeStartLineCapChangedShim));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(GridLines), new PropertyMetadata((object)1.0, (PropertyChangedCallback)StrokeThicknessChangedShim));
		InitializeType();
	}

	private static void StrokeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_Stroke_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			e.OldValue.SafeSubpropertyChanged(gridLines.StrokeSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(gridLines.StrokeSubpropertyChanged_SL, subscribe: true);
			gridLines.OnSubpropertyChanged();
		}
	}

	private void StrokeSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashArrayChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeDashArrayProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeDashArray_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			e.OldValue.SafeSubpropertyChanged(gridLines.StrokeDashArraySubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(gridLines.StrokeDashArraySubpropertyChanged_SL, subscribe: true);
			gridLines.OnSubpropertyChanged();
		}
	}

	private void StrokeDashArraySubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void StrokeDashCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeDashCapProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				gridLines._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeDashCapProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeDashCap'.", newValue);
			}
			gridLines.OnSubpropertyChanged();
		}
	}

	private static void StrokeDashOffsetChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeDashOffsetProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeDashOffset_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			gridLines.OnSubpropertyChanged();
		}
	}

	private static void StrokeEndLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeEndLineCapProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			gridLines.OnSubpropertyChanged();
		}
	}

	private static void StrokeStartLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeStartLineCapProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			gridLines.OnSubpropertyChanged();
		}
	}

	private static void StrokeThicknessChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GridLines gridLines = (GridLines)(object)d;
		if (!gridLines._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL)
		{
			if (gridLines.IsFrozen)
			{
				gridLines._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)gridLines).SetValue(StrokeThicknessProperty, e.OldValue);
				gridLines._privateBackingFieldForProperty_StrokeThickness_RevertingDependencyPropertyChange_SL = false;
				gridLines.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", gridLines);
			}
			gridLines.OnSubpropertyChanged();
		}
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

	protected virtual void FreezeProperties()
	{
		Stroke.SafeFreeze<Brush>();
		StrokeDashArray.SafeFreeze<DoubleCollection>();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	protected void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
