using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace KaijuSolutions.Agents.Extensions
{
    /// <summary>
    /// Extension methods to flatten objects down to their 2D representation as a <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2">Vector2</see> from the X and Z axes.
    /// </summary>
    public static class KaijuAgentsFlatten
    {
        /// <summary>
        /// Flatten an XYZ vector down to the X and Z axes.
        /// </summary>
        /// <param name="vector">The vector to flatten.</param>
        /// <returns>The  XYZ vector flattened down to the X and Z axes.</returns>
        public static Vector2 Flatten(this Vector3 vector) => new(vector.x, vector.z);
        
        /// <summary>
        /// Flatten a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> down to the X and Z axes positions.
        /// </summary>
        /// <param name="transform">The vector to flatten.</param>
        /// <returns>The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> flattened down to the X and Z axes positions.</returns>
        public static Vector2 Flatten([NotNull] this Transform transform) => transform.position.Flatten();
        
        /// <summary>
        /// Flatten a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> down to the X and Z axes positions.
        /// </summary>
        /// <param name="component">The vector to flatten.</param>
        /// <returns>The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> flattened down to the X and Z axes positions.</returns>
        public static Vector2 Flatten([NotNull] this Component component) => component.transform.position.Flatten();
        
        /// <summary>
        /// Flatten a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> down to the X and Z axes positions.
        /// </summary>
        /// <param name="gameObject">The vector to flatten.</param>
        /// <returns>The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> flattened down to the X and Z axes positions.</returns>
        public static Vector2 Flatten([NotNull] this GameObject gameObject) => gameObject.transform.position.Flatten();
    }
}