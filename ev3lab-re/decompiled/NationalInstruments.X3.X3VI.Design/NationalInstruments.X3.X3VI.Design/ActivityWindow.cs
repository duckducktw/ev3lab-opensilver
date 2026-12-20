using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.Shell;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ActivityEditor.Design.View;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design;

public partial class ActivityWindow : UserControl
{
	private IHostedDocumentEditor _editor;




	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public StudioWindowModel StudioWindowModel { get; set; }

	private ActivityDocumentEditControl ActivityDocumentEditControl
	{
		get
		{
			if (_editor != null && _editor.Editor != null && ((DocumentRootHostedWindow)(object)_editor.Editor).DocumentEditor != null && ((DocumentRootHostedWindow)(object)_editor.Editor).DocumentEditor.Editors != null)
			{
				ObservableCollection<ICommandProvider> editors = ((DocumentRootHostedWindow)(object)_editor.Editor).DocumentEditor.Editors;
				if (editors.Count != 0)
				{
					return (ActivityDocumentEditControl)((DocumentEditorItem)editors[0]).EditControl;
				}
			}
			return null;
		}
	}

	public ActivityControl ActivityControl
	{
		get
		{
			if (ActivityDocumentEditControl != null)
			{
				return ActivityDocumentEditControl.ActivityControl;
			}
			return null;
		}
	}

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public ActivityWindow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += ActivityWindow_Loaded;
	}

	private void ActivityWindow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= ActivityWindow_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			editSite.Host.CompositionContainer.SatisfyImportsOnce(this);
			LoadCurrentActivityIntoWindow();
		}
	}

	public void LoadCurrentActivityIntoWindow()
	{
		if (DocumentManager == null)
		{
			return;
		}
		foreach (SourceFileReference item in DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<SourceFileReference>())
		{
			if (!(item.Name.Head == "Activity.x3a"))
			{
				continue;
			}
			SourceFileReference activityRef = item;
			activityRef.BeginGetSourceFile(null, (SourceFile source, Exception exception) =>
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Expected Obj, but got Unknown
				//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00aa: Expected Obj, but got Unknown
				try
				{
					Document document = DocumentManager.BindDocument(activityRef);
					if (document != null)
					{
						_editor = DocumentManager.CreateHostedEditor(document);
						_editor.Editor.Loaded += Editor_Loaded;
						((PresentationFrameworkCollection<UIElement>)(object)((Panel)_documentHost).Children).Add((UIElement)(object)_editor.Editor);
						DocumentEditControl.AddDocumentEditControlActivatedHandler((DependencyObject)(object)_editor.Editor, DocumentEditControlActivatedHandler);
					}
				}
				catch (ArgumentException argEx)
				{
					MessageDialog.ShowError("DocumentLoadError: " + argEx.ToString());
				}
			});
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void Editor_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		object obj = null;
		if (ActivityDocumentEditControl != null)
		{
			obj = ((FrameworkElement)ActivityDocumentEditControl).DataContext;
		}
		if (obj is GuidedHelpViewModel)
		{
			GuidedHelpViewModel guidedHelpViewModel = (GuidedHelpViewModel)obj;
			guidedHelpViewModel.EditMode = false;
			if (ConfigTokens.DeveloperMode || ConfigTokens.ForceActivityMinimized)
			{
				guidedHelpViewModel.Minimized = true;
			}
			guidedHelpViewModel.TeacherVersion = ConfigTokens.TeacherVersion;
			if (_editor.Editor != null)
			{
				_editor.Editor.Loaded -= Editor_Loaded;
			}
		}
	}

	private void DocumentEditControlActivatedHandler(object sender, RoutedEventArgs e)
	{
		_ = ((FrameworkElement)_editor.Document.Editors[0]).DataContext;
	}

}
