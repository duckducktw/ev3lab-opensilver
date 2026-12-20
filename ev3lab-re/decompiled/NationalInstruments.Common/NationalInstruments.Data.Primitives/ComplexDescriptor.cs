using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct ComplexDescriptor : IOpMultiDimensional<ComplexDouble>, IDataTypeDescriptor<ComplexDouble>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(double),
		typeof(double)
	}.ToReadOnlyCollection();

	public ComplexDouble GetDefaultValue()
	{
		return default;
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(ComplexDouble value, Trait decomposeOption)
	{
		return _dimensionDataTypes;
	}

	public IList<IBuffer> DecomposeValues(Buffer<ComplexDouble> values, Trait decomposeOption)
	{
		values.GuardParam("values").NotNull();
		ComplexDouble[] complexData = values.ToArray();
		double[] realData;
		double[] imaginaryData;
		if (decomposeOption == CoordinateSystemTrait.Polar)
		{
			ComplexDouble.DecomposeArrayPolar(complexData, out realData, out imaginaryData);
		}
		else
		{
			ComplexDouble.DecomposeArray(complexData, out realData, out imaginaryData);
		}
		Buffer<double> buffer = BufferPool.Default.GetBuffer(realData, Unit.None);
		Buffer<double> buffer2 = BufferPool.Default.GetBuffer(imaginaryData, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public Buffer<ComplexDouble> ComposeValues(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_dimensionDataTypes);
		Buffer<double> source = dimensionValues[0].AssertType<Buffer<double>>(new string[0]);
		Buffer<double> source2 = dimensionValues[1].AssertType<Buffer<double>>(new string[0]);
		ComplexDouble[] samples = ((composeOption == CoordinateSystemTrait.Polar) ? ComplexDouble.ComposeArrayPolar(source.ToArray(), source2.ToArray()) : ComplexDouble.ComposeArray(source.ToArray(), source2.ToArray()));
		return BufferPool.Default.GetBuffer(samples, Unit.None);
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}
}
