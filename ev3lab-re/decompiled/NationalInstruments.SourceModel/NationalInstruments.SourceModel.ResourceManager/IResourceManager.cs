using System;
using System.Reflection;

namespace NationalInstruments.SourceModel.ResourceManager;

public interface IResourceManager
{
	string LoadString(Type forType, string resourceName);

	string LoadString(Assembly assembly, string resourceName);
}
