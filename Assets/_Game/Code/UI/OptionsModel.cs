using System;
using Game.Core;

namespace Game.UI
{
    public enum OptionRow
    {
        Volume,
        Music,
        Effects,
        TextSpeed,
        AssistedMode,
        OpenAiKey,
        Back
    }

    public sealed class OptionsModel
    {
        public const int RowCount = 7;
        public const string TitleKey = "options.title";
        public const string OnKey = "options.on";
        public const string OffKey = "options.off";
        public const string PasteKeyKey = "options.open_ai_key.paste";
        public const string InvalidKeyKey = "options.open_ai_key.invalid";
        public const string KeyPromptKey = "options.open_ai_key.prompt";
        public const int PercentPerVolumeStep = 100 / GameSettings.VolumeSteps;

        private const string LabelPrefix = "options.";
        private const string TextSpeedPrefix = "options.text_speed.";

        public OptionsModel(GameSettings settings)
        {
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public event Action Changed;

        public GameSettings Settings { get; }

        public int Cursor { get; private set; }

        public OptionRow Selected => (OptionRow)Cursor;

        public bool LastPasteFailed { get; private set; }

        public static string LabelKey(OptionRow row) => LabelPrefix + UiTextKeys.SnakeCase(row.ToString());

        public static string TextSpeedKey(TextSpeed speed) => TextSpeedPrefix + UiTextKeys.SnakeCase(speed.ToString());

        public void Move(int delta)
        {
            LastPasteFailed = false;
            Cursor = ((Cursor + delta) % RowCount + RowCount) % RowCount;
        }

        public void Point(int row)
        {
            if (row >= 0 && row < RowCount)
            {
                LastPasteFailed &= row == Cursor;
                Cursor = row;
            }
        }

        public void Adjust(int delta)
        {
            switch (Selected)
            {
                case OptionRow.Volume:
                    Settings.AdjustVolume(delta);
                    break;
                case OptionRow.Music:
                    Settings.AdjustMusicVolume(delta);
                    break;
                case OptionRow.Effects:
                    Settings.AdjustEffectsVolume(delta);
                    break;
                case OptionRow.TextSpeed:
                    Settings.CycleTextSpeed(delta);
                    break;
                case OptionRow.AssistedMode:
                    Settings.AssistedMode = !Settings.AssistedMode;
                    break;
                case OptionRow.OpenAiKey when delta < 0 && (Settings.HasOpenAiKey || LastPasteFailed):
                    Settings.ClearOpenAiKey();
                    LastPasteFailed = false;
                    break;
                default:
                    return;
            }

            Changed?.Invoke();
        }

        public bool PasteOpenAiKey(string candidate)
        {
            if (candidate == null)
            {
                return false;
            }

            LastPasteFailed = !Settings.TrySetOpenAiKey(candidate);
            Changed?.Invoke();
            return !LastPasteFailed;
        }

        public bool Confirm()
        {
            if (Selected == OptionRow.Back)
            {
                return true;
            }

            if (Selected == OptionRow.OpenAiKey)
            {
                return false;
            }

            Adjust(1);
            return false;
        }

        public int VolumePercent => PercentOf(OptionRow.Volume);

        public static bool IsVolume(OptionRow row) =>
            row is OptionRow.Volume or OptionRow.Music or OptionRow.Effects;

        public int StepOf(OptionRow row) => row switch
        {
            OptionRow.Music => Settings.MusicVolumeStep,
            OptionRow.Effects => Settings.EffectsVolumeStep,
            _ => Settings.VolumeStep
        };

        public int PercentOf(OptionRow row) => StepOf(row) * PercentPerVolumeStep;

        public void SetStep(OptionRow row, int step)
        {
            if (!IsVolume(row))
            {
                return;
            }

            Cursor = (int)row;
            Adjust(Math.Clamp(step, 0, GameSettings.VolumeSteps) - StepOf(row));
        }
    }
}
