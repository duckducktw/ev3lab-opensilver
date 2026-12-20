using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

[Export(typeof(ISkinProvider))]
[ExportMetadata("SkinName", "Metallic")]
public class MetallicSkinProvider : BaseSkinProvider
{
	public override string Postfix => "MetallicSkin";
}
