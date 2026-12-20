using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.NamedGlobalData;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(NamedGlobalDataModel))]
public class NamedGlobalDataModel : Content, IModel
{
	[Import]
	public ICompositionHost Host { get; set; }

	public TypeFilteredCollection<NamedGlobalDatum, Element> Data { get; private set; }

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "NamedGlobalData";

	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public NamedGlobalDataModel()
	{
		Data = new TypeFilteredCollection<NamedGlobalDatum, Element>(Children);
	}

	public void InitializeNew()
	{
	}

	public void AddDatum(NamedGlobalDatum namedGlobalDatum)
	{
		if (TryFindDatum(namedGlobalDatum.Name) != null)
		{
			throw new InvalidOperationException("Adding duplicate datum " + namedGlobalDatum.Name);
		}
		Data.Add(namedGlobalDatum);
	}

	public NamedGlobalDatum TryFindDatum(string name)
	{
		return Data.Where((NamedGlobalDatum t) => t.Name == name).FirstOrDefault();
	}

	public string GetNameNotInUse(string startingName)
	{
		if (TryFindDatum(startingName) == null)
		{
			return startingName;
		}
		string text = startingName;
		int num = 2;
		while (TryFindDatum(text) != null)
		{
			text = startingName + " " + num;
			num++;
		}
		return text;
	}

	public void ChangeConstantValue(string name, string value)
	{
		NamedGlobalDatum namedGlobalDatum = TryFindDatum(name);
		if (namedGlobalDatum != null)
		{
			namedGlobalDatum.Value = value;
			return;
		}
		throw new InvalidOperationException("Can't find constant " + name);
	}

	public void DeleteDatum(string name)
	{
		NamedGlobalDatum namedGlobalDatum = TryFindDatum(name);
		if (namedGlobalDatum != null)
		{
			namedGlobalDatum.Delete();
			return;
		}
		throw new InvalidOperationException("Deleting constant that doesn't exist named " + name);
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CompositionContainer.CreateInstance<NamedGlobalDataGenerator>();
	}
}
