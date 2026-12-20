using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Xml;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeScriptBuilder
{
	private struct MergeParameterInfo
	{
		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string Replace;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string Data;
	}

	private struct MergeGroupInfo(string path)
	{
		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string Path = path;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public List<MergeItemInfo> Items = new List<MergeItemInfo>();

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public List<MergeParameterInfo> Parameters = new List<MergeParameterInfo>();
	}

	private struct MergeDataInfo
	{
		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string Key;

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
		public string Value;
	}

	private class TupleEqualityComparer : IEqualityComparer<Tuple<MergeElementInfo, Element>>
	{
		public bool Equals(Tuple<MergeElementInfo, Element> x, Tuple<MergeElementInfo, Element> y)
		{
			if (object.ReferenceEquals(x, null))
			{
				return object.ReferenceEquals(y, null);
			}
			if (x.Item2.Equals(y.Item2))
			{
				return CreatePathToElement(x.Item1, x.Item2) == CreatePathToElement(y.Item1, y.Item2);
			}
			return false;
		}

		public int GetHashCode(Tuple<MergeElementInfo, Element> obj)
		{
			if (obj != null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}
	}

	private bool _inMergeGroup;

	private List<MergeGroupInfo> _groups;

	private MergeGroupInfo _currentGroup;

	private List<MergeDataInfo> _data;

	private int _placeholderNumber;

	public PropertyContext PropertyContext { get; private set; }

	public MergeScriptBuilder()
	{
		_inMergeGroup = false;
		_groups = new List<MergeGroupInfo>();
		_data = new List<MergeDataInfo>();
		PropertyContext = new PropertyContext();
	}

	public bool ContainsIdentifier(object identifier)
	{
		return _currentGroup.Items.Any((MergeItemInfo i) => i.Identifier == identifier);
	}

	public void BeginMergeGroup(string path)
	{
		if (_inMergeGroup)
		{
			throw new InvalidOperationException("Already in a merge group; end the current one first.");
		}
		_inMergeGroup = true;
		_currentGroup = new MergeGroupInfo(path);
	}

	public void EndMergeGroup()
	{
		if (!_inMergeGroup)
		{
			throw new InvalidOperationException("No current merge group to end.");
		}
		_groups.Add(_currentGroup);
		_currentGroup = default;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetUniquePlaceholder()
	{
		string result = "n" + _placeholderNumber;
		_placeholderNumber++;
		return result;
	}

	private void ThrowIfNotInMergeGroup()
	{
		if (!_inMergeGroup)
		{
			throw new InvalidOperationException("Must be in a merge group to add this.");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "infos", Justification = "TODO")]
	public void AddElements(IEnumerable<MergeElementInfo> infos)
	{
		ThrowIfNotInMergeGroup();
		HashSet<Tuple<MergeElementInfo, Element>> hashSet = new HashSet<Tuple<MergeElementInfo, Element>>(new TupleEqualityComparer());
		foreach (MergeElementInfo info in infos)
		{
			PropertyContext = PropertyContext.Merge(info.PropertyContext);
			IEnumerable<IMergeSource> enumerable = info.Element.GetSelfAndDescendantsDepthFirst(null).OfType<IMergeSource>();
			HashSet<IMergeSource> mergeSourcesVisited = new HashSet<IMergeSource>(enumerable);
			int count;
			do
			{
				count = hashSet.Count;
				IEnumerable<Element> source = enumerable.SelectMany((IMergeSource mergeSource) => mergeSource.ItemsToAddToBuilder);
				hashSet.AddRange(source.Select((Element item) => new Tuple<MergeElementInfo, Element>(info, item)));
				enumerable = from item in source.SelectMany((Element item) => item.GetSelfAndDescendantsDepthFirst(null).OfType<IMergeSource>())
					where mergeSourcesVisited.Add(item)
					select item;
			}
			while (hashSet.Count != count);
			IModel model = info.Element.Model;
			if (model == null)
			{
				throw new ArgumentException("Element to add must be connected to an IModel.");
			}
			if (info.ParameterizeQualifiedObjects && info.Element is IQualifiedObject)
			{
				ParameterizeQualifiedObject(info.Element as IQualifiedObject);
			}
			info.MOCCode = model.GenerateElementToString(info.Element, PropertyContext, info.WiringContext);
			AddItem(info);
		}
		hashSet.Select((Tuple<MergeElementInfo, Element> tuple) => tuple.Item2).OfType<IMergeSource>().ForEach((IMergeSource mergeSource) =>
		{
			mergeSource.AddFusedParameters(this);
		});
		foreach (Tuple<MergeElementInfo, Element> item in hashSet)
		{
			string path = CreatePathToElement(item.Item1, item.Item2);
			MergeItemInfo mergeItemInfo = new MergeItemInfo(item.Item2.Model.GenerateElementToString(item.Item2, PropertyContext, null));
			mergeItemInfo.Path = path;
			mergeItemInfo.Primary = false;
			mergeItemInfo.Identifier = item;
			MergeItemInfo info2 = mergeItemInfo;
			AddItem(info2);
		}
	}

	internal static string CreatePathToElement(MergeElementInfo info, Element element)
	{
		if (!object.ReferenceEquals(info.Element.Parent, element.Parent))
		{
			return info.Path + "/" + DPath.CreatePathBetweenElements(info.Element, element.Parent).ToString();
		}
		return info.Path;
	}

	public void AddElement(MergeElementInfo info)
	{
		List<MergeElementInfo> list = new List<MergeElementInfo>();
		list.Add(info);
		AddElements(list);
	}

	public void AddItem(MergeItemInfo info)
	{
		ThrowIfNotInMergeGroup();
		_currentGroup.Items.Add(info);
	}

	public string ParameterizeQualifiedObject(IQualifiedObject qualifiedObject)
	{
		if (!(qualifiedObject is Element element))
		{
			throw new ArgumentException("qualifiedObject must also be an element.", "qualifiedObject");
		}
		string text = QualifiedName.ToStringOrDefault(qualifiedObject.Name);
		if (!string.IsNullOrEmpty(text))
		{
			string uniquePlaceholder = GetUniquePlaceholder();
			AddParameter(uniquePlaceholder, "Type=Name;BaseName=" + text);
			PropertyFusion propertyFusion = new PropertyFusion();
			propertyFusion.Element = element;
			propertyFusion.PropertyName = "Name";
			propertyFusion.PropertyValue = CreateParameterReplacementFromString(uniquePlaceholder);
			PropertyFusion item = propertyFusion;
			PropertyContext.PropertyFusions.Add(item);
			return uniquePlaceholder;
		}
		return string.Empty;
	}

	public void AddParameter(string key, string data)
	{
		ThrowIfNotInMergeGroup();
		MergeParameterInfo item = new MergeParameterInfo
		{
			Replace = key,
			Data = data
		};
		_currentGroup.Parameters.Add(item);
	}

	public static string CreateParameterReplacementFromString(string parameterName)
	{
		return "<% " + parameterName + " %>";
	}

	public static string EscapeParameterDataString(string dataToEscape)
	{
		return dataToEscape.Replace(";", "\\;").Replace("=", "\\=");
	}

	public static string CreateBoundPropertyReplacementFromString(string parameterName)
	{
		string text = CreateParameterReplacementFromString(parameterName);
		return "{wpf:Binding Path=" + text + ", Mode=TwoWay}";
	}

	public void WriteToStream(XmlWriter writer)
	{
		writer.WriteStartElement("MergeScript", "http://www.ni.com/DiagramSdk.xsd");
		foreach (MergeDataInfo datum in _data)
		{
			writer.WriteStartElement("MergeData");
			writer.WriteAttributeString("Key", datum.Key);
			writer.WriteAttributeString("Value", datum.Value);
			writer.WriteEndElement();
		}
		foreach (MergeGroupInfo group in _groups)
		{
			writer.WriteStartElement("MergeGroup");
			writer.WriteAttributeString("Path", group.Path);
			foreach (MergeParameterInfo parameter in group.Parameters)
			{
				writer.WriteStartElement("MergeParameter");
				writer.WriteAttributeString("Replace", parameter.Replace);
				writer.WriteAttributeString("Data", parameter.Data);
				writer.WriteEndElement();
			}
			foreach (MergeItemInfo item in group.Items)
			{
				writer.WriteStartElement("MergeItem");
				writer.WriteAttributeString("Path", item.Path);
				writer.WriteAttributeString("IsPrimary", item.Primary.ToString());
				if (item.CustomKeys != null)
				{
					foreach (KeyValuePair<string, string> customKey in item.CustomKeys)
					{
						writer.WriteAttributeString(customKey.Key, customKey.Value);
					}
				}
				string mOCCode = item.MOCCode;
				writer.WriteRaw(mOCCode);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		writer.Flush();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using XmlWriter writer = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			Indent = true,
			ConformanceLevel = ConformanceLevel.Fragment
		});
		WriteToStream(writer);
		return stringBuilder.ToString();
	}

	public void AddData(string key, string value)
	{
		_data.Add(new MergeDataInfo
		{
			Key = key,
			Value = value
		});
	}
}
