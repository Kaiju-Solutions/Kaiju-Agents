using System.Diagnostics.CodeAnalysis;
using KaijuSolutions.Agents.Extensions;
using UnityEngine;

namespace KaijuSolutions.Agents.Movement
{
    /// <summary>
    /// Base <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> class for moving away from a single target.
    /// </summary>
    public abstract class KaijuLeavingMovement : KaijuTargetMovement
    {
        /// <summary>
        /// The default  <see cref="KaijuSolutions.Agents.Movement.KaijuTargetMovement.Distance"/> of leaving movements.
        /// </summary>
        public const float DefaultDistance = 20;
        
        /// <summary>
        /// Create a leaving movement for a <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2">Vector2</see>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The vector to move away from.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuLeavingMovement([NotNull] KaijuAgent agent, Vector2 target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Create a leaving movement for a <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3">Vector3</see>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The vector to move away from.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuLeavingMovement([NotNull] KaijuAgent agent, Vector3 target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Create a leaving movement for a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to move away from.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuLeavingMovement([NotNull] KaijuAgent agent, [NotNull] GameObject target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Create a leaving movement for a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move away from.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuLeavingMovement([NotNull] KaijuAgent agent, [NotNull] Component target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Determine if the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> is done or not.
        /// </summary>
        /// <returns>If the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> is done or not.</returns>
        public override bool Done()
        {
            return base.Done() || (Agent.FreeFlight ? Agent.Position3.Beyond3(Target3, Distance) : Agent.Position.Beyond(Target, Distance));
        }
        
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"Kaiju Leaving Movement - Agent: {(Agent ? Agent : "None")} - Target: {Target.ToString()} - Distance: {Distance} - Current Distance: {CurrentDistance} - Weight: {Weight} - {(Done() ? "Done" : "Executing")}";
        }
    }
}