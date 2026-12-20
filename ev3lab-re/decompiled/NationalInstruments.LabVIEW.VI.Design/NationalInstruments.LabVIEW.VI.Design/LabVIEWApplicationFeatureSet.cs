using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.Web.Projects;

namespace NationalInstruments.LabVIEW.VI.Design;

[Export(typeof(IApplicationFeatureSet))]
[PartNotDiscoverable]
public class LabVIEWApplicationFeatureSet : ApplicationFeatureSet
{
	[Import]
	public ICompositionHost Host { get; set; }

	public override void InitializeProject(Project project)
	{
		IEnumerable<Lazy<IProjectCreation>> exports = Host.CompositionContainer.GetExports<IProjectCreation>();
		foreach (Lazy<IProjectCreation> item in exports)
		{
			item.Value.OnProjectCreation(project);
		}
		project.AddReference("NationalInstruments.LabVIEW.CoreRuntime, Version=0.0.0.0", null);
		ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().SingleOrDefault();
		if (projectSettings != null)
		{
			FrontPanelSkin frontPanelSkin = Host.CreateInstance<FrontPanelSkin>();
			frontPanelSkin.SkinName = "Metallic";
			projectSettings.Children.Add(frontPanelSkin);
		}
	}

	public override bool AllowStorageManager(IStorageTypeInfo storageTypeInfo)
	{
		Guid[] source = ((!Application.Current.IsRunningOutOfBrowser) ? new Guid[1] { WebStorageTypeIDs.NiWebStorageID } : new Guid[2]
		{
			StandardStorageTypeIDs.FileStorageID,
			WebStorageTypeIDs.NiWebStorageID
		});
		return Enumerable.Contains(source, new Guid(storageTypeInfo.UniqueID));
	}

	public override ProjectSaveFormat GetProjectSaveFormats(IStorageTypeInfo storageTypeInfo)
	{
		Guid guid = new Guid(storageTypeInfo.UniqueID);
		if (guid == WebStorageTypeIDs.NiWebStorageID)
		{
			return ProjectSaveFormat.SingleFileZip;
		}
		return ProjectSaveFormat.Any;
	}
}
