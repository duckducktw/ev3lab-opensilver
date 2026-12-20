using System;
using System.Collections.Generic;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal sealed class WaveformInputDataManager<TData, TOffset, TOperations> : IInputData where TOperations : struct, IOpComparison<TData>, IOpComparison<TOffset>, IOpNumeric<TData>, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpDivision<TData, TOffset>, IOpScalarMultiplication<TOffset>
{
	private static readonly TOperations _ops = default;

	private readonly IWritableGraph _parent;

	private readonly IScale _axis;

	private bool _lastDataOutOfBounds;

	private List<TData> _data = new List<TData>();

	public WaveformInputDataManager(IWritableGraph parent, IScale axis)
	{
		_parent = parent;
		_axis = axis;
	}

	public IBuffer GetData()
	{
		return BufferPool.Default.GetBuffer(_data, Unit.None);
	}

	public AddDataInfo? AddData(double relativeValue, PlotAreaMouseAction mouseAction, AddDataInfo? addDataInfo)
	{
		TData domainValue = GetDomainValue(_axis, relativeValue);
		bool flag = false;
		if (!addDataInfo.HasValue)
		{
			_lastDataOutOfBounds = true;
			return null;
		}
		if (_lastDataOutOfBounds)
		{
			_lastDataOutOfBounds = false;
			flag = true;
		}
		int num = addDataInfo.Value.ActualStartIndex;
		int num2 = addDataInfo.Value.ActualStartIndex;
		if (addDataInfo.Value.AddCount == 0)
		{
			num = addDataInfo.Value.PreviousIndex;
			num2 = addDataInfo.Value.ActualStartIndex;
		}
		int count = _data.Count;
		bool flag2 = addDataInfo.Value.AddCount > 0 || addDataInfo.Value.ActualStartIndex >= _data.Count;
		if (addDataInfo.Value.AddCount > 1)
		{
			GenerateIntermediateYValues(domainValue, num2, addDataInfo.Value.AddCount, addDataInfo.Value.UpdatedCount - 1);
			if (num2 > 0 && addDataInfo.Value.ActualStartIndex != addDataInfo.Value.PreviousIndex)
			{
				num2 += addDataInfo.Value.AddCount - 1;
			}
		}
		if (_data.Count == 0)
		{
			_data.Add(domainValue);
		}
		else if (mouseAction == PlotAreaMouseAction.Click)
		{
			if (flag2)
			{
				_data.Insert(num2, domainValue);
			}
			else
			{
				_data[num2] = domainValue;
				if (flag)
				{
					_data[num] = domainValue;
				}
			}
		}
		else
		{
			if (flag2)
			{
				_data.Insert(num2, domainValue);
				if (num2 < num)
				{
					num++;
				}
			}
			else
			{
				_data[num2] = domainValue;
				if (flag)
				{
					_data[num] = domainValue;
				}
			}
			if (Math.Abs(num2 - num) > 1 && addDataInfo.Value.AddCount <= 1)
			{
				CoerceIntermediateValues(Math.Min(num, num2), Math.Max(num, num2));
			}
		}
		if (addDataInfo.Value.AddCount > 0)
		{
			if (num2 > 0)
			{
				num2 = addDataInfo.Value.ActualStartIndex - (addDataInfo.Value.UpdatedCount - addDataInfo.Value.AddCount) + 1;
			}
		}
		else if (addDataInfo.Value.PreviousIndex < num2)
		{
			num2 = addDataInfo.Value.PreviousIndex;
		}
		return new AddDataInfo(num2, num, _data.Count - count, addDataInfo.Value.UpdatedCount);
	}

	private TData GetDomainValue(IScale scale, double relative)
	{
		IDataMapper<TData> dataMapper = scale.GetDataMapper(_parent).AssertType<IDataMapper<TData>>(new string[0]);
		dataMapper.TryInverseMap(relative, out var value);
		return value;
	}

	private void GenerateIntermediateYValues(TData value, int startIndex, int numNewValues, int numUpdatedValues)
	{
		int count = _data.Count;
		int num;
		TOffset value2;
		if (startIndex == 0)
		{
			num = ((numUpdatedValues > numNewValues) ? (numUpdatedValues - numNewValues) : 0);
			value2 = _ops.Difference(value, _data[num]);
		}
		else
		{
			num = ((numUpdatedValues > numNewValues) ? (startIndex - (numUpdatedValues - numNewValues) - 1) : (_data.Count - 1));
			value2 = _ops.Difference(value, _data[num]);
		}
		TOffset offset = _ops.Multiply(value2, 1.0 / (double)numNewValues);
		TData val = _ops.Subtract(value, offset);
		if (startIndex == 0)
		{
			TData[] array = new TData[numNewValues - 1];
			for (int i = 0; i < numNewValues - 1; i++)
			{
				array[i] = val;
				val = _ops.Subtract(val, offset);
			}
			_data.InsertRange(0, array);
			CoerceIntermediateValues(array.Length - 1, numNewValues + num - 1);
			return;
		}
		TData[] array2 = new TData[numNewValues - 1];
		for (int num2 = numNewValues - 2; num2 >= 0; num2--)
		{
			array2[num2] = val;
			val = _ops.Subtract(val, offset);
		}
		_data.InsertRange(_data.Count, array2);
		CoerceIntermediateValues(num, count);
	}

	private void CoerceIntermediateValues(int lowIndex, int highIndex)
	{
		TOffset value = _ops.Difference(_data[highIndex], _data[lowIndex]);
		TOffset value2 = _ops.Multiply(value, 1.0 / (double)(highIndex - lowIndex));
		for (int i = lowIndex + 1; i < highIndex; i++)
		{
			_data[i] = _ops.Add(_data[lowIndex], _ops.Multiply(value2, i - lowIndex));
		}
	}

	public void InitializeData(IBuffer data)
	{
		Buffer<TData> buffer = data as Buffer<TData>;
		_data.Clear();
		foreach (TData item in buffer)
		{
			_data.Add(item);
		}
	}
}
