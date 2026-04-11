using UnityEngine;

namespace PrimitiveKnight.Core
{
    public static class PrimitiveSpriteFactory
    {
        private static Sprite _squareSprite;

        public static Sprite GetSquareSprite()
        {
            if (_squareSprite != null)
            {
                return _squareSprite;
            }

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            texture.SetPixel(0, 0, Color.white);
            texture.Apply();

            _squareSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            _squareSprite.name = "PrimitiveSquare";
            return _squareSprite;
        }
    }
}
