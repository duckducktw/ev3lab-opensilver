using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.PBrick;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class Parameter
{
	private class ParameterComparerHelper : IComparer<Parameter>
	{
		private readonly bool _compareByDataType;

		int IComparer<Parameter>.Compare(Parameter a, Parameter b)
		{
			int num = 0;
			if (_compareByDataType)
			{
				IComparer<DataBuilder> comparer = DataBuilderExtensions.PBRDataBuilderComparer();
				if (a.DataBuilder == null || b.DataBuilder == null)
				{
					int num2 = (int)((a.DBType.IsArray || a.DBType == BuiltinDataType.String) ? TypeCode.Int16 : a.DBType.TypeCode);
					int num3 = (int)((b.DBType.IsArray || b.DBType == BuiltinDataType.String) ? TypeCode.Int16 : b.DBType.TypeCode);
					if (num2 < num3)
					{
						return num = 1;
					}
					if (num2 > num3)
					{
						num = -1;
					}
				}
				else
				{
					num = comparer.Compare(a.DataBuilder, b.DataBuilder);
				}
			}
			if (num != 0)
			{
				return num;
			}
			if (a.ConnectorIndex > b.ConnectorIndex)
			{
				return 1;
			}
			if (a.ConnectorIndex < b.ConnectorIndex)
			{
				return -1;
			}
			if (a.IsInput && !b.IsInput)
			{
				return 1;
			}
			if (b.IsInput && !a.IsInput)
			{
				return -1;
			}
			if (a == b)
			{
				return 0;
			}
			throw new NotSupportedException("Insane connector pane");
		}

		internal ParameterComparerHelper(bool compareByType)
		{
			_compareByDataType = compareByType;
		}
	}

	public DataBuilder DataBuilder { get; private set; }

	public IDataType DBType { get; private set; }

	public bool IsInput { get; private set; }

	public bool IsOutput { get; private set; }

	public int ConnectorIndex { get; private set; }

	public Parameter(DataBuilder db, IDataType dataBuilderType, int connectorIndex, bool isInput, bool isOutput)
	{
		DataBuilder = db;
		DBType = dataBuilderType;
		IsInput = isInput;
		IsOutput = isOutput;
		ConnectorIndex = connectorIndex;
	}

	internal static IComparer<Parameter> ParameterComparer(bool compareByType)
	{
		return new ParameterComparerHelper(compareByType);
	}
}
