using System;
using UnityEngine;
using System.Collections.Generic;

namespace Dialogue {

    public enum ConversationOrder {
        InOrderThenRepeatLast,
        Loop,
        Random
    }

    [Serializable]
    public class DialogueConversation {
        public string label;
        [TextArea(2, 5)]
        public List<string> lines = new List<string>();
    }

    [CreateAssetMenu(fileName = "NewNpcDialogue", menuName = "Dialogue/NPC Dialogue")]

    public class NpcDialogueData : ScriptableObject {
        [SerializeField] private string npcName = "Stranger";
        [SerializeField] private Color inkColor = new Color(0.55f, 0.12f, 0.1f);
        [SerializeField] private ConversationOrder order = ConversationOrder.InOrderThenRepeatLast;
        [SerializeField] private List<DialogueConversation> conversations = new List<DialogueConversation>();
        [SerializeField] private AudioClip[] voiceBlips;
        [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);
        [Range(1, 6)][SerializeField] private int blipEveryLetters = 2;
        [Range(0f, 1f)][SerializeField] private float blipVolume = 0.6f;
        [Range(5f, 120f)][SerializeField] private float charactersPerSecond = 35f;

        public string NpcName => npcName;
        public Color InkColor => inkColor;
        public ConversationOrder Order => order;
        public IReadOnlyList<DialogueConversation> Conversations => conversations;
        public AudioClip[] VoiceBlips => voiceBlips;
        public Vector2 PitchRange => pitchRange;
        public int BlipEveryLetters => blipEveryLetters;
        public float BlipVolume => blipVolume;
        public float CharactersPerSecond => charactersPerSecond;
    }
}

