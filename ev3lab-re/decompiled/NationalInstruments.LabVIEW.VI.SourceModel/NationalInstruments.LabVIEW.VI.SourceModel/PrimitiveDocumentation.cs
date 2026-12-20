using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.ResourceManager;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PrimitiveDocumentation : Documentation
{
	internal PrimitiveDocumentation(Primitive owner)
		: base(owner)
	{
	}

	protected override void Initialize(Element owner)
	{
		Primitive primitive = (Primitive)owner;
		string resourceName = primitive.Kind.ToString() + "_Name";
		string resourceName2 = primitive.Kind.ToString() + "_Description";
		InternalName = owner.File.Host.CompositionContainer.GetExportedValue<IResourceManager>().LoadString(GetType(), resourceName);
		InternalDescription = owner.File.Host.CompositionContainer.GetExportedValue<IResourceManager>().LoadString(GetType(), resourceName2);
	}
}
