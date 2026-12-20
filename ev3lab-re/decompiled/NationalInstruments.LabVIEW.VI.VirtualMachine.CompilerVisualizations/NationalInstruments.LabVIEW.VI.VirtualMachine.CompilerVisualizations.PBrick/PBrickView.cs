using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Compiler;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Target;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public sealed partial class PBrickView : UserControl, INotifyPropertyChanged
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid WindowID = new Guid("{658190E3-007E-47FF-9226-9206294768DE}");

	private PBrickCodeStreamReader _codeBytes;

	private string _headerInfoText;









	public PBrickCodeStreamReader PBrickStream => _codeBytes;

	public string HeaderInfoText
	{
		get
		{
			return _headerInfoText;
		}
		set
		{
			_headerInfoText = value;
			OnPropertyChanged("HeaderInfoText");
		}
	}

	[Import]
	public ITargetCommunication TargetCommunication { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public PBrickView()
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
	}

	private void LoadButtonClick(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		OpenFileDialog val = new OpenFileDialog();
		val.Multiselect = false;
		_ = val.ShowDialog().Value;
		FileStream fileStream = val.File.OpenRead();
		if (fileStream != null)
		{
			LoadPBrickStream(fileStream);
		}
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "TODO")]
	private void CompileButtonClick(object sender, RoutedEventArgs e)
	{
		if (TargetCommunication.RuntimeType != "PBR")
		{
			DebugHostSupport.LogMessage("Compile Time: Can't compile, wrong target.");
			return;
		}
		DateTime now = DateTime.Now;
		Document activeDocument = DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocument;
		VICompilerService vICompilerService = activeDocument.Envoy.QueryService<IVICompilerService>().FirstOrDefault() as VICompilerService;
		vICompilerService.Compile();
		ExecutionAndDebugVI executionAndDebugVI = vICompilerService.ExecutionVI as ExecutionAndDebugVI;
		MemoryStream memoryStream = null;
		if (executionAndDebugVI != null)
		{
			memoryStream = new MemoryStream(executionAndDebugVI.DeployedPackage.Package.GetBinary());
		}
		DateTime now2 = DateTime.Now;
		TimeSpan timeSpan = now2 - now;
		if (memoryStream != null)
		{
			string message = "Compile Time:" + timeSpan.Milliseconds.ToString(CultureInfo.InvariantCulture);
			DebugHostSupport.LogMessage(message);
			LoadPBrickStream(memoryStream);
		}
		else
		{
			DebugHostSupport.LogMessage("Compile Time: Can't compile, user's source has errors.");
		}
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Go away")]
	private void SaveButtonClick(object sender, RoutedEventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		Document activeDocument = DocumentEditSite.GetEditSite((DependencyObject)(object)this).UserInterface.ActiveDocument;
		VICompilerService vICompilerService = activeDocument.Envoy.QueryService<IVICompilerService>().FirstOrDefault() as VICompilerService;
		vICompilerService.Compile();
		ExecutionAndDebugVI executionAndDebugVI = vICompilerService.ExecutionVI as ExecutionAndDebugVI;
		MemoryStream memoryStream = null;
		if (executionAndDebugVI != null)
		{
			memoryStream = new MemoryStream(executionAndDebugVI.DeployedPackage.Package.GetBinary());
		}
		if (memoryStream == null)
		{
			return;
		}
		SaveFileDialog val = new SaveFileDialog();
		if (val.ShowDialog() == true)
		{
			using (Stream destination = val.OpenFile())
			{
				memoryStream.CopyTo(destination);
			}
		}
	}

	private void LoadPBrickStream(Stream stream)
	{
		_codeBytes = new PBrickCodeStreamReader(stream);
		HeaderInfoText = _codeBytes.GetImgHead();
		((FrameworkElement)this).DataContext = null;
		((FrameworkElement)this).DataContext = this;
	}

	private void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
