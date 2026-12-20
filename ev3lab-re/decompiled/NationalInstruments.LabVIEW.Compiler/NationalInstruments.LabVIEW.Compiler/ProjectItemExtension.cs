using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class ProjectItemExtension
{
	internal static IEnumerable<T> LookupQueryService<T>(this Envoy envoy)
	{
		IEnumerable<T> enumerable = envoy.QueryService<T>();
		if (enumerable.Count() != 0)
		{
			return enumerable;
		}
		Envoy envoy2 = envoy.GetAncestors().OfType<Envoy>().FirstOrDefault();
		if (envoy2 != null)
		{
			return envoy2.LookupQueryService<T>();
		}
		return null;
	}

	internal static ITargetCompilerServices FindTargetCompilerServices(this Envoy envoy, ICompositionHost host)
	{
		if (envoy != null)
		{
			IEnumerable<ITargetCompilerServices> enumerable = envoy.LookupQueryService<ITargetCompilerServices>();
			if (enumerable != null && enumerable.Count() != 0)
			{
				return enumerable.First();
			}
			return host.CreateInstance<CLRTargetCompilerServices>();
		}
		return null;
	}
}
