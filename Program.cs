using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using WindowsInput;
using WindowsInput.Native;

namespace StopJTA
{
    internal class Program
    {
        public static bool active = false;
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Title = "TarkovCloser";
            InputSimulator sim = new InputSimulator();
            Console.WriteLine("Нажмите F8 для выхода из сессии.");
            while (true)
            {
                if (sim.InputDeviceState.IsKeyDown(VirtualKeyCode.F8))
                {
                    Process[] process = Process.GetProcessesByName("EscapeFromTarkov");
                    if (process.Length > 0)
                    {
                        Stop(process);
                        Console.Clear();
                        Console.WriteLine("Процесс \"EscapeFromTarkov.exe\" убит.");
                        Thread.Sleep(200);
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Процесс \"EscapeFromTarkov.exe\" не найден.");
                    }
                    
                }
                Thread.Sleep(20);
            }
        }

        public static async void Stop(Process[] process)
        {
            await Task.Run(() =>
            {
                ProcessSuspendHelper.SuspendProcess(process[0].Id);
                TarkovClose();
            });
        }


        static void TarkovClose()
        {
            Process[] ps1 = System.Diagnostics.Process.GetProcessesByName("EscapeFromTarkov");
            foreach (Process p1 in ps1)
            {
                p1.Kill();
            }
        }

        public static class ProcessSuspendHelper
        {
            [DllImport("ntdll.dll")]
            private static extern uint NtSuspendProcess(IntPtr processHandle);

            [DllImport("ntdll.dll")]
            private static extern uint NtResumeProcess(IntPtr processHandle);

            [DllImport("kernel32.dll")]
            private static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, int processId);

            [DllImport("kernel32.dll")]
            private static extern bool CloseHandle(IntPtr handle);

            private const uint PROCESS_SUSPEND_RESUME = 0x0800;

            public static void SuspendProcess(int pid)
            {
                IntPtr processHandle = OpenProcess(PROCESS_SUSPEND_RESUME, false, pid);

                if (processHandle == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                try
                {
                    uint result = NtSuspendProcess(processHandle);
                    if (result != 0)
                        throw new Exception($"NtSuspendProcess failed with error code: {result}");
                }
                finally
                {
                    CloseHandle(processHandle);
                }
            }

            public static void ResumeProcess(int pid)
            {
                IntPtr processHandle = OpenProcess(PROCESS_SUSPEND_RESUME, false, pid);

                if (processHandle == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                try
                {
                    uint result = NtResumeProcess(processHandle);
                    if (result != 0)
                        throw new Exception($"NtResumeProcess failed with error code: {result}");
                }
                finally
                {
                    CloseHandle(processHandle);
                }
            }
        }
    }
}
