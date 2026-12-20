using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Adorners;
using NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Shapes.Path")]
public class PathModelElement : FrontPanelModelElement, IPathHelper, IDropObject, ISuppressTabStopRibbonContent, IProvidePropertyBindingBehavior
{
	public override bool Resizable
	{
		get
		{
			if (!IsPureModel)
			{
				if (base.Resizable)
				{
					return (bool)GetValueProperty(new PropertyIdentifier("NoPointEdit", typeof(PolyLineAdorner)));
				}
				return false;
			}
			return false;
		}
	}

	public new bool IsCandidatePath => true;

	public new bool ShowLabel => false;

	bool IDropObject.IsDropObject => true;

	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			if ((bool)GetValueProperty(new PropertyIdentifier("NoPointEdit", typeof(PolyLineAdorner))))
			{
				return base.Properties;
			}
			List<PropertyEntry> list = new List<PropertyEntry>();
			list.AddRange(base.Properties.Where((PropertyEntry p) => string.CompareOrdinal(p.DisplayName, "Width") != 0 && string.CompareOrdinal(p.DisplayName, "Height") != 0));
			return list;
		}
	}

	public bool HideTabStop => true;

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		base.SetValueProperty(propIdent, value, useTransactions);
		if (!IsPureModel && (propIdent.Name == "StrokeThickness" || propIdent.Name == "Fill" || propIdent.Name == "Stretch" || propIdent.Name == "StrokeDashArray" || propIdent.Name == "StrokeDashCap" || propIdent.Name == "StrokeDashOffset" || propIdent.Name == "StrokeEndLineCap" || propIdent.Name == "StrokeLineJoin" || propIdent.Name == "StrokeMiterLimit" || propIdent.Name == "Stroke" || propIdent.Name == "StrokeStartLineCap"))
		{
			Path val = (Path)ProxiedObject;
			PathGeometry data = (PathGeometry)val.Data;
			val.Data = null;
			val.Data = (Geometry)(object)data;
		}
	}

	protected override void OnPropertyPushed(ProxiedElementEntry entry, PropertyIdentifier property, object propertyValue)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (property.Name == "Data" && propertyValue is PathGeometry)
		{
			PathGeometry val = (PathGeometry)propertyValue;
			object proxiedElement = entry.ProxiedElement;
			Path val2 = (Path)((proxiedElement is Path) ? proxiedElement : null);
			PathGeometry val3 = new PathGeometry();
			foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)val.Figures)
			{
				((PresentationFrameworkCollection<PathFigure>)(object)val3.Figures).Add(PathHelpers.CloneFigure(item, default));
			}
			val2.Data = (Geometry)(object)val3;
		}
		else
		{
			base.OnPropertyPushed(entry, property, propertyValue);
		}
	}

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
