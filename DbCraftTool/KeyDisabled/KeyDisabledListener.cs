using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices; 
using System.Windows.Input;

namespace DbCraftTool.KeyDisabled
{

    /// <summary>
    /// 按键监听
    /// </summary>
    public class KeyDisabledListener
    {
        /// <summary>
        /// 默认禁用的按键列表
        /// </summary>
        public static List<Key> Keys = new List<Key>
        {
            Key.LWin,
            Key.RWin
        };
         
        private static KeyDisabledListener singleton = null;


        /// <summary>
        /// 开启按键禁用监听器单例
        /// </summary>
        public static KeyDisabledListener CreateInstance
        {
            get
            {
                if (null == singleton)
                {
                    singleton = new KeyDisabledListener();
                }
                return singleton;
            }
        }


        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private LowLevelKeyboardProc _proc;
        private IntPtr _hookID = IntPtr.Zero;

        private static class NativeMethods
        {
            public const int WH_KEYBOARD_LL = 13;
            public const int WM_KEYDOWN = 0x0100;
            public const int WM_SYSKEYDOWN = 0x0104; // 用于 Alt 和 Win 键
            public const int WM_KEYUP = 0x0101;
            public const int WM_SYSKEYUP = 0x0105;

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool UnhookWindowsHookEx(IntPtr hhk);

            [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

            [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
            public static extern IntPtr GetModuleHandle(string lpModuleName);
        }

        public KeyDisabledListener(string UU)
        { 
        }
        public KeyDisabledListener()
        {
            _proc = HookCallback;
            _hookID = SetHook(_proc);
        }

        private IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (var curProcess = Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                return NativeMethods.SetWindowsHookEx(
                    NativeMethods.WH_KEYBOARD_LL,
                    proc,
                    NativeMethods.GetModuleHandle(curModule.ModuleName),
                    0);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Key key = KeyInterop.KeyFromVirtualKey(vkCode);
                 
                bool isWinKeyPressed = Keys.Contains(key);
                 
                if (isWinKeyPressed)
                {
                    return new IntPtr(1);  
                }
            } 
            return NativeMethods.CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        /// <summary>
        /// 取消钩子
        /// </summary>
        public void Dispose()
        {
            NativeMethods.UnhookWindowsHookEx(_hookID);
        }


    }



}
