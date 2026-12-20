using System.Diagnostics.CodeAnalysis;
using KaijuSolutions.Agents.Actuators;
using KaijuSolutions.Agents.Movement;
using KaijuSolutions.Agents.Sensors;
using UnityEngine;

namespace KaijuSolutions.Agents
{
    /// <summary>
    /// Base class to inherit for easy interaction with a <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
    /// Simply override the methods you need to use callbacks without needing to worry about binding.
    /// If you override either <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/onenable">OnEnable</see> or <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/ondisable">OnDisable</see>, you must call their respective base methods for binding and cleanup.
    /// </summary>
    [DefaultExecutionOrder(int.MinValue + 5)]
    [RequireComponent(typeof(KaijuAgent))]
#if UNITY_EDITOR
    [SelectionBase]
    [Icon("Packages/ca.kaijusolutions.agents/Editor/Icon.png")]
    [HelpURL("https://agents.kaijusolutions.ca/manual/controller.html")]
#endif
    public abstract class KaijuController : KaijuBehaviour
    {
        /// <summary>
        /// The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is listening to.
        /// </summary>
        public KaijuAgent Agent => agent;
        
        /// <summary>
        /// The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is listening to.
        /// </summary>
#if UNITY_EDITOR
        [HideInInspector]
        [Tooltip("The agent this is listening to.")]
#endif
        [SerializeField]
        private KaijuAgent agent;
        
        /// <summary>
        /// Editor-only function that Unity calls when the script is loaded or a value changes in the Inspector.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (agent == null || agent.transform != transform)
            {
                agent = GetComponent<KaijuAgent>();
            }
        }
        
        /// <summary>
        /// This function is called when the object becomes enabled and active.
        /// </summary>
        protected virtual void OnEnable()
        {
            if (agent == null)
            {
                agent = GetComponent<KaijuAgent>();
                if (agent == null)
                {
                    Debug.LogError("Kaiju Agent Controller - No agent on this GameObject.", this);
                    return;
                }
            }
            
            // Bind all base methods to overload. Given this is the same object, bind both this and the <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
            OnPreSetPosition += OnAgentPreSetPosition;
            OnSetPosition += OnAgentSetPosition;
            OnPreSetOrientation += OnAgentPreSetOrientation;
            OnSetOrientation += OnAgentSetOrientation;
            OnPreSetScale += OnAgentPreSetScale;
            OnSetScale += OnAgentSetScale;
            agent.OnPreSetPosition += OnAgentPreSetPosition;
            agent.OnSetPosition += OnAgentSetPosition;
            agent.OnPreSetOrientation += OnAgentPreSetOrientation;
            agent.OnSetOrientation += OnAgentSetOrientation;
            agent.OnPreSetScale += OnAgentPreSetScale;
            agent.OnSetScale += OnAgentSetScale;
            
            // Bind to all <see cref="KaijuSolutions.Agents.KaijuAgent"/> events to overload.
            agent.OnMoveSpeed += OnMoveSpeed;
            agent.OnMoveAcceleration += OnMoveAcceleration;
            agent.OnLookSpeed += OnLookSpeed;
            agent.OnAutoRotate += OnAutoRotate;
            agent.OnLookTarget += OnLookTarget;
            agent.OnMove += OnMove;
            agent.OnEnabled += OnEnabled;
            agent.OnDisabled += OnDisabled;
            agent.OnDestroyed += OnDestroyed;
            agent.OnMovementStarted += OnMovementStarted;
            agent.OnMovementStopped += OnMovementStopped;
            agent.OnMovementPerformed += OnMovementPerformed;
            agent.OnAutomaticSense += OnAutomaticSense;
            agent.OnSense += OnSense;
            agent.OnSensorEnabled += OnSensorEnabled;
            agent.OnSensorDisabled += OnSensorDisabled;
            agent.OnActuatorEnabled += OnActuatorEnabled;
            agent.OnActuatorDisabled += OnActuatorDisabled;
            agent.OnActuatorStarted += OnActuatorStarted;
            agent.OnActuatorExecuting += OnActuatorExecuting;
            agent.OnActuatorDone += OnActuatorDone;
            agent.OnActuatorInterrupted += OnActuatorInterrupted;
            agent.OnActuatorFailed += OnActuatorFailed;
            
            // Manually run the enabled call.
            OnEnabled();
            
            // Get sensors and actuators which may already be added.
            foreach (KaijuSensor sensor in agent.Sensors)
            {
                OnSensorEnabled(sensor);
            }
            
            foreach (KaijuActuator actuator in agent.Actuators)
            {
                OnActuatorEnabled(actuator);
            }
        }
        
        /// <summary>
        /// This function is called when the behaviour becomes disabled.
        /// </summary>
        protected virtual void OnDisable()
        {
            // Unbind the local methods.
            OnPreSetPosition -= OnAgentPreSetPosition;
            OnSetPosition -= OnAgentSetPosition;
            OnPreSetOrientation -= OnAgentPreSetOrientation;
            OnSetOrientation -= OnAgentSetOrientation;
            OnPreSetScale -= OnAgentPreSetScale;
            OnSetScale -= OnAgentSetScale;
            
            if (agent == null)
            {
                return;
            }
            
            // Unbind all base methods to overload.
            agent.OnPreSetPosition -= OnAgentPreSetPosition;
            agent.OnSetPosition -= OnAgentSetPosition;
            agent.OnPreSetOrientation -= OnAgentPreSetOrientation;
            agent.OnSetOrientation -= OnAgentSetOrientation;
            agent.OnPreSetScale -= OnAgentPreSetScale;
            agent.OnSetScale -= OnAgentSetScale;
            
            // Bind to all <see cref="KaijuSolutions.Agents.KaijuAgent"/> events to overload.
            agent.OnMoveSpeed -= OnMoveSpeed;
            agent.OnMoveAcceleration -= OnMoveAcceleration;
            agent.OnLookSpeed -= OnLookSpeed;
            agent.OnAutoRotate -= OnAutoRotate;
            agent.OnLookTarget -= OnLookTarget;
            agent.OnMove -= OnMove;
            agent.OnEnabled -= OnEnabled;
            agent.OnDisabled -= OnDisabled;
            agent.OnDestroyed -= OnDestroyed;
            agent.OnMovementStarted -= OnMovementStarted;
            agent.OnMovementStopped -= OnMovementStopped;
            agent.OnMovementPerformed -= OnMovementPerformed;
            agent.OnAutomaticSense -= OnAutomaticSense;
            agent.OnSense -= OnSense;
            agent.OnSensorEnabled -= OnSensorEnabled;
            agent.OnSensorDisabled -= OnSensorDisabled;
            agent.OnActuatorEnabled -= OnActuatorEnabled;
            agent.OnActuatorDisabled -= OnActuatorDisabled;
            agent.OnActuatorStarted -= OnActuatorStarted;
            agent.OnActuatorExecuting -= OnActuatorExecuting;
            agent.OnActuatorDone -= OnActuatorDone;
            agent.OnActuatorInterrupted -= OnActuatorInterrupted;
            agent.OnActuatorFailed -= OnActuatorFailed;
        }
        
        /// <summary>
        /// Callback for before the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>'s position has been set.
        /// </summary>
        protected virtual void OnAgentPreSetPosition() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>'s position has been set.
        /// </summary>
        protected virtual void OnAgentSetPosition() { }
        
        /// <summary>
        /// Callback for before the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>'s orientation has been set.
        /// </summary>
        protected virtual void OnAgentPreSetOrientation() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>'s orientation has been set.
        /// </summary>
        protected virtual void OnAgentSetOrientation() { }
        
        /// <summary>
        /// Callback for before the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>'s scale has been set.
        /// </summary>
        protected virtual void OnAgentPreSetScale() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>'s scale has been set.
        /// </summary>
        protected virtual void OnAgentSetScale() { }
        
        /// <summary>
        /// Movement speed changed callback for the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>.
        /// </summary>
        protected virtual void OnMoveSpeed() { }
        
        /// <summary>
        /// Movement acceleration changed callback for the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>.
        /// </summary>
        protected virtual void OnMoveAcceleration() { }
        
        /// <summary>
        /// Look speed changed callback for the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>.
        /// </summary>
        protected virtual void OnLookSpeed() { }
        
        /// <summary>
        /// Autorotation changed callback for the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>.
        /// </summary>
        protected virtual void OnAutoRotate() { }
        
        /// <summary>
        /// Callback for when the look target has been set for the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>.
        /// </summary>
        protected virtual void OnLookTarget() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/> has moved.
        /// </summary>
        protected virtual void OnMove() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/> has finishing becoming enabled.
        /// </summary>
        protected virtual void OnEnabled() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/> has finishing becoming disabled.
        /// </summary>
        protected virtual void OnDisabled() { }
        
        /// <summary>
        /// Callback for when the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/> has finishing becoming destroyed.
        /// </summary>
        protected virtual void OnDestroyed() { }
        
        /// <summary>
        /// Callback for when a <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> has started.
        /// </summary>
        /// <param name="movement">The <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        protected virtual void OnMovementStarted([NotNull] KaijuMovement movement) { }
        
        /// <summary>
        /// Callback for when a <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> has stopped.
        /// </summary>
        /// <param name="movement">The <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        protected virtual void OnMovementStopped([NotNull] KaijuMovement movement) { }
        
        /// <summary>
        /// Callback for when a <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> has been performed.
        /// </summary>
        /// <param name="movement">The <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        protected virtual void OnMovementPerformed([NotNull] KaijuMovement movement) { }
        
        /// <summary>
        /// Callback for when all automatic <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/>s have finished being executed.
        /// </summary>
        protected virtual void OnAutomaticSense() { }
        
        /// <summary>
        /// Callback for when a <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/> has been run.
        /// </summary>
        /// <param name="sensor">The <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/>.</param>
        protected virtual void OnSense([NotNull] KaijuSensor sensor) { }
        
        /// <summary>
        /// Callback for when a <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/> has been enabled.
        /// </summary>
        /// <param name="sensor">The <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/>.</param>
        protected virtual void OnSensorEnabled([NotNull] KaijuSensor sensor) { }
        
        /// <summary>
        /// Callback for when a <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/> has been disabled.
        /// </summary>
        /// <param name="sensor">The <see cref="KaijuSolutions.Agents.Sensors.KaijuSensor"/>.</param>
        protected virtual void OnSensorDisabled([NotNull] KaijuSensor sensor) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> has been enabled.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorEnabled([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> has been disabled.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorDisabled([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> has started to execute.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorStarted([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> is continuing to execute.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorExecuting([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> has successfully fully completed its action.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorDone([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> has been interrupted during its execution, cancelling the execution.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorInterrupted([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Callback for when an <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/> has failed its execution.
        /// </summary>
        /// <param name="actuator">The <see cref="KaijuSolutions.Agents.Actuators.KaijuActuator"/>.</param>
        protected virtual void OnActuatorFailed([NotNull] KaijuActuator actuator) { }
        
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"{name} - Kaiju Agent Controller - Agent: {(Agent ? Agent : "None")}";
        }
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
        /// </summary>
        /// <param name="o">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <returns>The controller attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> if there was one.</returns>
        public static implicit operator KaijuController([NotNull] GameObject o) => o.GetComponent<KaijuController>();
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.
        /// </summary>
        /// <param name="t">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <returns>The controller attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> if there was one.</returns>
        public static implicit operator KaijuController([NotNull] Transform t) => t.GetComponent<KaijuController>();
        
        /// <summary>
        /// Implicit conversion from a <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
        /// </summary>
        /// <param name="a">The <see cref="KaijuSolutions.Agents.KaijuAgent"/>.</param>
        /// <returns>The controller attached to the <see cref="KaijuSolutions.Agents.KaijuAgent"/> if there was one.</returns>
        public static implicit operator KaijuController([NotNull] KaijuAgent a) => a.GetComponent<KaijuController>();
        
        /// <summary>
        /// Implicit conversion to a <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
        /// </summary>
        /// <param name="c">The <see cref="KaijuSolutions.Agents.KaijuController"/>.</param>
        /// <returns>The <see cref="KaijuSolutions.Agents.KaijuAgent"/> attached to the <see cref="KaijuSolutions.Agents.KaijuController"/> if there was one.</returns>
        public static implicit operator KaijuAgent([NotNull] KaijuController c) => c.agent;
    }
}