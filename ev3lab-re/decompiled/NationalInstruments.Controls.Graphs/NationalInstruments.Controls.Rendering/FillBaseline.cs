using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

[TypeConverter(typeof(EnumObjectConverter<FillBaseline>))]
public abstract class FillBaseline : EnumObject
{
	private sealed class ValueImpl : FillBaseline
	{
		public static readonly ValueImpl NegativeInfinityInstance = new ValueImpl(double.NegativeInfinity);

		public static readonly ValueImpl PositiveInfinityInstance = new ValueImpl(double.PositiveInfinity);

		public static readonly ValueImpl ZeroInstance = new ValueImpl(0.0);

		private readonly double _value;

		private readonly string _name;

		public override string Name => _name;

		private ValueImpl(double value)
		{
			_value = value;
			if (double.IsNegativeInfinity(value))
			{
				_name = "NegativeInfinity";
			}
			else if (double.IsPositiveInfinity(value))
			{
				_name = "PositiveInfinity";
			}
			else
			{
				_name = "Zero";
			}
		}

		public override DataDimensionSource GetDataSource()
		{
			return DataDimensionSource.FromDefaultValue(_value);
		}

		public override RelativeDataCollection GetExampleData(RelativeDataCollection initialData)
		{
			Buffer<double> buffer = initialData[0];
			Buffer<double> buffer2 = initialData[1];
			double yBaseline = GetYBaseline(_value);
			return new RelativeDataCollection(buffer, buffer2, buffer, buffer2.Select((double d) => yBaseline).ToArray().ToBuffer());
		}

		private static double GetYBaseline(double value)
		{
			if (value == 0.0)
			{
				return 0.5;
			}
			if (double.IsNegativeInfinity(value))
			{
				return 0.0;
			}
			return 1.0;
		}
	}

	private sealed class PlotImpl : FillBaseline
	{
		private readonly int _plotIndex;

		public override string Name => "Plot";

		public override int? PlotIndex => _plotIndex;

		public PlotImpl(int plotIndex)
		{
			_plotIndex = plotIndex;
		}

		public override RelativeDataCollection GetExampleData(RelativeDataCollection initialData)
		{
			Buffer<double> buffer = initialData[0];
			Buffer<double> buffer2 = initialData[1];
			return new RelativeDataCollection(buffer, buffer2, buffer, buffer2.Select((double d) => 0.5 * d).ToArray().ToBuffer());
		}

		public override DataDimensionSource GetDataSource()
		{
			return DataDimensionSource.FromPlot(_plotIndex, 1);
		}

		public override string ToString()
		{
			return Name + ": " + _plotIndex;
		}

		public override bool Equals(object obj)
		{
			PlotImpl plotImpl = obj as PlotImpl;
			if (!object.ReferenceEquals(plotImpl, null))
			{
				return plotImpl._plotIndex == _plotIndex;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return _plotIndex;
		}
	}

	public static FillBaseline NegativeInfinity => ValueImpl.NegativeInfinityInstance;

	public static FillBaseline PositiveInfinity => ValueImpl.PositiveInfinityInstance;

	public static FillBaseline Zero => ValueImpl.ZeroInstance;

	public sealed override Type UnderlyingType => typeof(FillBaseline);

	public virtual int? PlotIndex => null;

	internal static FillBaseline CreatePlotBaseline(int plotIndex)
	{
		plotIndex.GuardParam("index").NonNegative();
		return new PlotImpl(plotIndex);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public abstract DataDimensionSource GetDataSource();

	public abstract RelativeDataCollection GetExampleData(RelativeDataCollection initialData);

	internal FillBaseline()
	{
	}
}
