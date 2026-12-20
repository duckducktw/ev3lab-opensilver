using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class FallbackProjectRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	private SourceFileReference _document;



	public FallbackProjectRibbonGroup(SourceFileReference document)
	{
		InitializeComponent();
		_document = document;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void _projectDeleteButton_Activate(object sender, ActivateEventArgs e)
	{
		_document.Delete(null, prompt: false, null);
	}

}
