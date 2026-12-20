using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

[ExportMetadata("SkinName", "Chrome")]
[Export(typeof(ISkinProvider))]
public class ChromeSkinProvider : BaseSkinProvider
{
	public override string Postfix => "ChromeSkin";
}
