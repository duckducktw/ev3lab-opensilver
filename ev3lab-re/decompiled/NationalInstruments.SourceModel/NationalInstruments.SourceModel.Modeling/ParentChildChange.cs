using System;

namespace NationalInstruments.SourceModel.Modeling;

public class ParentChildChange<TChild, TParent>
{
	private TChild _child;

	private TParent _oldParent;

	private TParent _newParent;

	public TChild Child => _child;

	public TParent OldParent => _oldParent;

	public TParent NewParent => _newParent;

	public ParentChildChangeType ChangeType
	{
		get
		{
			if (_newParent != null && _oldParent != null)
			{
				return ParentChildChangeType.Move;
			}
			if (_newParent != null && _oldParent == null)
			{
				return ParentChildChangeType.Insert;
			}
			if (_newParent == null && _oldParent != null)
			{
				return ParentChildChangeType.Remove;
			}
			throw new InvalidOperationException("This transaction item is bogus");
		}
	}

	public ParentChildChange(TChild child, TParent oldParent, TParent newParent)
	{
		_child = child;
		_oldParent = oldParent;
		_newParent = newParent;
	}
}
