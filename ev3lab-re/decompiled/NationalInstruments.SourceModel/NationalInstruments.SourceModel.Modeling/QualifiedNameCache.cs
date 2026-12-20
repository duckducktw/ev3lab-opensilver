using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class QualifiedNameCache
{
	public IQualifiedScope Scope { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public HashSet<string> Names { get; set; }

	public QualifiedNameCache(IQualifiedScope scope)
	{
		Scope = scope;
		Names = new HashSet<string>(from o in scope.QualifiedObjects
			where o.Name != null
			select QualifiedName.ToStringOrDefault(o.Name));
	}
}
