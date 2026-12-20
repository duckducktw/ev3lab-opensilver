using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public class WaveformInputData : InputData
{
	private IInputData _xInputManager;

	private IInputData _yInputManager;

	private AddDataInfo? _recentDataInfo;

	private double _potentialDataDensityRatio;

	private WritableBuffer<double>[] _decimatedData = new WritableBuffer<double>[2];

	private ReadOnlyCollection<IBuffer> _decimatedBuffers;

	private IScale _xAxis;

	private static readonly IGenericMaker<Func<IWritableGraph, IScale, IPlot, IInputData>> _waveformInputXDataManagerMaker = GenericMemberUtility.CreateTypeMaker<IWritableGraph, IScale, IPlot, IInputData>(new Type[1] { typeof(WaveformInputXDataManager<, , >) });

	private static readonly IGenericMaker<Func<IWritableGraph, IScale, IInputData>> _waveformInputYDataManagerMaker = GenericMemberUtility.CreateTypeMaker<IWritableGraph, IScale, IInputData>(new Type[1] { typeof(WaveformInputDataManager<, , >) });

	private static readonly IGenericMaker<Func<Buffer<double>[], IWritableGraph, WaveformInputData, ReadOnlyCollection<IBuffer>>> _setDecimateDataHelper = GenericMemberUtility.CreateMethodMaker<Buffer<double>[], IWritableGraph, WaveformInputData, ReadOnlyCollection<IBuffer>>(new Expression<Func<ReadOnlyCollection<IBuffer>>>[1]
	{
		() => DecimateInputData<double, double, DoubleDescriptor>(null, null, null)
	});

	private Func<Buffer<double>[], IWritableGraph, WaveformInputData, ReadOnlyCollection<IBuffer>> _setDecimateData;

	internal int FirstDecimatedDataIndex { get; set; }

	internal int LastDecimatedDataIndex { get; set; }

	public override ReadOnlyCollection<IBuffer> GetData()
	{
		InitializeDataManagers();
		IBuffer data = _xInputManager.GetData();
		IBuffer data2 = _yInputManager.GetData();
		IBuffer[] list = new IBuffer[2] { data, data2 };
		return new ReadOnlyCollection<IBuffer>(list);
	}

	public override ReadOnlyCollection<IBuffer> GetDecimatedData()
	{
		if (_decimatedBuffers == null)
		{
			return null;
		}
		IScale writableAxis = Parent.GetWritableAxis(Parent.InputData.IndexOf(this), (Orientation)1);
		Proxy.TryUnwrapTo<IRangeDataMapper<double>>(writableAxis.GetDataMapper(Parent), out var result);
		Buffer<double> buffer = _decimatedBuffers[0] as Buffer<double>;
		if (buffer.Size > _decimatedData[0].Size || buffer.Size == 0)
		{
			buffer.BinarySearch(result.Range.Minimum, default(DoubleDescriptor), out var index);
			if (index > 0)
			{
				index--;
			}
			int num = buffer.BinarySearch(result.Range.Maximum, default(DoubleDescriptor), out var index2);
			if (num > 0 && index2 != _decimatedBuffers[0].Size - 1)
			{
				index2++;
			}
			else if (num == 0 && index2 == _decimatedBuffers[0].Size)
			{
				index2--;
			}
			IBuffer buffer2 = _decimatedBuffers[0].Slice(index, index2 - index + 1);
			IBuffer buffer3 = _decimatedBuffers[1].Slice(index, index2 - index + 1);
			IBuffer[] list = new IBuffer[2] { buffer2, buffer3 };
			return new ReadOnlyCollection<IBuffer>(list);
		}
		return _decimatedBuffers;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static ReadOnlyCollection<IBuffer> DecimateInputData<TData, TOffset, TOperations>(Buffer<double>[] data, IWritableGraph parent, WaveformInputData inputData) where TOperations : struct, IOpAddition<TData, TOffset>, IOpComparison<TData>
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = parent.GetPlotAreaSize();
		Buffer<double> buffer = data[0];
		Buffer<double> buffer2 = data[1];
		AddDataInfo value = inputData._recentDataInfo.Value;
		int num = ((value.ActualStartIndex < 0) ? (~value.ActualStartIndex) : value.ActualStartIndex);
		int plotIndex = parent.InputData.IndexOf(inputData);
		IScaleObserver writableAxis = parent.GetWritableAxis(plotIndex, (Orientation)1);
		int size = buffer.Size;
		Proxy.TryUnwrapTo<IRangeDataMapper<double>>(writableAxis.GetDataMapper(parent), out var result);
		double minimum = result.Range.Minimum;
		double maximum = result.Range.Maximum;
		if (inputData._potentialDataDensityRatio < 5.0)
		{
			IEnumerable<IBuffer> source = ((IEnumerable<Buffer<double>>)data).Select((Func<Buffer<double>, IBuffer>)((Buffer<double> nonDecimatedBuffer) =>
			{
				Buffer<double> buffer3 = nonDecimatedBuffer.GetReadable();
				nonDecimatedBuffer.Traits.GetTraits<Trait>().ForEach((Trait t) =>
				{
					buffer3.Traits.Add(t);
				});
				return buffer3;
			}));
			return new ReadOnlyCollection<IBuffer>(source.ToList());
		}
		int num2 = (int)plotAreaSize.Width;
		int count = 0;
		int index = num;
		int index2 = num;
		int num3 = num;
		int num4 = num;
		bool flag = true;
		double num5 = buffer2[num];
		double num6 = num5;
		int num7 = GetPixelValue((buffer[num] - minimum) / (maximum - minimum) * (double)num2);
		if (buffer.Size > 1)
		{
			int index3 = Math.Min(num + value.UpdatedCount - 1, buffer.Size - 1);
			int pixelValue = GetPixelValue((buffer[index3] - minimum) / (maximum - minimum) * (double)num2);
			if ((num7 < 0 && pixelValue < 0) || (num7 > num2 && pixelValue > num2))
			{
				return new ReadOnlyCollection<IBuffer>(new IBuffer[2]
				{
					BufferPool.GetEmptyBuffer<TData>(),
					BufferPool.GetEmptyBuffer<TData>()
				});
			}
			if (num7 < 0 && pixelValue >= 0)
			{
				num7 = 0;
			}
		}
		int num8 = num7;
		if (inputData.FirstDecimatedDataIndex == -1)
		{
			inputData.FirstDecimatedDataIndex = num7 * 4;
		}
		int decimatedBufferIndex = num7 * 4;
		if (value.UpdatedCount == 1)
		{
			UpdateDecimatedData(inputData._decimatedData, data, num3, ref count, ref decimatedBufferIndex);
			count--;
			UpdateDecimatedData(inputData._decimatedData, data, num3, ref count, ref decimatedBufferIndex);
			count--;
			UpdateDecimatedData(inputData._decimatedData, data, num3, ref count, ref decimatedBufferIndex);
			count--;
			UpdateDecimatedData(inputData._decimatedData, data, num3, ref count, ref decimatedBufferIndex);
			count--;
		}
		else
		{
			for (int num9 = num + 1; num9 <= num + value.UpdatedCount - 1; num9++)
			{
				if (decimatedBufferIndex >= num2 * 4)
				{
					break;
				}
				int num10 = ((num9 < size) ? GetPixelValue((buffer[num9] - minimum) / (maximum - minimum) * (double)num2) : (num7 - 1));
				if (num9 < size && buffer[num9] < minimum)
				{
					continue;
				}
				if (num10 == num7)
				{
					double num11 = buffer2[num9];
					if (num11 < num5)
					{
						num5 = num11;
						num3 = num9;
						flag = false;
					}
					else if (num11 > num6)
					{
						num6 = num11;
						num4 = num9;
						flag = true;
					}
				}
				else
				{
					UpdateDecimatedData(inputData._decimatedData, data, index, ref count, ref decimatedBufferIndex);
					UpdateDecimatedData(inputData._decimatedData, data, flag ? num3 : num4, ref count, ref decimatedBufferIndex);
					UpdateDecimatedData(inputData._decimatedData, data, flag ? num4 : num3, ref count, ref decimatedBufferIndex);
					UpdateDecimatedData(inputData._decimatedData, data, index2, ref count, ref decimatedBufferIndex);
					num7 = num10;
					index = (num3 = (num4 = num9));
					if (num9 < size)
					{
						num6 = (num5 = buffer2[num9]);
					}
				}
				index2 = num9;
			}
		}
		if (num8 * 4 < inputData.FirstDecimatedDataIndex)
		{
			inputData.FirstDecimatedDataIndex = num8 * 4;
		}
		if (decimatedBufferIndex - 1 > inputData.LastDecimatedDataIndex)
		{
			inputData.LastDecimatedDataIndex = decimatedBufferIndex;
		}
		IEnumerable<IBuffer> source2 = ((IEnumerable<WritableBuffer<double>>)inputData._decimatedData).Select((Func<WritableBuffer<double>, IBuffer>)((WritableBuffer<double> decimated) =>
		{
			Buffer<double> buffer3 = decimated.GetReadable();
			decimated.Traits.ForEach((Trait t) =>
			{
				buffer3.Traits.Add(t);
			});
			return buffer3.Slice(inputData.FirstDecimatedDataIndex, inputData.LastDecimatedDataIndex - inputData.FirstDecimatedDataIndex);
		}));
		return new ReadOnlyCollection<IBuffer>(source2.ToList());
	}

	private static void UpdateDecimatedData(WritableBuffer<double>[] decimatedData, Buffer<double>[] data, int index, ref int count, ref int decimatedBufferIndex)
	{
		for (int i = 0; i < decimatedData.Length; i++)
		{
			Buffer<double> buffer = data[i];
			WritableBuffer<double> writableBuffer = decimatedData[i];
			writableBuffer[decimatedBufferIndex] = buffer[index];
		}
		decimatedBufferIndex++;
		count++;
	}

	private static int GetPixelValue(double screenValue)
	{
		if (double.IsNaN(screenValue))
		{
			return -2147483647;
		}
		if (screenValue <= -2147483648.0)
		{
			return int.MinValue;
		}
		if (screenValue >= 2147483647.0)
		{
			return int.MaxValue;
		}
		return (int)screenValue;
	}

	public void InitializeDataManagers()
	{
		if (_xInputManager == null || _yInputManager == null)
		{
			this.GuardValue("this").Satisfies(Parent != null, "Parent must be set to the WritableGraph that owns this data", new object[0]);
			int num = Parent.InputData.IndexOf(this);
			num.GuardValue("This instance not owned by assigned parent").NonNegative();
			_xAxis = Parent.GetWritableAxis(num, (Orientation)1);
			IScale writableAxis = Parent.GetWritableAxis(num, (Orientation)0);
			IPlot arg = Parent.InputPlots[num];
			Type dataType = _xAxis.GetDataMapper(Parent).DataType;
			Type dataType2 = writableAxis.GetDataMapper(Parent).DataType;
			Func<IWritableGraph, IScale, IPlot, IInputData> func = _waveformInputXDataManagerMaker.Make(dataType);
			Func<IWritableGraph, IScale, IInputData> func2 = _waveformInputYDataManagerMaker.Make(dataType2);
			_xInputManager = func(Parent, _xAxis, arg);
			_yInputManager = func2(Parent, writableAxis);
			_setDecimateData = _setDecimateDataHelper.Make(dataType);
			FirstDecimatedDataIndex = -1;
			LastDecimatedDataIndex = -1;
			InitializeDecimatedBuffers();
		}
	}

	private void OnWritableGraphLoaded(object sender, RoutedEventArgs routedEventArgs)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		InitializeDataManagers();
		((FrameworkElement)((WritableGraph)Parent).InputPlotArea).SizeChanged -= OnSizeChanged;
		((FrameworkElement)((WritableGraph)Parent).InputPlotArea).SizeChanged += OnSizeChanged;
	}

	private double GetDataDensity(IScale xAxis)
	{
		DependencyObject val = Proxy.UnwrapTo<DependencyObject>(xAxis);
		IRangeDataMapper<double> rangeDataMapper = Proxy.UnwrapTo<IRangeDataMapper<double>>(xAxis.GetDataMapper(Parent));
		object obj = val.ReadLocalValue(InputData.DataIntervalProperty);
		if (obj == DependencyProperty.UnsetValue)
		{
			return 0.0;
		}
		double valueOrDefault = obj.GetValueOrDefault((object i) => ConversionUtility.ConvertToType<double>(i));
		return (rangeDataMapper.Range.Maximum - rangeDataMapper.Range.Minimum) / valueOrDefault;
	}

	private void InitializeDecimatedBuffers()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Size plotAreaSize = Parent.GetPlotAreaSize();
		IScale writableAxis = Parent.GetWritableAxis(Parent.InputData.IndexOf(this), (Orientation)1);
		bool flag = _decimatedData[0] != null;
		if (flag)
		{
			_decimatedData.DisposeAll();
		}
		for (int i = 0; i < 2; i++)
		{
			_decimatedData[i] = BufferPool.Default.GetWritableBuffer<double>((int)plotAreaSize.Width * 4 + 4, Unit.None);
		}
		_decimatedData[0].Traits.Add(MonotonicityTrait.StreamIncreasing);
		double dataDensity = GetDataDensity(writableAxis);
		_potentialDataDensityRatio = dataDensity / plotAreaSize.Width;
		if (flag)
		{
			Proxy.TryUnwrapTo<IRangeDataMapper<double>>(writableAxis.GetDataMapper(Parent), out var result);
			Buffer<double> buffer = _xInputManager.GetData() as Buffer<double>;
			int index = 0;
			int index2 = buffer.Size - 1;
			double num = buffer[0];
			double num2 = buffer[index2];
			if (num < result.Range.Minimum)
			{
				buffer.BinarySearch(result.Range.Minimum, default(DoubleDescriptor), out index);
			}
			if (num2 > result.Range.Maximum)
			{
				buffer.BinarySearch(result.Range.Maximum, default(DoubleDescriptor), out index2);
			}
			if (index >= index2)
			{
				index = index2;
			}
			else if (index2 <= index)
			{
				index2 = index;
			}
			FirstDecimatedDataIndex = -1;
			LastDecimatedDataIndex = 0;
			IBuffer data = _yInputManager.GetData();
			Buffer<double>[] arg = new Buffer<double>[2]
			{
				buffer,
				(Buffer<double>)data
			};
			_recentDataInfo = new AddDataInfo(index, 0, 0, index2 - index + 2);
			_decimatedBuffers = _setDecimateData(arg, Parent, this);
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs sizeChangedEventArgs)
	{
		InitializeDecimatedBuffers();
	}

	public override void AddData(Point relativeValue, PlotAreaMouseAction mouseAction)
	{
		InitializeDataManagers();
		_recentDataInfo = _xInputManager.AddData(relativeValue.X, mouseAction, null);
		_recentDataInfo = _yInputManager.AddData(relativeValue.Y, mouseAction, _recentDataInfo);
		if (_recentDataInfo.HasValue)
		{
			IBuffer data = _xInputManager.GetData();
			IBuffer data2 = _yInputManager.GetData();
			Buffer<double>[] arg = new Buffer<double>[2]
			{
				(Buffer<double>)data,
				(Buffer<double>)data2
			};
			_decimatedBuffers = _setDecimateData(arg, Parent, this);
			Parent.RefreshData(this);
		}
	}

	public override void Refresh()
	{
		InitializeDecimatedBuffers();
	}

	public override void InitializeInputData(IBuffer xBuffer, IBuffer yBuffer)
	{
		InitializeDataManagers();
		_xInputManager.InitializeData(xBuffer);
		_yInputManager.InitializeData(yBuffer);
		InitializeDecimatedBuffers();
	}

	protected override void OnRegisterParent(IGraphBase parent)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		base.OnRegisterParent(parent);
		((FrameworkElement)(WritableGraph)parent).Loaded += OnWritableGraphLoaded;
	}

	protected override void OnUnregisterParent(IGraphBase parent)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		base.OnUnregisterParent(parent);
		((FrameworkElement)(WritableGraph)parent).Loaded -= OnWritableGraphLoaded;
		((FrameworkElement)((WritableGraph)parent).InputPlotArea).SizeChanged -= OnSizeChanged;
	}
}
