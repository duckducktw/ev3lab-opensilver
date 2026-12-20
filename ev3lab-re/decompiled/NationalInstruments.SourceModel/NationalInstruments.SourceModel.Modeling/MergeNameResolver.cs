using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeNameResolver
{
	private Dictionary<string, string> _lookupTable;

	public Collection<PropertyResolveInfo> UnresolvedProperties { get; private set; }

	public MergeNameResolver()
	{
		_lookupTable = new Dictionary<string, string>();
		UnresolvedProperties = new Collection<PropertyResolveInfo>();
	}

	public string ResolveName(string name, string baseValue, IQualifiedScope scope, Func<string, string> transform)
	{
		if (!_lookupTable.TryGetValue(name, out var value) || value == null)
		{
			value = scope.GetUniqueName(baseValue, transform, StringComparison.Ordinal);
			_lookupTable[name] = value;
		}
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static string GetMultiScopeUniqueName(string baseName, IEnumerable<KeyValuePair<IQualifiedScope, Func<string, string>>> scopes)
	{
		return scopes.Inject(baseName, (string accum, KeyValuePair<IQualifiedScope, Func<string, string>> pair) => pair.Key.GetUniqueName(accum, pair.Value, StringComparison.Ordinal));
	}

	public static string ExtractPlaceholder(string name)
	{
		Regex regex = new Regex("\\$\\w+");
		Match match = regex.Match(name);
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[0].Captures[0].Value;
	}

	public void Merge(MergeNameResolver otherResolver)
	{
		foreach (KeyValuePair<string, string> item in otherResolver._lookupTable)
		{
			_lookupTable.Add(item.Key, item.Value);
		}
		foreach (PropertyResolveInfo unresolvedProperty in otherResolver.UnresolvedProperties)
		{
			UnresolvedProperties.Add(unresolvedProperty);
		}
	}
}
