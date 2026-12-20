using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Menu;

namespace NationalInstruments.X3.X3VI.Design;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class X3MenuDefinition : IPartImportsSatisfiedNotification
{
	private List<X3MenuItem> _topLevelMenus;

	private X3MenuItem _fileMenu;

	private X3MenuItem _editMenu;

	private X3MenuItem _toolsMenu;

	private Dictionary<string, string> _tagToLanguageMap = new Dictionary<string, string>();

	private X3MenuItem _helpMenu;

	private X3MenuItem _runMenu;

	private X3MenuItem _developerMenu;

	private X3MenuItem _resolutionMenu;

	private X3MenuItem _activitySigningMenu;

	[Import]
	public MenuManager MenuManager { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public RootMenuRibbonProvider RootMenuRibbonProvider { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<X3MenuItem> TopLevelMenus
	{
		get
		{
			if (_topLevelMenus == null)
			{
				_topLevelMenus = new List<X3MenuItem>();
				_topLevelMenus.Add(FileMenu);
				_topLevelMenus.Add(EditMenu);
				_topLevelMenus.Add(ToolsMenu);
				_topLevelMenus.Add(RunMenu);
				_topLevelMenus.Add(DeveloperMenu);
				_topLevelMenus.Add(ResolutionMenu);
				_topLevelMenus.Add(ActivitySigningMenu);
				_topLevelMenus.Add(HelpMenu);
				if (ConfigTokens.DeveloperMode)
				{
					RunMenu.IsHidden = false;
					DeveloperMenu.IsHidden = false;
					ResolutionMenu.IsHidden = false;
				}
				if (!string.IsNullOrEmpty(ConfigTokens.LEGOActivityPrivateKey))
				{
					ActivitySigningMenu.IsHidden = false;
				}
			}
			return _topLevelMenus;
		}
	}

	public X3MenuItem FileMenu
	{
		get
		{
			if (_fileMenu == null)
			{
				_fileMenu = CreateMenuItem(MenuStrings.HeaderFile, "{6F3D445F-8601-49E5-A404-5F97595468BB}", null, null);
				X3MenuItem x3MenuItem = CreateMenuItem(string.Empty, "{83F3F945-448B-4560-8079-5DE81B9E0E45}", NationalInstruments.X3.LauncherShared.Key.L);
				x3MenuItem.IsHidden = true;
				_fileMenu.AddItem(x3MenuItem);
				X3MenuItem x3MenuItem2 = CreateMenuItem(MenuStrings.FileNewProject, "{6C849363-5A24-403E-8798-479AA9F189A7}", null, null);
				if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
				{
					x3MenuItem2.AddItem(CreateMenuItem(MenuStrings.FileNewProgrammingProject, "{03F720E2-9761-4C24-B968-DD561D7B45B8}", null, null));
					x3MenuItem2.AddItem(CreateMenuItem(MenuStrings.FileNewExperimentProject, "{3A89EC6B-6B71-48EB-A726-E5953B4299AA}", null, null));
				}
				_fileMenu.AddItem(x3MenuItem2);
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.FileNewProgram, "{002911B7-B6F6-41D5-9B8B-95EB2FCF02DD}", NationalInstruments.X3.LauncherShared.Key.N));
				if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
				{
					_fileMenu.AddItem(CreateMenuItem(MenuStrings.FileNewExperiment, "{6FBC2EE4-E272-4145-8BA8-E0DBF082F7B0}", NationalInstruments.X3.LauncherShared.Key.E));
				}
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.FileOpenProject, "{46C92704-A933-4B17-A91E-1BB39CDF1F89}", NationalInstruments.X3.LauncherShared.Key.O));
				_fileMenu.AddItem(CreateSeparator());
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.CloseDocument, "{9CB0414F-AC8F-4BB7-B865-5536A8764A1E}", new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.W, NationalInstruments.X3.LauncherShared.ModifierKeys.Control), new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.W, NationalInstruments.X3.LauncherShared.ModifierKeys.Command)));
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.FileCloseProject, "{A2F4D230-9A08-4B60-989E-5FB7BE8BBA11}", new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.W, NationalInstruments.X3.LauncherShared.ModifierKeys.Control | NationalInstruments.X3.LauncherShared.ModifierKeys.Shift), new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.W, NationalInstruments.X3.LauncherShared.ModifierKeys.Shift | NationalInstruments.X3.LauncherShared.ModifierKeys.Command)));
				_fileMenu.AddItem(CreateSeparator());
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.FileSaveProject, "{2B200AB9-8D78-460C-892F-FD8711D1F153}", NationalInstruments.X3.LauncherShared.Key.S));
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.FileSaveProjectAs, "{A84346BF-FBBF-4679-BA8B-A84DECAD088C}", new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.S, NationalInstruments.X3.LauncherShared.ModifierKeys.Control | NationalInstruments.X3.LauncherShared.ModifierKeys.Shift), new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.S, NationalInstruments.X3.LauncherShared.ModifierKeys.Shift | NationalInstruments.X3.LauncherShared.ModifierKeys.Command)));
				_fileMenu.AddItem(CreateSeparator());
				_fileMenu.AddItem(CreateMenuItem(MenuStrings.FilePrint, "{6A96A53C-E775-4FFC-B4CA-2298757407DB}", NationalInstruments.X3.LauncherShared.Key.P));
				_fileMenu.AddItem(CreateWindowsSeparator());
				_fileMenu.AddItem(CreateWindowsMenuItem(MenuStrings.FileExit, "{7782CFE5-BAAE-41CC-B139-B8A8F777C541}", new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.Q, NationalInstruments.X3.LauncherShared.ModifierKeys.Control)));
			}
			return _fileMenu;
		}
	}

	public X3MenuItem EditMenu
	{
		get
		{
			if (_editMenu == null)
			{
				_editMenu = CreateMenuItem(MenuStrings.HeaderEdit, "{1E93873E-F8A2-4AE6-9959-F44BA833D091}", null, null);
				_editMenu.AddItem(CreateMenuItem(MenuStrings.EditUndo, "{3EDAE0B3-4D1F-4E7B-8F80-B6FF46C58E7D}", NationalInstruments.X3.LauncherShared.Key.Z));
				_editMenu.AddItem(CreateMenuItem(MenuStrings.EditRedo, "{9FFF49E7-424C-4F1E-8CD4-C3114BB91579}", NationalInstruments.X3.LauncherShared.Key.Y));
				_editMenu.AddItem(CreateSeparator());
				_editMenu.AddItem(CreateMenuItem(MenuStrings.EditCut, "{249F8F61-F90B-41E3-A180-93A5BDE841E3}", NationalInstruments.X3.LauncherShared.Key.X));
				_editMenu.AddItem(CreateMenuItem(MenuStrings.EditCopy, "{FBD8E98F-2975-4ADC-8F39-A1E7591C0E51}", NationalInstruments.X3.LauncherShared.Key.C));
				_editMenu.AddItem(CreateMenuItem(MenuStrings.EditPaste, "{25508119-12D8-4978-806C-3C7E1E0D90B8}", NationalInstruments.X3.LauncherShared.Key.V));
				X3MenuItem x3MenuItem = CreateMenuItem(MenuStrings.EditLanguages, "{E7BEFA96-E8A9-45DD-AC61-16F65A18C60B}", null, null);
				_editMenu.AddItem(x3MenuItem);
				foreach (KeyValuePair<string, Tuple<string, ICommand>> item in RootMenuRibbonProvider.TagToLanguageAndCommandMap)
				{
					CultureInfo cultureInfo = new CultureInfo(item.Value.Item1);
					string nativeName = cultureInfo.NativeName;
					nativeName = nativeName.Substring(0, 1).ToUpper(cultureInfo) + nativeName.Substring(1);
					X3MenuItem x3MenuItem2 = CreateMenuItem(nativeName, item.Key, null, null);
					x3MenuItem2.LanguageOverrideString = item.Value.Item1;
					x3MenuItem.AddItem(x3MenuItem2);
				}
			}
			return _editMenu;
		}
	}

	public X3MenuItem ToolsMenu
	{
		get
		{
			if (_toolsMenu == null)
			{
				_toolsMenu = CreateMenuItem(MenuStrings.HeaderTools, "{BD247332-FAC1-47C9-A60D-FB6440F2F840}", null, null);
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsSoundEditor, "{4EAB387F-149A-446B-8B4E-FF396B2FC636}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsImageEditor, "{FDEEBAAC-B995-449B-BD75-1330E00C39DA}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsMyBlockBuilder, "{27EAF2B0-9A5E-4D6A-A1C8-C827247CFDF4}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsFirmwareUpdate, "{B99ED6C3-5A2D-4FE1-9F30-C2538E4DD122}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsWirelessSetup, "{9DD00CBC-A126-406A-82C2-4E05DF6E960A}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsBlockImportExportWizard, "{8283359C-3D10-4289-BC30-C776AD1B5C11}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsDownloadAsApp, "{41C83092-B7D2-4E29-931C-F511311FEF85}", null, null));
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsMemoryBrowser, "{6F8405D2-360F-4B4E-8A17-32F0EAB9AC26}", NationalInstruments.X3.LauncherShared.Key.I));
				if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
				{
					_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsDataLogFileManager, "{39F7D834-4F44-4FB9-AC00-406710C9A483}", NationalInstruments.X3.LauncherShared.Key.U));
					_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsRemoveValuesFromDataset, "{12D8F471-15D0-4720-85CB-3797941EC19D}", null, null));
					_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsCreateDataLoggingProgram, "{ADF9303A-C8EA-4F5D-884C-BE9C7DC76A05}", null, null));
					_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsEditDatasets, "{E9C92165-7BB3-48E4-BA22-6593F4EB13F8}", null, null));
				}
				_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsImportOnBrickProgram, "{EFD2584E-536D-4ED8-8F7D-5ADDA6021657}", null, null));
				if (ConfigTokens.EducationVersion)
				{
					_toolsMenu.AddItem(CreateMenuItem(MenuStrings.ToolsPresentPortView, "{B1D7AA29-5917-4DD2-A59F-9EFB43C5DEAC}", null, null));
				}
			}
			return _toolsMenu;
		}
	}

	public X3MenuItem HelpMenu
	{
		get
		{
			if (_helpMenu == null)
			{
				_helpMenu = CreateMenuItem(MenuStrings.HeaderHelp, "{714880E7-D9B8-4B03-9BB6-686FDFE903C7}", null, null);
				_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpShowContextHelp, "{B0D12CE9-EC85-46B9-8E69-5FBD264B1180}", new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.H, NationalInstruments.X3.LauncherShared.ModifierKeys.Control), new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.H, NationalInstruments.X3.LauncherShared.ModifierKeys.Control | NationalInstruments.X3.LauncherShared.ModifierKeys.Command)));
				if (ConfigTokens.EducationVersion)
				{
					_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpShowUserGuide, "{FE271F24-88D0-4997-B1D2-6DA8755B4D65}", null, null));
				}
				_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpContents, "{4ED1AB6D-E1A0-4681-8121-538B43DE2132}", new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.F1), new X3ShortcutKey(NationalInstruments.X3.LauncherShared.Key.QuestionMark, NationalInstruments.X3.LauncherShared.ModifierKeys.Alt | NationalInstruments.X3.LauncherShared.ModifierKeys.Command)));
				if (ConfigTokens.EducationVersion)
				{
					_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpShowOverlayHelp, "{C8D66B8E-12F5-4693-8C61-E743F8600749}", null, null));
					_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpSupport, "{C8918044-82B9-4F5C-858F-5F6DC9751017}", null, null));
				}
				_helpMenu.AddItem(CreateMenuItem(WhatsNewDialog.WhatsNewMenuItem, "{69AB772C-3BA5-423A-947D-87859DA0DAF1}", null, null));
				_helpMenu.AddItem(CreateSeparator());
				_helpMenu.AddItem(CreateMenuItem(OnePointOneDictionary.HelpPrivacyAndCookiePolicy, "{07689140-4779-4237-A439-F7AA91D8EFD3}", null, null));
				_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpSoftwareUpdate, "{CA8A1AE1-0A18-4825-B355-293A87D804BA}", null, null));
				if (!ConfigTokens.EducationVersion)
				{
					_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpGiveFeedback, "{226EB930-5B2A-4785-8DD6-16CDC220E983}", null, null));
				}
				_helpMenu.AddItem(CreateSeparator());
				_helpMenu.AddItem(CreateMenuItem(MenuStrings.HelpAbout, "{BA0CEDD8-8BE6-4992-8B32-149BE6CB82BC}", null, null));
			}
			return _helpMenu;
		}
	}

	public X3MenuItem RunMenu
	{
		get
		{
			if (_runMenu == null)
			{
				_runMenu = CreateMenuItem("_Run", "{3A46F13C-BAF5-4EF8-8898-AEE1F77FA22A}", null, null);
				_runMenu.IsHidden = true;
				_runMenu.AddItem(CreateMenuItem("Run Panel", "{F0591E92-B001-4B98-8606-2DF148113394}", null, null));
				_runMenu.AddItem(CreateMenuItem("Stop Panel", "{CBB790AF-B392-4042-BDE9-2F27867FF8C0}", null, null));
			}
			return _runMenu;
		}
	}

	public X3MenuItem DeveloperMenu
	{
		get
		{
			if (_developerMenu == null)
			{
				_developerMenu = CreateMenuItem("_Developer", "{5B07C43F-20CC-4076-8825-30BB827325EB}", null, null);
				_developerMenu.IsHidden = true;
				_developerMenu.AddItem(CreateMenuItem("Run Compiler Tests", "{0762EBDA-8F5F-4A19-AF03-10FA1F9D566D}", null, null));
				_developerMenu.AddItem(CreateMenuItem("New Developer Project", "{0B926AD7-99DE-4786-86B7-D14FFA8EA0E7}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Show Ribbon", "{FECA2B7F-D887-495A-9306-FE99CAE20B6D}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Hide Ribbon", "{11CA58EF-ADC6-4BF4-AB99-AA306D895A7D}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Import LV Palette", "{CB483191-B842-43D5-8DB9-55D54DB7A921}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Import Palette X3", "{E9E1B0CC-340F-4D80-81B8-5196398882AA}", null, null));
				_developerMenu.AddItem(CreateSeparator());
				_developerMenu.AddItem(CreateMenuItem("View activity as Teacher", "{F9E41EE3-175F-434D-B88C-F634F1FEAD7B}", null, null));
				_developerMenu.AddItem(CreateMenuItem("View activity as Student", "{0D1A07E1-5837-4DCC-AF28-D28BDD8F4128}", null, null));
				_developerMenu.AddItem(CreateSeparator());
				_developerMenu.AddItem(CreateMenuItem("Teacher Version", "{7B11DFFD-689D-4699-BA19-68DF9B91D97A}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Student Version", "{B074D8D1-92A7-4EDB-AF15-64017C79A360}", null, null));
				_developerMenu.AddItem(CreateSeparator());
				_developerMenu.AddItem(CreateMenuItem("Education Version", "{539F8E81-B77D-48D3-AB1C-72B1BA359146}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Retail Version", "{F5D70031-14B5-4D2B-BB10-472C6A517FF4}", null, null));
				_developerMenu.AddItem(CreateSeparator());
				_developerMenu.AddItem(CreateMenuItem("Show Dialog", "{32B96DED-2D40-4AF4-B0A5-0B9D8D884605}", null, null));
				_developerMenu.AddItem(CreateSeparator());
				_developerMenu.AddItem(CreateMenuItem("New VI", "{C4C43CFA-D7DA-4CA5-9BCF-FD0E567934FE}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Save", "{4D35469F-E205-4682-8498-75E73CEB329E}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Save As...", "{F47B9574-1691-49AA-BF17-B12FC4B3BB64}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Save All", "{B5F11ADE-8F71-48ED-8884-03FBE7C93818}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Import...", "{78D6BA59-E950-44FA-9007-1A38F57A8221}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Export...", "{F212D085-53E5-4F66-9C22-DF034BD9553F}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Options...", "{5A383F61-8ECC-44D6-9DFF-ACCDE5CF4ED3}", null, null));
				_developerMenu.AddItem(CreateSeparator());
				_developerMenu.AddItem(CreateMenuItem("RXE Viewer", "{9C0ACC59-24D8-49A1-ACF0-ECD3B8D08C80}", null, null));
				_developerMenu.AddItem(CreateMenuItem("PBrick Viewer", "{5470EF57-4938-4B0B-8F06-16B241A3C2AB}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Project", "{52CEFB8B-DA69-4B1F-B2B0-40565E1910A9}", null, null));
				_developerMenu.AddItem(CreateMenuItem("VI Data", "{4DC66FB8-E638-4A9F-9066-8B2613E45707}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Palette", "{D5B1B826-E75C-402E-9C5C-BCAF7F89C411}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Errors & Warnings", "{0AA1FC90-DBCB-40E7-8A37-B5634A927750}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Output", "{5D4EF437-E162-47D7-94B8-48D32C0FECFB}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Properties", "{40134FEC-0E2A-4313-9A81-B4C7AA8EA2CC}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Crash SL UI Thread", "{115AB4FD-39B2-4C7C-932A-48D97C7F23CA}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Crash SL Other Thread", "{E80F57C9-830F-4B67-B89E-90649A7820B2}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Crash Desktop UI Thread", "{F11F0583-FF2B-438F-AC21-D1B7BC0C98B1}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Crash Desktop Other Thread", "{2F56C74C-7F8F-414C-BD79-CE8ECC1FD41E}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Mark this run as bad", "{DBE355AC-A781-4508-A54B-7E2B40470F79}", null, null));
				_developerMenu.AddItem(CreateMenuItem("Test Anything", "{3F958F98-D7D2-454B-83AB-4EB07BFFAA2F}", null, null));
			}
			return _developerMenu;
		}
	}

	public X3MenuItem ResolutionMenu
	{
		get
		{
			if (_resolutionMenu == null)
			{
				_resolutionMenu = CreateMenuItem("Resolution", "{EA5A1E94-1EBC-4511-8240-923401E27824}", null, null);
				_resolutionMenu.IsHidden = true;
				_resolutionMenu.AddItem(CreateMenuItem("1024x600-40", "{C17339C9-EBF2-4B5C-9682-256ABB6772C0}", null, null));
				_resolutionMenu.AddItem(CreateMenuItem("1024x768-40", "{45B705AB-CF4E-41C8-90A6-458856CA346A}", null, null));
				_resolutionMenu.AddItem(CreateMenuItem("1280x960-40", "{9700CA06-D974-470B-9BF0-CCF9EF45F5C1}", null, null));
			}
			return _resolutionMenu;
		}
	}

	public X3MenuItem ActivitySigningMenu
	{
		get
		{
			if (_activitySigningMenu == null)
			{
				_activitySigningMenu = CreateMenuItem("Activity Signing", "{00325BF7-E577-4F91-AADC-7C121E443AF4}", null, null);
				_activitySigningMenu.IsHidden = true;
				_activitySigningMenu.AddItem(CreateMenuItem("Sign Current Slide", "{E709E89E-5659-4685-948F-E1F3284D07C7}", null, null));
				_activitySigningMenu.AddItem(CreateMenuItem("Sign All Slides", "{F8F6F86F-2732-4A88-BC13-AD1C4D2C4CD2}", null, null));
				_activitySigningMenu.AddItem(CreateMenuItem("Remove Current Signature", "{A0B4A4BD-14E2-4B2D-B7BB-9D95D3EB1ED6}", null, null));
				_activitySigningMenu.AddItem(CreateMenuItem("Remove All Signatures", "{C5CB3A39-260B-4A31-8BB5-CF8422095025}", null, null));
			}
			return _activitySigningMenu;
		}
	}

	public void OnImportsSatisfied()
	{
		if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
		{
			MenuManager.AddCommand("{03F720E2-9761-4C24-B968-DD561D7B45B8}", RootMenuRibbonProvider.NewProgrammingProjectCommand);
			MenuManager.AddCommand("{3A89EC6B-6B71-48EB-A726-E5953B4299AA}", RootMenuRibbonProvider.NewExperimentProjectCommand);
		}
		else
		{
			MenuManager.AddCommand("{6C849363-5A24-403E-8798-479AA9F189A7}", RootMenuRibbonProvider.NewProgrammingProjectCommand);
		}
		MenuManager.AddCommand("{002911B7-B6F6-41D5-9B8B-95EB2FCF02DD}", MenuRibbonProvider.NewProgramCommand);
		if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
		{
			MenuManager.AddCommand("{6FBC2EE4-E272-4145-8BA8-E0DBF082F7B0}", MenuRibbonProvider.NewExperimentCommand);
		}
		MenuManager.AddCommand("{46C92704-A933-4B17-A91E-1BB39CDF1F89}", RootMenuRibbonProvider.OpenProjectCommand);
		MenuManager.AddCommand("{A2F4D230-9A08-4B60-989E-5FB7BE8BBA11}", RootMenuRibbonProvider.CloseProjectCommand);
		MenuManager.AddCommand("{9CB0414F-AC8F-4BB7-B865-5536A8764A1E}", ShellCommands.Close);
		MenuManager.AddCommand("{2B200AB9-8D78-460C-892F-FD8711D1F153}", MenuRibbonProvider.SaveProjectToZipCommand);
		MenuManager.AddCommand("{A84346BF-FBBF-4679-BA8B-A84DECAD088C}", MenuRibbonProvider.SaveProjectAsToZipCommand);
		MenuManager.AddCommand("{6A96A53C-E775-4FFC-B4CA-2298757407DB}", MenuRibbonProvider.PrintDiagramCommand);
		MenuManager.AddCommand("{7782CFE5-BAAE-41CC-B139-B8A8F777C541}", RootMenuRibbonProvider.ExitCommand);
		MenuManager.AddCommand("{3EDAE0B3-4D1F-4E7B-8F80-B6FF46C58E7D}", DocumentCommands.Undo);
		MenuManager.AddCommand("{9FFF49E7-424C-4F1E-8CD4-C3114BB91579}", DocumentCommands.Redo);
		MenuManager.AddCommand("{249F8F61-F90B-41E3-A180-93A5BDE841E3}", RootMenuRibbonProvider.Cut);
		MenuManager.AddCommand("{FBD8E98F-2975-4ADC-8F39-A1E7591C0E51}", RootMenuRibbonProvider.Copy);
		MenuManager.AddCommand("{25508119-12D8-4978-806C-3C7E1E0D90B8}", RootMenuRibbonProvider.Paste);
		MenuManager.AddCommand("{4EAB387F-149A-446B-8B4E-FF396B2FC636}", MenuRibbonProvider.OpenSoundEditor);
		MenuManager.AddCommand("{FDEEBAAC-B995-449B-BD75-1330E00C39DA}", MenuRibbonProvider.OpenImageEditor);
		MenuManager.AddCommand("{27EAF2B0-9A5E-4D6A-A1C8-C827247CFDF4}", MenuRibbonProvider.CreateSubVIFromSelectionCommand);
		MenuManager.AddCommand("{B99ED6C3-5A2D-4FE1-9F30-C2538E4DD122}", RootMenuRibbonProvider.ShowFirmwareUpdaterCommand);
		MenuManager.AddCommand("{6F8405D2-360F-4B4E-8A17-32F0EAB9AC26}", MenuRibbonProvider.ShowMemoryBrowserCommand);
		MenuManager.AddCommand("{41C83092-B7D2-4E29-931C-F511311FEF85}", MenuRibbonProvider.DownloadAsAppCommand);
		if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
		{
			MenuManager.AddCommand("{39F7D834-4F44-4FB9-AC00-406710C9A483}", MenuRibbonProvider.ShowDataLogFileManager);
		}
		MenuManager.AddCommand("{9DD00CBC-A126-406A-82C2-4E05DF6E960A}", MenuRibbonProvider.ShowWirelessSetup);
		MenuManager.AddCommand("{8283359C-3D10-4289-BC30-C776AD1B5C11}", MenuRibbonProvider.ShowBlockImportExportWizard);
		MenuManager.AddCommand("{EFD2584E-536D-4ED8-8F7D-5ADDA6021657}", MenuRibbonProvider.ImportOnBrickProgramCommand);
		if (ConfigTokens.EducationVersion && ConfigTokens.DataloggingVersion)
		{
			MenuManager.AddCommand("{E9C92165-7BB3-48E4-BA22-6593F4EB13F8}", MenuRibbonProvider.ExportDataSet);
			MenuManager.AddCommand("{ADF9303A-C8EA-4F5D-884C-BE9C7DC76A05}", MenuRibbonProvider.CreateDataLoggingProgram);
			MenuManager.AddCommand("{12D8F471-15D0-4720-85CB-3797941EC19D}", MenuRibbonProvider.RemoveValuesFromDataset);
		}
		foreach (KeyValuePair<string, Tuple<string, ICommand>> item in RootMenuRibbonProvider.TagToLanguageAndCommandMap)
		{
			MenuManager.AddCommand(item.Key, item.Value.Item2);
		}
		if (ConfigTokens.EducationVersion)
		{
			MenuManager.AddCommand("{B1D7AA29-5917-4DD2-A59F-9EFB43C5DEAC}", MenuRibbonProvider.PresentPortView);
		}
		MenuManager.AddCommand("{B0D12CE9-EC85-46B9-8E69-5FBD264B1180}", RootMenuRibbonProvider.ShowContextHelp);
		MenuManager.AddCommand("{4ED1AB6D-E1A0-4681-8121-538B43DE2132}", RootMenuRibbonProvider.HelpContentsCommand);
		if (ConfigTokens.EducationVersion)
		{
			MenuManager.AddCommand("{C8D66B8E-12F5-4693-8C61-E743F8600749}", RootMenuRibbonProvider.ShowOverlayHelp);
			MenuManager.AddCommand("{C8918044-82B9-4F5C-858F-5F6DC9751017}", RootMenuRibbonProvider.HelpSupportCommand);
			MenuManager.AddCommand("{FE271F24-88D0-4997-B1D2-6DA8755B4D65}", RootMenuRibbonProvider.HelpShowUserGuideCommand);
		}
		MenuManager.AddCommand("{69AB772C-3BA5-423A-947D-87859DA0DAF1}", RootMenuRibbonProvider.WhatsNewCommand);
		MenuManager.AddCommand("{07689140-4779-4237-A439-F7AA91D8EFD3}", RootMenuRibbonProvider.OpenLinkPrivacyAndCookiePolicy);
		MenuManager.AddCommand("{CA8A1AE1-0A18-4825-B355-293A87D804BA}", RootMenuRibbonProvider.CheckForSoftwareUpdate);
		MenuManager.AddCommand("{226EB930-5B2A-4785-8DD6-16CDC220E983}", RootMenuRibbonProvider.GiveFeedbackCommand);
		MenuManager.AddCommand("{BA0CEDD8-8BE6-4992-8B32-149BE6CB82BC}", RootMenuRibbonProvider.ShowAbout);
		if (ConfigTokens.DeveloperMode)
		{
			MenuManager.AddCommand("{F0591E92-B001-4B98-8606-2DF148113394}", VIDocument.RunCommand);
			MenuManager.AddCommand("{CBB790AF-B392-4042-BDE9-2F27867FF8C0}", VIDocument.AbortCommand);
			MenuManager.AddCommand("{0762EBDA-8F5F-4A19-AF03-10FA1F9D566D}", MenuRibbonProvider.RunAutomatedCompilerTestsCommand);
			MenuManager.AddCommand("{0B926AD7-99DE-4786-86B7-D14FFA8EA0E7}", MenuRibbonProvider.NewDeveloperProjectCommand);
			MenuManager.AddCommand("{FECA2B7F-D887-495A-9306-FE99CAE20B6D}", MenuRibbonProvider.ShowRibbonCommand);
			MenuManager.AddCommand("{11CA58EF-ADC6-4BF4-AB99-AA306D895A7D}", MenuRibbonProvider.HideRibbonCommand);
			MenuManager.AddCommand("{CB483191-B842-43D5-8DB9-55D54DB7A921}", MenuRibbonProvider.ImportLVPaletteCommand);
			MenuManager.AddCommand("{E9E1B0CC-340F-4D80-81B8-5196398882AA}", MenuRibbonProvider.ImportPaletteX3Command);
			MenuManager.AddCommand("{F9E41EE3-175F-434D-B88C-F634F1FEAD7B}", MenuRibbonProvider.ViewCurrentActivityAsTeacherCommand);
			MenuManager.AddCommand("{0D1A07E1-5837-4DCC-AF28-D28BDD8F4128}", MenuRibbonProvider.ViewCurrentActivityAsStudentCommand);
			MenuManager.AddCommand("{32B96DED-2D40-4AF4-B0A5-0B9D8D884605}", RootMenuRibbonProvider.ShowDialogCommand);
			MenuManager.AddCommand("{539F8E81-B77D-48D3-AB1C-72B1BA359146}", RootMenuRibbonProvider.SetToEducationVersionCommand);
			MenuManager.AddCommand("{F5D70031-14B5-4D2B-BB10-472C6A517FF4}", RootMenuRibbonProvider.SetToRetailVersionCommand);
			MenuManager.AddCommand("{7B11DFFD-689D-4699-BA19-68DF9B91D97A}", RootMenuRibbonProvider.SetToTeacherVersionCommand);
			MenuManager.AddCommand("{B074D8D1-92A7-4EDB-AF15-64017C79A360}", RootMenuRibbonProvider.SetToStudentVersionCommand);
			MenuManager.AddCommand("{1CF708E2-5864-47E5-BDB9-81E975F4F869}", ShellCommands.ExportProject);
			MenuManager.AddCommand("{C4C43CFA-D7DA-4CA5-9BCF-FD0E567934FE}", MenuRibbonProvider.NewVICommand);
			MenuManager.AddCommand("{4D35469F-E205-4682-8498-75E73CEB329E}", DocumentCommands.SaveDocument);
			MenuManager.AddCommand("{F47B9574-1691-49AA-BF17-B12FC4B3BB64}", DocumentCommands.SaveAs);
			MenuManager.AddCommand("{B5F11ADE-8F71-48ED-8884-03FBE7C93818}", ShellCommands.SaveAll);
			MenuManager.AddCommand("{78D6BA59-E950-44FA-9007-1A38F57A8221}", ShellCommands.ImportDocument);
			MenuManager.AddCommand("{F212D085-53E5-4F66-9C22-DF034BD9553F}", DocumentCommands.ExportDocument);
			MenuManager.AddCommand("{5A383F61-8ECC-44D6-9DFF-ACCDE5CF4ED3}", ShellCommands.Options);
			MenuManager.AddCommand("{B39099DC-8ECB-4515-A5B1-E2C4A55803F0}", ShellCommands.OpenProject);
			MenuManager.AddCommand("{41B69B18-671B-4CB9-81C9-4C3E375FE654}", ShellCommands.SaveProject);
			MenuManager.AddCommand("{B0CBF779-ABD5-47CA-BBA4-6CFF73098A6C}", ShellCommands.SaveProjectAs);
			MenuManager.AddCommand("{D3BEC106-359C-45A3-9B4B-F393CD920456}", ShellCommands.CloseProject);
			MenuManager.AddCommand("{5D69C1C0-2EF4-40BA-A5CB-CA7A4D9F7463}", ShellCommands.ManageProjects);
			MenuManager.AddCommand("{4F4974EE-C3C5-4A1B-ACA3-EC2033C0210B}", MenuRibbonProvider.InstallLocallyCommand);
			MenuManager.AddCommand("{9C0ACC59-24D8-49A1-ACF0-ECD3B8D08C80}", MenuRibbonProvider.ShowRXEViewerCommand);
			MenuManager.AddCommand("{5470EF57-4938-4B0B-8F06-16B241A3C2AB}", MenuRibbonProvider.ShowPBrickViewerCommand);
			MenuManager.AddCommand("{52CEFB8B-DA69-4B1F-B2B0-40565E1910A9}", MenuRibbonProvider.ShowProjectWindowCommand);
			MenuManager.AddCommand("{4DC66FB8-E638-4A9F-9066-8B2613E45707}", MenuRibbonProvider.ShowVIDataWindowCommand);
			MenuManager.AddCommand("{D5B1B826-E75C-402E-9C5C-BCAF7F89C411}", MenuRibbonProvider.ShowPaletteWindowCommand);
			MenuManager.AddCommand("{0AA1FC90-DBCB-40E7-8A37-B5634A927750}", MenuRibbonProvider.ShowErrorsAndWarningsWindowCommand);
			MenuManager.AddCommand("{5D4EF437-E162-47D7-94B8-48D32C0FECFB}", MenuRibbonProvider.ShowOutputWindowCommand);
			MenuManager.AddCommand("{40134FEC-0E2A-4313-9A81-B4C7AA8EA2CC}", MenuRibbonProvider.ShowPropertiesWindowCommand);
			MenuManager.AddCommand("{115AB4FD-39B2-4C7C-932A-48D97C7F23CA}", RootMenuRibbonProvider.CrashAppSilverlightUIThreadCommand);
			MenuManager.AddCommand("{E80F57C9-830F-4B67-B89E-90649A7820B2}", RootMenuRibbonProvider.CrashAppSilverlightOtherThreadCommand);
			MenuManager.AddCommand("{F11F0583-FF2B-438F-AC21-D1B7BC0C98B1}", RootMenuRibbonProvider.CrashAppDesktopUIThreadCommand);
			MenuManager.AddCommand("{2F56C74C-7F8F-414C-BD79-CE8ECC1FD41E}", RootMenuRibbonProvider.CrashAppDesktopOtherThreadCommand);
			MenuManager.AddCommand("{DBE355AC-A781-4508-A54B-7E2B40470F79}", RootMenuRibbonProvider.MarkThisRunAsBadCommand);
			MenuManager.AddCommand("{3F958F98-D7D2-454B-83AB-4EB07BFFAA2F}", RootMenuRibbonProvider.TestAnythingCommand);
			MenuManager.AddCommand("{C17339C9-EBF2-4B5C-9682-256ABB6772C0}", MenuRibbonProvider.SetResolutionTo1024x600);
			MenuManager.AddCommand("{45B705AB-CF4E-41C8-90A6-458856CA346A}", MenuRibbonProvider.SetResolutionTo1024x768);
			MenuManager.AddCommand("{9700CA06-D974-470B-9BF0-CCF9EF45F5C1}", MenuRibbonProvider.SetResolutionTo1280x960);
		}
		if (!string.IsNullOrEmpty(ConfigTokens.LEGOActivityPrivateKey))
		{
			MenuManager.AddCommand("{E709E89E-5659-4685-948F-E1F3284D07C7}", MenuRibbonProvider.SignCurrentSlideCommand);
			MenuManager.AddCommand("{F8F6F86F-2732-4A88-BC13-AD1C4D2C4CD2}", MenuRibbonProvider.SignAllSlidesCommand);
			MenuManager.AddCommand("{A0B4A4BD-14E2-4B2D-B7BB-9D95D3EB1ED6}", MenuRibbonProvider.RemoveCurrentSignatureCommand);
			MenuManager.AddCommand("{C5CB3A39-260B-4A31-8BB5-CF8422095025}", MenuRibbonProvider.RemoveAllSignatures);
		}
	}

	private static X3MenuItem CreateWindowsMenuItem(string header, string tag, X3ShortcutKey shortcut)
	{
		X3MenuItem x3MenuItem = CreateMenuItem(header, tag, shortcut, null);
		x3MenuItem.IsWindowsOnly = true;
		return x3MenuItem;
	}

	private static X3MenuItem CreateMenuItem(string header, string tag, NationalInstruments.X3.LauncherShared.Key key)
	{
		return CreateMenuItem(header, tag, new X3ShortcutKey(key, NationalInstruments.X3.LauncherShared.ModifierKeys.Control), new X3ShortcutKey(key, NationalInstruments.X3.LauncherShared.ModifierKeys.Command));
	}

	private static X3MenuItem CreateMenuItem(string header, string tag, X3ShortcutKey windowsShortcut, X3ShortcutKey macShortcut)
	{
		return new X3MenuItem(header, tag, windowsShortcut, macShortcut);
	}

	private static X3MenuItem CreateWindowsSeparator()
	{
		X3MenuItem x3MenuItem = CreateSeparator();
		x3MenuItem.IsWindowsOnly = true;
		return x3MenuItem;
	}

	private static X3MenuItem CreateSeparator()
	{
		return new X3MenuItem("--", "{1AF63942-536A-4F89-AC8D-69BC803EB302}");
	}
}
