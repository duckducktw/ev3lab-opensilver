using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class TargetModelAttribute : ExportAttribute, ITargetModel
{
	public string TargetModel { get; private set; }

	public string UserFriendlyName { get; set; }

	public TargetModelAttribute(string targetModel)
		: base(typeof(ITargetServicePublisher))
	{
		TargetModel = targetModel;
		UserFriendlyName = targetModel;
	}
}
