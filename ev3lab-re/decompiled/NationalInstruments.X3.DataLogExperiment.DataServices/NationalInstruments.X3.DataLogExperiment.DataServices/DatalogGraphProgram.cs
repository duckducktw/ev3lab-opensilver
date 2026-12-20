using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogGraphProgram
{
	public List<DatalogGraphProgramTrigger> AllTriggers { get; private set; }

	public List<DatalogGraphProgramZone> AllZones { get; private set; }

	public List<DatalogGraphProgramZone> EnabledZones
	{
		get
		{
			List<DatalogGraphProgramZone> list = new List<DatalogGraphProgramZone>();
			foreach (DatalogGraphProgramZone allZone in AllZones)
			{
				if (allZone.IsEnabled)
				{
					list.Add(allZone);
				}
			}
			return list;
		}
	}

	public DatalogGraphProgram()
	{
		AllZones = new List<DatalogGraphProgramZone>();
		AllZones.Add(new DatalogGraphProgramZone(DatalogGraphProgramZoneIndex.Zone0));
		AllZones.Add(new DatalogGraphProgramZone(DatalogGraphProgramZoneIndex.Zone1));
		AllZones.Add(new DatalogGraphProgramZone(DatalogGraphProgramZoneIndex.Zone2));
		AllTriggers = new List<DatalogGraphProgramTrigger>();
		AllTriggers.Add(new DatalogGraphProgramTrigger(25.0));
		AllTriggers.Add(new DatalogGraphProgramTrigger(10.0));
	}

	public DatalogGraphProgramZone GetEnabledZone(int index)
	{
		int num = 0;
		foreach (DatalogGraphProgramZone allZone in AllZones)
		{
			if (allZone.IsEnabled)
			{
				if (num == index)
				{
					return allZone;
				}
				num++;
			}
		}
		return new DatalogGraphProgramZone(DatalogGraphProgramZoneIndex.None);
	}

	public DatalogGraphProgramTrigger GetEnabledTrigger(int index)
	{
		int num = 0;
		foreach (DatalogGraphProgramTrigger allTrigger in AllTriggers)
		{
			if (allTrigger.IsEnabled)
			{
				if (num == index)
				{
					return allTrigger;
				}
				num++;
			}
		}
		return new DatalogGraphProgramTrigger(double.NaN);
	}

	public void EnableZone(int index, bool isEnabled)
	{
		if (index < AllZones.Count)
		{
			AllZones[index].IsEnabled = isEnabled;
		}
		EnableTriggers();
	}

	private void EnableTriggers()
	{
		int num = EnabledZones.Count - 1;
		if (num <= AllTriggers.Count)
		{
			for (int i = 0; i < AllTriggers.Count; i++)
			{
				AllTriggers[i].IsEnabled = i < num;
			}
		}
	}
}
