using System.Collections.Generic;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class BorderNodeViewModel : ElementBoundsViewModel
{
	private bool _typeChanged;

	public Tunnel Tunnel => (Tunnel)Element;

	public IDataType DataType => Tunnel.DataType;

	public override bool CanCopy => false;

	public BorderNodeViewModel(Element element)
		: base(element)
	{
	}

	public BorderNodeViewModel(IEnumerable<Element> elements)
		: base(elements)
	{
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		if (((Tunnel)oldElement).DataType != ((Tunnel)newElement).DataType)
		{
			NotifyPropertyChanged("DataType");
		}
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "DataType")
		{
			if (InUserModification)
			{
				_typeChanged = true;
				NeedUserModificationComplete();
			}
			else
			{
				NotifyPropertyChanged("DataType");
			}
		}
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		if (_typeChanged)
		{
			NotifyPropertyChanged("DataType");
			_typeChanged = false;
		}
	}
}
