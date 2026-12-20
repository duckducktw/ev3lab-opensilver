using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class PingResponse : BrickServerResponse
{
	public List<BrickServerResponse> ResponseBuffer { get; set; }

	public DateTime Timestamp { get; set; }
}
