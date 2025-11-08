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
            Console.Title = "GTA leave";
            InputSimulator sim = new InputSimulator();
            Console.WriteLine("Нажмите F8 для выхода из сессии.");
            while (true)
            {
                if (sim.InputDeviceState.IsKeyDown(VirtualKeyCode.F8))
                {
                    Process[] process = Process.GetProcessesByName("GTA5_Enhanced");
                    if (!active)
                    {
                        if (process.Length > 0)
                        {
                            active = true;
                            Stop(process);
                            Thread.Sleep(200);
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Процесс \"GTA5_Enhanced.exe\" не найден.");
                            Thread.Sleep(300);
                            Console.Clear();
                            Console.WriteLine("Для выхода из сессии нажмите F8 .");
                        }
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
                
                int timer = 10;
                while (timer != 0)
                {
                    Console.Clear();
                    Console.WriteLine($"Процесс \"GTA5_Enhanced.exe\" остановлен.\nОсталось {timer} секунд.");
                    Thread.Sleep(999);
                    timer--;
                }
                ProcessSuspendHelper.ResumeProcess(process[0].Id);
                Console.Clear();
                Console.WriteLine("Процесс \"GTA5_Enhanced.exe\" возобновлён.");
                Thread.Sleep(1000);
                Console.Clear();
                Console.WriteLine("Нажмите F8 для выхода из сессии.");
                active = false;
            });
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
