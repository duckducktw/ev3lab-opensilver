namespace NationalInstruments.X3.Model.Block;

public class CategoryInfo
{
	public string Name { get; private set; }

	public string DisplayName { get; private set; }

	public CategoryInfo(string name, string displayName)
	{
		Name = name;
		DisplayName = displayName;
	}
}
