using System;
using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

[CLSCompliant(false)]
public class UInt32GlassTank : GlassTank<uint>
{
	[Category("Value")]
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	public sealed override uint Value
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	public sealed override uint Interval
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

	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	[Category("Behavior")]
	public sealed override uint Minimum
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

	[Category("Behavior")]
	[TypeConverter(typeof(PrimitiveConverter<uint>))]
	public sealed override uint Maximum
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

	public UInt32GlassTank()
	{
		base.DefaultStyleKey = typeof(UInt32GlassTank);
	}
}
