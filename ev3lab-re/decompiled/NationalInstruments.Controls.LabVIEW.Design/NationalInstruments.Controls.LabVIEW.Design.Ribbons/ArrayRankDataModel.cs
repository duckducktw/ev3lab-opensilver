using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class ArrayRankDataModel : PropertyIdentifierDataModel
{
	private static readonly PropertyIdentifier _arrayRankIdentifier = new PropertyIdentifier("ArrayRank");

	public ArrayRankDataModel(IEnumerable<ArrayViewerProxy> models)
		: base(models.Cast<XamlElement>(), _arrayRankIdentifier)
	{
	}

	protected override void SetValueOnOneElement(XamlElement model, object value)
	{
		if (model is ArrayViewerProxy arrayViewerProxy)
		{
			arrayViewerProxy.NumDimensions = (int)value;
		}
	}
}
