using System;
using Game.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Game.Net
{
    public static class SettingsJson
    {
        public const string VolumeField = "master_volume";
        public const string MusicVolumeField = "music_volume";
        public const string EffectsVolumeField = "effects_volume";
        public const string TextSpeedField = "text_speed";
        public const string AssistedModeField = "assisted_mode";
        public const string OpenAiKeyField = "openai_api_key";

        public static string Serialize(GameSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            var document = new JObject
            {
                [VolumeField] = Math.Round(settings.MasterVolume, 2),
                [MusicVolumeField] = Math.Round(settings.MusicVolume, 2),
                [EffectsVolumeField] = Math.Round(settings.EffectsVolume, 2),
                [TextSpeedField] = settings.TextSpeed.ToString().ToLowerInvariant(),
                [AssistedModeField] = settings.AssistedMode
            };

            if (settings.HasOpenAiKey)
            {
                document[OpenAiKeyField] = settings.OpenAiKey;
            }

            return document.ToString(Formatting.Indented);
        }

        public static GameSettings Deserialize(string json)
        {
            var settings = new GameSettings();
            if (!JsonFields.TryParseObject(json, out var document))
            {
                return settings;
            }

            if (document[VolumeField] is JValue { Type: JTokenType.Float or JTokenType.Integer } volume)
            {
                settings.MasterVolume = volume.Value<float>();
            }

            if (document[MusicVolumeField] is JValue { Type: JTokenType.Float or JTokenType.Integer } musicVolume)
            {
                settings.MusicVolume = musicVolume.Value<float>();
            }

            if (document[EffectsVolumeField] is JValue { Type: JTokenType.Float or JTokenType.Integer } effectsVolume)
            {
                settings.EffectsVolume = effectsVolume.Value<float>();
            }

            if (document[TextSpeedField] is JValue { Type: JTokenType.String } speedValue &&
                Enum.TryParse(speedValue.Value<string>(), true, out TextSpeed speed) &&
                Enum.IsDefined(typeof(TextSpeed), speed))
            {
                settings.TextSpeed = speed;
            }

            if (document[AssistedModeField] is JValue { Type: JTokenType.Boolean } assisted)
            {
                settings.AssistedMode = assisted.Value<bool>();
            }

            if (document[OpenAiKeyField] is JValue { Type: JTokenType.String } key)
            {
                settings.TrySetOpenAiKey(key.Value<string>());
            }

            return settings;
        }
    }
}
