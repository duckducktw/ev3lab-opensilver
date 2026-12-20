using System.Collections.Generic;
using System.Windows.Media;

namespace NationalInstruments.X3.Model.Block;

public class HardwareDefinition
{
	public string Name { get; set; }

	public string Label { get; set; }

	public string Target { get; set; }

	public string Direction { get; set; }

	public string AutoID { get; set; }

	public string HardwareIconPath { get; set; }

	public string ActivityHardwareIconPath { get; set; }

	public SolidColorBrush Color { get; set; }

	public double RangeScaleMin { get; set; }

	public double RangeScaleMax { get; set; }

	public List<HardwareModeInfo> ModeInfoList { get; set; }

	public HardwareDefinition()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		ModeInfoList = new List<HardwareModeInfo>();
		Color = new SolidColorBrush(Colors.White);
	}
}
