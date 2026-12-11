<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator"></a>

# Class KaijuLearningAttackActuator

Use [KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator")s with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents"). This has three discrete actions, being to do nothing, run the [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"), or cancel running it. These actions are masked accordingly. Compared to the [KaijuLearningActuator](KaijuSolutions.Agents.Learning.KaijuLearningActuator.md "KaijuLearningActuator"), this takes into account the [KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator") being on cooldown when masking actions. This has no [Heuristic(in ActionBuffers)](KaijuSolutions.Agents.Learning.KaijuLearningAttackActuator.md#KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_Heuristic_ActionBuffers__ "KaijuLearningAttackActuator.Heuristic(in ActionBuffers);") implementation, and you will need to extend this class and override for your use case.

##### Inheritance

System.Object

[KaijuLearningActuatorBase](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md "KaijuLearningActuatorBase")

KaijuLearningAttackActuator

##### Inherited Members

[KaijuLearningActuatorBase.ResetData()](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md#KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_ResetData "KaijuLearningActuatorBase.ResetData();")

[KaijuLearningActuatorBase.CreateActuators()](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md#KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_CreateActuators "KaijuLearningActuatorBase.CreateActuators();")

[KaijuLearningActuatorBase.Name](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md#KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_Name "KaijuLearningActuatorBase.Name")

###### **Namespace**: [KaijuSolutions.Agents.Learning](KaijuSolutions.Agents.Learning.md "KaijuSolutions.Agents.Learning")

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_syntax"></a>

##### Syntax

```csharp
public class KaijuLearningAttackActuator : KaijuLearningActuatorBase
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_ActionSpec_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_ActionSpec"></a>

#### ActionSpec

The specification of the possible actions for this actuator component. This must produce the same results as the corresponding IActuator's ActionSpec.

##### Declaration

```csharp
public override ActionSpec ActionSpec { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| ActionSpec |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_Heuristic_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_Heuristic_ActionBuffers__"></a>

#### Heuristic(in ActionBuffers)

Method called on objects which are expected to fill out the `actionBuffersOut` data structure. Object that implement this interface should be careful to be consistent in the placement of their actions in the `actionBuffersOut` data structure.

##### Declaration

```csharp
public override void Heuristic(in ActionBuffers actionBuffersOut)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| ActionBuffers | actionBuffersOut | The action buffers data structure to be filled by the object implementing this interface. |

##### Overrides

[KaijuLearningActuatorBase.Heuristic(in ActionBuffers)](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md#KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_Heuristic_ActionBuffers__ "KaijuLearningActuatorBase.Heuristic(in ActionBuffers);")

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_OnActionReceived_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_OnActionReceived_ActionBuffers_"></a>

#### OnActionReceived(ActionBuffers)

Method called in order to allow object to execute actions based on the `actionBuffers` contents. The structure of the contents in the `actionBuffers` are defined by the action spec.

##### Declaration

```csharp
public override void OnActionReceived(ActionBuffers actionBuffers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| ActionBuffers | actionBuffers | The data structure containing the action buffers for this object. |

##### Overrides

[KaijuLearningActuatorBase.OnActionReceived(ActionBuffers)](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md#KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_OnActionReceived_ActionBuffers_ "KaijuLearningActuatorBase.OnActionReceived(ActionBuffers);")

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_WriteDiscreteActionMask_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAttackActuator_WriteDiscreteActionMask_IDiscreteActionMask_"></a>

#### WriteDiscreteActionMask(IDiscreteActionMask)

Implement to modify the masks for discrete actions. When using discrete actions, the agent will not perform the masked action.

##### Declaration

```csharp
public override void WriteDiscreteActionMask(IDiscreteActionMask actionMask)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| IDiscreteActionMask | actionMask | The action mask for the agent. |

##### Overrides

[KaijuLearningActuatorBase.WriteDiscreteActionMask(IDiscreteActionMask)](KaijuSolutions.Agents.Learning.KaijuLearningActuatorBase.md#KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_WriteDiscreteActionMask_IDiscreteActionMask_ "KaijuLearningActuatorBase.WriteDiscreteActionMask(IDiscreteActionMask);")