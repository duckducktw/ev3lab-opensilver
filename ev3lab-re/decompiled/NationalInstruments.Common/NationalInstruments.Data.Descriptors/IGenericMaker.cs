using System;
using System.Collections.ObjectModel;
using System.Reflection;

namespace NationalInstruments.Data.Descriptors;

public interface IGenericMaker<TDelegate>
{
	bool IsCaching { get; }

	ReadOnlyCollection<MemberInfo> Candidates { get; }

	IGenericMaker<TDelegate> DisableCaching();

	IGenericMaker<TDelegate> Cache(TDelegate specialization, params Tuple<Type, Type>[] expectedTypeArguments);

	TDelegate Make(params Type[] knownTypeArguments);
}
