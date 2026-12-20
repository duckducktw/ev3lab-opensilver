using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
public class VmbExternBuilder : VmbVIBuilder
{
	public string ViName { get; private set; }

	internal override int ContentLength => base.ContentLength;

	public VmbExternBuilder(bool isTop, TypeRef locals, TypeRef parameters, string viName)
		: base(isTop, locals, parameters)
	{
		ViName = viName;
	}

	internal override void WriteContents(BinaryWriter stream)
	{
		base.WriteContents(stream);
		stream.WriteConstArgBytes(ViName);
	}
}
