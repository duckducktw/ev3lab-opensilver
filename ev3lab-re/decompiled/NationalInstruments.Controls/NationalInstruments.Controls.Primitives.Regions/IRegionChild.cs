namespace NationalInstruments.Controls.Primitives.Regions;

public interface IRegionChild
{
	string ParentDefinition { get; }

	void RegisterParent(RegionPanel parent);

	void UnregisterParent(RegionPanel parent);

	void InitializeElements(RegionChildLayoutInfo info);
}
