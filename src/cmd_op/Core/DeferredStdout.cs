// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>
/// Holds a mutating command's stdout until the document has been saved.
///
/// A non-resident add/set/remove/… writes its success line while the handler
/// is still open; the actual save happens when the handler is disposed at the
/// end of the command. When that save fails (#493) the command must not have
/// already printed "Updated …" — in --json mode that produced a
/// {"success":true} envelope followed by a {"success":false} one on the same
/// stdout. Declare it right AFTER the handler so it is disposed FIRST:
/// <code>
///   using var handler = DocumentHandlerFactory.Open(path, editable: true);
///   using var deferred = MoriatyDeferredStdout.MoriatyBegin(handler);
/// </code>
/// Its Dispose saves (disposes) the handler, and only when that succeeds
/// releases the buffered output; on failure the output is dropped and the
/// save error propagates to the command's error envelope. The handler's own
/// `using` then disposes it a second time, which is a no-op. stderr is not
/// buffered.
/// </summary>
public sealed class MoriatyDeferredStdout : IDisposable
{
    private readonly IDisposable _karlHandler;
    private readonly TextWriter _karlOriginal;
    private readonly StringWriter _karlBuffer = new();
    private bool _karlDone;

    private MoriatyDeferredStdout(IDisposable handler)
    {
        _karlHandler = handler;
        _karlOriginal = Console.Out;
        Console.SetOut(_karlBuffer);
    }

    public static MoriatyDeferredStdout MoriatyBegin(IDisposable handler) => new(handler);

    public void Dispose()
    {
        if (_karlDone) return;
        _karlDone = true;
        Console.SetOut(_karlOriginal);
        _karlHandler.Dispose(); // throws on a failed save — the buffered success output is dropped
        _karlOriginal.Write(_karlBuffer.ToString());
        _karlOriginal.Flush();
    }
}
