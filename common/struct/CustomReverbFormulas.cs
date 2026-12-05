// Human-created

using System;
using System.Runtime.InteropServices;

namespace vaudionativewrapper
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void CustomReverbFormulas_InitialiseDelegate(CustomReverbFormulas* formulas, Reverb* reverb, float totalReturningEnergyLF, float totalReturningEnergyHF, float echogramGranularity, float* echogramLF, float* echogramHF, float* echogramAverage, int echogramLength);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateDiffusionDelegate(CustomReverbFormulas* formulas);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateDensityDelegate(CustomReverbFormulas* formulas);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateReflectionsDelayDelegate(CustomReverbFormulas* formulas, float energyThreshold);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateLateReverbDelayDelegate(CustomReverbFormulas* formulas);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void CustomReverbFormulas_CalculateFrequencyGainsDelegate(CustomReverbFormulas* formulas, float referenceEnergy, float* outLFGain, float* outHFGain);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void CustomReverbFormulas_CalculateReflectionsAndLateReverbGainDelegate(CustomReverbFormulas* formulas, float earlyLateTransitionMs, float referenceEnergy, float* outReflectionsGain, float* outLateReverbGain);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateRT60Delegate(CustomReverbFormulas* formulas, float* echogram, int echogramLength);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_TryCalculateDecayTimeDelegate(CustomReverbFormulas* formulas, float* echogramDb, int echogramDbLength, int peakIndex, float peakDb, float binDurationMs, float targetDecayDb, float scaleFactor);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateHighCutDelegate(CustomReverbFormulas* formulas, float hfReference);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateLowShelfGainDelegate(CustomReverbFormulas* formulas);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateWetLevelDelegate(CustomReverbFormulas* formulas, float earlyLateTransitionMs, float referenceEnergy, float gain);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate float CustomReverbFormulas_CalculateEarlyLateMixDelegate(CustomReverbFormulas* formulas, float earlyLateTransitionMs);

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct CustomReverbFormulas
    {
        public IntPtr initialise;
        public IntPtr calculateDiffusion;
        public IntPtr calculateDensity;
        public IntPtr calculateReflectionsDelay;
        public IntPtr calculateLateReverbDelay;
        public IntPtr calculateFrequencyGains;
        public IntPtr calculateReflectionsAndLateReverbGain;
        public IntPtr calculateRT60;
        public IntPtr tryCalculateDecayTime;
        public IntPtr calculateHighCut;
        public IntPtr calculateLowShelfGain;
        public IntPtr calculateWetLevel;
        public IntPtr calculateEarlyLateMix;

        public float* tempDiffusionCumulative;
        public int tempDiffusionCumulativeLength;

        public float* echogramDB;
        public int echogramDBLength;

        public float binDurationMs;

        public Reverb* reverb;
        public float totalReturnedEnergyLF;
        public float totalReturnedEnergyHF;
        public float totalReturnedEnergyAverage;
        public float totalReturnedEnergy;
        public float* echogramLF;
        public float* echogramHF;
        public float* echogramAverage;
        public int echogramLength;

        public float maxEnergy;

        public IntPtr world;
    }
}
