using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public partial class StandardDocumentEditorSelectorRibbonBar : RibbonGroup
{

	public StandardDocumentEditorSelectorRibbonBar()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		InitializeComponent();
		((ItemsControl)this).ItemContainerGenerator.ItemsChanged += HandleItemContainerGeneratorItemsChanged;
		((UIElement)this).Visibility = (Visibility)1;
	}

	private void HandleItemContainerGeneratorItemsChanged(object sender, ItemsChangedEventArgs e)
	{
		((UIElement)this).Visibility = (((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Count <= 1 ? Visibility.Collapsed : Visibility.Visible);
	}

}
