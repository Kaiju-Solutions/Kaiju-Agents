<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase"></a>

# Class KaijuLearningActuatorBase

Base class for integrating all actuators with [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

##### Inheritance

System.Object

KaijuLearningActuatorBase

[KaijuLearningActuator](KaijuSolutions.Agents.Learning.KaijuLearningActuator.md "KaijuLearningActuator")

[KaijuLearningAgentActuator](KaijuSolutions.Agents.Learning.KaijuLearningAgentActuator.md "KaijuLearningAgentActuator")

[KaijuLearningAttackActuator](KaijuSolutions.Agents.Learning.KaijuLearningAttackActuator.md "KaijuLearningAttackActuator")

###### **Namespace**: [KaijuSolutions.Agents.Learning](KaijuSolutions.Agents.Learning.md "KaijuSolutions.Agents.Learning")

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuLearningActuatorBase : ActuatorComponent
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_Name_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_Name"></a>

#### Name

Gets the name of this IActuator which will be used to sort it.

##### Declaration

```csharp
public string Name { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_CreateActuators_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_CreateActuators"></a>

#### CreateActuators()

##### Declaration

```csharp
public override IActuator[] CreateActuators()
```

##### Returns

| Type | Description |
| --- | --- |
| IActuator[] |  |

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_Heuristic_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_Heuristic_ActionBuffers__"></a>

#### Heuristic(in ActionBuffers)

Method called on objects which are expected to fill out the `actionBuffersOut` data structure. Object that implement this interface should be careful to be consistent in the placement of their actions in the `actionBuffersOut` data structure.

##### Declaration

```csharp
public abstract void Heuristic(in ActionBuffers actionBuffersOut)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| ActionBuffers | actionBuffersOut | The action buffers data structure to be filled by the object implementing this interface. |

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_OnActionReceived_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_OnActionReceived_ActionBuffers_"></a>

#### OnActionReceived(ActionBuffers)

Method called in order to allow object to execute actions based on the `actionBuffers` contents. The structure of the contents in the `actionBuffers` are defined by the action spec.

##### Declaration

```csharp
public abstract void OnActionReceived(ActionBuffers actionBuffers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| ActionBuffers | actionBuffers | The data structure containing the action buffers for this object. |

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_ResetData_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_ResetData"></a>

#### ResetData()

Resets the internal state of the actuator. This is called at the end of an Agent's episode. Most implementations can leave this empty.

##### Declaration

```csharp
public virtual void ResetData()
```

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_WriteDiscreteActionMask_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningActuatorBase_WriteDiscreteActionMask_IDiscreteActionMask_"></a>

#### WriteDiscreteActionMask(IDiscreteActionMask)

Implement to modify the masks for discrete actions. When using discrete actions, the agent will not perform the masked action.

##### Declaration

```csharp
public abstract void WriteDiscreteActionMask(IDiscreteActionMask actionMask)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| IDiscreteActionMask | actionMask | The action mask for the agent. |