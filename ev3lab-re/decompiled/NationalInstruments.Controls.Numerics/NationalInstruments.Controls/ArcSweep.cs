using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(ArcSweepConverter))]
public sealed class ArcSweep : DependencyObject, IFreezable, IFormattable
{
	private const double DefaultStartAngle = 225.0;

	private const double DefaultSweepAngle = -270.0;

	public static readonly DependencyProperty StartAngleProperty;

	public static readonly DependencyProperty SweepAngleProperty;

	private bool _privateBackingFieldForProperty_StartAngle_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_SweepAngle_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	[Category("Layout")]
	public double StartAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StartAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StartAngleProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double SweepAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SweepAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SweepAngleProperty, (object)value);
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

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ArcSweep()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		StartAngleProperty = DependencyProperty.Register("StartAngle", typeof(double), typeof(ArcSweep), new PropertyMetadata((object)225.0, (PropertyChangedCallback)StartAngleChangedShim));
		SweepAngleProperty = DependencyProperty.Register("SweepAngle", typeof(double), typeof(ArcSweep), new PropertyMetadata((object)(-270.0), (PropertyChangedCallback)SweepAngleChangedShim));
	}

	private static void StartAngleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArcSweep arcSweep = (ArcSweep)(object)d;
		if (arcSweep._privateBackingFieldForProperty_StartAngle_RevertingDependencyPropertyChange_SL)
		{
			return;
		}
		if (arcSweep.IsFrozen)
		{
			arcSweep._privateBackingFieldForProperty_StartAngle_RevertingDependencyPropertyChange_SL = true;
			((DependencyObject)arcSweep).SetValue(StartAngleProperty, e.OldValue);
			arcSweep._privateBackingFieldForProperty_StartAngle_RevertingDependencyPropertyChange_SL = false;
			arcSweep.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", arcSweep);
		}
		object newValue = e.NewValue;
		object obj = StartAngleCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arcSweep).SetValue(StartAngleProperty, obj);
			return;
		}
		if (!DependencyPropertyCallbacks.IsNotSpecialValue<double>(newValue))
		{
			arcSweep._privateBackingFieldForProperty_StartAngle_RevertingDependencyPropertyChange_SL = true;
			((DependencyObject)arcSweep).SetValue(StartAngleProperty, e.OldValue);
			arcSweep._privateBackingFieldForProperty_StartAngle_RevertingDependencyPropertyChange_SL = false;
			newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StartAngle'.", newValue);
		}
		arcSweep.OnSubpropertyChanged();
	}

	private static void SweepAngleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArcSweep arcSweep = (ArcSweep)(object)d;
		if (arcSweep._privateBackingFieldForProperty_SweepAngle_RevertingDependencyPropertyChange_SL)
		{
			return;
		}
		if (arcSweep.IsFrozen)
		{
			arcSweep._privateBackingFieldForProperty_SweepAngle_RevertingDependencyPropertyChange_SL = true;
			((DependencyObject)arcSweep).SetValue(SweepAngleProperty, e.OldValue);
			arcSweep._privateBackingFieldForProperty_SweepAngle_RevertingDependencyPropertyChange_SL = false;
			arcSweep.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", arcSweep);
		}
		object newValue = e.NewValue;
		object obj = SweepAngleCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arcSweep).SetValue(SweepAngleProperty, obj);
			return;
		}
		if (!DependencyPropertyCallbacks.IsNotSpecialValue<double>(newValue))
		{
			arcSweep._privateBackingFieldForProperty_SweepAngle_RevertingDependencyPropertyChange_SL = true;
			((DependencyObject)arcSweep).SetValue(SweepAngleProperty, e.OldValue);
			arcSweep._privateBackingFieldForProperty_SweepAngle_RevertingDependencyPropertyChange_SL = false;
			newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'SweepAngle'.", newValue);
		}
		arcSweep.OnSubpropertyChanged();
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

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Implemented as part of SL Freezable pattern.")]
	private void FreezeProperties()
	{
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

	public ArcSweep()
	{
	}

	public ArcSweep(double startAngle, double sweepAngle)
	{
		startAngle.GuardParam("startAngle").NotSpecialValue();
		sweepAngle.GuardParam("sweepAngle").NotSpecialValue();
		StartAngle = startAngle;
		SweepAngle = sweepAngle;
	}

	public override string ToString()
	{
		return ToString(string.Empty, null);
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return ToString(string.Empty, formatProvider);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		string listSeparator = ConversionUtility.GetListSeparator(formatProvider);
		string format2 = ((string.IsNullOrEmpty(format) || format.Equals("G", StringComparison.OrdinalIgnoreCase)) ? "{0:G}{2}{1:G}" : "{0:G}{2}{1:G}".Replace("G", format));
		return string.Format(formatProvider, format2, new object[3] { StartAngle, SweepAngle, listSeparator });
	}

	public static ArcSweep Parse(string value)
	{
		return Parse(value, null);
	}

	public static ArcSweep Parse(string value, IFormatProvider formatProvider)
	{
		value.GuardParam("value").NotNull();
		if (TryParse(value, formatProvider, out var arcSweep))
		{
			return arcSweep;
		}
		throw ExceptionBuilderBase.Format();
	}

	public static bool TryParse(string value, out ArcSweep arcSweep)
	{
		return TryParse(value, null, out arcSweep);
	}

	public static bool TryParse(string value, IFormatProvider formatProvider, out ArcSweep arcSweep)
	{
		value.GuardParam("value").NotNull();
		bool flag = false;
		arcSweep = null;
		string listSeparator = ConversionUtility.GetListSeparator(formatProvider);
		string[] array = value.Split(new string[1] { listSeparator }, StringSplitOptions.None);
		if (array.Length == 2)
		{
			double result = 0.0;
			flag = double.TryParse(array[0], out var result2) && !result2.IsSpecialValue() && double.TryParse(array[1], out result) && !result.IsSpecialValue();
			if (flag)
			{
				arcSweep = new ArcSweep(result2, result);
			}
		}
		return flag;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "d", Justification = "Matches CoerceValueCallback delegate signature.")]
	private static object StartAngleCoerce(DependencyObject d, object value)
	{
		double angle = value.AssertType<double>(new string[0]);
		double num = AngleUtility.ModAngleToBetween0And360(angle);
		return num;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "d", Justification = "Matches CoerceValueCallback delegate signature.")]
	private static object SweepAngleCoerce(DependencyObject d, object value)
	{
		double angle = value.AssertType<double>(new string[0]);
		double num = AngleUtility.ModAngleToBetweenNegAndPos360(angle, inclusive: true);
		return num;
	}
}
