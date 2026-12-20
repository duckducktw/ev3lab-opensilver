using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "Internal type")]
internal struct MirrorDescriptor<TData, TOperations> : IOpComparison<Mirror<TData>>, IOpNumeric<Mirror<TData>>, IOpFormat<Mirror<TData>>, IDataTypeDescriptor<Mirror<TData>>, IOpConversion<string, Mirror<TData>> where TOperations : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>, IOpNumeric<TData>, IOpFormat<TData>
{
	private static readonly TOperations _ops = default;

	public Mirror<TData> One => new Mirror<TData>(_ops.One, isMirrored: false);

	public Mirror<TData> SmallestPositiveValue => new Mirror<TData>(_ops.SmallestPositiveValue, isMirrored: false);

	public Mirror<TData> Zero => new Mirror<TData>(_ops.Zero, isMirrored: false);

	public string RoundTripFormat => _ops.RoundTripFormat;

	public int Compare(Mirror<TData> left, Mirror<TData> right)
	{
		if (left.IsMirrored && right.IsMirrored)
		{
			return _ops.Compare(right.Value, left.Value);
		}
		if (!left.IsMirrored && !right.IsMirrored)
		{
			return _ops.Compare(left.Value, right.Value);
		}
		if (!left.IsMirrored)
		{
			return 1;
		}
		return -1;
	}

	public bool IsDefined(Mirror<TData> value)
	{
		return _ops.IsDefined(value.Value);
	}

	public bool IsInfinite(Mirror<TData> value)
	{
		return _ops.IsInfinite(value.Value);
	}

	public string ToString(Mirror<TData> value, string format, IFormatProvider formatProvider)
	{
		return _ops.ToString(value.Value, format, formatProvider);
	}

	public ConversionResult TryConvert(string value, out Mirror<TData> result)
	{
		ConversionResult result2 = _ops.TryConvert(value, out var result3);
		result = new Mirror<TData>(result3, isMirrored: false);
		return result2;
	}

	public Mirror<TData> Parse(string input, string format, IFormatProvider formatProvider)
	{
		TData value = _ops.Parse(input, format, formatProvider);
		return new Mirror<TData>(value, isMirrored: false);
	}

	public bool TryParse(string input, string format, IFormatProvider formatProvider, out Mirror<TData> result)
	{
		bool result2 = _ops.TryParse(input, format, formatProvider, out var result3);
		result = new Mirror<TData>(result3, isMirrored: false);
		return result2;
	}
}
