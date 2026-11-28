using UnityEngine;
using PrimeTween;
using PurrNet;

namespace Dialogue {

    public class NpcDialogue : NetworkBehaviour, IInteractable {
        [SerializeField] private NpcDialogueData data;
        [SerializeField] private Transform talkBobTarget;
        [SerializeField] private Vector3 talkBobStrength = new Vector3(0.03f, 0.07f, 0.03f);

        public NpcDialogueData Data => data;
        private int timesTalked;
        private int lastRandomIndex = -1;
        private Tween talkBob;
        public string Prompt => data != null ? $"Hold E to talk to {data.NpcName}" : string.Empty;

        public bool CanInteract(PlayerInteractor who) {
            if (data == null || who == null || data.Conversations.Count == 0) return false;

            var downed = who.GetComponent<Downed>();
            if (downed != null && downed.IsDowned) return false;

            if (who.isOwner && DialogueRunner.Local != null && DialogueRunner.Local.IsTalking) return false;

            return true;
        }

        public void ServerInteract(PlayerInteractor who) {
            if (who.owner.HasValue)
                OpenDialogue(who.owner.Value);
        }

        [TargetRpc]
        private void OpenDialogue(PlayerID target) {
            if (DialogueRunner.Local == null) {
                return;
            }

            DialogueRunner.Local.StartConversation(this);
        }

        public DialogueConversation NextConversation() {
            var conversations = data.Conversations;
            int count = conversations.Count;
            if (count == 0) return null;

            int index;
            switch (data.Order) {
                case ConversationOrder.Loop:
                    index = timesTalked % count;
                    break;

                case ConversationOrder.Random:
                    index = Random.Range(0, count);
                    if (count > 1 && index == lastRandomIndex) index = (index + 1) % count;
                    lastRandomIndex = index;
                    break;

                default:
                    index = Mathf.Min(timesTalked, count - 1);
                    break;
            }

            timesTalked++;
            return conversations[index];
        }

        public void OnVoiceBlip() {
            if (talkBobTarget == null || talkBob.isAlive) return;
            talkBob = Tween.PunchScale(talkBobTarget, talkBobStrength, 0.14f, frequency: 4);
        }
    }
}
