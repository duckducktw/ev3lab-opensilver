using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
internal class CLRAssignClumpsToGlobs : IAssignClumpsToGlobs
{
	private Dictionary<Clump, int> _fireCounts;

	private List<Clump> _readyClumps;

	public void AssignClumpsToGlobs(IList<Clump> diagramClumps)
	{
		_fireCounts = new Dictionary<Clump, int>();
		_readyClumps = new List<Clump>();
		foreach (Clump diagramClump in diagramClumps)
		{
			ProcessClumpsOfDiagram(diagramClump.ClumpsOfDiagram);
		}
	}

	private void ChooseSuccessor(Clump clump)
	{
		Clump clump2 = null;
		double num = double.MinValue;
		foreach (Clump item in clump.DownstreamClumps.Where((Clump c) => c.Owner == null))
		{
			double dataSizeScore = GetDataSizeScore(clump, item);
			dataSizeScore += GetConnectionScore(item);
			if (dataSizeScore > num)
			{
				num = dataSizeScore;
				clump2 = item;
			}
		}
		if (clump2 != null)
		{
			clump2.Owner = clump;
		}
	}

	private void ProcessClump(Clump clump)
	{
		ChooseSuccessor(clump);
		FireClump(clump);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double GetConnectionScore(Clump clump)
	{
		return -0.001 * (double)clump.DownstreamClumps.Count;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double GetDataSizeScore(Clump currentClump, Clump candidate)
	{
		double num = 0.0;
		double x = 25.0;
		foreach (Terminal item in currentClump.PerimeterTerminals.Where((Terminal t) => t.IsConnected && candidate.PerimeterTerminals.Contains(t.ConnectedTerminal)))
		{
			int num2 = 0;
			if (item.DataType.IsArray)
			{
				num2 = item.DataType.GetArrayRank();
			}
			num += System.Math.Pow(x, num2);
		}
		return num;
	}

	private void InitializeFireCounts(IList<Clump> clumpsOfDiagram)
	{
		foreach (Clump item in clumpsOfDiagram)
		{
			_fireCounts[item] = item.DownstreamClumps.Count;
		}
	}

	private Clump PickClumpToProcess(IList<Clump> readyClumps)
	{
		double num = double.MinValue;
		Clump clump = null;
		foreach (Clump readyClump in readyClumps)
		{
			double connectionScore = GetConnectionScore(readyClump);
			if (connectionScore > num)
			{
				num = connectionScore;
				clump = readyClump;
			}
		}
		clump.VerifyValueIsNotNull("clumpToProcess");
		return clump;
	}

	private void ProcessClumpsOfDiagram(IList<Clump> clumpsOfDiagram)
	{
		InitializeFireCounts(clumpsOfDiagram);
		FireClump(clumpsOfDiagram[0]);
		while (_readyClumps.Count > 0)
		{
			Clump clump = PickClumpToProcess(_readyClumps);
			_readyClumps.Remove(clump);
			ProcessClump(clump);
		}
	}

	private void FireClump(Clump clump)
	{
		foreach (Clump upstreamClump in clump.UpstreamClumps)
		{
			_fireCounts[upstreamClump]--;
			if (_fireCounts[upstreamClump] == 0)
			{
				_readyClumps.Add(upstreamClump);
			}
		}
	}
}
