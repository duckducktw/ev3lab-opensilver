using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

[Export(typeof(InternalGuidedHelpAPI))]
[Export(typeof(IGuidedHelpAPI))]
public class ActivityAPI : InternalGuidedHelpAPI
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public IMultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public IOpenUrlHelper OpenUrlHelper { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public override IMediaDictionary MediaDictionary => GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager)?.MediaDictionary;

	public override void JavascriptFunction(string p)
	{
		string[] array = p.SplitWithEscape(':', '\\');
		switch (array[0])
		{
		case "GoToProgram":
		{
			if (((IHaveGlassSheet)Application.Current.RootVisual).IsGlassShown)
			{
				MessageDialog.ShowError(MessagesWarningsErrors.ActivityActionPopupOpenError);
				break;
			}
			if (array.Length != 2)
			{
				Console.Error.WriteLine(string.Concat(GetType(), ".JavascriptFunction(): Incorrect Parameter Count:", array[0]));
				break;
			}
			GuidedHelpStateChangedEventArgs e = new GuidedHelpStateChangedEventArgs();
			e.Mode = CurrentMode;
			e.Size = CurrentGuidedHelpSize;
			e.Section = GuidedHelpSlideSection.Programming;
			e.Data = array[1];
			ChangeGuidedHelpState(e);
			break;
		}
		case "OpenPrograms":
		{
			if (((IHaveGlassSheet)Application.Current.RootVisual).IsGlassShown)
			{
				MessageDialog.ShowError(MessagesWarningsErrors.ActivityActionPopupOpenError);
				break;
			}
			if (array.Length != 2)
			{
				Console.Error.WriteLine(string.Concat(GetType(), ".JavascriptFunction(): Incorrect Parameter Count:", array[0]));
				break;
			}
			string[] array2 = array[1].SplitWithEscape(';', '\\');
			GuidedHelpStateChangedEventArgs e3 = null;
			for (int i = 0; i < array2.Length; i++)
			{
				if (!string.IsNullOrEmpty(array2[i]))
				{
					string data = (array2[i].EndsWith(".ev3p") ? array2[i] : (array2[i] + ".ev3p"));
					GuidedHelpStateChangedEventArgs e4 = new GuidedHelpStateChangedEventArgs();
					e4.Mode = CurrentMode;
					e4.Size = CurrentGuidedHelpSize;
					e4.Section = GuidedHelpSlideSection.Programming;
					e4.Data = data;
					if (i == 0)
					{
						e3 = e4;
					}
					ChangeGuidedHelpState(e4);
				}
			}
			if (e3 != null)
			{
				ChangeGuidedHelpState(e3);
			}
			break;
		}
		case "GoToExperiment":
			if (((IHaveGlassSheet)Application.Current.RootVisual).IsGlassShown)
			{
				MessageDialog.ShowError(MessagesWarningsErrors.ActivityActionPopupOpenError);
			}
			else if (array.Length != 2)
			{
				Console.Error.WriteLine(string.Concat(new object[5]
				{
					GetType(),
					".JavascriptFunction(string): Incorrect Parameter Count -- Function: ",
					array[0],
					":",
					(array.Length > 1) ? array[1] : " NO PARAMATERS"
				}));
			}
			else
			{
				GuidedHelpStateChangedEventArgs e5 = new GuidedHelpStateChangedEventArgs();
				e5.Mode = CurrentMode;
				e5.Size = CurrentGuidedHelpSize;
				e5.Section = GuidedHelpSlideSection.Datalogger;
				e5.Data = array[1];
				ChangeGuidedHelpState(e5);
			}
			break;
		case "NavigateActivity-GoToNextSlide":
		{
			NavigateGuidedHelpEventArgs e6 = new NavigateGuidedHelpEventArgs();
			e6.Action = NavigateGuidedHelpActions.GoToNextSlide;
			OnNavigateGuidedHelp(e6);
			break;
		}
		case "NavigateActivity-GoToPreviousSlide":
		{
			NavigateGuidedHelpEventArgs e7 = new NavigateGuidedHelpEventArgs();
			e7.Action = NavigateGuidedHelpActions.GoToPreviousSlide;
			OnNavigateGuidedHelp(e7);
			break;
		}
		case "NavigateActivity-GoToNamedSlide":
		{
			NavigateGuidedHelpEventArgs e2 = new NavigateGuidedHelpEventArgs();
			if (array.Length != 2)
			{
				Console.Error.WriteLine(string.Concat(new object[5]
				{
					GetType(),
					".JavascriptFunction(string): Incorrect Parameter Count -- Function: ",
					array[0],
					":",
					(array.Length > 1) ? array[1] : " NO PARAMATERS"
				}));
			}
			else
			{
				e2.Action = NavigateGuidedHelpActions.GoToNamedSlide;
				List<string> list = new List<string>();
				list.Add(array[1]);
				e2.Args = list;
				OnNavigateGuidedHelp(e2);
			}
			break;
		}
		case "OpenProjectTemplate":
			if (((IHaveGlassSheet)Application.Current.RootVisual).IsGlassShown)
			{
				MessageDialog.ShowError(MessagesWarningsErrors.OpenProjectWithDialogOpenError);
			}
			else if (array.Length != 2)
			{
				Console.Error.WriteLine(string.Concat(new object[5]
				{
					GetType(),
					".JavascriptFunction(string): Incorrect Parameter Count -- Function: ",
					array[0],
					":",
					(array.Length > 1) ? array[1] : " NO PARAMATERS"
				}));
			}
			else
			{
				string link = (Path.HasExtension(array[1]) ? array[1] : (array[1] + ".ev3"));
				MultiProjectSupport.OpenProjectTemplateLink(link, MultiProjectSupport.GetX3ProjectInstanceForHost(Host));
			}
			break;
		case "OpenWebsite":
			if (array.Length != 2)
			{
				Console.Error.WriteLine(string.Concat(GetType(), ".JavascriptFunction(): Incorrect Parameter Count:", array[0]));
				break;
			}
			try
			{
				string urlString = array[1];
				OpenUrlHelper.OpenUrl(urlString);
				break;
			}
			catch
			{
				break;
			}
		default:
			OnGuidedHelpJavascript(new GuidedHelpJavascriptEventArgs(array));
			break;
		}
	}
}
