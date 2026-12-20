using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

[TypeConverter(typeof(EnumObjectConverter<DataDecimation>))]
public abstract class DataDecimation : DataOperationObject
{
	private sealed class NoneImpl : DataDecimation
	{
		public static readonly NoneImpl Instance = new NoneImpl();

		public override string Name => "None";

		private NoneImpl()
		{
		}

		protected override DataOperationComparison CompareOperation(DataOperationObject other)
		{
			return DataOperationComparison.MoreConservative;
		}

		protected override IList<Range<int>> GetRemoveRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight)
		{
			return Default<Range<int>>.EmptyArray;
		}
	}

	private sealed class CoLocatedImpl : DataDecimation
	{
		private sealed class ValueTester : IValueTester
		{
			private const int Unassigned = -2;

			private const int Indeterminate = -1;

			private readonly RelativeDataCollection _horizontalData;

			private readonly RelativeDataCollection _verticalData;

			private readonly int _screenWidth;

			private readonly int _screenHeight;

			private readonly HashSet<int> _hitPixels;

			public int Size => _horizontalData.Size;

			public ValueTester(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight)
			{
				_horizontalData = horizontalData;
				_verticalData = verticalData;
				_screenWidth = screenWidth;
				_screenHeight = screenHeight;
				_hitPixels = new HashSet<int>();
			}

			public bool IsInvalidValue(int valueIndex)
			{
				int pixelIndex = GetPixelIndex(_horizontalData, _verticalData, _screenWidth, _screenHeight, valueIndex);
				return pixelIndex != -1 && !_hitPixels.Add(pixelIndex);
			}

			private static int GetPixelIndex(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight, int valueIndex)
			{
				int num = -2;
				int num2 = 0;
				while (num != -1 && num2 < horizontalData.Count)
				{
					double num3 = horizontalData[num2][valueIndex];
					if (!DataOperationObject.VisibleRange.Contains(num3))
					{
						num = -1;
						break;
					}
					int num4 = (int)(num3 * (double)screenWidth);
					int num5 = 0;
					while (num != -1 && num5 < verticalData.Count)
					{
						double num6 = verticalData[num5][valueIndex];
						if (!DataOperationObject.VisibleRange.Contains(num6))
						{
							num = -1;
							break;
						}
						int num7 = (int)(num6 * (double)screenHeight);
						int num8 = num4 + num7 * screenWidth;
						if (num == -2)
						{
							num = num8;
						}
						else if (num != num8)
						{
							num = -1;
						}
						num5++;
					}
					num2++;
				}
				return num;
			}
		}

		public static readonly CoLocatedImpl Instance = new CoLocatedImpl();

		public override string Name => "CoLocated";

		private CoLocatedImpl()
		{
		}

		protected override DataOperationComparison CompareOperation(DataOperationObject other)
		{
			if ((object)other.GetType().DeclaringType != typeof(DataDecimation))
			{
				return DataOperationComparison.Unknown;
			}
			if (other is CoLinearImpl)
			{
				return DataOperationComparison.MoreConservative;
			}
			return DataOperationComparison.MoreAggressive;
		}

		protected override IList<Range<int>> GetRemoveRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight)
		{
			IValueTester valueTester = new ValueTester(horizontalData, verticalData, screenWidth, screenHeight);
			return DataOperationObject.GetRemoveRanges(valueTester);
		}
	}

	private sealed class CoLinearImpl : DataDecimation
	{
		private sealed class ValueTester : IValueTester
		{
			private readonly RelativeDataCollection _horizontalData;

			private readonly RelativeDataCollection _verticalData;

			private readonly double _screenWidth;

			private readonly double _screenHeight;

			private readonly Dictionary<int, bool> _requiredDataIndices;

			private Pair<int[], int[]> _nextRunPixelValues;

			private Pair<int[], int[]> _previousRunPixelValues;

			public int Size => _horizontalData.Size;

			public ValueTester(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight, double sensitivity)
			{
				_horizontalData = horizontalData;
				_verticalData = verticalData;
				_screenWidth = (double)screenWidth * sensitivity;
				_screenHeight = (double)screenHeight * sensitivity;
				_requiredDataIndices = new Dictionary<int, bool>();
				_nextRunPixelValues = GetPixelValues(Size - 1);
			}

			public bool IsInvalidValue(int valueIndex)
			{
				if (!_requiredDataIndices.ContainsKey(valueIndex))
				{
					UpdateRequiredIndices(valueIndex);
				}
				return !_requiredDataIndices[valueIndex];
			}

			private void UpdateRequiredIndices(int valueIndex)
			{
				_requiredDataIndices.Clear();
				List<int[]> list = CalculateRun(ref valueIndex);
				if (list.Count <= 2)
				{
					for (int i = 0; i < list.Count; i++)
					{
						_requiredDataIndices.Add(valueIndex - i, value: true);
					}
					return;
				}
				HashSet<int> hashSet = new HashSet<int>();
				hashSet.Add(0);
				hashSet.Add(list.Count - 1);
				HashSet<int> hashSet2 = hashSet;
				int[] other = FindExtremeRunIndices(list);
				hashSet2.UnionWith(other);
				for (int j = 0; j < list.Count; j++)
				{
					bool value = hashSet2.Remove(j);
					_requiredDataIndices.Add(valueIndex - j, value);
				}
			}

			private List<int[]> CalculateRun(ref int valueIndex)
			{
				Pair<int[], int[]> previousRunPixelValues = _previousRunPixelValues;
				Pair<int[], int[]> nextRunPixelValues = _nextRunPixelValues;
				bool flag = true;
				bool flag2 = true;
				List<int[]> list = new List<int[]>();
				list.Add(nextRunPixelValues.Item1);
				List<int[]> list2 = list;
				List<int[]> list3 = new List<int[]>();
				list3.Add(nextRunPixelValues.Item2);
				List<int[]> list4 = list3;
				int num = valueIndex - 1;
				while (num >= 0)
				{
					Pair<int[], int[]> pixelValues = GetPixelValues(num);
					bool flag3 = flag && Enumerable.SequenceEqual(pixelValues.Item1, nextRunPixelValues.Item1);
					bool flag4 = flag2 && Enumerable.SequenceEqual(pixelValues.Item2, nextRunPixelValues.Item2);
					if (flag3 || flag4)
					{
						list2.Add(pixelValues.Item1);
						list4.Add(pixelValues.Item2);
						flag = flag3;
						flag2 = flag4;
						_previousRunPixelValues = pixelValues;
						num--;
						continue;
					}
					_nextRunPixelValues = pixelValues;
					break;
				}
				List<int[]> list5 = (flag ? list4 : list2);
				if (list2.Count > 1 && previousRunPixelValues.Item1 != null)
				{
					int[] first;
					int[] item;
					int[] second;
					if (flag)
					{
						first = previousRunPixelValues.Item1;
						item = previousRunPixelValues.Item2;
						second = list2[0];
					}
					else
					{
						first = previousRunPixelValues.Item2;
						item = previousRunPixelValues.Item1;
						second = list4[0];
					}
					if (Enumerable.SequenceEqual(first, second))
					{
						valueIndex++;
						list5.Insert(0, item);
					}
				}
				return list5;
			}

			private static int[] FindExtremeRunIndices(List<int[]> pixelRun)
			{
				int num = pixelRun[0].Length;
				int[] array = new int[num * 2];
				for (int i = 1; i < pixelRun.Count; i++)
				{
					int[] array2 = pixelRun[i];
					for (int j = 0; j < num; j++)
					{
						int num2 = array2[j];
						int index = array[j];
						int[] array3 = pixelRun[index];
						if (num2 < array3[j])
						{
							array[j] = i;
						}
						int index2 = array[j + num];
						int[] array4 = pixelRun[index2];
						if (num2 > array4[j])
						{
							array[j + num] = i;
						}
					}
				}
				return array;
			}

			private Pair<int[], int[]> GetPixelValues(int index)
			{
				int[] pixelValues = GetPixelValues(_horizontalData, _screenWidth, index);
				int[] pixelValues2 = GetPixelValues(_verticalData, _screenHeight, index);
				return Pair.Create(pixelValues, pixelValues2);
			}

			private static int[] GetPixelValues(RelativeDataCollection data, double screenSize, int index)
			{
				int[] array = new int[data.Count];
				for (int i = 0; i < array.Length; i++)
				{
					double num = data[i][index];
					double screenValue = num * screenSize;
					int pixelValue = GetPixelValue(screenValue);
					array[i] = pixelValue;
				}
				return array;
			}
		}

		private const double DefaultSensitivity = 1.75;

		public static readonly CoLinearImpl Instance = new CoLinearImpl(1.75);

		private readonly double _sensitivity;

		public override string Name => "CoLinear";

		public CoLinearImpl(double sensitivity)
		{
			_sensitivity = sensitivity;
		}

		public override string ToString()
		{
			if (!object.ReferenceEquals(this, Instance))
			{
				return "{0}: {1:r}".FormatWithCurrentCulture(Name, _sensitivity);
			}
			return base.ToString();
		}

		protected override int CompareParameters(EnumObject other)
		{
			CoLinearImpl coLinearImpl = other.AssertType<CoLinearImpl>(new string[0]);
			double sensitivity = _sensitivity;
			return sensitivity.CompareTo(coLinearImpl._sensitivity);
		}

		protected override DataOperationComparison CompareOperation(DataOperationObject other)
		{
			if ((object)other.GetType().DeclaringType != typeof(DataDecimation))
			{
				return DataOperationComparison.Unknown;
			}
			if (!(other is CoLinearImpl coLinearImpl) || coLinearImpl._sensitivity > _sensitivity)
			{
				return DataOperationComparison.MoreAggressive;
			}
			if (coLinearImpl._sensitivity < _sensitivity)
			{
				return DataOperationComparison.MoreConservative;
			}
			return DataOperationComparison.Equivalent;
		}

		protected override RelativeDataCollection DecimateCore(RelativeDataCollection data, RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight)
		{
			if (horizontalData.Count == 1 && verticalData.Count == 1 && data.Size > 1 && MonotonicityTrait.GetMonotonicity(horizontalData[0].Traits) != Monotonicity.NonMonotonic)
			{
				return DecimateWaveform(data, horizontalData[0], verticalData[0], screenWidth);
			}
			return base.DecimateCore(data, horizontalData, verticalData, screenWidth, screenHeight);
		}

		private static RelativeDataCollection DecimateWaveform(RelativeDataCollection data, Buffer<double> xData, Buffer<double> yData, int screenWidth)
		{
			int size = xData.Size;
			int decimatedBufferSize = GetDecimatedBufferSize(screenWidth);
			WritableBuffer<double>[] array = new WritableBuffer<double>[data.Count];
			for (int i = 0; i < array.Length; i++)
			{
				Buffer<double> buffer = data[i];
				array[i] = BufferPool.Default.GetWritableBuffer<double>(decimatedBufferSize, buffer.Unit);
				array[i].Traits.AddRange(buffer.Traits.GetTraits<Trait>());
			}
			int count = 0;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			bool flag = true;
			double num5 = yData[0];
			double num6 = num5;
			int num7 = GetPixelValue(xData[0] * (double)screenWidth);
			for (int j = 1; j <= size; j++)
			{
				int num8 = ((j < size) ? GetPixelValue(xData[j] * (double)screenWidth) : (num7 - 1));
				if (num8 == num7)
				{
					double num9 = yData[j];
					if (num9 < num5)
					{
						num5 = num9;
						num3 = j;
						flag = false;
					}
					else if (num9 > num6)
					{
						num6 = num9;
						num4 = j;
						flag = true;
					}
				}
				else
				{
					if (num < num3 && num < num4)
					{
						UpdateDecimatedData(array, data, num, ref count);
					}
					UpdateDecimatedData(array, data, flag ? num3 : num4, ref count);
					if (num3 != num4)
					{
						UpdateDecimatedData(array, data, flag ? num4 : num3, ref count);
					}
					if (num2 > num3 && num2 > num4)
					{
						UpdateDecimatedData(array, data, num2, ref count);
					}
					num7 = num8;
					num = (num3 = (num4 = j));
					if (j < size)
					{
						num6 = (num5 = yData[j]);
					}
				}
				num2 = j;
			}
			IEnumerable<Buffer<double>> data2 = array.Select((WritableBuffer<double> decimated) =>
			{
				using Buffer<double> buffer2 = decimated.MakeReadable();
				return buffer2.Slice(0, count);
			});
			return new RelativeDataCollection(data2);
		}

		private static int GetDecimatedBufferSize(int screenWidth)
		{
			int num = (int)Math.Pow(2.0, Math.Ceiling(Math.Log(screenWidth, 2.0)));
			return num * 8;
		}

		private static void UpdateDecimatedData(WritableBuffer<double>[] decimatedData, RelativeDataCollection data, int index, ref int count)
		{
			for (int i = 0; i < decimatedData.Length; i++)
			{
				Buffer<double> buffer = data[i];
				WritableBuffer<double> writableBuffer = decimatedData[i];
				writableBuffer[count] = buffer[index];
			}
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

		protected override IList<Range<int>> GetRemoveRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight)
		{
			IValueTester valueTester = new ValueTester(horizontalData, verticalData, screenWidth, screenHeight, _sensitivity);
			return DataOperationObject.GetRemoveRanges(valueTester);
		}
	}

	public static DataDecimation None => NoneImpl.Instance;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Co", Justification = "TODO")]
	public static DataDecimation CoLocated => CoLocatedImpl.Instance;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Co", Justification = "TODO")]
	public static DataDecimation CoLinear => CoLinearImpl.Instance;

	public sealed override Type UnderlyingType => typeof(DataDecimation);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Co", Justification = "TODO")]
	public static DataDecimation CreateCoLinearMode(double sensitivity)
	{
		sensitivity.GuardParam("sensitivity").NotSpecialValue().IsInRange(sensitivity > 0.0, "Value must be greater than zero.", new object[0]);
		return new CoLinearImpl(sensitivity);
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Indices", Justification = "TODO")]
	public RelativeDataCollection Decimate(RelativeDataCollection data, IList<int> horizontalIndices, IList<int> verticalIndices, Size screenSize)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		bool condition = screenSize.Width > 1.0 && screenSize.Height > 1.0 && screenSize.Width * screenSize.Height < 2147483647.0;
		screenSize.GuardParam<Size>("screenSize").Satisfies(condition, "Size must be greater than one and less than the maximum value of Int32.", new object[0]);
		if (!DataOperationObject.GetCoordinateData(data, horizontalIndices, verticalIndices, out var horizontalData, out var verticalData))
		{
			return data;
		}
		int screenWidth = (int)Math.Ceiling(screenSize.Width);
		int screenHeight = (int)Math.Ceiling(screenSize.Height);
		return DecimateCore(data, horizontalData, verticalData, screenWidth, screenHeight);
	}

	protected virtual RelativeDataCollection DecimateCore(RelativeDataCollection data, RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight)
	{
		IList<Range<int>> removeRanges = GetRemoveRanges(horizontalData, verticalData, screenWidth, screenHeight);
		return DataOperationObject.RemoveBufferRanges(data, removeRanges, markRemoveLocations: false);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	protected abstract IList<Range<int>> GetRemoveRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int screenWidth, int screenHeight);
}
