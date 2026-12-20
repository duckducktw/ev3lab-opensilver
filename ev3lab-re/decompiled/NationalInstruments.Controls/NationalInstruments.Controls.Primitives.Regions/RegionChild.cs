using System.Windows;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public abstract class RegionChild : FrameworkElement, IRegionChild
{
	protected abstract string ParentDefinition { get; }

	string IRegionChild.ParentDefinition => ParentDefinition;

	protected virtual void RegisterParent(RegionPanel parent)
	{
	}

	protected virtual void UnregisterParent(RegionPanel parent)
	{
	}

	protected abstract void InitializeElements(RegionChildLayoutInfo info);

	void IRegionChild.RegisterParent(RegionPanel parent)
	{
		parent.GuardParam("parent").NotNull();
		RegisterParent(parent);
	}

	void IRegionChild.UnregisterParent(RegionPanel parent)
	{
		parent.GuardParam("parent").NotNull();
		UnregisterParent(parent);
	}

	void IRegionChild.InitializeElements(RegionChildLayoutInfo info)
	{
		info.GuardParam("info").NotNull();
		InitializeElements(info);
	}
}
