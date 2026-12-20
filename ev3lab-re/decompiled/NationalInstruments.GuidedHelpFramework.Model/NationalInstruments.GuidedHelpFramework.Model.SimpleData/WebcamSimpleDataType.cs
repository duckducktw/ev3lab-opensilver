using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Webcam")]
[Export(typeof(ISimpleDataType))]
public sealed class WebcamSimpleDataType : SimpleDataType<WebcamSimpleData>
{
}
