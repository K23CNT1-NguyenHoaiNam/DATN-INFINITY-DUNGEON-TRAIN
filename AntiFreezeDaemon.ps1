$code = @"
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

public class AntiFreezeResumer {
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern IntPtr OpenThread(uint dwDesiredAccess, bool bInheritHandle, uint dwThreadId);
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern uint ResumeThread(IntPtr hThread);
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr hObject);

    public static void ScanAndResume() {
        string[] targets = new[] { "netcorerun", "cmd", "bee_backend", "conhost" };
        foreach (var name in targets) {
            Process[] procs = Process.GetProcessesByName(name);
            foreach (var p in procs) {
                try {
                    foreach (ProcessThread t in p.Threads) {
                        try {
                            if (t.ThreadState == System.Diagnostics.ThreadState.Wait && 
                                t.WaitReason == ThreadWaitReason.Suspended) {
                                IntPtr h = OpenThread(0x0002, false, (uint)t.Id);
                                if (h != IntPtr.Zero) {
                                    uint prev = ResumeThread(h);
                                    CloseHandle(h);
                                    if (prev > 0) {
                                        Console.WriteLine("[AntiFreeze] Resumed thread " + t.Id + " in " + p.ProcessName + " (PID " + p.Id + ")");
                                    }
                                }
                            }
                        } catch { }
                    }
                } catch { }
            }
        }
    }
}
"@
if (-not ([System.Management.Automation.PSTypeName]'AntiFreezeResumer').Type) {
    Add-Type -TypeDefinition $code
}

Write-Host "AntiFreeze Daemon started."
while ($true) {
    [AntiFreezeResumer]::ScanAndResume()
    Start-Sleep -Milliseconds 250
}
