using System.Collections.Generic;
using UnityEngine;

namespace ShonenWorld
{
    /// <summary>
    /// Orbe de XP: fica no chão flutuando; dentro do raio de coleta, voa até o jogador.
    /// Pool estático para não alocar no navegador.
    /// </summary>
    public class XpOrb : MonoBehaviour
    {
        static readonly Stack<XpOrb> pool = new Stack<XpOrb>();
        static XpOrb prefab;
        static Transform container;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { pool.Clear(); prefab = null; container = null; }

        public static void Register(XpOrb orbPrefab, Transform parent)
        {
            prefab = orbPrefab;
            container = parent;
            pool.Clear();
        }

        public static void Spawn(Vector3 position, int value)
        {
            if (!prefab) return;
            XpOrb o = pool.Count > 0 ? pool.Pop() : Instantiate(prefab, container);
            o.groundY = Arena.GroundHeight(position.x, position.z);
            position.y = o.groundY + 0.4f;
            o.transform.position = position;
            o.value = value;
            o.flying = false;
            o.speed = 0f;
            o.phase = Random.value * 6.28f;
            o.gameObject.SetActive(true);
        }

        int value = 1;
        float groundY;
        bool flying;
        float speed;
        float phase;

        void Update()
        {
            var player = PlayerController.Instance;
            if (!player) return;
            Vector3 target = player.transform.position + Vector3.up * 1f;
            Vector3 to = target - transform.position;
            float dist = to.magnitude;

            var stats = player.GetComponent<PlayerStats>();
            float radius = stats ? stats.pickupRadius : 2.5f;
            if (!flying && dist < radius) flying = true;

            if (flying)
            {
                speed = Mathf.Min(speed + 40f * Time.deltaTime, 25f);
                transform.position += to.normalized * Mathf.Min(speed * Time.deltaTime, dist);
                if (dist < 0.6f) Collect();
            }
            else
            {
                Vector3 p = transform.position;
                p.y = groundY + 0.4f + Mathf.Sin(Time.time * 4f + phase) * 0.12f;
                transform.position = p;
            }
        }

        void Collect()
        {
            PlayerLevel.Instance?.AddXp(value);
            Sfx.Play(Sfx.Kind.Pickup);
            gameObject.SetActive(false);
            pool.Push(this);
        }
    }
}
