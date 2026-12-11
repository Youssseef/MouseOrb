using System;
using System.IO;
using System.Runtime.InteropServices;

namespace MouseOrb.Services
{
    public static class AudioFeedbackService
    {
        [DllImport("winmm.dll", EntryPoint = "PlaySound", SetLastError = true)]
        private static extern bool PlaySound(byte[]? ptrToSound, IntPtr hmod, uint fdwSound);

        private const uint SND_ASYNC = 0x0001;
        private const uint SND_NODEFAULT = 0x0002;
        private const uint SND_MEMORY = 0x0004;
        private const uint SoundFlags = SND_ASYNC | SND_MEMORY | SND_NODEFAULT;

        private static readonly byte[] TickBytes = GenerateWav(1400, 45, 0.40, false);
        private static readonly byte[] MicroTickBytes = GenerateWav(2400, 12, 0.22, false);
        private static readonly byte[] ConfirmBytes = GenerateWav(1320, 110, 0.50, true);

        public static void Initialize() { }

        public static void PlayMicroTick()
        {
            if (!SettingsService.Current.SoundEffectsEnabled) return;
            try { PlaySound(MicroTickBytes, IntPtr.Zero, SoundFlags); }
            catch { }
        }

        public static void PlayTick()
        {
            if (!SettingsService.Current.SoundEffectsEnabled) return;
            try { PlaySound(TickBytes, IntPtr.Zero, SoundFlags); }
            catch { }
        }

        public static void PlayConfirm()
        {
            if (!SettingsService.Current.SoundEffectsEnabled) return;
            try { PlaySound(ConfirmBytes, IntPtr.Zero, SoundFlags); }
            catch { }
        }

        private static byte[] GenerateWav(double frequency, int durationMs, double maxVolume, bool isChord)
        {
            int sampleRate = 44100;
            short channels = 1;
            short bitsPerSample = 16;
            int totalSamples = (sampleRate * durationMs) / 1000;
            int dataSize = totalSamples * (bitsPerSample / 8);

            using var ms = new MemoryStream(44 + dataSize);
            using var writer = new BinaryWriter(ms);

            writer.Write("RIFF"u8);
            writer.Write(36 + dataSize);
            writer.Write("WAVEfmt "u8);
            writer.Write(16);
            writer.Write((short)1);
            writer.Write(channels);
            writer.Write(sampleRate);
            writer.Write(sampleRate * channels * (bitsPerSample / 8));
            writer.Write((short)(channels * (bitsPerSample / 8)));
            writer.Write(bitsPerSample);
            writer.Write("data"u8);
            writer.Write(dataSize);

            for (int i = 0; i < totalSamples; i++)
            {
                double t = (double)i / sampleRate;
                double decay = Math.Exp((isChord ? -3.5 : -5.0) * ((double)i / totalSamples));
                double wave = isChord
                    ? (0.70 * Math.Sin(2.0 * Math.PI * frequency * t) + 0.30 * Math.Sin(2.0 * Math.PI * (frequency * 1.333) * t))
                    : Math.Sin(2.0 * Math.PI * frequency * t);
                double sample = wave * maxVolume * decay;
                writer.Write((short)(sample * short.MaxValue));
            }

            return ms.ToArray();
        }
    }
}
