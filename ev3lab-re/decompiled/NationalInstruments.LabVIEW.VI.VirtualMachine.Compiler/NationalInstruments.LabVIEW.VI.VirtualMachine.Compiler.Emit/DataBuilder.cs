using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class DataBuilder
{
	private List<DataBuilder> _fields;

	public IDataType BuilderType { get; private set; }

	internal object Value { get; private set; }

	public int TargetOffset { get; private set; }

	public int TargetSegment { get; private set; }

	public bool IsPerformanceCounter { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<DataBuilder> Fields => _fields;

	public StorageClass StorageClass { get; private set; }

	public bool IsCluster { get; private set; }

	public bool IsArray { get; private set; }

	public bool IsArrayField { get; private set; }

	public int IntValue
	{
		get
		{
			int num = 0;
			switch (Type.GetTypeCode(Value.GetType()))
			{
			case TypeCode.SByte:
				return (sbyte)Value;
			case TypeCode.Byte:
				return (byte)Value;
			case TypeCode.Int16:
				return (short)Value;
			case TypeCode.UInt16:
				return (ushort)Value;
			case TypeCode.Int32:
				return (int)Value;
			case TypeCode.UInt32:
				return (int)(uint)Value;
			case TypeCode.Int64:
				if ((long)Value <= int.MaxValue && (long)Value >= int.MinValue)
				{
					return (int)(long)Value;
				}
				throw new InvalidOperationException("Value is to large to convert to Int32.");
			case TypeCode.Boolean:
				return ((bool)Value) ? 1 : 0;
			default:
				throw new InvalidOperationException("Value is not convertible to a Int32 value.");
			}
		}
	}

	public void SetTargetOffset(int offset, int segment)
	{
		TargetOffset = offset;
		TargetSegment = segment;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public DataBuilder(IDataType type, object value, StorageClass storageClass)
	{
		IsArrayField = false;
		if (value != null && type.TypeCode != Type.GetTypeCode(value.GetType()) && (object)type.CompiledType != typeof(RXEMutex))
		{
			throw new ArgumentException("Type and value-type do not match.");
		}
		if ((object)type.CompiledType == typeof(RXESysCallCluster))
		{
			IsCluster = true;
		}
		else if (type.TypeCode == TypeCode.String)
		{
			IsArray = true;
			AddField(BuiltinDataType.Byte);
			IsCluster = false;
		}
		else
		{
			IsArray = type.IsArray;
			if (IsArray)
			{
				AddField(type.GetElementType());
			}
			IsCluster = DataTypeHelper.IsCluster(type);
		}
		if (type == BuiltinDataType.Double)
		{
			type = BuiltinDataType.Single;
			if (value != null)
			{
				value = Convert.ToSingle((double)value);
			}
		}
		if (value is string)
		{
			string text = value as string;
			if (!text.EndsWith("\0", StringComparison.Ordinal))
			{
				text += '\0';
			}
			value = text;
		}
		BuilderType = type;
		Value = value;
		StorageClass = storageClass;
	}

	public DataBuilder AddField(IDataType type)
	{
		if (_fields == null)
		{
			_fields = new List<DataBuilder>();
		}
		DataBuilder dataBuilder = new DataBuilder(type, null, StorageClass.Nested);
		if (IsArray)
		{
			dataBuilder.IsArrayField = true;
		}
		_fields.Add(dataBuilder);
		return dataBuilder;
	}

	public void PutGlobalInCluster(DataBuilder global)
	{
		if (_fields == null)
		{
			_fields = new List<DataBuilder>();
		}
		_fields.Add(global);
	}

	public DataBuilder Field(int index)
	{
		return _fields[index];
	}

	internal byte GetFlags()
	{
		if (IsArrayField || IsArray)
		{
			return 0;
		}
		if (Value == null)
		{
			return 1;
		}
		return 0;
	}
}
