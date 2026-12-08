// Human-created

using System;
using System.Runtime.InteropServices;

namespace vaudionativewrapper.managed
{
    public class CustomReverbFormulaCallbacks
    {
        public CustomReverbFormulas_InitialiseDelegate Initialise;
        public CustomReverbFormulas_CalculateDiffusionDelegate CalculateDiffusion;
        public CustomReverbFormulas_CalculateDensityDelegate CalculateDensity;
        public CustomReverbFormulas_CalculateReflectionsDelayDelegate CalculateReflectionsDelay;
        public CustomReverbFormulas_CalculateLateReverbDelayDelegate CalculateLateReverbDelay;
        public CustomReverbFormulas_CalculateFrequencyGainsDelegate CalculateFrequencyGains;
        public CustomReverbFormulas_CalculateReflectionsAndLateReverbGainDelegate CalculateReflectionsAndLateReverbGain;
        public CustomReverbFormulas_CalculateRT60Delegate CalculateRT60;
        public CustomReverbFormulas_CalculateHighCutDelegate CalculateHighCut;
        public CustomReverbFormulas_CalculateLowShelfGainDelegate CalculateLowShelfGain;
        public CustomReverbFormulas_CalculateWetLevelDelegate CalculateWetLevel;
        public CustomReverbFormulas_CalculateEarlyLateMixDelegate CalculateEarlyLateMix;
    }

    public unsafe class CustomReverbFormulaHelper
    {
        // Keyed by the native VACustomReverbFormulas* that native passes to every formula
        static readonly CallbackTable<CustomReverbFormulas> formulasTable = new CallbackTable<CustomReverbFormulas>();

        // The same static delegates are shared by every world, and live forever so native can always call them
        static readonly CustomReverbFormulaCallbacks callbacks = new CustomReverbFormulaCallbacks
        {
            Initialise = InitialiseNative,
            CalculateDiffusion = CalculateDiffusionNative,
            CalculateDensity = CalculateDensityNative,
            CalculateReflectionsDelay = CalculateReflectionsDelayNative,
            CalculateLateReverbDelay = CalculateLateReverbDelayNative,
            CalculateFrequencyGains = CalculateFrequencyGainsNative,
            CalculateReflectionsAndLateReverbGain = CalculateReflectionsAndLateReverbGainNative,
            CalculateRT60 = CalculateRT60Native,
            CalculateHighCut = CalculateHighCutNative,
            CalculateLowShelfGain = CalculateLowShelfGainNative,
            CalculateWetLevel = CalculateWetLevelNative,
            CalculateEarlyLateMix = CalculateEarlyLateMixNative,
        };

        static float[] ToManaged(float* data, int length)
        {
            float[] result = new float[length];
            Marshal.Copy((IntPtr)data, result, 0, length);

            return result;
        }

        static CustomReverbFormulas Get(vaudionativewrapper.CustomReverbFormulas* formulas) => formulasTable.Get((IntPtr)formulas);

        // Points the native formulas at the static trampolines, which invoke value
        internal static CustomReverbFormulaCallbacks Register(vaudionativewrapper.CustomReverbFormulas* nativeFormulas, CustomReverbFormulas value)
        {
            formulasTable.Set((IntPtr)nativeFormulas, value);

            nativeFormulas->initialise = Marshal.GetFunctionPointerForDelegate(callbacks.Initialise);
            nativeFormulas->calculateDiffusion = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateDiffusion);
            nativeFormulas->calculateDensity = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateDensity);
            nativeFormulas->calculateReflectionsDelay = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateReflectionsDelay);
            nativeFormulas->calculateLateReverbDelay = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateLateReverbDelay);
            nativeFormulas->calculateFrequencyGains = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateFrequencyGains);
            nativeFormulas->calculateReflectionsAndLateReverbGain = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateReflectionsAndLateReverbGain);
            nativeFormulas->calculateRT60 = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateRT60);
            nativeFormulas->calculateHighCut = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateHighCut);
            nativeFormulas->calculateLowShelfGain = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateLowShelfGain);
            nativeFormulas->calculateWetLevel = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateWetLevel);
            nativeFormulas->calculateEarlyLateMix = Marshal.GetFunctionPointerForDelegate(callbacks.CalculateEarlyLateMix);

            return callbacks;
        }

        // Call once native has destroyed the formulas
        internal static void Unregister(IntPtr nativeFormulas) => formulasTable.Remove(nativeFormulas);

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_InitialiseDelegate))]
        static void InitialiseNative(vaudionativewrapper.CustomReverbFormulas* formulas, vaudionativewrapper.Reverb* reverb, float totalReturnedEnergyLF, float totalReturnedEnergyHF, float echogramGranularity, float* echogramLF, float* echogramHF, float* echogramAverage, int echogramLength)
        {
            float[] lfArray = ToManaged(echogramLF, echogramLength);
            float[] hfArray = ToManaged(echogramHF, echogramLength);
            float[] avgArray = ToManaged(echogramAverage, echogramLength);

            float totalLF = 0f, totalHF = 0f;
            for (int i = 0; i < echogramLength; i++)
            {
                totalLF += lfArray[i];
                totalHF += hfArray[i];
            }

            Get(formulas).Initialise(reverb, totalLF, totalHF, echogramGranularity, lfArray, hfArray, avgArray);
        }

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateDiffusionDelegate))]
        static float CalculateDiffusionNative(vaudionativewrapper.CustomReverbFormulas* formulas) => Get(formulas).CalculateDiffusion();

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateDensityDelegate))]
        static float CalculateDensityNative(vaudionativewrapper.CustomReverbFormulas* formulas) => Get(formulas).CalculateDensity();

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateReflectionsDelayDelegate))]
        static float CalculateReflectionsDelayNative(vaudionativewrapper.CustomReverbFormulas* formulas, float energyThreshold) => Get(formulas).CalculateReflectionsDelay(energyThreshold);

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateLateReverbDelayDelegate))]
        static float CalculateLateReverbDelayNative(vaudionativewrapper.CustomReverbFormulas* formulas) => Get(formulas).CalculateLateReverbDelay();

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateFrequencyGainsDelegate))]
        static void CalculateFrequencyGainsNative(vaudionativewrapper.CustomReverbFormulas* formulas, float referenceEnergy, float* outLFGain, float* outHFGain)
        {
            Get(formulas).CalculateFrequencyGains(referenceEnergy, out float lfGain, out float hfGain);

            *outLFGain = lfGain;
            *outHFGain = hfGain;
        }

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateReflectionsAndLateReverbGainDelegate))]
        static void CalculateReflectionsAndLateReverbGainNative(vaudionativewrapper.CustomReverbFormulas* formulas, float earlyLateTransitionMs, float referenceEnergy, float* outReflectionsGain, float* outLateReverbGain)
        {
            Get(formulas).CalculateReflectionsAndLateReverbGain(earlyLateTransitionMs, referenceEnergy, out float reflectionsGain, out float lateReverbGain);

            *outReflectionsGain = reflectionsGain;
            *outLateReverbGain = lateReverbGain;
        }

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateRT60Delegate))]
        static float CalculateRT60Native(vaudionativewrapper.CustomReverbFormulas* formulas, float* echogram, int echogramLength) => Get(formulas).CalculateRT60(ToManaged(echogram, echogramLength));

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateHighCutDelegate))]
        static float CalculateHighCutNative(vaudionativewrapper.CustomReverbFormulas* formulas, float hfReference) => Get(formulas).CalculateHighCut(hfReference);

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateLowShelfGainDelegate))]
        static float CalculateLowShelfGainNative(vaudionativewrapper.CustomReverbFormulas* formulas) => Get(formulas).CalculateLowShelfGain();

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateWetLevelDelegate))]
        static float CalculateWetLevelNative(vaudionativewrapper.CustomReverbFormulas* formulas, float earlyLateTransitionMs, float referenceEnergy, float gain) => Get(formulas).CalculateWetLevel(earlyLateTransitionMs, referenceEnergy, gain);

        [AOT.MonoPInvokeCallback(typeof(CustomReverbFormulas_CalculateEarlyLateMixDelegate))]
        static float CalculateEarlyLateMixNative(vaudionativewrapper.CustomReverbFormulas* formulas, float earlyLateTransitionMs) => Get(formulas).CalculateEarlyLateMix(earlyLateTransitionMs);
    }
}
