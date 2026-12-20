using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.Core.ValueConverters;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

[Export(typeof(IProvidePresentationResources))]
[ExportMetadata("ModelDefinitionType", "StudioWindow")]
public class ApplicationPresentationProvider : PresentationResourceProvider
{
	public ApplicationPresentationProvider()
		: base(string.Empty, string.Empty)
	{
	}

	public override ResourceDictionary GetResources()
	{
		return base.GetResources();
	}

	public override ResourceDictionary GetApplicationResources()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		ResourceDictionary val = new ResourceDictionary();
		val.Add("DataTypeToWidth", (object)new DataTypeToWidthConverter());
		val.Add("BooleanToVisibility", (object)new BooleanToVisibilityConverter());
		val.Add("BooleanToNotBoolean", (object)new BooleanToNotBooleanConverter());
		val.Add("InvertedBooleanToVisibility", (object)new InvertedBooleanToVisibilityConverter());
		val.Add("IsEqualConverter", (object)new IsEqualConverter());
		val.Add("NotNullToVisibility", (object)new NotNullToVisibilityConverter());
		val.Add("NullToVisibility", (object)new NullToVisibilityConverter());
		val.Add("PointToString", (object)new PointToStringConverter());
		val.Add("QualifiedNameConverter", (object)new QualifiedNameConverter());
		val.Add("TerminalDirectionToAlignment", (object)new TerminalDirectionToAlignmentConverter());
		val.Add("TerminalDirectionToVisibility", (object)new TerminalDirectionToVisibilityConverter());
		val.Add("TypeToBrush", (object)new TypeToBrushConverter());
		val.Add("UriToString", (object)new UriToStringConverter());
		val.Add("VisibleIfNotNullOrEmptyStringConverter", (object)new VisibleIfNotNullOrEmptyStringConverter());
		return val;
	}
}
