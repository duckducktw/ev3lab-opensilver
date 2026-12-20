using System;
using System.Collections.Generic;
using System.Linq;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class BlockInfoForDFIR
{
	public const string TerminalNameForImplicitInterruptsToListenDirective = "InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A";

	public string Mode { get; set; }

	public string PolyGroupName { get; set; }

	public string DataLogIdentifier { get; set; }

	public int SensorType { get; set; }

	public int ModeId { get; set; }

	public int DataloggingDataSetIndex { get; set; }

	private Dictionary<string, IEnumerable<X3TerminalCompilerDirective>> ExplicitTerminalCompilerDirectives { get; set; }

	public BlockInfoForDFIR(string mode, string polyGroupName, string dataLogIdentifier, int sensorType, int modeId, Dictionary<string, IEnumerable<X3TerminalCompilerDirective>> explicitTerminalCompilerDirectives, int dataloggingDataSetIndex)
	{
		if (explicitTerminalCompilerDirectives == null)
		{
			throw new ArgumentNullException("explicitTerminalCompilerDirectives");
		}
		Mode = mode;
		PolyGroupName = polyGroupName;
		DataLogIdentifier = dataLogIdentifier;
		ModeId = modeId;
		SensorType = sensorType;
		ExplicitTerminalCompilerDirectives = explicitTerminalCompilerDirectives;
		DataloggingDataSetIndex = dataloggingDataSetIndex;
	}

	public IEnumerable<X3TerminalCompilerDirective> GetTerminalCompilerDirectives(string terminalName)
	{
		IEnumerable<X3TerminalCompilerDirective> implicitDirectives = GetImplicitDirectives(terminalName);
		IEnumerable<X3TerminalCompilerDirective> second = ((!ExplicitTerminalCompilerDirectives.ContainsKey(terminalName)) ? Enumerable.Empty<X3TerminalCompilerDirective>() : ExplicitTerminalCompilerDirectives[terminalName]);
		return implicitDirectives.Concat(second);
	}

	private static IEnumerable<X3TerminalCompilerDirective> GetImplicitDirectives(string terminalName)
	{
		if (terminalName == "InterruptsToListenFor_16B03592_CD76_4D58_8DC3_E3C3091E327A")
		{
			return X3TerminalCompilerDirective.InterruptsToListenFor.SingleItemAsEnumerable();
		}
		return Enumerable.Empty<X3TerminalCompilerDirective>();
	}

	public bool TerminalHasDirective(string terminalName, X3TerminalCompilerDirective directive)
	{
		return GetTerminalCompilerDirectives(terminalName).Contains(directive);
	}

	public static bool TerminalHasImplicitDirective(string terminalName, X3TerminalCompilerDirective directive)
	{
		return GetImplicitDirectives(terminalName).Contains(directive);
	}

	public bool TerminalIsAnyKindOfPort(string terminalName)
	{
		IEnumerable<X3TerminalCompilerDirective> terminalCompilerDirectives = GetTerminalCompilerDirectives(terminalName);
		if (!terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.OneOutputPort) && !terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.TwoOutputPorts))
		{
			return terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.OneInputPort);
		}
		return true;
	}

	public bool TerminalHasDirectiveToHide(string terminalName)
	{
		IEnumerable<X3TerminalCompilerDirective> terminalCompilerDirectives = GetTerminalCompilerDirectives(terminalName);
		if (!terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.InterruptsToListenFor) && !terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.InterruptValue) && !terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.MailboxId) && !terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.LoopIterationCount))
		{
			return terminalCompilerDirectives.Contains(X3TerminalCompilerDirective.WaitForIteration);
		}
		return true;
	}
}
