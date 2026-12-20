using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class NullableRangeEditor<TData> : Control where TData : struct
{
	private NullableNumericTextBox<TData> _minimumTextBox;

	private NullableNumericTextBox<TData> _maximumTextBox;

	private bool _rangeNowChanging;

	private static IOpBounded<TData> _descriptor;

	private static readonly Range<TData>? _defaultRange = GenerateDefaultRange();

	public static readonly DependencyProperty RangeProperty = DependencyProperty.Register("Range", typeof(Range<TData>?), typeof(NullableRangeEditor<TData>), new PropertyMetadata((object)_defaultRange, (PropertyChangedCallback)RangeChanged));

	public static readonly DependencyProperty AllowEmptyRangeProperty = DependencyProperty.Register("AllowEmptyRange", typeof(bool), typeof(NullableRangeEditor<TData>), new PropertyMetadata((object)false, (PropertyChangedCallback)AllowEmptyRangeChanged));

	public static readonly DependencyProperty AllowInfiniteRangeProperty = DependencyProperty.Register("AllowInfiniteRange", typeof(bool), typeof(NullableRangeEditor<TData>), new PropertyMetadata((object)true, (PropertyChangedCallback)AllowInfiniteRangeChanged));

	private static IOpBounded<TData> Descriptor
	{
		get
		{
			if (_descriptor == null)
			{
				_descriptor = (IOpBounded<TData>)DataTypeDescriptors.GetDescriptorInstance<TData>();
			}
			return _descriptor;
		}
	}

	public Range<TData>? Range
	{
		get
		{
			return (Range<TData>?)((DependencyObject)this).GetValue(RangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeProperty, (object)value);
		}
	}

	public bool AllowEmptyRange
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AllowEmptyRangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AllowEmptyRangeProperty, (object)value);
		}
	}

	public bool AllowInfiniteRange
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AllowInfiniteRangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AllowInfiniteRangeProperty, (object)value);
		}
	}

	public NullableRangeEditor()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += NullableRangeEditorLoaded;
	}

	private static bool TypeInheritsFromGenericTypeDefinition(Type type, Type genericTypeDefinition)
	{
		Type type2 = type;
		while ((object)type2 != null)
		{
			if (type2.IsGenericType)
			{
				Type genericTypeDefinition2 = type2.GetGenericTypeDefinition();
				if ((object)genericTypeDefinition2 == genericTypeDefinition)
				{
					return true;
				}
			}
			type2 = type2.BaseType;
		}
		return false;
	}

	private void NullableRangeEditorLoaded(object sender, RoutedEventArgs e)
	{
		PropertyEditor propertyEditor = VisualTreeWalker.FindAncestorOfType<PropertyEditor>((DependencyObject)(object)this);
		if (propertyEditor == null)
		{
			return;
		}
		foreach (IPropertyEdit inspectedObject in propertyEditor.InspectedObjects)
		{
			if (TypeInheritsFromGenericTypeDefinition(inspectedObject.ReflectedType, typeof(FiniteNumericControl<, >)))
			{
				AllowInfiniteRange = false;
				break;
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		NullableNumericTextBox<TData> minimumTextBox = _minimumTextBox;
		_minimumTextBox = base.GetTemplateChild("PART_Minimum") as NullableNumericTextBox<TData>;
		NullableNumericTextBox<TData> maximumTextBox = _maximumTextBox;
		_maximumTextBox = base.GetTemplateChild("PART_Maximum") as NullableNumericTextBox<TData>;
		OnRangeChanged(Range);
		InitializeTextBox(minimumTextBox, _minimumTextBox);
		InitializeTextBox(maximumTextBox, _maximumTextBox);
	}

	private void InitializeTextBox(NullableNumericTextBox<TData> oldEditTextBox, NullableNumericTextBox<TData> newTextBox)
	{
		if (oldEditTextBox != null)
		{
			oldEditTextBox.ValueChanged -= TextBoxValueChanged;
		}
		if (newTextBox != null)
		{
			newTextBox.ValueChanged += TextBoxValueChanged;
		}
	}

	private void TextBoxValueChanged(object sender, ValueChangedEventArgs<TData?> e)
	{
		if (_rangeNowChanging)
		{
			return;
		}
		if (!e.NewValue.HasValue)
		{
			OnRangeChanged(Range);
			return;
		}
		TData value = e.NewValue.Value;
		IOpInfinity<TData> opInfinity = Descriptor as IOpInfinity<TData>;
		Range<TData> value2;
		try
		{
			if (sender == _minimumTextBox)
			{
				TData maximum;
				if (Range.HasValue)
				{
					maximum = Range.Value.Maximum;
				}
				else
				{
					maximum = ((!AllowInfiniteRange || opInfinity == null) ? Descriptor.MaxValue : opInfinity.Infinity);
				}
				value2 = new Range<TData>(value, maximum);
			}
			else
			{
				TData minimum;
				if (Range.HasValue)
				{
					minimum = Range.Value.Minimum;
				}
				else if (!AllowInfiniteRange || opInfinity == null)
				{
					minimum = Descriptor.MinValue;
				}
				else
				{
					minimum = ((!(Descriptor is IOpSigned<TData> opSigned)) ? Descriptor.MinValue : opSigned.Negate(opInfinity.Infinity));
				}
				value2 = new Range<TData>(minimum, value);
			}
		}
		catch (Exception)
		{
			OnRangeChanged(Range);
			return;
		}
		if ((!AllowEmptyRange && value2.IsEmpty) || (!AllowInfiniteRange && value2.IsInfinite))
		{
			OnRangeChanged(Range);
		}
		else
		{
			Range = value2;
		}
	}

	private static Range<TData>? GenerateDefaultRange()
	{
		NumericTextBox<TData> numericTextBox = new NumericTextBox<TData>();
		return numericTextBox.Range;
	}

	private static void RangeChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		NullableRangeEditor<TData> nullableRangeEditor = (NullableRangeEditor<TData>)sender;
		nullableRangeEditor.OnRangeChanged((Range<TData>?)args.NewValue);
	}

	protected virtual void OnRangeChanged(Range<TData>? newValue)
	{
		if (newValue.HasValue)
		{
			if (!AllowInfiniteRange && newValue.Value.IsInfinite)
			{
				Range = null;
				return;
			}
			if (!AllowEmptyRange && newValue.Value.IsEmpty)
			{
				Range = null;
				return;
			}
		}
		_rangeNowChanging = true;
		if (_minimumTextBox != null)
		{
			_minimumTextBox.Value = ((!newValue.HasValue) ? ((TData?)null) : new TData?(newValue.Value.Minimum));
		}
		if (_maximumTextBox != null)
		{
			_maximumTextBox.Value = ((!newValue.HasValue) ? ((TData?)null) : new TData?(newValue.Value.Maximum));
		}
		_rangeNowChanging = false;
	}

	private static void AllowEmptyRangeChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		NullableRangeEditor<TData> nullableRangeEditor = (NullableRangeEditor<TData>)sender;
		nullableRangeEditor.OnAllowEmptyRangeChanged();
	}

	protected virtual void OnAllowEmptyRangeChanged()
	{
		if (!AllowEmptyRange && Range.HasValue && Range.Value.IsEmpty)
		{
			Range = null;
		}
	}

	private static void AllowInfiniteRangeChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		NullableRangeEditor<TData> nullableRangeEditor = (NullableRangeEditor<TData>)sender;
		nullableRangeEditor.OnAllowInfiniteRangeChanged();
	}

	protected virtual void OnAllowInfiniteRangeChanged()
	{
		if (!AllowInfiniteRange && Range.HasValue && Range.Value.IsInfinite)
		{
			Range = null;
		}
	}

	static NullableRangeEditor()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
	}
}
