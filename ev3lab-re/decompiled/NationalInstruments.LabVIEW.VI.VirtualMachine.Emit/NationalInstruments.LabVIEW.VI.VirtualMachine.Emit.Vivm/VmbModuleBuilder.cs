using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vmb", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
public class VmbModuleBuilder
{
	private int _nextGlobalOffset;

	private int _nextTypeOffset;

	private List<VmbTypeBuilder> TypeList { get; set; }

	private List<VmbClumpBuilder> ClumpSectionList { get; set; }

	public TypeRef VoidType { get; private set; }

	public VmbModuleBuilder()
	{
		ClumpSectionList = new List<VmbClumpBuilder>();
		TypeList = new List<VmbTypeBuilder>();
		VoidType = DefineType(new VmbTypeBuilder(TypePrim.Void));
	}

	public TypeRef DefineType(VmbTypeBuilder type)
	{
		int nextTypeOffset = _nextTypeOffset;
		TypeList.Add(type);
		_nextTypeOffset++;
		return new TypeRef(nextTypeOffset);
	}

	public TypeRef DefineFunctionType(VmbTypeBuilder type)
	{
		int nextTypeOffset = _nextTypeOffset;
		TypeList.Add(type);
		_nextTypeOffset++;
		return new TypeRef(nextTypeOffset);
	}

	public VmbTypeBuilder LookupType(TypeRef typeRef)
	{
		return TypeList[typeRef.Offset];
	}

	public VmbArg DefineGlobal(TypeRef type)
	{
		int nextGlobalOffset = _nextGlobalOffset;
		_nextGlobalOffset += LookupType(type).GetTopSize();
		return new VmbArg(nextGlobalOffset, ArgType.GlobalOffset);
	}

	public VmbArg DefineGlobal(VmbTypeBuilder type)
	{
		int nextGlobalOffset = _nextGlobalOffset;
		_nextGlobalOffset += type.GetTopSize();
		return new VmbArg(nextGlobalOffset, ArgType.GlobalOffset);
	}

	public VmbVIBuilder DefineTopVI(TypeRef locals)
	{
		VmbVIBuilder vmbVIBuilder = new VmbVIBuilder(isTop: true, locals, VoidType);
		ClumpSectionList.Add(vmbVIBuilder);
		vmbVIBuilder.SectionIndex = Enumerable.Count(ClumpSectionList) + 1;
		return vmbVIBuilder;
	}

	public VmbVIBuilder DefineVI(TypeRef locals, TypeRef parameters)
	{
		VmbVIBuilder vmbVIBuilder = new VmbVIBuilder(isTop: false, locals, parameters);
		ClumpSectionList.Add(vmbVIBuilder);
		vmbVIBuilder.SectionIndex = Enumerable.Count(ClumpSectionList) + 1;
		return vmbVIBuilder;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public VmbExternBuilder DefineExternVI(TypeRef locals, TypeRef parameters, string viName)
	{
		return new VmbExternBuilder(isTop: false, locals, parameters, viName);
	}

	public VmbSubClumpBuilder DefineSubClump(int triggersNeeded, VmbVIBuilder owningVI)
	{
		VmbSubClumpBuilder vmbSubClumpBuilder = new VmbSubClumpBuilder(triggersNeeded, owningVI);
		ClumpSectionList.Add(vmbSubClumpBuilder);
		vmbSubClumpBuilder.SectionIndex = Enumerable.Count(ClumpSectionList) + 1;
		return vmbSubClumpBuilder;
	}

	private int TypeSectionSize()
	{
		int num = 1;
		num += TypeList.Count;
		return BinaryWriterExtensions.GetVbwUInt32Size(num) + num;
	}

	private void WriteTypeSection(BinaryWriter stream)
	{
		int count = TypeList.Count;
		int value = 1 + BinaryWriterExtensions.GetVbwUInt32Size(count) + count;
		stream.WriteVbwUInt(value);
		stream.Write((byte)9);
		stream.WriteVbwUInt(count);
		foreach (VmbTypeBuilder type in TypeList)
		{
			stream.Write((byte)type.Type);
		}
	}

	private int ClumpSectionSize()
	{
		int num = 0;
		foreach (VmbClumpBuilder clumpSection in ClumpSectionList)
		{
			num += clumpSection.Length;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "TODO")]
	public byte[] ToArray()
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		int num = 0;
		num++;
		num++;
		num += BinaryWriterExtensions.GetVbwUInt32Size(ClumpSectionList.Count);
		num += BinaryWriterExtensions.GetVbwUInt32Size(_nextGlobalOffset);
		num += TypeSectionSize();
		num += ClumpSectionSize();
		binaryWriter.WriteVbwUInt(num);
		binaryWriter.Write((byte)1);
		binaryWriter.WriteVbwUInt(1);
		binaryWriter.WriteVbwUInt(ClumpSectionList.Count);
		binaryWriter.WriteVbwUInt(_nextGlobalOffset);
		WriteTypeSection(binaryWriter);
		foreach (VmbClumpBuilder clumpSection in ClumpSectionList)
		{
			clumpSection.Write(binaryWriter);
		}
		return memoryStream.ToArray();
	}
}
