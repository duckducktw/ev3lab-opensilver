using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CaseTunnelViewModel : BorderNodeViewModel
{
	private bool _needInputsNotSatisfiedChanged;

	public CaseTunnel CaseTunnel => (CaseTunnel)Element;

	public bool InputsNotSatisfied
	{
		get
		{
			if (Tunnel.PrimaryOuterTerminal != null && Tunnel.PrimaryOuterTerminal.Direction == Direction.Output)
			{
				foreach (BorderNodeTerminal primaryInnerTerminal in Tunnel.PrimaryInnerTerminals)
				{
					if (!primaryInnerTerminal.Connected)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public CaseTunnelViewModel(CaseTunnel element)
		: base(element)
	{
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Tunnel.Terminals, this);
		foreach (BorderNodeTerminal primaryInnerTerminal in Tunnel.PrimaryInnerTerminals)
		{
			PropertyChangedEventManager.AddListener(primaryInnerTerminal, this, "ConnectedTerminal");
		}
		PropertyChangedEventManager.AddListener(Tunnel.PrimaryOuterTerminal, this, "Direction");
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		PropertyChangedEventManager.RemoveListener(Tunnel.PrimaryOuterTerminal, this, "Direction");
		foreach (BorderNodeTerminal primaryInnerTerminal in Tunnel.PrimaryInnerTerminals)
		{
			PropertyChangedEventManager.RemoveListener(primaryInnerTerminal, this, "ConnectedTerminal");
		}
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(Tunnel.Terminals, this);
		base.Rebind(oldElement, newElement);
		PropertyChangedEventManager.AddListener(Tunnel.PrimaryOuterTerminal, this, "Direction");
		foreach (BorderNodeTerminal primaryInnerTerminal2 in Tunnel.PrimaryInnerTerminals)
		{
			PropertyChangedEventManager.AddListener(primaryInnerTerminal2, this, "ConnectedTerminal");
		}
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Tunnel.Terminals, this);
		NotifyPropertyChanged("InputsNotSatisfied");
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Direction" || propertyName == "ConnectedTerminal")
		{
			if (InUserModification)
			{
				_needInputsNotSatisfiedChanged = true;
				NeedUserModificationComplete();
			}
			else
			{
				NotifyPropertyChanged("InputsNotSatisfied");
			}
		}
	}

	protected override void ViewElementCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		base.ViewElementCollectionChanged(sender, e);
		if (e.OldItems != null)
		{
			foreach (BorderNodeTerminal oldItem in e.OldItems)
			{
				if (Tunnel.PrimaryInnerTerminals.Contains(oldItem))
				{
					PropertyChangedEventManager.RemoveListener(oldItem, this, "ConnectedTerminal");
				}
				else if (Tunnel.PrimaryOuterTerminal == oldItem)
				{
					PropertyChangedEventManager.RemoveListener(oldItem, this, "Direction");
				}
			}
		}
		if (e.NewItems != null)
		{
			foreach (BorderNodeTerminal newItem in e.NewItems)
			{
				if (Tunnel.PrimaryInnerTerminals.Contains(newItem))
				{
					PropertyChangedEventManager.AddListener(newItem, this, "ConnectedTerminal");
				}
				else if (Tunnel.PrimaryOuterTerminal == newItem)
				{
					PropertyChangedEventManager.AddListener(newItem, this, "Direction");
				}
			}
		}
		if (InUserModification)
		{
			_needInputsNotSatisfiedChanged = true;
			NeedUserModificationComplete();
		}
		else
		{
			NotifyPropertyChanged("InputsNotSatisfied");
		}
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		if (_needInputsNotSatisfiedChanged)
		{
			NotifyPropertyChanged("InputsNotSatisfied");
			_needInputsNotSatisfiedChanged = false;
		}
	}
}
