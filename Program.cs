using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Gdi;
using Windows.Win32.UI.WindowsAndMessaging;

namespace HelloWinSharp
{
    /// <summary>
    /// Создание приложения Windows в стиле языка С но с использованием синтаксиса и компилятора  C#
    /// Так как создаем оконное приложение то делаем подготовительную работу для создания главного окна
    /// 1. Необходимо предварительно зарегистрировать т.н. класс окна (в данном случае термин класс не имеет никакого отношения к ООП)
    /// Это делается вызовом системной функции RegisterClassEx(&wndclass), где &wndclass это ссылка на специальную структуру WNDCLASS 
    /// или более новая WNDCLASSEX, которая заполняется параметрами и передается в функцию.
    /// Чтобы не описывать все структуры и функции WinApi с нуля будем использовать генератор Microsoft.Windows.CsWin32
    /// после регистрации создаем само окно вызовом CreateWindowEx выводим его на экран и запускаем главный цикл приложения
    /// Теперь в цикле постоянно считываем сообщения для нашего окна GetMessage() и передаем как параметр эти сообщения 
    /// посредством вызова функции DispatchMessage() которая вызовет call-back функцию окна зарегистрированную в классе окна.
    /// </summary>

    internal class Program
    {
        static unsafe void Main()
        {
            // Получаем HINSTANCE текущего модуля (возвращает типизированный FreeLibrarySafeHandle)
            using var hInstance = PInvoke.GetModuleHandle((string?)null);

            string appName = "HelloWin";
            string className = "CsWin32WindowClass";

            fixed (char* pClassName = className)
            {
                var wndClass = new WNDCLASSEXW()
                {
                    cbSize = (uint)Unsafe.SizeOf<WNDCLASSEXW>(),
                    style = WNDCLASS_STYLES.CS_HREDRAW | WNDCLASS_STYLES.CS_VREDRAW,
                    lpfnWndProc = WndProc,
                    hInstance = (HINSTANCE)hInstance.DangerousGetHandle(),
                    hIcon = PInvoke.LoadIcon(HINSTANCE.Null, PInvoke.IDI_APPLICATION),
                    hCursor = PInvoke.LoadCursor(HINSTANCE.Null, PInvoke.IDC_ARROW),
                    hbrBackground = (HBRUSH)(IntPtr)(SYS_COLOR_INDEX.COLOR_WINDOW + 1),
                    lpszClassName = pClassName
                };

                if (PInvoke.RegisterClassEx(in wndClass) == 0)
                {
                    throw new Exception($"Ошибка RegisterClassEx: {Marshal.GetLastWin32Error()}");
                }
            }

            // Создаем окно — строки и флаги полностью типизированы
            HWND hWnd = PInvoke.CreateWindowEx(
                WINDOW_EX_STYLE.WS_EX_LEFT,
                className,
                appName,
                WINDOW_STYLE.WS_OVERLAPPEDWINDOW,
                PInvoke.CW_USEDEFAULT, PInvoke.CW_USEDEFAULT,
                800, 600,
                HWND.Null,
                null,
                hInstance,
                null);

            if (hWnd.IsNull)
            {
                throw new Exception($"Ошибка CreateWindowEx: {Marshal.GetLastWin32Error()}");
            }

            PInvoke.ShowWindow(hWnd, SHOW_WINDOW_CMD.SW_SHOW);
            PInvoke.UpdateWindow(hWnd);


            while (PInvoke.GetMessage(out MSG msg, HWND.Null, 0, 0) > 0)
            {
                PInvoke.TranslateMessage(in msg);
                PInvoke.DispatchMessage(in msg);
            }

        }

        private static LRESULT WndProc(HWND hWnd, uint msg, WPARAM wParam, LPARAM lParam)
        {
            if (msg == PInvoke.WM_DESTROY)
            {
                PInvoke.PostQuitMessage(0);
                return (LRESULT)0;
            }

            return PInvoke.DefWindowProc(hWnd, msg, wParam, lParam);
        }
    }
}
