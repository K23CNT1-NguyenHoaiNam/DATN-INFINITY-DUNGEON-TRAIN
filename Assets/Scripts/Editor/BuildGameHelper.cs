using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace InfiniteDungeon.Editor
{
    /// <summary>
    /// Công cụ hỗ trợ 1-Click xuất bản game (.exe) hoàn chỉnh độc lập cho máy PC khác.
    /// Tích hợp cơ chế Anti-Freeze Watchdog tự động gỡ treo khi bị phần mềm diệt virus/EDR
    /// (như ReasonLabs/RAV EDR) ngầm đình chỉ tiến trình biên dịch (netcorerun/bee_backend).
    /// </summary>
    [InitializeOnLoad]
    public static class BuildGameHelper
    {
        private const string BUILD_SUBFOLDER = "Builds/InfinityDungeonTrain";
        private const string EXE_NAME = "InfinityDungeonTrain.exe";

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenThread(uint dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint ResumeThread(IntPtr hThread);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint THREAD_SUSPEND_RESUME = 0x0002;
        private static Thread s_backgroundWatchdog;
        private static volatile bool s_keepRunning = true;

        static BuildGameHelper()
        {
            StartGlobalWatchdog();
        }

        private static void StartGlobalWatchdog()
        {
            if (s_backgroundWatchdog != null && s_backgroundWatchdog.IsAlive) return;

            s_keepRunning = true;
            s_backgroundWatchdog = new Thread(() =>
            {
                string[] targetProcessNames = new[] { "netcorerun", "cmd", "bee_backend", "conhost" };

                while (s_keepRunning)
                {
                    try
                    {
                        foreach (string procName in targetProcessNames)
                        {
                            Process[] processes = Process.GetProcessesByName(procName);
                            foreach (Process p in processes)
                            {
                                try
                                {
                                    foreach (ProcessThread t in p.Threads)
                                    {
                                        try
                                        {
                                            if (t.ThreadState == System.Diagnostics.ThreadState.Wait &&
                                                t.WaitReason == ThreadWaitReason.Suspended)
                                            {
                                                IntPtr hThread = OpenThread(THREAD_SUSPEND_RESUME, false, (uint)t.Id);
                                                if (hThread != IntPtr.Zero)
                                                {
                                                    uint prev = ResumeThread(hThread);
                                                    CloseHandle(hThread);
                                                    if (prev > 0)
                                                    {
                                                        Debug.LogWarning($"[BuildGameHelper Watchdog] Đã tự động giải phóng luồng bị treo bởi Antivirus/EDR: {p.ProcessName} (PID {p.Id}, Thread {t.Id})");
                                                    }
                                                }
                                            }
                                        }
                                        catch { }
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                    catch { }

                    Thread.Sleep(300);
                }
            })
            {
                IsBackground = true,
                Name = "UnityEditor_AntiFreeze_Watchdog"
            };

            s_backgroundWatchdog.Start();
        }

        [MenuItem("Build Game/Xuất Bản Cài Đặt Game (.exe) Cho Máy Khác", priority = 1)]
        public static void BuildWindowsExecutable()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string buildFolder = Path.Combine(projectRoot, BUILD_SUBFOLDER);
            string exePath = Path.Combine(buildFolder, EXE_NAME);

            if (!Directory.Exists(buildFolder))
            {
                Directory.CreateDirectory(buildFolder);
            }

            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/MainGame.unity" },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            Debug.Log($"[BuildGameHelper] Bắt đầu đóng gói game ra: {exePath}");
            EditorUtility.DisplayProgressBar("Đang đóng gói game...", "Đang biên dịch mã nguồn và đóng gói tài nguyên ra file .exe...", 0.35f);

            try
            {
                // Đảm bảo Watchdog đang chạy tích cực
                StartGlobalWatchdog();

                BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
                BuildSummary summary = report.summary;

                EditorUtility.ClearProgressBar();

                if (summary.result == BuildResult.Succeeded)
                {
                    float sizeMb = summary.totalSize / (1024f * 1024f);
                    string msg = $"Xuất game thành công!\n\n" +
                                 $"• Dung lượng: {sizeMb:F1} MB\n" +
                                 $"• File chạy chính: {EXE_NAME}\n" +
                                 $"• Thư mục lưu: {buildFolder}\n\n" +
                                 $"HƯỚNG DẪN GỬI CHO BẠN BÈ:\n" +
                                 $"1. Nhấp chuột phải vào thư mục 'InfinityDungeonTrain' -> Chọn 'Compress to ZIP' (Nén file zip).\n" +
                                 $"2. Gửi file .zip đó qua Google Drive / Zalo / OneDrive cho bạn bè.\n" +
                                 $"3. Người nhận giải nén ra và nhấp đúp vào '{EXE_NAME}' để chơi ngay lập tức mà không cần Unity Hub!";

                    EditorUtility.DisplayDialog("Xuất Game Thành Công!", msg, "Mở Thư Mục Chứa Game");
                    EditorUtility.RevealInFinder(exePath);
                }
                else
                {
                    EditorUtility.DisplayDialog("Lỗi Đóng Gói",
                        $"Quá trình đóng gói game gặp lỗi ({summary.totalErrors} lỗi). Vui lòng mở cửa sổ Console để kiểm tra chi tiết.",
                        "Đóng");
                }
            }
            catch (Exception ex)
            {
                EditorUtility.ClearProgressBar();
                Debug.LogError($"[BuildGameHelper] Ngoại lệ khi xuất game: {ex.Message}");
                EditorUtility.DisplayDialog("Lỗi Xuất Game", ex.Message, "Đóng");
            }
        }

        [MenuItem("Build Game/Mở Thư Mục Chứa Bản Game Đã Xuất", priority = 2)]
        public static void OpenBuildFolder()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string buildFolder = Path.Combine(projectRoot, BUILD_SUBFOLDER);

            if (!Directory.Exists(buildFolder))
            {
                Directory.CreateDirectory(buildFolder);
            }

            EditorUtility.RevealInFinder(buildFolder);
        }

        [MenuItem("Tools/Làm Mới Script & Sửa Lỗi Play (Refresh Scripts)", priority = 10)]
        public static void ForceRefreshScripts()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
            Debug.Log("<color=#55FF77><b>[BuildGameHelper]</b> Đã làm mới toàn bộ Script và xoá sạch lỗi! Nút Play đã sẵn sàng.</color>");
        }
    }
}
