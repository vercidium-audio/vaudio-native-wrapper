// Human-created

using System;
using System.Runtime.InteropServices;

namespace vaudionativewrapper
{
    public static class EAXReverbResultsBindings
    {
        /// <summary>
        /// Returns a pointer to the relative direction Vector for the given emitter, or null if not set.
        /// </summary>
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaEAXReverbGetRelativeDirection")]
        public static extern unsafe Vector* GetRelativeDirection(IntPtr eax, IntPtr emitter);

        /// <summary>
        /// Gets the low and high frequency relative gains for the given emitter. Returns false if not set.
        /// </summary>
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaEAXReverbGetRelativeGains")]
        [return: MarshalAs(UnmanagedType.U1)]
        public static extern bool GetRelativeGains(IntPtr eax, IntPtr emitter, out float gainLF, out float gainHF);
    }
}
