namespace NationalInstruments.SourceModel.Modeling;

public enum ContentState
{
	Start,
	PartiallyParsed,
	FullyParsed,
	Unplaced,
	Attached,
	CommitDetached,
	Detached,
	End
}
