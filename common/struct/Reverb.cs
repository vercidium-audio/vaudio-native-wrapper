// Human-created

using System;
using System.Runtime.InteropServices;

namespace vaudionativewrapper
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Reverb
    {
        // Opaque list pointers - use ReverbResultsBindings.GetPan / GetEffectSlotGain to query per-emitter
        IntPtr relativeEmitters;     /* Emitter keys for relativeDirections/relativeGainsLF/relativeGainsHF */
        IntPtr relativeDirections;   /* Direction that reverb should be heard from, relative to each emitter with hasRelativeReverb=true. Access via vaReverbGetRelativeDirection */
        IntPtr relativeGainsLF;        /* Low-frequency gain for this reverb effect, relative to each emitter with hasRelativeReverb=true. Access via vaReverbGetRelativeGains */
        IntPtr relativeGainsHF;        /* High-frequency gain for this reverb effect, relative to each emitter with hasRelativeReverb=true. Access via vaReverbGetRelativeGains */
        int relativeCount;
        int relativeCapacity;

        public float reflectionsDelay;
        public float density;
        public float diffusion;
        public float gainLF;
        public float gainHF;
        public float gain;
        public float decayTime;
        public float decayLFRatio;
        public float decayHFRatio;
        public float reflectionsGain;
        public float lateReverbGain;
        public float lateReverbDelay;
        public float echoTime;
        public float echoDepth;
        public float modulationTime;
        public float modulationDepth;
        public float airAbsorptionGainHF;
        public float hfReference;
        public float lfReference;
        public float roomRolloffFactor;
        public int decayHFLimit;

        // FMOD
        public float highCut;
        public float lowShelfGain;
        public float wetLevel;
        public float earlyLateMix;

        // Processed
        public float returnedPercent;
        public float outsidePercent;
        public float decayTimeLF;
        public float decayTimeHF;
        public float materialRoughness;
        public float materialSmoothness;
        public float materialAbsorptionLF;
        public float materialAbsorptionHF;

        // Ignore this
        private int internalData;
    }
}