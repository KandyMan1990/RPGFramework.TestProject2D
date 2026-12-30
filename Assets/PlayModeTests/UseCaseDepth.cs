using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

namespace Test2D.PlayModeTests
{
    /// <summary>
    /// UseCaseDepth and UseCaseDepthTiles, seen as a player sees them: everybody is a block of one colour, a unit wide and one
    /// and a half high from the feet up, so what is drawn where two overlap says who is in front.
    /// </summary>
    internal sealed class UseCaseDepth
    {
        internal const string PLAYER = "Player0";
        internal const string FIRST  = "UseCaseFollower1";
        internal const string SECOND = "UseCaseFollower2";

        internal const float GROUND = 0f;
        internal const float BRIDGE = -1f;

        // How wide the layers' picture is, blue across its first half and yellow across the other, and how far its pivot is
        // from its left.
        internal const float STRIPES = 2f;

        private const float STRIPES_PIVOT = 0.5f;
        private const float NEAR          = 0.15f;

        private readonly UseCaseInput m_Input;
        private readonly UseCaseShape m_Shape;

        internal UseCaseDepth(int width, int height)
        {
            m_Input = new UseCaseInput();
            m_Shape = new UseCaseShape(width, height);
        }

        internal UseCaseDepth() : this(1920, 1080)
        {
        }

        internal static Color Player => Color.red;

        internal static Color Member => Color.magenta;

        internal static Color Somebody => Color.green;

        internal static Color Tree => Color.cyan;

        internal static Color Deck => new Color(0.5f, 0.3f, 0.1f);

        internal UseCaseInput Input => m_Input;

        internal UseCaseShape Shape => m_Shape;

        internal void TearDown()
        {
            m_Shape.Restore();
            m_Input.TearDown();
        }

        /// <summary>Holds a key until something has come of it, then lets the last step end.</summary>
        internal IEnumerator Walk(ButtonControl key, System.Func<bool> until, string what)
        {
            m_Input.Hold(key);

            yield return Wait.Until(until, 5f, what);

            m_Input.Release(key);

            yield return Wait.Seconds(0.5f);
        }

        internal void AssertDrawn(Color expected, Vector3 at, string what)
        {
            Color drawn = m_Shape.ColourAt(at);

            Assert.That(IsNear(drawn, expected), $"{what}: {drawn} drawn at {at}, not {expected}");
        }

        /// <summary>The middle of somebody's block, where only what is in front of them can be drawn over them.</summary>
        internal static Vector3 MiddleOf(Transform body)
        {
            return body.position + Vector3.up * 0.75f;
        }

        internal static void AssertDepth(Transform body, float expected, string what)
        {
            Assert.That(body.position.z, Is.EqualTo(expected).Within(0.01f), what);
        }

        internal static Transform Layer(string name)
        {
            return UseCaseField.Loaded().transform.Find(name);
        }

        /// <summary>
        /// Where one copy of a layer's picture is, the first of them from the field's middle to the right. Its object is as far
        /// from the picture's corner as its pivot is along them all, so it is moved by how many there are.
        /// </summary>
        internal static float PlaceOf(Transform layer)
        {
            float copies = layer.GetComponent<SpriteRenderer>().size.x / STRIPES;

            return Mathf.Repeat(layer.position.x - STRIPES_PIVOT * (copies - 1f), STRIPES);
        }

        /// <summary>How far one place is on from another, the shorter way round.</summary>
        internal static float Moved(float from, float to)
        {
            return Mathf.Repeat(to - from + STRIPES / 2f, STRIPES) - STRIPES / 2f;
        }

        /// <summary>The stripes from one side of the screen to the other, a copy of them wherever <paramref name="place" /> says.</summary>
        internal void AssertStripes(float place, float height, float margin)
        {
            Camera view   = UseCaseScreen.View();
            float  half   = view.orthographicSize * view.aspect;
            int    places = 0;

            for (float x = view.transform.position.x - half + 0.05f; x < view.transform.position.x + half; x += 0.37f)
            {
                float across = Mathf.Repeat(x - place + STRIPES_PIVOT, STRIPES);
                float edge   = Mathf.Min(across % (STRIPES / 2f), STRIPES / 2f - across % (STRIPES / 2f));

                if (edge < margin)
                {
                    continue;
                }

                AssertDrawn(across < STRIPES / 2f ? Color.blue : new Color(1f, 1f, 0f), new Vector3(x, height, 0f), "the layer's stripes");
                places++;
            }

            Assert.That(places, Is.GreaterThan(5), "places looked at across the screen");
        }

        private static bool IsNear(Color a, Color b)
        {
            return Mathf.Abs(a.r - b.r) < NEAR && Mathf.Abs(a.g - b.g) < NEAR && Mathf.Abs(a.b - b.b) < NEAR;
        }
    }
}
