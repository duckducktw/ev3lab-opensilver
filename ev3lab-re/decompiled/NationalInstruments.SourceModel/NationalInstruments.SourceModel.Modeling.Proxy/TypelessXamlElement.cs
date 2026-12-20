using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
public class TypelessXamlElement
{
	private Dictionary<NameWithNamespace, object> _attributePropertyValues = new Dictionary<NameWithNamespace, object>();

	private Dictionary<NameWithNamespace, object> _elementPropertyValues = new Dictionary<NameWithNamespace, object>();

	private Collection<object> _contentObjects = new Collection<object>();

	private Collection<Message> _messages = new Collection<Message>();

	public NameWithNamespace ParsedType { get; set; }

	public Dictionary<NameWithNamespace, object> AttributePropertyValues => _attributePropertyValues;

	public Dictionary<NameWithNamespace, object> ElementPropertyValues => _elementPropertyValues;

	public Collection<object> ContentObjects => _contentObjects;

	public Collection<Message> Messages => _messages;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
	public IEnumerable<TypelessXamlElement> TypelessXamlElementChildren()
	{
		foreach (TypelessXamlElement item in ElementPropertyValues.Values.OfType<TypelessXamlElement>())
		{
			yield return item;
		}
		foreach (Collection<TypelessXamlElement> value in ElementPropertyValues.Values.OfType<Collection<TypelessXamlElement>>())
		{
			foreach (TypelessXamlElement item2 in value)
			{
				yield return item2;
			}
		}
		foreach (TypelessXamlElement item3 in ContentObjects.OfType<TypelessXamlElement>())
		{
			yield return item3;
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		TypelessXamlElement typelessXamlElement = (TypelessXamlElement)obj;
		if (!typelessXamlElement.ParsedType.Equals(ParsedType))
		{
			return false;
		}
		if (typelessXamlElement.AttributePropertyValues.Count != AttributePropertyValues.Count)
		{
			return false;
		}
		foreach (KeyValuePair<NameWithNamespace, object> attributePropertyValue in AttributePropertyValues)
		{
			if (typelessXamlElement.AttributePropertyValues.TryGetValue(attributePropertyValue.Key, out var value))
			{
				if ((object)attributePropertyValue.Value.GetType() != value.GetType())
				{
					return false;
				}
				if (!attributePropertyValue.Value.Equals(value))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		if (typelessXamlElement.ElementPropertyValues.Count != ElementPropertyValues.Count)
		{
			return false;
		}
		string text = "abc";
		foreach (KeyValuePair<NameWithNamespace, object> elementPropertyValue in ElementPropertyValues)
		{
			if (typelessXamlElement.ElementPropertyValues.TryGetValue(elementPropertyValue.Key, out var value2))
			{
				if ((object)elementPropertyValue.Value.GetType() != value2.GetType())
				{
					return false;
				}
				if ((object)elementPropertyValue.Value.GetType() != text.GetType() && (object)elementPropertyValue.Value.GetType() != GetType())
				{
					foreach (TypelessXamlElement item in (Collection<TypelessXamlElement>)elementPropertyValue.Value)
					{
						bool flag = false;
						foreach (TypelessXamlElement item2 in (Collection<TypelessXamlElement>)value2)
						{
							if (item.Equals(item2))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							return false;
						}
					}
				}
				else if (!elementPropertyValue.Value.Equals(value2))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		if (typelessXamlElement.ContentObjects.Count != ContentObjects.Count)
		{
			return false;
		}
		foreach (object contentObject in typelessXamlElement.ContentObjects)
		{
			bool flag2 = false;
			foreach (object contentObject2 in ContentObjects)
			{
				if (contentObject.Equals(contentObject2))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(TypelessXamlElement lhs, TypelessXamlElement rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return lhs.Equals(rhs);
		}
		return object.ReferenceEquals(rhs, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(TypelessXamlElement lhs, TypelessXamlElement rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return !lhs.Equals(rhs);
		}
		return !object.ReferenceEquals(rhs, null);
	}

	public void RemoveNamedAttribute(string name)
	{
		AttributePropertyValues.RemoveKeysWhere((NameWithNamespace nwns) => nwns.Name == name);
	}

	public void RemoveNamedAttribute(string name, string ns)
	{
		AttributePropertyValues.RemoveKeysWhere((NameWithNamespace nwns) => nwns.Name == name && nwns.Namespace == ns);
	}

	public void RemoveNamedPropertyElement(string name)
	{
		ElementPropertyValues.RemoveKeysWhere((NameWithNamespace nwns) => nwns.Name == name);
	}

	public void RemoveNamedPropertyElement(string name, string ns)
	{
		ElementPropertyValues.RemoveKeysWhere((NameWithNamespace nwns) => nwns.Name == name && nwns.Namespace == ns);
	}

	public void RemoveNamedProperty(string name)
	{
		RemoveNamedAttribute(name);
		ElementPropertyValues.RemoveKeysWhere((NameWithNamespace nwns) => nwns.Name.EndsWith(name, StringComparison.Ordinal));
	}

	public void RemoveNamedProperty(string name, string ns)
	{
		RemoveNamedAttribute(name, ns);
		ElementPropertyValues.RemoveKeysWhere((NameWithNamespace nwns) => nwns.Name.EndsWith(name, StringComparison.Ordinal) && nwns.Namespace == ns);
	}

	public bool HasNamedAttribute(string name)
	{
		return AttributePropertyValues.Keys.Any((NameWithNamespace nwns) => nwns.Name == name);
	}

	public bool TryGetNamedAttributeStringValue(string name, out string value)
	{
		value = null;
		NameWithNamespace nameWithNamespace = AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace nwns) => nwns.Name == name);
		if (nameWithNamespace != null && AttributePropertyValues[nameWithNamespace] is string)
		{
			value = (string)AttributePropertyValues[nameWithNamespace];
			return true;
		}
		return false;
	}

	public void RenameAttribute(string oldName, string newName)
	{
		List<NameWithNamespace> list = AttributePropertyValues.Keys.Where((NameWithNamespace nwns) => nwns.Name == oldName).ToList();
		foreach (NameWithNamespace item in list)
		{
			AttributePropertyValues.ReplaceKey(item, new NameWithNamespace(newName, item.Namespace));
		}
	}

	public void RenameAttribute(string oldName, string newName, object newValue)
	{
		List<NameWithNamespace> list = AttributePropertyValues.Keys.Where((NameWithNamespace nwns) => nwns.Name == oldName).ToList();
		foreach (NameWithNamespace item in list)
		{
			AttributePropertyValues.Remove(item);
			AttributePropertyValues.Add(new NameWithNamespace(newName, item.Namespace), newValue);
		}
	}

	public void RenameProperty(string oldName, string newName)
	{
		bool flag = !Enumerable.Contains(newName, '.');
		RenameAttribute(oldName, newName);
		List<NameWithNamespace> list = ElementPropertyValues.Keys.Where((NameWithNamespace nwns) => nwns.Name.EndsWith(oldName, StringComparison.Ordinal)).ToList();
		string typeName = (flag ? (ParsedType.Name + "." + newName) : newName);
		foreach (NameWithNamespace item in list)
		{
			ElementPropertyValues.ReplaceKey(item, new NameWithNamespace(typeName, item.Namespace));
		}
	}
}
