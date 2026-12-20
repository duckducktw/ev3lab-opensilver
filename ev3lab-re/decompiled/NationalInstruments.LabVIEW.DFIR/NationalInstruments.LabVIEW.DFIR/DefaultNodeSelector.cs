using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.DFIR;

public class DefaultNodeSelector : INodeSelector
{
	public int Select(IList<Node> nodeList)
	{
		return nodeList.Count - 1;
	}
}
