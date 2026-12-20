using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ElementBoundsViewModel : ElementPositionViewModel
{
	private double _lastWidth;

	private double _lastHeight;

	public double Width
	{
		get
		{
			if (IsSingleViewModel)
			{
				return ((IViewElement)Element).Width;
			}
			return ConvertToDefault((double?)GetProperty((IViewElement viewElement) => viewElement.Width));
		}
	}

	public double Height
	{
		get
		{
			if (IsSingleViewModel)
			{
				return ((IViewElement)Element).Height;
			}
			return ConvertToDefault((double?)GetProperty((IViewElement viewElement) => viewElement.Height));
		}
	}

	public ElementBoundsViewModel(Element viewElement)
		: base(viewElement)
	{
		_lastHeight = Height;
		_lastWidth = Width;
	}

	public ElementBoundsViewModel(IEnumerable<Element> elements)
		: base(elements)
	{
		_lastHeight = Height;
		_lastWidth = Width;
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		NotifyWidthChanged();
		NotifyHeightChanged();
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Width")
		{
			if (InUserModification)
			{
				NeedUserModificationComplete();
			}
			else
			{
				NotifyWidthChanged();
			}
		}
		else if (propertyName == "Height")
		{
			if (InUserModification)
			{
				NeedUserModificationComplete();
			}
			else
			{
				NotifyHeightChanged();
			}
		}
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		NotifyWidthChanged();
		NotifyHeightChanged();
	}

	private void NotifyWidthChanged()
	{
		if (_lastWidth != Width)
		{
			_lastWidth = Width;
			NotifyPropertyChanged("Width");
		}
	}

	private void NotifyHeightChanged()
	{
		if (_lastHeight != Height)
		{
			_lastHeight = Height;
			NotifyPropertyChanged("Height");
		}
	}
}
