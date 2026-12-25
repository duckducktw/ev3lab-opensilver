using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model;

public class X3Deployment
{
	private class ErrorStringGenerator
	{
		private List<Tuple<Predicate<Message>, string>> _conditionsAndErrorStrings = new List<Tuple<Predicate<Message>, string>>();

		public void AddConditionAndErrorString(Predicate<Message> predicate, string errorString)
		{
			_conditionsAndErrorStrings.Add(new Tuple<Predicate<Message>, string>(predicate, errorString));
		}

		public string Generate(VIDocument viDocument)
		{
			IEnumerable<Message> source = viDocument.SourceFile.AllMessages.Where((Message t) => t.Severity == MessageSeverity.Error);
			foreach (Tuple<Predicate<Message>, string> conditionAndErrorString in _conditionsAndErrorStrings)
			{
				Func<Message, bool> predicate = (Message t) => conditionAndErrorString.Item1(t);
				if (source.Where(predicate).Any())
				{
					return ": " + conditionAndErrorString.Item2;
				}
			}
			return string.Empty;
		}
	}

	private IDocumentManager _documentManager;

	private IUserInterface _userInterface;

	private IProvideProjectDeploymentInfo _projectDeploymentInfo;

	private ArbitraryFileHelper _arbitraryFileHelper;

	private ConfigTokens _configTokens;

	private UserVisibleHelper _userVisibleHelper;

	private List<string> _filesThatFailedToDeploy;

	private DeviceModel _deviceModel;

	private DeploymentType _deploymentType;

	private string _appNameOverride;

	private KeyValuePair<SourceFileDocument, VIDocument> _documentPairToRun;

	private IEnumerable<KeyValuePair<SourceFileDocument, VIDocument>> _documentsAndSelvesOrCompanions;

	private string _deployedPathPrefix;

	private Dictionary<string, byte[]> _brickPathsToBuffers = new Dictionary<string, byte[]>();

	private ErrorStringGenerator _errorStringGenerator;

	private IEnumerable<string> _myBlocks;

	public static readonly string RunSelectedVIName = "___RunSelected.ev3p";

	private static readonly QualifiedName _runSelectedVIQualifiedName = new QualifiedName(RunSelectedVIName);

	public X3Deployment(ICompositionHost host, DeploymentType deploymentType, string appNameOverride)
	{
		_myBlocks = from b in host.GetExportedValue<BlockCollectionModel>().Blocks
			where b.BlockFamily == BlockFamily.My
			select b.LongDisplayName;
		_documentManager = host.GetExportedValue<IDocumentManager>();
		_userInterface = host.GetExportedValue<IUserInterface>();
		_projectDeploymentInfo = host.GetExportedValue<IProvideProjectDeploymentInfo>();
		_arbitraryFileHelper = host.GetExportedValue<ArbitraryFileHelper>();
		_deviceModel = host.GetExportedValue<DeviceModel>();
		_configTokens = host.GetExportedValue<ConfigTokens>();
		_userVisibleHelper = host.GetExportedValue<UserVisibleHelper>();
		_deploymentType = deploymentType;
		_appNameOverride = appNameOverride;
		_documentPairToRun = new KeyValuePair<SourceFileDocument, VIDocument>(null, null);
		_documentsAndSelvesOrCompanions = null;
		_filesThatFailedToDeploy = null;
		string text = ((_appNameOverride != null) ? _appNameOverride : _projectDeploymentInfo.DeploymentFolderName) + "/";
		if (_deploymentType == DeploymentType.Application)
		{
			_deployedPathPrefix = "Applications/" + text;
		}
		else
		{
			_deployedPathPrefix = "Projects/" + text;
		}
		_errorStringGenerator = CreateAndInitializeErrorStringGenerator();
	}

	public bool ShouldDeploy(SourceFileReference sourceFileReference)
	{
		if (sourceFileReference.Parent is TargetEnvoy && (_configTokens.TeacherVersion || !X3DocumentSettings.IsEnvoyTeacherOnlyFile(sourceFileReference)) && (!X3DocumentSettings.IsEnvoyHiddenDependency(sourceFileReference) || sourceFileReference.Name == _runSelectedVIQualifiedName))
		{
			return !_userVisibleHelper.IsDataloggingAndDataloggingNotAllowed(sourceFileReference);
		}
		return false;
	}

	public void StartDownload()
	{
		_deviceModel.IsDeploying = true;
		IEnumerable<SourceFileReference> thingsToEnsureLoad = from t in _documentManager.ActiveProject.GetDescendantsBreadthFirst(null).OfType<SourceFileReference>()
			where (t.DocumentTypeIdentifier == "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument" || t.DocumentTypeIdentifier == "NationalInstruments.X3.DataLogExperiment.DataServices.DataLogExperiment") && ShouldDeploy(t)
			select t;
		switch (_deploymentType)
		{
		case DeploymentType.Application:
			if (_userInterface.ActiveDocument == null)
			{
				throw new InvalidOperationException("Trying to deploy app without active document");
			}
			thingsToEnsureLoad = thingsToEnsureLoad.Where((SourceFileReference t) => t == _userInterface.ActiveDocument.Envoy);
			break;
		case DeploymentType.RunSelected:
			thingsToEnsureLoad = thingsToEnsureLoad.Where((SourceFileReference t) => t.Name == _runSelectedVIQualifiedName);
			break;
		default:
			thingsToEnsureLoad = thingsToEnsureLoad.Where((SourceFileReference t) => t.Name != _runSelectedVIQualifiedName);
			break;
		}
		foreach (SourceFileReference item in thingsToEnsureLoad)
		{
			if (!item.ReferencedFileLoaded)
			{
				item.BeginGetSourceFile(null, null);
			}
		}
		EditorHelpers.PerformActionWhenNoLoadsPending(_documentManager.ActiveProject, () =>
		{
			DeployOnceAllFilesLoaded(thingsToEnsureLoad);
		});
	}

	private void DeployOnceAllFilesLoaded(IEnumerable<SourceFileReference> sourceToDeploy)
	{
		IEnumerable<SourceFileReference> source = sourceToDeploy.Where((SourceFileReference t) => !t.ReferencedFileLoaded);
		if (source.Any())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.DeploymentUnableToLoadDocumentError + Environment.NewLine + string.Join(Environment.NewLine, source.Select((SourceFileReference t) => t.Name)));
		}
		IEnumerable<VIDocument> vis = from t in sourceToDeploy
			where t.Definition is VirtualInstrument
			select (VIDocument)_documentManager.BindDocument(t);
		IEnumerable<SourceFileDocument> sourceToDeployCompanionsInstead = from t in sourceToDeploy
			where t.Definition is IProvideScriptingCompanion
			select (SourceFileDocument)_documentManager.BindDocument(t);
		List<VIDocument> scriptingCompanions = new List<VIDocument>();
		IEnumerator<SourceFileDocument> enumerator = sourceToDeployCompanionsInstead.GetEnumerator();
		Action action = null;
		action = () =>
		{
			X3Log.DebugLog.Assert(!_documentManager.ActiveProject.LoadsPending, "Warning: Loads should never be pending here");
			if (enumerator.MoveNext())
			{
				SourceFileDocument current = enumerator.Current;
				IProvideScriptingCompanion provideScriptingCompanion = (IProvideScriptingCompanion)current.SourceFileReference.Definition;
				provideScriptingCompanion.EnsureScriptingCompanionExists();
				provideScriptingCompanion.ScriptCompanionVI();
				VIDocument vIDocument = (VIDocument)_documentManager.BindDocument(provideScriptingCompanion.ScriptingCompanion.File.Envoy);
				vIDocument.CompilerService.Compile();
				scriptingCompanions.Add(vIDocument);
				EditorHelpers.PerformActionWhenNoLoadsPending(_documentManager.ActiveProject, action);
			}
			else
			{
				IEnumerable<KeyValuePair<SourceFileDocument, VIDocument>> first = vis.Cast<SourceFileDocument>().Zip(vis);
				IEnumerable<KeyValuePair<SourceFileDocument, VIDocument>> second = sourceToDeployCompanionsInstead.Zip(scriptingCompanions);
				_documentsAndSelvesOrCompanions = first.Concat(second);
				DeployOnceAllFilesLoadedCore();
			}
		};
		EditorHelpers.PerformActionWhenNoLoadsPending(_documentManager.ActiveProject, action);
	}

	private void DeployOnceAllFilesLoadedCore()
	{
		if (!AddBrickExecutablesAndReturnSuccess())
		{
			_deviceModel.IsDeploying = false;
			_deviceModel.RunPending = false;
		}
		else
		{
			AddBrickSoundsAndImages();
			DownloadFiles();
		}
	}

	private ErrorStringGenerator CreateAndInitializeErrorStringGenerator()
	{
		ErrorStringGenerator errorStringGenerator = new ErrorStringGenerator();
		errorStringGenerator.AddConditionAndErrorString((Message t) => t.Category == "Recursion", MessagesWarningsErrors.DeploymentRecursiveMyBlock);
		errorStringGenerator.AddConditionAndErrorString((Message t) => t.FormattedText == "X3UnlimitedDatalogInMyBlock", MessagesWarningsErrors.DatalogBlockInMyBlock);
		errorStringGenerator.AddConditionAndErrorString((Message t) => t.Category == "Linking", MessagesWarningsErrors.BlockMissingError);
		errorStringGenerator.AddConditionAndErrorString((Message t) => t.FormattedText == StructureSpecificUserMessages.CaseRangeOverlap.Description, MessagesWarningsErrors.DuplicateCaseError);
		errorStringGenerator.AddConditionAndErrorString((Message t) => t.FormattedText == StructureSpecificUserMessages.CaseWithNoRange.Description, MessagesWarningsErrors.CaseHasInvalidValueError);
		errorStringGenerator.AddConditionAndErrorString((Message t) => t.FormattedText == StructureSpecificUserMessages.RangeCaseSelectorTypeMismatch.Description, MessagesWarningsErrors.CaseHasInvalidValueError);
		return errorStringGenerator;
	}

	private bool AddBrickExecutablesAndReturnSuccess()
	{
		List<string> list = new List<string>();
		List<SourceFileDocument> list2 = new List<SourceFileDocument>();
		bool flag = _myBlocks.Contains(Path.GetFileNameWithoutExtension(_userInterface.ActiveDocument.DocumentName));
		X3Log.DebugLog.Assert(_deviceModel != null, "Warning: _deviceModel is null");
		X3Log.DebugLog.Assert(_deviceModel.ExecutionVIPathToBrickPath != null, "Warning: _deviceModel.ExecutionVIPathToBrickPath is null");
		_deviceModel.ExecutionVIPathToBrickPath.Clear();
		X3Log.DebugLog.Assert(_documentsAndSelvesOrCompanions != null, "Warning: _documentsAndSelvesOrCompanions is null");
		foreach (KeyValuePair<SourceFileDocument, VIDocument> item in _documentsAndSelvesOrCompanions.OrderBy((KeyValuePair<SourceFileDocument, VIDocument> t) => t.Key == _userInterface.ActiveDocument))
		{
			VIDocument value = item.Value;
			X3Log.DebugLog.Assert(value != null, "Warning: viDocument is null");
			X3Log.DebugLog.Assert(value.CompilerService != null, "Warning: viDocument.CompilerService is null");
			X3Log.DebugLog.Assert(item.Key != null, "Warning: documentAndSelfOrCompanion.Key is null");
			value.CompilerService.Compile();
			ExecutionAndDebugVI executionAndDebugVI = (ExecutionAndDebugVI)value.CompilerService.ExecutionVI;
			if (executionAndDebugVI == null || value.CompilerService.HasSourceErrors())
			{
				string text = string.Empty;
				SourceFileReference sourceFileReference = item.Key.SourceFileReference;
				if (sourceFileReference != null)
				{
					text = sourceFileReference.Name.ToString();
				}
				X3Log.DebugLog.Assert(value.VirtualInstrument != null, "Warning: viDocument.VirtualInstrument is null");
				text += _errorStringGenerator.Generate(value);
				list.Add(text);
				X3Log.DebugLog.WriteLine("Failed to compile " + sourceFileReference.Name);
				value.SourceFile.AllMessages.ForEach((Message m) =>
				{
					X3Log.DebugLog.WriteLine(m.FormattedText);
				});
				continue;
			}
			executionAndDebugVI.HackExecutionDoesNotDeployFiles = true;
			X3Log.DebugLog.Assert(executionAndDebugVI.DeployedPackage != null, "Warning: ExVi.DeployedPackage is null");
			BuiltPackage package = executionAndDebugVI.DeployedPackage.Package;
			X3Log.DebugLog.Assert(package != null, "Warning: package is null");
			X3Log.DebugLog.Assert(package.BuiltPackageIdentity != null, "Warning: package.BuiltPackageIdentity is null");
			X3Log.DebugLog.Assert(package.BuiltPackageIdentity != null, "Warning: package.BuiltPackageIdentity is null");
			string text2;
			string key;
			string runtimeType = _deviceModel.ConnectedDevice?.RuntimeType ?? "EV3";
			if (_deploymentType == DeploymentType.Application)
			{
				text2 = _deployedPathPrefix + ((_appNameOverride != null) ? _appNameOverride : _projectDeploymentInfo.DeploymentFolderName) + ((runtimeType == "NXT") ? ".rxe" : ".rbf");
				key = _deployedPathPrefix + package.BuiltPackageIdentity.Name;
			}
			else
			{
				X3Log.DebugLog.Assert(item.Key.DocumentName != null, "Warning: documentAndSelfOrCompanion.Key.DocumentName is null");
				if (runtimeType == "NXT")
				{
					text2 = Path.GetFileNameWithoutExtension(item.Key.DocumentName) + ".rxe";
					key = package.BuiltPackageIdentity.Name;
				}
				else
				{
					text2 = _deployedPathPrefix + Path.GetFileNameWithoutExtension(item.Key.DocumentName) + ".rbf";
					key = _deployedPathPrefix + package.BuiltPackageIdentity.Name;
				}
			}
			if (_deviceModel.ExecutionVIPathToBrickPath.ContainsValue(text2) || _deviceModel.ExecutionVIPathToBrickPath.ContainsKey(key))
			{
				list2.Add(item.Key);
				continue;
			}
			_deviceModel.ExecutionVIPathToBrickPath[key] = text2;
			if (_deploymentType == DeploymentType.RunSelected || item.Key == _userInterface.ActiveDocument)
			{
				_documentPairToRun = item;
			}
			if (_deploymentType == DeploymentType.Download)
			{
				_brickPathsToBuffers[text2] = package.GetBinary();
				continue;
			}
			bool flag2 = _myBlocks.Contains(Path.GetFileNameWithoutExtension(package.TopViName));
			if (flag)
			{
				if (_userInterface.ActiveDocument.DocumentName.Equals(package.TopViName) || _deploymentType == DeploymentType.RunSelected)
				{
					_brickPathsToBuffers[text2] = package.GetBinary();
				}
			}
			else if (!flag2)
			{
				_brickPathsToBuffers[text2] = package.GetBinary();
			}
		}
		return DoErrorReportingAndReturnSuccess(list, list2);
	}

	private static bool DoErrorReportingAndReturnSuccess(List<string> programsThatFailedToCompile, List<SourceFileDocument> programsThatCantBeDownloadedBecauseOfDuplicateName)
	{
		if (programsThatFailedToCompile.Any())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.DeploymentUnableToCompileError + Environment.NewLine + string.Join(Environment.NewLine, programsThatFailedToCompile));
			return false;
		}
		if (programsThatCantBeDownloadedBecauseOfDuplicateName.Any())
		{
			MessageDialog.ShowError(MessagesWarningsErrors.DeploymentDuplicateNameError1 + Environment.NewLine + MessagesWarningsErrors.DeploymentDuplicateNameError2 + Environment.NewLine + string.Join(Environment.NewLine, programsThatCantBeDownloadedBecauseOfDuplicateName.Select((SourceFileDocument t) => (t.SourceFileReference != null) ? t.SourceFileReference.Name.ToString() : string.Empty)));
			return false;
		}
		return true;
	}

	private void AddBrickSoundsAndImages()
	{
		IEnumerable<string> fileNamesInProject = _arbitraryFileHelper.GetFileNamesInProject();
		X3Log.DebugLog.Assert(fileNamesInProject != null, "Warning: files is null");
		foreach (string item in fileNamesInProject)
		{
			X3Log.DebugLog.Assert(item != null, "fileName is null");
			if ((item != null && item.EndsWith(".rgf", StringComparison.OrdinalIgnoreCase)) || item.EndsWith(".rsf", StringComparison.OrdinalIgnoreCase) || item.EndsWith(".rso", StringComparison.OrdinalIgnoreCase) || item.EndsWith(".ric", StringComparison.OrdinalIgnoreCase))
			{
				MemoryStream memoryStream = _arbitraryFileHelper.ReadFileFromProject(item);
				X3Log.DebugLog.Assert(memoryStream != null, "Warning: stream is null");
				memoryStream.Position = 0L;
				byte[] array = new byte[memoryStream.Length];
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				string rt = _deviceModel.ConnectedDevice?.RuntimeType ?? "EV3";
				if (rt == "NXT" && item.EndsWith(".rsf", StringComparison.OrdinalIgnoreCase))
				{
					string text = item.Remove(item.Length - 4) + ".rso";
					_brickPathsToBuffers[_deployedPathPrefix + text] = array;
				}
				else if (rt == "NXT" && item.EndsWith(".rgf", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = item.Remove(item.Length - 4) + ".ric";
					byte[] value = RGFhelper.Convert2RIC(array);
					_brickPathsToBuffers[_deployedPathPrefix + text2] = value;
				}
				else
				{
					_brickPathsToBuffers[_deployedPathPrefix + item] = array;
				}
			}
		}
	}

	private void DownloadFiles()
	{
		X3Log.DebugLog.WriteLine("Started downloading files to brick");
		// OpenSilver/WASM port: when no physical brick is connected in browser, save compiled .rbf/.rxe to MEMFS and report cleanly
		if (OperatingSystem.IsBrowser() && !_deviceModel.IsDeviceSelected)
		{
			const string outRoot = "/LEGO/Projects/Compiled";
			Directory.CreateDirectory(outRoot);
			List<string> summary = new List<string>();
			List<KeyValuePair<string, byte[]>> compiledFiles = new List<KeyValuePair<string, byte[]>>();
			foreach (KeyValuePair<string, byte[]> kvp in _brickPathsToBuffers)
			{
				string rel = kvp.Key.Replace('\\', '/').TrimStart('/');
				string dest = Path.Combine(outRoot, rel);
				string dir = Path.GetDirectoryName(dest);
				if (!string.IsNullOrEmpty(dir))
				{
					Directory.CreateDirectory(dir);
				}
				File.WriteAllBytes(dest, kvp.Value);
				compiledFiles.Add(new KeyValuePair<string, byte[]>(dest, kvp.Value));
				try
				{
					string b64 = Convert.ToBase64String(kvp.Value);
					OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3IdbSaveFile && window.ev3IdbSaveFile($0, $1)", dest, b64);
				}
				catch { }
				string line = $"{rel} ({kvp.Value.Length} bytes)";
				summary.Add(line);
				Console.WriteLine("[COMPILE] " + line);
			}
			_deviceModel.IsDeploying = false;
			_deviceModel.RunPending = false;
			string msg = summary.Count > 0
				? "Compiled successfully (no physical EV3 brick connected in browser):\n" + string.Join("\n", summary)
				: "Compilation completed with no output files (no physical EV3 brick connected in browser).";
			if (compiledFiles.Count > 0)
			{
				var primary = compiledFiles.OrderByDescending(f => f.Key.EndsWith(".rbf", StringComparison.OrdinalIgnoreCase) || f.Key.EndsWith(".rxe", StringComparison.OrdinalIgnoreCase)).ThenByDescending(f => f.Value.Length).First();
				Action downloadPrimary = () =>
				{
					try
					{
						string name = Path.GetFileName(primary.Key);
						string b64 = Convert.ToBase64String(primary.Value);
						OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3DownloadBase64 && window.ev3DownloadBase64($0, $1, $2)", name, b64, "application/octet-stream");
					}
					catch { }
				};
				if (compiledFiles.Count > 1)
				{
					Action downloadZip = () =>
					{
						try
						{
							using var ms = new MemoryStream();
							using (var zip = new System.IO.Compression.ZipArchive(ms, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
							{
								foreach (var cf in compiledFiles)
								{
									var entry = zip.CreateEntry(Path.GetFileName(cf.Key));
									using var es = entry.Open();
									es.Write(cf.Value, 0, cf.Value.Length);
								}
							}
							string b64 = Convert.ToBase64String(ms.ToArray());
							OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3DownloadBase64 && window.ev3DownloadBase64($0, $1, $2)", "CompiledPrograms.zip", b64, "application/zip");
						}
						catch { }
					};
					MessageDialog.ShowMessage(msg, "Download .rbf", downloadPrimary, "Download All (.zip)", downloadZip, GeneralEditor.OkButton, null, null);
				}
				else
				{
					MessageDialog.ShowMessage(msg, "Download .rbf", downloadPrimary, GeneralEditor.OkButton, null, null);
				}
			}
			else
			{
				MessageDialog.ShowMessage(msg);
			}
			return;
		}
		if (_deploymentType != DeploymentType.RunSelected)
		{
			_deviceModel.IssueQueuedRequest(new CleanProjectDirectoryRequest
			{
				StorageLocation = null,
				ProjectDirectory = _deployedPathPrefix,
				FileNames = _brickPathsToBuffers.Keys.ToList()
			}, null);
		}
		_filesThatFailedToDeploy = new List<string>();
		foreach (KeyValuePair<string, byte[]> brickPathsToBuffer in _brickPathsToBuffers)
		{
			DownloadFile(brickPathsToBuffer.Key, brickPathsToBuffer.Value, brickPathsToBuffer.Key == _brickPathsToBuffers.Last().Key);
		}
	}

	private void DeploymentFinished()
	{
		X3Log.DebugLog.WriteLine("Finished downloading files to brick");
		if (_filesThatFailedToDeploy.Any())
		{
			MessageDialog.ShowError(string.Join(Environment.NewLine, _filesThatFailedToDeploy));
			_deviceModel.IsDeploying = false;
			_deviceModel.RunPending = false;
			return;
		}
		if (!_deviceModel.IsDeviceSelected)
		{
			_deviceModel.IsDeploying = false;
			_deviceModel.RunPending = false;
			return;
		}
		_deviceModel.IssueQueuedRequest(new DownloadCompleteRequest(), (object sender, RequestCompletedEventArgs args) =>
		{
			if (_deploymentType == DeploymentType.Application)
			{
				if (args.Error != null || args.Cancelled)
				{
					MessageDialog.ShowMessage(MessagesWarningsErrors.AppDownloadFailedError);
				}
				else
				{
					MessageDialog.ShowMessage(MessagesWarningsErrors.AppDownloadSuccessfulMessage);
				}
			}
		});
		if ((_deploymentType == DeploymentType.DownloadAndRun || _deploymentType == DeploymentType.RunSelected) && _documentPairToRun.Value != null)
		{
			_deviceModel.RunningVIDocument = _documentPairToRun.Value;
			IExecutionVI executionVI = _deviceModel.RunningVIDocument.CompilerService.ExecutionVI;
			if (executionVI != null)
			{
				if (_documentPairToRun.Key is IRequirePreRunNotification requirePreRunNotification)
				{
					requirePreRunNotification.GoingToRun(() =>
					{
						_deviceModel.RunExecutionVI(executionVI);
					});
				}
				else
				{
					_deviceModel.RunExecutionVI(executionVI);
				}
			}
			else
			{
				_deviceModel.RunPending = false;
				_deviceModel.RunningVIDocument = null;
				X3Log.DebugLog.WriteLine("executionVI is null by the time we have deployed everything...");
				MessageDialog.ShowMessage(MessagesWarningsErrors.CannotRunDueToChangesMadeDuringDeployment);
			}
		}
		_deviceModel.IsDeploying = false;
	}

	private void DownloadFile(string filename, byte[] buffer, bool lastFile)
	{
		DownloadFileToDeviceRequest downloadFileToDeviceRequest = new DownloadFileToDeviceRequest();
		downloadFileToDeviceRequest.FilePath = filename;
		downloadFileToDeviceRequest.Data = buffer;
		downloadFileToDeviceRequest.Overwrite = true;
		DownloadFileToDeviceRequest request = downloadFileToDeviceRequest;
		_deviceModel.IssueQueuedRequest(request, (object theSender, RequestCompletedEventArgs e) =>
		{
			if (e.Error != null || e.Cancelled || ((DownloadFileToDeviceResponse)e.Response).Error)
			{
				string format = ((!((DownloadFileToDeviceResponse)e.Response).InsufficientStorage) ? (MessagesWarningsErrors.DeployFileError + " " + MessagesWarningsErrors.ErrorCodeLabel + ((DownloadFileToDeviceResponse)e.Response).ErrorCode) : MessagesWarningsErrors.BrickOutOfMemoryError);
				_filesThatFailedToDeploy.Add(string.Format(CultureInfo.InvariantCulture, format, new object[1] { filename }));
			}
			if (lastFile)
			{
				DeploymentFinished();
			}
		});
	}
}
