using UnityEngine;

namespace ShonenWorld
{
    /// <summary>Registra o prefab do orbe de XP na cena (os orbes ficam como filhos deste objeto).</summary>
    public class XpOrbPool : MonoBehaviour
    {
        [SerializeField] XpOrb prefab;

        void Awake() => XpOrb.Register(prefab, transform);
    }
}
