using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEngine;

namespace Game.EditorTools
{
    public static class BuildProfileTools
    {
        public const string ProfileFolder = "Assets/Settings/Build Profiles";
        public const string WindowsDevelopmentName = "Windows Development";
        public const string WindowsReleaseName = "Windows Release";
        public const string WebName = "Web";

        private const string WindowsPlatformDisplayName = "Windows";
        private const string WebPlatformDisplayName = "Web";
        private const string DevelopmentPropertyName = "m_Development";
        private const string PlayerSettingsLinesPath = "m_PlayerSettingsYaml.m_Settings";
        private const string PlayerSettingsLineName = "line";
        public const string WebTemplate = "PROJECT:GFT";
        public const int GzipCompression = 1;

        public static readonly IReadOnlyDictionary<string, string> WebPlayerSettings = new Dictionary<string, string>
        {
            ["webGLTemplate"] = WebTemplate,
            ["webGLCompressionFormat"] = GzipCompression.ToString(),
            ["webGLDecompressionFallback"] = "1"
        };

        private static readonly ProfileSpec[] Specs =
        {
            new(WindowsDevelopmentName, WindowsPlatformDisplayName, true),
            new(WindowsReleaseName, WindowsPlatformDisplayName, false),
            new(WebName, WebPlatformDisplayName, false)
        };

        public static void CreateProfiles() => BatchRunner.Run(CreateMissingProfiles);

        public static void ConfigureProfiles() => BatchRunner.Run(ConfigureExistingProfiles);

        public static string PathFor(string profileName) => $"{ProfileFolder}/{profileName}.asset";

        public static bool TryReadDevelopmentFlag(BuildProfile profile, out bool development)
        {
            development = false;
            if (!TryFindDevelopmentProperty(new SerializedObject(profile), out var property))
            {
                return false;
            }

            development = property.boolValue;
            return true;
        }

        public static void CreateMissingProfiles()
        {
            foreach (var spec in Specs)
            {
                if (File.Exists(PathFor(spec.Name)))
                {
                    continue;
                }

                BuildProfile.CreateBuildProfile(FindPlatformGuid(spec.PlatformDisplayName), spec.Name, null);
                Debug.Log($"[BuildProfileTools] created {PathFor(spec.Name)}");
            }

            AssetDatabase.SaveAssets();
        }

        public static void ConfigureExistingProfiles()
        {
            foreach (var spec in Specs)
            {
                var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(PathFor(spec.Name));
                if (profile == null)
                {
                    throw new InvalidOperationException($"missing build profile {PathFor(spec.Name)}; run CreateProfiles first");
                }

                var serialized = new SerializedObject(profile);
                if (!TryFindDevelopmentProperty(serialized, out var property))
                {
                    throw new InvalidOperationException($"{PathFor(spec.Name)} has no {DevelopmentPropertyName} setting");
                }

                property.boolValue = spec.Development;
                if (spec.Name == WebName)
                {
                    OverridePlayerSettings(serialized, spec.Name, WebPlayerSettings);
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(profile);
                Debug.Log($"[BuildProfileTools] {spec.Name}: development = {spec.Development}");
            }

            AssetDatabase.SaveAssets();
        }

        public static bool TryReadPlayerSetting(BuildProfile profile, string key, out string value)
        {
            value = null;
            var lines = new SerializedObject(profile).FindProperty(PlayerSettingsLinesPath);
            if (lines == null)
            {
                return false;
            }

            for (var index = 0; index < lines.arraySize; index++)
            {
                var match = PlayerSettingLine(key).Match(lines.GetArrayElementAtIndex(index).FindPropertyRelative(PlayerSettingsLineName).stringValue);
                if (match.Success)
                {
                    value = match.Groups["value"].Value;
                    return true;
                }
            }

            return false;
        }

        private static void OverridePlayerSettings(SerializedObject serialized, string profileName, IReadOnlyDictionary<string, string> settings)
        {
            var lines = serialized.FindProperty(PlayerSettingsLinesPath) ?? throw new InvalidOperationException($"{PathFor(profileName)} has no player settings override");
            foreach (var setting in settings)
            {
                var found = false;
                for (var index = 0; index < lines.arraySize && !found; index++)
                {
                    var line = lines.GetArrayElementAtIndex(index).FindPropertyRelative(PlayerSettingsLineName);
                    var match = PlayerSettingLine(setting.Key).Match(line.stringValue);
                    if (!match.Success)
                    {
                        continue;
                    }

                    line.stringValue = $"{match.Groups["prefix"].Value}{setting.Value}";
                    found = true;
                }

                if (!found)
                {
                    throw new InvalidOperationException($"{PathFor(profileName)} has no {setting.Key} player setting");
                }

                Debug.Log($"[BuildProfileTools] {profileName}: {setting.Key} = {setting.Value}");
            }
        }

        private static Regex PlayerSettingLine(string key) => new($@"^(?<prefix>\|\s+{Regex.Escape(key)}: )(?<value>.*)$");

        private static GUID FindPlatformGuid(string displayName)
        {
            foreach (var platform in BuildProfile.GetInstalledPlatformModules())
            {
                if (platform.displayName == displayName)
                {
                    return platform.platformGuid;
                }
            }

            throw new InvalidOperationException($"platform module '{displayName}' is not installed");
        }

        private static bool TryFindDevelopmentProperty(SerializedObject serialized, out SerializedProperty property)
        {
            var iterator = serialized.GetIterator();
            while (iterator.Next(true))
            {
                if (iterator.name == DevelopmentPropertyName && iterator.propertyType == SerializedPropertyType.Boolean)
                {
                    property = iterator.Copy();
                    return true;
                }
            }

            property = null;
            return false;
        }

        private readonly struct ProfileSpec
        {
            public readonly string Name;
            public readonly string PlatformDisplayName;
            public readonly bool Development;

            public ProfileSpec(string name, string platformDisplayName, bool development)
            {
                Name = name;
                PlatformDisplayName = platformDisplayName;
                Development = development;
            }
        }
    }
}
