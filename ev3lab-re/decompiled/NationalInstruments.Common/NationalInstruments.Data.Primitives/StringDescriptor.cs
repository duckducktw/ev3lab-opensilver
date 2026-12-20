using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct StringDescriptor : IDataTypeDescriptor<string>, IOpLosslessConversion<string, string>, IOpConversion<string, string>
{
	public string Convert(string value)
	{
		return value;
	}

	public ConversionResult TryConvert(string value, out string result)
	{
		result = value;
		return ConversionResult.Lossless;
	}

	public override string ToString()
	{
		return "StringDescriptor";
	}
}
