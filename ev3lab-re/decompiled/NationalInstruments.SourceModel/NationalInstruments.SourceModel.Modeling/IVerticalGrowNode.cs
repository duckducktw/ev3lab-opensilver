using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface IVerticalGrowNode
{
	int VerticalChunkCount { get; set; }

	int FixedTerminalCount { get; }

	int TerminalsPerVerticalChunk { get; }

	int MinVerticalChunkCount { get; }

	[SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#", Justification = "TODO")]
	void CreateOneChunkOfTerminalsVertical(ref List<WireableTerminal> newTerminals);
}
