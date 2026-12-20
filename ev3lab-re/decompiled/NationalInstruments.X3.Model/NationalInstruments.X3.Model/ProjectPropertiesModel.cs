using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(ProjectPropertiesModel))]
public class ProjectPropertiesModel : Content, IModel
{
	public static string DaisyChainModePropertyName = "DaisyChainMode";

	private bool _daisyChainMode;

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public DaisyChainModel DaisyChainModel { get; set; }

	public bool DaisyChainMode
	{
		get
		{
			return _daisyChainMode;
		}
		set
		{
			if (_daisyChainMode != value)
			{
				bool daisyChainMode = _daisyChainMode;
				_daisyChainMode = value;
				TransactionRecruiter.EnlistPropertyItem(this, DaisyChainModePropertyName, daisyChainMode, _daisyChainMode, (bool t, TransactionItemCallbackReason _) =>
				{
					_daisyChainMode = t;
					DaisyChainModel.NotifyPropertyChanged(DaisyChainModePropertyName);
				}, TransactionHints.Semantic);
				DaisyChainModel.NotifyPropertyChanged(DaisyChainModePropertyName);
			}
		}
	}

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "ProjectPropertiesModel";

	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CompositionContainer.CreateInstance<ProjectPropertiesModelGenerator>();
	}
}
