using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[CLSCompliant(false)]
[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "Needed by LV.")]
public class UInt16Tank : Tank<ushort>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	public sealed override ushort Value
	{
		get
		{
			return base.Value;
		}
		set
		{
			base.Value = value;
		}
	}

	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	[Category("Behavior")]
	public sealed override ushort Interval
	{
		get
		{
			return base.Interval;
		}
		set
		{
			base.Interval = value;
		}
	}

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	public sealed override ushort Minimum
	{
		get
		{
			return base.Minimum;
		}
		set
		{
			base.Minimum = value;
		}
	}

	[TypeConverter(typeof(PrimitiveConverter<ushort>))]
	[Category("Behavior")]
	public sealed override ushort Maximum
	{
		get
		{
			return base.Maximum;
		}
		set
		{
			base.Maximum = value;
		}
	}

	public UInt16Tank()
	{
		base.DefaultStyleKey = typeof(UInt16Tank);
	}
}
