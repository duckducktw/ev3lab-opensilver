using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.GuidedHelpFramework.Model;

[ModelDefinitionType("NationalInstruments.GuidedHelpFramework.Model.GuidedHelp")]
[Export(typeof(Definition))]
[Export(typeof(GuidedHelp))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class GuidedHelp : Definition, IModel, IPartImportsSatisfiedNotification
{
	[Import]
	public ICompositionHost Host { get; set; }

	[Import(typeof(IConfigTokens))]
	public IConfigTokens ConfigTokens { get; set; }

	[Import]
	public MediaDictionaryHelper MediaDictionaryHelper { get; set; }

	[Import(AllowDefault = true)]
	public ISigningTool SigningTool { get; set; }

	public GuidedHelpModel GuidedHelpModel => Children[0] as GuidedHelpModel;

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public string ModelName => "GuidedHelp";

	public IWiringBehavior DefaultWiringBehavior
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public void OnImportsSatisfied()
	{
		GuidedHelpModel guidedHelpModel = Host.CreateInstance<GuidedHelpModel>();
		Children.Add(guidedHelpModel);
		if (SigningTool != null)
		{
			foreach (string assetPath in SigningTool.AssetPaths)
			{
				guidedHelpModel.MediaDictionary.AddFile(Path.GetFileName(assetPath), System.IO.File.ReadAllBytes(assetPath), ignoreSizeLimit: true);
			}
			return;
		}
		try
		{
			List<KeyValuePair<string, byte[]>> list = MediaDictionaryHelper.ReadDictionaryFromZip();
			foreach (KeyValuePair<string, byte[]> item in list)
			{
				guidedHelpModel.MediaDictionary.AddFile(item.Key, item.Value, ignoreSizeLimit: true);
			}
		}
		catch (Exception)
		{
			DispatcherHelper.Dispatcher.BeginInvoke((Action)(() =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				MessageBox.Show("ActivityAssets.laz failed to load because it is corrupt. All images and videos in your activity will be missing.");
			}));
		}
	}

	public IModelGenerator CreateGenerator()
	{
		return Host.CompositionContainer.CreateInstance<GuidedHelpGenerator>();
	}
}
