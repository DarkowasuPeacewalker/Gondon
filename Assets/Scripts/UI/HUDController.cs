using UnityEngine;
using PrimitiveKnight.Gameplay;

namespace PrimitiveKnight.UI
{
    public class HUDController : MonoBehaviour
    {
        private Health _playerHealth;
        private GUIStyle _style;

        private void Update()
        {
            if (_playerHealth == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    _playerHealth = player.GetComponent<Health>();
                }
            }
        }

        private void OnGUI()
        {
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 24,
                    normal = { textColor = Color.white }
                };
            }

            var hp = _playerHealth != null ? _playerHealth.CurrentHealth : 0;
            GUI.Label(new Rect(20, 20, 400, 40), $"HP: {hp}", _style);
            GUI.Label(new Rect(20, 50, 600, 40), "Move: A/D or Arrows, Jump: Space, Attack: J / LMB", _style);
        }
    }
}
