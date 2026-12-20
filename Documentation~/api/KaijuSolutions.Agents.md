<a id="KaijuSolutions_Agents"></a>

# Namespace KaijuSolutions.Agents

Core library functionality.

<a id="classes"></a>

### Classes

#### [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")

Base agent class.

#### [KaijuAgents](KaijuSolutions.Agents.KaijuAgents.md "KaijuAgents")

Spawn, pool, and query agents registered with the default simulation world.

#### [KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher")

Helper to allow for matching and comparing objects.

#### [KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher")

Helper to match multiple [KaijuAgentsMatcher](KaijuSolutions.Agents.KaijuAgentsMatcher.md "KaijuAgentsMatcher") instances together which all must succeed.

#### [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")

Base extended [MonoBehaviour](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/fundamental-unity-types/class-mono-behaviour "MonoBehaviour") providing convenient helpers methods, mainly in relation to position and orientation.

#### [KaijuCharacterAgent](KaijuSolutions.Agents.KaijuCharacterAgent.md "KaijuCharacterAgent")

[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") which moves via a [chracter controller](https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/character-control-section "chracter controller").

#### [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController")

Base class to inherit for easy interaction with a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). Simply override the methods you need to use callbacks without needing to worry about binding. If you override either [OnEnable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/onenable "OnEnable") or [OnDisable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/ondisable "OnDisable"), you must call their respective base methods for binding and cleanup.

#### [KaijuDecisionSystem](KaijuSolutions.Agents.KaijuDecisionSystem.md "KaijuDecisionSystem")

#### [KaijuDeveloperUI](KaijuSolutions.Agents.KaijuDeveloperUI.md "KaijuDeveloperUI")

Helpful developer UI. This displays buttons to select cameras on the left side and buttons to select scenes on the right side.

#### [KaijuFixedSimulationSystem](KaijuSolutions.Agents.KaijuFixedSimulationSystem.md "KaijuFixedSimulationSystem")

#### [KaijuFrameSimulationSystem](KaijuSolutions.Agents.KaijuFrameSimulationSystem.md "KaijuFrameSimulationSystem")

#### [KaijuFreeFlight](KaijuSolutions.Agents.KaijuFreeFlight.md "KaijuFreeFlight")

Enables XYZ steering on a Transform or Rigidbody agent.

#### [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController")

Base class to inherit for easy interaction with all [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s in the scene. Simply override the methods you need to use callbacks without needing to worry about binding. If you override either [OnEnable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/onenable "OnEnable") or [OnDisable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/ondisable "OnDisable"), you must call their respective base methods for binding and cleanup.

#### [KaijuNavigationAgent](KaijuSolutions.Agents.KaijuNavigationAgent.md "KaijuNavigationAgent")

[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") which moves via a [navigation mesh agent](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/ai/navmeshagent "navigation mesh agent").

#### [KaijuRadiusAgent](KaijuSolutions.Agents.KaijuRadiusAgent.md "KaijuRadiusAgent")

An [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") type which tries to get its radius from colliders or otherwise manually assigns them.

#### [KaijuRigidbodyAgent](KaijuSolutions.Agents.KaijuRigidbodyAgent.md "KaijuRigidbodyAgent")

[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") which moves via a [rigidbody](https://docs.unity.com/en-us/engine/latest/manual/physics-section/physics-overview/rigidbody "rigidbody").

#### [KaijuTransformAgent](KaijuSolutions.Agents.KaijuTransformAgent.md "KaijuTransformAgent")

[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") which moves via the [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

<a id="structs"></a>

### Structs

#### [KaijuDecision](KaijuSolutions.Agents.KaijuDecision.md "KaijuDecision")

#### [KaijuFlightInput](KaijuSolutions.Agents.KaijuFlightInput.md "KaijuFlightInput")

A weighted velocity or world-space target. An entity target uses its LocalTransform.

#### [KaijuFlightSteering](KaijuSolutions.Agents.KaijuFlightSteering.md "KaijuFlightSteering")

Flight steering in world XYZ coordinates, measured in units per second.

#### [KaijuMovementInput](KaijuSolutions.Agents.KaijuMovementInput.md "KaijuMovementInput")

A weighted velocity or ground-plane target. An entity target uses its LocalTransform.

#### [KaijuRangeSensor](KaijuSolutions.Agents.KaijuRangeSensor.md "KaijuRangeSensor")

Ground-plane range sensor. Reads target transforms before movement each fixed step.

#### [KaijuSphericalRangeSensor](KaijuSolutions.Agents.KaijuSphericalRangeSensor.md "KaijuSphericalRangeSensor")

Spherical range sensor. Reads target transforms before movement each fixed step.

#### [KaijuSteering](KaijuSolutions.Agents.KaijuSteering.md "KaijuSteering")

Planar steering in world XZ coordinates, measured in units per second.

#### [KaijuUtilityScore](KaijuSolutions.Agents.KaijuUtilityScore.md "KaijuUtilityScore")

A candidate action score. Highest score wins, with ties resolved by buffer order.

<a id="enums"></a>

### Enums

#### [KaijuAgentsMatcher.KaijuAgentsMatcherMode](KaijuSolutions.Agents.KaijuAgentsMatcher.KaijuAgentsMatcherMode.md "KaijuAgentsMatcher.KaijuAgentsMatcherMode")

How for matchers to compare.

#### [KaijuAgentType](KaijuSolutions.Agents.KaijuAgentType.md "KaijuAgentType")

The type of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") to spawn.

#### [KaijuSteeringMode](KaijuSolutions.Agents.KaijuSteeringMode.md "KaijuSteeringMode")

<a id="delegates"></a>

### Delegates

#### [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction")

An empty action.

#### [KaijuActuatorAction](KaijuSolutions.Agents.KaijuActuatorAction.md "KaijuActuatorAction")

An action for an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator").

#### [KaijuAgentAction](KaijuSolutions.Agents.KaijuAgentAction.md "KaijuAgentAction")

An action for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

#### [KaijuAgentActuatorAction](KaijuSolutions.Agents.KaijuAgentActuatorAction.md "KaijuAgentActuatorAction")

An action for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") and an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator").

#### [KaijuAgentMovementAction](KaijuSolutions.Agents.KaijuAgentMovementAction.md "KaijuAgentMovementAction")

An action for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") and a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

#### [KaijuAgentSensorAction](KaijuSolutions.Agents.KaijuAgentSensorAction.md "KaijuAgentSensorAction")

An action for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") and a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor").

#### [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction")

An action for a behaviour.

#### [KaijuMovementAction](KaijuSolutions.Agents.KaijuMovementAction.md "KaijuMovementAction")

An action for a movement.

#### [KaijuSensorAction](KaijuSolutions.Agents.KaijuSensorAction.md "KaijuSensorAction")

An action for a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor").