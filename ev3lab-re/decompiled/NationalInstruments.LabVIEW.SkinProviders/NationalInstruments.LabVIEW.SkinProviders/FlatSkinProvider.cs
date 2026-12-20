using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

[Export(typeof(ISkinProvider))]
[ExportMetadata("SkinName", "Flat")]
public class FlatSkinProvider : BaseSkinProvider
{
	public override string Postfix => "FlatSkin";
}
