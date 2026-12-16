using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TinyNvidiaUpdateChecker.Handlers;

internal static partial class ConsoleHelper
{

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AllocConsole();

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool AttachConsole(uint dwProcessId);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool FreeConsole();

    [LibraryImport("kernel32.dll", SetLastError = true)]
    public static partial IntPtr GetConsoleWindow();

    [LibraryImport("kernel32.dll", SetLastError = true)]
    private static partial uint GetConsoleProcessList([Out] uint[] lpdwProcessList, uint dwProcessCount);

    private const uint ATTACH_PARENT_PROCESS = 0xFFFFFFFF;

    public static bool debuggerAttached = Debugger.IsAttached;

    public static bool consoleAttached = false;

    /// <summary>
    /// Attaches to the calling console (e.g., cmd/PowerShell) or allocates a new console window if needed.
    /// </summary>
    public static void Init(string title)
    {
        if (MainConsole.showUI && !debuggerAttached)
        {
            consoleAttached = true;

            if (GetConsoleWindow() == IntPtr.Zero)
            {
                // Started without a parent console under the "detached" allocation policy (Explorer, Task Scheduler)
                AllocConsole();
            }
            else if (IsConsoleShared())
            {
                ConsoleHelper.WriteLine();
                MainConsole.noPrompt = true; // no prompt needed, we are in existing console
            }

            Console.Title = title;

            if (!MainConsole.debug)
            {
                GenericHandler.DisableQuickEdit();
            }
        }
        else if (!MainConsole.showUI && !debuggerAttached)
        {
            FreeConsole();
        }
    }

    public static void Write(string value = "")
    {
        if (!MainConsole.showUI) return;
        if (!consoleAttached) AttachConsole();
        if (debuggerAttached) AllocConsole();
        Console.Write(value);
    }

    public static void WriteLine(string value = "")
    {
        if (!MainConsole.showUI) return;
        if (!consoleAttached) AttachConsole();
        if (debuggerAttached) AllocConsole();
        Console.WriteLine(value);
    }

    /// <summary>
    /// True if another process (e.g. cmd/PowerShell) shares our console, false if the console was created for TNUC alone.
    /// </summary>
    private static bool IsConsoleShared()
    {
        uint[] processes = new uint[2];
        return GetConsoleProcessList(processes, (uint)processes.Length) > 1;
    }

    private static void AttachConsole()
    {
        if (GetConsoleWindow() == IntPtr.Zero)
        {
            bool success = AttachConsole(ATTACH_PARENT_PROCESS);
            consoleAttached = true;

            if (success)
            {
                WriteLine();
            }
            else
            {
                AllocConsole();
            }
        }
    }
}