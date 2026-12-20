using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class ClusterItem : Element
{
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be used in the future")]
	internal Type ClusterType { get; private set; }

	public ClusterItem(Element parent, string name, Type clusterType)
		: base(parent, name, null)
	{
		parent.VerifyArgumentIsNotNull("parent");
		clusterType.VerifyArgumentIsNotNull("clusterType");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		ClusterType = clusterType;
	}
}
