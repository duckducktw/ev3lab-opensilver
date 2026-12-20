using System;
using System.Windows;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.LVArc")]
public class ArcModelElement : FrontPanelModelElement, IPathHelper, IProvidePropertyBindingBehavior, IDropObject, ISuppressTabStopRibbonContent
{
	public override bool IsCandidatePath => true;

	public new bool ShowLabel => false;

	public override bool ShowDefaultBindingEditor => false;

	bool IDropObject.IsDropObject => true;

	public bool HideTabStop => true;

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		base.SetValueProperty(propIdent, value, useTransactions);
		if (IsPureModel)
		{
			return;
		}
		if (propIdent.Name == "StrokeThickness")
		{
			((DependencyObject)ProxiedObject).Dispatcher.BeginInvoke((Action)(() =>
			{
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				LVArc lVArc = (LVArc)ProxiedObject;
				SetValueProperty(new PropertyIdentifier("Width"), ((FrameworkElement)lVArc).Width, useTransactions: false);
				SetValueProperty(new PropertyIdentifier("Height"), ((FrameworkElement)lVArc).Height, useTransactions: false);
				SetValueProperty(new PropertyIdentifier("StartPoint"), lVArc.StartPoint, useTransactions: false);
				SetValueProperty(new PropertyIdentifier("EndPoint"), lVArc.EndPoint, useTransactions: false);
			}));
		}
		else if (propIdent.Name == "Width" || propIdent.Name == "Height")
		{
			((DependencyObject)ProxiedObject).Dispatcher.BeginInvoke((Action)(() =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				LVArc lVArc = (LVArc)ProxiedObject;
				SetValueProperty(new PropertyIdentifier("StartPoint"), lVArc.StartPoint, useTransactions: false);
				SetValueProperty(new PropertyIdentifier("EndPoint"), lVArc.EndPoint, useTransactions: false);
			}));
		}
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
