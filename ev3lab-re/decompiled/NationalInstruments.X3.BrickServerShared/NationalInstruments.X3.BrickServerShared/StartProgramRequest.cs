using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class StartProgramRequest : BrickServerRequest
{
	public string FileName { get; set; }

	public List<int> StartBlockOffsets { get; set; }
}
