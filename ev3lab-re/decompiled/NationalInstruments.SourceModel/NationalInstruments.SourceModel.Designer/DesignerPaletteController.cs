using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Designer;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(DesignerPaletteController))]
public sealed class DesignerPaletteController
{
	[Import]
	public ICompositionHost Host { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IDesignerPaletteLoader, IPaletteLoaderInfo>> PaletteLoaders { get; set; }

	private Dictionary<string, DesignerPaletteBase> PaletteBaseMap { get; set; }

	public IEnumerable<DesignerPaletteBase> LoadedPalettes => PaletteBaseMap.Values;

	public event EventHandler<CancelPaletteElementEventArgs> PaletteElementSelecting;

	public event EventHandler<PaletteElementEventArgs> PaletteElementSelected;

	private void RemoveFromPaletteBaseMap(string paletteBaseName)
	{
		if (paletteBaseName != null && PaletteBaseMap.ContainsKey(paletteBaseName))
		{
			PaletteBaseMap.Remove(paletteBaseName);
		}
	}

	private void AddToPaletteBaseMap(DesignerPaletteBase newPaletteBase)
	{
		if (newPaletteBase != null)
		{
			if (!PaletteBaseMap.ContainsKey(newPaletteBase.PaletteBaseName))
			{
				PaletteBaseMap.Add(newPaletteBase.PaletteBaseName, newPaletteBase);
				DoFinalBaseLoadingTasks(newPaletteBase);
			}
			else if (newPaletteBase != PaletteBaseMap[newPaletteBase.PaletteBaseName])
			{
				throw new ArgumentException("Cannot overwrite a PaletteBase", "newPaletteBase");
			}
		}
	}

	internal void ChangePaletteBaseName(string oldName, string newName)
	{
		if (oldName != null && newName != null && PaletteBaseMap.ContainsKey(oldName))
		{
			DesignerPaletteBase value = PaletteBaseMap[oldName];
			PaletteBaseMap.Remove(oldName);
			PaletteBaseMap.Add(newName, value);
		}
	}

	public bool RemovePaletteBase(string paletteBaseName)
	{
		if (paletteBaseName != null && PaletteBaseMap.ContainsKey(paletteBaseName))
		{
			RemoveFromPaletteBaseMap(paletteBaseName);
			return true;
		}
		return false;
	}

	public DesignerPalette CreatePalette(DesignerEditControl editControl)
	{
		string paletteName = editControl.PaletteName;
		string paletteBaseName = editControl.PaletteBaseName;
		if (!string.IsNullOrEmpty(paletteName) && !string.IsNullOrEmpty(paletteBaseName))
		{
			return CreatePalette(paletteName, paletteBaseName);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "baseName", Justification = "TODO")]
	public DesignerPalette CreatePalette(string name, string baseName)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		DesignerPaletteBase paletteBase = GetPaletteBase(baseName);
		if (paletteBase == null)
		{
			throw new InvalidOperationException("Could not create palette with given baseName: " + baseName);
		}
		DesignerPalette exportedValue = Host.CompositionContainer.GetExportedValue<DesignerHierarchicalSingleBoxPalette>();
		exportedValue.PaletteBase = paletteBase;
		exportedValue.PaletteElementSelecting += OnPaletteElementSelecting;
		exportedValue.PaletteElementSelected += OnPaletteElementSelected;
		exportedValue.PaletteName = name;
		return exportedValue;
	}

	public DesignerPaletteBase GetPaletteBase(string name)
	{
		if (name != null && PaletteBaseMap.ContainsKey(name))
		{
			return PaletteBaseMap[name];
		}
		IEnumerable<IDesignerPaletteLoader> paletteLoader = GetPaletteLoader(name);
		if (paletteLoader.Any())
		{
			DesignerPaletteBase exportedValue = Host.CompositionContainer.GetExportedValue<DesignerPaletteBase>();
			exportedValue.PaletteBaseName = name;
			AddToPaletteBaseMap(exportedValue);
			return exportedValue;
		}
		return null;
	}

	public bool AddPaletteXmlIntoGroup(string paletteBaseName, Stream xmlStream)
	{
		if (paletteBaseName != null && PaletteBaseMap.ContainsKey(paletteBaseName))
		{
			return PaletteBaseMap[paletteBaseName].AddPaletteXml(xmlStream);
		}
		return false;
	}

	internal IEnumerable<IDesignerPaletteLoader> GetPaletteLoader(string name)
	{
		foreach (Lazy<IDesignerPaletteLoader, IPaletteLoaderInfo> info in PaletteLoaders)
		{
			if (name == info.Metadata.PaletteName)
			{
				yield return info.Value;
			}
		}
	}

	private void OnPaletteElementSelected(object sender, PaletteElementEventArgs e)
	{
		if (PaletteElementSelected != null)
		{
			PaletteElementSelected(sender, e);
		}
	}

	private void OnPaletteElementSelecting(object sender, CancelPaletteElementEventArgs e)
	{
		if (PaletteElementSelecting != null)
		{
			PaletteElementSelecting(sender, e);
		}
	}

	public DesignerPaletteController()
	{
		PaletteBaseMap = new Dictionary<string, DesignerPaletteBase>();
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "paletteModel", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DoFinalBaseLoadingTasks(DesignerPaletteBase paletteModel)
	{
	}
}
