using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model;

[Export(typeof(X3DocumentSettings))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class X3DocumentSettings : Content, IModel
{
	public const string ShowFileOnStartupPropertyName = "ShowFileOnStartup";

	public const bool ShowFileOnStartupDefaultValue = true;

	public const string OldIsTeacherOnlyFilePropertyName = "TeacherOnlyFile";

	public const string IsTeacherOnlyFilePropertyName = "IsTeacherOnlyFile";

	public const bool IsTeacherOnlyFileDefaultValue = false;

	public const string IsHiddenDependencyPropertyName = "IsHiddenDependency";

	public const bool IsHiddenDependencyDefaultValue = false;

	private bool _showFileOnStartup = true;

	private bool _isTeacherOnlyFile;

	private bool _isHiddenDependency;

	[Import]
	public ICompositionHost Host { get; set; }

	public bool ShowFileOnStartup
	{
		get
		{
			return _showFileOnStartup;
		}
		set
		{
			if (value != _showFileOnStartup)
			{
				_showFileOnStartup = value;
				TransactionRecruiter.EnlistPropertyItem(this, "ShowFileOnStartup", !value, _showFileOnStartup, (bool t, TransactionItemCallbackReason _) =>
				{
					_showFileOnStartup = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public bool IsTeacherOnlyFile
	{
		get
		{
			return _isTeacherOnlyFile;
		}
		set
		{
			if (value != _isTeacherOnlyFile)
			{
				_isTeacherOnlyFile = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsTeacherOnlyFile", !value, _isTeacherOnlyFile, (bool t, TransactionItemCallbackReason _) =>
				{
					_isTeacherOnlyFile = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public bool IsHiddenDependency
	{
		get
		{
			return _isHiddenDependency;
		}
		set
		{
			if (value != _isHiddenDependency)
			{
				_isHiddenDependency = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsHiddenDependency", !value, _isHiddenDependency, (bool t, TransactionItemCallbackReason _) =>
				{
					_isHiddenDependency = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "X3DocumentSettings";

	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public static bool ShouldShowFileOnStartup(Envoy envoy)
	{
		return !(envoy.Children.Where((Element a) => a is X3DocumentSettings).FirstOrDefault() is X3DocumentSettings x3DocumentSettings) || x3DocumentSettings.ShowFileOnStartup;
	}

	public static bool IsEnvoyTeacherOnlyFile(Envoy envoy)
	{
		return envoy.Children.Where((Element a) => a is X3DocumentSettings).FirstOrDefault() is X3DocumentSettings x3DocumentSettings && x3DocumentSettings.IsTeacherOnlyFile;
	}

	public static bool IsEnvoyHiddenDependency(Envoy envoy)
	{
		return envoy.Children.Where((Element a) => a is X3DocumentSettings).FirstOrDefault() is X3DocumentSettings x3DocumentSettings && x3DocumentSettings.IsHiddenDependency;
	}

	public static void ChangeX3DocumentSettings(Envoy envoy, X3SettingsChanger x3SettingsChanger)
	{
		if (x3SettingsChanger == null || envoy == null)
		{
			throw new ArgumentNullException();
		}
		X3DocumentSettings x3DocumentSettings = envoy.Children.Where((Element a) => a is X3DocumentSettings).FirstOrDefault() as X3DocumentSettings;
		bool flag = false;
		if (x3DocumentSettings == null)
		{
			flag = true;
			x3DocumentSettings = envoy.Host.CreateInstance<X3DocumentSettings>();
		}
		using IActiveTransaction transaction = ((envoy.TransactionManager != null && envoy.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? envoy.TransactionManager.BeginTransaction("Add / Update X3DocumentSettings", TransactionPurpose.User) : null);
		if (flag)
		{
			envoy.Children.Add(x3DocumentSettings);
		}
		x3SettingsChanger(x3DocumentSettings);
		transaction.CheckNullCommit();
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CompositionContainer.CreateInstance<X3DocumentSettingsGenerator>();
	}
}
