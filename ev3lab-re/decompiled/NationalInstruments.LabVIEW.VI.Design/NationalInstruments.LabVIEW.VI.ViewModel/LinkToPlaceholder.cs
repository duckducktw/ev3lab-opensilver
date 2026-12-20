namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class LinkToPlaceholder : LinkToItem
{
	public static readonly LinkToPlaceholder OtherData = new LinkToPlaceholder("Other Data");

	public override string IndentedName => Name;

	public string Name { get; set; }

	public LinkToPlaceholder(string name)
	{
		Name = name;
	}
}
