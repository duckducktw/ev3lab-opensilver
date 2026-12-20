using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("Terminal, Id = {Identifier}, Name = {Name}")]
public abstract class Terminal : Content, IPropertyResolver
{
	public Connectable Connectable
	{
		get
		{
			if (Parent != null)
			{
				return (Connectable)Parent;
			}
			return null;
		}
	}

	public abstract Diagram Diagram { get; }

	public abstract bool IsAliased { get; }

	public abstract Connectable AliasParent { get; }

	public abstract string Identifier { get; set; }

	public abstract string Name { get; set; }

	public abstract IDataType DataType { get; set; }

	public abstract TerminalUsage Usage { get; set; }

	public abstract Direction Direction { get; set; }

	public int Index
	{
		get
		{
			if (Connectable != null)
			{
				return Connectable.Terminals.IndexOf(this);
			}
			return -1;
		}
	}

	public bool Connected => ConnectedTerminal != null;

	public abstract Terminal ConnectedTerminal { get; set; }

	public static Direction GetOppositeDirection(Direction direction)
	{
		return direction switch
		{
			Direction.Input => Direction.Output, 
			Direction.Output => Direction.Input, 
			Direction.Conflict => Direction.Conflict, 
			Direction.Unknown => Direction.Unknown, 
			_ => Direction.None, 
		};
	}

	protected Terminal()
	{
		CanHaveChildren = false;
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		if (Connected)
		{
			ConnectedTerminal = null;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void ResolveProperty(PropertyIdentifier identifier, object value)
	{
		switch (identifier.Name)
		{
		case "Id":
		case "Identifier":
		case "Name":
			Identifier = value as string;
			break;
		default:
			throw new NotImplementedException();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ConnectedTerminal", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		if (Connected)
		{
			context.Assert(ConnectedTerminal.ConnectedTerminal == this, "invalid connected terminal; ConnectedTerminal.ConnectedTerminal must be this");
		}
		return base.CheckModel(context);
	}

	public abstract void ClearConnectedTerminal();

	public virtual bool IsEquivalentForUpdateTerminals(Terminal other)
	{
		if (other == null || (object)other.GetType() != GetType())
		{
			return false;
		}
		if (Identifier == other.Identifier && Name == other.Name && DataType == other.DataType)
		{
			return Direction == other.Direction;
		}
		return false;
	}

	public virtual void CopyOtherIntoThisForUpdateTerminals(Terminal other)
	{
		Identifier = other.Identifier;
		Name = other.Name;
		DataType = other.DataType;
		Direction = other.Direction;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitTerminal(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}
