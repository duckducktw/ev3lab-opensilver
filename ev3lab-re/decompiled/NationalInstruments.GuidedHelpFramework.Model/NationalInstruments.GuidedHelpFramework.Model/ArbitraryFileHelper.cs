using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(ArbitraryFileHelper))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class ArbitraryFileHelper
{
	[Import(typeof(IDocumentManager))]
	public IDocumentManager DocumentManager { get; set; }

	public Envoy FindEnvoyInProject(string fileName)
	{
		if (fileName == null)
		{
			return null;
		}
		return (from element in DocumentManager.ActiveProject.GetDescendantsBreadthFirst(null)
			where element is Envoy && ((Envoy)element).Name.ToString() == Path.GetFileName(fileName)
			select element).FirstOrDefault() as Envoy;
	}

	private ExternalFileType FindFileInProject(string fileName)
	{
		Envoy envoy = FindEnvoyInProject(fileName);
		if (envoy != null && envoy is DefinitionReference && envoy.Definition is ExternalFileType)
		{
			return (ExternalFileType)envoy.Definition;
		}
		return null;
	}

	public IEnumerable<string> GetFileNamesInProject()
	{
		return from element in GetEnvoysInProject()
			select element.Name.ToString();
	}

	public IEnumerable<Envoy> GetEnvoysInProject()
	{
		return from element in DocumentManager.ActiveProject.GetDescendantsBreadthFirst(null)
			where element is Envoy
			select (Envoy)element;
	}

	public bool DoesFileExistInProject(string fileName)
	{
		return FindFileInProject(fileName) != null;
	}

	public bool DoesEnvoyExistInProject(string fileName)
	{
		return FindEnvoyInProject(fileName) != null;
	}

	public long GetFileSize(string fileName)
	{
		Project activeProject = DocumentManager.ActiveProject;
		ZipStorageManager zipStorageManager = (ZipStorageManager)activeProject.StorageManager;
		return zipStorageManager.GetFileSize(fileName);
	}

	public void UpdateFileInProject(string fileName, MemoryStream stream)
	{
		using IActiveTransaction activeTransaction = DocumentManager.ActiveProject.TransactionManager.BeginTransaction("File updated in project.", TransactionPurpose.User);
		FindFileInProject(fileName)?.UpdateTemporaryStorageStream(stream);
		activeTransaction.Commit();
	}

	public void UpdateFileInProjectZip(string fileName, MemoryStream stream)
	{
		Project activeProject = DocumentManager.ActiveProject;
		ZipStorageManager zipStorageManager = (ZipStorageManager)activeProject.StorageManager;
		zipStorageManager.UpdateItemInZip(fileName, stream, null, null);
	}

	public DefinitionReference AddFileToProject(string relativeFilePath, Stream stream)
	{
		using IActiveTransaction activeTransaction = DocumentManager.ActiveProject.TransactionManager.BeginTransaction("File added to project.", TransactionPurpose.User);
		DefinitionReference result = DocumentManager.ActiveProject.AddExternalFileAsCopy(relativeFilePath, Path.GetExtension(relativeFilePath), stream);
		activeTransaction.Commit();
		return result;
	}

	public string CheckFileNameAndRename(string fileName)
	{
		string text = fileName;
		int num = 0;
		while (DoesEnvoyExistInProject(text))
		{
			text = Path.GetFileNameWithoutExtension(fileName) + ++num + Path.GetExtension(fileName);
		}
		return text;
	}

	public string CheckProjectFilesForEquality(Stream stream, string extension)
	{
		IEnumerable<Element> enumerable = from element in DocumentManager.ActiveProject.GetDescendantsBreadthFirst(null)
			where element is Envoy && ((Envoy)element).Name.ToString().EndsWith(extension, StringComparison.OrdinalIgnoreCase)
			select element;
		foreach (Element item in enumerable)
		{
			Envoy envoy = (Envoy)item;
			using MemoryStream stream2 = ReadFileFromProject(envoy.Name.ToString());
			if (CompareStreams(stream, stream2))
			{
				return envoy.Name.ToString();
			}
		}
		return null;
	}

	private static bool CompareStreams(Stream stream1, MemoryStream stream2)
	{
		stream1.Position = 0L;
		stream2.Position = 0L;
		if (stream1.Length != stream2.Length)
		{
			return false;
		}
		int num = 8;
		int num2 = (int)Math.Ceiling((double)stream1.Length / (double)num);
		byte[] array = new byte[num];
		byte[] array2 = new byte[num];
		for (int i = 0; i < num2; i++)
		{
			stream1.Read(array, 0, num);
			stream2.Read(array2, 0, num);
			if (BitConverter.ToInt64(array, 0) != BitConverter.ToInt64(array2, 0))
			{
				return false;
			}
		}
		return true;
	}

	public void DeleteFileFromProject(string fileName)
	{
		Envoy envoy = FindEnvoyInProject(fileName);
		if (envoy != null)
		{
			using (IActiveTransaction activeTransaction = envoy.TransactionManager.BeginTransaction("Delete file from project", TransactionPurpose.User))
			{
				envoy.RemoveFromProject();
				activeTransaction.Commit();
			}
		}
	}

	public MemoryStream ReadFileFromProject(string relativeFilePath)
	{
		return FindFileInProject(Path.GetFileName(relativeFilePath))?.GetReadableStream();
	}

	public string ImportFileIntoProject(string path)
	{
		string result = Path.GetFileNameWithoutExtension(path);
		if (File.Exists(path))
		{
			try
			{
				using MemoryStream memoryStream = new MemoryStream();
				using (FileStream fileStream = File.OpenRead(path))
				{
					using (new BinaryReader(fileStream))
					{
						fileStream.CopyTo(memoryStream);
					}
					fileStream.Close();
				}
				string text = CheckFileNameAndRename(Path.GetFileName(path));
				string text2 = CheckProjectFilesForEquality(memoryStream, Path.GetExtension(path));
				if (text2 == null)
				{
					AddFileToProject(text, memoryStream);
					result = text;
				}
				else
				{
					result = text2;
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("Error Loading File" + ex);
			}
		}
		else
		{
			Console.Error.WriteLine("File not found: " + path);
		}
		return result;
	}
}
