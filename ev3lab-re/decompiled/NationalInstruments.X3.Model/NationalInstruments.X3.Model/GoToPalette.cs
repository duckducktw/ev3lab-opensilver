using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model;

[Export(typeof(IRichTextButton))]
public class GoToPalette : JavaScriptCommand, IRichTextButton, IArgumentChoices
{
	[Import]
	public PaletteModel PaletteModel { get; set; }

	public ReadOnlyCollection<ArgumentChoice> ArgumentChoices
	{
		get
		{
			Collection<ArgumentChoice> collection = new Collection<ArgumentChoice>();
			foreach (PaletteElementCategory rootCategory in PaletteModel.RootCategories)
			{
				foreach (PaletteElement element in rootCategory.Elements)
				{
					if (element is X3PaletteElementLeaf)
					{
						X3PaletteElementLeaf x3PaletteElementLeaf = (X3PaletteElementLeaf)element;
						ArgumentChoice argumentChoice = new ArgumentChoice();
						argumentChoice.Key = x3PaletteElementLeaf.BlockDefinition.PolyGroup.Name;
						argumentChoice.DisplayValue = x3PaletteElementLeaf.BlockDefinition.PolyGroup.DisplayName;
						ArgumentChoice item = argumentChoice;
						collection.Add(item);
					}
				}
			}
			return new ReadOnlyCollection<ArgumentChoice>(collection);
		}
	}

	public GoToPalette()
		: base(NationalInstruments.X3.Localization.Model.ActionShowPaletteItem, NationalInstruments.X3.Localization.Model.ActionShowPaletteItemDefaultButton, "ShowPaletteItem", new List<string> { NationalInstruments.X3.Localization.Model.ActionShowPaletteItemArgument1 }, "ContentEditorActionPickerGoToPaletteBlock", null)
	{
	}
}
