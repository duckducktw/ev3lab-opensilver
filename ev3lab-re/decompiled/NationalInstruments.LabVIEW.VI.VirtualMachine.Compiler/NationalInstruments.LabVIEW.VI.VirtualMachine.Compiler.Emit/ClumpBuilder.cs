using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class ClumpBuilder
{
	internal List<ClumpBuilder> _DependentList;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public ViBuilder OwningVi { get; private set; }

	public DataBuilder CallingClumpStore { get; set; }

	public ByteCodeGenerator CodeGenerator { get; private set; }

	public ushort FireCount { get; set; }

	public int Index { get; set; }

	internal bool IsOwned { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public ClumpBuilder(ViBuilder owingVi)
	{
		OwningVi = owingVi;
		_DependentList = new List<ClumpBuilder>();
		CodeGenerator = new ByteCodeGenerator(this);
		IsOwned = false;
	}

	public DataBuilder DefineLocal(IDataType type)
	{
		return OwningVi.DefineLocal(type);
	}
}
