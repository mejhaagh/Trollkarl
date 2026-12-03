using JetBrains.Annotations;

namespace Trollkarl.Model;

public readonly record struct Id<[UsedImplicitly] T>(int Index);
