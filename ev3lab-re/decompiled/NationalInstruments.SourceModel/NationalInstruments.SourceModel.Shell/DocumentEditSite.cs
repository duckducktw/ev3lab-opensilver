using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.SourceModel.Shell;

public abstract class DocumentEditSite : IDisplayPopupWindow
{
	public static readonly DependencyProperty EditSiteProperty = DependencyProperty.RegisterAttached("EditSite", typeof(DocumentEditSite), typeof(DocumentEditSite), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty DocumentMousePositionProperty = DependencyProperty.RegisterAttached("DocumentMousePosition", typeof(Point), typeof(DocumentEditSite), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)default(Point), FrameworkPropertyMetadataOptions.Inherits));

	public abstract ICompositionHost Host { get; }

	public abstract IUserInterface UserInterface { get; }

	public abstract DependencyObject DocumentEditor { get; }

	public abstract DocumentEditControl EditControl { get; }

	public abstract IEnumerable<IDocumentEditControlInfo> ActiveEditors { get; }

	public abstract IProvideHelp HelpProvider { get; }

	public abstract event EventHandler<EventArgs> PopupClosed;

	public void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		IDocumentManager exportedValue = Host.GetExportedValue<IDocumentManager>();
		Document document = exportedValue.ActiveProject.GetDocument(modelElement.File);
		if (document != null)
		{
			exportedValue.EditDocument(document, activateExisting: true);
			if (document is ISearchablePresentation searchablePresentation && searchablePresentation.EditsModelElement(modelElement))
			{
				searchablePresentation.FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
				return;
			}
			if (EditControl == null)
			{
				Host.Dispatcher.BeginInvoke((Action)(() =>
				{
					FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
				}));
				return;
			}
			if (EditControl.EditorInfo.EditsModelElement(modelElement))
			{
				EditControl.FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
				return;
			}
			IDocumentEditControlInfo documentEditControlInfo = ActiveEditors.FirstOrDefault((IDocumentEditControlInfo info) => info.EditsModelElement(modelElement));
			if (documentEditControlInfo != null)
			{
				SwitchToEditor(documentEditControlInfo.EditorType);
				Host.Dispatcher.BeginInvoke((Action)(() =>
				{
					FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
				}));
				return;
			}
		}
		if (findComplete != null)
		{
			findComplete(null);
		}
	}

	public abstract void SwitchToEditor(Type editorType);

	public abstract void OverlayWindowContent(FrameworkElement overlay);

	public abstract void CloseWindowContentOverlay();

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public abstract void ShowModalWindow(BaseWindow content);

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public abstract void CloseModalWindow(BaseWindow content);

	public abstract void OpenPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement);

	public abstract void ClosePopup();

	public abstract PopupOverlay ShowPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public abstract Control ShowToolWindow(Guid toolWindowID, bool activate);

	public abstract void RefreshToolWindowRibbonContextGroup();

	public abstract IDisposable SetBusy();

	public static DocumentEditSite GetEditSite(DependencyObject element)
	{
		return element.GetPseudoInheritedValue(EditSiteProperty) as DocumentEditSite;
	}

	public static bool DoNotUseMe(DependencyObject element)
	{
		return GetEditSite(element)?.Host.IsDisposed ?? true;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static void SetEditSite(DependencyObject element, DocumentEditSite editSite)
	{
		element.SetValue(EditSiteProperty, (object)editSite);
		BaseWindow.SetDisplaysPopupWindow(element, editSite);
	}

	public static Point GetDocumentMousePosition(DependencyObject source)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (Point)source.GetInheritedValue(DocumentMousePositionProperty);
	}

	public static void SetDocumentMousePosition(DependencyObject source, Point pos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		source.SetValue(DocumentMousePositionProperty, (object)pos);
		if (source is ISignalPropertyChanged signalPropertyChanged)
		{
			signalPropertyChanged.NotifyPropertyChanged("DocumentMousePosition");
		}
	}

	static DocumentEditSite()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
	}
}
