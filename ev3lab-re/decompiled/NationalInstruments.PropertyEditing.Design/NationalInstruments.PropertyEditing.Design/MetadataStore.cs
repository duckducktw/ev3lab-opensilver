using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

[Export(typeof(IPropertyMetadataProvider))]
public class MetadataStore : IPropertyMetadataProvider
{
	private readonly Dictionary<Type, HashSet<IAttributeTableBuilder>> _resolvedBuilders = new Dictionary<Type, HashSet<IAttributeTableBuilder>>();

	private readonly Dictionary<Type, AttributeTable> _customAttributes = new Dictionary<Type, AttributeTable>();

	private readonly Dictionary<Type, AttributeTable> _compiledAttributes = new Dictionary<Type, AttributeTable>();

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[ImportMany]
	public List<IAttributeTableBuilder> AttributeTableBuilders { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public Attribute[] GetCustomAttributes(Type t, string memberName, Type attributeType)
	{
		return GetAttributes(t, memberName, attributeType);
	}

	private Attribute[] GetAttributes(Type t, string memberName, Type attributeType)
	{
		Type type = t;
		while ((object)type != null)
		{
			ResolveTables(type);
			if (_customAttributes.TryGetValue(type, out var value) && value.GetCustomAttributes(memberName, attributeType, out var attributes))
			{
				return attributes;
			}
			type = type.BaseType;
		}
		return GetCompiledAttributes(t, memberName, attributeType);
	}

	private void ResolveTables(Type t)
	{
		IEnumerable<IAttributeTableBuilder> source = AttributeTableBuilders.Where((IAttributeTableBuilder builder) => builder.ContainsAttributesForType(t));
		IEnumerable<IAttributeTableBuilder> enumerable = source.Where((IAttributeTableBuilder builder) => IsUnresolvedForType(t, builder));
		if (!_resolvedBuilders.TryGetValue(t, out var value))
		{
			value = new HashSet<IAttributeTableBuilder>();
			_resolvedBuilders[t] = value;
		}
		foreach (IAttributeTableBuilder item in enumerable)
		{
			AttributeTable table = item.BuildTableForType(t);
			AddAttributeTable(t, table);
			value.Add(item);
		}
	}

	private bool IsUnresolvedForType(Type t, IAttributeTableBuilder builder)
	{
		if (_resolvedBuilders.TryGetValue(t, out var value))
		{
			return !value.Contains(builder);
		}
		return true;
	}

	private Attribute[] GetCompiledAttributes(Type t, string memberName, Type attributeType)
	{
		if (!_compiledAttributes.TryGetValue(t, out var value))
		{
			value = new AttributeTable();
			_compiledAttributes[t] = value;
		}
		if (value.GetCustomAttributes(memberName, attributeType, out var attributes))
		{
			return attributes;
		}
		MemberInfo memberInfo = t.GetMember(memberName).FirstOrDefault();
		if ((object)memberInfo != null)
		{
			attributes = memberInfo.GetCustomAttributes(inherit: true).OfType<Attribute>().ToArray();
			value.AddAttributes(memberName, attributes);
			return attributes.Where((Attribute attribute) => attributeType.IsAssignableFrom(attribute.GetType())).ToArray();
		}
		return new Attribute[0];
	}

	private void AddAttributeTable(Type t, AttributeTable table)
	{
		_customAttributes[t] = table;
	}

	public Attribute GetCustomAttribute(Type owningType, MemberInfo element, Type attributeType)
	{
		return GetCustomAttributes(owningType, element, attributeType).FirstOrDefault();
	}

	public Attribute[] GetCustomAttributes(Type owningType, MemberInfo element, Type attributeType)
	{
		return GetCustomAttributes(owningType, element.Name, attributeType);
	}
}
