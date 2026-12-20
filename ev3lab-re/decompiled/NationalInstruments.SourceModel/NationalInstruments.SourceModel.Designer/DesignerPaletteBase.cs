using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(DesignerPaletteBase))]
public class DesignerPaletteBase
{
	private const string CurrentContextString = "Silverlight";

	private const string ContextString = "CurrentContext";

	private bool _loaded;

	private string _paletteBaseName;

	private Dictionary<string, PaletteElement> _uniqueIDMap;

	[Import]
	public ICompositionHost Host { get; set; }

	public string PaletteBaseName
	{
		get
		{
			return _paletteBaseName;
		}
		set
		{
			if (value != _paletteBaseName)
			{
				Host.CompositionContainer.GetExportedValue<DesignerPaletteController>().ChangePaletteBaseName(_paletteBaseName, value);
				if (string.IsNullOrEmpty(PaletteBaseName))
				{
					_paletteBaseName = value;
					LoadPaletteInfo();
				}
			}
		}
	}

	internal PaletteElementsCollection Elements => TopElement.Elements;

	internal PaletteElementRoot TopElement { get; private set; }

	internal Dictionary<string, PaletteElement> UniqueIDMap
	{
		get
		{
			return _uniqueIDMap;
		}
		private set
		{
			_uniqueIDMap = value;
		}
	}

	public IEnumerable<PaletteElement> PaletteElements => _uniqueIDMap.Values;

	internal event EventHandler<EventArgs> PaletteBaseLoaded;

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IDesignerPaletteLoader", Justification = "TODO")]
	private void LoadPaletteInfo()
	{
		if (_loaded || string.IsNullOrEmpty(PaletteBaseName))
		{
			return;
		}
		IEnumerable<IDesignerPaletteLoader> paletteLoader = Host.CompositionContainer.GetExportedValue<DesignerPaletteController>().GetPaletteLoader(PaletteBaseName);
		if (!paletteLoader.Any())
		{
			throw new InvalidOperationException("Palette base name does not have an appropriate IDesignerPaletteLoader: " + PaletteBaseName);
		}
		SetupTopElement();
		foreach (IDesignerPaletteLoader item in paletteLoader)
		{
			using Stream stream = item.GetPaletteXMLStream();
			_loaded |= LoadXML(stream, dynamicElements: false);
		}
		if (_loaded)
		{
			if (PaletteBaseLoaded != null)
			{
				PaletteBaseLoaded(this, EventArgs.Empty);
			}
			LoadFromIsolatedStorage();
		}
	}

	private bool LoadXML(Stream stream, bool dynamicElements)
	{
		Queue<SeekInfo> queue = new Queue<SeekInfo>();
		Queue<LinkInfo> queue2 = new Queue<LinkInfo>();
		PaletteElementsCollection paletteElementsCollection = ReadPaletteControls(stream, queue, queue2, dynamicElements);
		if ((paletteElementsCollection == null || paletteElementsCollection.Count == 0) && queue.Count == 0 && queue2.Count == 0)
		{
			return false;
		}
		lock (this)
		{
			AddToPaletteCategory(TopElement, paletteElementsCollection, UniqueIDMap, immediateDisplay: true);
			ResolveSeekStatements(queue, queue2, dynamicElements);
			ResolveSoftLinks(queue2);
		}
		return true;
	}

	private void SetupTopElement()
	{
		if (TopElement == null)
		{
			TopElement = new PaletteElementRoot();
			TopElement.UniqueId = "root";
			TopElement.Weight = -1.0;
			TopElement.Elements.Clear();
			TopElement.Display = "Root";
			TopElement.ImagePath = "Resources/Slice1.png";
			TopElement.Palette = this;
			if (_uniqueIDMap == null)
			{
				_uniqueIDMap = new Dictionary<string, PaletteElement>();
			}
			AddToMap(TopElement, _uniqueIDMap, recursiveAdd: true);
		}
	}

	public PaletteElement GetPaletteElement(string uniqueId)
	{
		UniqueIDMap.TryGetValue(uniqueId, out var value);
		return value;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public string GetPaletteElementString(string uniqueID)
	{
		if (GetPaletteElement(uniqueID) is PaletteElementLeaf paletteElementLeaf)
		{
			return paletteElementLeaf.Target;
		}
		return string.Empty;
	}

	public bool AddPaletteElement(string uniqueIdOfParent, PaletteElement element, bool saveChange, bool immediateDisplay)
	{
		if (UniqueIDMap.ContainsKey(uniqueIdOfParent) && !UniqueIDMap.ContainsKey(element.UniqueId))
		{
			if (!ElementsAreUnique(element))
			{
				return false;
			}
			if (UniqueIDMap[uniqueIdOfParent] is PaletteElementCategory category)
			{
				lock (this)
				{
					AddToPaletteCategory(category, element, UniqueIDMap, immediateDisplay);
					EnsurePaletteElementsHaveActivationEventsAndAreDynamic(element, saveChange);
				}
				return true;
			}
		}
		return false;
	}

	public void RemovePaletteElement(string uniqueId)
	{
		if (string.IsNullOrEmpty(uniqueId))
		{
			return;
		}
		UniqueIDMap.TryGetValue(uniqueId, out var value);
		if (value == null)
		{
			return;
		}
		if (value is PaletteElementCategory paletteElementCategory)
		{
			int count = paletteElementCategory.Elements.Count;
			for (int i = 0; i < count; i++)
			{
				RemovePaletteElement(paletteElementCategory.Elements[0].UniqueId);
			}
		}
		PaletteElementCategory parent = value.Parent;
		parent.Elements.Remove(value);
		parent.DisplayElements.Remove(value);
		UniqueIDMap.Remove(value.UniqueId);
		value.Parent = null;
	}

	public bool AddPaletteXml(Stream xmlStream)
	{
		bool dynamicElements = false;
		if (UniqueIDMap == null || UniqueIDMap.Count == 0)
		{
			SetupTopElement();
			dynamicElements = false;
		}
		return LoadXML(xmlStream, dynamicElements);
	}

	private bool ElementsAreUnique(PaletteElement element)
	{
		return ElementsAreUnique(element, new List<string>());
	}

	private bool ElementsAreUnique(PaletteElement element, List<string> newIDs)
	{
		if (newIDs.Contains(element.UniqueId))
		{
			return false;
		}
		newIDs.Add(element.UniqueId);
		if (element is PaletteElementCategory paletteElementCategory)
		{
			foreach (PaletteElement element2 in paletteElementCategory.Elements)
			{
				if (!ElementsAreUnique(element2, newIDs))
				{
					return false;
				}
			}
		}
		return !UniqueIDMap.ContainsKey(element.UniqueId);
	}

	internal void ProcessReadPaletteControls(Stream stream, bool dynamicElements, Queue<SeekInfo> seekInserts, Queue<LinkInfo> softLinks)
	{
		ReadPaletteControls(stream, seekInserts, softLinks, dynamicElements);
	}

	private PaletteElementsCollection ReadPaletteControls(Stream s, Queue<SeekInfo> seekInserts, Queue<LinkInfo> softLinks, bool dynamicElements)
	{
		if (s == null)
		{
			throw new ArgumentNullException("s");
		}
		PaletteElementCategory paletteElementCategory = new PaletteElementCategory();
		XmlReaderSettings settings = new XmlReaderSettings();
		XmlReader xmlReader = XmlReader.Create(s, settings);
		if (xmlReader.ReadToFollowing("PaletteControls"))
		{
			RecursiveReadPaletteControls(paletteElementCategory, xmlReader, "PaletteControls", seekInserts, softLinks, dynamicElements);
		}
		return paletteElementCategory.Elements;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private PaletteElementsCollection RecursiveReadPaletteControls(PaletteElementCategory myCategory, XmlReader reader, string type, Queue<SeekInfo> seekInserts, Queue<LinkInfo> softLinks, bool dynamicElements)
	{
		while (reader.Read() && (!(reader.Name == type) || reader.NodeType != XmlNodeType.EndElement))
		{
			if (reader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			string name = reader.Name;
			switch (name)
			{
			case "Seek":
			{
				if (seekInserts == null)
				{
					reader.Close();
					throw new ArgumentException("Cannot insert Seek inside a Seek");
				}
				SeekInfo item2 = ParseSeek(reader, softLinks, dynamicElements);
				seekInserts.Enqueue(item2);
				continue;
			}
			case "Link":
			{
				if (softLinks == null)
				{
					reader.Close();
					throw new ArgumentException("Cannot insert Link inside a Link");
				}
				LinkInfo item = ParseLink(reader, dynamicElements, myCategory);
				softLinks.Enqueue(item);
				continue;
			}
			}
			PaletteElement paletteElement;
			if (name.Equals("Leaf"))
			{
				paletteElement = new PaletteElementLeaf();
			}
			else
			{
				if (!name.Equals("Category"))
				{
					reader.Close();
					throw new ArgumentException("Unrecognizable type: " + name + " found in palette XML");
				}
				paletteElement = new PaletteElementCategory();
			}
			Type type2 = paletteElement.GetType();
			bool flag = true;
			while (reader.MoveToNextAttribute())
			{
				string name2 = reader.Name;
				if (reader.Name == "CurrentContext" && reader.Value != "Silverlight")
				{
					flag = false;
					break;
				}
				if (string.IsNullOrEmpty(name2))
				{
					continue;
				}
				PropertyInfo property = type2.GetProperty(name2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if ((object)property != null && !string.IsNullOrEmpty(reader.Value))
				{
					object obj = null;
					try
					{
						obj = Convert.ChangeType(reader.Value, property.PropertyType, CultureInfo.InvariantCulture);
					}
					catch (InvalidCastException)
					{
						reader.Close();
						throw;
					}
					property.SetValue(paletteElement, obj, null);
				}
			}
			if (!flag)
			{
				reader.MoveToElement();
				reader.ReadInnerXml();
				continue;
			}
			paletteElement.Enabled = true;
			paletteElement.Dirty = dynamicElements;
			if (paletteElement is PaletteElementCategory)
			{
				RecursiveReadPaletteControls(paletteElement as PaletteElementCategory, reader, name, seekInserts, softLinks, dynamicElements);
			}
			else
			{
				reader.MoveToElement();
				PaletteElementLeaf paletteElementLeaf = paletteElement as PaletteElementLeaf;
				paletteElementLeaf.Target = reader.ReadInnerXml();
			}
			AddToPaletteCategory(myCategory, paletteElement, null, immediateDisplay: true);
		}
		return myCategory.Elements;
	}

	private SeekInfo ParseSeek(XmlReader reader, Queue<LinkInfo> softLinks, bool dynamicElements)
	{
		if (!reader.IsStartElement("Seek"))
		{
			return null;
		}
		SeekInfo seekInfo = new SeekInfo();
		seekInfo.InsertInto = reader.GetAttribute("InsertIntoElementID");
		PaletteElementCategory paletteElementCategory = new PaletteElementCategory();
		paletteElementCategory.UniqueId = seekInfo.InsertInto;
		using StringReader input = new StringReader(reader.ReadInnerXml());
		seekInfo.Elements = RecursiveReadPaletteControls(paletteElementCategory, XmlReader.Create(input), "Seek", null, softLinks, dynamicElements);
		return seekInfo;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dynamicElements", Justification = "TODO")]
	private LinkInfo ParseLink(XmlReader reader, bool dynamicElements, PaletteElementCategory parent)
	{
		if (!reader.IsStartElement("Link"))
		{
			return null;
		}
		LinkInfo linkInfo = new LinkInfo();
		linkInfo.LinkId = reader.GetAttribute("LinkToElementID");
		linkInfo.ParentUniqueId = parent.UniqueId;
		return linkInfo;
	}

	private void ResolveSeekStatements(Queue<SeekInfo> seekInserts, Queue<LinkInfo> softLinks, bool dynamicElements)
	{
		int num = 0;
		while (seekInserts.Count > 0)
		{
			SeekInfo seekInfo = seekInserts.Dequeue();
			if (!ResolveSeek(seekInfo, softLinks, dynamicElements))
			{
				seekInserts.Enqueue(seekInfo);
				num++;
			}
			else
			{
				num = 0;
			}
			if (num > seekInserts.Count)
			{
				break;
			}
		}
	}

	private void ResolveSoftLinks(Queue<LinkInfo> softLinks)
	{
		int num = 0;
		while (softLinks.Count > 0)
		{
			LinkInfo linkInfo = softLinks.Dequeue();
			if (!ResolveLink(linkInfo))
			{
				softLinks.Enqueue(linkInfo);
				num++;
			}
			else
			{
				num = 0;
			}
			if (num > softLinks.Count)
			{
				break;
			}
		}
	}

	internal bool ResolveLink(LinkInfo linkStatement)
	{
		if (string.IsNullOrEmpty(linkStatement.LinkId) || !UniqueIDMap.ContainsKey(linkStatement.LinkId))
		{
			return false;
		}
		PaletteElement value = null;
		UniqueIDMap.TryGetValue(linkStatement.LinkId, out value);
		if (value == null)
		{
			return false;
		}
		if (!(value is PaletteElementLeaf link))
		{
			return false;
		}
		PaletteElement value2 = null;
		UniqueIDMap.TryGetValue(linkStatement.ParentUniqueId, out value2);
		if (!(value2 is PaletteElementCategory category))
		{
			return false;
		}
		PaletteElementLeafLink myElement = new PaletteElementLeafLink(link);
		AddToPaletteCategory(category, myElement, null, immediateDisplay: true);
		return true;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dynamicElements", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "softLinks", Justification = "TODO")]
	internal bool ResolveSeek(SeekInfo seekStatement, Queue<LinkInfo> softLinks, bool dynamicElements)
	{
		if (string.IsNullOrEmpty(seekStatement.InsertInto))
		{
			return false;
		}
		PaletteElement value = null;
		UniqueIDMap.TryGetValue(seekStatement.InsertInto, out value);
		if (value == null)
		{
			return false;
		}
		if (!(value is PaletteElementCategory category))
		{
			return false;
		}
		AddToPaletteCategory(category, seekStatement.Elements, UniqueIDMap, immediateDisplay: true);
		return true;
	}

	private static void AddToPaletteCategory(PaletteElementCategory category, PaletteElement myElement, Dictionary<string, PaletteElement> idMap, bool immediateDisplay)
	{
		PaletteElementsCollection paletteElementsCollection = new PaletteElementsCollection();
		paletteElementsCollection.Add(myElement);
		AddToPaletteCategory(category, paletteElementsCollection, idMap, immediateDisplay);
	}

	private static void AddToPaletteCategory(PaletteElementCategory category, PaletteElementsCollection myElements, Dictionary<string, PaletteElement> idMap, bool immediateDisplay)
	{
		if (idMap != null)
		{
			foreach (PaletteElement myElement in myElements)
			{
				RemoveUniqueElementCollisions(myElement, idMap);
			}
		}
		if (myElements.Count > 1)
		{
			myElements.SortByWeightAscending();
		}
		if (idMap != null)
		{
			foreach (PaletteElement myElement2 in myElements)
			{
				AddToMap(myElement2, idMap, recursiveAdd: true);
			}
		}
		category.AddElements(myElements, immediateDisplay);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static void RemoveUniqueElementCollisions(PaletteElement newPaletteElement, Dictionary<string, PaletteElement> idMap)
	{
		if (newPaletteElement == null || newPaletteElement is PaletteElementLeafLink)
		{
			return;
		}
		PaletteElement value = null;
		idMap.TryGetValue(newPaletteElement.UniqueId, out value);
		if (value != null && (!(newPaletteElement is PaletteElementCategory) || !(value is PaletteElementCategory)))
		{
			value.Parent?.Elements.Remove(value);
			RemoveFromMap(value, idMap);
		}
		else
		{
			if (!(newPaletteElement is PaletteElementCategory paletteElementCategory))
			{
				return;
			}
			foreach (PaletteElement element in paletteElementCategory.Elements)
			{
				RemoveUniqueElementCollisions(element, idMap);
			}
		}
	}

	private static void RemoveFromMap(PaletteElement oldElement, Dictionary<string, PaletteElement> idMap)
	{
		if (oldElement is PaletteElementCategory paletteElementCategory)
		{
			foreach (PaletteElement element in paletteElementCategory.Elements)
			{
				RemoveFromMap(element, idMap);
			}
		}
		idMap.Remove(oldElement.UniqueId);
	}

	private void EnsurePaletteElementsHaveActivationEventsAndAreDynamic(PaletteElement element, bool userCreated)
	{
		if (element is PaletteElementLeaf paletteElementLeaf)
		{
			paletteElementLeaf.Dirty = userCreated;
		}
		else
		{
			if (!(element is PaletteElementCategory paletteElementCategory))
			{
				return;
			}
			paletteElementCategory.Dirty = userCreated;
			foreach (PaletteElement element2 in paletteElementCategory.Elements)
			{
				EnsurePaletteElementsHaveActivationEventsAndAreDynamic(element2, userCreated);
			}
		}
	}

	internal void SaveEntirePaletteToXmlStream(Stream stream)
	{
		if (stream == null || !stream.CanWrite)
		{
			return;
		}
		XmlWriter xmlWriter = XmlWriter.Create(stream);
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("PaletteControls");
		foreach (PaletteElement element in Elements)
		{
			RecursiveSave(xmlWriter, element);
		}
		xmlWriter.WriteEndDocument();
		xmlWriter.Flush();
		xmlWriter.Close();
	}

	internal void SaveUserPaletteToXmlStream(Stream stream)
	{
		if (stream != null && stream.CanWrite)
		{
			XmlWriter xmlWriter = XmlWriter.Create(stream);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("PaletteControls");
			xmlWriter.WriteAttributeString("PaletteBaseName", PaletteBaseName);
			SaveUserCreatedElements(xmlWriter, TopElement);
			xmlWriter.WriteEndDocument();
			xmlWriter.Flush();
			xmlWriter.Close();
		}
	}

	internal void SaveUserCreatedElements(XmlWriter writer, PaletteElementCategory parent)
	{
		foreach (PaletteElement element in parent.Elements)
		{
			if (element.Dirty)
			{
				WrapElementInSeek(writer, element, parent);
			}
			else if (element is PaletteElementCategory parent2)
			{
				SaveUserCreatedElements(writer, parent2);
			}
		}
	}

	private void WrapElementInSeek(XmlWriter writer, PaletteElement elem, PaletteElementCategory parent)
	{
		writer.WriteStartElement("Seek");
		writer.WriteAttributeString("InsertIntoElementID", parent.UniqueId);
		RecursiveSave(writer, elem);
		writer.WriteEndElement();
	}

	private void RecursiveSave(XmlWriter xw, PaletteElement pe)
	{
		PaletteElementCategory paletteElementCategory = pe as PaletteElementCategory;
		if (paletteElementCategory == null)
		{
			xw.WriteStartElement("Leaf");
		}
		else
		{
			xw.WriteStartElement("Category");
		}
		xw.WriteAttributeString("Display", pe.Display);
		xw.WriteAttributeString("ImagePath", pe.ImagePath);
		xw.WriteAttributeString("ToolTip", pe.ToolTip);
		xw.WriteAttributeString("Weight", Convert.ToString(pe.Weight, CultureInfo.CurrentCulture));
		xw.WriteAttributeString("UniqueId", pe.UniqueId);
		if (paletteElementCategory == null)
		{
			xw.WriteRaw((pe as PaletteElementLeaf).Target);
		}
		else
		{
			foreach (PaletteElement element in paletteElementCategory.Elements)
			{
				RecursiveSave(xw, element);
			}
		}
		xw.WriteEndElement();
	}

	internal void SaveToIsolatedStorage()
	{
		if (PreferencesHelper.InMemoryOnly)
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriter.Create(memoryStream);
		SaveUserPaletteToXmlStream(memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[memoryStream.Length];
		memoryStream.Read(array, 0, (int)memoryStream.Length);
		string serializableParameter = Encoding.UTF8.GetString(array, 0, array.Length);
		PreferencesHelper.SetPreference(typeof(DesignerPaletteBase), "PaletteAdditions" + PaletteBaseName, serializableParameter);
	}

	internal void LoadFromIsolatedStorage()
	{
		if (PreferencesHelper.InMemoryOnly)
		{
			return;
		}
		object preference = PreferencesHelper.GetPreference<object>(typeof(DesignerPaletteBase), "PaletteAdditions" + PaletteBaseName, null);
		if (preference == null || !(preference is string value))
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		streamWriter.Write(value);
		streamWriter.Flush();
		memoryStream.Seek(0L, SeekOrigin.Begin);
		LoadXML(memoryStream, dynamicElements: true);
	}

	internal void AddToMap(PaletteElement element, bool recursiveAdd)
	{
		AddToMap(element, UniqueIDMap, recursiveAdd);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal static void AddToMap(PaletteElement element, Dictionary<string, PaletteElement> uniqueIdMap, bool recursiveAdd)
	{
		if (element == null || uniqueIdMap == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(element.UniqueId))
		{
			element.UniqueId = "DynamicID" + element.GetHashCode().ToString(CultureInfo.InvariantCulture);
		}
		PaletteElement value = null;
		if (uniqueIdMap.TryGetValue(element.UniqueId, out value))
		{
			if (!(value is PaletteElementCategory) || !(element is PaletteElementCategory))
			{
				throw new NonUniqueIdOnPaletteException(element.UniqueId);
			}
		}
		else
		{
			uniqueIdMap.Add(element.UniqueId, element);
		}
		if (!recursiveAdd || !(element is PaletteElementCategory paletteElementCategory))
		{
			return;
		}
		foreach (PaletteElement element2 in paletteElementCategory.Elements)
		{
			AddToMap(element2, uniqueIdMap, recursiveAdd);
		}
	}
}
