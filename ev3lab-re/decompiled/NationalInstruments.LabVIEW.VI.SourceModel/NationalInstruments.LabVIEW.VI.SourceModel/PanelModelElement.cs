using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public abstract class PanelModelElement : FrontPanelModelElement, IDesignerParent, IChildPositioner
{
	public ReparentingStyle ReparentingStyle
	{
		get
		{
			if (FavorChildSelection)
			{
				return ReparentingStyle.Interactive;
			}
			return ReparentingStyle.Programmatic;
		}
	}

	public override bool FavorChildSelection
	{
		get
		{
			if (GetAncestors().OfType<GrouperModelElement>().Any())
			{
				return false;
			}
			return true;
		}
	}

	public void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		DesignerSurfaceProperties.ParentInfosToElement(infos, this);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public virtual bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (Parent is DataTemplateProxy)
		{
			return false;
		}
		if (infos.Any((ReparentingInformation info) => !(info.Element is XamlElement)))
		{
			return false;
		}
		if (infos.FirstOrDefault() != null)
		{
			if (!(infos.First().Element is FrontPanelModelElement frontPanelModelElement))
			{
				return false;
			}
			if (frontPanelModelElement.GetOwnerElement() != null)
			{
				return false;
			}
			XamlElement xamlElement = (XamlElement)Parent;
			while (xamlElement != null && !(xamlElement is FrontPanel) && !(xamlElement is IconPanelModelElement) && xamlElement is PanelModelElement)
			{
				xamlElement = (XamlElement)xamlElement.Parent;
			}
			if (xamlElement is FrontPanel || xamlElement is IconPanelModelElement || (xamlElement != null && typeof(TabItem).IsAssignableFrom(xamlElement.ReflectedType)))
			{
				return true;
			}
			return FrontPanelModelElement.IsDroppable((XamlElement)infos.First().Element);
		}
		return false;
	}

	public bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
		DesignerSurfaceProperties.MoveElementsOnPanel(infos);
	}

	public void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
	}

	public void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		DesignerSurfaceProperties.MoveElementsOnPanel(infos);
	}

	public abstract void SetChildTopPosition(Element child, double topPosition);

	public abstract void SetChildLeftPosition(Element child, double leftPosition);

	public abstract Point GetChildPosition(Element child);

	public abstract void SetChildHeight(Element child, double height);

	public abstract void SetChildWidth(Element child, double width);
}
