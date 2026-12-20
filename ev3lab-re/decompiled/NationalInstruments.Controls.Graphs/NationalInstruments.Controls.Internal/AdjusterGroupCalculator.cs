using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal sealed class AdjusterGroupCalculator
{
	private sealed class AdjusterGroup
	{
		private readonly HashSet<int> _indices = new HashSet<int>();

		private readonly HashSet<IScale> _scales = new HashSet<IScale>();

		public IEnumerable<int> Indices => _indices;

		public void Add(int index, IEnumerable<IScale> scales)
		{
			_indices.Add(index);
			_scales.UnionWith(scales);
		}

		public bool IsUsingAnyMapper(IEnumerable<IScale> scales)
		{
			return _scales.Overlaps(scales);
		}

		public void MergeWith(AdjusterGroup other)
		{
			_indices.UnionWith(other._indices);
			_scales.UnionWith(other._scales);
		}
	}

	private readonly List<AdjusterGroup> _adjusterGroups = new List<AdjusterGroup>();

	public void Add(int index, IScale[] scales)
	{
		List<AdjusterGroup> list = new List<AdjusterGroup>();
		foreach (AdjusterGroup adjusterGroup4 in _adjusterGroups)
		{
			if (adjusterGroup4.IsUsingAnyMapper(scales))
			{
				list.Add(adjusterGroup4);
			}
		}
		if (list.Count == 0)
		{
			AdjusterGroup adjusterGroup = new AdjusterGroup();
			adjusterGroup.Add(index, scales);
			_adjusterGroups.Add(adjusterGroup);
			return;
		}
		AdjusterGroup adjusterGroup2 = list[0];
		adjusterGroup2.Add(index, scales);
		for (int num = list.Count - 1; num > 0; num--)
		{
			AdjusterGroup adjusterGroup3 = list[num];
			adjusterGroup2.MergeWith(adjusterGroup3);
			_adjusterGroups.Remove(adjusterGroup3);
		}
	}

	public IEnumerable<IEnumerable<int>> GetGroupInformation()
	{
		return _adjusterGroups.Select((AdjusterGroup ag) => ag.Indices);
	}
}
