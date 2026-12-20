using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class LiveSensorResponse : BrickServerResponse
{
	public List<HardwarePortValue> HardwarePortValues { get; set; }
}
