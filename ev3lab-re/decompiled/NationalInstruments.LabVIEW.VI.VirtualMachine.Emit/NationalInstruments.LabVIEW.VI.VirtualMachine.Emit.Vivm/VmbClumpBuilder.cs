using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vmb", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "TODO")]
public class VmbClumpBuilder : BinaryWriter
{
	public MemoryStream Buffer { get; private set; }

	public ModuleSection SectionType { get; set; }

	public int SectionIndex { get; set; }

	public int TriggersNeeded { get; set; }

	public int Length
	{
		get
		{
			int contentLength = ContentLength;
			return BinaryWriterExtensions.GetVbwUInt32Size(contentLength) + contentLength;
		}
	}

	internal virtual int ContentLength => BinaryWriterExtensions.GetVbwUInt32Size((int)SectionType) + BinaryWriterExtensions.GetVbwUInt32Size(TriggersNeeded);

	public int Position => (int)BaseStream.Position;

	private VmbClumpBuilder(MemoryStream memoryStream)
		: base(memoryStream)
	{
		Buffer = memoryStream;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "todo")]
	public VmbClumpBuilder()
		: this(new MemoryStream())
	{
	}

	public void Write(BinaryWriter stream)
	{
		stream.WriteVbwUInt(ContentLength);
		WriteContents(stream);
	}

	internal virtual void WriteContents(BinaryWriter stream)
	{
		stream.WriteVbwUInt((int)SectionType);
		stream.WriteVbwUInt(TriggersNeeded);
	}
}
