using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "Descriptors do not support equality.")]
public struct PointDescriptor : IOpMultiDimensional<Point>, IDataTypeDescriptor<Point>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(double),
		typeof(double)
	}.ToReadOnlyCollection();

	public Point GetDefaultValue()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(Point value, Trait decomposeOption)
	{
		return _dimensionDataTypes;
	}

	public IList<IBuffer> DecomposeValues(Buffer<Point> values, Trait decomposeOption)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		values.GuardParam("values").NotNull();
		int size = values.Size;
		double[] array = new double[size];
		double[] array2 = new double[size];
		for (int i = 0; i < size; i++)
		{
			Point val = values[i];
			array[i] = val.X;
			array2[i] = val.Y;
		}
		Buffer<double> buffer = BufferPool.Default.GetBuffer(array, Unit.None);
		Buffer<double> buffer2 = BufferPool.Default.GetBuffer(array2, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public Buffer<Point> ComposeValues(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_dimensionDataTypes);
		Buffer<double> buffer = dimensionValues[0].AssertType<Buffer<double>>(new string[0]);
		Buffer<double> buffer2 = dimensionValues[1].AssertType<Buffer<double>>(new string[0]);
		Point[] array = new Point[buffer.Size];
		for (int i = 0; i < array.Length; i++)
		{
			ref Point reference = ref array[i];
			reference = new Point(buffer[i], buffer2[i]);
		}
		return BufferPool.Default.GetBuffer(array, Unit.None);
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}
}
