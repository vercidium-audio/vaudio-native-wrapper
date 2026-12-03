// Human-created

using System;
using System.Runtime.InteropServices;

namespace vaudionativewrapper
{
    public static class ReverbResultsBindings
    {
        /// <summary>
        /// Get a pointer to the relative direction Vector for the given emitter, or null if the emitter does not have relative reverb enabled.
        /// </summary>
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaReverbGetRelativeDirection")]
        public static extern unsafe Vector* GetRelativeDirection(IntPtr reverb, IntPtr emitter);

        /// <summary>
        /// Get the low- and high-frequency relative gains for the given emitter. Returns false if the emitter does not have relative reverb enabled.
        /// </summary>
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaReverbGetRelativeGains")]
        [return: MarshalAs(UnmanagedType.U1)]
        public static extern bool GetRelativeGains(IntPtr reverb, IntPtr emitter, out float gainLF, out float gainHF);
    }
}
