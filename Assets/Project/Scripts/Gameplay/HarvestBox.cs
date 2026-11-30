using UnityEngine;

namespace FoodHunt
{
    public sealed class HarvestBox : MonoBehaviour
    {
        internal int ColorId { get; private set; }
        internal Material BodyColor { get; private set; }
        internal int Remaining { get; private set; }
        internal int InFlight { get; set; }
        // A moving or newly activated box has not exhausted any version of the board yet.
        internal int BlockedAtRevision { get; set; } = -1;
        private TextMesh counter;
        private Transform lid;
        private static readonly Color32 ActiveCounterColor = new Color32(53, 28, 16, 255);
        private static readonly Color32 WaitingCounterColor = new Color32(84, 50, 32, 255);

        internal void Initialize(QueueBoxData data, Material material, TextMesh label, Transform hinge)
        {
            ColorId = data.color;
            BodyColor = material;
            Remaining = data.count;
            counter = label;
            lid = hinge;
        }

        internal void HighlightCounter(bool highlighted)
        {
            counter.color = highlighted ? ActiveCounterColor : WaitingCounterColor;
        }

        internal void Open()
        {
            counter.transform.SetParent(lid, true);
            lid.RotateAround(lid.position, transform.right, -78f);
        }

        internal void Deliver()
        {
            InFlight--;
            Remaining--;
            counter.text = Remaining.ToString();
            if (Remaining == 0) Destroy(gameObject);
        }
    }
}
