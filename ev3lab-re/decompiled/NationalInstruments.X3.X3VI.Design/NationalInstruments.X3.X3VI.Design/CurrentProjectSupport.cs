using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.X3.ActivityEditor.Design.View;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IProvideProjectDeploymentInfo))]
[Export]
[Export(typeof(IGetCopyrightYear))]
public class CurrentProjectSupport : IProvideProjectDeploymentInfo, IGetCopyrightYear
{
	public const string ProjectTitleFileName = "___ProjectTitle";

	public const string CopyrightYearFileName = "___CopyrightYear";

	private const string ProjectAllowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-";

	private const string ProjectNameRegexPattern = "[^a-zA-Z0-9 _-]";

	private const int ProjectMaxNameLength = 31;

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public RecentFilesManager RecentFilesManager { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IX3VIDependencyCreator X3VIDependencyCreator { get; set; }

	public string CopyrightYear
	{
		get
		{
			if (ArbitraryFileHelper.DoesFileExistInProject("___CopyrightYear"))
			{
				try
				{
					using MemoryStream stream = ArbitraryFileHelper.ReadFileFromProject("___CopyrightYear");
					using StreamReader streamReader = new StreamReader(stream);
					return streamReader.ReadLine();
				}
				catch (Exception)
				{
				}
			}
			return string.Empty;
		}
	}

	public X3ProjectInstance X3ProjectInstance => MultiProjectSupport.GetX3ProjectInstanceForHost(Host);

	private Document RunSelectedCore
	{
		get
		{
			SourceFileReference sourceFileReference = (from t in DocumentManager.ActiveProject.DefaultTarget.Children.OfType<SourceFileReference>()
				where t.Name.ToString().Equals(X3Deployment.RunSelectedVIName, StringComparison.Ordinal)
				select t).FirstOrDefault();
			if (sourceFileReference != null)
			{
				return DocumentManager.BindDocument(sourceFileReference);
			}
			return null;
		}
	}

	public Document RunSelected
	{
		get
		{
			Document runSelectedCore = RunSelectedCore;
			if (runSelectedCore == null)
			{
				throw new InvalidOperationException("RunSelected is missing!");
			}
			return runSelectedCore;
		}
	}

	public string DeploymentFolderName => Path.GetFileNameWithoutExtension(X3ProjectInstance.ProjectFileName);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public void Save(bool promptForNewPath, SaveComplete saveComplete)
	{
		Project activeProject = DocumentManager.ActiveProject;
		if (!string.IsNullOrEmpty(activeProject.StoragePath))
		{
			Path.GetDirectoryName(activeProject.StoragePath);
		}
		ZipStorageManager zipStorageManager = (ZipStorageManager)activeProject.StorageManager;
		if (string.IsNullOrEmpty(zipStorageManager.BackingStorageFilename) || promptForNewPath)
		{
			X3SaveFileDialog sfd = new X3SaveFileDialog(Client);
			sfd.Filter = FileFilters.EV3Project;
			sfd.ShowDialog((bool result) =>
			{
				bool flag = false;
				if (result)
				{
					flag = true;
					string projectFileName = MultiProjectSupport.GetX3ProjectInstanceForHost(Host).ProjectFileName;
					X3Log.DebugLog.WriteLine("Saved project named \"" + projectFileName + "\" to new path: \"" + sfd.FileName + "\"");
					zipStorageManager.BackingStorageFilename = sfd.FileName;
					SaveAll(saveComplete);
				}
				if (!flag && saveComplete != null)
				{
					saveComplete(success: false, null);
				}
			});
		}
		else
		{
			SaveAll(saveComplete);
		}
	}

	private void SaveAll(SaveComplete saveComplete)
	{
		Project project = DocumentManager.ActiveProject;
		ZipStorageManager zipStorageManager = (ZipStorageManager)project.StorageManager;
		List<SourceFileReference> list = (from t in project.GetDescendantsBreadthFirst(null).OfType<SourceFileReference>()
			where !t.Persistent && !t.ReferencedFileLoaded && !string.IsNullOrEmpty(t.StoragePath)
			select t).ToList();
		foreach (SourceFileReference item in list)
		{
			Console.WriteLine($"[SAVEALL] BeginGetSourceFile: name='{item.Name}' path='{item.StoragePath}' parent='{item.Parent?.GetType().Name}'");
			item.BeginGetSourceFile(null, null);
		}
		EditorHelpers.PerformActionWhenNoLoadsPending(project, () =>
		{
			IEnumerable<SourceFileReference> enumerable = from t in project.GetDescendantsBreadthFirst(null).OfType<SourceFileReference>()
				where !t.Persistent && !t.ReferencedFileLoaded && !string.IsNullOrEmpty(t.StoragePath)
				select t;
			if (enumerable.Any())
			{
				foreach (SourceFileReference item2 in enumerable)
				{
					Console.WriteLine($"[SAVEALL] UNLOADED: name='{item2.Name}' path='{item2.StoragePath}' parent='{item2.Parent?.GetType().Name}' loadsPending={project.LoadsPending}");
					X3Log.DebugLog.Assert(condition: true, string.Concat(new object[10]
					{
						"File: ",
						item2.Name,
						" Storage Path: ",
						item2.StoragePath,
						"Logic for failure: !t.Persistent && !t.ReferencedFileLoaded && !string.IsNullOrEmpty(t.StoragePath) :::::",
						!item2.Persistent,
						"&&",
						!item2.ReferencedFileLoaded,
						"&&",
						!string.IsNullOrEmpty(item2.StoragePath)
					}));
				}
				MessageDialog.ShowError(MessagesWarningsErrors.UnexpectedLoadError);
				if (saveComplete != null)
				{
					saveComplete(success: false, null);
				}
			}
			else
			{
				List<SourceFileReference> list2 = (from t in project.GetDescendantsBreadthFirst(null).OfType<SourceFileReference>()
					where !t.Persistent && !string.IsNullOrEmpty(t.StoragePath)
					select t).ToList();
				foreach (SourceFileReference item3 in list2)
				{
					if (project.StorageManager.FileExists(item3.StoragePath, string.Empty))
					{
						project.StorageManager.DeleteProjectItem(item3, null, null);
					}
				}
				List<SourceFileReference> list3 = (from t in project.GetDescendantsBreadthFirst(null).OfType<SourceFileReference>()
					where t.Persistent && !string.IsNullOrEmpty(t.StoragePath) && !project.StorageManager.FileExists(t.StoragePath, string.Empty)
					select t).ToList();
				foreach (SourceFileReference item4 in list3)
				{
					item4.ReferencedFile.TransactionManager.DefaultDirtyState = true;
				}
				zipStorageManager.UserInitiatedSaveInProgress = true;
				DocumentManager.SaveAll((bool success) =>
				{
					zipStorageManager.UserInitiatedSaveInProgress = false;
					if (!success)
					{
						MessageDialog.ShowError(MessagesWarningsErrors.UnexpectedSaveError);
						project.TransactionManager.DefaultDirtyState = true;
					}
					else
					{
						RecentFilesManager.Add(zipStorageManager.BackingStorageFilename);
						if (OperatingSystem.IsBrowser())
						{
							string savedPath = zipStorageManager.BackingStorageFilename;
							if (!string.IsNullOrEmpty(savedPath) && File.Exists(savedPath))
							{
								try
								{
									byte[] savedBytes = File.ReadAllBytes(savedPath);
									string savedB64 = Convert.ToBase64String(savedBytes);
									OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3IdbSaveFile && window.ev3IdbSaveFile($0, $1)", savedPath, savedB64);
									Console.WriteLine($"[IDB] Queued save: {savedPath} ({savedBytes.Length} bytes)");
									string pending = Environment.GetEnvironmentVariable("EV3_PENDING_DOWNLOAD");
									if (string.Equals(pending, savedPath, StringComparison.OrdinalIgnoreCase))
									{
										Environment.SetEnvironmentVariable("EV3_PENDING_DOWNLOAD", null);
										string dlName = Path.GetFileName(savedPath);
										OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3DownloadBase64 && window.ev3DownloadBase64($0, $1, $2)", dlName, savedB64, "application/zip");
										Console.WriteLine($"[DOWNLOAD] {dlName} ({savedBytes.Length} bytes)");
									}
								}
								catch (Exception ex)
								{
									Console.WriteLine("[IDB/DL] Error: " + ex.Message);
								}
							}
						}
					}
					if (saveComplete != null)
					{
						saveComplete(success, null);
					}
				});
			}
		});
	}

	public void DeleteFile(string filename)
	{
		Envoy envoy = ArbitraryFileHelper.FindEnvoyInProject(filename);
		bool flag = false;
		if (envoy != null)
		{
			Document alreadyBoundDocument = DocumentManager.GetAlreadyBoundDocument(envoy);
			if (alreadyBoundDocument != null)
			{
				alreadyBoundDocument.Delete(prompt: false, null, null);
				flag = true;
			}
		}
		if (!flag)
		{
			if (envoy is SourceFileReference)
			{
				((SourceFileReference)envoy).Delete(null, prompt: false, null);
			}
			else
			{
				ArbitraryFileHelper.DeleteFileFromProject(filename);
			}
		}
	}

	public string GetProjectTitle()
	{
		if (ArbitraryFileHelper.DoesFileExistInProject("___ProjectTitle"))
		{
			try
			{
				using MemoryStream stream = ArbitraryFileHelper.ReadFileFromProject("___ProjectTitle");
				using StreamReader streamReader = new StreamReader(stream);
				return streamReader.ReadLine();
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	public void CreateRunSelectedVirtualInstrument(Project project)
	{
		X3Log.DebugLog.Assert(RunSelectedCore == null, "Redundant call to create RunSelected VI.");
		string text = X3VIDependencyCreator.CreateNewX3VI(project, X3Deployment.RunSelectedVIName, persistent: false);
		if (text != X3Deployment.RunSelectedVIName)
		{
			throw new InvalidOperationException("Can't create RunSelected VI with correct name");
		}
	}

	public bool IsProjectNameValid()
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(X3ProjectInstance.ProjectFileName);
		bool flag = fileNameWithoutExtension.Length > 31;
		bool flag2 = Regex.IsMatch(fileNameWithoutExtension, "[^a-zA-Z0-9 _-]");
		if (flag || flag2)
		{
			if (X3ProjectInstance.HasBeenSaved)
			{
				MessageDialog.ShowError(string.Format(MessagesWarningsErrors.ProjectSavedDeployNameError, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-"), MessagesWarningsErrors.SaveProjectAsButton, () =>
				{
					Save(promptForNewPath: true, null);
				}, GeneralEditor.CancelButton, null, null);
			}
			else
			{
				MessageDialog.ShowStringPrompt(string.Format(MessagesWarningsErrors.ProjectNotSavedDeployNameError, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-"), MessagesWarningsErrors.ProjectRenameButton, (string newName) =>
				{
					X3ProjectInstance.SetNeverBeenSavedName(newName);
				}, null, "[^a-zA-Z0-9 _-]", string.Format(MessagesWarningsErrors.StringValidationProjectName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-"), 31, string.Empty, MessagesWarningsErrors.ProjectNameWatermark, DialogType.Error);
			}
			return false;
		}
		return true;
	}
}
