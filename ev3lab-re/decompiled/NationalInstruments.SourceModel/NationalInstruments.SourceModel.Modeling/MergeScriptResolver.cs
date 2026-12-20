using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeScriptResolver
{
	private Dictionary<IQualifiedScope, QualifiedNameCache> _uniqueNames = new Dictionary<IQualifiedScope, QualifiedNameCache>();

	private List<ParsedMergeItem> _parsedElements = new List<ParsedMergeItem>();

	public MergeScript Script { get; private set; }

	public ICompositionHost Host { get; private set; }

	public IEnumerable<ParsedMergeItem> ParsedElements => _parsedElements;

	public MergeScriptResolver(MergeScript script, ICompositionHost host)
	{
		Script = script;
		Host = host;
	}

	public string GetUniqueName(string baseName, IEnumerable<IQualifiedScope> scopes)
	{
		foreach (IQualifiedScope scope in scopes)
		{
			if (!_uniqueNames.ContainsKey(scope))
			{
				_uniqueNames.Add(scope, new QualifiedNameCache(scope));
			}
		}
		string name = baseName;
		int num = 2;
		baseName = baseName.TrimEnd(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' });
		while (!scopes.All((IQualifiedScope scope) => !_uniqueNames[scope].Names.Contains(name)))
		{
			name = baseName + num.ToString(new NumberFormatInfo());
			num++;
		}
		scopes.ForEach((IQualifiedScope scope) =>
		{
			_uniqueNames[scope].Names.Add(name);
		});
		return name;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	public MergeResult Merge(Element startingMergeLocation)
	{
		List<Element> list = new List<Element>();
		MergeGroup mergeGroup = Script.MatchingMergeGroup(startingMergeLocation);
		if (mergeGroup != null)
		{
			Dictionary<string, string> parameterReplacements = DetermineParameterReplacements(mergeGroup, startingMergeLocation);
			List<KeyValuePair<ModelParserResult, Element>> list2 = new List<KeyValuePair<ModelParserResult, Element>>();
			foreach (MergeItem item in mergeGroup.ItemsToAdd)
			{
				List<string> replacements = item.ParameterReplacements.Select((string s) => parameterReplacements[s.UnescapeXmlChars()].EscapeXmlChars()).ToList();
				string mocCode = item.ReplaceTagsInMOCCode(replacements);
				ModelParserResult modelParserResult = item.ParseMOCCode(mocCode, Host);
				_parsedElements.Add(new ParsedMergeItem
				{
					Element = modelParserResult.RootElement,
					Item = item
				});
				Element value = item.InsertPath.Matches(startingMergeLocation).FirstOrDefault();
				list2.Add(new KeyValuePair<ModelParserResult, Element>(modelParserResult, value));
			}
			IEnumerable<IGrouping<Element, KeyValuePair<ModelParserResult, Element>>> enumerable = from kvp in list2
				group kvp by kvp.Value;
			foreach (IGrouping<Element, KeyValuePair<ModelParserResult, Element>> item2 in enumerable)
			{
				IEnumerable<ModelParserResult> source = item2.Select((KeyValuePair<ModelParserResult, Element> kvp) => kvp.Key);
				List<Element> source2 = source.Select((ModelParserResult result) => result.RootElement).ToList();
				Element key = item2.Key;
				IMergeTarget mergeTarget = key.FindMergeTarget();
				IEnumerable<IMergeSource> items = source2.SelectMany((Element element) => element.GetSelfAndDescendantsBreadthFirst(null)).OfType<IMergeSource>();
				items.ForEach((IMergeSource mergeSource) =>
				{
					mergeSource.ProcessItem(this, mergeTarget);
				});
			}
			foreach (IGrouping<Element, KeyValuePair<ModelParserResult, Element>> item3 in enumerable)
			{
				IEnumerable<ModelParserResult> enumerable2 = item3.Select((KeyValuePair<ModelParserResult, Element> kvp) => kvp.Key);
				IEnumerable<Element> source3 = enumerable2.Select((ModelParserResult result) => result.RootElement);
				source3 = source3.Where((Element item) => ParsedElements.FirstOrDefault((ParsedMergeItem parsed) => parsed.Element == item) != null);
				Element key2 = item3.Key;
				ModelParserResult modelParserResult2 = enumerable2.Inject(new ModelParserResult(), (ModelParserResult accum, ModelParserResult r) =>
				{
					accum.Merge(r);
					return accum;
				});
				List<WireDescription> list3 = new List<WireDescription>();
				IEnumerable<Wireable> wireables = source3.OfType<Wireable>();
				ConnectablesWireDescriptionContext context = new ConnectablesWireDescriptionContext(wireables);
				foreach (WireDescription wireDescription in modelParserResult2.WireDescriptions)
				{
					if (!wireDescription.TryConnectAndLayoutWire(context))
					{
						list3.Add(wireDescription);
					}
				}
				IMergeTarget mergeTarget2 = key2.FindMergeTarget();
				if (mergeTarget2 != null)
				{
					MergeResult mergeResult = mergeTarget2.Merge(this, source3);
					if (mergeResult != null && mergeResult.ElementsAdded != null)
					{
						list.AddRange(mergeResult.ElementsAdded);
					}
				}
				else
				{
					key2.Children.AddRange(source3);
					list.AddRange(source3);
				}
			}
		}
		MergeResult mergeResult2 = new MergeResult();
		mergeResult2.ElementsAdded = list;
		return mergeResult2;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private Dictionary<string, string> DetermineParameterReplacements(MergeGroup matchingGroup, Element startingMergeLocation)
	{
		foreach (MergeItem item2 in matchingGroup.ItemsToAdd)
		{
			item2.DetermineParameterUsages();
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, BaseNameParameterInfo> dictionary2 = new Dictionary<string, BaseNameParameterInfo>();
		Dictionary<string, BaseXNameParameterInfo> dictionary3 = new Dictionary<string, BaseXNameParameterInfo>();
		foreach (MergeParameter param in matchingGroup.Parameters)
		{
			string text = param.DataPairs["Type"];
			string value;
			if (text == "Name")
			{
				if (!param.DataPairs.TryGetValue("BaseName", out value))
				{
					value = "n";
				}
				BaseNameParameterInfo value2 = null;
				if (!dictionary2.TryGetValue(value, out value2))
				{
					BaseNameParameterInfo baseNameParameterInfo = new BaseNameParameterInfo();
					baseNameParameterInfo.Parameters = new List<MergeParameter>();
					baseNameParameterInfo.Scopes = new List<IQualifiedScope>();
					value2 = baseNameParameterInfo;
					dictionary2.Add(value, value2);
				}
				value2.Parameters.Add(param);
				IEnumerable<MergeItem> enumerable = matchingGroup.ItemsToAdd.Where((MergeItem mergeItem) => mergeItem.ParameterReplacements.Contains(param.ReplaceToken.EscapeXmlChars()));
				foreach (MergeItem item3 in enumerable)
				{
					IQualifiedScope item = item3.InsertPath.Matches(startingMergeLocation).FirstOrDefault().GetSelfAndAncestors()
						.OfType<IQualifiedScope>()
						.FirstOrDefault();
					if (!value2.Scopes.Contains(item))
					{
						value2.Scopes.Add(item);
					}
				}
			}
			else
			{
				if (!(text == "xName"))
				{
					continue;
				}
				IEnumerable<MergeItem> enumerable = matchingGroup.ItemsToAdd.Where((MergeItem mergeItem) => mergeItem.ParameterReplacements.Contains(param.ReplaceToken));
				if (!param.DataPairs.TryGetValue("BaseName", out value))
				{
					value = "_";
				}
				BaseXNameParameterInfo value3 = null;
				if (!dictionary3.TryGetValue(value, out value3))
				{
					BaseXNameParameterInfo baseXNameParameterInfo = new BaseXNameParameterInfo();
					baseXNameParameterInfo.Parameters = new List<MergeParameter>();
					baseXNameParameterInfo.Scopes = new List<IXamlScope>();
					value3 = baseXNameParameterInfo;
					dictionary3.Add(value, value3);
				}
				value3.Parameters.Add(param);
				foreach (MergeItem item4 in enumerable)
				{
					IXamlScope xamlScope = item4.InsertPath.Matches(startingMergeLocation).FirstOrDefault().GetSelfAndAncestors()
						.OfType<IXamlScope>()
						.FirstOrDefault();
					if (xamlScope != null && !value3.Scopes.Contains(xamlScope))
					{
						value3.Scopes.Add(xamlScope);
					}
				}
			}
		}
		foreach (KeyValuePair<string, BaseNameParameterInfo> baseNameEntry in dictionary2)
		{
			KeyValuePair<string, BaseNameParameterInfo> keyValuePair = baseNameEntry;
			List<IQualifiedScope> scopes = keyValuePair.Value.Scopes;
			Func<IQualifiedScope, int> selector = (IQualifiedScope scope) =>
			{
				KeyValuePair<string, BaseNameParameterInfo> keyValuePair9 = baseNameEntry;
				return scope.GetNextUniqueValue(keyValuePair9.Key);
			};
			int startSuffix = scopes.Select(selector).Max();
			KeyValuePair<string, BaseNameParameterInfo> keyValuePair2 = baseNameEntry;
			string key = keyValuePair2.Key;
			KeyValuePair<string, BaseNameParameterInfo> keyValuePair3 = baseNameEntry;
			List<string> uniqueNamesFromNumber = GetUniqueNamesFromNumber(key, startSuffix, keyValuePair3.Value.Parameters.Count);
			KeyValuePair<string, BaseNameParameterInfo> keyValuePair4 = baseNameEntry;
			foreach (KeyValuePair<MergeParameter, string> item5 in keyValuePair4.Value.Parameters.Zip(uniqueNamesFromNumber))
			{
				dictionary.Add(item5.Key.ReplaceToken, QualifiedName.EncodeIdentifier(item5.Value));
			}
		}
		foreach (KeyValuePair<string, BaseXNameParameterInfo> baseXNameEntry in dictionary3)
		{
			KeyValuePair<string, BaseXNameParameterInfo> keyValuePair5 = baseXNameEntry;
			List<IXamlScope> scopes2 = keyValuePair5.Value.Scopes;
			Func<IXamlScope, int> selector2 = (IXamlScope scope) =>
			{
				KeyValuePair<string, BaseXNameParameterInfo> keyValuePair9 = baseXNameEntry;
				return scope.GetNextUniqueValue(keyValuePair9.Key);
			};
			int startSuffix2 = scopes2.Select(selector2).Max();
			KeyValuePair<string, BaseXNameParameterInfo> keyValuePair6 = baseXNameEntry;
			string key2 = keyValuePair6.Key;
			KeyValuePair<string, BaseXNameParameterInfo> keyValuePair7 = baseXNameEntry;
			List<string> uniqueNamesFromNumber2 = GetUniqueNamesFromNumber(key2, startSuffix2, keyValuePair7.Value.Parameters.Count);
			KeyValuePair<string, BaseXNameParameterInfo> keyValuePair8 = baseXNameEntry;
			foreach (KeyValuePair<MergeParameter, string> item6 in keyValuePair8.Value.Parameters.Zip(uniqueNamesFromNumber2))
			{
				dictionary.Add(item6.Key.ReplaceToken, item6.Value);
			}
		}
		return dictionary;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<string> GetUniqueNamesFromNumber(string baseName, int startSuffix, int nameCount)
	{
		List<string> list = new List<string>();
		NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
		int num = startSuffix;
		list.Add((num == 1) ? baseName : (baseName + num.ToString(numberFormatInfo)));
		for (int i = 0; i < nameCount - 1; i++)
		{
			num++;
			list.Add(baseName + num.ToString(numberFormatInfo));
		}
		return list;
	}
}
