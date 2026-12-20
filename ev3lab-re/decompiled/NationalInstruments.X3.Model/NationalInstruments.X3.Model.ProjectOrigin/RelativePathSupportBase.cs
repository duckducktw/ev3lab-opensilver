using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.Model.ProjectOrigin;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(RelativePathSupportBase))]
public class RelativePathSupportBase
{
	public const char PlatformAgnosticDirectorySeparatorChar = '/';

	protected const string NonlocalizedDirectory = "nonlocalized";

	public const string LocalizedPrefix = "ev3localized://";

	public const string LobbyRootPrefix = "ev3Lobby://";

	public const string LobbyAllLanguagesRootPrefix = "ev3LobbyAllLanguages://";

	public const string InternalProjectsOriginDirectory = "ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}";

	private static readonly XNamespace _sourceModelNamespace = "http://www.ni.com/SourceModel.xsd";

	private static readonly XNamespace _projectNamespace = "http://www.ni.com/Project.xsd";

	private static readonly XNamespace _projectOriginNamespace = "http://www.ni.com/X3ProjectOrigin.xsd";

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public StringComparison StringComparisonForInstallation
	{
		get
		{
			if (!ConfigTokens.InstallationLocationIsCaseSensitive)
			{
				return StringComparison.OrdinalIgnoreCase;
			}
			return StringComparison.Ordinal;
		}
	}

	public string AgnosticGetDirectoryName(string agnosticPath)
	{
		string path = UnAgnosticize(agnosticPath);
		string directoryName = Path.GetDirectoryName(path);
		return Agnosticize(directoryName);
	}

	public string ComputeTemplateProjectOriginPath(string templateProjectPath)
	{
		if (templateProjectPath != null)
		{
			string text = null;
			string text2 = string.Empty;
			if (templateProjectPath.StartsWith(Pseudopaths.ProjectsDirectory))
			{
				text = Pseudopaths.ProjectsDirectory;
			}
			else if (templateProjectPath.StartsWith(Pseudopaths.InternalProjectsDirectory))
			{
				text = Pseudopaths.InternalProjectsDirectory;
				text2 = "ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}" + '/';
			}
			else
			{
				string text3 = Client.AbsolutizePath(Pseudopaths.ProjectsDirectory);
				if (templateProjectPath.StartsWith(text3, StringComparisonForInstallation))
				{
					text = text3;
				}
				else
				{
					string text4 = Client.AbsolutizePath(Pseudopaths.InternalProjectsDirectory);
					if (templateProjectPath.StartsWith(text4, StringComparisonForInstallation))
					{
						text = text4;
						text2 = "ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}" + '/';
					}
				}
			}
			if (text != null)
			{
				string text5 = templateProjectPath.Substring(text.Length);
				text5 = text5.TrimStart(new char[1] { Path.DirectorySeparatorChar });
				text5 = Agnosticize(text5);
				return text2 + text5;
			}
		}
		return null;
	}

	public string Agnosticize(string path)
	{
		return path.Replace(Path.DirectorySeparatorChar, '/');
	}

	public static string UnAgnosticize(string path)
	{
		return path.Replace('/', Path.DirectorySeparatorChar);
	}

	protected static string EliminateUpDirsFromPath(string path)
	{
		string[] items = path.Split(new char[1] { Path.DirectorySeparatorChar });
		Stack<string> directoryStack = new Stack<string>();
		items.ForEach((string t) =>
		{
			if (t == "..")
			{
				directoryStack.Pop();
			}
			else
			{
				directoryStack.Push(t);
			}
		});
		char directorySeparatorChar = Path.DirectorySeparatorChar;
		return string.Join(directorySeparatorChar.ToString(), directoryStack.Reverse());
	}

	public string AbsolutizeLinkPath(string projectOriginDirectory, string path)
	{
		if (projectOriginDirectory == null)
		{
			return null;
		}
		string path2 = Client.AbsolutizePath(Pseudopaths.ProjectsDirectory);
		if (projectOriginDirectory.StartsWith("ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}"))
		{
			path2 = Client.AbsolutizePath(Pseudopaths.InternalProjectsDirectory);
			projectOriginDirectory = projectOriginDirectory.Substring("ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}".Length + 1);
		}
		string path4;
		if (!path.StartsWith("ev3localized://", StringComparison.InvariantCulture))
		{
			IEnumerable<string> source = UnAgnosticize(projectOriginDirectory).Split(new char[1] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries).Skip(1);
			string path3 = Path.Combine(source.ToArray());
			path4 = Path.Combine("nonlocalized", path3);
		}
		else
		{
			path = path.Remove(0, "ev3localized://".Length);
			path4 = UnAgnosticize(projectOriginDirectory);
		}
		string path5 = Path.Combine(path4, UnAgnosticize(path));
		path5 = EliminateUpDirsFromPath(path5);
		return Path.Combine(path2, path5);
	}

	public string GetPathFromProjectPathAndLinkName(string projectPath, string linkName)
	{
		using ZipFile zipFile = new ZipFile(projectPath);
		ZipEntry entry = zipFile.GetEntry("Project.lvprojx");
		ZipEntry entry2 = zipFile.GetEntry(linkName);
		if (entry == null || entry2 == null)
		{
			throw new InvalidOperationException("Not a valid projectPath and/or linkName");
		}
		string text = ComputeTemplateProjectOriginPath(projectPath);
		string agnosticPath;
		if (text != null)
		{
			agnosticPath = text;
		}
		else
		{
			using Stream stream = zipFile.GetInputStream(entry);
			XDocument xDocument = XDocument.Load(stream);
			XAttribute xAttribute = xDocument.Root.Elements(_sourceModelNamespace + "Namespace").Elements(_projectNamespace + "Project").Elements(_projectNamespace + "ProjectSettings")
				.Elements(_projectOriginNamespace + "ProjectOrigin")
				.Attributes("Path")
				.FirstOrDefault();
			agnosticPath = (string)xAttribute;
		}
		string path = null;
		using (Stream stream2 = zipFile.GetInputStream(entry2))
		{
			using StreamReader streamReader = new StreamReader(stream2);
			path = streamReader.ReadLine();
		}
		string projectOriginDirectory = AgnosticGetDirectoryName(agnosticPath);
		return AbsolutizeLinkPath(projectOriginDirectory, path);
	}
}
