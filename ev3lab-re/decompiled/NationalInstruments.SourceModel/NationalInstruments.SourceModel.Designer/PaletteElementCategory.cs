using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Designer;

public class PaletteElementCategory : PaletteElement
{
	private readonly PaletteElementsCollection _frontNodes;

	private bool _expanded;

	public PaletteElementsCollection Elements { get; private set; }

	public bool Expanded
	{
		get
		{
			return _expanded;
		}
		set
		{
			_expanded = value;
			Notify("Expanded");
		}
	}

	public PaletteElementsCollection DisplayElements => _frontNodes;

	internal PaletteElement this[int index] => Elements[index];

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public PaletteElementCategory(string name, string image, string tooltip, string uniqueId, double weight)
		: base(name, image, tooltip, uniqueId, weight)
	{
		_frontNodes = new PaletteElementsCollection();
		Initialize();
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public PaletteElementCategory()
	{
		_frontNodes = new PaletteElementsCollection();
		Initialize();
	}

	private void Initialize()
	{
		Enabled = true;
		Elements = new PaletteElementsCollection();
		Elements.CollectionChanged += _elements_CollectionChanged;
	}

	private void _elements_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action.Equals(NotifyCollectionChangedAction.Add))
		{
			foreach (PaletteElement newItem in e.NewItems)
			{
				if (newItem.Parent != null && newItem.Parent.Elements.Contains(newItem))
				{
					newItem.Parent.Elements.Remove(newItem);
				}
				newItem.Parent = this;
			}
		}
		if (!e.Action.Equals(NotifyCollectionChangedAction.Remove))
		{
			return;
		}
		foreach (PaletteElement oldItem in e.OldItems)
		{
			oldItem.Parent = null;
		}
	}

	public void RefreshDisplayNodes()
	{
		_frontNodes.Clear();
		foreach (PaletteElement element in Elements)
		{
			_frontNodes.Add(element);
		}
	}

	internal bool AddElement(PaletteElement newNode, bool immediateDisplay)
	{
		bool result = false;
		if (!Elements.Contains(newNode))
		{
			PaletteElementCategory paletteElementCategory = Elements.FirstOrDefault((PaletteElement element) => element.UniqueId == newNode.UniqueId) as PaletteElementCategory;
			if (newNode is PaletteElementCategory paletteElementCategory2 && paletteElementCategory != null)
			{
				result = paletteElementCategory.AddElements(paletteElementCategory2.Elements, immediateDisplay);
			}
			else
			{
				Elements.AddPaletteElement(newNode);
				if (immediateDisplay)
				{
					DisplayElements.AddPaletteElement(newNode);
				}
				result = true;
			}
		}
		return result;
	}

	internal bool AddElements(IEnumerable<PaletteElement> newNodes, bool immediateDisplay)
	{
		foreach (PaletteElement newNode2 in newNodes)
		{
			if (Elements.Contains(newNode2))
			{
				return false;
			}
		}
		PaletteElement[] array = newNodes.ToArray();
		foreach (PaletteElement newNode in array)
		{
			AddElement(newNode, immediateDisplay);
		}
		return true;
	}
}
