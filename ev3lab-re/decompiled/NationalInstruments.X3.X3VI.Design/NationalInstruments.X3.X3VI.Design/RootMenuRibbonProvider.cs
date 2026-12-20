using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Menu;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.App;
using NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater;
using NationalInstruments.X3.X3VI.Design.View.Lobby;
using NationalInstruments.X3.X3VI.Design.View.OverlayHelp;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.X3VI.Design;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class RootMenuRibbonProvider : IPartImportsSatisfiedNotification
{
	public enum CutCopyPasteEnum
	{
		Cut,
		Copy,
		Paste
	}

	public static readonly RibbonCommand NewProgrammingProjectCommand = CreateCommand("CommandNewProgrammingProject");

	public static readonly RibbonCommand NewExperimentProjectCommand = CreateCommand("CommandNewExperimentProject");

	public static readonly RibbonCommand CloseProjectCommand = CreateCommand("CommandCloseProject");

	public static readonly RibbonCommand OpenProjectCommand = CreateCommand("CommandOpenProject");

	public static readonly RibbonCommand ExitCommand = CreateCommand("Exit");

	public static readonly RibbonCommand SetToEducationVersionCommand = CreateCommand("SetToEducationVersion");

	public static readonly RibbonCommand ShowDialogCommand = CreateCommand("ShowDialogCommand");

	public static readonly RibbonCommand SetToRetailVersionCommand = CreateCommand("SetToRetailVersion");

	public static readonly RibbonCommand HelpContentsCommand = CreateCommand("HelpContents");

	public static readonly RibbonCommand GiveFeedbackCommand = CreateCommand("GiveFeedback");

	public static readonly RibbonCommand ShowAbout = CreateCommand("Show About");

	public static readonly RibbonCommand OpenLinkPrivacyAndCookiePolicy = CreateCommand("Open Link Privacy And Cookie Policy");

	public static readonly RibbonCommand CheckForSoftwareUpdate = CreateCommand("Check For Software Update");

	public static readonly RibbonCommand SetToTeacherVersionCommand = CreateCommand("SetToTeacherVersion");

	public static readonly RibbonCommand SetToStudentVersionCommand = CreateCommand("SetToStudentVersion");

	public static readonly RibbonCommand CrashAppSilverlightUIThreadCommand = CreateCommand("CrashAppSilverlightUIThread");

	public static readonly RibbonCommand CrashAppSilverlightOtherThreadCommand = CreateCommand("CrashAppSilverlightOtherThread");

	public static readonly RibbonCommand CrashAppDesktopUIThreadCommand = CreateCommand("CrashAppDesktopUIThread");

	public static readonly RibbonCommand CrashAppDesktopOtherThreadCommand = CreateCommand("CrashAppDesktopOtherThread");

	public static readonly RibbonCommand MarkThisRunAsBadCommand = CreateCommand("MarkThisRunAsBad");

	public static readonly RibbonCommand TestAnythingCommand = CreateCommand("TestAnything");

	public static readonly RibbonCommand ShowContextHelp = CreateCommand("Show Context Help");

	public static readonly RibbonCommand ShowOverlayHelp = CreateCommand("Show Overlay Help");

	public static readonly RibbonCommand HelpSupportCommand = CreateCommand("Support");

	public static readonly RibbonCommand HelpShowUserGuideCommand = CreateCommand("Show User Guide");

	public static readonly RibbonCommand WhatsNewCommand = CreateCommand("What's New");

	public static readonly RibbonCommand Cut = CreateCommand("Cut");

	public static readonly RibbonCommand Copy = CreateCommand("Copy");

	public static readonly RibbonCommand Paste = CreateCommand("Paste");

	public static readonly RibbonCommand ShowFirmwareUpdaterCommand = CreateCommand("Show Firmware Updater");

	private Dictionary<string, Tuple<string, ICommand>> _tagToLanguageAndCommandMap = new Dictionary<string, Tuple<string, ICommand>>();

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public RootViewModel RootViewModel { get; set; }

	[Import]
	public AvailableLanguagesProvider AvailableLanguagesProvider { get; set; }

	[Import]
	public PreferencesManager PreferencesManager { get; set; }

	[Import]
	public X3Editor X3Editor { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IOpenUrlHelper OpenUrlHelper { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigItems ConfigItems { get; set; }

	[Import]
	public ConfigDialogManager ConfigDialogManager { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	public CommandBindingCollection CommandBindings { get; private set; }

	public InputBindingCollection InputBindings { get; private set; }

	public Dictionary<string, Tuple<string, ICommand>> TagToLanguageAndCommandMap => _tagToLanguageAndCommandMap;

	private bool ModalToolChildWindowFocused
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected Obj, but got Unknown
			object focusedElement = FocusManager.GetFocusedElement();
			if (focusedElement is DependencyObject)
			{
				ToolChildWindow toolChildWindow = VisualTreeWalker.FindAncestorOfType<ToolChildWindow>((DependencyObject)focusedElement);
				if (toolChildWindow != null)
				{
					return toolChildWindow.ModalityState != ModalityState.None;
				}
			}
			return false;
		}
	}

	public RootMenuRibbonProvider()
	{
		CommandBindings = new CommandBindingCollection();
		InputBindings = new InputBindingCollection();
	}

	public void OnImportsSatisfied()
	{
		AddCommandBindings();
	}

	private static RibbonCommand CreateCommand(string label)
	{
		return DocumentCommands.CreateRibbonCommand(label, typeof(RootMenuRibbonProvider), string.Empty, string.Empty);
	}

	public void AddSuperModalCommandBindings(CommandBindingCollection commandBindingCollection, bool allowElsewhere)
	{
		commandBindingCollection.Add(new CommandBinding(Cut, (object sender, ExecutedRoutedEventArgs e) =>
		{
			OnCutCopyPaste(CutCopyPasteEnum.Cut, sender, e, allowElsewhere);
		}, (object sender, CanExecuteRoutedEventArgs e) =>
		{
			CanCutCopyPaste(CutCopyPasteEnum.Cut, sender, e, allowElsewhere);
		}));
		commandBindingCollection.Add(new CommandBinding(Copy, (object sender, ExecutedRoutedEventArgs e) =>
		{
			OnCutCopyPaste(CutCopyPasteEnum.Copy, sender, e, allowElsewhere);
		}, (object sender, CanExecuteRoutedEventArgs e) =>
		{
			CanCutCopyPaste(CutCopyPasteEnum.Copy, sender, e, allowElsewhere);
		}));
		commandBindingCollection.Add(new CommandBinding(Paste, (object sender, ExecutedRoutedEventArgs e) =>
		{
			OnCutCopyPaste(CutCopyPasteEnum.Paste, sender, e, allowElsewhere);
		}, (object sender, CanExecuteRoutedEventArgs e) =>
		{
			CanCutCopyPaste(CutCopyPasteEnum.Paste, sender, e, allowElsewhere);
		}));
		commandBindingCollection.Add(new CommandBinding(ShowDialogCommand, OnShowDialog));
		commandBindingCollection.Add(new CommandBinding(HelpContentsCommand, OnHelpContents));
		commandBindingCollection.Add(new CommandBinding(HelpSupportCommand, OnHelpSupport));
		commandBindingCollection.Add(new CommandBinding(HelpShowUserGuideCommand, OnHelpShowUserGuide));
	}

	private void AddCommandBindings()
	{
		AddSuperModalCommandBindings(CommandBindings, allowElsewhere: true);
		// OpenSilver/WASM port: register standard keyboard accelerators formerly provided by native desktop menu
		InputBindings.Add(new InputBinding(Cut, new KeyGesture(Key.X, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(Copy, new KeyGesture(Key.C, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(Paste, new KeyGesture(Key.V, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(OpenProjectCommand, new KeyGesture(Key.O, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(CloseProjectCommand, new KeyGesture(Key.W, ModifierKeys.Control | ModifierKeys.Shift)));
		CommandBindings.Add(new CommandBinding(MenuRibbonProvider.SaveProjectToZipCommand, (object s, ExecutedRoutedEventArgs e) =>
		{
			RootViewModel.RootViewSelectedTab?.X3ProjectInstance?.Project?.Host?.CompositionContainer?.GetExportedValue<CurrentProjectSupport>()?.Save(promptForNewPath: false, null);
		}, (object s, CanExecuteRoutedEventArgs e) =>
		{
			e.CanExecute = RootViewModel.RootViewSelectedTab?.X3ProjectInstance != null;
		}));
		CommandBindings.Add(new CommandBinding(MenuRibbonProvider.SaveProjectAsToZipCommand, (object s, ExecutedRoutedEventArgs e) =>
		{
			RootViewModel.RootViewSelectedTab?.X3ProjectInstance?.Project?.Host?.CompositionContainer?.GetExportedValue<CurrentProjectSupport>()?.Save(promptForNewPath: true, null);
		}, (object s, CanExecuteRoutedEventArgs e) =>
		{
			e.CanExecute = RootViewModel.RootViewSelectedTab?.X3ProjectInstance != null;
		}));
		InputBindings.Add(new InputBinding(MenuRibbonProvider.SaveProjectToZipCommand, new KeyGesture(Key.S, ModifierKeys.Control)));
		InputBindings.Add(new InputBinding(MenuRibbonProvider.SaveProjectAsToZipCommand, new KeyGesture(Key.S, ModifierKeys.Control | ModifierKeys.Shift)));
		CommandBindings.Add(new CommandBinding(NewProgrammingProjectCommand, OnNewProgrammingProject, OnUpdateNewProgrammingProject));
		CommandBindings.Add(new CommandBinding(NewExperimentProjectCommand, OnNewExperimentProject, OnUpdateNewExperimentProject));
		CommandBindings.Add(new CommandBinding(CloseProjectCommand, OnCloseProject, OnUpdateCloseProject));
		CommandBindings.Add(new CommandBinding(OpenProjectCommand, OnOpenProject, OnUpdateOpenProject));
		CommandBindings.Add(new CommandBinding(ExitCommand, OnExit, OnUpdateExit));
		foreach (string installedAvailableLanguage in AvailableLanguagesProvider.InstalledAvailableLanguages)
		{
			string text = Guid.NewGuid().ToString("B");
			RibbonCommand ribbonCommand = DocumentCommands.CreateRibbonCommand(text, GetType(), string.Empty, string.Empty);
			TagToLanguageAndCommandMap[text] = new Tuple<string, ICommand>(installedAvailableLanguage, ribbonCommand);
			CommandBindings.Add(new CommandBinding(ribbonCommand, OnSelectLanguage, OnCanSelectLanguage));
		}
		CommandBindings.Add(new CommandBinding(SetToEducationVersionCommand, OnSetToEducationVersion, OnCanSetToEducationVersion));
		CommandBindings.Add(new CommandBinding(SetToRetailVersionCommand, OnSetToRetailVersion, OnCanSetToRetailVersion));
		CommandBindings.Add(new CommandBinding(GiveFeedbackCommand, OnGiveFeedback));
		CommandBindings.Add(new CommandBinding(ShowAbout, OnShowAbout));
		CommandBindings.Add(new CommandBinding(SetToTeacherVersionCommand, OnSetToTeacherVersion, OnCanSetToTeacherVersion));
		CommandBindings.Add(new CommandBinding(SetToStudentVersionCommand, OnSetToStudentVersion, OnCanSetToStudentVersion));
		CommandBindings.Add(new CommandBinding(CrashAppSilverlightUIThreadCommand, OnCrashAppSilverlightUIThread));
		CommandBindings.Add(new CommandBinding(CrashAppSilverlightOtherThreadCommand, OnCrashAppSilverlightOtherThread));
		CommandBindings.Add(new CommandBinding(CrashAppDesktopUIThreadCommand, OnCrashAppDesktopUIThread));
		CommandBindings.Add(new CommandBinding(CrashAppDesktopOtherThreadCommand, OnCrashAppDesktopOtherThread));
		CommandBindings.Add(new CommandBinding(MarkThisRunAsBadCommand, OnMarkThisRunAsBad));
		CommandBindings.Add(new CommandBinding(TestAnythingCommand, OnTestAnything));
		CommandBindings.Add(new CommandBinding(OpenLinkPrivacyAndCookiePolicy, OnOpenLinkPrivacyAndCookiePolicy));
		CommandBindings.Add(new CommandBinding(CheckForSoftwareUpdate, OnCheckForSoftwareUpdate));
		CommandBindings.Add(new CommandBinding(ShowContextHelp, OnShowContextHelp));
		CommandBindings.Add(new CommandBinding(WhatsNewCommand, OnShowWhatsNewCommand, CanShowWhatsNewCommand));
		CommandBindings.Add(new CommandBinding(ShowOverlayHelp, OnShowOverlayHelp, CanShowOverlayHelp));
		CommandBindings.Add(new CommandBinding(ShowFirmwareUpdaterCommand, OnShowFirmwareUpdater, CanShowFirmwareUpdater));
	}

	private void OnShowDialog(object sender, ExecutedRoutedEventArgs e)
	{
		MessageDialog.ShowMessage("Developer dialog");
	}

	private void OnSetToEducationVersion(object sender, ExecutedRoutedEventArgs e)
	{
		PreferencesManager.EducationVersion = true;
		if (!ConfigTokens.EducationVersion)
		{
			MessageDialog.ShowMessage(GeneralDialogs.ChangeEffectiveOnEditorRestart);
		}
	}

	private void OnCanSetToEducationVersion(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is CanExecuteParameter canExecuteParameter)
		{
			canExecuteParameter.IsChecked = PreferencesManager.EducationVersion;
		}
	}

	private void OnSetToRetailVersion(object sender, ExecutedRoutedEventArgs e)
	{
		PreferencesManager.EducationVersion = false;
		if (ConfigTokens.EducationVersion)
		{
			MessageDialog.ShowMessage(GeneralDialogs.ChangeEffectiveOnEditorRestart);
		}
	}

	private void OnCanSetToRetailVersion(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is CanExecuteParameter canExecuteParameter)
		{
			canExecuteParameter.IsChecked = !PreferencesManager.EducationVersion;
		}
	}

	private void OnSetToTeacherVersion(object sender, ExecutedRoutedEventArgs e)
	{
		PreferencesManager.TeacherVersion = true;
		if (!ConfigTokens.TeacherVersion)
		{
			MessageDialog.ShowMessage(GeneralDialogs.ChangeEffectiveOnEditorRestart);
		}
	}

	private void OnCanSetToTeacherVersion(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is CanExecuteParameter canExecuteParameter)
		{
			canExecuteParameter.IsChecked = PreferencesManager.TeacherVersion;
		}
	}

	private void OnSetToStudentVersion(object sender, ExecutedRoutedEventArgs e)
	{
		PreferencesManager.TeacherVersion = false;
		if (ConfigTokens.TeacherVersion)
		{
			MessageDialog.ShowMessage(GeneralDialogs.ChangeEffectiveOnEditorRestart);
		}
	}

	private void OnCanSetToStudentVersion(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is CanExecuteParameter canExecuteParameter)
		{
			canExecuteParameter.IsChecked = !PreferencesManager.TeacherVersion;
		}
	}

	private void OnHelpContents(object sender, ExecutedRoutedEventArgs e)
	{
		OpenUrlHelper.OpenUrl("ev3Help://editor");
	}

	private void OnOpenLinkPrivacyAndCookiePolicy(object sender, ExecutedRoutedEventArgs e)
	{
		OpenUrlHelper.OpenUrl(ConfigItems.CookiePolicy);
		OpenUrlHelper.OpenUrl(ConfigItems.PrivacyPolicy);
	}

	private void OnCheckForSoftwareUpdate(object sender, ExecutedRoutedEventArgs e)
	{
		ConfigDialogManager.CheckForUpdates(calledFromMenu: true);
	}

	private void OnGiveFeedback(object sender, ExecutedRoutedEventArgs e)
	{
		OpenUrlHelper.OpenUrl(ConfigItems.GiveFeedbackURL);
	}

	private void OnShowContextHelp(object sender, ExecutedRoutedEventArgs e)
	{
		PreferencesManager.ShowContextHelp = !PreferencesManager.ShowContextHelp;
	}

	private void OnShowOverlayHelp(object sender, ExecutedRoutedEventArgs e)
	{
		OverlayHelpLocation location = ((((ContentControl)RootViewModel.RootViewSelectedTab).Content is Lobby) ? OverlayHelpLocation.Lobby : OverlayHelpLocation.Editor);
		((IRootView)UIHelpers.RootVisual).RootView.OverlayHelpControl.Show(location);
	}

	private void CanShowOverlayHelp(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = RootViewModel.CanDisplayOverlayHelp;
	}

	private void OnHelpSupport(object sender, ExecutedRoutedEventArgs e)
	{
		OpenUrlHelper.OpenUrl(ConfigItems.HelpSupport);
	}

	private void OnHelpShowUserGuide(object sender, ExecutedRoutedEventArgs e)
	{
		OpenUrlHelper.OpenUrl(ConfigItems.UserGuideURL);
	}

	private void OnShowWhatsNewCommand(object sender, ExecutedRoutedEventArgs e)
	{
		ConfigDialogManager.ShowWhatsNewDialog();
	}

	private void CanShowWhatsNewCommand(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ConfigDialogManager.CanShowWhatsNewDialog(calledFromMenu: true);
	}

	private void OnShowFirmwareUpdater(object sender, ExecutedRoutedEventArgs e)
	{
		if (DeviceModel.RuntimeType == "NXT")
		{
			MessageDialog.ShowError(MessagesWarningsErrors.ToolNotSupportedOnNXT);
			return;
		}
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater.FirmwareUpdater content = new NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater.FirmwareUpdater(null);
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void CanShowFirmwareUpdater(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = DeviceModel.CanUpdateFirmware();
	}

	private void OnShowAbout(object sender, ExecutedRoutedEventArgs e)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		AboutControl content = new AboutControl();
		toolChildWindow.ShowAndInitWindow(content);
	}

	private void OnSelectLanguage(object sender, ExecutedRoutedEventArgs e)
	{
		PreferencesManager.LanguageToUseAtStartup = TagToLanguageAndCommandMap[((RibbonCommand)e.Command).LabelTitle].Item1;
		if (!X3Editor.LanguageString.Equals(PreferencesManager.LanguageToUseAtStartup, StringComparison.OrdinalIgnoreCase))
		{
			MessageDialog.ShowMessage(GeneralDialogs.LanguageChangeDialogText);
		}
	}

	private void OnCanSelectLanguage(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
		if (e.Parameter is CanExecuteParameter canExecuteParameter)
		{
			canExecuteParameter.IsChecked = TagToLanguageAndCommandMap[((RibbonCommand)e.Command).LabelTitle].Item1.Equals(PreferencesManager.LanguageToUseAtStartup, StringComparison.OrdinalIgnoreCase);
		}
	}

	private void OnNewProgrammingProject(object sender, ExecutedRoutedEventArgs e)
	{
		MultiProjectSupport.CreateNewProgrammingProject();
	}

	private void OnUpdateNewProgrammingProject(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void OnNewExperimentProject(object sender, ExecutedRoutedEventArgs e)
	{
		MultiProjectSupport.CreateNewDataloggingProject();
	}

	private void OnUpdateNewExperimentProject(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void OnCloseProject(object sender, ExecutedRoutedEventArgs e)
	{
		if (RootViewModel.RootViewSelectedTab.X3ProjectInstance != null)
		{
			MultiProjectSupport.CloseProject(RootViewModel.RootViewSelectedTab.X3ProjectInstance, SavePromptOption.Prompt, null);
		}
	}

	private void OnUpdateCloseProject(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = RootViewModel.RootViewSelectedTab.X3ProjectInstance != null;
	}

	private void OnOpenProject(object sender, ExecutedRoutedEventArgs e)
	{
		MultiProjectSupport.PromptAndOpenProject();
	}

	private void OnUpdateOpenProject(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private void OnExit(object sender, ExecutedRoutedEventArgs e)
	{
		MultiProjectSupport.DoShutdown();
	}

	private void OnUpdateExit(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = true;
	}

	private VIDocument GetActiveVIDocument()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual);
		if (editSite == null)
		{
			return null;
		}
		return editSite.UserInterface.ActiveDocument as VIDocument;
	}

	public void CanCutCopyPaste(CutCopyPasteEnum kind, object sender, CanExecuteRoutedEventArgs e, bool allowElsewhere)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		object focusedElement = FocusManager.GetFocusedElement();
		if (focusedElement == null && !allowElsewhere)
		{
			e.CanExecute = false;
		}
		else if (focusedElement is TextBlock)
		{
			e.CanExecute = kind != CutCopyPasteEnum.Paste;
		}
		else if (focusedElement is TextBox)
		{
			e.CanExecute = kind != CutCopyPasteEnum.Paste || !((TextBox)focusedElement).IsReadOnly;
		}
		else if (focusedElement is RichTextBlock)
		{
			e.CanExecute = kind != CutCopyPasteEnum.Paste;
		}
		else if (focusedElement is X3RichTextBox)
		{
			e.CanExecute = kind != CutCopyPasteEnum.Paste || !((RichTextBox)focusedElement).IsReadOnly;
		}
		else if (allowElsewhere && ModalToolChildWindowFocused)
		{
			e.CanExecute = false;
			X3Log.DebugLog.Assert(condition: false, "Unexpected CutCopyPaste while ToolChildWindowFocused");
		}
		else
		{
			if (!allowElsewhere)
			{
				return;
			}
			VIDocument activeVIDocument = GetActiveVIDocument();
			if (activeVIDocument != null)
			{
				switch (kind)
				{
				case CutCopyPasteEnum.Cut:
					activeVIDocument.CanCut(sender, e);
					break;
				case CutCopyPasteEnum.Copy:
					activeVIDocument.CanCopy(sender, e);
					break;
				case CutCopyPasteEnum.Paste:
					activeVIDocument.CanPaste(sender, e);
					break;
				}
			}
		}
	}

	public void OnCutCopyPaste(CutCopyPasteEnum kind, object sender, ExecutedRoutedEventArgs e, bool allowElsewhere)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		object focusedElement = FocusManager.GetFocusedElement();
		if (focusedElement == null && !allowElsewhere)
		{
			return;
		}
		if (focusedElement is TextBlock)
		{
			TextBlock val = (TextBlock)focusedElement;
			PlatformClipboard.SetText(val.Text);
		}
		else if (focusedElement is RichTextBlock)
		{
			RichTextBlock val2 = (RichTextBlock)focusedElement;
			PlatformClipboard.SetText(val2.SelectedText);
		}
		else if (focusedElement is TextBox)
		{
			TextBox val3 = (TextBox)focusedElement;
			TextEntryAdorner textEntryAdorner = null;
			if (VisualTreeWalker.GetParent((DependencyObject)(object)val3) != null)
			{
				textEntryAdorner = VisualTreeWalker.GetParent(VisualTreeWalker.GetParent((DependencyObject)(object)val3)) as TextEntryAdorner;
			}
			string selectedText = val3.SelectedText;
			switch (kind)
			{
			case CutCopyPasteEnum.Cut:
			case CutCopyPasteEnum.Copy:
				PlatformClipboard.SetText(selectedText);
				if (!val3.IsReadOnly && kind == CutCopyPasteEnum.Cut)
				{
					if (textEntryAdorner != null)
					{
						val3.SelectedText = string.Empty;
						int selectionStart2 = val3.SelectionStart;
						textEntryAdorner.Text = val3.Text;
						val3.SelectionStart = selectionStart2;
					}
					else
					{
						val3.SelectedText = string.Empty;
					}
				}
				break;
			case CutCopyPasteEnum.Paste:
				if (!val3.IsReadOnly)
				{
					if (textEntryAdorner != null)
					{
						val3.SelectedText = PlatformClipboard.GetText();
						int selectionStart = val3.SelectionStart;
						textEntryAdorner.Text = val3.Text;
						val3.SelectionStart = selectionStart;
					}
					else
					{
						val3.SelectedText = PlatformClipboard.GetText();
					}
				}
				break;
			}
		}
		else if (focusedElement is X3RichTextBox)
		{
			X3RichTextBox x3RichTextBox = (X3RichTextBox)focusedElement;
			switch (kind)
			{
			case CutCopyPasteEnum.Cut:
			case CutCopyPasteEnum.Copy:
				x3RichTextBox.CopyCut(kind == CutCopyPasteEnum.Cut);
				break;
			case CutCopyPasteEnum.Paste:
				x3RichTextBox.Paste();
				break;
			}
		}
		else if (allowElsewhere && ModalToolChildWindowFocused)
		{
			X3Log.DebugLog.Assert(condition: false, "Unexpected CutCopyPaste while ToolChildWindowFocused");
		}
		else
		{
			if (!allowElsewhere)
			{
				return;
			}
			VIDocument activeVIDocument = GetActiveVIDocument();
			if (activeVIDocument != null)
			{
				switch (kind)
				{
				case CutCopyPasteEnum.Cut:
					activeVIDocument.CutSelection();
					break;
				case CutCopyPasteEnum.Copy:
					activeVIDocument.CopySelection();
					break;
				case CutCopyPasteEnum.Paste:
					activeVIDocument.PasteSelection();
					break;
				}
			}
		}
	}

	private void OnCrashAppSilverlightUIThread(object sender, ExecutedRoutedEventArgs e)
	{
		Helpers.CrashNested(25, "This is a Silverlight UI Thread crash from the developer menu. It is not a real crash.");
	}

	private void OnCrashAppSilverlightOtherThread(object sender, ExecutedRoutedEventArgs e)
	{
		Thread thread = new Thread(() =>
		{
			Helpers.CrashNested(25, "This is a Silverlight Other Thread crash from the developer menu. It is not a real crash.");
		});
		thread.Name = "OnCrashAppSilverlightOtherThread";
		thread.Start();
	}

	private void OnCrashAppDesktopUIThread(object sender, ExecutedRoutedEventArgs e)
	{
		Client.IssueRequest(new AppShutdownRequest
		{
			CrashAppUIThread = true,
			CrashAppExceptionString = "This is a Desktop UI Thread crash from the developer menu. It is not a real crash."
		}, null);
	}

	private void OnCrashAppDesktopOtherThread(object sender, ExecutedRoutedEventArgs e)
	{
		Client.IssueRequest(new AppShutdownRequest
		{
			CrashAppOtherThread = true,
			CrashAppExceptionString = "This is a Desktop Other Thread crash from the developer menu. It is not a real crash."
		}, null);
	}

	private void OnMarkThisRunAsBad(object sender, ExecutedRoutedEventArgs e)
	{
		X3Log.DebugLog.ReportOnNextLaunch();
		MessageDialog.ShowMessage("This run of the application has been marked bad.");
	}

	private void OnTestAnything(object sender, ExecutedRoutedEventArgs e)
	{
		X3VIDocument x3VIDocument = RootViewModel.ActiveProject.Host.GetExportedValue<IUserInterface>().ActiveDocument as X3VIDocument;
		BlockDiagram blockDiagram = x3VIDocument.X3VIDiagramControl.BlockDiagram;
		ImportOnBrickProgramHelper.RetractAllWires(blockDiagram);
	}
}
