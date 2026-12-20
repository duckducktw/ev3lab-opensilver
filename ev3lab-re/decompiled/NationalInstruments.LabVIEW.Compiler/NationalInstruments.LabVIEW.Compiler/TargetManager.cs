using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.Compiler;

public sealed class TargetManager
{
	private const string DefaultTargetModelPreferenceString = "DefaultTargetModel";

	private static TargetManager _theFactory;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<ITargetServicePublisher, ITargetModel>> TargetModelList { get; set; }

	public static string DefaultTargetModel
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(TargetManager), "DefaultTargetModel", string.Empty);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(TargetManager), "DefaultTargetModel", value);
		}
	}

	internal static IList<ITargetModel> GetTargetModels(ICompositionHost host)
	{
		IList<ITargetModel> result = null;
		TargetManager factory = GetFactory(host);
		if (factory != null && factory.TargetModelList != null)
		{
			result = factory.TargetModelList.Select((Lazy<ITargetServicePublisher, ITargetModel> x) => x.Metadata).ToList();
		}
		return result;
	}

	internal static TargetEnvoy AddTargetModel(Project project, ITargetModel targetModel)
	{
		TargetEnvoy targetEnvoy = null;
		using (IActiveTransaction activeTransaction = project.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User))
		{
			targetEnvoy = project.AddNewTarget(targetModel.TargetModel, new QualifiedName(targetModel.UserFriendlyName));
			activeTransaction.Commit();
		}
		using (IActiveTransaction activeTransaction2 = project.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User))
		{
			project.DefaultTarget = targetEnvoy;
			project.AddReference("NationalInstruments.LabVIEW.CoreRuntime, Version=0.0.0.0", null);
			activeTransaction2.Commit();
		}
		using IActiveTransaction activeTransaction3 = project.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
		targetEnvoy.AddNewSourceFileReference("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", new QualifiedName(targetModel.UserFriendlyName + " VI.vix"));
		activeTransaction3.Commit();
		return targetEnvoy;
	}

	internal static void OnProjectCreation(Project project)
	{
		string defaultTargetModel = DefaultTargetModel;
		if (string.IsNullOrEmpty(defaultTargetModel))
		{
			return;
		}
		IList<ITargetModel> targetModels = GetTargetModels(project.Host);
		if (targetModels == null)
		{
			return;
		}
		foreach (ITargetModel item in targetModels)
		{
			if (item.TargetModel == defaultTargetModel)
			{
				TargetEnvoy defaultTarget = project.AddNewTarget(item.TargetModel, new QualifiedName(item.UserFriendlyName));
				project.DefaultTarget = defaultTarget;
				break;
			}
		}
	}

	private static TargetManager GetFactory(ICompositionHost host)
	{
		if (_theFactory == null)
		{
			_theFactory = host.CreateInstance<TargetManager>();
		}
		return _theFactory;
	}
}
