namespace NationalInstruments.SourceModel.Modeling;

public class BasicTag : ITag
{
	private string _tagName;

	public string TagName => _tagName;

	public BasicTag(string tagName)
	{
		_tagName = tagName;
	}
}
