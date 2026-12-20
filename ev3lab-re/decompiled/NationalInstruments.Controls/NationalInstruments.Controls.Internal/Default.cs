using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal static class Default<TData>
{
	public static readonly TData[] EmptyArray = new TData[0];

	private static Range<TData>? _range;

	private static IDataTypeDescriptor<TData> _descriptor;

	public static Range<TData> Range
	{
		get
		{
			if (!_range.HasValue)
			{
				IOpComparison<TData> comparer = new Range<TData>(default, default).Comparer;
				IOpConversion<double, TData> opConversion = comparer as IOpConversion<double, TData>;
				IOpNumeric<TData> opNumeric = comparer as IOpNumeric<TData>;
				TData result;
				TData result2;
				if (opConversion != null)
				{
					opConversion.TryConvert(0.0, out result);
					opConversion.TryConvert(10.0, out result2);
				}
				else if (opNumeric != null)
				{
					result = opNumeric.Zero;
					result2 = opNumeric.One;
				}
				else
				{
					result = default;
					result2 = default;
				}
				_range = new Range<TData>(result, result2, comparer);
			}
			return _range.Value;
		}
	}

	public static IDataTypeDescriptor<TData> Descriptor
	{
		get
		{
			if (_descriptor == null)
			{
				_descriptor = DataTypeDescriptors.GetDescriptorInstance<TData>();
			}
			return _descriptor;
		}
	}

	public static IOpComparison<TData> Comparer => Descriptor.AssertType<IOpComparison<TData>>(new string[0]);

	public static IOpFormat<TData> Formatter => Descriptor.AssertTypeOrNull<IOpFormat<TData>>(new string[0]);
}
