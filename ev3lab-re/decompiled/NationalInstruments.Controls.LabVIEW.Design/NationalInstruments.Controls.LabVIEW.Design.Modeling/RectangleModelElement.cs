using System;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Shapes.Rectangle")]
public class RectangleModelElement : FrontPanelModelElement, IDropObject, ISuppressTabStopRibbonContent, IProvidePropertyBindingBehavior
{
	bool IDropObject.IsDropObject => true;

	public override bool IsCandidatePath => true;

	public bool HideTabStop => true;

	protected override bool ShouldPushPropertyToProxyElement(PropertyIdentifier identifier, ProxiedElementEntry entry)
	{
		if (identifier.Name == "IsHitTestVisible")
		{
			return false;
		}
		return base.ShouldPushPropertyToProxyElement(identifier, entry);
	}

	public IPropertyTypeModerator CreateModerator()
	{
		return ShapePropertyTypeModerator.Singleton;
	}

	public Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType)
	{
		return ReflectedType;
	}
}
