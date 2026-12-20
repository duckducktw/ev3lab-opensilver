using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class CopyData : DataVisitor
{
	public object Result { get; private set; }

	public CopyData(object source)
	{
		DispatchToType(source);
	}

	protected override void VisitData(object source)
	{
		Result = source;
	}

	protected override void VisitArray(object source)
	{
		Array array = source as Array;
		Array array2 = (Array)array.Clone();
		IDataType dataType = BuiltinDataType.FromType(array2.GetType().GetElementType());
		if (dataType.IsArray || (dataType.IsValueType && !dataType.IsPrimitive) || dataType.IsValueClass())
		{
			bool flag = false;
			int rank = array.Rank;
			int[] array3 = new int[rank];
			for (int i = 0; i < rank; i++)
			{
				array3[i] = array.GetLength(i);
				flag |= array3[i] == 0;
			}
			if (!flag)
			{
				int[] array4 = new int[rank];
				int num;
				do
				{
					DispatchToType(array.GetValue(array4));
					array2.SetValue(Result, array4);
					num = rank - 1;
					array4[num]++;
					while (array4[num] == array3[num])
					{
						array4[num] = 0;
						num--;
						if (num < 0)
						{
							break;
						}
						array4[num]++;
					}
				}
				while (num >= 0);
			}
		}
		Result = array2;
	}

	protected override void VisitCluster(object source)
	{
		throw new NotImplementedException();
	}

	protected override void VisitValueClass(object source)
	{
		throw new NotImplementedException();
	}
}
