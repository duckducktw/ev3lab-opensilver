using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<RelativeOrientation>))]
public abstract class RelativeOrientation : EnumObject
{
	private sealed class NoneImpl : RelativeOrientation
	{
		public static readonly NoneImpl Instance = new NoneImpl();

		public override string Name => "None";

		private NoneImpl()
		{
		}

		public override double GetRotationAngle(double baseAngle)
		{
			return 0.0;
		}
	}

	private sealed class NaturalImpl : RelativeOrientation
	{
		public static readonly NaturalImpl Instance = new NaturalImpl();

		private static readonly Range<double> _leftVertical = Range.Create(225.0, 315.0);

		private static readonly Range<double> _rightVertical = Range.Create(45.0, 135.0);

		public override string Name => "Natural";

		private NaturalImpl()
		{
		}

		public override double GetRotationAngle(double baseAngle)
		{
			double value = AngleUtility.ModAngleToBetween0And360(baseAngle);
			if (_leftVertical.Contains(value))
			{
				return -90.0;
			}
			if (_rightVertical.Contains(value))
			{
				return 90.0;
			}
			return 0.0;
		}
	}

	private sealed class PerpendicularImpl : RelativeOrientation
	{
		public static readonly PerpendicularImpl Instance = new PerpendicularImpl();

		public override string Name => "Perpendicular";

		private PerpendicularImpl()
		{
		}

		public override double GetRotationAngle(double baseAngle)
		{
			return baseAngle;
		}
	}

	private sealed class OffsetImpl : RelativeOrientation
	{
		private readonly double _offset;

		public override string Name => "Offset";

		public OffsetImpl(double offset)
		{
			_offset = offset;
		}

		public override string ToString()
		{
			return Name + ": " + _offset;
		}

		protected override int CompareParameters(EnumObject other)
		{
			OffsetImpl offsetImpl = other.AssertType<OffsetImpl>(new string[0]);
			double offset = _offset;
			return offset.CompareTo(offsetImpl._offset);
		}

		public override double GetRotationAngle(double baseAngle)
		{
			return baseAngle + _offset;
		}
	}

	public static RelativeOrientation None => NoneImpl.Instance;

	public static RelativeOrientation Natural => NaturalImpl.Instance;

	public static RelativeOrientation Perpendicular => PerpendicularImpl.Instance;

	public sealed override Type UnderlyingType => typeof(RelativeOrientation);

	public static RelativeOrientation CreateOffset(double offsetAngle)
	{
		return new OffsetImpl(offsetAngle);
	}

	public abstract double GetRotationAngle(double baseAngle);

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "d", Justification = "TODO")]
	internal static object CoerceDependencyProperty(DependencyObject d, object baseValue)
	{
		return baseValue ?? None;
	}
}
