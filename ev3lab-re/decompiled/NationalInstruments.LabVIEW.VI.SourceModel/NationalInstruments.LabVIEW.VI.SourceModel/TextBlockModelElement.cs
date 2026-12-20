using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("System.Windows.Controls.TextBlock")]
public class TextBlockModelElement : FrontPanelModelElement, IDropObject, IPlacementNotify
{
	public override bool Selectable
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			string buddyOwner = BuddyReferencePropertiesWrapper.GetBuddyOwner(this);
			if (!string.IsNullOrEmpty(buddyOwner) && (int)(Visibility)GetValueProperty(new PropertyIdentifier("Visibility")) == 1)
			{
				return false;
			}
			return base.Selectable;
		}
	}

	public override bool Reparentable
	{
		get
		{
			string buddyOwner = BuddyReferencePropertiesWrapper.GetBuddyOwner(this);
			if (!string.IsNullOrEmpty(buddyOwner))
			{
				return false;
			}
			return base.Reparentable;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Makes sense to me")]
	public string Text
	{
		get
		{
			return GetValueProperty(new PropertyIdentifier("Text")) as string;
		}
		set
		{
			SetValueProperty(new PropertyIdentifier("Text"), value);
		}
	}

	public override IEnumerable<Element> ItemsToAddToSelection
	{
		get
		{
			Element ownerElement = GetOwnerElement();
			if (ownerElement != null)
			{
				List<Element> list = new List<Element>();
				list.Add(ownerElement);
				return list;
			}
			return Enumerable.Empty<Element>();
		}
	}

	bool IDropObject.IsDropObject => true;

	public override bool Resizable => false;

	public override bool DropDefaultTerminal => false;

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
	}

	public override bool CanEditText(FrameworkElement source)
	{
		return true;
	}

	public override FrameworkElement EditText(FrameworkElement source)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		return designer.TryGetVisualForModel(this);
	}

	public override void CustomizeTextBox(TextBox box)
	{
		if (GetOwnerElement() == null)
		{
			box.AcceptsReturn = true;
		}
	}

	public override FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		if (navigate == TextEditorNavigation.StartEditFromKey)
		{
			return EditText(source);
		}
		return null;
	}

	public override void FinishEdit(FrameworkElement source)
	{
	}

	public override string GetText(FrameworkElement source)
	{
		return Text;
	}

	public override void SetText(FrameworkElement source, string value)
	{
		Text = value;
	}

	public new void Placed(PlacementReleaseEventArgs args)
	{
		if (args.Status != PlacementStatus.Placed || args.NewItems.Count() != 1 || args.IsPaste || GetOwnerElement() != null)
		{
			return;
		}
		FrameworkElement source = args.NewItems.First().View;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
		if (designer == null)
		{
			return;
		}
		TextTool textTool = TextTool.GetTextTool((DependencyObject)(object)source);
		if (textTool != null)
		{
			Host.Dispatcher.BeginInvoke((Action)(() =>
			{
				textTool.EditText(source);
			}));
		}
	}
}
