using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ExecutionInstanceVI))]
public class ExecutionInstanceVI : Definition, IModel
{
	private bool _recycleWindow;

	[Import]
	public ICompositionHost Host { get; set; }

	public bool RecycleWindow
	{
		get
		{
			return _recycleWindow;
		}
		set
		{
			bool recycleWindow = _recycleWindow;
			_recycleWindow = value;
			TransactionRecruiter.EnlistPropertyItem(this, "RecycleWindow", recycleWindow, _recycleWindow, (bool t, TransactionItemCallbackReason _) =>
			{
				_recycleWindow = t;
			}, TransactionHints.None);
		}
	}

	public string ModelName => "ExecutionInstanceVI";

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "Not done yet")]
	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public ExecutionInstanceVI()
	{
		_recycleWindow = true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "sourceVI", Justification = "TODO")]
	public void Initialize(QualifiedName sourceVI)
	{
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is ExecutionInstanceVIGenerator executionInstanceVIGenerator)
		{
			executionInstanceVIGenerator.GenerateExecutionInstanceVI(this);
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CreateInstance<ExecutionInstanceVIGenerator>();
	}
}
