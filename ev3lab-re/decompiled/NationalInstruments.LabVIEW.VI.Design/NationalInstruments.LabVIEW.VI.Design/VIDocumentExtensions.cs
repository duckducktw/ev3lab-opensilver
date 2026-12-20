using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public static class VIDocumentExtensions
{
	public static VIDocument CreateNewVI(this IDocumentManager documentManager)
	{
		return (VIDocument)documentManager.CreateNewDocument("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", null);
	}

	public static SourceFileReference AddNewVI(this Project project)
	{
		return project.AddNewSourceFileReference("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", new QualifiedName("Untitled.vix"));
	}

	public static SourceFileReference AddNewVI(this Project project, QualifiedName name)
	{
		return project.AddNewSourceFileReference("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", name);
	}

	public static SourceFileReference AddNewVI(this Envoy parent)
	{
		return parent.AddNewSourceFileReference("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", new QualifiedName("Untitled.vix"));
	}

	public static SourceFileReference AddNewVI(this Envoy parent, QualifiedName name)
	{
		return parent.AddNewSourceFileReference("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument", name);
	}
}
