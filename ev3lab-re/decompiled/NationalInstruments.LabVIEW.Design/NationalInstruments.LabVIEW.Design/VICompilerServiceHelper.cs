using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.Design;

public static class VICompilerServiceHelper
{
	public static IVICompilerService GetCompilerService(SourceFile file)
	{
		return file?.Envoy.QueryService<IVICompilerService>().FirstOrDefault();
	}
}
