using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class ExtendedSourceFileData
{
	private Dictionary<Element, ExtendedContentData> _unknownData;

	private Dictionary<Element, ExtendedContentData> _badData;

	public ExtendedSourceFileData()
	{
		_unknownData = new Dictionary<Element, ExtendedContentData>();
		_badData = new Dictionary<Element, ExtendedContentData>();
	}

	public void ReportUnknownName(Content content, string name, string value)
	{
		if (!_unknownData.TryGetValue(content, out var value2))
		{
			value2 = new ExtendedContentData(content);
			_unknownData.Add(content, value2);
		}
		value2.Properties.Add(name, value);
	}

	public void ReportBadValue(Content content, string name, string value)
	{
		if (!_badData.TryGetValue(content, out var value2))
		{
			value2 = new ExtendedContentData(content);
			_badData.Add(content, value2);
		}
		value2.Properties.Add(name, value);
	}

	public bool HasBadValues(Element element)
	{
		return _badData.ContainsKey(element);
	}

	public bool HasUnknownNames(Element element)
	{
		return _unknownData.ContainsKey(element);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public List<KeyValuePair<string, string>> GetBadValues(Element element)
	{
		return _badData[element].Properties.ToList();
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<KeyValuePair<string, string>> GetUnknownNames(Element element)
	{
		return _unknownData[element].Properties.ToList();
	}

	public void Merge(ExtendedSourceFileData other)
	{
		foreach (KeyValuePair<Element, ExtendedContentData> unknownDatum in other._unknownData)
		{
			_unknownData.Add(unknownDatum.Key, unknownDatum.Value);
		}
		foreach (KeyValuePair<Element, ExtendedContentData> badDatum in other._badData)
		{
			_badData.Add(badDatum.Key, badDatum.Value);
		}
	}
}
