using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class DataLogSessionDataResponse : BrickServerResponse
{
	public List<DataLogDataPoint> Data { get; set; }
}
