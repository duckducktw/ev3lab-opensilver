using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.Composition;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model;

[Export]
public class ProjectImportExport
{
	[Import]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public BlockCollectionModel BlockCollectionModel { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public ProjectImportDependencyRedirector ProjectImportDependencyRedirector { get; set; }

	private IEnumerable<string> ImportableFileExtensions => ImportableExternalFileExtensions.Concat(ImportableSourceFileExtensions);

	private IEnumerable<string> ImportableSourceFileExtensions => new string[3] { ".vix", ".ev3p", ".ev3e" };

	private IEnumerable<string> ImportableExternalFileExtensions => new string[3] { ".rgf", ".rsf", ".mbxml" };

	private IEnumerable<string> ExpectedButNotDirectlyImportableFileExtensions => new string[3] { ".ev3s", ".ev3ed", ".ev3ds" };

	private IEnumerable<string> ExpectedFileExtensions => ImportableSourceFileExtensions.Concat(ImportableExternalFileExtensions).Concat(ExpectedButNotDirectlyImportableFileExtensions);

	private static string GetEnvoyExportPath(Envoy envoy)
	{
		Element parent = envoy.Parent;
		string envoyExportPath;
		if (parent is SourceFileReference || (parent is DefinitionReference && ((DefinitionReference)parent).Definition is ExternalFileType))
		{
			envoyExportPath = GetEnvoyExportPath((DefinitionReference)parent);
			envoyExportPath += ".ev3ed";
			envoyExportPath += '/';
		}
		else
		{
			envoyExportPath = string.Empty;
		}
		return envoyExportPath + envoy.Name.ToString();
	}

	private static IEnumerable<SourceFileReference> ExpandToIncludeDependencies(IEnumerable<SourceFileReference> sourceFileReferences)
	{
		List<SourceFileReference> list = (from t in sourceFileReferences.SelectMany((SourceFileReference t) => t.ReferencedFile.MainDefinition.QualifiedDependencies).SelectMany((IQualifiedDependency t) => t.QualifiedObjects.Where((IQualifiedObject u) => u is Definition).Cast<Definition>()).SelectMany((Definition t) => (t.File.Envoy as SourceFileReference).SingleItemAsEnumerable())
				.Concat(sourceFileReferences)
			where t?.Persistent ?? false
			select t).Distinct().ToList();
		if (list.Except(sourceFileReferences).Any())
		{
			return ExpandToIncludeDependencies(list);
		}
		return list;
	}

	private IEnumerable<DefinitionReference> GetExternalFileDependenciesForSourceFileReferences(IEnumerable<SourceFileReference> sourceFileReferences)
	{
		List<string> source = (from t in (from t in sourceFileReferences.SelectMany((SourceFileReference t) => (from u in t.Definition.GetDescendantsBreadthFirst(null)
					where u is ConfigurableMethodTerminal
					select u).Cast<ConfigurableMethodTerminal>())
				select ProjectImportDependencyRedirector.GetExternalFileDependencyForTerminal(t)).Distinct()
			where t != null
			select t).ToList();
		return (from t in source.Select((string t) => ArbitraryFileHelper.FindEnvoyInProject(t)).Distinct()
			where t != null
			select t).Cast<DefinitionReference>().ToList();
	}

	public void ExportEnvoys(IEnumerable<Envoy> envoysToExport, bool dontZipSingleImageSoundFile, ExportComplete exportComplete)
	{
		if (exportComplete == null)
		{
			throw new ArgumentNullException("exportComplete");
		}
		try
		{
			IEnumerable<DefinitionReference> source = envoysToExport.Where((Envoy t) => t is DefinitionReference).Cast<DefinitionReference>();
			List<SourceFileReference> sourceFileReferences = source.Where((DefinitionReference t) => t is SourceFileReference && ((SourceFileReference)t).Persistent).Cast<SourceFileReference>().ToList();
			List<DefinitionReference> externalFileEnvoys = source.Where((DefinitionReference t) => t != null && t.Definition is ExternalFileType).Cast<DefinitionReference>().ToList();
			if (!sourceFileReferences.Concat(externalFileEnvoys).Any())
			{
				exportComplete(success: false, null, null, null);
			}
			foreach (SourceFileReference item in sourceFileReferences)
			{
				if (!item.ReferencedFileLoaded)
				{
					item.BeginGetSourceFile(null, null);
				}
			}
			EditorHelpers.PerformActionWhenNoLoadsPending(source.First().Project, () =>
			{
				try
				{
					sourceFileReferences = new List<SourceFileReference>(ExpandToIncludeDependencies(sourceFileReferences));
					externalFileEnvoys = externalFileEnvoys.Concat(GetExternalFileDependenciesForSourceFileReferences(sourceFileReferences)).Distinct().ToList();
					if (sourceFileReferences.Where((SourceFileReference t) => !t.ReferencedFileLoaded).Any())
					{
						throw new InvalidOperationException("Can't load one of the files being exported");
					}
					MemoryStream memoryStream = new MemoryStream();
					try
					{
						if (dontZipSingleImageSoundFile && !sourceFileReferences.Any() && externalFileEnvoys.Count == 1)
						{
							DefinitionReference definitionReference = externalFileEnvoys.First();
							MemoryStream readableStream = ((ExternalFileType)definitionReference.Definition).GetReadableStream();
							exportComplete(success: true, null, definitionReference.Name.ToString(), readableStream);
						}
						else
						{
							using (ZipFile zipFile = new ZipFile(memoryStream)
							{
								IsStreamOwner = false
							})
							{
								zipFile.EntryFactory = new InMemoryEntryFactory();
								zipFile.BeginUpdate();
								foreach (SourceFileReference item2 in sourceFileReferences)
								{
									string blockDefinitionNameFromProgramName = BlockCollectionModel.GetBlockDefinitionNameFromProgramName(item2.Name.ToString());
									if (ArbitraryFileHelper.DoesFileExistInProject(blockDefinitionNameFromProgramName))
									{
										externalFileEnvoys.Add((DefinitionReference)ArbitraryFileHelper.FindEnvoyInProject(blockDefinitionNameFromProgramName));
									}
									using MemoryStream memoryStream2 = new MemoryStream();
									item2.ReferencedFile.Save(memoryStream2);
									string envoyExportPath = GetEnvoyExportPath(item2);
									zipFile.Add(new InMemoryStaticDataSource(memoryStream2.ToArray()), envoyExportPath);
									X3DocumentSettings x3DocumentSettings = (X3DocumentSettings)item2.Children.Where((Element t) => t is X3DocumentSettings).SingleOrDefault();
									if (x3DocumentSettings != null)
									{
										string entryName = envoyExportPath + ".ev3ds";
										IModelGenerator modelGenerator = x3DocumentSettings.CreateGenerator();
										using MemoryStream memoryStream3 = new MemoryStream();
										modelGenerator.Initialize(memoryStream3, null);
										modelGenerator.Generate(x3DocumentSettings, null);
										zipFile.Add(new InMemoryStaticDataSource(memoryStream3.ToArray()), entryName);
									}
								}
								foreach (DefinitionReference item3 in externalFileEnvoys)
								{
									using MemoryStream memoryStream4 = ((ExternalFileType)item3.Definition).GetReadableStream();
									using MemoryStream memoryStream5 = new MemoryStream();
									bool flag = false;
									if (Path.GetExtension(item3.Name.ToString()) == ".mbxml")
									{
										XDocument xDocument = XDocument.Load(memoryStream4);
										memoryStream4.Position = 0L;
										XAttribute xAttribute = xDocument.Root.Element("PolyGroups").Element("PolyGroup").Attribute("Name");
										if (xAttribute != null)
										{
											xAttribute.Remove();
											flag = true;
											xDocument.Save(memoryStream5);
											memoryStream5.Position = 0L;
										}
									}
									MemoryStream memoryStream6 = (flag ? memoryStream5 : memoryStream4);
									zipFile.Add(new InMemoryStaticDataSource(memoryStream6.ToArray()), GetEnvoyExportPath(item3));
								}
								zipFile.CommitUpdate();
							}
							MemoryStream memoryStream7 = memoryStream;
							memoryStream = null;
							exportComplete(success: true, null, null, memoryStream7);
						}
					}
					finally
					{
						memoryStream?.Dispose();
					}
				}
				catch (Exception errorInfo2)
				{
					exportComplete(success: false, errorInfo2, null, null);
				}
			});
		}
		catch (Exception errorInfo)
		{
			exportComplete(success: false, errorInfo, null, null);
		}
	}

	private static bool PathExtensionEquals(string path, string extension)
	{
		return Path.GetExtension(path).Equals(extension, StringComparison.OrdinalIgnoreCase);
	}

	private IEnumerable<string> GetImportableThings(IEnumerable<string> paths)
	{
		List<string> uppercaseExtensions = ImportableFileExtensions.Select((string u) => u.ToUpperInvariant()).ToList();
		return paths.Where((string t) =>
		{
			string extension = Path.GetExtension(t);
			return uppercaseExtensions.Contains(extension.ToUpperInvariant());
		});
	}

	private bool IsImportableExternalFile(string path)
	{
		return ImportableExternalFileExtensions.Select((string t) => t.ToUpperInvariant()).Contains(Path.GetExtension(path).ToUpperInvariant());
	}

	private bool IsImportableSourceFile(string path)
	{
		return ImportableSourceFileExtensions.Select((string t) => t.ToUpperInvariant()).Contains(Path.GetExtension(path).ToUpperInvariant());
	}

	private bool IsExpectedFileExtension(string path)
	{
		return ExpectedFileExtensions.Select((string t) => t.ToUpperInvariant()).Contains(Path.GetExtension(path).ToUpperInvariant());
	}

	public void ImportTopLevelStreams(Dictionary<string, Stream> pathToStreamDictionary)
	{
		List<string> dependencyNames = (from t in GetImportableThings(pathToStreamDictionary.Keys)
			select Path.GetFileName(t)).ToList();
		ProjectImportDependencyRedirector.StartRedirectionForTheseDependencies(dependencyNames);
		try
		{
			List<KeyValuePair<string, Stream>> source = pathToStreamDictionary.Where((KeyValuePair<string, Stream> t) => !Enumerable.Contains(t.Key, Path.DirectorySeparatorChar)).ToList();
			IEnumerable<KeyValuePair<string, Stream>> enumerable = source.Where((KeyValuePair<string, Stream> t) => IsImportableExternalFile(t.Key));
			IEnumerable<KeyValuePair<string, Stream>> enumerable2 = source.Where((KeyValuePair<string, Stream> t) => IsImportableSourceFile(t.Key));
			IEnumerable<KeyValuePair<string, Stream>> enumerable3 = source.Where((KeyValuePair<string, Stream> t) => PathExtensionEquals(t.Key, ".ev3s"));
			foreach (KeyValuePair<string, Stream> item in enumerable)
			{
				string key = item.Key;
				Stream value = item.Value;
				MemoryStream memoryStream = null;
				try
				{
					string relativeFilePath;
					if (PathExtensionEquals(key, ".mbxml"))
					{
						string redirectedDependency = ProjectImportDependencyRedirector.GetRedirectedDependency(BlockCollectionModel.GetProgramNameFromBlockDefinitionName(key));
						relativeFilePath = BlockCollectionModel.GetBlockDefinitionNameFromProgramName(redirectedDependency);
					}
					else
					{
						relativeFilePath = ProjectImportDependencyRedirector.GetRedirectedDependency(key);
					}
					memoryStream = new MemoryStream();
					value.CopyTo(memoryStream);
					DefinitionReference definitionReference = ArbitraryFileHelper.AddFileToProject(relativeFilePath, memoryStream);
					if (definitionReference != null)
					{
						memoryStream = null;
					}
				}
				finally
				{
					memoryStream?.Dispose();
				}
			}
			BlockCollectionModel.RefreshMyBlocks();
			foreach (KeyValuePair<string, Stream> item2 in enumerable2)
			{
				string key2 = item2.Key;
				string dependencyDirectory = key2 + ".ev3ed" + Path.DirectorySeparatorChar;
				IEnumerable<KeyValuePair<string, Stream>> enumerable4 = pathToStreamDictionary.Where((KeyValuePair<string, Stream> t) => t.Key.StartsWith(dependencyDirectory, StringComparison.Ordinal) && PathExtensionEquals(t.Key, ".ev3p"));
				SourceFileReference parent = ImportSourceFile(item2, null, pathToStreamDictionary);
				foreach (KeyValuePair<string, Stream> item3 in enumerable4)
				{
					ImportSourceFile(item3, parent, pathToStreamDictionary);
				}
			}
			foreach (KeyValuePair<string, Stream> item4 in enumerable3)
			{
				Stream value2 = item4.Value;
				MemoryStream memoryStream2 = null;
				try
				{
					memoryStream2 = new MemoryStream();
					value2.CopyTo(memoryStream2);
					using ZipFile zipFile = new ZipFile(memoryStream2);
					memoryStream2 = null;
					Dictionary<string, Stream> dictionary = new Dictionary<string, Stream>();
					foreach (ZipEntry item5 in zipFile)
					{
						if (item5.IsFile)
						{
							string key3 = item5.Name.Replace('/', Path.DirectorySeparatorChar);
							dictionary[key3] = zipFile.GetInputStream(item5);
						}
					}
					ImportTopLevelStreams(dictionary);
				}
				finally
				{
					memoryStream2?.Dispose();
				}
			}
			foreach (KeyValuePair<string, Stream> item6 in source.Where((KeyValuePair<string, Stream> t) => !IsExpectedFileExtension(t.Key)))
			{
				string key4 = item6.Key;
				X3Log.DebugLog.Assert(condition: false, " Unexpected extension for import: " + Path.GetExtension(key4));
			}
		}
		finally
		{
			ProjectImportDependencyRedirector.EndRedirectionForTheseDependencies(dependencyNames);
		}
	}

	private SourceFileReference ImportSourceFile(KeyValuePair<string, Stream> sourceFileToImport, Envoy parent, Dictionary<string, Stream> pathToStreamDictionary)
	{
		string redirectedDependency = ProjectImportDependencyRedirector.GetRedirectedDependency(Path.GetFileName(sourceFileToImport.Key));
		if (DocumentManager.TryImportFile(redirectedDependency, sourceFileToImport.Value, parent, openEditor: false))
		{
			SourceFileReference sourceFileReference = ArbitraryFileHelper.FindEnvoyInProject(redirectedDependency) as SourceFileReference;
			if (sourceFileReference != null)
			{
				using (IActiveTransaction activeTransaction = DocumentManager.ActiveProject.TransactionManager.BeginTransaction("Import", TransactionPurpose.User))
				{
					sourceFileReference.FullStoragePath = redirectedDependency;
					activeTransaction.Commit();
				}
				string key = sourceFileToImport.Key + ".ev3ds";
				if (pathToStreamDictionary.ContainsKey(key))
				{
					X3DocumentSettingsParser x3DocumentSettingsParser = Host.CreateInstance<X3DocumentSettingsParser>();
					x3DocumentSettingsParser.Initialize(pathToStreamDictionary[key], default);
					ModelParserResult modelParserResult = x3DocumentSettingsParser.Parse();
					if (!modelParserResult.HasErrors)
					{
						using IActiveTransaction activeTransaction2 = DocumentManager.ActiveProject.TransactionManager.BeginTransaction("Import", TransactionPurpose.User);
						sourceFileReference.Children.Add(modelParserResult.RootElement);
						activeTransaction2.Commit();
					}
					else
					{
						X3Log.DebugLog.Assert(condition: false, " Failed importing X3DocumentSettings for " + sourceFileToImport.Key);
					}
				}
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, " Can't find envoy for imported file");
			}
			return sourceFileReference;
		}
		X3Log.DebugLog.Assert(condition: false, " TryImportFile failed");
		return null;
	}
}
