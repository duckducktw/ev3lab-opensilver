using System;
using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.ProjectOrigin;

[Export(typeof(RelativePathSupport))]
[Export(typeof(IRelativePathSupport))]
public class RelativePathSupport : RelativePathSupportBase, IRelativePathSupport
{
	[Import]
	public ProjectOriginProvider ProjectOriginProvider { get; set; }

	public string AbsolutizeProjectLink(string projectLink)
	{
		try
		{
			if (projectLink == null)
			{
				return null;
			}
			string text = ProjectOriginProvider.OriginDirectory;
			if (text == null)
			{
				X3Log.DebugLog.Assert(condition: false, " Trying to resolve project link without a project origin for current project.");
				return null;
			}
			string path = Pseudopaths.ProjectsDirectory;
			if (text.StartsWith("ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}"))
			{
				path = Pseudopaths.InternalProjectsDirectory;
				text = text.Substring("ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}".Length + 1);
			}
			string text2 = null;
			if (projectLink.StartsWith("ev3LobbyAllLanguages://"))
			{
				string path2 = projectLink.Substring("ev3LobbyAllLanguages://".Length);
				text2 = RelativePathSupportBase.UnAgnosticize(path2);
			}
			else if (projectLink.StartsWith("ev3Lobby://"))
			{
				string path3 = projectLink.Substring("ev3Lobby://".Length);
				string languagePrefix = ProjectOriginProvider.LanguagePrefix;
				text2 = Path.Combine(languagePrefix, RelativePathSupportBase.UnAgnosticize(path3));
			}
			else
			{
				text2 = Path.Combine(RelativePathSupportBase.UnAgnosticize(text), RelativePathSupportBase.UnAgnosticize(projectLink));
				text2 = RelativePathSupportBase.EliminateUpDirsFromPath(text2);
			}
			text2 = Path.Combine(path, text2);
			return Client.AbsolutizePath(text2);
		}
		catch (Exception ex)
		{
			X3Log.DebugLog.Assert(condition: false, " Exception in AbsolutizeProjectLink: " + ex.Message);
			return null;
		}
	}

	public string AbsolutizeMediaDictionaryPath(string path)
	{
		return AbsolutizeLinkPath(ProjectOriginProvider.OriginDirectory, path);
	}
}
