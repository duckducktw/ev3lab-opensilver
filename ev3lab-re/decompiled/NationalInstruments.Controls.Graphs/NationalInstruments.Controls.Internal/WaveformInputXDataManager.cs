using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class WaveformInputXDataManager<TData, TOffset, TOperations> : IInputData where TOperations : struct, IOpComparison<TData>, IOpComparison<TOffset>, IOpConversion<TData, double>, IOpConversion<TOffset, double>, IOpContinuous<TOffset>, IOpNumeric<TData>, IOpAddition<TData, TOffset>, IOpAddition<TOffset, TOffset>, IOpSubtraction<TData, TOffset>, IOpDivision<TData, TOffset>, IOpMultiplication<TData, TOffset>, IOpScalarMultiplication<TOffset>
{
	private static TOperations _ops = default;

	private TData _startValue;

	private TData _lastValue;

	private TData _previousValue;

	private int _insertionIndex;

	private int _numVals;

	private IWritableGraph _parent;

	private IScale _axis;

	private IPlot _plot;

	private Buffer<TData> _currentData = BufferPool.GetEmptyBuffer<TData>();

	public WaveformInputXDataManager(IWritableGraph parent, IScale axis, IPlot plot)
	{
		_parent = parent;
		_axis = axis;
		_plot = plot;
	}

	public IBuffer GetData()
	{
		if (_axis == null)
		{
			return BufferPool.GetEmptyBuffer<TData>();
		}
		TOffset interval = GetInterval<TOffset>(_axis, _plot);
		return SequenceBufferPool.CreateIntervalBuffer<TData, TOffset, TOperations>(_numVals, Unit.None, _startValue, interval, 1);
	}

	public AddDataInfo? AddData(double relativeValue, PlotAreaMouseAction mouseAction, AddDataInfo? insertionIndex)
	{
		TData value = GetValueOnInterval(_axis, _plot, relativeValue, useInterval: true);
		Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(_axis.GetDataMapper(_parent), out var _);
		if (!UpdateValueStates(relativeValue, ref value, mouseAction))
		{
			return null;
		}
		_ops.Compare(_previousValue, value);
		TOffset interval = GetInterval<TOffset>(_axis, _plot);
		int size = _currentData.Size;
		TData value2 = _ops.Add(_ops.Zero, _ops.Difference(_ops.Divide(_ops.One, interval), _ops.Zero));
		TData value3 = _ops.Multiply(value2, _ops.Difference(_lastValue, _startValue));
		_ops.TryConvert(value3, out var result2);
		_numVals = (int)Math.Round(result2) + 1;
		int num;
		if (_currentData.Size > 0 && _ops.Compare(value, _previousValue) != 0)
		{
			TData left;
			TData right;
			if (_ops.Compare(value, _previousValue) > 0)
			{
				left = value;
				right = _previousValue;
			}
			else
			{
				left = _previousValue;
				right = value;
			}
			TData value4 = _ops.Add(_ops.Zero, _ops.Difference(_ops.Divide(_ops.One, interval), _ops.Zero));
			TData value5 = _ops.Multiply(value4, _ops.Difference(left, right));
			_ops.TryConvert(value5, out var result3);
			num = (int)Math.Round(result3) + 1;
		}
		else
		{
			num = 1;
		}
		if (_currentData.BinarySearch(value, _ops, out _insertionIndex) == 0)
		{
			_insertionIndex = ~_insertionIndex;
		}
		int num2 = ((_insertionIndex < 0) ? (~_insertionIndex) : _insertionIndex);
		if (_numVals > 1 && _insertionIndex < 0)
		{
			TOffset right2 = _ops.Multiply(GetInterval<TOffset>(_axis, _plot), 0.5);
			if (num2 > 0 && ((num2 < _currentData.Size && ((_ops.Compare(_ops.Difference(value, _currentData[num2]), right2) < 0 && _ops.Compare(value, _currentData[num2]) > 0) || (_ops.Compare(_currentData[num2], value) > 0 && _ops.Compare(_ops.Difference(_currentData[num2], value), right2) > 0))) || (_ops.Compare(_ops.Difference(value, _currentData[_currentData.Size - 1]), right2) < 0 && _ops.Compare(value, _currentData[_currentData.Size - 1]) > 0)))
			{
				num2--;
				_insertionIndex++;
			}
		}
		int previousIndex = _insertionIndex;
		if (_numVals > 1)
		{
			previousIndex = ((_ops.Compare(value, _previousValue) <= 0) ? (num2 + num - 1) : Math.Max(num2 - num + 1, 0));
		}
		_currentData = SequenceBufferPool.CreateIntervalBuffer<TData, TOffset, TOperations>(_numVals, Unit.None, _startValue, interval, 1);
		size = _currentData.Size - size;
		_previousValue = value;
		return new AddDataInfo(num2, previousIndex, size, num);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private bool UpdateValueStates(double relativeValue, ref TData value, PlotAreaMouseAction mouseAction)
	{
		Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(_axis.GetDataMapper(_parent), out var result);
		if (_numVals < 1 || _ops.Compare(value, _startValue) < 0 || _ops.Compare(value, result.Range.Minimum) < 0)
		{
			if (_numVals > 1)
			{
				double num = ((_ops.Compare(_startValue, result.Range.Minimum) > 0) ? result.Map(_startValue) : result.Map(result.Range.Minimum));
				if (_numVals > 1 && relativeValue < 0.0 && (num > 0.0 || (_ops.Compare(_previousValue, _startValue) > 0 && _ops.Compare(_previousValue, result.Range.Minimum) > 0)))
				{
					value = GetValueOnInterval(_axis, _plot, 0.0, useInterval: true);
				}
				else if (num == 0.0)
				{
					return false;
				}
			}
			if (mouseAction == PlotAreaMouseAction.Click)
			{
				if (_numVals > 0)
				{
					if (_ops.Compare(_startValue, result.Range.Minimum) < 0)
					{
						_previousValue = result.Range.Minimum;
					}
					else
					{
						_previousValue = _startValue;
					}
				}
				else
				{
					_previousValue = value;
				}
			}
			_startValue = ((_ops.Compare(value, _startValue) < 0 || _numVals < 1) ? value : _startValue);
		}
		if (_numVals < 1 || _ops.Compare(value, _lastValue) > 0 || _ops.Compare(value, result.Range.Maximum) > 0)
		{
			if (_numVals > 1)
			{
				double num2 = ((_ops.Compare(_lastValue, result.Range.Maximum) < 0) ? result.Map(_lastValue) : result.Map(result.Range.Maximum));
				if (_numVals > 1 && relativeValue > 1.0 && (num2 < 1.0 || (_ops.Compare(_previousValue, _lastValue) < 0 && _ops.Compare(_previousValue, result.Range.Maximum) < 0)))
				{
					value = GetValueOnInterval(_axis, _plot, 1.0, useInterval: true);
				}
				else if (num2 == 1.0)
				{
					return false;
				}
			}
			if (mouseAction == PlotAreaMouseAction.Click)
			{
				_previousValue = ((_numVals > 0) ? _lastValue : value);
			}
			_lastValue = ((_ops.Compare(value, _lastValue) > 0 || _numVals < 1) ? value : _lastValue);
		}
		if (_numVals > 1 && _ops.Compare(value, _startValue) > 0 && _ops.Compare(value, _lastValue) < 0 && mouseAction == PlotAreaMouseAction.Click)
		{
			_previousValue = value;
		}
		return true;
	}

	public void InitializeData(IBuffer data)
	{
		Buffer<TData> buffer = data as Buffer<TData>;
		TOffset interval = GetInterval<TOffset>(_axis, _plot);
		_currentData = SequenceBufferPool.CreateIntervalBuffer<TData, TOffset, TOperations>(buffer.Size, Unit.None, buffer[0], interval, 1);
		_startValue = _currentData[0];
		_lastValue = _currentData[_currentData.Size - 1];
		_numVals = _currentData.Size;
	}

	private TData GetValueOnInterval(IScale scale, IPlot plot, double relative, bool useInterval)
	{
		IDataMapper<TData> dataMapper = scale.GetDataMapper(_parent).AssertType<IDataMapper<TData>>(new string[0]);
		if (dataMapper.TryInverseMap(relative, out var value) && useInterval)
		{
			TOffset interval = GetInterval<TOffset>(scale, plot);
			TOffset val = _ops.Remainder(value, interval);
			if (relative == 1.0 || relative == 0.0)
			{
				return value;
			}
			if (_ops.Compare(val, interval) != 0 && _ops.IsDefined(val))
			{
				return _ops.Subtract(value, val);
			}
		}
		return value;
	}

	private static T GetInterval<T>(IScale axis, IPlot plot)
	{
		if (plot != null && plot.DataInterval != 0.0)
		{
			return ConversionUtility.ConvertToType<T>(plot.DataInterval);
		}
		DependencyObject val = Proxy.UnwrapTo<DependencyObject>(axis);
		object obj = val.ReadLocalValue(InputData.DataIntervalProperty);
		if (obj == DependencyProperty.UnsetValue)
		{
			return default;
		}
		return obj.GetValueOrDefault((object i) => ConversionUtility.ConvertToType<T>(i));
	}
}
