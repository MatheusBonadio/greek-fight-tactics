using System;

namespace Game.Core
{
    public sealed class GameSettings
    {
        public const int VolumeSteps = 10;
        public const int DefaultVolumeStep = 8;
        public const float DefaultVolume = DefaultVolumeStep / (float)VolumeSteps;
        public const float SlowCharactersPerSecond = 15f;
        public const float NormalCharactersPerSecond = 30f;
        public const float FastCharactersPerSecond = 60f;

        private const int TextSpeedCount = 3;

        private int volumeStep = DefaultVolumeStep;
        private int musicStep = DefaultVolumeStep;
        private int effectsStep = DefaultVolumeStep;

        public int VolumeStep => volumeStep;

        public float MasterVolume
        {
            get => volumeStep / (float)VolumeSteps;
            set => volumeStep = Math.Clamp((int)Math.Round(value * VolumeSteps), 0, VolumeSteps);
        }

        public int MusicVolumeStep => musicStep;

        public int EffectsVolumeStep => effectsStep;

        public float MusicVolume
        {
            get => musicStep / (float)VolumeSteps;
            set => musicStep = Math.Clamp((int)Math.Round(value * VolumeSteps), 0, VolumeSteps);
        }

        public float EffectsVolume
        {
            get => effectsStep / (float)VolumeSteps;
            set => effectsStep = Math.Clamp((int)Math.Round(value * VolumeSteps), 0, VolumeSteps);
        }

        public TextSpeed TextSpeed { get; set; } = TextSpeed.Normal;

        public bool AssistedMode { get; set; }

        public string OpenAiKey { get; private set; } = string.Empty;

        public bool HasOpenAiKey => OpenAiKeys.IsSet(OpenAiKey);

        public bool TrySetOpenAiKey(string candidate)
        {
            if (!OpenAiKeys.TryNormalize(candidate, out var key))
            {
                return false;
            }

            OpenAiKey = key;
            return true;
        }

        public void ClearOpenAiKey()
        {
            OpenAiKey = string.Empty;
        }

        public float CharactersPerSecond => TextSpeed switch
        {
            TextSpeed.Slow => SlowCharactersPerSecond,
            TextSpeed.Fast => FastCharactersPerSecond,
            _ => NormalCharactersPerSecond
        };

        public void AdjustVolume(int steps)
        {
            volumeStep = Math.Clamp(volumeStep + steps, 0, VolumeSteps);
        }

        public void AdjustMusicVolume(int steps)
        {
            musicStep = Math.Clamp(musicStep + steps, 0, VolumeSteps);
        }

        public void AdjustEffectsVolume(int steps)
        {
            effectsStep = Math.Clamp(effectsStep + steps, 0, VolumeSteps);
        }

        public void CycleTextSpeed(int delta)
        {
            TextSpeed = (TextSpeed)((((int)TextSpeed + delta) % TextSpeedCount + TextSpeedCount) % TextSpeedCount);
        }

        public GameSettings Clone() => new()
        {
            MasterVolume = MasterVolume,
            MusicVolume = MusicVolume,
            EffectsVolume = EffectsVolume,
            TextSpeed = TextSpeed,
            AssistedMode = AssistedMode,
            OpenAiKey = OpenAiKey
        };
    }
}
