using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayStringHelper
{
	private string _pathToOriginalXml;

	private Dictionary<string, string> _lazyDictionary;

	public IClient Client { get; private set; }

	public IX3Editor X3Editor { get; private set; }

	public ValueDisplayStringHelper(string pathToOriginalXml, IClient client, IX3Editor x3Editor)
	{
		Client = client;
		X3Editor = x3Editor;
		_pathToOriginalXml = pathToOriginalXml;
	}

	public string GetString(string name)
	{
		if (_lazyDictionary == null)
		{
			string fileName = Path.GetFileName(_pathToOriginalXml);
			string directoryName = Path.GetDirectoryName(_pathToOriginalXml);
			string fileName2 = Path.GetFileName(directoryName);
			string directoryName2 = Path.GetDirectoryName(directoryName);
			string path = Path.Combine(new string[5] { directoryName2, "strings", X3Editor.LanguageString, fileName2, fileName });
			_lazyDictionary = new Dictionary<string, string>();
			if (Client.FileExists(path))
			{
				using Stream stream = Client.OpenRead(path);
				XDocument xDocument = XDocument.Load(stream);
				IEnumerable<Tuple<string, string>> items = from t in xDocument.Element("Definition").Elements("Entry")
					select new Tuple<string, string>((string)t.Attribute("Name"), (string)t.Attribute("DisplayName"));
				items.ForEach((Tuple<string, string> t) =>
				{
					if (t.Item1 != null && t.Item2 != null && !_lazyDictionary.ContainsKey(t.Item1))
					{
						_lazyDictionary[t.Item1] = t.Item2;
					}
				});
			}
		}
		if (_lazyDictionary.ContainsKey(name))
		{
			return _lazyDictionary[name];
		}
		return "MISSING DISPLAYNAME";
	}
}
