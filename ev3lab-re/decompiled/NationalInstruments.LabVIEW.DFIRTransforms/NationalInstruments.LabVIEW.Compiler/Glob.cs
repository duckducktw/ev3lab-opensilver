using System.Collections.Generic;
using System.Collections.ObjectModel;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

public class Glob
{
	private List<Clump> _clumpList;

	private HashSet<Terminal> _terminalSet;

	public ReadOnlyCollection<Clump> Clumps => _clumpList.AsReadOnly();

	public HashSet<Terminal> ConnectedPerimeterTerminals => new HashSet<Terminal>(_terminalSet);

	public Glob()
	{
		_clumpList = new List<Clump>();
		_terminalSet = new HashSet<Terminal>();
	}

	public void AddClump(Clump clump)
	{
		clump.VerifyArgumentIsNotNull("clump");
		clump.Verify(!_clumpList.Contains(clump), ExceptionGenerator.Argument, "clump");
		foreach (Terminal perimeterTerminal in clump.PerimeterTerminals)
		{
			if (!perimeterTerminal.IsConnected)
			{
				_terminalSet.Add(perimeterTerminal);
				continue;
			}
			Terminal connectedTerminal = perimeterTerminal.ConnectedTerminal;
			if (_terminalSet.Contains(connectedTerminal))
			{
				_terminalSet.Remove(connectedTerminal);
			}
			else
			{
				_terminalSet.Add(perimeterTerminal);
			}
		}
		_clumpList.Add(clump);
	}

	public bool Contains(Clump clump)
	{
		clump.VerifyArgumentIsNotNull("clump");
		return _clumpList.Contains(clump);
	}

	public bool PerimeterContains(Terminal terminal)
	{
		terminal.VerifyArgumentIsNotNull("terminal");
		return _terminalSet.Contains(terminal);
	}
}
