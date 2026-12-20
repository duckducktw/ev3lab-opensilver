using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.X3.ActivityEditor.Design.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.X3VI.Design.View.App;
using NationalInstruments.X3.X3VI.Design.View.Palette;

namespace NationalInstruments.X3.X3VI.Design.View.OverlayHelp;

public static class OverlayHelpCatalog
{
	public static Dictionary<int, OverlayHelpLayout> OverlayHelpDictionary = new Dictionary<int, OverlayHelpLayout>
	{
		{
			101,
			new OverlayHelpLayout(OverlayHelpLocation.Both, OverlayHelpArrowDirection.UpLeft, GetOverlayHelpLocalizedString("NewProject"), 105)
		},
		{
			201,
			new OverlayHelpLayout(OverlayHelpLocation.Lobby, OverlayHelpArrowDirection.DownLeft, GetOverlayHelpLocalizedString("LobbySearch"))
		},
		{
			301,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.UpLeft, GetOverlayHelpLocalizedString("EditorOpenLobby"), 105)
		},
		{
			302,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.UpRight, GetOverlayHelpLocalizedString("EditorMoveBlocks"), 90)
		},
		{
			303,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.UpLeft, GetOverlayHelpLocalizedString("EditorMoveCanvas"), 90)
		},
		{
			304,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.UpRight, GetOverlayHelpLocalizedString("EditorContentEditor"), 160)
		},
		{
			305,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.DownRight, GetOverlayHelpLocalizedString("EditorBlocks"))
		},
		{
			306,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.Down, GetOverlayHelpLocalizedString("EditorPalette"), 290)
		},
		{
			307,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.Down, GetOverlayHelpLocalizedString("EditorDownload"))
		},
		{
			308,
			new OverlayHelpLayout(OverlayHelpLocation.Editor, OverlayHelpArrowDirection.Right, GetOverlayHelpLocalizedString("EditorDownloadAndRun"))
		}
	};

	private static string GetOverlayHelpLocalizedString(string identifier)
	{
		return X3Localizer.GetString("OverlayHelp", identifier);
	}

	public static void AttachOverlayHelpToLobbyItems()
	{
		Image val = VisualTreeWalker.FindVisualChild<Image>((DependencyObject)(object)((IRootView)UIHelpers.RootVisual).RootView, (Func<Image, bool>)((Image a) => ((FrameworkElement)a).Name == "searchbtn"));
		if (val != null)
		{
			OverlayHelp.SetId((DependencyObject)(object)val, 201);
		}
	}

	public static void AttachOverlayHelpToEditorItems()
	{
		RootView rootView = ((IRootView)UIHelpers.RootVisual).RootView;
		ActivityToggleButton activityToggleButton = VisualTreeWalker.FindVisualChild<ActivityToggleButton>((DependencyObject)(object)rootView);
		if (activityToggleButton != null)
		{
			OverlayHelp.SetId((DependencyObject)(object)activityToggleButton, 304);
		}
		X3SelectedItemControl x3SelectedItemControl = VisualTreeWalker.FindVisualChild<X3SelectedItemControl>((DependencyObject)(object)rootView);
		if (x3SelectedItemControl != null)
		{
			OverlayHelp.SetId((DependencyObject)(object)x3SelectedItemControl, 305);
		}
	}
}
