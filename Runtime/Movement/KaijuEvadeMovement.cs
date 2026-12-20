using System.Diagnostics.CodeAnalysis;
using KaijuSolutions.Agents.Extensions;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace KaijuSolutions.Agents.Movement
{
    /// <summary>
    /// Evade steering behaviour.
    /// </summary>
    public class KaijuEvadeMovement : KaijuFleeMovement
    {
        /// <summary>
        /// The previous position of the <see cref="KaijuSolutions.Agents.Movement.KaijuTargetMovement.Target"/>.
        /// </summary>
        public Vector2 Previous;
        
        /// <summary>
        /// The previous position of the <see cref="KaijuSolutions.Agents.Movement.KaijuTargetMovement.Target"/>.
        /// </summary>
        public Vector3 Previous3
        {
            get => _previousFlightTarget ?? Previous.Expand();
            set { Previous = value.Flatten(); _previousFlightTarget = value; }
        }
        
        /// <summary>
        /// The predicted future <see cref="KaijuSolutions.Agents.Movement.KaijuTargetMovement.Target"/>.
        /// </summary>
        public Vector2 Future { get; private set; }
        
        /// <summary>
        /// The predicted future <see cref="KaijuSolutions.Agents.Movement.KaijuTargetMovement.Target"/>.
        /// </summary>
        public Vector3 Future3 => _futureFlightTarget ?? Future.Expand();
#if UNITY_EDITOR
        /// <summary>
        /// Points to render in the editor.
        /// </summary>
        private readonly Vector3[] _editorRendering = new Vector3[6];
#endif
        /// <summary>
        /// Get an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this will be assigned to.</param>
        /// <param name="target">The target.</param>
        /// <param name="distance">At what distance from the target should the evade be considered successful.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        /// <returns>Get an evade movement for the <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</returns>
        public new static KaijuEvadeMovement Get([NotNull] KaijuAgent agent, Vector2 target, float distance = DefaultDistance, float weight = DefaultWeight)
        {
            KaijuEvadeMovement movement = KaijuMovementManager.Get<KaijuEvadeMovement>();
            if (movement == null)
            {
                return new(agent, target, distance, weight);
            }
            
            movement.Initialize(agent, target, distance, weight);
            return movement;
        }
        
        /// <summary>
        /// Get an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this will be assigned to.</param>
        /// <param name="target">The target.</param>
        /// <param name="distance">At what distance from the target should the evade be considered successful.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        /// <returns>Get an evade movement for the <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</returns>
        public new static KaijuEvadeMovement Get([NotNull] KaijuAgent agent, Vector3 target, float distance = DefaultDistance, float weight = DefaultWeight)
        {
            KaijuEvadeMovement movement = KaijuMovementManager.Get<KaijuEvadeMovement>();
            if (movement == null)
            {
                return new(agent, target, distance, weight);
            }
            
            movement.Initialize(agent, target, distance, weight);
            return movement;
        }
        
        /// <summary>
        /// Get an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this will be assigned to.</param>
        /// <param name="target">The target.</param>
        /// <param name="distance">At what distance from the target should the evade be considered successful.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        /// <returns>Get an evade movement for the <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</returns>
        public new static KaijuEvadeMovement Get([NotNull] KaijuAgent agent, [NotNull] GameObject target, float distance = DefaultDistance, float weight = DefaultWeight)
        {
            KaijuEvadeMovement movement = KaijuMovementManager.Get<KaijuEvadeMovement>();
            if (movement == null)
            {
                return new(agent, target, distance, weight);
            }
            
            movement.Initialize(agent, target, distance, weight);
            return movement;
        }
        
        /// <summary>
        /// Get an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this will be assigned to.</param>
        /// <param name="target">The target.</param>
        /// <param name="distance">At what distance from the target should the evade be considered successful.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        /// <returns>Get an evade movement for the <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</returns>
        public new static KaijuEvadeMovement Get([NotNull] KaijuAgent agent, [NotNull] Component target, float distance = DefaultDistance, float weight = DefaultWeight)
        {
            KaijuEvadeMovement movement = KaijuMovementManager.Get<KaijuEvadeMovement>();
            if (movement == null)
            {
                return new(agent, target, distance, weight);
            }
            
            movement.Initialize(agent, target, distance, weight);
            return movement;
        }
        
        /// <summary>
        /// Create an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to evade from.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuEvadeMovement([NotNull] KaijuAgent agent, Vector2 target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Create an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to evade from.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuEvadeMovement([NotNull] KaijuAgent agent, Vector3 target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Create an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to evade from.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuEvadeMovement([NotNull] KaijuAgent agent, [NotNull] GameObject target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Create an evade movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to evade from.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuEvadeMovement([NotNull] KaijuAgent agent, [NotNull] Component target, float distance = DefaultDistance, float weight = DefaultWeight) : base(agent, target, distance, weight) { }
        
        /// <summary>
        /// Handle any additional setup.
        /// </summary>
        protected override void Setup()
        {
            // Start the previous and future position as the current position.
            Previous = Target;
            Future = Target;
        }
        
        /// <summary>
        /// Perform any needed reset operations.
        /// </summary>
        protected override void Reset()
        {
            base.Reset();
            _previousFlightTarget = _futureFlightTarget = null;
            Previous = Vector2.zero;
            Future = Vector2.zero;
        }
        
        private Vector3? _previousFlightTarget;
        private Vector3? _futureFlightTarget;
        public override Vector3 Move3(Vector3 position, float delta)
        {
            Vector3 target = Target3;
            Vector3 velocity = delta > 0 && _previousFlightTarget.HasValue ? (target - _previousFlightTarget.Value) / delta : Vector3.zero;
            _previousFlightTarget = target;
            float lead = Agent.MoveSpeed > 0 ? Mathf.Min(1f, Vector3.Distance(position, target) / Agent.MoveSpeed) : 0;
            Vector3 future = target + velocity * lead;
            _futureFlightTarget = future;
            Previous = target.Flatten();
            Future = future.Flatten();
            return -(future - position).normalized * Agent.MoveSpeed;
        }

        /// <summary>
        /// Calculate the movement.
        /// </summary>
        /// <param name="position">The <see cref="KaijuSolutions.Agents.KaijuAgent"/>'s current position.</param>
        /// <param name="speed">The <see cref="KaijuSolutions.Agents.KaijuAgent"/>'s maximum movement speed.</param>
        /// <param name="target">The position to move in relation to.</param>
        /// <param name="delta">The time step.</param>
        /// <returns>The calculated move vector.</returns>
        protected override Vector2 Calculate(Vector2 position, float speed, Vector2 target, float delta)
        {
            Vector2 pursue = position.Evade(target, Previous, speed, delta, out Vector2 future);
            Future = future;
            Previous = target;
            return pursue;
        }
#if UNITY_EDITOR
        /// <summary>
        /// Get the color for visualizations.
        /// </summary>
        /// <returns>The color for visualizations</returns>
        protected override Color EditorVisualizationColor() => KaijuMovementManager.EditorEvadeColor;
        
        /// <summary>
        /// Render the visualization of the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// <param name="position">The position of the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement.Agent"/>.</param>
        /// </summary>
        protected override void EditorRenderVisualizations(Vector3 position)
        {
            Vector3 t = Target3;
            Vector3 f = Future3;
            
            // Only one line to draw if equal.
            bool still = t == f;
            if (still)
            {
                Handles.DrawLine(position, t);
            }
            else
            {
                // <see cref="KaijuSolutions.Agents.KaijuAgent"/> to target.
                _editorRendering[0] = position;
                _editorRendering[1] = t;
                // <see cref="KaijuSolutions.Agents.KaijuAgent"/> to forecast.
                _editorRendering[2] = position;
                _editorRendering[3] = f;
                // Target to forecast.
                _editorRendering[4] = t;
                _editorRendering[5] = f;
                
                Handles.DrawLines(_editorRendering);
            }
            
            RenderDistance(t);
        }
#endif
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"Kaiju Evade Movement - Agent: {(Agent ? Agent : "None")} - Target: {Target.ToString()} - Distance: {Distance} - Current Distance: {CurrentDistance} - Previous: {Previous} - Weight: {Weight} - {(Done() ? "Done" : "Executing")}";
        }
    }
}