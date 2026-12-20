namespace NationalInstruments.SourceModel.Modeling.Proxy;

public sealed class PropertyPushInfo
{
	public PropertyIdentifier Property { get; set; }

	public bool FavorDependencyProperty { get; set; }

	public object Value { get; set; }
}
