using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using KaijuSolutions.Agents.Extensions;
using UnityEngine;
using UnityEngine.AI;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace KaijuSolutions.Agents.Movement
{
    /// <summary>
    /// Path following steering behaviour.
    /// </summary>
    public class KaijuPathFollowMovement : KaijuMovement
    {
        /// <summary>
        /// The default <see cref="Mask"/> for path follow movements.
        /// </summary>
        public const int DefaultMask = NavMesh.AllAreas;
        
        /// <summary>
        /// The default <see cref="AutoCalculateDistance"/> for path follow movements.
        /// </summary>
        public const float DefaultAutoCalculateDistance = 1;
        
        /// <summary>
        /// The position to move in relation to.
        /// </summary>
        public Vector2 Target
        {
            get => _transform ? _transform.position.Flatten() : _vector3?.Flatten() ?? (Agent ? Agent.transform.position.Flatten() : Vector2.zero);
            set
            {
                _transform = null;
                Vector3 expanded = value.Expand();
                if (_surfaceTarget && Agent is KaijuNavigationAgent surface) surface.EndRoute(this);
                _surfaceTarget = false;
                HasCompleteSurfaceRoute = false;
                if (Agent && Agent.FreeFlight) expanded.y = Agent.Position3.y;
                _vector3 = expanded;
                Previous3 = expanded;
                CalculatePath();
            }
        }
        
        /// <summary>
        /// The position to move in relation to.
        /// </summary>
        public Vector3 Target3
        {
            get => _transform ? _transform.position : _vector3 ?? (Agent ? Agent.transform.position : Vector2.zero);
            set
            {
                _transform = null;
                _surfaceTarget = true;
                _vector3 = value;
                Previous3 = value;
                CalculatePath();
            }
        }
        
        /// <summary>
        /// The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> to move in relation to.
        /// </summary>
        public Transform TargetTransform
        {
            get => _transform;
            set
            {
                _surfaceTarget = true;
                _transform = value;
                _vector3 = null;
                Previous3 = value.position;
                CalculatePath();
            }
        }
        
        /// <summary>
        /// The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to move in relation to.
        /// </summary>
        public GameObject TargetGameObject
        {
            get => _transform.gameObject;
            set => TargetTransform = value.transform;
        }
        
        /// <summary>
        /// The <see cref="KaijuSolutions.Agents.KaijuAgent"/> to move in relation to.
        /// </summary>
        public KaijuAgent TargetAgent
        {
            get => _transform ? _transform.GetComponent<KaijuAgent>() : null;
            set => TargetTransform = value.transform;
        }
        
        /// <summary>
        /// The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.
        /// </summary>
        public Component TargetComponent
        {
            set => TargetTransform = value.transform;
        }
        
        /// <summary>
        /// The internal <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> value.
        /// </summary>
        private Transform _transform;
        
        /// <summary>
        /// The internal vector value.
        /// </summary>
        private Vector3? _vector3;
        
        /// <summary>
        /// The path of points to follow.
        /// </summary>
        public IReadOnlyList<Vector3> Path => _path;
        
        /// <summary>
        /// The path of points to follow.
        /// </summary>
        private readonly List<Vector3> _path = new();
        private bool _surfaceTarget;
        private NavMeshPath _surfacePath;
        private Vector3[] _surfaceCorners;
        private Vector3 _surfaceGoal;
        private Vector3? _lastSteeringTarget;
        public bool HasCompleteSurfaceRoute { get; private set; }
        
        /// <summary>
        /// The distance at which we can consider this behaviour done.
        /// </summary>
        public float Distance
        {
            get => _distance;
            set => _distance = Mathf.Max(0, value);
        }
        
        /// <summary>
        /// The current distance between the <see cref="KaijuSolutions.Agents.KaijuAgent"/> and the target.
        /// </summary>
        public float CurrentDistance => Done() ? 0 : Target.Distance(Agent.Position);
        
        /// <summary>
        /// The current distance between the <see cref="KaijuSolutions.Agents.KaijuAgent"/> and the target across all axes.
        /// </summary>
        public float CurrentDistance3 => Done() ? 0 : Target3.Distance3(Agent.Position3);
        
        /// <summary>
        /// The total distance from the <see cref="KaijuSolutions.Agents.KaijuAgent"/> along the <see cref="Path"/> to the <see cref="Target"/> along the X and Z axes.
        /// </summary>
        public float PathDistance
        {
            get
            {
                if (Done() || _path.Count == 0)
                {
                    return 0;
                }
                
                float distance = 0;
                if (_path.Count > 0)
                {
                    distance += Agent.Position.Distance(_path[0].Flatten());

                    for (int i = 0; i < _path.Count - 1; i++)
                    {
                        distance += _path[i].Flatten().Distance(_path[i + 1].Flatten());
                    }
                }
                
                return distance + Target.Distance(_path[^1].Flatten());
            }
        }
        
        /// <summary>
        /// The total distance from the <see cref="KaijuSolutions.Agents.KaijuAgent"/> along the <see cref="Path"/> to the <see cref="Target3"/> along all three axes.
        /// </summary>
        public float PathDistance3
        {
            get
            {
                if (_surfaceTarget && Agent is KaijuNavigationAgent surface && ReferenceEquals(surface.SurfaceRoute, this) && surface.Nav.isOnNavMesh)
                    return surface.Nav.remainingDistance;
                if (Done() || _path.Count == 0)
                {
                    return 0;
                }
                
                float distance = 0;
                if (_path.Count > 0)
                {
                    distance += Agent.Position3.Distance3(_path[0]);

                    for (int i = 0; i < _path.Count - 1; i++)
                    {
                        distance += _path[i].Distance3(_path[i + 1]);
                    }
                }
                
                return distance + Target3.Distance3(_path[^1]);
            }
        }
        
        /// <summary>
        /// The distance at which we can consider this behaviour done.
        /// </summary>
        private float _distance;
        
        /// <summary>
        /// The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.
        /// </summary>
        public float? AutoCalculateDistance
        {
            get => _autoCalculateDistance;
            set => _autoCalculateDistance = value.HasValue ? Mathf.Max(value.Value, 0) : null;
        }
        
        /// <summary>
        /// The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.
        /// </summary>
        private float? _autoCalculateDistance;
        
        /// <summary>
        /// The previous position of the <see cref="Target3"/>.
        /// </summary>
        public Vector2 Previous
        {
            get => Previous3.Flatten();
            set => Previous3 = value.Expand();
        }
        
        /// <summary>
        /// The previous position of the <see cref="Target3"/>.
        /// </summary>
        public Vector3 Previous3;
        
        /// <summary>
        /// A bitfield mask specifying which navigation mesh areas can be used for the path.
        /// </summary>
        public int Mask
        {
            get => _mask ?? _filter?.areaMask ?? NavMesh.AllAreas;
            set
            {
                _mask = value;
                _filter = null;
            }
        }
        
        /// <summary>
        /// A bitfield mask specifying which navigation mesh areas can be used for the path.
        /// </summary>
        public int? MaskAssigned
        {
            get => _mask;
            set
            {
                _mask = value;
                _filter = null;
            }
        }
        
        /// <summary>
        /// A bitfield mask specifying which navigation mesh areas can be used for the path.
        /// </summary>
        private int? _mask;
        
        /// <summary>
        /// Filter for the navigation calculations.
        /// </summary>
        public NavMeshQueryFilter? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                _mask = null;
            }
        }
        
        /// <summary>
        /// Filter for the navigation calculations.
        /// </summary>
        private NavMeshQueryFilter? _filter;
        
        /// <summary>
        /// The collision mask for string-pulling line-of-sight checks.
        /// </summary>
        public int CollisionMask = KaijuMovementConfiguration.DefaultMask;
        
        /// <summary>
        /// How line-of-sight checks should handle triggers.
        /// </summary>
        public QueryTriggerInteraction Triggers = QueryTriggerInteraction.UseGlobal;

        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, Vector2 target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, mask, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, Vector3 target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, mask, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, Component target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, mask, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, GameObject target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, mask, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, Vector2 target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, filter, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, Vector3 target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, filter, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, Component target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, filter, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Get a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public static KaijuPathFollowMovement Get([NotNull] KaijuAgent agent, GameObject target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            KaijuPathFollowMovement movement = KaijuMovementManager.Get<KaijuPathFollowMovement>();
            if (movement == null)
            {
                return new(agent, target, filter, distance, autoCalculateDistance, collisionMask, triggers, weight);
            }
            
            movement.Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
            return movement;
        }
        
        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, Vector2 target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
        }

        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, Vector3 target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
        }

        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, [NotNull] GameObject target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
        }

        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to pathfind to.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, [NotNull] Component target, int mask= DefaultMask, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, mask, autoCalculateDistance, collisionMask, triggers, weight);
        }
        
        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, Vector2 target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
        }
        
        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The position to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, Vector3 target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
        }
        
        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, [NotNull] GameObject target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
        }
        
        /// <summary>
        /// Create a path follow movement.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to pathfind to.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="distance">The distance from the target to consider this movement done.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public KaijuPathFollowMovement([NotNull] KaijuAgent agent, [NotNull] Component target, NavMeshQueryFilter filter, float distance = KaijuApproachingMovement.DefaultDistance, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight) : base(agent, weight)
        {
            Initialize(agent, target, distance, filter, autoCalculateDistance, collisionMask, triggers, weight);
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, Vector2 target, float distance, int mask= DefaultMask, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Mask = mask;
            Initialize(agent, weight);
            Target = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, Vector3 target, float distance, int mask= DefaultMask, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Mask = mask;
            Initialize(agent, weight);
            Target3 = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, [NotNull] Component target, float distance, int mask= DefaultMask, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Mask = mask;
            Initialize(agent, weight);
            TargetComponent = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="mask">A bitfield mask specifying which navigation mesh areas can be used for the path.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, [NotNull] GameObject target, float distance, int mask= DefaultMask, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Mask = mask;
            Initialize(agent, weight);
            TargetGameObject = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, Vector2 target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Filter = filter;
            Initialize(agent, weight);
            Target = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, Vector3 target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Filter = filter;
            Initialize(agent, weight);
            Target3 = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, [NotNull] Component target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Filter = filter;
            Initialize(agent, weight);
            TargetComponent = target;
        }
        
        /// <summary>
        /// Initialize the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="agent">The <see cref="KaijuSolutions.Agents.KaijuAgent"/> this is assigned to.</param>
        /// <param name="target">The <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components">component</see> to move in relation to.</param>
        /// <param name="distance">The distance to consider this move done.</param>
        /// <param name="filter">Filter for the navigation calculations.</param>
        /// <param name="autoCalculateDistance">The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.</param>
        /// <param name="collisionMask">The collision mask for string-pulling line-of-sight checks.</param>
        /// <param name="triggers">How line-of-sight checks should handle triggers.</param>
        /// <param name="weight">The weight of this <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.</param>
        public void Initialize([NotNull] KaijuAgent agent, [NotNull] GameObject target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = DefaultAutoCalculateDistance, int collisionMask = KaijuMovementConfiguration.DefaultMask, QueryTriggerInteraction triggers = QueryTriggerInteraction.UseGlobal, float weight = DefaultWeight)
        {
            AutoCalculateDistance = autoCalculateDistance;
            Distance = distance;
            Filter = filter;
            Initialize(agent, weight);
            TargetGameObject = target;
        }
        
        /// <summary>
        /// Calculate the path to the target.
        /// </summary>
        public void CalculatePath()
        {
            // Nothing to do if no <see cref="KaijuSolutions.Agents.KaijuAgent"/> of target.
            if (!Agent || (!_vector3.HasValue && !_transform))
            {
                return;
            }
            
            // Update the previous position for future automatic updates.
            Previous3 = Target3;
            
            if (_surfaceTarget && Agent is KaijuNavigationAgent surface)
            {
                _path.Clear();
                HasCompleteSurfaceRoute = false;
                _lastSteeringTarget = null;
                var nav = surface.Nav;
                if (nav && nav.isOnNavMesh)
                {
                    var filter = _filter ?? new NavMeshQueryFilter { agentTypeID = nav.agentTypeID, areaMask = Mask & nav.areaMask };
                    _surfacePath ??= new NavMeshPath();
                    var costSource = !_filter.HasValue && filter.areaMask == nav.areaMask ? nav : null;
                    if (filter.agentTypeID == nav.agentTypeID &&
                        surface.SurfacePosition.TryFindSurfacePath(Target3, filter, surface.surfaceSnapDistance, _surfacePath,
                            ref _surfaceCorners, out int count, out _, out _surfaceGoal, costSource) &&
                        surface.StartRoute(this, _surfacePath))
                    {
                        for (int i = 0; i < count; i++) _path.Add(_surfaceCorners[i]);
                        HasCompleteSurfaceRoute = true;
                    }
                }
                if (!HasCompleteSurfaceRoute) surface.EndRoute(this);
                return;
            }
            // Get the path.
            if (_filter.HasValue)
                Agent.Position3.FindPath(Target3, _path, _filter.Value, Agent.GetRadius(), CollisionMask, Triggers);
            else
                Agent.Position3.FindPath(Target3, _path, Mask, Agent.GetRadius(), CollisionMask, Triggers);
        }
        
        /// <summary>
        /// Perform any needed reset operations.
        /// </summary>
        protected override void Reset()
        {
            if (Agent is KaijuNavigationAgent surface) surface.EndRoute(this);
            HasCompleteSurfaceRoute = false;
            _surfaceTarget = false;
            base.Reset();
            _path.Clear();
            _autoCalculateDistance = null;
            Previous3 = Vector3.zero;
            _mask = null;
            _filter = null;
            CollisionMask = KaijuMovementConfiguration.DefaultMask;
            Triggers = QueryTriggerInteraction.UseGlobal;
        }
        
        /// <summary>
        /// Determine if the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> is done or not.
        /// </summary>
        /// <returns>If the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/> is done or not.</returns>
        public override bool Done()
        {
            if (base.Done() || (!_transform && _vector3 == null)) return true;
            if (_surfaceTarget && Agent is KaijuNavigationAgent surface)
            {
                if (!HasCompleteSurfaceRoute || !surface.Nav.isOnNavMesh || surface.Nav.isOnOffMeshLink) return false;
                if (_autoCalculateDistance.HasValue && (Target3 - Previous3).sqrMagnitude > _autoCalculateDistance.Value * _autoCalculateDistance.Value) return false;
                float tolerance = Mathf.Max(0.02f, _distance);
                return (surface.SurfacePosition - _surfaceGoal).sqrMagnitude <= tolerance * tolerance &&
                       (!surface.Nav.hasPath || surface.Nav.remainingDistance <= tolerance);
            }
            return Agent.Position.Within(Target, _distance);
        }
        
        /// <summary>
        /// Get the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// </summary>
        /// <param name="position">The position of the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement.Agent"/>.</param>
        /// <param name="delta">The time step.</param>
        /// <returns>The calculated move vector.</returns>
        public override Vector2 Move(Vector2 position, float delta)
        {
            // Recalculate the path if we should.
            if (_autoCalculateDistance.HasValue && (_autoCalculateDistance.Value <= 0 || Target3.Beyond3(Previous3, _autoCalculateDistance.Value)))
            {
                CalculatePath();
            }
            
            if (_surfaceTarget && Agent is KaijuNavigationAgent surface)
            {
                if (!HasCompleteSurfaceRoute || !ReferenceEquals(surface.SurfaceRoute, this) || !surface.Nav.isOnNavMesh)
                    return Vector2.zero;
                // Keep the public list aligned with Unity's next corner, including after crossing links.
                Vector3 next = surface.Nav.steeringTarget;
                if (_path.Count > 1 && _lastSteeringTarget != next)
                {
                    _lastSteeringTarget = next;
                    int index = _path.IndexOf(next);
                    if (index > 0) _path.RemoveRange(0, index);
                }
                return surface.Nav.velocity.Flatten();
            }

            // Unity's pathfinding calculates along all three axes, so use that to determine if a point has been reached.
            Vector3 positions3 = Agent.Position3;
            
            // Remove reached positions.
            for (int i = 0; i < _path.Count; i++)
            {
                // If this position has been reached, remove it.
                if (!positions3.Within3(_path[i], _distance))
                {
                    // Otherwise, seek towards the next position in the path.
                    return position.Seek(_path[i], Agent.MoveSpeed);
                }
                
                _path.RemoveAt(i--);
            }
            
            // Lastly, seek towards the final target.
            return position.Seek(Target, Agent.MoveSpeed);
        }
#if UNITY_EDITOR
        /// <summary>
        /// Get the color for visualizations.
        /// </summary>
        /// <returns>The color for visualizations</returns>
        protected override Color EditorVisualizationColor() => KaijuMovementManager.EditorPathFollowColor;
        
        /// <summary>
        /// Render the visualization of the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement"/>.
        /// <param name="position">The position of the <see cref="KaijuSolutions.Agents.Movement.KaijuMovement.Agent"/>.</param>
        /// </summary>
        protected override void EditorRenderVisualizations(Vector3 position)
        {
            // If no path, render straight to the target.
            if (_path.Count < 1)
            {
                Handles.DrawLine(position, Previous3);
            }
            else
            {
                // Otherwise, render the entire path.
                Handles.DrawLine(position, _path[0]);
                for (int i = 0; i < _path.Count - 1; i++)
                {
                    Handles.DrawLine(_path[i], _path[i + 1]);
                }
                
                Handles.DrawLine(_path[^1], Previous3);
            }
            
            // Show the offset from the actual target to the current position.
            Vector3 t = Target3;
            if (t != Previous3)
            {
                Handles.DrawLine(Previous3, t);
            }
            
            // Draw the auto calculate distance.
            if (_autoCalculateDistance.HasValue)
            {
                Handles.DrawWireDisc(Previous3, Vector3.up, _autoCalculateDistance.Value, 0);
            }
        }
#endif
        /// <summary>
        /// Get a description of the object.
        /// </summary>
        /// <returns>A description of the object.</returns>
        public override string ToString()
        {
            return $"Kaiju Path Follow Movement - Agent: {(Agent ? Agent : "None")} - Target: {Target.ToString()} - Distance: {Distance} - Current Distance: {CurrentDistance} - Path Distance: {PathDistance} - Weight: {Weight} - {(Done() ? "Done" : "Executing")}";
        }
        
        /// <summary>
        /// Implicit conversion to a nullable <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2">Vector2</see> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target.</returns>
        public static implicit operator Vector2?([NotNull] KaijuPathFollowMovement t) => t.Target;
        
        /// <summary>
        /// Implicit conversion to a <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2">Vector2</see> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target.</returns>
        public static implicit operator Vector2([NotNull] KaijuPathFollowMovement t) => t.Target;
        
        /// <summary>
        /// Implicit conversion to a nullable <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3">Vector3</see> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target.</returns>
        public static implicit operator Vector3?([NotNull] KaijuPathFollowMovement t) => t.Target3;
        
        /// <summary>
        /// Implicit conversion to a <see href="https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3">Vector3</see> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target.</returns>
        public static implicit operator Vector3([NotNull] KaijuPathFollowMovement t) => t.Target3;
        
        /// <summary>
        /// Implicit conversion to a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform">transform</see>.</returns>
        public static implicit operator Transform([NotNull] KaijuPathFollowMovement t) => t.TargetTransform;
        
        /// <summary>
        /// Implicit conversion to a <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target <see href="https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object">GameObject</see>.</returns>
        public static implicit operator GameObject([NotNull] KaijuPathFollowMovement t) => t.TargetGameObject;
        
        /// <summary>
        /// Implicit conversion to a <see cref="KaijuSolutions.Agents.KaijuAgent"/> from the target.
        /// </summary>
        /// <param name="t">The target movement.</param>
        /// <returns>The target <see cref="KaijuSolutions.Agents.KaijuAgent"/> from the target.</returns>
        public static implicit operator KaijuAgent([NotNull] KaijuPathFollowMovement t) => t.TargetAgent;
    }
}
