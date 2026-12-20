using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

public class WireTerminal : Terminal
{
	private WireableTerminal _connectedTerminal;

	private WireJoint _joint;

	public Wire Wire
	{
		get
		{
			if (Parent != null)
			{
				return (Wire)Parent;
			}
			return null;
		}
	}

	public WireJoint Joint
	{
		get
		{
			return _joint;
		}
		set
		{
			if (_joint != value)
			{
				WireJoint joint = _joint;
				_joint = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Joint", joint, value, (WireJoint j, TransactionItemCallbackReason _) =>
				{
					_joint = j;
				}, TransactionHints.None);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireableTerminal", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireTerminal", Justification = "TODO")]
	public override Terminal ConnectedTerminal
	{
		get
		{
			return ConnectedWireableTerminal;
		}
		set
		{
			if (value != null && !(value is WireableTerminal))
			{
				throw new InvalidOperationException("Must connect a WireableTerminal to a WireTerminal");
			}
			ConnectedWireableTerminal = (WireableTerminal)value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public WireableTerminal ConnectedWireableTerminal
	{
		get
		{
			return _connectedTerminal;
		}
		set
		{
			if (_connectedTerminal != value)
			{
				if (_connectedTerminal != null)
				{
					_connectedTerminal.ClearConnectedTerminal();
				}
				WireableTerminal connectedTerminal = _connectedTerminal;
				_connectedTerminal = value;
				if (_connectedTerminal != null)
				{
					_connectedTerminal.ConnectedTerminal = this;
				}
				TransactionRecruiter.EnlistPropertyItem(this, "ConnectedTerminal", connectedTerminal, value, (WireableTerminal v, TransactionItemCallbackReason _) =>
				{
					_connectedTerminal = v;
				}, TransactionHints.Semantic);
			}
		}
	}

	public override Diagram Diagram
	{
		get
		{
			if (Parent != null)
			{
				return Wire.Diagram;
			}
			return null;
		}
	}

	public override bool IsAliased => false;

	public override Connectable AliasParent => null;

	public override string Identifier
	{
		get
		{
			if (Connected)
			{
				return ConnectedTerminal.Identifier;
			}
			return string.Empty;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override string Name
	{
		get
		{
			if (Connected)
			{
				return ConnectedTerminal.Name;
			}
			return string.Empty;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override IDataType DataType
	{
		get
		{
			if (Connected)
			{
				return ConnectedTerminal.DataType;
			}
			return null;
		}
		set
		{
		}
	}

	public override TerminalUsage Usage
	{
		get
		{
			if (Connected)
			{
				return ConnectedTerminal.Usage;
			}
			return TerminalUsage.None;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override Direction Direction
	{
		get
		{
			if (Connected)
			{
				return Terminal.GetOppositeDirection(ConnectedTerminal.Direction);
			}
			return Direction.Unknown;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "HardTerminals", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Wire, "invalid parent");
		if (Connected)
		{
			context.Assert(ConnectedTerminal is WireableTerminal, "invalid connected terminal; wire terminals are only connected to HardTerminals");
		}
		return base.CheckModel(context);
	}

	public override void ClearConnectedTerminal()
	{
		WireableTerminal connectedTerminal = _connectedTerminal;
		_connectedTerminal = null;
		TransactionRecruiter.EnlistPropertyItem(this, "ConnectedTerminal", connectedTerminal, _connectedTerminal, (WireableTerminal v, TransactionItemCallbackReason _) =>
		{
			_connectedTerminal = v;
		}, TransactionHints.Semantic);
		if (Parent != null && Parent is Wire)
		{
			Delete();
		}
	}

	public override void OnPropertyChanged(string propertyName)
	{
		if ((propertyName.Equals("DataType") || propertyName.Equals("Direction") || propertyName.Equals("ConnectedTerminal")) && Parent != null && Parent is Wire)
		{
			Wire.OnPropertyChanged("DataType");
		}
		if (propertyName.Equals("ConnectedTerminal"))
		{
			base.OnPropertyChanged("Connected");
		}
		base.OnPropertyChanged(propertyName);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitWireTerminal(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}
