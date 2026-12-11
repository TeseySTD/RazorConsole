// Copyright (c) RazorConsole. All rights reserved.

namespace RazorConsole.Core.Layout;

/// <summary>Feature flag of the retained tree spike (#466).</summary>
internal enum RetainedMode
{
    /// <summary>Every render clones the tree, translates it and lays it out.</summary>
    Off,

    /// <summary>Unchanged subtrees keep their snapshot clone; translation and layout stay full.</summary>
    Snapshot,

    /// <summary>Unchanged subtrees also keep their widgets and their layout.</summary>
    Full,
}

internal static class RetainedTree
{
    public const string Variable = "RAZORCONSOLE_RETAINED_TREE";

    public static RetainedMode FromEnvironment()
        => Environment.GetEnvironmentVariable(Variable) switch
        {
            "1" => RetainedMode.Full,
            "snapshot" => RetainedMode.Snapshot,
            _ => RetainedMode.Off,
        };
}

/// <summary>The widget a node was last translated to, and the snapshot node it was translated from.</summary>
internal sealed class RetainedSlot
{
    public Vdom.VNode? Source { get; set; }

    public Widget? Widget { get; set; }
}
