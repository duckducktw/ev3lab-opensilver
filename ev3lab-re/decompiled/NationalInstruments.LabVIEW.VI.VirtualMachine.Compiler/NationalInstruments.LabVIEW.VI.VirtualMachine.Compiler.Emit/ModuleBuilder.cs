using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class ModuleBuilder
{
	private Dictionary<object, DataBuilder> _constants;

	public AllocatorDictionary AllocatorDictionary { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public Dictionary<string, ViBuilder> ViBuilders { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Globals", Justification = "TODO")]
	public List<DataBuilder> Globals { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Perf", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	public ModuleBuilder()
	{
		Globals = new List<DataBuilder>();
		ViBuilders = new Dictionary<string, ViBuilder>();
		AllocatorDictionary = new AllocatorDictionary();
		_constants = new Dictionary<object, DataBuilder>();
	}

	public ViBuilder DefineVI(string name, bool isReentrant)
	{
		ViBuilder viBuilder = new ViBuilder(name, isReentrant);
		ViBuilders.Add(name, viBuilder);
		return viBuilder;
	}

	public void MoveGlobalToCluster(DataBuilder global, DataBuilder cluster)
	{
		cluster.PutGlobalInCluster(global);
		if (Globals.Remove(global))
		{
			return;
		}
		foreach (ViBuilder value in ViBuilders.Values)
		{
			if (value.Locals.Remove(global))
			{
				break;
			}
		}
	}

	public DataBuilder DefinePerformanceCounter(string sourceId)
	{
		DataBuilder dataBuilder = DefineGlobal(BuiltinDataType.Int32, null);
		dataBuilder.IsPerformanceCounter = true;
		AllocatorDictionary.Add(sourceId, dataBuilder);
		return dataBuilder;
	}

	public DataBuilder DefineConstant(IDataType dataType, double value)
	{
		return dataType.TypeCode switch
		{
			TypeCode.SByte => DefineConstant((sbyte)value), 
			TypeCode.Byte => DefineConstant((byte)value), 
			TypeCode.UInt16 => DefineConstant((ushort)value), 
			TypeCode.Int16 => DefineConstant((short)value), 
			TypeCode.UInt32 => DefineConstant((uint)value), 
			TypeCode.Int32 => DefineConstant((int)value), 
			TypeCode.Single => DefineConstant((float)value), 
			TypeCode.Double => DefineConstant(value), 
			_ => throw new InvalidOperationException("Reference type must be numeric"), 
		};
	}

	public DataBuilder DefineConstant(object value)
	{
		if (!_constants.TryGetValue(value, out var value2))
		{
			IDataType type = BuiltinDataType.FromType(value.GetType());
			value2 = new DataBuilder(type, value, StorageClass.Constant);
			Globals.Add(value2);
			_constants.Add(value, value2);
		}
		return value2;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public DataBuilder DefineGlobal(IDataType type, object value)
	{
		DataBuilder dataBuilder = new DataBuilder(type, value, StorageClass.Global);
		Globals.Add(dataBuilder);
		return dataBuilder;
	}

	public DataBuilder DefineMutex()
	{
		IDataType type = BuiltinDataType.FromType(typeof(RXEMutex));
		return DefineGlobal(type, uint.MaxValue);
	}

	internal ViBuilder CreateOrGetVI(string name, bool isReentrant)
	{
		name = name.Replace("Project:", string.Empty);
		if (ViBuilders.ContainsKey(name))
		{
			return ViBuilders[name];
		}
		return DefineVI(name, isReentrant);
	}
}
