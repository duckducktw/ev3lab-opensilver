using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Documents;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.ListBoxItem")]
public class ListBoxItemModelElement : ContentControlModelElement, IDesignerParentAdornerProvider
{
	public override bool Selectable => false;

	public override bool Resizable => false;

	protected ListBoxModelElement ListBoxModel => Parent as ListBoxModelElement;

	public override ReparentingStyle ReparentingStyle => ListBoxModel.ReparentingStyle;

	public bool ShowHighlightRect => false;

	protected new virtual bool ShouldDropDataItemOnDrop => false;

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
		SetValueProperty(PropertyIdentifier.MinHeight, 14.0);
	}

	protected override bool RequiresEditTimePresenter(Type type)
	{
		return false;
	}

	public override bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return false;
	}

	public override void RemoveChildren(IEnumerable<ReparentingInformation> info)
	{
		Content.Remove();
		Remove();
	}

	public override void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		ListBoxModel.UpdatePositions(infos);
	}

	public override void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
		ListBoxModel.FinishPlacement(infos);
	}

	public override FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		ITextEditable textEditable = Parent as ITextEditable;
		return textEditable.EditText(source, navigate);
	}

	public override void FinishEdit(FrameworkElement source)
	{
		if (string.IsNullOrEmpty(GetValueProperty(PropertyIdentifier.Content) as string))
		{
			Remove();
		}
	}

	public IEnumerable<Adorner> GetBoundsChangeAdorners(IEnumerable<ReparentingInformation> infos)
	{
		return ListBoxModel.GetBoundsChangeAdorners(infos);
	}

	public IEnumerable<Adorner> GetDragOverAdorners(IEnumerable<ReparentingInformation> infos)
	{
		return ListBoxModel.GetDragOverAdorners(infos);
	}
}
