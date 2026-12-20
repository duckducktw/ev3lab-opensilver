using System.ComponentModel;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls;

public class SingleGlassTank : GlassTank<float>
{
	[TypeConverter(typeof(PrimitiveConverter<float>))]
	[Category("Value")]
	public sealed override float Value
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

	[TypeConverter(typeof(PrimitiveConverter<float>))]
	[Category("Behavior")]
	public sealed override float Interval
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
	[TypeConverter(typeof(PrimitiveConverter<float>))]
	public sealed override float Minimum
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
	[TypeConverter(typeof(PrimitiveConverter<float>))]
	public sealed override float Maximum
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

	public SingleGlassTank()
	{
		base.DefaultStyleKey = typeof(SingleGlassTank);
	}
}
