using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags", Justification = "Um, no")]
public enum FileFormatMessageCode
{
	None = 0,
	MissingTerminal = 1,
	MalformedTerminalConnectionList = 2,
	InvalidLogicalState = 4,
	InvalidViewState = 5,
	WireHasBadTerminals = 6,
	MissingWireJoints = 7,
	MissingWire = 8,
	MalformedIdentifier = 9,
	MalformedDirectionValue = 10,
	MalformedHotspot = 12,
	MalformedLeft = 13,
	MalformedTop = 14,
	MalformedTopLeft = 15,
	MalformedWidth = 16,
	MalformedHeight = 17,
	MalformedSize = 18,
	MalformedBounds = 19,
	MalformedWireJoints = 20,
	SkippedContent = 22,
	MalformedChunkCount = 23,
	MalformedRank = 24,
	MalformedComparisonMode = 25
}
