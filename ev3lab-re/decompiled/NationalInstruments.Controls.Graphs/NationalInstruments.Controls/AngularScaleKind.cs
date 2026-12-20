using System;
using System.ComponentModel;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<AngularScaleKind>))]
public abstract class AngularScaleKind : EnumObject
{
	private sealed class CustomScaleImpl : AngularScaleKind
	{
		private readonly string _tickSymbol;

		private readonly Range<double> _range;

		public override string Name => "Custom";

		public override string TickSymbol => _tickSymbol;

		public override Range<double> Range => _range;

		public CustomScaleImpl(double minimum, double maximum, string tickSymbol)
		{
			_tickSymbol = tickSymbol;
			_range = new Range<double>(minimum, maximum);
		}

		public override string ToString()
		{
			return Name + ": " + _range;
		}

		protected override int CompareParameters(EnumObject other)
		{
			CustomScaleImpl customScaleImpl = other.AssertType<CustomScaleImpl>(new string[0]);
			int num = _range.Minimum.CompareTo(customScaleImpl._range.Minimum);
			if (num == 0)
			{
				num = _range.Maximum.CompareTo(customScaleImpl._range.Maximum);
			}
			return num;
		}
	}

	private sealed class RadiansScale : AngularScaleKind
	{
		public static readonly RadiansScale Instance = new RadiansScale();

		private static readonly Range<double> _range = new Range<double>(0.0, AngleUtility.DegreesToRadians(360.0));

		public override string Name => "Radians";

		public override string TickSymbol => "π";

		public override Range<double> Range => _range;
	}

	private sealed class DegreesScale : AngularScaleKind
	{
		public static readonly DegreesScale Instance = new DegreesScale();

		private static readonly Range<double> _range = new Range<double>(0.0, 360.0);

		public override string Name => "Degrees";

		public override string TickSymbol => "°";

		public override Range<double> Range => _range;
	}

	private const string PISymbol = "π";

	private const string DegreesSymbol = "°";

	public static AngularScaleKind Radians => RadiansScale.Instance;

	public static AngularScaleKind Degrees => DegreesScale.Instance;

	public abstract string TickSymbol { get; }

	public abstract Range<double> Range { get; }

	public sealed override Type UnderlyingType => typeof(AngularScaleKind);

	public static AngularScaleKind CreateCustomScale(double min, double max, string tickSymbol)
	{
		return new CustomScaleImpl(min, max, tickSymbol);
	}
}
