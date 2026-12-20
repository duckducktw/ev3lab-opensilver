using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CreateFromTerminalRibbonGroup : RibbonGroup, IRibbonSelectionChanged
{
	private WireableTerminal _input;

	private WireableTerminal _output;

	private CreateFromTerminalCommandParameter _inputParams;

	private CreateFromTerminalCommandParameter _outputParams;

	public WireableTerminal InputTerminal
	{
		get
		{
			return _input;
		}
		set
		{
			_input = value;
			UpdateTerminals();
		}
	}

	public WireableTerminal OutputTerminal
	{
		get
		{
			return _output;
		}
		set
		{
			_output = value;
			UpdateTerminals();
		}
	}

	public CreateFromTerminalRibbonGroup(WireableTerminal inputTerminal, WireableTerminal outputTerminal)
		: this()
	{
		_input = inputTerminal;
		_output = outputTerminal;
		UpdateTerminals();
	}

	public CreateFromTerminalRibbonGroup()
	{
		_inputParams = new CreateFromTerminalCommandParameter(passToPlacement: false, null);
		_outputParams = new CreateFromTerminalCommandParameter(passToPlacement: false, null);
		RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)this, "BD_CREATE");
		RibbonPlacementProperties.SetRibbonGroupWeight((DependencyObject)(object)this, 0.1);
		Header = "Create";
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)RibbonButton.Create(RibbonItemSize.Medium, VIDiagramControl.CreateConstantCommand, _inputParams));
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)RibbonButton.Create(RibbonItemSize.Medium, VIDiagramControl.CreateInputTerminalCommand, _inputParams));
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)RibbonButton.Create(RibbonItemSize.Medium, VIDiagramControl.CreateOutputTerminalCommand, _outputParams));
	}

	public void UpdateFromInfo(CreateFromTerminalRibbonGroupInfo info)
	{
		if (info != null)
		{
			InputTerminal = info.InputTerminal;
			OutputTerminal = info.OutputTerminal;
		}
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		CreateFromTerminalRibbonGroupInfo info = GetInfo(selectedItems.Select((IDesignerItem item) => item.View));
		UpdateFromInfo(info);
	}

	public void Detach()
	{
	}

	public static CreateFromTerminalRibbonGroupInfo GetInfo(IEnumerable<FrameworkElement> elements)
	{
		if (elements.Count() != 1)
		{
			return null;
		}
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)elements.First());
		Wire wire = modelForVisual as Wire;
		Wireable wireable = modelForVisual as Wireable;
		if (modelForVisual is Structure)
		{
			return null;
		}
		if (wire != null)
		{
			WireTerminal wireTerminal = wire.InputTerminals.FirstOrDefault() as WireTerminal;
			if (wireTerminal == null)
			{
				wireTerminal = wire.OutputTerminals.FirstOrDefault() as WireTerminal;
			}
			if (wireTerminal != null && wireTerminal.ConnectedTerminal != null)
			{
				WireableTerminal connectedWireableTerminal = wireTerminal.ConnectedWireableTerminal;
				return new CreateFromTerminalRibbonGroupInfo(connectedWireableTerminal, connectedWireableTerminal);
			}
		}
		else if (wireable != null && Enumerable.Count(wireable.Terminals) <= 2)
		{
			WireableTerminal wireableTerminal = null;
			WireableTerminal wireableTerminal2 = null;
			if (Enumerable.Count(wireable.Terminals) == 1)
			{
				wireableTerminal = wireable.WireableTerminals.First();
				wireableTerminal2 = wireableTerminal;
			}
			else
			{
				if (Enumerable.Count(wireable.InputTerminals) == 1)
				{
					wireableTerminal = wireable.InputTerminals.First() as WireableTerminal;
				}
				if (Enumerable.Count(wireable.OutputTerminals) == 1)
				{
					wireableTerminal2 = wireable.OutputTerminals.First() as WireableTerminal;
				}
			}
			if (wireableTerminal != null || wireableTerminal2 != null)
			{
				wireableTerminal = wireableTerminal ?? wireableTerminal2;
				wireableTerminal2 = wireableTerminal2 ?? wireableTerminal;
				return new CreateFromTerminalRibbonGroupInfo(wireableTerminal, wireableTerminal2);
			}
		}
		return null;
	}

	private void UpdateTerminals()
	{
		_inputParams.Terminal = InputTerminal;
		_outputParams.Terminal = OutputTerminal;
	}
}
