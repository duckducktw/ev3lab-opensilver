using System;
using System.ComponentModel;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class TerminalPropertyEntry : PropertyEntry
{
	public override string PropertyName => Terminal.Identifier;

	public override string DisplayName => Terminal.Identifier;

	public override Type PropertyType
	{
		get
		{
			if (Terminal.DataType.IsCompiled)
			{
				return Terminal.DataType.CompiledType;
			}
			return null;
		}
	}

	public override bool IsReadOnly => false;

	public override string CategoryName => "Node Configuration";

	public override EditorBrowsableState Browsable => EditorBrowsableState.Always;

	public override PropertyValueEditor PropertyValueEditor => null;

	public Terminal Terminal { get; private set; }

	public TerminalPropertyEntry(Terminal terminal)
	{
		Terminal = terminal;
	}
}
