using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

[ExportMetadata("SkinName", "Scuba")]
[Export(typeof(ISkinProvider))]
public class ScubaSkinProvider : BaseSkinProvider
{
	public override string Postfix => "ScubaSkin";
}
