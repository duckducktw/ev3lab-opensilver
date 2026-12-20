namespace NationalInstruments.SourceModel.Modeling;

public class ObjectTag : ITag
{
	private string _tagName;

	private object _tagValue;

	public object TagValue => _tagValue;

	public string TagName => _tagName;

	public ObjectTag(string tagName, object tagValue)
	{
		_tagName = tagName;
		_tagValue = tagValue;
	}
}
