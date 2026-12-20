using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.Core.TestUtilities;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.CompilerAutomatedTest;

public class AutomatedTest
{
	private List<SourceFileReference> VIReferences { get; set; }

	private VIDocument CurrentVI { get; set; }

	private int NumberTestsPassed { get; set; }

	private byte[] LastReadBuffer { get; set; }

	private List<string> Failures { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public IBrickServerClient BrickServerClient { get; set; }

	public void RunCompilerTests()
	{
		VIReferences = (from t in DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<SourceFileReference>()
			where t.DocumentTypeIdentifier == "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument" && DeviceModel.ShouldDeploy(t)
			select t).ToList();
		Failures = new List<string>();
		EnumerableWorkItem workItem = new EnumerableWorkItem(RunTest);
		MiniTestHarness miniTestHarness = new MiniTestHarness();
		miniTestHarness.EnqueueWorkItem(workItem);
		miniTestHarness.EnqueueTestComplete();
		miniTestHarness.TestFinished += TestFinishedCallback;
		miniTestHarness.Start();
	}

	private void TestFinishedCallback(object sender, EventArgs e)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		string text = NumberTestsPassed + "/" + VIReferences.Where((SourceFileReference vi) => vi.Name.ToString().EndsWith("vix")).Count() + " tests passed";
		if (Failures.Any() || VIReferences.Where((SourceFileReference vi) => vi.Name.ToString().EndsWith("vix")).Count() != NumberTestsPassed)
		{
			text = string.Join("\n", new string[2] { text, "Some tests failed. See logged failures below." });
			string text2 = string.Join("\n", Failures);
			text = string.Join("\n", new string[2] { text, text2 });
		}
		else
		{
			text = string.Join("\n", new string[2] { text, "All tests passed." });
		}
		MessageBox.Show(text);
	}

	private IEnumerable<int> DoMemoryRead(SymbolInfo symbolInfo)
	{
		bool callbackReceived = false;
		DeviceModel.ReadTargetMemory(symbolInfo.Segment, symbolInfo.Offset, GetBytesForDataType(symbolInfo.TargetDataType), isHandle: false, (object s, ReadCompletedEventArgs e) =>
		{
			LastReadBuffer = e.Buffer;
			callbackReceived = true;
		});
		while (!callbackReceived)
		{
			yield return 1;
		}
	}

	private IEnumerable<int> KillAnyRunningProgram()
	{
		bool readyToGo = false;
		while (!readyToGo)
		{
			bool callbackReceived = false;
			BrickServerClient.IssueRequest(new StopProgramRequest(), (object sender, RequestCompletedEventArgs e) =>
			{
				callbackReceived = true;
				if (e.Error == null && !e.Cancelled)
				{
					readyToGo = true;
				}
			});
			while (!callbackReceived)
			{
				yield return 1;
			}
		}
	}

	private IEnumerable<int> WaitForVIToStart()
	{
		bool running = false;
		while (!running)
		{
			bool callbackReceived = false;
			BrickServerClient.IssueRequest(new GetCurrentProgramNameRequest(), (object sender, RequestCompletedEventArgs e) =>
			{
				callbackReceived = true;
				if (e.Error == null && !e.Cancelled)
				{
					string fileName = ((GetCurrentProgramNameResponse)e.Response).FileName;
					if (!string.IsNullOrEmpty(fileName))
					{
						running = true;
					}
				}
			});
			while (!callbackReceived)
			{
				yield return 1;
			}
		}
	}

	private IEnumerable<int> WaitForVIToBusyLoop(NameAndSymbolInfo nameAndSymbolInfo)
	{
		bool busyLooping = false;
		while (!busyLooping)
		{
			foreach (int item in DoMemoryRead(nameAndSymbolInfo.SymbolInfo))
			{
				_ = item;
				yield return 1;
			}
			if (ActualAndExpectedBufferEqual(nameAndSymbolInfo))
			{
				busyLooping = true;
			}
		}
	}

	private int GetBytesForDataType(IDataType dataType)
	{
		if (dataType == BuiltinDataType.SByte)
		{
			return 1;
		}
		if (dataType == BuiltinDataType.Int32)
		{
			return 4;
		}
		if (dataType == BuiltinDataType.Single)
		{
			return 4;
		}
		if (dataType == BuiltinDataType.Boolean)
		{
			return 1;
		}
		if (dataType == BuiltinDataType.Int16)
		{
			return 2;
		}
		throw new NotSupportedException("Datatype unknown.");
	}

	private IEnumerable<int> RunTest()
	{
		foreach (SourceFileReference sourceFileReference in VIReferences.Where((SourceFileReference vi) => vi.Name.ToString().EndsWith("vix")))
		{
			bool loadComplete = false;
			Exception loadException = null;
			sourceFileReference.BeginGetSourceFile(null, (SourceFile t, Exception e) =>
			{
				loadComplete = true;
				loadException = e;
			});
			while (!loadComplete)
			{
				yield return 1;
			}
			if (loadException != null)
			{
				continue;
			}
			while (sourceFileReference.Project.LoadsPending)
			{
				yield return 1;
			}
			CurrentVI = (VIDocument)DocumentManager.BindDocument(sourceFileReference);
			foreach (int item in KillAnyRunningProgram())
			{
				_ = item;
				yield return 1;
			}
			CurrentVI.DoExecute();
			Dictionary<string, SymbolInfo> symbolOffsets = ((ExecutionAndDebugVI)CurrentVI.CompilerService.ExecutionVI).DeployedPackage.Package.SymbolOffsets;
			DataItem guidDataItem = CurrentVI.VirtualInstrument.DataItems.Where((DataItem t) => t.Name.ToString().StartsWith("GUID")).Single();
			IEnumerable<DataItem> expectedDataItems = CurrentVI.VirtualInstrument.DataItems.Where((DataItem t) => t.Name.ToString().StartsWith("Expected"));
			Dictionary<string, SymbolInfo> offsetDictionary = new Dictionary<string, SymbolInfo>();
			IEnumerable<DataItem> allDataItems = expectedDataItems.Concat(Enumerable.Repeat(guidDataItem, 1));
			foreach (DataItem item2 in allDataItems)
			{
				offsetDictionary[item2.Name.ToString()] = symbolOffsets[CompileTarget.FormatAllocationIdentifier(CurrentVI.VirtualInstrument.Name.ToString(), item2.DataAccessors.Single().IdentifierPath, 0)];
			}
			foreach (int item3 in WaitForVIToStart())
			{
				_ = item3;
				yield return 1;
			}
			NameAndSymbolInfo busyLoopNameAndSymbolInfo = new NameAndSymbolInfo(guidDataItem, offsetDictionary);
			foreach (int item4 in WaitForVIToBusyLoop(busyLoopNameAndSymbolInfo))
			{
				_ = item4;
				yield return 1;
			}
			bool testPassed = true;
			foreach (DataItem expectedDataItem in expectedDataItems)
			{
				NameAndSymbolInfo expectedNameAndSymbolInfo = new NameAndSymbolInfo(expectedDataItem, offsetDictionary);
				foreach (int item5 in DoMemoryRead(expectedNameAndSymbolInfo.SymbolInfo))
				{
					_ = item5;
					yield return 1;
				}
				bool thisTest = ActualAndExpectedBufferEqual(expectedNameAndSymbolInfo);
				Console.WriteLine("Test {1}:\t\t{0}", expectedNameAndSymbolInfo.Name, thisTest);
				testPassed &= thisTest;
			}
			if (testPassed)
			{
				NumberTestsPassed++;
			}
			else
			{
				Failures.Add("Expected/actual difference for VI " + ((CurrentVI == null) ? "null" : CurrentVI.FileName));
			}
			CurrentVI.Abort();
			foreach (int item6 in KillAnyRunningProgram())
			{
				_ = item6;
				yield return 1;
			}
		}
	}

	private bool ActualAndExpectedBufferEqual(NameAndSymbolInfo nameAndSymbolInfo)
	{
		byte[] lastReadBuffer = LastReadBuffer;
		byte[] array = new byte[GetBytesForDataType(nameAndSymbolInfo.SymbolInfo.TargetDataType)];
		string text = nameAndSymbolInfo.Name.Split(new char[1] { ' ' })[1];
		char c = text[0];
		text = text.Substring(1);
		try
		{
			switch (c)
			{
			case 'i':
			{
				int value3 = int.Parse(text);
				array = BitConverter.GetBytes(value3);
				break;
			}
			case 'b':
			{
				sbyte b = sbyte.Parse(text);
				array = new byte[1] { (byte)b };
				break;
			}
			case 'B':
				array = new byte[1] { (text[0] == 'T') ? ((byte)1) : ((byte)0) };
				break;
			case 's':
			{
				short value2 = short.Parse(text);
				array = BitConverter.GetBytes(value2);
				break;
			}
			case 'f':
			{
				float value = float.Parse(text);
				array = BitConverter.GetBytes(value);
				break;
			}
			default:
				return false;
			}
		}
		catch (OverflowException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		if (array == null || lastReadBuffer == null || !Enumerable.SequenceEqual(array, lastReadBuffer))
		{
			return false;
		}
		return true;
	}
}
