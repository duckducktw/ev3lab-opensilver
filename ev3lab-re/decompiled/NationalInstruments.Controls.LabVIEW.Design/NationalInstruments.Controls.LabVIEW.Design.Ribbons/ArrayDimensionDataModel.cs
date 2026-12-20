using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class ArrayDimensionDataModel : PropertyIdentifierDataModel
{
	private static readonly PropertyIdentifier _visibleRowsIdentifier = new PropertyIdentifier("VisibleRows");

	private static readonly PropertyIdentifier _visibleColumnsIdentifier = new PropertyIdentifier("VisibleColumns");

	private static readonly PropertyIdentifier _orientationIdentifier = new PropertyIdentifier("Orientation");

	private static readonly PropertyIdentifier _arrayRankIdentifier = new PropertyIdentifier("ArrayRank");

	private Orientation _orientation;

	public ArrayDimensionDataModel(IEnumerable<ArrayViewerProxy> models, Orientation orientation)
		: base(models.Cast<XamlElement>(), ((int)orientation == 0) ? _visibleRowsIdentifier : _visibleColumnsIdentifier)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		_orientation = orientation;
	}

	protected override void SetValueOnOneElement(XamlElement model, object value)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		model.SetValueProperty(Identifier, value);
		if (ShouldChangeOrientation(model, _orientation, (int)value))
		{
			if ((int)_orientation == 0)
			{
				model.SetValueProperty(_visibleColumnsIdentifier, 1);
			}
			else
			{
				model.SetValueProperty(_visibleRowsIdentifier, 1);
			}
			model.SetValueProperty(_orientationIdentifier, _orientation);
		}
	}

	private static bool ShouldChangeOrientation(XamlElement model, Orientation orientation, int numRowsOrColumns)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (numRowsOrColumns == 1)
		{
			return false;
		}
		int num = (int)model.GetValueProperty(_arrayRankIdentifier);
		if (num > 1)
		{
			return false;
		}
		Orientation val = (Orientation)model.GetValueProperty(_orientationIdentifier);
		return orientation != val;
	}
}
