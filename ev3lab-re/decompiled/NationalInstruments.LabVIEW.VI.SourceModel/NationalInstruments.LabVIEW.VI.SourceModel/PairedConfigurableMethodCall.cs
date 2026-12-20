using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export]
public class PairedConfigurableMethodCall : ConfigurableMethodCall, ISelectableSlaveElement, IMergeSource
{
	public const string SwitchingCaseTypeTagName = "SwitchingCaseType";

	public string PairedStructureIdentifierForParse { get; set; }

	public ConfigurableCaseStructure PairedStructure { get; set; }

	public override bool CanDelete => true;

	public override bool Reparentable => true;

	public override bool Selectable => false;

	public ConfigurableMethodTerminal CaseTerminal
	{
		get
		{
			BlockInfoForDFIR blockInfoForDFIR = BlockInfoForDFIR;
			return ConfigurableMethodTerminals.Where((ConfigurableMethodTerminal t) => blockInfoForDFIR.TerminalHasDirective(t.Name, X3TerminalCompilerDirective.Result)).FirstOrDefault();
		}
	}

	public IDataType CaseTerminalType
	{
		get
		{
			ConfigurableMethodTerminal caseTerminal = CaseTerminal;
			if (caseTerminal != null)
			{
				return caseTerminal.DataType;
			}
			return BuiltinDataType.Void;
		}
	}

	public IEnumerable<Element> ItemsToAddToSelection => Enumerable.Empty<Element>();

	public IEnumerable<Element> ItemsToAddToBuilder => Enumerable.Empty<Element>();

	public Element SelectableMasterElement => PairedStructure;

	public PairedConfigurableMethodCall SwitchCaseType()
	{
		if (TransactionManager.ActiveCompositeTransaction != null)
		{
			TransactionManager.ActiveCompositeTransaction.AddTag(new BasicTag(CoreBatchRule.AllowResizeToHideNodesTag));
			TransactionManager.ActiveCompositeTransaction.AddTag(new BasicTag("SwitchingCaseType"));
		}
		ConfigurableCaseSwitcher configurableCaseSwitcher = ((!(PairedStructure is ConfigurableFlatCaseStructure)) ? ((ConfigurableCaseSwitcher)new ConfigurableCaseSwitcherToFlat(this)) : ((ConfigurableCaseSwitcher)new ConfigurableCaseSwitcherToTabbed(this)));
		return configurableCaseSwitcher.DoSwitch();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitPairedConfigurableMethodCall(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public void AddFusedParameters(MergeScriptBuilder builder)
	{
	}

	public void ProcessItem(MergeScriptResolver resolver, IMergeTarget target)
	{
		if (Diagram == null && PairedStructure == null)
		{
			ParsedMergeItem parsedMergeItem = resolver.ParsedElements.SingleOrDefault((ParsedMergeItem item) => item.Element is ConfigurableCaseStructure && ((ConfigurableCaseStructure)item.Element).Identifier == PairedStructureIdentifierForParse);
			if (parsedMergeItem != null)
			{
				SetPairedStructure((ConfigurableCaseStructure)parsedMergeItem.Element);
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private void SetPairedStructure(ConfigurableCaseStructure structure)
	{
		PairedStructure = structure;
		if (PairedStructure.PairedConfigurableMethodCallIdentifierForParse != Identifier)
		{
			throw new InvalidOperationException("paired nodes disagree about pairing");
		}
		PairedStructure.PairedConfigurableMethodCall = this;
		PairedStructureIdentifierForParse = null;
		PairedStructure.PairedConfigurableMethodCallIdentifierForParse = null;
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		if (PairedStructure == null && Diagram.TryGetConnectable(PairedStructureIdentifierForParse, out var connectable))
		{
			SetPairedStructure((ConfigurableCaseStructure)connectable);
		}
	}
}
