using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.ProjectOrigin;

[Export(typeof(ProjectOriginModel))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ProjectOriginModel : Content, IModel
{
	public string OriginPropertyName = "Origin";

	private string _origin;

	[Import]
	public ICompositionHost Host { get; set; }

	public string Origin
	{
		get
		{
			return _origin;
		}
		set
		{
			if (!(_origin == value))
			{
				string origin = _origin;
				_origin = value;
				TransactionRecruiter.EnlistPropertyItem(this, OriginPropertyName, origin, _origin, (string t, TransactionItemCallbackReason _) =>
				{
					_origin = t;
				}, TransactionHints.Semantic);
			}
		}
	}

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "ProjectOrigin";

	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CompositionContainer.CreateInstance<ProjectOriginGenerator>();
	}
}
