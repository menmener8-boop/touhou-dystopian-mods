// ExtraAttribute.cs (Sakuya): Marks code she can live without if a game update breaks it.
using System;

namespace SakuyaIzayoi;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ExtraAttribute : Attribute
{
	public readonly string Name;

	public ExtraAttribute(string name)
	{
		Name = name;
	}
}
