using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

[ExportMetadata("SkinName", "WebGlossy")]
[Export(typeof(ISkinProvider))]
public class WebGlossySkinProvider : BaseSkinProvider
{
	public override string Postfix => "WebGlossySkin";
}
