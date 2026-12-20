using System.Collections.Generic;

namespace NationalInstruments.X3.BrickServerShared;

public class StartDataLogSessionRequest : BrickServerRequest
{
	public string DeploymentFolderName { get; set; }

	public string LogFileBaseName { get; set; }

	public double Duration { get; set; }

	public double Rate { get; set; }

	public bool IsHighRate { get; set; }

	public List<DataLogPortConfigInfo> PortSensorPairs { get; set; }
}
