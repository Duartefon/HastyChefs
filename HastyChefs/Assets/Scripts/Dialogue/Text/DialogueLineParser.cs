using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Dialogue {

    public enum TextEffect {
        None = 0,
        Wave = 1,
        Shake = 2,
        Glitch = 4
    }

    public class ParsedLine {
        public string Text;
        public TextEffect[] Effects;
        public Dictionary<int, float> Pauses;
        public float PauseAfter(int revealedCount) =>
            Pauses.TryGetValue(revealedCount, out float seconds) ? seconds : 0f;
    }

    public static class DialogueLineParser {
        private const string PauseTag = "pause=";

        public static ParsedLine Parse(string raw) {
            var result = new ParsedLine { 
                Pauses = new Dictionary<int, float>() 
            };

            if (string.IsNullOrEmpty(raw)) {
                result.Text = string.Empty;
                result.Effects = Array.Empty<TextEffect>();
                return result;
            }

            var builder = new StringBuilder(raw.Length);
            var perCharacter = new List<TextEffect>(raw.Length);
            TextEffect active = TextEffect.None;

            for (int i = 0; i < raw.Length; i++) {
                char c = raw[i];
                int close = c == '<' ? raw.IndexOf('>', i + 1) : -1;

                if (close == -1) {
                    builder.Append(c);
                    perCharacter.Add(active);
                    continue;
                }

                string tag = raw.Substring(i + 1, close - i - 1).Trim().ToLowerInvariant();
                bool closing = tag.StartsWith("/");
                TextEffect effect = ToEffect(closing ? tag.Substring(1) : tag);

                if (effect != TextEffect.None) {
                    active = closing ? active & ~effect : active | effect;
                } else if (tag.StartsWith(PauseTag)) {
                    AddPause(result.Pauses, perCharacter.Count, tag.Substring(PauseTag.Length));
                } else {
                    builder.Append(raw, i, close - i + 1);
                }

                i = close;
            }

            result.Text = builder.ToString();
            result.Effects = perCharacter.ToArray();
            return result;
        }

        private static TextEffect ToEffect(string name) {

            switch (name) {
                case "wave": return TextEffect.Wave;
                case "shake": return TextEffect.Shake;
                case "glitch": return TextEffect.Glitch;
                default: return TextEffect.None;
            }
        }

        private static void AddPause(Dictionary<int, float> pauses, int afterCharacters, string value) {

            if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float seconds)) return;

            pauses.TryGetValue(afterCharacters, out float existing);
            pauses[afterCharacters] = existing + Math.Max(0f, seconds);
        }
    }
}