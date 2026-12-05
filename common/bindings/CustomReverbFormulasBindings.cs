// Human-created

using System.Runtime.InteropServices;

namespace vaudionativewrapper
{
    public static class CustomReverbFormulasBindings
    {
        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaCustomReverbFormulasCreate")]
        public static extern unsafe CustomReverbFormulas* Create();

        [DllImport(Constants.DLL_NAME, CallingConvention = CallingConvention.Cdecl, EntryPoint = "vaCustomReverbFormulasDestroy")]
        public static extern unsafe VAResult Destroy(CustomReverbFormulas* formulas);
    }
}
