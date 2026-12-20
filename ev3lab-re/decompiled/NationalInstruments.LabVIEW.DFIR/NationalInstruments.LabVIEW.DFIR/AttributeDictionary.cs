using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "Eventhoughclassdoesn'tderivefromDictionary, itconceptuallyactsasaDictionary")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class AttributeDictionary
{
	private int _nextToken;

	private Dictionary<string, BaseAttributeTokenCore> _namedAttributeTokens;

	internal AttributeDictionary()
	{
		_nextToken = 0;
		_namedAttributeTokens = new Dictionary<string, BaseAttributeTokenCore>();
	}

	internal int NewAttribute()
	{
		return _nextToken++;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal T GetAttribute<T>(AttributeToken<T> whichAttribute, int token, AttributeBin bin) where T : new()
	{
		AttributeListPair<T> data = whichAttribute.Data;
		return bin switch
		{
			AttributeBin.NodeBin => data.NodeBin[token], 
			AttributeBin.TerminalBin => data.TerminalBin[token], 
			AttributeBin.DataItemBin => data.DataItemBin[token], 
			_ => throw new ArgumentOutOfRangeException("bin", "Enum value out of range"), 
		};
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal T GetAttribute<T>(SparseAttributeToken<T> whichAttribute, int token, AttributeBin bin) where T : new()
	{
		AttributeMapPair<T> data = whichAttribute.Data;
		switch (bin)
		{
		case AttributeBin.NodeBin:
		{
			if (data.NodeBin.TryGetValue(token, out var value3))
			{
				return value3;
			}
			value3 = new T();
			data.NodeBin[token] = value3;
			return value3;
		}
		case AttributeBin.TerminalBin:
		{
			if (data.TerminalBin.TryGetValue(token, out var value2))
			{
				return value2;
			}
			value2 = new T();
			data.TerminalBin[token] = value2;
			return value2;
		}
		case AttributeBin.DataItemBin:
		{
			if (data.DataItemBin.TryGetValue(token, out var value))
			{
				return value;
			}
			value = new T();
			data.DataItemBin[token] = value;
			return value;
		}
		default:
			throw new ArgumentOutOfRangeException("bin", "Enum value out of range");
		}
	}

	internal AttributeToken<T> GetNamedAttributeToken<T>(string name) where T : new()
	{
		return (AttributeToken<T>)_namedAttributeTokens[name];
	}

	internal SparseAttributeToken<T> GetNamedSparseAttributeToken<T>(string name) where T : new()
	{
		return (SparseAttributeToken<T>)_namedAttributeTokens[name];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal bool HasAttribute<T>(AttributeToken<T> whichAttribute, int token, AttributeBin bin) where T : new()
	{
		AttributeListPair<T> data = whichAttribute.Data;
		return bin switch
		{
			AttributeBin.NodeBin => data.NodeBin.Count > token, 
			AttributeBin.TerminalBin => data.TerminalBin.Count > token, 
			AttributeBin.DataItemBin => data.DataItemBin.Count > token, 
			_ => throw new ArgumentOutOfRangeException("bin", "Enum value out of range"), 
		};
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal bool HasAttribute<T>(SparseAttributeToken<T> whichAttribute, int token, AttributeBin bin) where T : new()
	{
		AttributeMapPair<T> data = whichAttribute.Data;
		return bin switch
		{
			AttributeBin.NodeBin => data.NodeBin.ContainsKey(token), 
			AttributeBin.TerminalBin => data.TerminalBin.ContainsKey(token), 
			AttributeBin.DataItemBin => data.DataItemBin.ContainsKey(token), 
			_ => throw new ArgumentOutOfRangeException("bin", "Enum value out of range"), 
		};
	}

	internal bool HasNamedBaseAttributeToken(string name)
	{
		return _namedAttributeTokens.ContainsKey(name);
	}

	internal void RegisterToken(BaseAttributeTokenCore attributeToken)
	{
		if (attributeToken.Name != null)
		{
			if (_namedAttributeTokens.ContainsKey(attributeToken.Name))
			{
				throw new ArgumentException("An attribute by this name already exists");
			}
			_namedAttributeTokens.Add(attributeToken.Name, attributeToken);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal void SetAttribute<T>(AttributeToken<T> whichAttribute, int token, AttributeBin bin, T value) where T : new()
	{
		AttributeListPair<T> data = whichAttribute.Data;
		switch (bin)
		{
		case AttributeBin.NodeBin:
			data.NodeBin[token] = value;
			break;
		case AttributeBin.TerminalBin:
			data.TerminalBin[token] = value;
			break;
		case AttributeBin.DataItemBin:
			data.DataItemBin[token] = value;
			break;
		default:
			throw new ArgumentOutOfRangeException("bin", "Enum value out of range");
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	internal void SetAttribute<T>(SparseAttributeToken<T> whichAttribute, int token, AttributeBin bin, T value) where T : new()
	{
		AttributeMapPair<T> data = whichAttribute.Data;
		switch (bin)
		{
		case AttributeBin.NodeBin:
			data.NodeBin[token] = value;
			break;
		case AttributeBin.TerminalBin:
			data.TerminalBin[token] = value;
			break;
		case AttributeBin.DataItemBin:
			data.DataItemBin[token] = value;
			break;
		default:
			throw new ArgumentOutOfRangeException("bin", "Enum value out of range");
		}
	}

	internal void UnregisterToken(BaseAttributeTokenCore attributeToken)
	{
		if (attributeToken.Name != null)
		{
			_namedAttributeTokens.Remove(attributeToken.Name);
		}
	}
}
