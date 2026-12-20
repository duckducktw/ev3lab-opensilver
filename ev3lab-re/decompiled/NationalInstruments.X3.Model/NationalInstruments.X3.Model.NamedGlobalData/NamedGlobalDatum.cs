using System;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.NamedGlobalData;

public class NamedGlobalDatum : Content
{
	private string _value;

	public X3Type DatumType { get; private set; }

	public NamedGlobalDatumKind DatumKind { get; private set; }

	public string Name { get; private set; }

	public bool Undeletable { get; private set; }

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!(value == _value))
			{
				if (DatumKind == NamedGlobalDatumKind.Variable)
				{
					throw new InvalidOperationException("Can't set non-null value on variable");
				}
				string value2 = _value;
				_value = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Value", value2, _value, (string t, TransactionItemCallbackReason _) =>
				{
					_value = t;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public override bool CanDelete => !Undeletable;

	public NamedGlobalDatum(string name, NamedGlobalDatumKind datumKind, X3Type datumType, bool undeletable, string value)
	{
		Name = name;
		DatumKind = datumKind;
		DatumType = datumType;
		Undeletable = undeletable;
		Value = value;
	}
}
