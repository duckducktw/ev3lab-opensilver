using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

[ExportMetadata("SkinName", "System")]
[Export(typeof(ISkinProvider))]
public class SystemSkinProvider : BaseSkinProvider
{
	public override string Postfix => "SystemSkin";
}
