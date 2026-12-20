using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

[DebuggerDisplay("Name = {Name}")]
public abstract class Element
{
	public string Name { get; set; }

	public IList<Element> Children { get; private set; }

	internal Element Parent { get; private set; }

	internal List<Attribute> Attributes { get; private set; }

	protected Element(string name, IEnumerable<Attribute> attributes)
	{
		Children = new List<Element>();
		Attributes = new List<Attribute>();
		Name = name;
		if (attributes != null)
		{
			Attributes.AddRange(attributes);
		}
	}

	protected Element(Element parent, string name, IEnumerable<Attribute> attributes)
		: this(name, attributes)
	{
		Parent = parent;
		if (Parent != null)
		{
			Parent.Children.Add(this);
		}
	}

	public virtual Element FindElementByName(string name)
	{
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (Enumerable.Count(Children) != 0)
		{
			IEnumerable<Element> source = Children.Where((Element c) => c.Name == name);
			if (source.Count() != 0)
			{
				return source.First();
			}
		}
		if (Parent != null)
		{
			return Parent.FindElementByName(name);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "This is a good design")]
	public T FindParentOfType<T>() where T : Element
	{
		if (this is T result)
		{
			return result;
		}
		Element parent = Parent;
		T val;
		for (val = parent as T; val == null; val = parent as T)
		{
			parent = parent.Parent;
			if (parent == null)
			{
				LogicException.Assert(assertion: false);
				return null;
			}
		}
		return val;
	}
}
