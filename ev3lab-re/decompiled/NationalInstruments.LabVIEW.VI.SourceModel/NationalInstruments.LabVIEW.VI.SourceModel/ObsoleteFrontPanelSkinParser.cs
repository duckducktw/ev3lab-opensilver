using System;
using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Obsolete("For loading old VIs", false)]
[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(IModelParser))]
[ExportMetadata("ParserNamespace", "http://tempuri.org/FrontPanelSkin.xsd")]
public class ObsoleteFrontPanelSkinParser : FrontPanelSkinParser
{
}
