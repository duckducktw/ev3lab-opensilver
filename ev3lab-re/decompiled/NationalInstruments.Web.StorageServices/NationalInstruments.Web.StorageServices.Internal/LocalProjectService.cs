using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using NationalInstruments.Web.StorageServices.Project;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Internal;

internal abstract class LocalProjectService
{
	private class LocalStorageServiceImpl : LocalProjectService
	{
		private class ProjectItemSaveableImpl : SaveableBase, IProjectItemSaveable, IDisposable
		{
			private MemoryStream _stream;

			private Func<IsolatedStorageFile> _isolatedStorageFunc;

			private string _itemMetaDataPath;

			private string _id;

			private string _fullId;

			private object _userState;

			public string ItemId => _id;

			public override Stream Stream => _stream;

			public override object UserState => _userState;

			public event EventHandler<SaveItemCompletedEventArgs> SaveCompleted;

			public ProjectItemSaveableImpl(string fullId, string id, Func<IsolatedStorageFile> isoStorageFunc, string itemMetaDataPath, object userState)
			{
				_fullId = fullId;
				_id = id;
				_stream = new MemoryStream();
				_isolatedStorageFunc = isoStorageFunc;
				_itemMetaDataPath = itemMetaDataPath;
				_userState = userState;
			}

			public override void SaveAsync(Action<SaveItemCompletedEventArgs> callback)
			{
				Exception error = null;
				try
				{
					Save();
				}
				catch (IsolatedStorageException ex)
				{
					error = ex;
				}
				catch (IOException ex2)
				{
					error = ex2;
				}
				SaveItemCompletedEventArgs e = new SaveItemCompletedEventArgs(error, canceled: false, UserState);
				callback?.Invoke(e);
				if (SaveCompleted != null)
				{
					SaveCompleted(this, e);
				}
			}

			private void Save()
			{
				using IsolatedStorageFile isolatedStorageFile = _isolatedStorageFunc();
				using (IsolatedStorageFileStream isolatedStorageFileStream = new IsolatedStorageFileStream(_fullId, FileMode.Create, isolatedStorageFile))
				{
					_stream.WriteTo(isolatedStorageFileStream);
					isolatedStorageFileStream.Flush();
				}
				ProjectItemMetadata itemMetadata = GetItemMetadata(isolatedStorageFile, _itemMetaDataPath);
				itemMetadata.ModificationDate = DateTime.Now.ToUniversalTime();
				SaveItemMetadata(isolatedStorageFile, itemMetadata, _itemMetaDataPath);
			}

			[SuppressMessage("Microsoft.Usage", "CA1816:CallGCSuppressFinalizeCorrectly", Justification = "The base class calls the GC.SuppressFinalize")]
			public override void Dispose()
			{
				_stream.Dispose();
				base.Dispose();
			}
		}

		private IsolatedStorageFile CreateIsolatedStorageFile()
		{
			return IsolatedStorageFile.GetUserStoreForApplication();
		}

		public override void ValidateProjectDirectoryExists(string projectID)
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			if (!isolatedStorageFile.DirectoryExists(projectID))
			{
				throw new InvalidOperationException("The project does not exist.");
			}
		}

		public override void CreateProject(string projectID, ProjectMetadata metadata)
		{
			metadata.CreationDate = DateTime.Now.ToUniversalTime();
			metadata.ModificationDate = DateTime.Now.ToUniversalTime();
			string path = Path.Combine(projectID, "ProjectMetadata.xml");
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			isolatedStorageFile.CreateDirectory(projectID);
			CreatedProjects.Add(projectID);
			using IsolatedStorageFileStream stream = new IsolatedStorageFileStream(path, FileMode.Create, isolatedStorageFile);
			ProjectMetadataXml o = ProjectMetadataXml.FromProjectMetadata(metadata);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProjectMetadataXml));
			xmlSerializer.Serialize(stream, o);
		}

		private string[] GetProjectsIds()
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			return (from x in isolatedStorageFile.GetDirectoryNames("*")
				where x.EndsWith("Web", StringComparison.CurrentCulture)
				select x).ToArray();
		}

		public override ProjectMetadata[] GetProjects()
		{
			string[] projectsIds = GetProjectsIds();
			List<ProjectMetadata> list = new List<ProjectMetadata>();
			string[] array = projectsIds;
			foreach (string path in array)
			{
				string path2 = Path.Combine(path, "ProjectMetadata.xml");
				using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
				if (isolatedStorageFile.FileExists(path2))
				{
					list.Add(ReadMetadata(path2));
				}
			}
			return list.ToArray();
		}

		public override ProjectMetadata ReadMetadata(string path)
		{
			using IsolatedStorageFile isf = CreateIsolatedStorageFile();
			using IsolatedStorageFileStream stream = new IsolatedStorageFileStream(path, FileMode.Open, FileAccess.Read, isf);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProjectMetadataXml));
			ProjectMetadataXml metadataXml = xmlSerializer.Deserialize(stream) as ProjectMetadataXml;
			return ProjectMetadata.FromProjectMetadataXml(metadataXml);
		}

		public override void SaveMetadata(string path, ProjectMetadata metadata)
		{
			ProjectMetadata projectMetadata = ReadMetadata(path);
			projectMetadata.ProjectName = metadata.ProjectName;
			projectMetadata.RootItem = metadata.RootItem;
			projectMetadata.ModificationDate = DateTime.Now.ToUniversalTime();
			using IsolatedStorageFile isf = CreateIsolatedStorageFile();
			using IsolatedStorageFileStream stream = new IsolatedStorageFileStream(path, FileMode.Create, isf);
			ProjectMetadataXml o = ProjectMetadataXml.FromProjectMetadata(projectMetadata);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProjectMetadataXml));
			xmlSerializer.Serialize(stream, o);
		}

		[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
		private string StripProjectID(string id)
		{
			return Regex.Replace(id, "^[\\w-]+[/|\\\\]", string.Empty, RegexOptions.IgnoreCase);
		}

		private void GetItems(IsolatedStorageFile iso, IList<ProjectItemMetadata> list, string dir)
		{
			ProjectItemMetadata[] array = (from x in iso.GetFileNames(dir + "*")
				where x != "ProjectMetadata.xml"
				select x).Select((string x) =>
			{
				ProjectItemMetadata itemMetadata = GetItemMetadata(iso, GetItemMetadataPath(dir + x));
				return new ProjectItemMetadata(dir + x, itemMetadata.ModificationDate);
			}).ToArray();
			Array.ForEach(array, (ProjectItemMetadata x) =>
			{
				x.Id = StripProjectID(x.Id);
				list.Add(x);
			});
			Array.ForEach(iso.GetDirectoryNames(dir + "*"), (string x) =>
			{
				GetItems(iso, list, dir + x + "/");
			});
		}

		public override ProjectItemMetadata[] GetItems(string root)
		{
			using IsolatedStorageFile iso = CreateIsolatedStorageFile();
			IList<ProjectItemMetadata> list = new List<ProjectItemMetadata>();
			GetItems(iso, list, root + "/");
			return list.ToArray();
		}

		public override void Delete(string id)
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			isolatedStorageFile.DeleteFile(id);
		}

		public override void DeleteItem(string id)
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			isolatedStorageFile.DeleteFile(id);
			isolatedStorageFile.DeleteFile(GetItemMetadataPath(id));
		}

		private void DeleteDirectories(IsolatedStorageFile iso, string dir)
		{
			string[] directoryNames = iso.GetDirectoryNames(dir + "/*");
			string[] array = directoryNames;
			foreach (string text in array)
			{
				DeleteDirectories(iso, dir + "/" + text);
			}
			string[] fileNames = iso.GetFileNames(dir + "/*");
			foreach (string text2 in fileNames)
			{
				try
				{
					iso.DeleteFile(dir + "/" + text2);
				}
				catch (IsolatedStorageException)
				{
				}
			}
			iso.DeleteDirectory(dir);
		}

		public override void DeleteAll(string root)
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			if (isolatedStorageFile.DirectoryExists(root))
			{
				DeleteDirectories(isolatedStorageFile, root);
			}
			if (isolatedStorageFile.DirectoryExists(root + "-m"))
			{
				DeleteDirectories(isolatedStorageFile, root + "-m");
			}
		}

		[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Caller manages lifetime of the result stream")]
		public override Stream ReadItem(string id)
		{
			MemoryStream memoryStream = null;
			using IsolatedStorageFile isf = CreateIsolatedStorageFile();
			using IsolatedStorageFileStream isolatedStorageFileStream = new IsolatedStorageFileStream(id, FileMode.Open, FileAccess.Read, isf);
			memoryStream = new MemoryStream();
			isolatedStorageFileStream.CopyTo(memoryStream);
			memoryStream.Position = 0L;
			return memoryStream;
		}

		public override void RenameItem(string srcId, string destId)
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			CreateDirectories(isolatedStorageFile, destId);
			CreateDirectories(isolatedStorageFile, GetItemMetadataPath(destId));
			string itemMetadataPath = GetItemMetadataPath(srcId);
			ProjectItemMetadata itemMetadata = GetItemMetadata(isolatedStorageFile, itemMetadataPath);
			itemMetadata.ModificationDate = DateTime.Now.ToUniversalTime();
			SaveItemMetadata(isolatedStorageFile, itemMetadata, itemMetadataPath);
			isolatedStorageFile.MoveFile(itemMetadataPath, GetItemMetadataPath(destId));
			isolatedStorageFile.MoveFile(srcId, destId);
		}

		private static void CreateDirectories(IsolatedStorageFile iso, string path)
		{
			List<string> list = (from x in Regex.Split(path, "[/|\\\\]")
				where !string.IsNullOrEmpty(x)
				select x).ToList();
			string item = list[list.Count - 1];
			list.Remove(item);
			string text = string.Join("/", list.ToArray());
			if (!iso.DirectoryExists(text))
			{
				iso.CreateDirectory(text);
			}
		}

		public override IProjectItemSaveable BeginSaveItem(string id, object userState)
		{
			using (IsolatedStorageFile iso = CreateIsolatedStorageFile())
			{
				CreateDirectories(iso, id);
				CreateDirectories(iso, GetItemMetadataPath(id));
			}
			return new ProjectItemSaveableImpl(id, StripProjectID(id), CreateIsolatedStorageFile, GetItemMetadataPath(id), userState);
		}

		public override long GetTotalQuotaBytes()
		{
			long num = 0L;
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			return isolatedStorageFile.Quota;
		}

		public override long GetAvailableQuotaBytes()
		{
			long num = 0L;
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			return isolatedStorageFile.AvailableFreeSpace;
		}

		public override void IncreaseQuota(long bytes)
		{
			using IsolatedStorageFile isolatedStorageFile = CreateIsolatedStorageFile();
			isolatedStorageFile.IncreaseQuotaTo(bytes);
		}

		private static string GetItemMetadataPath(string id)
		{
			id += ".xml";
			List<string> list = (from x in Regex.Split(id, "[/|\\\\]")
				where !string.IsNullOrEmpty(x)
				select x).ToList();
			list[0] += "-m";
			return string.Join("/", list.ToArray());
		}

		public static ProjectItemMetadata GetItemMetadata(IsolatedStorageFile isolatedStorage, string itemXmlPath)
		{
			if (isolatedStorage.FileExists(itemXmlPath))
			{
				using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream(itemXmlPath, FileMode.Open, FileAccess.Read, isolatedStorage))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProjectItemMetadataXml));
					ProjectItemMetadataXml metadataXml = xmlSerializer.Deserialize(stream) as ProjectItemMetadataXml;
					return ProjectItemMetadata.FromProjectItemMetadataXml(metadataXml);
				}
			}
			return new ProjectItemMetadata(string.Empty, DateTime.Now.ToUniversalTime());
		}

		public static void SaveItemMetadata(IsolatedStorageFile isolatedStorage, ProjectItemMetadata itemMetadata, string itemXmlPath)
		{
			using IsolatedStorageFileStream stream = new IsolatedStorageFileStream(itemXmlPath, FileMode.Create, isolatedStorage);
			ProjectItemMetadataXml o = ProjectItemMetadataXml.FromProjectItemMetadata(itemMetadata);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ProjectItemMetadataXml));
			xmlSerializer.Serialize(stream, o);
		}
	}

	private const string MetadataExtension = "-m";

	public static readonly LocalProjectService LocalStorage = new LocalStorageServiceImpl();

	private static readonly List<string> _createdProjectsList = new List<string>();

	internal static List<string> CreatedProjects => _createdProjectsList;

	public abstract void CreateProject(string projectID, ProjectMetadata metadata);

	public abstract ProjectMetadata[] GetProjects();

	public abstract Stream ReadItem(string id);

	public abstract IProjectItemSaveable BeginSaveItem(string id, object userState);

	public abstract void DeleteItem(string id);

	public abstract void Delete(string id);

	public abstract void DeleteAll(string root);

	public abstract void RenameItem(string srcId, string destId);

	public abstract ProjectItemMetadata[] GetItems(string root);

	public abstract ProjectMetadata ReadMetadata(string path);

	public abstract void SaveMetadata(string path, ProjectMetadata metadata);

	public abstract long GetTotalQuotaBytes();

	public abstract long GetAvailableQuotaBytes();

	public abstract void IncreaseQuota(long bytes);

	public abstract void ValidateProjectDirectoryExists(string projectID);

	internal static void DeleteAllCreatedProjects(List<string> projects)
	{
		string[] array = projects.ToArray();
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				LocalStorage.DeleteAll(text);
				projects.Remove(text);
			}
			catch (IsolatedStorageException)
			{
			}
		}
	}
}
