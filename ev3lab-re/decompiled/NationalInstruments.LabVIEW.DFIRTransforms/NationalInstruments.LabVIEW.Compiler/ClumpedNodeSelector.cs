using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

public class ClumpedNodeSelector : INodeSelector
{
	internal int CurrentClumpId { get; set; }

	public ClumpedNodeSelector()
	{
		CurrentClumpId = 0;
	}

	public int Select(IList<Node> nodeList)
	{
		if (nodeList.Count <= 0)
		{
			return -1;
		}
		int num = int.MaxValue;
		for (int num2 = nodeList.Count - 1; num2 >= 0; num2--)
		{
			int clumpId = nodeList[num2].ClumpId;
			if (clumpId == CurrentClumpId)
			{
				return num2;
			}
			if (clumpId < num)
			{
				num = clumpId;
			}
		}
		CurrentClumpId = num;
		for (int num3 = nodeList.Count - 1; num3 >= 0; num3--)
		{
			if (nodeList[num3].ClumpId == CurrentClumpId)
			{
				return num3;
			}
		}
		throw new InvalidOperationException("This code can never reach here");
	}
}
