using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
public class ViBuilder : CallableBuilder
{
	public string Name { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<DataBuilder> Locals { get; set; }

	public DataBuilder MyMutex { get; set; }

	public bool IsSubVI { get; set; }

	public ClumpBuilder RootClump { get; private set; }

	public bool IsReentrant { get; private set; }

	public int ReentrantCallerAdditionalHeaderCount { get; private set; }

	public Dictionary<int, ClumpBuilder> Clumps { get; internal set; }

	public bool FoundRootClump { get; set; }

	public ViBuilder(string name, bool isReentrant)
	{
		Locals = new List<DataBuilder>();
		Clumps = new Dictionary<int, ClumpBuilder>();
		Parameters = new List<Parameter>();
		RootClump = DefineOrGetClump(-1);
		Name = name;
		FoundRootClump = false;
		IsReentrant = isReentrant;
		ReentrantCallerAdditionalHeaderCount = -1;
	}

	public DataBuilder DefineLocal(IDataType type)
	{
		DataBuilder dataBuilder = new DataBuilder(type, null, StorageClass.Local);
		Locals.Add(dataBuilder);
		return dataBuilder;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public DataBuilder DefineLocal(IDataType type, object value)
	{
		DataBuilder dataBuilder = new DataBuilder(type, value, StorageClass.Local);
		Locals.Add(dataBuilder);
		return dataBuilder;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "The method performs a time-consuming operation. The method is perceivably slower than the time that is required to set or get the value of a field.")]
	public ReadOnlyCollection<DataBuilder> GetNonParameterLocals()
	{
		List<DataBuilder> list = new List<DataBuilder>();
		List<DataBuilder> list2 = new List<DataBuilder>();
		foreach (Parameter parameter in Parameters)
		{
			list.Add(parameter.DataBuilder);
		}
		foreach (DataBuilder local in Locals)
		{
			if (!list.Contains(local))
			{
				list2.Add(local);
			}
		}
		return list2.AsReadOnly();
	}

	public ClumpBuilder DefineOrGetClump(int id)
	{
		if (Clumps.ContainsKey(id))
		{
			return Clumps[id];
		}
		ClumpBuilder clumpBuilder = new ClumpBuilder(this);
		clumpBuilder.FireCount = 0;
		Clumps.Add(id, clumpBuilder);
		return clumpBuilder;
	}

	internal int AddReentrantCaller()
	{
		return ++ReentrantCallerAdditionalHeaderCount;
	}
}
