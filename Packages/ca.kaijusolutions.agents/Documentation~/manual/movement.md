# Movement

Movements control how [agents](agents.md "Agents") move through the world. For setting movement behaviours on [agents](agents.md "Agents"), see the [movement section of the agents documentation](agents.md#movement "Agents").

![Movements](../img/movement.png)

## Configuration

A [`KaijuMovementConfiguration` ScriptableObject](../api/KaijuSolutions.Agents.Movement.KaijuMovementConfiguration.md "KaijuMovementConfiguration") can be assigned to an [agent](agents.md "Agents") to control the default parameters of the various movement behaviours. To create a [`KaijuMovementConfiguration`](../api/KaijuSolutions.Agents.Movement.KaijuMovementConfiguration.md "KaijuMovementConfiguration"), right click in the [project window](https://docs.unity.com/en-us/engine/latest/manual/unity-editor/editor-windows-views-reference/project-view "Project Window") and go to "Create > Kaiju Solutions > Agents > Kaiju Movement Configuration" and name the file. Then, assign it to your [agent](agents.md "Agents") in the [inspector](https://docs.unity.com/en-us/engine/latest/manual/unity-editor/editor-windows-views-reference/using-the-inspector "Inspector Window").

## Types

The following movement types are provided with Kaiju Agents. Each has corresponding methods on [agent](agents.md "Agents") to perform the given movement.

### Seek

Move directly towards a target. It is the inverse of [flee](#flee "Flee").

### Pursue

Moves towards a target's calculated future position based on extrapolating where it will be in the future given its current and past position. The movement towards this calculated future position is the same as a [seek](#seek "Seek") movement. It is the inverse of [evade](#evade "Evade").

### Flee

Move directly away from a target. It is the inverse of [seek](#seek "Seek").

### Evade

Moves away from a target's calculated future position based on extrapolating where it will be in the future given its current and past position. The movement away from this calculated future position is the same as a [flee](#flee "Flee") movement. It is the inverse of [pursue](#pursue "Pursue").

### Wander

This will randomly move the agent based on choosing a random point along a circle's circumference which is projected a given distance ahead of it. This movement towards the random point is the same as [seek](#seek "Seek").

### Separation

Separation aims to maintain a radius of space from other [agents](agents.md "Agents"). A position based on all other [agents](agents.md "Agents") currently currently within its separation radius is calculated at which point a weighted [seek](#seek "Seek") is performed to reach it.

### Obstacle Avoidance

Obstacle avoidance casts rays to detect obstacles. If one is detected, the normal of the closest ray is used to calculate a point away from the obstacle for the [agent](agents.md "Agents") to [seek](#seek "Seek") to.

### Path Following

Path following calculates a path towards a target and the performs subsequent [seek](#seek "Seek") movements on each point along the path. This requires navigation data to be baked in the world. To learn more, see the [Unity AI navigation documentation](https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest "AI Navigation").

Path following and the [`FindPath`](../api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.md#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_) extensions use Unity’s [`NavWorld`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unity/ai/navigation/lowlevel/navworld) to locate nearby endpoints on the baked surface. Two points on the same polygon can be joined directly. For longer routes Unity calculates the path corners, including turns and navigation links. Pass a [`NavMeshQueryFilter`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshqueryfilter) to select the baked agent type, allowed areas and traversal costs. Supplying a string-pulling radius also enables the physics line-of-sight shortcut before the mesh query.

### Walking between Floors

Call [`PathFollow(Vector3)`](../api/KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_PathFollow_Vector3_System_Int32_System_Nullable_System_Single__System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Nullable_System_Single__System_Nullable_System_Boolean__) on a [`KaijuNavigationAgent`](../api/KaijuSolutions.Agents.KaijuNavigationAgent.md) for a surface-constrained route. Bake connected walkable surfaces for that agent type. Connect separate floors with a NavMesh link where the agent may actually cross. The component's [`surfaceSnapDistance`](../api/KaijuSolutions.Agents.KaijuNavigationAgent.md#KaijuSolutions_Agents_KaijuNavigationAgent_surfaceSnapDistance) limits the distance between the requested destination and the baked surface. A destination with no complete route leaves the agent waiting. Inspect [`HasCompleteSurfaceRoute`](../api/KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_HasCompleteSurfaceRoute), change the target or call the movement's [`CalculatePath()`](../api/KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CalculatePath) after changing the navigation data.

The native [`NavMeshAgent`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshagent) owns translation and link traversal while following the route. Its auto-traverse setting controls automatic link crossing. Projects with a custom traversal animation can complete the link through Unity's [`NavMeshAgent`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshagent). Give the agent one surface route at a time. The Vector2 path-follow overload keeps planar steering and blending. The general-purpose [`FindPath`](../api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.md#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_) extensions and Transform-agent path movements retain their direct fallback for off-mesh targets.

### Free Flight

Add [`KaijuFreeFlight`](../api/KaijuSolutions.Agents.KaijuFreeFlight.md) to a GameObject with a [`KaijuTransformAgent`](../api/KaijuSolutions.Agents.KaijuTransformAgent.md) or [`KaijuRigidbodyAgent`](../api/KaijuSolutions.Agents.KaijuRigidbodyAgent.md). Use [`agent.Seek(worldPoint)`](../api/KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_Seek_Vector3_System_Nullable_System_Single__System_Nullable_System_Single__System_Nullable_System_Boolean__) for a destination, [`agent.Pursue(target)`](../api/KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_Pursue_) for a moving target, or [`agent.Control3 = Vector3.up`](../api/KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_Control3) for continuous ascent. A Vector2 seek steers horizontally at the current altitude. The XYZ speed limit also applies on diagonals. [`KaijuFreeFlight`](../api/KaijuSolutions.Agents.KaijuFreeFlight.md) keeps automatic facing level unless [`pitchToVelocity`](../api/KaijuSolutions.Agents.KaijuFreeFlight.md#KaijuSolutions_Agents_KaijuFreeFlight_pitchToVelocity) is enabled. It suspends Rigidbody gravity and the vertical position constraint while active.

For a patrol, author world-space waypoints and seek the next when the previous movement finishes. Use [`agent.FreeFlight.HasClearance(destination, radius, obstacles)`](../api/KaijuSolutions.Agents.KaijuFreeFlight.md#KaijuSolutions_Agents_KaijuFreeFlight_HasClearance_Vector3_System_Single_LayerMask_) to test a straight segment against solid colliders. Select obstacle layers that exclude the drone itself. A Transform agent can pass through obstacles if you command it directly. For routes around obstacles, supply safe waypoints. Import **Floors and Flight** in Package Manager for the *Two Storeys* and *Open Air Patrol* scenes. Open either scene and press Play. The scene creates its demonstration geometry on startup. Select the scene root to edit the patrol waypoints.

For an entity-only flyer, use [`LocalTransform`](https://docs.unity3d.com/Packages/com.unity.entities@latest?subfolder=/api/Unity.Transforms.LocalTransform.html) and [`KaijuFlightSteering`](../api/KaijuSolutions.Agents.KaijuFlightSteering.md). Set [`DesiredVelocity`](../api/KaijuSolutions.Agents.KaijuFlightSteering.md#KaijuSolutions_Agents_KaijuFlightSteering_DesiredVelocity) and [`MaxSpeed`](../api/KaijuSolutions.Agents.KaijuFlightSteering.md#KaijuSolutions_Agents_KaijuFlightSteering_MaxSpeed) before the fixed step. Add a [`KaijuFlightInput`](../api/KaijuSolutions.Agents.KaijuFlightInput.md) buffer to blend world-space velocities, seek targets or flee targets. Use one steering component per entity. Planar agents continue using [`KaijuSteering`](../api/KaijuSolutions.Agents.KaijuSteering.md) and [`KaijuMovementInput`](../api/KaijuSolutions.Agents.KaijuMovementInput.md).

Enable [`spatialVision`](../api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_spatialVision) to measure spherical distance and use a 3D view cone on vision sensors. ECS agents can use [`KaijuSphericalRangeSensor`](../api/KaijuSolutions.Agents.KaijuSphericalRangeSensor.md) for spherical detection independently of their movement type. Existing range sensors use XZ. The velocity sensor’s [`includeClimb`](https://github.com/Kaiju-Solutions/Kaiju-Agents/blob/faabce447fedef01946d6b1bf135f86e1111293f/Packages/ca.kaijusolutions.agents/Runtime/Learning/KaijuLearningVelocitySensor.cs#L28) field appends a Y observation and the control actuator’s [`includeClimb`](https://github.com/Kaiju-Solutions/Kaiju-Agents/blob/faabce447fedef01946d6b1bf135f86e1111293f/Packages/ca.kaijusolutions.agents/Runtime/Learning/KaijuLearningControlActuator.cs#L24) field appends a Y action. Choose the corresponding three-channel model before starting training or inference.

## Preferences

To change the colors of movement visualizations, from the top menu, go to `Edit > Project Settings` and select `Kaiju Agents`.

For a strict route query without moving an agent, use the main-thread [`TryFindSurfacePath`](../api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.md#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_TryFindSurfacePath_Vector3_Vector3_NavMeshQueryFilter_System_Single_NavMeshPath_Vector3____System_Int32__KaijuSolutions_Agents_Extensions_KaijuSurfacePathStatus__Vector3__) Vector3 extension. Supply a [`NavMeshQueryFilter`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshqueryfilter), snap distance, reusable [`NavMeshPath`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshpath), and caller-owned corner array by reference. The return value is true only for a complete route. Inspect the status for a partial, invalid, or unmapped result and read only the returned corner count. The general [`FindPath`](../api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.md#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_) helpers retain their direct-steering fallback.
