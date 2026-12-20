using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class SkinService : ProjectService, ISkinService
{
	private SourceFile _referencedFile;

	private FrontPanelSkin _skin;

	private FrontPanel _frontPanel;

	[Import]
	public ICompositionHost Host { get; set; }

	private VirtualInstrument VirtualInstrument
	{
		get
		{
			if (_referencedFile != null)
			{
				return (VirtualInstrument)_referencedFile.MainDefinition;
			}
			return null;
		}
	}

	public override void Attach(Envoy associatedItem)
	{
		base.Attach(associatedItem);
		SourceFileReference sourceFileReference = (SourceFileReference)associatedItem;
		if (sourceFileReference.ReferencedFileLoaded)
		{
			_referencedFile = sourceFileReference.ReferencedFile;
		}
		Project project = associatedItem.Project;
		ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().SingleOrDefault();
		if (projectSettings == null)
		{
			return;
		}
		_skin = projectSettings.Children.OfType<FrontPanelSkin>().SingleOrDefault();
		if (_skin != null)
		{
			_skin.PropertyChanged += ControlSkinChanged;
			if (VirtualInstrument != null && VirtualInstrument.FrontPanel != null)
			{
				_frontPanel = VirtualInstrument.FrontPanel;
				_frontPanel.PropertyChanged += OnFrontPanelPropertyChanged;
			}
		}
	}

	public override void Detach()
	{
		if (_skin != null)
		{
			_skin.PropertyChanged -= ControlSkinChanged;
		}
		if (_frontPanel != null)
		{
			_frontPanel.PropertyChanged -= OnFrontPanelPropertyChanged;
		}
		base.Detach();
	}

	private void OnFrontPanelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (sender != null && e.PropertyName == "FrontPanelCanvas")
		{
			FrontPanel element = (FrontPanel)sender;
			if (_referencedFile != null && _referencedFile.Envoy != null)
			{
				ISkinUpdater skinUpdater = Host.GetExportedValue<IDocumentManager>().GetAlreadyBoundDocument(_referencedFile.Envoy) as ISkinUpdater;
				SkinHelpers.SetupSkins(skinUpdater, element);
			}
			ControlSkinChanged(_skin, e);
		}
	}

	private void ControlSkinChanged(object sender, PropertyChangedEventArgs e)
	{
		FrontPanelSkin frontPanelSkin = (FrontPanelSkin)sender;
		if (VirtualInstrument == null)
		{
			return;
		}
		Document alreadyBoundDocument = Host.GetExportedValue<IDocumentManager>().GetAlreadyBoundDocument(AssociatedItem);
		ISkinUpdater skinUpdater = alreadyBoundDocument as ISkinUpdater;
		FrontPanel frontPanel = VirtualInstrument.FrontPanel;
		if (frontPanel != null)
		{
			frontPanel.SetValueProperty(new PropertyIdentifier("ControlSkin"), frontPanelSkin.SkinName, useTransactions: false);
			if (skinUpdater != null)
			{
				SkinHelpers.ApplyControlSkin(skinUpdater, frontPanelSkin.SkinName, Host.GetExportedValue<XamlElementFactory>());
			}
		}
	}

	public void SomeMethod()
	{
	}
}
