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
        /// Returns a pointer to the low-frequency relative gain for the given emitter, or null if not set.
        /// </summary>
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaEAXReverbGetRelativeGainLF")]
        public static extern unsafe float* GetRelativeGainLF(IntPtr eax, IntPtr emitter);

        /// <summary>
        /// Returns a pointer to the high-frequency relative gain for the given emitter, or null if not set.
        /// </summary>
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaEAXReverbGetRelativeGainHF")]
        public static extern unsafe float* GetRelativeGainHF(IntPtr eax, IntPtr emitter);
    }
}
