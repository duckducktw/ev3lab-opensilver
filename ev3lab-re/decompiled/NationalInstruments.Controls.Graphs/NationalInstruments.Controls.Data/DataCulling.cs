using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Data;

[TypeConverter(typeof(EnumObjectConverter<DataCulling>))]
public abstract class DataCulling : DataOperationObject
{
	private sealed class NoneImpl : DataCulling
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

		protected override IList<Range<int>> GetCullRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData)
		{
			return Default<Range<int>>.EmptyArray;
		}
	}

	private sealed class PreservePointsImpl : DataCulling
	{
		private sealed class ValueTester : IValueTester
		{
			private readonly RelativeDataCollection _horizontalData;

			private readonly RelativeDataCollection _verticalData;

			public int Size => _horizontalData.Size;

			public ValueTester(RelativeDataCollection horizontalData, RelativeDataCollection verticalData)
			{
				_horizontalData = horizontalData;
				_verticalData = verticalData;
			}

			public bool IsInvalidValue(int valueIndex)
			{
				if (!IsOutOfRange(_horizontalData, valueIndex))
				{
					return IsOutOfRange(_verticalData, valueIndex);
				}
				return true;
			}

			private static bool IsOutOfRange(RelativeDataCollection data, int valueIndex)
			{
				bool flag = true;
				int num = 0;
				while (flag && num < data.Count)
				{
					double value = data[num][valueIndex];
					flag = !DataOperationObject.VisibleRange.Contains(value);
					num++;
				}
				return flag;
			}
		}

		public static readonly PreservePointsImpl Instance = new PreservePointsImpl();

		public override string Name => "PreservePoints";

		private PreservePointsImpl()
		{
		}

		protected override DataOperationComparison CompareOperation(DataOperationObject other)
		{
			if ((object)other.GetType().DeclaringType != typeof(DataCulling))
			{
				return DataOperationComparison.Unknown;
			}
			return DataOperationComparison.MoreAggressive;
		}

		protected override IList<Range<int>> GetCullRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData)
		{
			IValueTester valueTester = new ValueTester(horizontalData, verticalData);
			return DataOperationObject.GetRemoveRanges(valueTester);
		}
	}

	private sealed class PreserveLinesImpl : DataCulling
	{
		private sealed class ValueTester : IValueTester
		{
			private enum CullStatus : byte
			{
				Invalid,
				OutOfRange,
				Connected,
				InRange
			}

			private readonly RelativeDataCollection _horizontalData;

			private readonly RelativeDataCollection _verticalData;

			private CullStatus _currentStatus;

			private CullStatus _nextStatus;

			public int Size => _horizontalData.Size;

			public ValueTester(RelativeDataCollection horizontalData, RelativeDataCollection verticalData)
			{
				_horizontalData = horizontalData;
				_verticalData = verticalData;
				_currentStatus = GetPointCullStatus(horizontalData, verticalData, horizontalData.Size - 1);
				_nextStatus = CullStatus.Invalid;
			}

			public bool IsInvalidValue(int valueIndex)
			{
				CullStatus previousStatus = ((valueIndex != 0) ? GetPointCullStatus(_horizontalData, _verticalData, valueIndex - 1) : CullStatus.Invalid);
				if (_currentStatus == CullStatus.OutOfRange)
				{
					GetConnectedStatus(_horizontalData, _verticalData, valueIndex, ref previousStatus, ref _currentStatus, _nextStatus);
				}
				bool result = (int)_currentStatus <= 1;
				_nextStatus = _currentStatus;
				_currentStatus = previousStatus;
				return result;
			}

			private static CullStatus GetValueCullStatus(RelativeDataCollection data, int index)
			{
				bool flag = true;
				bool flag2 = true;
				int num = 0;
				while (flag && num < data.Count)
				{
					double num2 = data[num][index];
					flag2 &= double.IsNaN(num2);
					flag = flag2 || !DataOperationObject.VisibleRange.Contains(num2);
					num++;
				}
				if (!flag2)
				{
					if (!flag)
					{
						return CullStatus.InRange;
					}
					return CullStatus.OutOfRange;
				}
				return CullStatus.Invalid;
			}

			private static CullStatus GetPointCullStatus(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int index)
			{
				CullStatus valueCullStatus = GetValueCullStatus(horizontalData, index);
				if ((int)valueCullStatus > 1)
				{
					return GetValueCullStatus(verticalData, index);
				}
				return valueCullStatus;
			}

			private static void GetConnectedStatus(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int index, ref CullStatus previousStatus, ref CullStatus currentStatus, CullStatus nextStatus)
			{
				if (previousStatus == CullStatus.InRange || nextStatus == CullStatus.InRange)
				{
					currentStatus = CullStatus.Connected;
				}
				else if (previousStatus != CullStatus.Invalid && FormsVisibleLine(horizontalData, verticalData, index - 1))
				{
					currentStatus = CullStatus.Connected;
					if ((int)previousStatus < 2)
					{
						previousStatus = CullStatus.Connected;
					}
				}
				else if (nextStatus == CullStatus.Connected && FormsVisibleLine(horizontalData, verticalData, index))
				{
					currentStatus = CullStatus.Connected;
				}
			}

			private static bool FormsVisibleLine(RelativeDataCollection horizontalData, RelativeDataCollection verticalData, int index)
			{
				bool flag = false;
				int index2 = index + 1;
				int num = 0;
				while (!flag && num < horizontalData.Count)
				{
					double num2 = horizontalData[num][index];
					double num3 = horizontalData[num][index2];
					int num4 = 0;
					while (!flag && num4 < verticalData.Count)
					{
						double num5 = verticalData[num4][index];
						double num6 = verticalData[num4][index2];
						if (MathUtility.AreClose(num2, num3) || double.IsInfinity(num5) || double.IsInfinity(num6))
						{
							flag = IsStraightLineVisible(num2, num5, num6);
						}
						else if (MathUtility.AreClose(num5, num6) || double.IsInfinity(num2) || double.IsInfinity(num3))
						{
							flag = IsStraightLineVisible(num5, num2, num3);
						}
						else
						{
							OrderAndCap(num2, num3, out var min, out var max);
							OrderAndCap(num5, num6, out var min2, out var max2);
							double num7 = (num6 - num5) / (num3 - num2);
							double num8 = num5 - num7 * num2;
							double num9 = num7 + num8;
							double num10 = (0.0 - num8) / num7;
							double num11 = (1.0 - num8) / num7;
							flag = (num8 >= min2 && num8 <= max2) || (num9 >= min2 && num9 <= max2) || (num10 >= min && num10 <= max) || (num11 >= min && num11 <= max);
						}
						num4++;
					}
					num++;
				}
				return flag;
			}

			private static bool IsStraightLineVisible(double reference, double v0, double v1)
			{
				if (v0 < 0.0)
				{
					return v1 > 0.0 && DataOperationObject.VisibleRange.Contains(reference);
				}
				return v1 < 0.0 && DataOperationObject.VisibleRange.Contains(reference);
			}

			private static void OrderAndCap(double left, double right, out double min, out double max)
			{
				if (left <= right)
				{
					min = left;
					max = right;
				}
				else
				{
					min = right;
					max = left;
				}
				DataOperationObject.VisibleRange.Minimum.UseIfLarger(ref min);
				DataOperationObject.VisibleRange.Maximum.UseIfSmaller(ref max);
			}
		}

		public static readonly PreserveLinesImpl Instance = new PreserveLinesImpl();

		public override string Name => "PreserveLines";

		private PreserveLinesImpl()
		{
		}

		protected override DataOperationComparison CompareOperation(DataOperationObject other)
		{
			if ((object)other.GetType().DeclaringType != typeof(DataCulling))
			{
				return DataOperationComparison.Unknown;
			}
			if (other is PreservePointsImpl)
			{
				return DataOperationComparison.MoreConservative;
			}
			return DataOperationComparison.MoreAggressive;
		}

		protected override IList<Range<int>> GetCullRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData)
		{
			IValueTester valueTester = new ValueTester(horizontalData, verticalData);
			return DataOperationObject.GetRemoveRanges(valueTester);
		}
	}

	public static DataCulling None => NoneImpl.Instance;

	public static DataCulling PreservePoints => PreservePointsImpl.Instance;

	public static DataCulling PreserveLines => PreserveLinesImpl.Instance;

	internal static DataCulling PreserveAreas => NoneImpl.Instance;

	internal static DataCulling PreserveJointedAreas => NoneImpl.Instance;

	public sealed override Type UnderlyingType => typeof(DataCulling);

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Indices", Justification = "TODO")]
	public RelativeDataCollection Cull(RelativeDataCollection data, IList<int> horizontalIndices, IList<int> verticalIndices)
	{
		if (!DataOperationObject.GetCoordinateData(data, horizontalIndices, verticalIndices, out var horizontalData, out var verticalData))
		{
			return data;
		}
		IList<Range<int>> cullRanges = GetCullRanges(horizontalData, verticalData);
		return DataOperationObject.RemoveBufferRanges(data, cullRanges, markRemoveLocations: true);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	protected abstract IList<Range<int>> GetCullRanges(RelativeDataCollection horizontalData, RelativeDataCollection verticalData);
}
