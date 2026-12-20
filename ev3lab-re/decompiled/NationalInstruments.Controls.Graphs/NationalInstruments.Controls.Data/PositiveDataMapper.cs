using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

[SuppressMessage("Microsoft.Design", "CA1005:AvoidExcessiveParametersOnGenericTypes", Justification = "Required for strongly-typed math operations")]
public sealed class PositiveDataMapper<TData, THelper, TOperations> : IRangeDataMapper<TData>, IDataMapper<TData>, IDataMapper where TOperations : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>, IOpNumeric<TData>, IOpDigitPosition<TData>, IOpDigitPosition<THelper>, IOpAddition<TData, THelper>, IOpSubtraction<TData, THelper>, IOpScalarMultiplication<TData>, IOpScalarMultiplication<THelper>, IOpRatio<THelper>
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Descriptors are immutable.")]
	private static readonly TOperations _ops = default;

	private readonly LinearRangeDataMapper<TData, THelper, TOperations> _dataMapper = new LinearRangeDataMapper<TData, THelper, TOperations>();

	private EventHandler<DataMapperChangedEventArgs> _privateBackingFieldForEvent_DataMapperChanged;

	public Type DataType => typeof(TData);

	public TData Maximum
	{
		get
		{
			return _dataMapper.Range.Maximum;
		}
		set
		{
			_dataMapper.Range = new Range<TData>(_dataMapper.Range.Minimum, value, _ops);
		}
	}

	public RangeAdjuster RangeAdjuster
	{
		get
		{
			return _dataMapper.RangeAdjuster;
		}
		set
		{
			_dataMapper.RangeAdjuster = value;
		}
	}

	public IDataTypeDescriptor<TData> Descriptor => _dataMapper.Descriptor;

	Range<TData> IRangeDataMapper<TData>.Range
	{
		get
		{
			return _dataMapper.Range;
		}
		set
		{
			value.GuardParam("value").Satisfies(CanAcceptRange(value), "Range must be valid and have a zero minimum.", new object[0]);
			_dataMapper.Range = value;
		}
	}

	bool IRangeDataMapper<TData>.IsInverted
	{
		get
		{
			return _dataMapper.IsInverted;
		}
		set
		{
			if (value)
			{
				throw ExceptionBuilderBase.NotSupported();
			}
		}
	}

	public event EventHandler<DataMapperChangedEventArgs> DataMapperChanged
	{
		add
		{
			_privateBackingFieldForEvent_DataMapperChanged = (EventHandler<DataMapperChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_DataMapperChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DataMapperChanged = (EventHandler<DataMapperChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_DataMapperChanged, value);
		}
	}

	public PositiveDataMapper()
	{
		_dataMapper.DataMapperChanged += InternalDataMapperChanged;
	}

	public Buffer<double> Map(Buffer<TData> values)
	{
		return _dataMapper.Map(values);
	}

	public double Map(TData value)
	{
		return _dataMapper.Map(value);
	}

	public Buffer<TData> InverseMap(Buffer<double> relativeValues, Unit unit)
	{
		return _dataMapper.InverseMap(relativeValues, unit);
	}

	public bool TryInverseMap(double relativeValue, out TData value)
	{
		return _dataMapper.TryInverseMap(relativeValue, out value);
	}

	public bool CanAcceptRange(Range<TData> range)
	{
		if (_ops.Compare(range.Minimum, _ops.Zero) == 0 && !range.IsInfinite)
		{
			return !range.IsEmpty;
		}
		return false;
	}

	public override string ToString()
	{
		return "PositiveDataMapper<{0}>: Maximum={1}".FormatWithCurrentCulture(typeof(TData).GetDisplayName(), Maximum);
	}

	public Range<TData> CoerceRange(Range<TData> range)
	{
		return CanAcceptRange(range) ? range : GetValidRange(range);
	}

	public bool Contains(TData value)
	{
		return _dataMapper.Contains(value);
	}

	public void AdjustRange(BufferCollection<TData> data)
	{
		RangeAdjuster fitExactly = RangeAdjuster.FitExactly;
		Range<TData> adjustedRange = fitExactly.GetAdjustedRange(data, _dataMapper);
		Range<TData> range = ((IRangeDataMapper<TData>)this).CoerceRange(adjustedRange);
		_dataMapper.Range = range;
	}

	public void Transform(double panFactor, double zoomFactor)
	{
		_dataMapper.Transform(0.0, zoomFactor);
	}

	private void InternalDataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		OnDataMapperChanged(e);
	}

	private static Range<TData> GetValidRange(Range<TData> range)
	{
		if (range.IsInfinite || _ops.Compare(range.Maximum, _ops.Zero) <= 0)
		{
			return Default<TData>.Range;
		}
		Range<TData> result = new Range<TData>(_ops.Zero, range.Maximum);
		return result;
	}

	private void OnDataMapperChanged(DataMapperChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<DataMapperChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DataMapperChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the DataMapperChanged event.")]
	private void OnDataMapperChanged(string source)
	{
		DataMapperChangedEventArgs e = new DataMapperChangedEventArgs(source);
		OnDataMapperChanged(e);
	}
}
