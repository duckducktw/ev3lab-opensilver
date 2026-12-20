using System.Collections.Generic;

namespace NationalInstruments.X3.Model.Block;

public class NEWHardwareDefinition
{
	public PortDirection Direction { get; set; }

	public List<string> OtherAutoIDs { get; set; }

	public string EV3AutoID { get; set; }

	public string NXTPlotColor { get; set; }

	public string EV3PlotColor { get; set; }

	public List<string> AlternativePolyGroupNames { get; set; }

	public List<string> Units { get; set; }

	public string DefaultPort { get; set; }

	public NEWHardwareDefinition()
	{
		NXTPlotColor = "#FFFFFFFF";
		EV3PlotColor = "#FFFFFFFF";
		OtherAutoIDs = new List<string>();
		AlternativePolyGroupNames = new List<string>();
		Units = new List<string>();
	}
}
