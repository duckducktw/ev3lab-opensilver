using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.Primitives;

[TemplateVisualState(GroupName = "CommonStates", Name = "SelectedAndFocused")]
public class DocumentWindowTab : WindowTab
{
	public DocumentWindowTab(ToolWindow window)
		: base(window)
	{
		base.DefaultStyleKey = typeof(DocumentWindowTab);
	}

	protected internal override void SetLocationVisualState()
	{
	}

	protected internal override void SetCommonVisualState()
	{
		if (IsSelected && Window != null && Window.IsFocusWithin)
		{
			VisualStateManager.GoToState((Control)(object)this, "SelectedAndFocused", false);
		}
		else
		{
			base.SetCommonVisualState();
		}
	}
}
