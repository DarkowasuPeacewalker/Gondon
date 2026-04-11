using UnityEngine;

namespace PrimitiveKnight.Core
{
    /// <summary>
    /// Builds a tiny playable level at runtime using primitive SpriteRenderers.
    /// Add this component to an empty GameObject in an empty scene and press Play.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private Vector2 levelSize = new(30f, 10f);

        private void Awake()
        {
            Physics2D.gravity = new Vector2(0f, -32f);
            CreateCamera();
            CreateGround();
            CreatePlatforms();
            CreatePlayer();
            CreateEnemies();
            CreateHUD();
        }

        private static void CreateCamera()
        {
            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";

            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.5f;
            camera.backgroundColor = new Color(0.06f, 0.06f, 0.1f);

            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            cameraGo.AddComponent<PrimitiveKnight.Gameplay.SimpleCameraFollow>();
        }

        private void CreateGround()
        {
            var ground = CreateSolid("Ground", new Vector2(0f, -3.5f), new Vector2(levelSize.x, 1f), new Color(0.18f, 0.18f, 0.2f));
            ground.layer = LayerMask.NameToLayer("Default");
        }

        private void CreatePlatforms()
        {
            CreateSolid("Platform A", new Vector2(-5f, -1f), new Vector2(5f, 0.7f), new Color(0.22f, 0.22f, 0.25f));
            CreateSolid("Platform B", new Vector2(4f, 1f), new Vector2(4f, 0.7f), new Color(0.22f, 0.22f, 0.25f));
            CreateSolid("Platform C", new Vector2(11f, -0.2f), new Vector2(5f, 0.7f), new Color(0.22f, 0.22f, 0.25f));
        }

        private static GameObject CreateSolid(string name, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.position = position;

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = PrimitiveSpriteFactory.GetSquareSprite();
            renderer.color = color;

            go.transform.localScale = new Vector3(size.x, size.y, 1f);

            var collider = go.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            return go;
        }

        private static void CreatePlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector2(-10f, -2f);
            player.transform.localScale = new Vector3(0.8f, 1.2f, 1f);

            var renderer = player.AddComponent<SpriteRenderer>();
            renderer.sprite = PrimitiveSpriteFactory.GetSquareSprite();
            renderer.color = new Color(0.75f, 0.75f, 0.86f);

            var rb = player.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var collider = player.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;

            var health = player.AddComponent<PrimitiveKnight.Gameplay.Health>();
            health.SetMaxHealth(5);

            player.AddComponent<PrimitiveKnight.Gameplay.PlayerController>();
            player.AddComponent<PrimitiveKnight.Gameplay.PlayerCombat>();
        }

        private static void CreateEnemies()
        {
            SpawnEnemy(new Vector2(-1f, -2.5f), 4f);
            SpawnEnemy(new Vector2(8f, -1.4f), 3f);
            SpawnEnemy(new Vector2(13f, 0.5f), 4f);
        }

        private static void SpawnEnemy(Vector2 position, float patrolDistance)
        {
            var enemy = new GameObject("Crawler Enemy");
            enemy.transform.position = position;
            enemy.transform.localScale = new Vector3(0.9f, 0.8f, 1f);

            var renderer = enemy.AddComponent<SpriteRenderer>();
            renderer.sprite = PrimitiveSpriteFactory.GetSquareSprite();
            renderer.color = new Color(0.55f, 0.25f, 0.28f);

            var rb = enemy.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;

            var collider = enemy.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;

            var health = enemy.AddComponent<PrimitiveKnight.Gameplay.Health>();
            health.SetMaxHealth(2);

            var patrol = enemy.AddComponent<PrimitiveKnight.Gameplay.EnemyPatrol>();
            patrol.SetPatrol(patrolDistance, 1.8f);
        }

        private static void CreateHUD()
        {
            var hud = new GameObject("HUD");
            hud.AddComponent<PrimitiveKnight.UI.HUDController>();
        }
    }
}
