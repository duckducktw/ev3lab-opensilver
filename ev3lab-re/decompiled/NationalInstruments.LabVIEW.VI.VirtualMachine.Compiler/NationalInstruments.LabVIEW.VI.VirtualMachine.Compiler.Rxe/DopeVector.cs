using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal struct DopeVector
{
	private ushort _offset;

	private ushort _elementSize;

	private ushort _elementCount;

	private ushort _backPointer;

	private ushort _linkIndex;

	internal DopeVector(ushort offset, ushort elementSize, ushort elementCount, ushort backPointer, ushort linkIndex)
	{
		_offset = offset;
		_elementSize = elementSize;
		_elementCount = elementCount;
		_backPointer = backPointer;
		_linkIndex = linkIndex;
	}

	internal void WriteToStream(MemoryStream stream)
	{
		RxeStreamBuilder.WriteUInt16ToStream(_offset, stream);
		RxeStreamBuilder.WriteUInt16ToStream(_elementSize, stream);
		RxeStreamBuilder.WriteUInt16ToStream(_elementCount, stream);
		RxeStreamBuilder.WriteUInt16ToStream(_backPointer, stream);
		RxeStreamBuilder.WriteUInt16ToStream(_linkIndex, stream);
	}
}
