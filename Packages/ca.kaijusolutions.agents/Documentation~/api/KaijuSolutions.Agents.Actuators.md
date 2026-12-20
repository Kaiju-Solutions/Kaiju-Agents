<a id="KaijuSolutions_Agents_Actuators"></a>

# Namespace KaijuSolutions.Agents.Actuators

Actuators for use with Kaiju Agents.

<a id="classes"></a>

### Classes

#### [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator")

Base actuator class.

#### [KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator")

Base [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") for attacking other objects. This will perform a raycast in the direction of its forward.

#### [KaijuEverythingAttackActuator](KaijuSolutions.Agents.Actuators.KaijuEverythingAttackActuator.md "KaijuEverythingAttackActuator")

[KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator") based on [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transforms"), allowing it to attack anything. You can optionally filter objects by name to limit what is returned. As [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transforms") are directly returned by hits in the underlying class, this is actually quite efficient than compared to making a custom version to get a specific component type.

<a id="structs"></a>

### Structs

#### [KaijuActuation](KaijuSolutions.Agents.Actuators.KaijuActuation.md "KaijuActuation")

Write Requested to begin or stop an actuator. Running and Result report its last step.

<a id="enums"></a>

### Enums

#### [KaijuActuatorState](KaijuSolutions.Agents.Actuators.KaijuActuatorState.md "KaijuActuatorState")

The result of running an actuator.