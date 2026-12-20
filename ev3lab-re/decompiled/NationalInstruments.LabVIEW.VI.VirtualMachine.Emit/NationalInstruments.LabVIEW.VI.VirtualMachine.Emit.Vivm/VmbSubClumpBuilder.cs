using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
public class VmbSubClumpBuilder : VmbClumpBuilder
{
	public VmbVIBuilder OwingVI { get; private set; }

	internal override int ContentLength => base.ContentLength + BinaryWriterExtensions.GetVbwUInt32Size(OwingVI.SectionIndex) + (int)Buffer.Length;

	public VmbSubClumpBuilder(int triggersNeeded, VmbVIBuilder owningVI)
	{
		SectionType = ModuleSection.SubClump;
		TriggersNeeded = triggersNeeded;
		OwingVI = owningVI;
	}

	internal override void WriteContents(BinaryWriter stream)
	{
		base.WriteContents(stream);
		stream.WriteVbwUInt(OwingVI.SectionIndex);
		stream.Write(Buffer.ToArray());
	}
}
