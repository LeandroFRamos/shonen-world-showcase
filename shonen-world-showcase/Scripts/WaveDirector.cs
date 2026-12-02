using UnityEngine;

namespace ShonenWorld
{
    /// <summary>
    /// 7 ondas + mini-boss (GDD §6). Cada onda muda ritmo, teto, velocidade e vida do enxame.
    /// A vitória vem ao derrotar o mini-boss. minutesScale encurta a run para testes (?fast na URL).
    /// </summary>
    public class WaveDirector : MonoBehaviour
    {
        [System.Serializable]
        public struct Wave
        {
            public float startMinute;
            public float interval;
            public int maxAlive;
            public float speed;
            public int health;
        }

        [SerializeField] EnemySpawner spawner;
        [SerializeField] Enemy bossPrefab;
        [SerializeField] float bossMinute = 15f;
        [SerializeField] float minutesScale = 1f;
        [SerializeField] Wave[] waves =
        {
            new Wave { startMinute = 0f,   interval = 1.30f, maxAlive = 20, speed = 1.00f, health = 2 },
            new Wave { startMinute = 1.5f, interval = 0.95f, maxAlive = 30, speed = 1.05f, health = 2 },
            new Wave { startMinute = 3f,   interval = 0.70f, maxAlive = 40, speed = 1.10f, health = 3 },
            new Wave { startMinute = 5f,   interval = 0.50f, maxAlive = 50, speed = 1.15f, health = 4 },
            new Wave { startMinute = 7f,   interval = 0.38f, maxAlive = 60, speed = 1.20f, health = 5 },
            new Wave { startMinute = 9.5f, interval = 0.28f, maxAlive = 70, speed = 1.25f, health = 6 },
            new Wave { startMinute = 12f,  interval = 0.18f, maxAlive = 80, speed = 1.30f, health = 7 },
        };

        public int CurrentWave => current + 1;
        public int WaveCount => waves.Length;

        int current = -1;
        bool bossSpawned;

        [Header("Início: o herói sai do País do Fogo e entra na ponte")]
        [SerializeField] float maxWaitSeconds = 25f; // se ele ficar parado em terra, as ondas começam assim mesmo
        bool started;
        float startedAt;

        void Start()
        {
            spawner.Active = false;
            Hud.Instance?.ShowBanner(Loc.T("LAND OF FIRE  →", "PAÍS DO FOGO  →"), 3f);
            if (GameManager.FastMode) { minutesScale = 0.1f; maxWaitSeconds = 6f; }
            if (GameManager.StressMode)
            {
                spawner.Interval = 0.03f;
                spawner.MaxAlive = 80;
                spawner.Health = 9999;
                spawner.Active = true;
                enabled = false;
            }
        }

        public void SetMinutesScale(float s) => minutesScale = s;

        void Update()
        {
            var gm = GameManager.Instance;
            if (!gm || gm.IsOver || !spawner) return;

            if (!started)
            {
                var player = PlayerController.Instance;
                bool onBridge = !Arena.BridgeMap || (player && player.transform.position.x > Arena.LandEastX - 2f);
                if (!onBridge && gm.Elapsed < maxWaitSeconds) return;
                started = true;
                startedAt = gm.Elapsed;
                spawner.Active = true;
            }
            float minute = (gm.Elapsed - startedAt) / 60f / Mathf.Max(0.01f, minutesScale);

            int idx = 0;
            for (int i = 0; i < waves.Length; i++) if (minute >= waves[i].startMinute) idx = i;
            if (idx != current && !bossSpawned)
            {
                current = idx;
                var w = waves[idx];
                spawner.Interval = w.interval;
                spawner.MaxAlive = w.maxAlive;
                spawner.SpeedMultiplier = w.speed;
                spawner.Health = w.health;
                Hud.Instance?.ShowBanner(Loc.T("WAVE ", "ONDA ") + (idx + 1), 2f);
                if (idx > 0) Sfx.Play(Sfx.Kind.Wave);
            }

            if (!bossSpawned && minute >= bossMinute && bossPrefab && !(Arena.BridgeMap && EnemySpawner.PlayerZone() == Arena.Zone.Land))
            {
                bossSpawned = true;
                // Enquanto o chefe vive, o enxame continua mais leve.
                spawner.Interval = 0.6f;
                spawner.MaxAlive = 40;
                var pos = spawner.RandomSpawnPosition();
                spawner.Spawn(bossPrefab, pos, 1f, 0);
                Hud.Instance?.ShowBanner("MINI-BOSS!", 3f);
                Sfx.Play(Sfx.Kind.Boss);
            }
        }
    }
}
