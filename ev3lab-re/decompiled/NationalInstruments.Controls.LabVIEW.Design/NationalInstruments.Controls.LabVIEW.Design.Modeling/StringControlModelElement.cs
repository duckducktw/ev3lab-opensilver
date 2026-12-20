using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.StringControl")]
public class StringControlModelElement : FrontPanelModelElement
{
	private static readonly PropertyIdentifier _isReadOnlyId = new PropertyIdentifier("IsReadOnly");

	public override bool? IsControl()
	{
		if (IsValuePropertySet(_isReadOnlyId))
		{
			return !(bool)GetValueProperty(_isReadOnlyId);
		}
		return true;
	}

	public override bool SwitchControlAndIndicator(bool toIndicator)
	{
		SetValueProperty(_isReadOnlyId, toIndicator);
		return true;
	}
}
