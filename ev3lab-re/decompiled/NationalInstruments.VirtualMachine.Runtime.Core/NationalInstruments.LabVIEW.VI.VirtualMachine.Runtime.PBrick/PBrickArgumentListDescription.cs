using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public sealed class PBrickArgumentListDescription : Attribute
{
	public ArgType[] ArgTypes { get; private set; }

	public PBrickArgumentListDescription()
	{
		ArgTypes = new ArgType[0];
	}

	public PBrickArgumentListDescription(ArgType type1)
	{
		ArgTypes = new ArgType[1] { type1 };
	}

	public PBrickArgumentListDescription(ArgType type1, ArgType type2)
	{
		ArgTypes = new ArgType[2] { type1, type2 };
	}

	public PBrickArgumentListDescription(ArgType type1, ArgType type2, ArgType type3)
	{
		ArgTypes = new ArgType[3] { type1, type2, type3 };
	}

	public PBrickArgumentListDescription(ArgType type1, ArgType type2, ArgType type3, ArgType type4)
	{
		ArgTypes = new ArgType[4] { type1, type2, type3, type4 };
	}

	public PBrickArgumentListDescription(ArgType type1, ArgType type2, ArgType type3, ArgType type4, ArgType type5)
	{
		ArgTypes = new ArgType[5] { type1, type2, type3, type4, type5 };
	}

	public PBrickArgumentListDescription(ArgType type1, ArgType type2, ArgType type3, ArgType type4, ArgType type5, ArgType type6, ArgType type7)
	{
		ArgTypes = new ArgType[7] { type1, type2, type3, type4, type5, type6, type7 };
	}
}
