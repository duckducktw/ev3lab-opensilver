using System;
using System.Collections.Generic;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.TabItem")]
public class TabItemModelElement : ContentControlModelElement
{
	public override bool Selectable => false;

	public override bool Resizable => false;

	protected override bool CanSelectChild => false;

	protected override bool CanResizeChild => false;

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
	}

	protected override Documentation CreateDocumentation()
	{
		return new XamlElementDocumentation(this, "Header");
	}

	public override bool CanEditText()
	{
		object valueProperty = GetValueProperty(new PropertyIdentifier("Header"));
		if (valueProperty != null)
		{
			return valueProperty is string;
		}
		return true;
	}

	public override string GetText(FrameworkElement source)
	{
		if (CanEditText())
		{
			return GetValueProperty(new PropertyIdentifier("Header")) as string;
		}
		return string.Empty;
	}

	public override void SetText(FrameworkElement source, string value)
	{
		SetValueProperty(new PropertyIdentifier("Header"), value);
	}

	public override bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return false;
	}

	public override bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return false;
	}

	protected override bool RequiresEditTimePresenter(Type type)
	{
		return false;
	}
}
