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
        static void Main(string[] args)
        {
            InputSimulator sim = new InputSimulator();
            while (true)
            {
                if (sim.InputDeviceState.IsKeyDown(VirtualKeyCode.F8))
                {
                    Process[] process = Process.GetProcessesByName("GTA5_Enhanced");
                    ProcessSuspendHelper.SuspendProcess(process[0].Id);
                    Thread.Sleep(9999);
                    ProcessSuspendHelper.ResumeProcess(process[0].Id);
                }
                Thread.Sleep(20);
            }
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
