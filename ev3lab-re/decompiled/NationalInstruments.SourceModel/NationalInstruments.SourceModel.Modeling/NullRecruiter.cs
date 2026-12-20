using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class NullRecruiter : ITransactionRecruiter
{
	private static NullRecruiter _nullRecruiter;

	public static NullRecruiter Current => _nullRecruiter;

	public RecruiterType RecruiterType => RecruiterType.Null;

	public IList<TransactionItem> Items => new List<TransactionItem>();

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static NullRecruiter()
	{
		_nullRecruiter = new NullRecruiter();
	}

	private NullRecruiter()
	{
	}

	public void MergeRecruiter(ITransactionRecruiter nestedRecruiter)
	{
		if (nestedRecruiter != null && nestedRecruiter != this)
		{
			nestedRecruiter.Items.Clear();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "registeringElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NullRecruiter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "instanceRuleType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "targetElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public InstanceRule RegisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement)
	{
		throw new InvalidOperationException("Cannot register an instance rule in a NullRecruiter");
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "targetElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "instanceRuleType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "registeringElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NullRecruiter", Justification = "TODO")]
	public void UnregisterInstanceRule(Element registeringElement, Type instanceRuleType, Element targetElement)
	{
		throw new InvalidOperationException("Cannot register an instance rule in a NullRecruiter");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NullRecruiter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "targetElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "touchRuleType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public TouchRule RegisterTouchRule(Type touchRuleType, Element targetElement)
	{
		throw new InvalidOperationException("Cannot register an instance rule in a NullRecruiter");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NullRecruiter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "targetElement", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "touchRuleType", Justification = "TODO")]
	public void UnregisterTouchRule(Type touchRuleType, Element targetElement)
	{
		throw new InvalidOperationException("Cannot register an instance rule in a NullRecruiter");
	}

	public void RecordTransaction(TransactionItem item)
	{
	}
}
