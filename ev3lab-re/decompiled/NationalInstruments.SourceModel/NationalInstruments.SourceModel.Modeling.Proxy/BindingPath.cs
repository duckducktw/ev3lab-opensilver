using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "This struct does not need to override equality operators.")]
public struct BindingPath
{
	public string LogicalPath { get; set; }

	public string CompiledPath { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "runTime", Justification = "TODO")]
	public BindingPath(string editTimePath, string runTimePath)
	{
		this = default;
		LogicalPath = editTimePath;
		CompiledPath = runTimePath;
	}

	public BindingPath(string editTimePath)
	{
		this = default;
		LogicalPath = editTimePath;
		CompiledPath = editTimePath;
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(CompiledPath) && CompiledPath != LogicalPath)
		{
			return string.Format(CultureInfo.CurrentCulture, "{{{0} {1}}}", new object[2] { LogicalPath, CompiledPath });
		}
		return string.Format(CultureInfo.CurrentCulture, "{{{0}}}", new object[1] { LogicalPath });
	}
}
