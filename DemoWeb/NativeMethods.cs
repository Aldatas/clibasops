using System.Runtime.InteropServices;

namespace DemoWeb;

internal static class NativeMethods
{
    [DllImport("library", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int add(int a, int b);

    [DllImport("library", CallingConvention = CallingConvention.Cdecl)]
    internal static extern double multiply(double a, double b);

    [DllImport("library", CallingConvention = CallingConvention.Cdecl)]
    internal static extern long add_loop(int iterations);

    [DllImport("library", CallingConvention = CallingConvention.Cdecl)]
    internal static extern double multiply_loop(int iterations);
}
