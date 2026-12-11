<a id="KaijuSolutions_Agents_Learning"></a>

# Namespace KaijuSolutions.Agents.Learning

Integration for [Unity ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "Unity ML-Agents").

<a id="classes"></a>

### Classes

#### [KaijuGraphPolicy](KaijuSolutions.Agents.Learning.KaijuGraphPolicy.md "KaijuGraphPolicy")

Registers the attached ML agent as a graph action. Existing DecisionRequesters retain their schedule.

#### [KaijuLearningActuator](KaijuSolutions.Agents.Learning.KaijuLearningActuator.md "KaijuLearningActuator")

Have any generic [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") work with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents"). This has three discrete actions, being to do nothing, run the [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"), or cancel running it. These actions are masked accordingly. This has no [Heuristic(in ActionBuffers)](KaijuSolutions.Agents.Learning.KaijuLearningActuator.md#KaijuSolutions_Agents_Learning_KaijuLearningActuator_Heuristic_ActionBuffers__ "KaijuLearningActuator.Heuristic(in ActionBuffers);") implementation, and you will need to extend this class and override for your use case.

#### [KaijuLearningActuatorBase](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md "KaijuLearningActuatorBase")

Base class for integrating all actuators with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

#### [KaijuLearningAgentActuator](KaijuSolutions.Agents.Learning.KaijuLearningAgentActuator.md "KaijuLearningAgentActuator")

Actuator for controlling an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

#### [KaijuLearningAgentSensor](KaijuSolutions.Agents.Learning.KaijuLearningAgentSensor.md "KaijuLearningAgentSensor")

Sensor for getting information from an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

#### [KaijuLearningAttackActuator](KaijuSolutions.Agents.Learning.KaijuLearningAttackActuator.md "KaijuLearningAttackActuator")

Use [KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator")s with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents"). This has three discrete actions, being to do nothing, run the [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"), or cancel running it. These actions are masked accordingly. Compared to the [KaijuLearningActuator](KaijuSolutions.Agents.Learning.KaijuLearningActuator.md "KaijuLearningActuator"), this takes into account the [KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator") being on cooldown when masking actions. This has no [Heuristic(in ActionBuffers)](KaijuSolutions.Agents.Learning.KaijuLearningAttackActuator.md#KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_Heuristic_ActionBuffers__ "KaijuLearningAttackActuator.Heuristic(in ActionBuffers);") implementation, and you will need to extend this class and override for your use case.

#### [KaijuLearningCastSensor](KaijuSolutions.Agents.Learning.KaijuLearningCastSensor.md "KaijuLearningCastSensor")

Integrate [KaijuCastSensor](KaijuSolutions.Agents.Sensors.KaijuCastSensor.md "KaijuCastSensor")s with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents"). This normalizes all rays from zero to one.

#### [KaijuLearningControlActuator](KaijuSolutions.Agents.Learning.KaijuLearningControlActuator.md "KaijuLearningControlActuator")

Controls a Kaiju agent with continuous ML-Agents actions for X and Z. Enable Include Climb to append a Y action for flight.

#### [KaijuLearningRotationSensor](KaijuSolutions.Agents.Learning.KaijuLearningRotationSensor.md "KaijuLearningRotationSensor")

Sensor for getting the [OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY") of an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents") normalized between zero and one.

#### [KaijuLearningSensor](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md "KaijuLearningSensor")

Base class for integrating all sensors with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

#### [KaijuLearningSpinActuator](KaijuSolutions.Agents.Learning.KaijuLearningSpinActuator.md "KaijuLearningSpinActuator")

Actuator for controlling the rotation of an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") via the [Spin](KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_Spin "KaijuAgent.Spin") property for [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents"). This has one continuous action which is assigned to the [Spin](KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_Spin "KaijuAgent.Spin") property. This has no [Heuristic(in ActionBuffers)](KaijuSolutions.Agents.Learning.KaijuLearningSpinActuator.md#KaijuSolutions_Agents_Learning_KaijuLearningSpinActuator_Heuristic_ActionBuffers__ "KaijuLearningSpinActuator.Heuristic(in ActionBuffers);") implementation, and you will need to extend this class and override for your use case.

#### [KaijuLearningVelocitySensor](KaijuSolutions.Agents.Learning.KaijuLearningVelocitySensor.md "KaijuLearningVelocitySensor")

Sensor for getting the normalized [Velocity](KaijuSolutions.Agents.KaijuAgent.md#KaijuSolutions_Agents_KaijuAgent_Velocity "KaijuAgent.Velocity") of an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

#### [KaijuLearningVisionSensor](KaijuSolutions.Agents.Learning.KaijuLearningVisionSensor.md "KaijuLearningVisionSensor")

Integrate [KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>")s with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents"). All positions are normalized from negative one to positive one based on detection distance.