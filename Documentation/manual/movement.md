# Movement

Movements control how [agents](https://agents.kaijusolutions.ca/manual/agents.html "Agents") move through the world. For setting movement behaviours on [agents](https://agents.kaijusolutions.ca/manual/agents.html "Agents"), see the [movement section of the agents documentation](https://agents.kaijusolutions.ca/manual/agents.html#movement "Agents").

![Movements](https://agents.kaijusolutions.ca/img/movement.png)

## Configuration

A [`KaijuMovementConfiguration` ScriptableObject](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Movement.KaijuMovementConfiguration.html "KaijuMovementConfiguration") can be assigned to an [agent](https://agents.kaijusolutions.ca/manual/agents.html "Agents") to control the default parameters of the various movement behaviours. To create a [`KaijuMovementConfiguration`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Movement.KaijuMovementConfiguration.html "KaijuMovementConfiguration"), right click in the [project window](https://docs.unity.com/en-us/engine/latest/manual/unity-editor/editor-windows-views-reference/project-view "Project Window") and go to "Create > Kaiju Solutions > Agents > Kaiju Movement Configuration" and name the file. Then, assign it to your [agent](https://agents.kaijusolutions.ca/manual/agents.html "Agents") in the [inspector](https://docs.unity.com/en-us/engine/latest/manual/unity-editor/editor-windows-views-reference/using-the-inspector "Inspector Window").

## Types

The following movement types are provided with Kaiju Agents. Each has corresponding methods on [agent](https://agents.kaijusolutions.ca/manual/agents.html "Agents") to perform the given movement.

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

Separation aims to maintain a radius of space from other [agents](https://agents.kaijusolutions.ca/manual/agents.html "Agents"). A position based on all other [agents](https://agents.kaijusolutions.ca/manual/agents.html "Agents") currently currently within its separation radius is calculated at which point a weighted [seek](#seek "Seek") is performed to reach it.

### Obstacle Avoidance

Obstacle avoidance casts rays to detect obstacles. If one is detected, the normal of the closest ray is used to calculate a point away from the obstacle for the [agent](https://agents.kaijusolutions.ca/manual/agents.html "Agents") to [seek](#seek "Seek") to.

### Path Following

Path following calculates a path towards a target and the performs subsequent [seek](#seek "Seek") movements on each point along the path. This requires navigation data to be baked in the world. To learn more, see the [Unity AI navigation documentation](https://docs.unity3d.com/Packages/com.unity.ai.navigation@latest "AI Navigation").

Path following and the [`FindPath`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.html#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_) extensions use Unity’s [`NavWorld`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unity/ai/navigation/lowlevel/navworld) to locate nearby endpoints on the baked surface. Two points on the same polygon can be joined directly. For longer routes Unity calculates the path corners, including turns and navigation links. Pass a [`NavMeshQueryFilter`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshqueryfilter) to select the baked agent type, allowed areas and traversal costs. Supplying a string-pulling radius also enables the physics line-of-sight shortcut before the mesh query.

### Walking between Floors

Call [`PathFollow(Vector3)`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuAgent.html#KaijuSolutions_Agents_KaijuAgent_PathFollow_Vector3_System_Int32_System_Nullable_System_Single__System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Nullable_System_Single__System_Nullable_System_Boolean__) on a [`KaijuNavigationAgent`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuNavigationAgent.html) for a surface-constrained route. Bake connected walkable surfaces for that agent type. Connect separate floors with a NavMesh link where the agent may actually cross. The component's [`surfaceSnapDistance`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuNavigationAgent.html#KaijuSolutions_Agents_KaijuNavigationAgent_surfaceSnapDistance) limits the distance between the requested destination and the baked surface. A destination with no complete route leaves the agent waiting. Inspect [`HasCompleteSurfaceRoute`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.html#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_HasCompleteSurfaceRoute), change the target or call the movement's [`CalculatePath()`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.html#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CalculatePath) after changing the navigation data.

The native [`NavMeshAgent`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshagent) owns translation and link traversal while following the route. Its auto-traverse setting controls automatic link crossing. Projects with a custom traversal animation can complete the link through Unity's [`NavMeshAgent`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshagent). Give the agent one surface route at a time. The Vector2 path-follow overload keeps planar steering and blending. The general-purpose [`FindPath`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.html#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_) extensions and Transform-agent path movements retain their direct fallback for off-mesh targets.

### Free Flight

Add [`KaijuFreeFlight`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFreeFlight.html) to a GameObject with a [`KaijuTransformAgent`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuTransformAgent.html) or [`KaijuRigidbodyAgent`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuRigidbodyAgent.html). Use [`agent.Seek(worldPoint)`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuAgent.html#KaijuSolutions_Agents_KaijuAgent_Seek_Vector3_System_Nullable_System_Single__System_Nullable_System_Single__System_Nullable_System_Boolean__) for a destination, [`agent.Pursue(target)`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuAgent.html#KaijuSolutions_Agents_KaijuAgent_Pursue_) for a moving target, or [`agent.Control3 = Vector3.up`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuAgent.html#KaijuSolutions_Agents_KaijuAgent_Control3) for continuous ascent. A Vector2 seek steers horizontally at the current altitude. The XYZ speed limit also applies on diagonals. [`KaijuFreeFlight`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFreeFlight.html) keeps automatic facing level unless [`pitchToVelocity`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFreeFlight.html#KaijuSolutions_Agents_KaijuFreeFlight_pitchToVelocity) is enabled. It suspends Rigidbody gravity and the vertical position constraint while active.

For a patrol, author world-space waypoints and seek the next when the previous movement finishes. Use [`agent.FreeFlight.HasClearance(destination, radius, obstacles)`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFreeFlight.html#KaijuSolutions_Agents_KaijuFreeFlight_HasClearance_Vector3_System_Single_LayerMask_) to test a straight segment against solid colliders. Select obstacle layers that exclude the drone itself. A Transform agent can pass through obstacles if you command it directly. For routes around obstacles, supply safe waypoints. Import **Floors and Flight** in Package Manager for the *Two Storeys* and *Open Air Patrol* scenes. Open either scene and press Play. The scene creates its demonstration geometry on startup. Select the scene root to edit the patrol waypoints.

For an entity-only flyer, use [`LocalTransform`](https://docs.unity3d.com/Packages/com.unity.entities@latest?subfolder=/api/Unity.Transforms.LocalTransform.html) and [`KaijuFlightSteering`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFlightSteering.html). Set [`DesiredVelocity`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFlightSteering.html#KaijuSolutions_Agents_KaijuFlightSteering_DesiredVelocity) and [`MaxSpeed`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFlightSteering.html#KaijuSolutions_Agents_KaijuFlightSteering_MaxSpeed) before the fixed step. Add a [`KaijuFlightInput`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuFlightInput.html) buffer to blend world-space velocities, seek targets or flee targets. Use one steering component per entity. Planar agents continue using [`KaijuSteering`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuSteering.html) and [`KaijuMovementInput`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuMovementInput.html).

Enable [`spatialVision`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.html#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_spatialVision) to measure spherical distance and use a 3D view cone on vision sensors. ECS agents can use [`KaijuSphericalRangeSensor`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.KaijuSphericalRangeSensor.html) for spherical detection independently of their movement type. Existing range sensors use XZ. The velocity sensor’s [`includeClimb`](https://github.com/Kaiju-Solutions/Kaiju-Agents/blob/faabce447fedef01946d6b1bf135f86e1111293f/Packages/ca.kaijusolutions.agents/Runtime/Learning/KaijuLearningVelocitySensor.cs#L28) field appends a Y observation and the control actuator’s [`includeClimb`](https://github.com/Kaiju-Solutions/Kaiju-Agents/blob/faabce447fedef01946d6b1bf135f86e1111293f/Packages/ca.kaijusolutions.agents/Runtime/Learning/KaijuLearningControlActuator.cs#L24) field appends a Y action. Choose the corresponding three-channel model before starting training or inference.

## Preferences

To change the colors of movement visualizations, from the top menu, go to `Edit > Project Settings` and select `Kaiju Agents`.

For a strict route query without moving an agent, use the main-thread [`TryFindSurfacePath`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.html#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_TryFindSurfacePath_Vector3_Vector3_NavMeshQueryFilter_System_Single_NavMeshPath_Vector3____System_Int32__KaijuSolutions_Agents_Extensions_KaijuSurfacePathStatus__Vector3__) Vector3 extension. Supply a [`NavMeshQueryFilter`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshqueryfilter), snap distance, reusable [`NavMeshPath`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/ai/navmeshpath), and caller-owned corner array by reference. The return value is true only for a complete route. Inspect the status for a partial, invalid, or unmapped result and read only the returned corner count. The general [`FindPath`](https://agents.kaijusolutions.ca/api/KaijuSolutions.Agents.Extensions.KaijuAgentsFindPath.html#KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_) helpers retain their direct-steering fallback.
