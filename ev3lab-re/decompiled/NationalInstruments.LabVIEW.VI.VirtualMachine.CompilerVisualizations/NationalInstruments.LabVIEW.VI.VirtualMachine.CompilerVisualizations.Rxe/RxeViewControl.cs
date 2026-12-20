using System;
using System.Collections.ObjectModel;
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

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

public sealed partial class RxeViewControl : UserControl, INotifyPropertyChanged
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static readonly Guid WindowID = new Guid("{BD4709B6-D2E4-4926-81F5-FF2EFBF0AFB6}");

	private string _headerInfoText;

	private RxeCodeStreamReader _rxeBytes;

	private ObservableCollection<string> _architechures;

	private ObservableCollection<string> _clumpInstructions;

	private ObservableCollection<ClumpView> _clumpsView;












	[Import]
	public ITargetCommunication TargetCommunication { get; set; }

	public string HeaderInfoText
	{
		get
		{
			return _headerInfoText;
		}
		set
		{
			_headerInfoText = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public RxeCodeStreamReader RxeBuffer => _rxeBytes;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Architechures", Justification = "TODO")]
	public ObservableCollection<string> Architechures => _architechures;

	public ObservableCollection<string> ClumpInstructions => _clumpInstructions;

	public ObservableCollection<ClumpView> ClumpsView => _clumpsView;

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public RxeViewControl()
	{
		InitializeComponent();
		_architechures = new ObservableCollection<string>();
		_clumpInstructions = new ObservableCollection<string>();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "TODO")]
	private void B2Click(object sender, RoutedEventArgs e)
	{
		if (TargetCommunication.RuntimeType != "NXT")
		{
			DebugHostSupport.LogMessage("Compile Time: Can't compile, wrong target.");
			TimeToCompile.Text = "Wrong target type selected";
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
			string text = "Compile Time:" + timeSpan.Milliseconds.ToString(CultureInfo.InvariantCulture);
			DebugHostSupport.LogMessage(text);
			TimeToCompile.Text = text;
			LoadRxeStream(memoryStream);
		}
		else
		{
			DebugHostSupport.LogMessage("Compile Time: Can't compile, user's source has errors.");
			TimeToCompile.Text = "Can't Compile";
		}
	}

	private void B3Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		OpenFileDialog val = new OpenFileDialog();
		val.Multiselect = false;
		val.Filter = "RXE Files (*.rxe)|*.rxe";
		_ = val.ShowDialog().Value;
		FileStream fileStream = val.File.OpenRead();
		if (fileStream != null)
		{
			LoadRxeStream(fileStream);
		}
	}

	private void LoadRxeStream(Stream stream)
	{
		_rxeBytes = new RxeCodeStreamReader(stream);
		_headerInfoText = _rxeBytes.GetFileHeaderInfo();
		_clumpsView = new ObservableCollection<ClumpView>();
		int num = 0;
		foreach (ClumpRecord clump in _rxeBytes.Clumps)
		{
			string text = " ";
			foreach (byte downStreamClump in clump.DownStreamClumps)
			{
				text = text + downStreamClump.ToString(CultureInfo.InvariantCulture) + ", ";
			}
			_clumpsView.Add(new ClumpView
			{
				Name = num.ToString(CultureInfo.InvariantCulture),
				Address = clump.InstructionAddress,
				FireCount = clump.FireCount,
				DepCount = clump.DependentCount,
				DownStream = text
			});
			num++;
		}
		((FrameworkElement)this).DataContext = null;
		((FrameworkElement)this).DataContext = this;
		_clumpInstructions.Clear();
	}

	private void ClumpListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object selectedItem = ClumpListBox.SelectedItem;
		if (selectedItem == null)
		{
			return;
		}
		_clumpInstructions.Clear();
		ClumpView clumpView = selectedItem as ClumpView;
		InstructionDecoder instructionDecoder = new InstructionDecoder(_rxeBytes.GetBinaryBuffer(), _rxeBytes.CodeOffset, clumpView.Address * 2);
		int num = 0;
		foreach (Instruction item2 in instructionDecoder.Instructions())
		{
			string item = InstrucionFormatter.ToString(item2);
			_clumpInstructions.Add(item);
			if (num++ > 1000)
			{
				break;
			}
		}
	}

}
