using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls.Primitives;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class NewTabButton : ImageButton
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public NewTabButton()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += NewTabButton_Loaded;
	}

	private void NewTabButton_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= NewTabButton_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((ButtonBase)this).Click += NewTabButton_Click;
		}
	}

	private void NewTabButton_Click(object sender, RoutedEventArgs e)
	{
		if (!ConfigTokens.EducationVersion || !ConfigTokens.DataloggingVersion)
		{
			NewDocumentHelper.CreateAndEdit(DocumentManager, "X3VIDocument", null, Host);
		}
		else if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			NewDocumentPopup newDocumentPopup = new NewDocumentPopup();
			PopupOverlay popupOverlay = editSite.ShowPopup((UIElement)(object)newDocumentPopup, (UIElement)(object)(NewTabButton)sender, Placement.BelowBottomLeft);
			newDocumentPopup.Initialize(popupOverlay, DocumentManager, Host);
			popupOverlay.CustomTop = 5.0;
		}
	}
}
