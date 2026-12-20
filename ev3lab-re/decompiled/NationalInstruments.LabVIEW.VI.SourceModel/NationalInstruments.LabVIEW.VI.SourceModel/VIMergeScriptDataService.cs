using System.Text;
using System.Xml;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportProjectService("NationalInstruments.SourceModel.Envoys.IProvideMergeScriptData")]
[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
public class VIMergeScriptDataService : ProjectService, IProvideMergeScriptData
{
	public string MergeScriptData
	{
		get
		{
			MergeScriptBuilder mergeScriptBuilder = new MergeScriptBuilder();
			mergeScriptBuilder.BeginMergeGroup(".");
			MergeItemInfo mergeItemInfo = null;
			if (AssociatedItem is SourceFileReference sourceFileReference)
			{
				string text = sourceFileReference.Name.ToEncodedString();
				if (sourceFileReference.DocumentTypeIdentifier == "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")
				{
					mergeItemInfo = new MergeItemInfo("<MethodCall Target=\"" + text + "\" xmlns=\"http://www.ni.com/VirtualInstrument.xsd\"/>");
					mergeScriptBuilder.AddItem(mergeItemInfo);
				}
			}
			mergeScriptBuilder.EndMergeGroup();
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter writer = XmlWriter.Create(stringBuilder))
			{
				mergeScriptBuilder.WriteToStream(writer);
			}
			return stringBuilder.ToString();
		}
	}
}
