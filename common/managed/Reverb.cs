// Human-created

using System;

namespace vaudionativewrapper.managed
{
    /// <summary>Contains EAX, FMOD and other reverb properties</summary>
    public unsafe class Reverb
    {
        public vaudionativewrapper.Reverb* native;

        public Reverb(vaudionativewrapper.Reverb* native)
        {
            this.native = native;
        }

        /// <summary>Linear gain applied per meter of distance for high-frequency air absorption (0.892–1)</summary>
        public float AirAbsorptionGainHF => native->airAbsorptionGainHF;
        /// <summary>Ratio of high-frequency decay time to mid-frequency decay time (0.1–2)</summary>
        public float DecayHFRatio => native->decayHFRatio;
        /// <summary>Ratio of low-frequency decay time to mid-frequency decay time (0.1–2)</summary>
        public float DecayLFRatio => native->decayLFRatio;
        /// <summary>Reverberation decay time at mid frequencies, in seconds (0.1–20)</summary>
        public float DecayTime => native->decayTime;
        /// <summary>Modal density of the late reverberation (0–1)</summary>
        public float Density => native->density;
        /// <summary>Echo diffusion of the late reverberation (0–1)</summary>
        public float Diffusion => native->diffusion;
        /// <summary>Amplitude of the echo effect (0–1)</summary>
        public float EchoDepth => native->echoDepth;
        /// <summary>Cycling time of the echo effect, in seconds (0.075–0.25)</summary>
        public float EchoTime => native->echoTime;
        /// <summary>Overall linear gain of the reverb (0–1)</summary>
        public float Gain => native->gain;
        /// <summary>High-frequency gain of the reverb (0–1)</summary>
        public float GainHF => native->gainHF;
        /// <summary>Low-frequency gain of the reverb (0–1)</summary>
        public float GainLF => native->gainLF;
        /// <summary>Reference frequency for high-frequency decay ratio, in Hz (1000–20000)</summary>
        public float HFReference => native->hfReference;
        /// <summary>Delay of late reverberation relative to early reflections, in seconds (0–0.1)</summary>
        public float LateReverbDelay => native->lateReverbDelay;
        /// <summary>Linear gain of late reverberation (0–10)</summary>
        public float LateReverbGain => native->lateReverbGain;
        /// <summary>Reference frequency for low-frequency decay ratio, in Hz (20–1000)</summary>
        public float LFReference => native->lfReference;
        /// <summary>Amplitude of the modulation effect (0–1)</summary>
        public float ModulationDepth => native->modulationDepth;
        /// <summary>Cycling time of the modulation effect, in seconds (0.04–4)</summary>
        public float ModulationTime => native->modulationTime;
        /// <summary>Delay before early reflections are heard, in seconds (0–0.3)</summary>
        public float ReflectionsDelay => native->reflectionsDelay;
        /// <summary>Linear gain of early reflections (0–3.16)</summary>
        public float ReflectionsGain => native->reflectionsGain;
        /// <summary>Rolloff factor for reflected sound sources (0–10)</summary>
        public float RoomRolloffFactor => native->roomRolloffFactor;
        /// <summary>Whether to limit high-frequency decay time to the air absorption limit (0 or 1)</summary>
        public int DecayHFLimit => native->decayHFLimit;

        /// <summary>Cutoff frequency of a low-pass filter on the reverb, in Hz (20–20000). Matches FMOD's DSP_SFXREVERB.HIGHCUT</summary>
        public float HighCut => native->highCut;
        /// <summary>Gain of a low-shelf filter on the reverb at <see cref="LFReference"/>, in decibels (-36–12). Matches FMOD's DSP_SFXREVERB.LOWSHELFGAIN</summary>
        public float LowShelfGain => native->lowShelfGain;
        /// <summary>Level of the reverb signal, in decibels (-80–20). <see cref="HighCut"/> and <see cref="LowShelfGain"/> only cut from it. Matches FMOD's DSP_SFXREVERB.WETLEVEL</summary>
        public float WetLevel => native->wetLevel;
        /// <summary>Blend of late reverb to early reflections, in percent (0–100). 0 is only early reflections, 100 is only late reverb. Matches FMOD's DSP_SFXREVERB.EARLYLATEMIX</summary>
        public float EarlyLateMix => native->earlyLateMix;

        /// <summary>The percentage of energy that returned back to the emitter.</summary>
        public float ReturnedPercent => native->returnedPercent;
        /// <summary>The percentage of ambient occlusion energy that reached the edge of the world.</summary>
        public float OutsidePercent => native->outsidePercent;
        /// <summary>
        /// The low-frequency reverberation decay time measured from the echogram.<br/>
        /// Calculated using RT20, RT30, or RT60 method depending on echogram length and room size.<br/>
        /// Used to calculate DecayTime and DecayLFRatio.
        /// </summary>
        public float DecayTimeLF => native->decayTimeLF;
        /// <summary>
        /// The high-frequency reverberation decay time measured from the echogram.<br/>
        /// Calculated using RT20, RT30, or RT60 method depending on echogram length and room size.<br/>
        /// Used to calculate DecayTime and DecayHFRatio.
        /// </summary>
        public float DecayTimeHF => native->decayTimeHF;
        /// <summary>The average roughness/scattering of all surfaces that all rays hit.</summary>
        public float MaterialRoughness => native->materialRoughness;
        /// <summary>The average low-frequency absorption of all surfaces that all rays hit.</summary>
        public float MaterialAbsorptionLF => native->materialAbsorptionLF;
        /// <summary>The average high-frequency absorption of all surfaces that all rays hit.</summary>
        public float MaterialAbsorptionHF => native->materialAbsorptionHF;
        /// <summary>The average absorption of all surfaces that all rays hit.</summary>
        public float MaterialAbsorption => native->materialAbsorption;

        /// <summary>
        /// The direction that reverb should be heard from for the provided emitter, which must have HasRelativeReverb set to true. Returns null if no entry exists for this emitter.<br/>
        /// This is a world-space direction (in the world's CoordinateSystem), not listener space, as emitters have no orientation. Use World.ConvertWorldToListenerDirection with the listener's rotation to get a listener-space direction for EFX reflections/late reverb pan.
        /// </summary>
        public Vector? GetRelativeDirection(Emitter emitter)
        {
            var ptr = ReverbResultsBindings.GetRelativeDirection((IntPtr)native, emitter.native);

            if (ptr != null)
                return *ptr;

            return null;
        }

        public bool GetRelativeGains(Emitter emitter, out float gainLF, out float gainHF)
        {
            if (ReverbResultsBindings.GetRelativeGains((IntPtr)native, emitter.native, out gainLF, out gainHF))
                return true;

            return false;
        }

        /// <summary>
        /// Computes a similarity score between this reverb preset and another, in the range [0, 1] where 1 means identical.
        /// </summary>
        public float GetSimilarity(Reverb other) => ReverbUtilsBindings.GetSimilarity(native, other.native);

        /// <summary>
        /// Gets the number of seconds this reverb's tail remains audible after the emitter stops emitting, used to delay removal from the world.
        /// maxVolume is the loudest linear volume (0-1) the emitter's dry source is ever played at (see Emitter.GetMaxVolume).
        /// </summary>
        public float GetEffectiveTailSeconds(float maxVolume) => ReverbUtilsBindings.GetEffectiveTailSeconds(native, maxVolume);

        /// <summary>
        /// Finds the candidate most similar to target.
        /// Returns the best match, or null if target or candidates is null/empty.
        /// </summary>
        public static Reverb FindBestMatch(Reverb target, Reverb[] candidates)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (candidates == null)
                throw new ArgumentNullException(nameof(candidates));

            if (candidates.Length == 0)
                throw new ArgumentException("candidates cannot be empty", nameof(candidates));

            var nativeCandidates = stackalloc vaudionativewrapper.Reverb*[candidates.Length];

            for (int i = 0; i < candidates.Length; i++)
                nativeCandidates[i] = candidates[i].native;

            vaudionativewrapper.Reverb* outBest;
            int index = ReverbUtilsBindings.FindBestMatch(target.native, nativeCandidates, candidates.Length, &outBest);

            if (index < 0 || outBest == null)
                return null;

            return candidates[index];
        }
    }
}