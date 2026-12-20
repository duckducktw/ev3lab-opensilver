using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling;

public abstract class Content : Element
{
	private bool _useUnattachedRecruiter;

	private ITransactionRecruiter _tempRecruiter;

	private ContentState _state;

	private ITransactionRecruiter _transactionManager;

	public bool UseUnattachedRecruiter
	{
		get
		{
			return _useUnattachedRecruiter;
		}
		set
		{
			_useUnattachedRecruiter = value;
		}
	}

	public ContentState State => _state;

	public sealed override SourceFile File => GetFirstAncestorOfType<SourceFile>();

	public override IModel Model => GetFirstAncestorOfType<IModel>();

	public sealed override IMessageGroupScope MessageScope => GetFirstAncestorOfType<IMessageGroupScope>();

	public override ITransactionManager TransactionManager => GetFirstAncestorOfType<ITransactionManagerOwner>()?.TransactionManager;

	public override ITransactionRecruiter TransactionRecruiter
	{
		get
		{
			if (Parent != null)
			{
				return Parent.TransactionRecruiter;
			}
			if (_tempRecruiter == null)
			{
				if (State == ContentState.Detached || State == ContentState.End)
				{
					throw new InvalidOperationException("Cannot create unattached Transaction Recruiter to modify an element which has been removed from the rooted tree");
				}
				if (State == ContentState.CommitDetached)
				{
					if (_transactionManager != null)
					{
						return _transactionManager;
					}
					_tempRecruiter = new UnattachedRecruiter();
				}
				else if (_useUnattachedRecruiter)
				{
					_tempRecruiter = new UnattachedRecruiter();
				}
				else
				{
					_tempRecruiter = NullRecruiter.Current;
				}
			}
			return _tempRecruiter;
		}
	}

	public override IRuleRegistrar RuleRegistrar
	{
		get
		{
			if (File != null)
			{
				return File;
			}
			try
			{
				ITransactionRecruiter transactionRecruiter = TransactionRecruiter;
				return transactionRecruiter as IRuleRegistrar;
			}
			catch (InvalidOperationException)
			{
				return null;
			}
		}
	}

	public virtual void Replace(Content replacement)
	{
		if (Parent != null)
		{
			if (replacement != null)
			{
				Element parent = Parent;
				int num = parent.Children.IndexOf(this);
				if (num != -1)
				{
					parent.Children.Remove(this);
					parent.Children.Insert(num, replacement);
				}
				return;
			}
			throw new ArgumentException("Cannot replace an Element with null; use Remove or Delete instead.");
		}
		throw new InvalidOperationException("Cannot replace an rooted Element.");
	}

	protected internal virtual void OnSourceFileBackgroundLoadComplete()
	{
	}

	protected virtual void OnParse(ContentState oldState)
	{
	}

	protected virtual void OnLayout(ContentState oldState)
	{
	}

	protected virtual void OnPrepareMerge()
	{
	}

	protected virtual void OnFirstAttach(ContentState oldState)
	{
		_transactionManager = TransactionManager as ITransactionRecruiter;
	}

	protected virtual void OnAttach(ContentState oldState)
	{
		_transactionManager = TransactionManager as ITransactionRecruiter;
	}

	protected virtual void OnDetach(ContentState oldState)
	{
		_transactionManager = null;
	}

	protected virtual void OnCommitDetach(ContentState oldState)
	{
	}

	protected virtual void OnDiscard()
	{
	}

	protected virtual void OnCancel()
	{
	}

	internal override ITransactionRecruiter ReleaseUnattachedRecruiter()
	{
		if (_tempRecruiter != null)
		{
			ITransactionRecruiter tempRecruiter = _tempRecruiter;
			_tempRecruiter = null;
			return tempRecruiter;
		}
		return null;
	}

	public override bool CheckModel(ValidationContext context)
	{
		return base.CheckModel(context);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitContent(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected internal override void OnEveryParentChanged(Element oldParent, ParentChangeReason reason)
	{
		base.OnEveryParentChanged(oldParent, reason);
		if ((Parent is SourceFile || File != null) && (State == ContentState.FullyParsed || State == ContentState.Unplaced || State == ContentState.Start))
		{
			ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				if (c.State != ContentState.Attached)
				{
					c.ChangeState(ContentTransition.FirstAttach);
				}
			});
		}
		if (Parent == null && State == ContentState.Attached)
		{
			ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				c.ChangeState(ContentTransition.CommitDetach);
			});
		}
		else if (Parent != null && File != null && State == ContentState.Detached)
		{
			ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				c.ChangeState(ContentTransition.Attach);
			});
		}
		else if (Parent != null && File != null && State == ContentState.CommitDetached)
		{
			ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				c.ChangeState(ContentTransition.Attach);
			});
		}
		else if (Parent != null && File == null && oldParent != null && State == ContentState.Attached)
		{
			ForSelfAndEachDescendantOfType(null, (Content c) =>
			{
				c.ChangeState(ContentTransition.Detach);
			});
		}
	}

	internal void ChangeState(ContentTransition transition)
	{
		ContentState state = _state;
		_state = PickState(state, transition);
		switch (transition)
		{
		case ContentTransition.Parse:
			OnParse(state);
			break;
		case ContentTransition.LayoutWires:
			OnLayout(state);
			break;
		case ContentTransition.PrepareMerge:
			OnPrepareMerge();
			break;
		case ContentTransition.FirstAttach:
			OnFirstAttach(state);
			break;
		case ContentTransition.Attach:
			OnAttach(state);
			break;
		case ContentTransition.CommitDetach:
			OnCommitDetach(state);
			break;
		case ContentTransition.Detach:
			OnDetach(state);
			break;
		case ContentTransition.Discard:
			OnDiscard();
			break;
		case ContentTransition.Cancel:
			OnCancel();
			break;
		}
	}

	public virtual void ParseComplete(Version loadedFromVersion)
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private ContentState PickState(ContentState state, ContentTransition transition)
	{
		switch (state)
		{
		case ContentState.Start:
			switch (transition)
			{
			case ContentTransition.Parse:
				return ContentState.PartiallyParsed;
			case ContentTransition.FirstAttach:
				return ContentState.Attached;
			case ContentTransition.LayoutWires:
				return ContentState.FullyParsed;
			}
			break;
		case ContentState.PartiallyParsed:
			switch (transition)
			{
			case ContentTransition.LayoutWires:
				return ContentState.FullyParsed;
			}
			break;
		case ContentState.FullyParsed:
			switch (transition)
			{
			case ContentTransition.PrepareMerge:
				return ContentState.Unplaced;
			case ContentTransition.FirstAttach:
				return ContentState.Attached;
			case ContentTransition.Parse:
				return ContentState.PartiallyParsed;
			}
			break;
		case ContentState.Unplaced:
			switch (transition)
			{
			case ContentTransition.FirstAttach:
				return ContentState.Attached;
			}
			break;
		case ContentState.Attached:
			switch (transition)
			{
			case ContentTransition.CommitDetach:
				return ContentState.CommitDetached;
			case ContentTransition.Cancel:
				return ContentState.End;
			}
			break;
		case ContentState.CommitDetached:
			switch (transition)
			{
			case ContentTransition.Detach:
				return ContentState.Detached;
			case ContentTransition.Cancel:
				return ContentState.End;
			case ContentTransition.Attach:
				return ContentState.Attached;
			}
			break;
		case ContentState.Detached:
			switch (transition)
			{
			case ContentTransition.Attach:
				return ContentState.Attached;
			case ContentTransition.Discard:
				return ContentState.End;
			}
			break;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The transition {0} from {1} is invalid", new object[2] { transition, state }));
	}
}
