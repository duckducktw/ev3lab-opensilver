using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class MirroredPositiveDataMapper<TData, THelper, TOperations> : IRangeDataMapper<Mirror<TData>>, IDataMapper<Mirror<TData>>, IDataMapper, IProxy<IRangeDataMapper<TData>> where TOperations : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>, IOpFormat<TData>, IOpNumeric<TData>, IOpRatio<THelper>, IOpDigitPosition<TData>, IOpDigitPosition<THelper>, IOpAddition<TData, THelper>, IOpSubtraction<TData, THelper>, IOpScalarMultiplication<TData>, IOpScalarMultiplication<THelper>
{
	private EventHandler<DataMapperChangedEventArgs> _privateBackingFieldForEvent_DataMapperChanged;

	private static readonly TOperations _ops;

	private PositiveDataMapper<TData, THelper, TOperations> _underlyingDataMapper = new PositiveDataMapper<TData, THelper, TOperations>();

	public IRangeDataMapper<TData> UnderlyingDataMapper => _underlyingDataMapper;

	public TData Maximum
	{
		get
		{
			return Range.Maximum.Value;
		}
		set
		{
			Range = NationalInstruments.Controls.Range.Create(new Mirror<TData>(value, isMirrored: true), new Mirror<TData>(value, isMirrored: false));
		}
	}

	bool IProxy<IRangeDataMapper<TData>>.CanUpdate => false;

	IRangeDataMapper<TData> IProxy<IRangeDataMapper<TData>>.Value => _underlyingDataMapper;

	public Type DataType => typeof(Mirror<TData>);

	public bool IsInverted
	{
		get
		{
			return UnderlyingDataMapper.IsInverted;
		}
		set
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	public RangeAdjuster RangeAdjuster
	{
		get
		{
			return _underlyingDataMapper.RangeAdjuster;
		}
		set
		{
			_underlyingDataMapper.RangeAdjuster = value;
		}
	}

	public Range<Mirror<TData>> Range
	{
		get
		{
			Range<TData> range = UnderlyingDataMapper.Range;
			return CreateMirrorRange(range);
		}
		set
		{
			Range<TData> range = CreateUnMirroredRange(value);
			UnderlyingDataMapper.Range = range;
		}
	}

	IDataTypeDescriptor<Mirror<TData>> IDataMapper<Mirror<TData>>.Descriptor => default(MirrorDescriptor<TData, TOperations>);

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

	protected virtual void OnDataMapperChanged(DataMapperChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<DataMapperChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DataMapperChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the DataMapperChanged event.")]
	protected void OnDataMapperChanged(string source)
	{
		DataMapperChangedEventArgs e = new DataMapperChangedEventArgs(source);
		OnDataMapperChanged(e);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static MirroredPositiveDataMapper()
	{
		_ops = default;
		DataTypeDescriptors.InstantiateType = (Type type) => Activator.CreateInstance(type);
	}

	void IProxy<IRangeDataMapper<TData>>.Update(IRangeDataMapper<TData> value)
	{
		throw ExceptionBuilderBase.NotSupported();
	}

	public void Transform(double panFactor, double zoomFactor)
	{
		_underlyingDataMapper.Transform(panFactor, zoomFactor);
	}

	public bool CanAcceptRange(Range<Mirror<TData>> range)
	{
		if (_ops.Compare(range.Maximum.Value, range.Minimum.Value) == 0 && range.Minimum.IsMirrored)
		{
			return !range.Maximum.IsMirrored;
		}
		return false;
	}

	public Range<Mirror<TData>> CoerceRange(Range<Mirror<TData>> range)
	{
		return RangeInBounds(range) ? range : GetValidRange(range);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Range<Mirror<TData>> GetValidRange(Range<Mirror<TData>> range)
	{
		if (range.IsInfinite)
		{
			return Default<Mirror<TData>>.Range;
		}
		TData value = ((_ops.Compare(range.Minimum.Value, range.Maximum.Value) <= 0) ? range.Maximum.Value : range.Minimum.Value);
		return new Range<Mirror<TData>>(new Mirror<TData>(value, isMirrored: true), new Mirror<TData>(value, isMirrored: false));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool RangeInBounds(Range<Mirror<TData>> range)
	{
		if (_ops.Compare(range.Minimum.Value, range.Maximum.Value) == 0 && range.Minimum.IsMirrored && !range.Maximum.IsMirrored && !range.IsInfinite)
		{
			return !range.IsEmpty;
		}
		return false;
	}

	public bool Contains(Mirror<TData> value)
	{
		return _underlyingDataMapper.Contains(value.Value);
	}

	public void AdjustRange(BufferCollection<Mirror<TData>> data)
	{
		TData val = _ops.Zero;
		foreach (Buffer<Mirror<TData>> datum in data)
		{
			foreach (Mirror<TData> item in datum)
			{
				val = ((_ops.Compare(item.Value, val) > 0) ? item.Value : val);
			}
		}
		if (_ops.Compare(val, _ops.Zero) > 0)
		{
			Range = new Range<Mirror<TData>>(new Mirror<TData>(val, isMirrored: true), new Mirror<TData>(val, isMirrored: false));
		}
	}

	public Buffer<double> Map(Buffer<Mirror<TData>> values)
	{
		double[] array = new double[values.Size];
		int num = 0;
		foreach (Mirror<TData> value in values)
		{
			array[num] = Map(value);
			num++;
		}
		return array.ToBuffer();
	}

	public double Map(Mirror<TData> value)
	{
		double num = _underlyingDataMapper.Map(value.Value) / 2.0;
		if (!value.IsMirrored)
		{
			return 0.5 + num;
		}
		return 0.5 - num;
	}

	public Buffer<Mirror<TData>> InverseMap(Buffer<double> relativeValues, Unit unit)
	{
		double[] array = new double[relativeValues.Size];
		int num = 0;
		foreach (double relativeValue in relativeValues)
		{
			double num2 = relativeValue;
			double num3 = ((num2 <= 0.5) ? (0.5 - num2) : (num2 - 0.5));
			num3 *= 2.0;
			array[num] = num3;
			num++;
		}
		Buffer<TData> buffer = _underlyingDataMapper.InverseMap(array.ToBuffer(), unit);
		Mirror<TData>[] array2 = new Mirror<TData>[buffer.Size];
		num = 0;
		foreach (TData item in buffer)
		{
			bool isMirrored = relativeValues[num] < 0.5;
			ref Mirror<TData> reference = ref array2[num];
			reference = new Mirror<TData>(item, isMirrored);
			num++;
		}
		return array2.ToBuffer();
	}

	public bool TryInverseMap(double relativeValue, out Mirror<TData> value)
	{
		bool isMirrored = false;
		double num;
		if (relativeValue < 0.5)
		{
			num = 0.5 - relativeValue;
			isMirrored = true;
		}
		else
		{
			num = relativeValue - 0.5;
		}
		num *= 2.0;
		bool result = _underlyingDataMapper.TryInverseMap(num, out var value2);
		value = new Mirror<TData>(value2, isMirrored);
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Range<Mirror<TData>> CreateMirrorRange(Range<TData> underlyingRange)
	{
		Mirror<TData> maximum = new Mirror<TData>(underlyingRange.Maximum, isMirrored: false);
		Mirror<TData> minimum = new Mirror<TData>(underlyingRange.Maximum, isMirrored: true);
		return new Range<Mirror<TData>>(minimum, maximum);
	}

	private Range<TData> CreateUnMirroredRange(Range<Mirror<TData>> value)
	{
		if (_ops.Compare(value.Minimum.Value, _underlyingDataMapper.Maximum) == 0)
		{
			return new Range<TData>(_ops.Zero, value.Maximum.Value);
		}
		return new Range<TData>(_ops.Zero, value.Minimum.Value);
	}
}
