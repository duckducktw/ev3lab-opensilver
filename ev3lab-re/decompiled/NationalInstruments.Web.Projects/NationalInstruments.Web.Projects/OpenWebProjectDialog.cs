using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.StorageServices;

namespace NationalInstruments.Web.Projects;

public partial class OpenWebProjectDialog : BaseWindow, IPartImportsSatisfiedNotification
{
	private string _baseTitle;





	[Import]
	public WebProjectErrorHelper ErrorHelper { get; set; }

	[Import(AllowDefault = true)]
	public ServiceState SessionState { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public ProjectMetadata SelectedProject => _projectViewer.SelectedProject;

	public ProjectServicesClient Client => _projectViewer.Client;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	public OpenWebProjectDialog()
	{
		InitializeComponent();
		_baseTitle = Title;
		_projectViewer.PropertyChanged += _projectViewer_PropertyChanged;
		_projectViewer.ProjectSelectionCommitted += _projectViewer_ProjectSelectionCommitted;
	}

	private void _projectViewer_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedStorageType")
		{
			StorageTypeData selectedStorageType = _projectViewer.SelectedStorageType;
			if (selectedStorageType != null && selectedStorageType.Metadata != null)
			{
				Title = _baseTitle + " - " + selectedStorageType.Metadata.Name;
			}
		}
	}

	public void Initialize(IStorageType storageType)
	{
		_projectViewer.Initialize(storageType);
	}

	public void OnImportsSatisfied()
	{
		Host.CompositionContainer.SatisfyImportsOnce(_projectViewer);
	}

	private void _projectViewer_ProjectSelectionCommitted(object sender, EventArgs e)
	{
		OnOK(null, null);
	}

	private void OnOK(object sender, RoutedEventArgs e)
	{
		DialogOK = true;
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		DialogOK = false;
		Close();
	}

}
