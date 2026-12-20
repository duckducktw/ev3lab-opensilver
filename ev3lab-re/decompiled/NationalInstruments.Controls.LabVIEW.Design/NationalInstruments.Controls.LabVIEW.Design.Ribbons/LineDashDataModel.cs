using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class LineDashDataModel : PropertyIdentifierDataModel
{
	internal class LineDashDataModelCreator : PropertyIdentifierDataModelCreator
	{
		protected override PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransactions)
		{
			return new LineDashDataModel(models);
		}
	}

	private static readonly PropertyIdentifier _strokeDashArrayIdentifer = new PropertyIdentifier("StrokeDashArray");

	public LineDashDataModel(IEnumerable<XamlElement> models)
		: base(models, _strokeDashArrayIdentifer)
	{
	}

	protected override void SetValueOnOneElement(XamlElement model, object value)
	{
		LineDashes lineDashes = (LineDashes)value;
		if (lineDashes == LineDashes.Other)
		{
			throw new ArgumentException("cannot set to unknown line style", "value");
		}
		base.SetValueOnOneElement(model, LineDashesToDoubleCollection(lineDashes));
	}

	protected override object GetValueOnOneElement(XamlElement model)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		DoubleCollection dashes = (DoubleCollection)base.GetValueOnOneElement(model);
		return DashArrayToLineDashes(dashes);
	}

	private LineDashes DashArrayToLineDashes(DoubleCollection dashes)
	{
		if (dashes == null || ((PresentationFrameworkCollection<double>)(object)dashes).Count == 0)
		{
			return LineDashes.Solid;
		}
		if (((PresentationFrameworkCollection<double>)(object)dashes).Count == 2 && ((PresentationFrameworkCollection<double>)(object)dashes)[0] == 1.0)
		{
			return LineDashes.Dash;
		}
		if (((PresentationFrameworkCollection<double>)(object)dashes).Count == 2 && ((PresentationFrameworkCollection<double>)(object)dashes)[0] == 2.0)
		{
			return LineDashes.MediumDash;
		}
		if (((PresentationFrameworkCollection<double>)(object)dashes).Count == 3 && ((PresentationFrameworkCollection<double>)(object)dashes)[0] == 2.0)
		{
			return LineDashes.MediumDashDot;
		}
		if (((PresentationFrameworkCollection<double>)(object)dashes).Count == 2 && ((PresentationFrameworkCollection<double>)(object)dashes)[0] == 3.0)
		{
			return LineDashes.LongDash;
		}
		if (((PresentationFrameworkCollection<double>)(object)dashes).Count == 3 && ((PresentationFrameworkCollection<double>)(object)dashes)[0] == 3.0)
		{
			return LineDashes.LongDashDot;
		}
		if (((PresentationFrameworkCollection<double>)(object)dashes).Count == 4 && ((PresentationFrameworkCollection<double>)(object)dashes)[0] == 3.0)
		{
			return LineDashes.LongDashDotDot;
		}
		return LineDashes.Other;
	}

	private DoubleCollection LineDashesToDoubleCollection(LineDashes dashes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		DoubleCollection val = new DoubleCollection();
		switch (dashes)
		{
		case LineDashes.Solid:
			val = null;
			break;
		case LineDashes.Dash:
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			break;
		case LineDashes.MediumDash:
			((PresentationFrameworkCollection<double>)(object)val).Add(2.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(2.0);
			break;
		case LineDashes.MediumDashDot:
			((PresentationFrameworkCollection<double>)(object)val).Add(2.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			break;
		case LineDashes.LongDash:
			((PresentationFrameworkCollection<double>)(object)val).Add(3.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			break;
		case LineDashes.LongDashDot:
			((PresentationFrameworkCollection<double>)(object)val).Add(3.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			break;
		case LineDashes.LongDashDotDot:
			((PresentationFrameworkCollection<double>)(object)val).Add(3.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			((PresentationFrameworkCollection<double>)(object)val).Add(1.0);
			break;
		default:
			throw new NotSupportedException();
		}
		return val;
	}

	public new static PropertyIdentifierDataModelCreator GetCreator()
	{
		return new LineDashDataModelCreator();
	}
}
