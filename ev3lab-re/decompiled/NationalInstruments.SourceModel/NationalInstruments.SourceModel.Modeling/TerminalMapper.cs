using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Modeling;

[ExportProjectService("NationalInstruments.SourceModel.Modeling.ITerminalMapper")]
public class TerminalMapper : ProjectService, ITerminalMapper
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static ITerminalMapper GetTerminalMapper(Content content)
	{
		ITerminalMapper terminalMapper = null;
		if (content != null && content.File != null && content.File.Envoy != null)
		{
			terminalMapper = content.File.Envoy.QueryService<ITerminalMapper>().FirstOrDefault();
		}
		if (terminalMapper == null)
		{
			terminalMapper = new TerminalMapper();
		}
		return terminalMapper;
	}

	public virtual IEnumerable<Mapping<Terminal>> MapTerminalsForRelink(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals)
	{
		return MapTerminalsCore(fromTerminals, toTerminals, TerminalMapperReason.Relink, requireExactMatch: false);
	}

	public virtual IEnumerable<Mapping<Terminal>> MapTerminalsForReplace(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals)
	{
		return MapTerminalsCore(fromTerminals, toTerminals, TerminalMapperReason.Replace, requireExactMatch: false);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "reason", Justification = "TODO")]
	protected IEnumerable<Mapping<Terminal>> MapTerminalsCore(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals, TerminalMapperReason reason, bool requireExactMatch)
	{
		List<Terminal> list = fromTerminals.ToList();
		List<Terminal> list2 = toTerminals.ToList();
		List<Mapping<Terminal>> list3 = new List<Mapping<Terminal>>();
		MapExactTerminalMatches(list3, list, list2);
		if (!requireExactMatch)
		{
			if (list.Count > 0 && list2.Count == 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list3.Add(new Mapping<Terminal>(list[i], null, 1.0));
				}
			}
			else if (list.Count == 0 && list2.Count > 0)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					list3.Add(new Mapping<Terminal>(null, list2[j], 1.0));
				}
			}
			else if (list.Count == 1 && list2.Count == 1)
			{
				list3.Add(new Mapping<Terminal>(list[0], list2[0], 1.0));
			}
			else if (list.Count > 0 && list2.Count > 0)
			{
				return list3.Concat(MapBestTerminalMatches(list, list2));
			}
		}
		else
		{
			if (list.Count > 0)
			{
				for (int k = 0; k < list.Count; k++)
				{
					list3.Add(new Mapping<Terminal>(list[k], null, 1.0));
				}
			}
			if (list2.Count > 0)
			{
				for (int l = 0; l < list2.Count; l++)
				{
					list3.Add(new Mapping<Terminal>(null, list2[l], 1.0));
				}
			}
		}
		return list3;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool AreEqual(Terminal fromTerminal, Terminal toTerminal)
	{
		if (fromTerminal.Name.Equals(toTerminal.Name) && fromTerminal.DataType == toTerminal.DataType)
		{
			return fromTerminal.Direction == toTerminal.Direction;
		}
		return false;
	}

	private void MapExactTerminalMatches(List<Mapping<Terminal>> mappings, List<Terminal> from, List<Terminal> to)
	{
		MapExactTerminalMatchesOrdered(mappings, from, to);
		MapExactTerminalMatchesUnordered(mappings, from, to);
	}

	private void MapExactTerminalMatchesOrdered(List<Mapping<Terminal>> mappings, List<Terminal> from, List<Terminal> to)
	{
		int num = Math.Min(from.Count, to.Count);
		int num2 = -1;
		for (int i = 0; i < num && AreEqual(from[i], to[i]); i++)
		{
			num2 = i;
		}
		for (int j = 0; j <= num2; j++)
		{
			mappings.Add(new Mapping<Terminal>(from[j], to[j], 1.0));
		}
		if (num2 != -1)
		{
			from.RemoveRange(0, num2 + 1);
			to.RemoveRange(0, num2 + 1);
		}
	}

	private void MapExactTerminalMatchesUnordered(List<Mapping<Terminal>> mappings, List<Terminal> from, List<Terminal> to)
	{
		if (from.Count <= 0 || to.Count <= 0)
		{
			return;
		}
		for (int num = from.Count - 1; num >= 0; num--)
		{
			for (int num2 = to.Count - 1; num2 >= 0; num2--)
			{
				if (AreEqual(from[num], to[num2]))
				{
					mappings.Add(new Mapping<Terminal>(from[num], to[num2], 1.0));
					to.RemoveAt(num2);
					from.RemoveAt(num);
					break;
				}
			}
		}
	}

	private IEnumerable<Mapping<Terminal>> MapBestTerminalMatches(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals)
	{
		IEnumerable<Mapping<Terminal>> highest = MapBestTerminalMatchesHelper(fromTerminals, toTerminals);
		if (fromTerminals.Count() > toTerminals.Count())
		{
			IEnumerable<Mapping<Terminal>> second = from f in fromTerminals
				where !highest.Any((Mapping<Terminal> m) => m.From == f)
				select new Mapping<Terminal>(f, null, 0.0);
			return highest.Concat(second);
		}
		if (fromTerminals.Count() < toTerminals.Count())
		{
			IEnumerable<Mapping<Terminal>> second2 = from t in toTerminals
				where !highest.Any((Mapping<Terminal> m) => m.To == t)
				select new Mapping<Terminal>(null, t, 0.0);
			return highest.Concat(second2);
		}
		return highest;
	}

	private IEnumerable<Mapping<Terminal>> MapBestTerminalMatchesHelper(IEnumerable<Terminal> fromTerminals, IEnumerable<Terminal> toTerminals)
	{
		IEnumerable<Mapping<Terminal>> all = from m in AllPossibleTerminalMappings(fromTerminals, toTerminals)
			orderby m.Weight descending
			select m;
		while (all.Count() > 0)
		{
			Mapping<Terminal> top = all.First();
			yield return top;
			all = all.ToList().Except(all.Where((Mapping<Terminal> m) => m == top || m.From == top.From || m.To == top.To).ToList());
		}
	}

	private IEnumerable<Mapping<Terminal>> AllPossibleTerminalMappings(IEnumerable<Terminal> from, IEnumerable<Terminal> to)
	{
		foreach (Terminal fromTerminal in from)
		{
			foreach (Terminal toTerminal in to)
			{
				yield return new Mapping<Terminal>(fromTerminal, toTerminal, CalculateRank(fromTerminal, toTerminal));
			}
		}
	}

	private double CalculateRank(Terminal from, Terminal to)
	{
		return 0.4 * RankIdentifiers(from.Identifier, to.Identifier) + 0.3 * RankDirection(from.Direction, to.Direction) + 0.2 * RankDataTypes(from.DataType, to.DataType) + 0.1 * RankIndex(from.Index, to.Index);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private double RankDataTypes(IDataType fromDataType, IDataType toDataType)
	{
		if (fromDataType == toDataType)
		{
			return 1.0;
		}
		switch (fromDataType.TypeCode)
		{
		case TypeCode.Boolean:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Boolean:
				return 1.0;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Byte:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Byte:
				return 1.0;
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return 0.9;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.8;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Char:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Char:
				return 1.0;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Double:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Double:
				return 1.0;
			case TypeCode.Single:
				return 0.9;
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return 0.8;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Int16:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Int16:
				return 1.0;
			case TypeCode.SByte:
			case TypeCode.Int32:
			case TypeCode.Int64:
				return 0.9;
			case TypeCode.Byte:
			case TypeCode.UInt16:
			case TypeCode.UInt32:
			case TypeCode.UInt64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Int32:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Int32:
				return 1.0;
			case TypeCode.SByte:
			case TypeCode.Int16:
			case TypeCode.Int64:
				return 0.9;
			case TypeCode.Byte:
			case TypeCode.UInt16:
			case TypeCode.UInt32:
			case TypeCode.UInt64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Int64:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Int64:
				return 1.0;
			case TypeCode.SByte:
			case TypeCode.Int16:
			case TypeCode.Int32:
				return 0.9;
			case TypeCode.Byte:
			case TypeCode.UInt16:
			case TypeCode.UInt32:
			case TypeCode.UInt64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Object:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Object:
				return RankObjectDataTypes(fromDataType, toDataType);
			}
			break;
		case TypeCode.SByte:
			switch (toDataType.TypeCode)
			{
			case TypeCode.SByte:
				return 1.0;
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
				return 0.9;
			case TypeCode.Byte:
			case TypeCode.UInt16:
			case TypeCode.UInt32:
			case TypeCode.UInt64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.Single:
			switch (toDataType.TypeCode)
			{
			case TypeCode.Single:
				return 1.0;
			case TypeCode.Double:
				return 0.9;
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
				return 0.8;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.String:
			switch (toDataType.TypeCode)
			{
			case TypeCode.String:
				return 1.0;
			}
			break;
		case TypeCode.UInt16:
			switch (toDataType.TypeCode)
			{
			case TypeCode.UInt16:
				return 1.0;
			case TypeCode.Byte:
			case TypeCode.UInt32:
			case TypeCode.UInt64:
				return 0.9;
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.UInt32:
			switch (toDataType.TypeCode)
			{
			case TypeCode.UInt32:
				return 1.0;
			case TypeCode.Byte:
			case TypeCode.UInt16:
			case TypeCode.UInt64:
				return 0.9;
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		case TypeCode.UInt64:
			switch (toDataType.TypeCode)
			{
			case TypeCode.UInt64:
				return 1.0;
			case TypeCode.Byte:
			case TypeCode.UInt16:
			case TypeCode.UInt32:
				return 0.9;
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
				return 0.8;
			case TypeCode.Single:
			case TypeCode.Double:
				return 0.7;
			case TypeCode.Object:
				return 0.5;
			}
			break;
		}
		return 0.0;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double RankDirection(Direction fromDirection, Direction toDirection)
	{
		return (fromDirection == toDirection) ? 1 : 0;
	}

	private double RankIdentifiers(string fromIdentifier, string toIdentifier)
	{
		if (fromIdentifier.Equals(toIdentifier, StringComparison.Ordinal))
		{
			return 1.0;
		}
		int num = CalculateLevenshteinDistance(fromIdentifier, toIdentifier);
		return (double)(Math.Max(fromIdentifier.Length, toIdentifier.Length) - num) / (double)Math.Max(fromIdentifier.Length, toIdentifier.Length);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double RankIndex(int fromIndex, int toIndex)
	{
		return (fromIndex == toIndex) ? 1 : 0;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "fromDataType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "toDataType", Justification = "TODO")]
	private double RankObjectDataTypes(IDataType fromDataType, IDataType toDataType)
	{
		return 1.0;
	}

	[SuppressMessage("Microsoft.Performance", "CA1814:PreferJaggedArraysOverMultidimensional", MessageId = "Body", Justification = "Algorithm")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private int CalculateLevenshteinDistance(string a, string b)
	{
		if (string.IsNullOrEmpty(a))
		{
			if (!string.IsNullOrEmpty(b))
			{
				return b.Length;
			}
			return 0;
		}
		if (string.IsNullOrEmpty(b))
		{
			if (!string.IsNullOrEmpty(a))
			{
				return a.Length;
			}
			return 0;
		}
		int[,] array = new int[a.Length + 1, b.Length + 1];
		for (int i = 0; i <= a.Length; i++)
		{
			array[i, 0] = i;
		}
		for (int j = 0; j <= b.Length; j++)
		{
			array[0, j] = j;
		}
		for (int k = 1; k <= a.Length; k++)
		{
			for (int l = 1; l <= b.Length; l++)
			{
				int num = Convert.ToInt32(a[k - 1] != b[l - 1]);
				int val = array[k - 1, l] + 1;
				int val2 = array[k, l - 1] + 1;
				int val3 = array[k - 1, l - 1] + num;
				array[k, l] = Math.Min(Math.Min(val, val2), val3);
			}
		}
		return array[a.Length, b.Length];
	}
}
