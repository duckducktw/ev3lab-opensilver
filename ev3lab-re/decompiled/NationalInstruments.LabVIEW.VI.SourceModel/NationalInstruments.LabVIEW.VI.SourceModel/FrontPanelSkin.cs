using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class FrontPanelSkin : Content, IModel
{
	private string _skinName;

	public string SkinName
	{
		get
		{
			return _skinName;
		}
		set
		{
			if (_skinName != value)
			{
				_skinName = value;
				OnPropertyChanged("SkinName");
			}
		}
	}

	[Import]
	public ICompositionHost Host { get; set; }

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "FrontPanelSkin";

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "Unused for this type")]
	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public FrontPanelSkin()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public FrontPanelSkin(string skinName)
	{
		SkinName = skinName;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is FrontPanelSkinGenerator frontPanelSkinGenerator)
		{
			frontPanelSkinGenerator.GenerateFrontPanelSkin(this);
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CreateInstance<FrontPanelSkinGenerator>();
	}
}
