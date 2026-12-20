using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Block;

public class PolyGroupManager
{
	private List<PolyGroup> _polyGroups = new List<PolyGroup>();

	private Dictionary<string, string> _moduleNameDirectoryDictionary = new Dictionary<string, string>();

	public ReadOnlyCollection<PolyGroup> PolyGroups { get; private set; }

	public Dictionary<string, string> GenerateModuleNameDirectoryDictionaryCopy()
	{
		return new Dictionary<string, string>(_moduleNameDirectoryDictionary);
	}

	public PolyGroupManager()
	{
		PolyGroups = new ReadOnlyCollection<PolyGroup>(_polyGroups);
	}

	internal void CreateNewModule(string moduleName, string moduleDirectory)
	{
		if (string.IsNullOrEmpty(moduleName))
		{
			throw new ArgumentException("Must provide ModuleName");
		}
		if (_moduleNameDirectoryDictionary.ContainsKey(moduleName))
		{
			throw new ArgumentException("Duplicate ModuleName");
		}
		_moduleNameDirectoryDictionary[moduleName] = moduleDirectory;
	}

	internal string GetModuleDirectory(string moduleName)
	{
		return _moduleNameDirectoryDictionary[moduleName];
	}

	internal string GetDefiningEditorDefinitionPath(string moduleName)
	{
		return Path.Combine(_moduleNameDirectoryDictionary[moduleName], "blocks.xml");
	}

	internal PolyGroup AddPolyGroup(string name, string displayName, string displaynamePrefix, BlockFamily blockFamily, string moduleName, string nonDefaultPolyGroupIconBaseName)
	{
		if (!string.IsNullOrEmpty(moduleName) && !_polyGroups.Where((PolyGroup t) => t.Name == name).Any() && !string.IsNullOrEmpty(name))
		{
			PolyGroup polyGroup = new PolyGroup(name, displayName, displaynamePrefix, blockFamily, this, moduleName, nonDefaultPolyGroupIconBaseName);
			_polyGroups.Add(polyGroup);
			return polyGroup;
		}
		return null;
	}

	internal void RemoveMyBlock(BlockDefinition definition)
	{
		if (definition.BlockFamily != BlockFamily.My)
		{
			X3Log.DebugLog.Assert(condition: false, " Can't remove block that isn't a MyBlock");
		}
		else
		{
			_polyGroups.Remove(definition.PolyGroup);
		}
	}

	public PolyGroup GetPolyGroup(string name)
	{
		return _polyGroups.Where((PolyGroup t) => t.Name == name).FirstOrDefault();
	}
}
