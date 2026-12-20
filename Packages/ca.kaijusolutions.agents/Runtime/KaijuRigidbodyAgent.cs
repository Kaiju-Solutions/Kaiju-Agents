using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace KaijuSolutions.Agents
{
    /// <summary>
    /// <see cref="KaijuSolutions.Agents.KaijuAgent"/> which moves via a <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody">rigidbody</see>.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(int.MinValue + 2)]
#if UNITY_EDITOR
    [SelectionBase]
    [AddComponentMenu("Kaiju Solutions/Agents/Kaiju Rigidbody Agent", 1)]
    [Icon("Packages/ca.kaijusolutions.agents/Editor/Icon.png")]
    [HelpURL("https://agents.kaijusolutions.ca/manual/agents.html")]
#endif
    [RequireComponent(typeof(Rigidbody))]
    public sealed class KaijuRigidbodyAgent : KaijuRadiusAgent
    {
        /// <summary>
        /// If this <see cref="KaijuSolutions.Agents.KaijuAgent"/> should move with the physics system.
        /// </summary>
        public override bool PhysicsAgent => true;
        
        /// <summary>
        /// The <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody">rigidbody</see> which controls the <see cref="KaijuSolutions.Agents.KaijuAgent"/>'s movement.
        /// </summary>
#if UNITY_EDITOR
        [Tooltip("The rigidbody which controls the agent's movement.")]
        [HideInInspector]
#endif
        [SerializeField]
        private Rigidbody body;
        
        /// <summary>
        /// The <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody">rigidbody</see> which controls the <see cref="KaijuSolutions.Agents.KaijuAgent"/>'s movement.
        /// </summary>
        public Rigidbody Body => body;
        
        /// <summary>
        /// This function is called when the behaviour becomes disabled.
        /// </summary>
        protected override void OnDisable()
        {
            if (body)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            
            base.OnDisable();
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.KaijuAgent"/>. There is no point in manually calling this.
        /// </summary>
        public override void Setup()
        {
            base.Setup();
            gameObject.AssignComponent(ref body);
            body.centerOfMass = Vector3.zero;
            body.freezeRotation = true;
            body.linearDamping = 0;
            body.angularDamping = 0;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.isKinematic = false;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        
        /// <summary>
        /// Perform <see cref="KaijuSolutions.Agents.KaijuAgent"/> movement. There is no point in manually calling this.
        /// </summary>
        /// <param name="delta">The time step.</param>
        public override void Move(float delta)
        {
            body.linearVelocity = FreeFlight ? Velocity3 : new Vector3(Velocity.x, body.linearVelocity.y, Velocity.y);
        }
        
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"{name} - Kaiju Rigidbody Agent - {(isActiveAndEnabled ? "Active" : "Inactive")} - Velocity: {Velocity} - Move Speed: {MoveSpeed} - Move Acceleration: {MoveAcceleration} - Look Speed: {LookSpeed} - Radius: {Radius}";
        }
        
        /// <summary>
        /// Implicit conversion to get the <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody">rigidbody</see>.
        /// </summary>
        /// <param name="a">The agent.</param>
        /// <returns>The <see href="https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody">rigidbody</see> of the agent</returns>
        public static implicit operator Rigidbody([NotNull] KaijuRigidbodyAgent a) => a.body;
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
        /// </summary>
        /// <param name="o">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <returns>The agent attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> if there was one.</returns>
        public static implicit operator KaijuRigidbodyAgent([NotNull] GameObject o) => o.GetComponent<KaijuRigidbodyAgent>();
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.
        /// </summary>
        /// <param name="t">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <returns>The agent attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> if there was one.</returns>
        public static implicit operator KaijuRigidbodyAgent([NotNull] Transform t) => t.GetComponent<KaijuRigidbodyAgent>();
    }
}