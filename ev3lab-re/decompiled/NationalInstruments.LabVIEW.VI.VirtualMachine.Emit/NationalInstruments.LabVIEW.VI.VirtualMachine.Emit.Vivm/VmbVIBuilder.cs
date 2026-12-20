using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
public class VmbVIBuilder : VmbClumpBuilder
{
	public TypeRef Locals { get; private set; }

	public TypeRef Parameters { get; private set; }

	internal override int ContentLength => base.ContentLength + BinaryWriterExtensions.GetVbwUInt32Size(Parameters.Offset) + BinaryWriterExtensions.GetVbwUInt32Size(Locals.Offset) + (int)Buffer.Length;

	public VmbVIBuilder(bool isTop, TypeRef locals, TypeRef parameters)
	{
		SectionType = (isTop ? ModuleSection.TopVISection : ModuleSection.VISection);
		TriggersNeeded = ((!isTop) ? 1 : 0);
		Locals = locals;
		Parameters = parameters;
	}

	internal override void WriteContents(BinaryWriter stream)
	{
		base.WriteContents(stream);
		stream.WriteVbwUInt(Parameters.Offset);
		stream.WriteVbwUInt(Locals.Offset);
		stream.Write(Buffer.ToArray());
	}
}
