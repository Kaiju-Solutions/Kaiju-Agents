using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Unity.Entities;

namespace KaijuSolutions.Agents.Actuators
{
    /// <summary>
    /// Base actuator class.
    /// </summary>
    [DefaultExecutionOrder(int.MinValue + 1)]
#if UNITY_EDITOR
    [Icon("Packages/ca.kaijusolutions.agents/Editor/Icon.png")]
    [HelpURL("https://agents.kaijusolutions.ca/manual/actuators.html")]
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    public abstract partial class KaijuActuator : KaijuBehaviour
    {
        /// <summary>
        /// Callback for when this has started to execute.
        /// </summary>
        public event KaijuAction OnStarted;
        
        /// <summary>
        /// Global callback for when this has started to execute.
        /// </summary>
        public static event KaijuActuatorAction OnStartedGlobal;
        
        /// <summary>
        /// Callback for when this is continuing to execute.
        /// </summary>
        public event KaijuAction OnExecuting;
        
        /// <summary>
        /// Global callback for when this is continuing to execute.
        /// </summary>
        public static event KaijuActuatorAction OnExecutingGlobal;
        
        /// <summary>
        /// Callback for when this has successfully fully completed its action.
        /// </summary>
        public event KaijuAction OnDone;
        
        /// <summary>
        /// Global callback for when this has successfully fully completed its action.
        /// </summary>
        public static event KaijuActuatorAction OnDoneGlobal;
        
        /// <summary>
        /// Callback for when this has been interrupted during its execution, cancelling the execution.
        /// </summary>
        public event KaijuAction OnInterrupted;
        
        /// <summary>
        /// Global callback for when this has been interrupted during its execution, cancelling the execution.
        /// </summary>
        public static event KaijuActuatorAction OnInterruptedGlobal;
        
        /// <summary>
        /// Callback for when this has failed its execution.
        /// </summary>
        public event KaijuAction OnFailed;
        
        /// <summary>
        /// Global callback when this has failed its execution.
        /// </summary>
        public static event KaijuActuatorAction OnFailedGlobal;
        
        /// <summary>
        /// Callback for when this has finishing becoming enabled.
        /// </summary>
        public event KaijuAction OnEnabled;
        
        /// <summary>
        /// Global callback for when this has finishing becoming enabled.
        /// </summary>
        public static event KaijuActuatorAction OnEnabledGlobal;
        
        /// <summary>
        /// Callback for when this has finishing becoming disabled.
        /// </summary>
        public event KaijuAction OnDisabled;
        
        /// <summary>
        /// Global callback for when this has finishing becoming disabled.
        /// </summary>
        public static event KaijuActuatorAction OnDisabledGlobal;
        
        /// <summary>
        /// The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this actuator is assigned to.
        /// </summary>
        public KaijuAgent Agent { get; private set; }
        
        /// <summary>
        /// If this actuator should run.
        /// </summary>
        private bool _shouldRun;

        /// <summary>Set KaijuActuation.Requested on this entity to drive the actuator from ECS.</summary>
        public Entity SimulationEntity { get; private set; }

        private World _world;

        private void PublishState()
        {
            if (_world == null || !_world.IsCreated || !_world.EntityManager.Exists(SimulationEntity)) return;
            _world.EntityManager.SetComponentData(SimulationEntity, new KaijuActuation
            {
                Agent = Agent.SimulationEntity,
                Requested = _shouldRun,
                Running = IsRunning,
                Result = State
            });
        }

        internal void DetachEntity()
        {
            if (_world != null && _world.IsCreated && _world.EntityManager.Exists(SimulationEntity))
                _world.EntityManager.DestroyEntity(SimulationEntity);
            SimulationEntity = Entity.Null;
            _world = null;
        }

        private void ReadRequest()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            if (world == null || !world.IsCreated || !Agent || Agent.SimulationEntity == Entity.Null) return;
            if (world != _world || !world.EntityManager.Exists(SimulationEntity))
            {
                DetachEntity();
                _world = world;
                SimulationEntity = world.EntityManager.CreateEntity(typeof(KaijuActuation));
                PublishState();
            }
            _shouldRun = world.EntityManager.GetComponentData<KaijuActuation>(SimulationEntity).Requested;
        }

        
        /// <summary>
        /// If the actuator is currently running.
        /// </summary>
        public bool IsRunning { get; private set; }
        
        /// <summary>
        /// The last state of the actuator.
        /// </summary>
        public KaijuActuatorState State { get; private set; } = KaijuActuatorState.Done;
        
        /// <summary>
        /// This function is called when the object becomes enabled and active.
        /// </summary>
        protected virtual void OnEnable()
        {
            if (Agent == null)
            {
                Agent = GetComponentInParent<KaijuAgent>(true);
                if (Agent == null)
                {
                    Debug.LogError("Kaiju Sensor - No agent found for sensor.", this);
                    enabled = false;
                    return;
                }
            }
            
            _shouldRun = false;
            IsRunning = false;
            State = KaijuActuatorState.Done;
            Cleanup();
            Agent.RegisterActuator(this);
            OnEnabled?.Invoke();
            OnEnabledGlobal?.Invoke(this);
        }
        
        /// <summary>
        /// This function is called when the behaviour becomes disabled.
        /// </summary>
        protected virtual void OnDisable()
        {
            DetachEntity();
            if (Agent != null)
            {
                Agent.UnregisterActuator(this);
            }
            
            _shouldRun = false;
            IsRunning = false;
            State = KaijuActuatorState.Done;
            Cleanup();
            OnDisabled?.Invoke();
            OnDisabledGlobal?.Invoke(this);
        }
        
        /// <summary>
        /// If the actuator should act in its next execution step.
        /// </summary>
        public void Begin()
        {
            _shouldRun = true;
            PublishState();
        }
        
        /// <summary>
        /// End the execution of this actuator.
        /// </summary>
        public void End()
        {
            EndRequest();
            PublishState();
        }

        private void EndRequest()
        {
            // If we should not be running, there is nothing to do.
            if (!_shouldRun)
            {
                // This should never happen, but to be safe, ensure this is not flagged.
                IsRunning = false;
                return;
            }
            
            // Stop running.
            _shouldRun = false;
            
            // If this was started but did not yet finish, indicate we have interrupted its execution.
            if (!IsRunning)
            {
                return;
            }
            
            IsRunning = false;
            Agent?.ActuatorInterrupted(this);
            OnInterrupted?.Invoke();
            OnInterruptedGlobal?.Invoke(this);
            State = KaijuActuatorState.Done;
        }
        
        /// <summary>
        /// Run this actuator if it should be. There is no point in manually calling this.
        /// </summary>
        public void Handle() => Step(Time.deltaTime);

        protected float StepDeltaTime { get; private set; }

        internal void Step(float delta)
        {
            ReadRequest();
            StepDeltaTime = delta;
            Tick(delta);
            HandleRequest();
            PublishState();
        }

        protected virtual void Tick(float delta) { }

        private void HandleRequest()
        {
            // If we should not be running, there is nothing to do.
            if (!_shouldRun)
            {
                // If this was stopped externally while it was still executing, send events for why it is done.
                if (!IsRunning)
                {
                    return ;
                }
                
                IsRunning = false;
                switch (State)
                {
                    case KaijuActuatorState.Done:
                    default:
                        Agent?.ActuatorDone(this);
                        OnDone?.Invoke();
                        OnDoneGlobal?.Invoke(this);
                        return;
                    case KaijuActuatorState.Executing:
                        Agent?.ActuatorInterrupted(this);
                        OnInterrupted?.Invoke();
                        OnInterruptedGlobal?.Invoke(this);
                        return;
                    case KaijuActuatorState.Failed:
                        Agent?.ActuatorFailed(this);
                        OnFailed?.Invoke();
                        OnFailedGlobal?.Invoke(this);
                        return;
                }
            }
            
            // If this is the first step for it, indicate so.
            if (!IsRunning)
            {
                IsRunning = true;
                Agent?.ActuatorStarted(this);
                OnStarted?.Invoke();
                OnStartedGlobal?.Invoke(this);
            }
            
            // Run this.
            State = Run();
            
            // Nothing else to do if still executing.
            if (State == KaijuActuatorState.Executing)
            {
                Agent?.ActuatorExecuting(this);
                OnExecuting?.Invoke();
                OnExecutingGlobal?.Invoke(this);
                return;
            }
            
            // Otherwise, this has finished, so stop for the next update.
            _shouldRun = false;
            IsRunning = false;
            
            // Handle if it was done or failed.
            if (State == KaijuActuatorState.Done)
            {
                Agent?.ActuatorDone(this);
                OnDone?.Invoke();
                OnDoneGlobal?.Invoke(this);
            }
            else
            {
                Agent?.ActuatorFailed(this);
                OnFailed?.Invoke();
                OnFailedGlobal?.Invoke(this);
            }
        }
        
        /// <summary>
        /// Run the actuator.
        /// </summary>
        /// <returns>The state of the actuator's progress.</returns>
        protected abstract KaijuActuatorState Run();
        
        /// <summary>
        /// Perform any needed resetting of the actuator.
        /// </summary>
        protected virtual void Cleanup() { }
#if UNITY_EDITOR
        /// <summary>
        /// Allow for visualizing in the editor.
        /// <param name="position">The position of the <see cref="KaijuSolutions.Agents.KaijuController.Agent"/>.</param>
        /// </summary>
        public virtual void EditorVisualize(Vector3 position) { }
#endif
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"{name} - Kaiju Actuator - Agent: {(Agent ? Agent : "None")}";
        }
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.
        /// </summary>
        /// <param name="o">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</param>
        /// <returns>The actuator attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> if there was one.</returns>
        public static implicit operator KaijuActuator([NotNull] GameObject o) => o.GetComponent<KaijuActuator>();
        
        /// <summary>
        /// Implicit conversion from a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.
        /// </summary>
        /// <param name="t">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</param>
        /// <returns>The actuator attached to the <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> if there was one.</returns>
        public static implicit operator KaijuActuator([NotNull] Transform t) => t.GetComponent<KaijuActuator>();
        
        /// <summary>
        /// Implicit conversion to a <see cref="KaijuSolutions.Agents.KaijuAgent"/>.
        /// </summary>
        /// <param name="a">The actuator.</param>
        /// <returns>The <see cref="KaijuSolutions.Agents.KaijuAgent"/> attached to the actuator if there was one.</returns>
        public static implicit operator KaijuAgent([NotNull] KaijuActuator a) => a.Agent;
    }
    
    /// <summary>Write Requested to begin or stop an actuator. Running and Result report its last step.</summary>
    public struct KaijuActuation : IComponentData
    {
        public Entity Agent;
        public bool Requested;
        public bool Running;
        public KaijuActuatorState Result;
    }

    /// <summary>
    /// The result of running an actuator.
    /// </summary>
    public enum KaijuActuatorState
    {
        /// <summary>
        /// If an actuator is still executing. 
        /// </summary>
        Executing = 0,
        
        /// <summary>
        /// If an actuator has finished running.
        /// </summary>
        Done = 1,
        
        /// <summary>
        /// If an actuator has failed.
        /// </summary>
        Failed = 2
    }
}