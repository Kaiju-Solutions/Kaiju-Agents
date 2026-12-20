<a id="KaijuSolutions_Agents_KaijuController"></a>

# Class KaijuController

Base class to inherit for easy interaction with a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). Simply override the methods you need to use callbacks without needing to worry about binding. If you override either [OnEnable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/onenable "OnEnable") or [OnDisable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/ondisable "OnDisable"), you must call their respective base methods for binding and cleanup.

##### Inheritance

System.Object

[KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")

KaijuController

[Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")

[TrooperController](KaijuSolutions.Agents.Exercises.CTF.TrooperController.md "TrooperController")

[Microbe](KaijuSolutions.Agents.Exercises.Microbes.Microbe.md "Microbe")

[MicrobeController](KaijuSolutions.Agents.Exercises.Microbes.MicrobeController.md "MicrobeController")

[BoxDestroyerController](KaijuSolutions.Agents.Samples.BoxDestroyer.BoxDestroyerController.md "BoxDestroyerController")

[KeyboardController](KaijuSolutions.Agents.Samples.Keyboard.KeyboardController.md "KeyboardController")

##### Inherited Members

[KaijuBehaviour.OnPreSetPosition](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetPosition "KaijuBehaviour.OnPreSetPosition")

[KaijuBehaviour.OnPreSetPositionGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetPositionGlobal "KaijuBehaviour.OnPreSetPositionGlobal")

[KaijuBehaviour.OnSetPosition](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetPosition "KaijuBehaviour.OnSetPosition")

[KaijuBehaviour.OnSetPositionGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetPositionGlobal "KaijuBehaviour.OnSetPositionGlobal")

[KaijuBehaviour.OnPreSetOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetOrientation "KaijuBehaviour.OnPreSetOrientation")

[KaijuBehaviour.OnPreSetOrientationGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetOrientationGlobal "KaijuBehaviour.OnPreSetOrientationGlobal")

[KaijuBehaviour.OnSetOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetOrientation "KaijuBehaviour.OnSetOrientation")

[KaijuBehaviour.OnSetOrientationGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetOrientationGlobal "KaijuBehaviour.OnSetOrientationGlobal")

[KaijuBehaviour.OnPreSetScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetScale "KaijuBehaviour.OnPreSetScale")

[KaijuBehaviour.OnPreSetScaleGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetScaleGlobal "KaijuBehaviour.OnPreSetScaleGlobal")

[KaijuBehaviour.OnSetScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetScale "KaijuBehaviour.OnSetScale")

[KaijuBehaviour.OnSetScaleGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetScaleGlobal "KaijuBehaviour.OnSetScaleGlobal")

[KaijuBehaviour.Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position")

[KaijuBehaviour.Position3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position3 "KaijuBehaviour.Position3")

[KaijuBehaviour.LocalPosition](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalPosition "KaijuBehaviour.LocalPosition")

[KaijuBehaviour.LocalPosition3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalPosition3 "KaijuBehaviour.LocalPosition3")

[KaijuBehaviour.X](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_X "KaijuBehaviour.X")

[KaijuBehaviour.LocalX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalX "KaijuBehaviour.LocalX")

[KaijuBehaviour.Y](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Y "KaijuBehaviour.Y")

[KaijuBehaviour.LocalY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalY "KaijuBehaviour.LocalY")

[KaijuBehaviour.Z](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Z "KaijuBehaviour.Z")

[KaijuBehaviour.LocalZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalZ "KaijuBehaviour.LocalZ")

[KaijuBehaviour.Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation")

[KaijuBehaviour.LocalOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientation "KaijuBehaviour.LocalOrientation")

[KaijuBehaviour.OrientationAngles](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationAngles "KaijuBehaviour.OrientationAngles")

[KaijuBehaviour.LocalOrientationAngles](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationAngles "KaijuBehaviour.LocalOrientationAngles")

[KaijuBehaviour.OrientationQuaternion](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternion "KaijuBehaviour.OrientationQuaternion")

[KaijuBehaviour.LocalOrientationQuaternion](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternion "KaijuBehaviour.LocalOrientationQuaternion")

[KaijuBehaviour.OrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationX "KaijuBehaviour.OrientationX")

[KaijuBehaviour.LocalOrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationX "KaijuBehaviour.LocalOrientationX")

[KaijuBehaviour.OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY")

[KaijuBehaviour.LocalOrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY "KaijuBehaviour.LocalOrientationY")

[KaijuBehaviour.OrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationZ "KaijuBehaviour.OrientationZ")

[KaijuBehaviour.LocalOrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationZ "KaijuBehaviour.LocalOrientationZ")

[KaijuBehaviour.OrientationQuaternionX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionX "KaijuBehaviour.OrientationQuaternionX")

[KaijuBehaviour.LocalOrientationQuaternionX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionX "KaijuBehaviour.LocalOrientationQuaternionX")

[KaijuBehaviour.OrientationQuaternionY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionY "KaijuBehaviour.OrientationQuaternionY")

[KaijuBehaviour.LocalOrientationQuaternionY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionY "KaijuBehaviour.LocalOrientationQuaternionY")

[KaijuBehaviour.OrientationQuaternionZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionZ "KaijuBehaviour.OrientationQuaternionZ")

[KaijuBehaviour.LocalOrientationQuaternionZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionZ "KaijuBehaviour.LocalOrientationQuaternionZ")

[KaijuBehaviour.OrientationQuaternionW](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionW "KaijuBehaviour.OrientationQuaternionW")

[KaijuBehaviour.LocalOrientationQuaternionW](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionW "KaijuBehaviour.LocalOrientationQuaternionW")

[KaijuBehaviour.LocalScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScale "KaijuBehaviour.LocalScale")

[KaijuBehaviour.LocalScaleX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScaleX "KaijuBehaviour.LocalScaleX")

[KaijuBehaviour.LocalScaleY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScaleY "KaijuBehaviour.LocalScaleY")

[KaijuBehaviour.LocalScaleZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScaleZ "KaijuBehaviour.LocalScaleZ")

[KaijuBehaviour.GlobalScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScale "KaijuBehaviour.GlobalScale")

[KaijuBehaviour.GlobalScaleX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleX "KaijuBehaviour.GlobalScaleX")

[KaijuBehaviour.GlobalScaleY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleY "KaijuBehaviour.GlobalScaleY")

[KaijuBehaviour.GlobalScaleZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleZ "KaijuBehaviour.GlobalScaleZ")

[KaijuBehaviour.LocalToWorld](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalToWorld "KaijuBehaviour.LocalToWorld")

[KaijuBehaviour.WorldToLocal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_WorldToLocal "KaijuBehaviour.WorldToLocal")

[KaijuBehaviour.Forward](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Forward "KaijuBehaviour.Forward")

[KaijuBehaviour.Forward3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Forward3 "KaijuBehaviour.Forward3")

[KaijuBehaviour.Backwards](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Backwards "KaijuBehaviour.Backwards")

[KaijuBehaviour.Up](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Up "KaijuBehaviour.Up")

[KaijuBehaviour.Down](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Down "KaijuBehaviour.Down")

[KaijuBehaviour.Right](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Right "KaijuBehaviour.Right")

[KaijuBehaviour.Left](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Left "KaijuBehaviour.Left")

[KaijuBehaviour.Parent](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Parent "KaijuBehaviour.Parent")

[KaijuBehaviour.Root](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Root "KaijuBehaviour.Root")

[KaijuBehaviour.ChildCount](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ChildCount "KaijuBehaviour.ChildCount")

[KaijuBehaviour.HasChanged](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_HasChanged "KaijuBehaviour.HasChanged")

[KaijuBehaviour.HierarchyCount](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_HierarchyCount "KaijuBehaviour.HierarchyCount")

[KaijuBehaviour.HierarchyCapacity](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_HierarchyCapacity "KaijuBehaviour.HierarchyCapacity")

[KaijuBehaviour.Layer](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Layer "KaijuBehaviour.Layer")

[KaijuBehaviour.ComponentCount](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ComponentCount "KaijuBehaviour.ComponentCount")

[KaijuBehaviour.ActiveInHierarchy](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ActiveInHierarchy "KaijuBehaviour.ActiveInHierarchy")

[KaijuBehaviour.ActiveSelf](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ActiveSelf "KaijuBehaviour.ActiveSelf")

[KaijuBehaviour.IsStatic](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_IsStatic "KaijuBehaviour.IsStatic")

[KaijuBehaviour.Scene](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Scene "KaijuBehaviour.Scene")

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuController_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuController : KaijuBehaviour
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_KaijuController_Agent_"></a>

<a id="KaijuSolutions_Agents_KaijuController_Agent"></a>

#### Agent

The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is listening to.

##### Declaration

```csharp
public KaijuAgent Agent { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorDisabled_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorDisabled_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorDisabled(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has been disabled.

##### Declaration

```csharp
protected virtual void OnActuatorDisabled(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorDone_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorDone_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorDone(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has successfully fully completed its action.

##### Declaration

```csharp
protected virtual void OnActuatorDone(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorEnabled_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorEnabled_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorEnabled(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has been enabled.

##### Declaration

```csharp
protected virtual void OnActuatorEnabled(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorExecuting_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorExecuting_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorExecuting(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") is continuing to execute.

##### Declaration

```csharp
protected virtual void OnActuatorExecuting(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorFailed_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorFailed_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorFailed(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has failed its execution.

##### Declaration

```csharp
protected virtual void OnActuatorFailed(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorInterrupted_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorInterrupted_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorInterrupted(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has been interrupted during its execution, cancelling the execution.

##### Declaration

```csharp
protected virtual void OnActuatorInterrupted(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorStarted_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnActuatorStarted_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorStarted(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has started to execute.

##### Declaration

```csharp
protected virtual void OnActuatorStarted(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuController_OnAgentPreSetOrientation_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAgentPreSetOrientation"></a>

#### OnAgentPreSetOrientation()

Callback for before the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s orientation has been set.

##### Declaration

```csharp
protected virtual void OnAgentPreSetOrientation()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAgentPreSetPosition_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAgentPreSetPosition"></a>

#### OnAgentPreSetPosition()

Callback for before the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position has been set.

##### Declaration

```csharp
protected virtual void OnAgentPreSetPosition()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAgentPreSetScale_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAgentPreSetScale"></a>

#### OnAgentPreSetScale()

Callback for before the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s scale has been set.

##### Declaration

```csharp
protected virtual void OnAgentPreSetScale()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAgentSetOrientation_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAgentSetOrientation"></a>

#### OnAgentSetOrientation()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s orientation has been set.

##### Declaration

```csharp
protected virtual void OnAgentSetOrientation()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAgentSetPosition_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAgentSetPosition"></a>

#### OnAgentSetPosition()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position has been set.

##### Declaration

```csharp
protected virtual void OnAgentSetPosition()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAgentSetScale_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAgentSetScale"></a>

#### OnAgentSetScale()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s scale has been set.

##### Declaration

```csharp
protected virtual void OnAgentSetScale()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAutomaticSense_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAutomaticSense"></a>

#### OnAutomaticSense()

Callback for when all automatic [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor")s have finished being executed.

##### Declaration

```csharp
protected virtual void OnAutomaticSense()
```

<a id="KaijuSolutions_Agents_KaijuController_OnAutoRotate_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnAutoRotate"></a>

#### OnAutoRotate()

Autorotation changed callback for the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
protected virtual void OnAutoRotate()
```

<a id="KaijuSolutions_Agents_KaijuController_OnDestroyed_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnDestroyed"></a>

#### OnDestroyed()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") has finishing becoming destroyed.

##### Declaration

```csharp
protected virtual void OnDestroyed()
```

<a id="KaijuSolutions_Agents_KaijuController_OnDisabled_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnDisabled"></a>

#### OnDisabled()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") has finishing becoming disabled.

##### Declaration

```csharp
protected virtual void OnDisabled()
```

<a id="KaijuSolutions_Agents_KaijuController_OnEnabled_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnEnabled"></a>

#### OnEnabled()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") has finishing becoming enabled.

##### Declaration

```csharp
protected virtual void OnEnabled()
```

<a id="KaijuSolutions_Agents_KaijuController_OnLookSpeed_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnLookSpeed"></a>

#### OnLookSpeed()

Look speed changed callback for the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
protected virtual void OnLookSpeed()
```

<a id="KaijuSolutions_Agents_KaijuController_OnLookTarget_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnLookTarget"></a>

#### OnLookTarget()

Callback for when the look target has been set for the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
protected virtual void OnLookTarget()
```

<a id="KaijuSolutions_Agents_KaijuController_OnMove_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnMove"></a>

#### OnMove()

Callback for when the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") has moved.

##### Declaration

```csharp
protected virtual void OnMove()
```

<a id="KaijuSolutions_Agents_KaijuController_OnMoveAcceleration_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnMoveAcceleration"></a>

#### OnMoveAcceleration()

Movement acceleration changed callback for the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
protected virtual void OnMoveAcceleration()
```

<a id="KaijuSolutions_Agents_KaijuController_OnMovementPerformed_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnMovementPerformed_KaijuSolutions_Agents_Movement_KaijuMovement_"></a>

#### OnMovementPerformed(KaijuMovement)

Callback for when a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") has been performed.

##### Declaration

```csharp
protected virtual void OnMovementPerformed(KaijuMovement movement)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_KaijuController_OnMovementStarted_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnMovementStarted_KaijuSolutions_Agents_Movement_KaijuMovement_"></a>

#### OnMovementStarted(KaijuMovement)

Callback for when a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") has started.

##### Declaration

```csharp
protected virtual void OnMovementStarted(KaijuMovement movement)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_KaijuController_OnMovementStopped_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnMovementStopped_KaijuSolutions_Agents_Movement_KaijuMovement_"></a>

#### OnMovementStopped(KaijuMovement)

Callback for when a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") has stopped.

##### Declaration

```csharp
protected virtual void OnMovementStopped(KaijuMovement movement)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_KaijuController_OnMoveSpeed_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnMoveSpeed"></a>

#### OnMoveSpeed()

Movement speed changed callback for the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
protected virtual void OnMoveSpeed()
```

<a id="KaijuSolutions_Agents_KaijuController_OnSense_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnSense_KaijuSolutions_Agents_Sensors_KaijuSensor_"></a>

#### OnSense(KaijuSensor)

Callback for when a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") has been run.

##### Declaration

```csharp
protected virtual void OnSense(KaijuSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") | sensor | The [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor"). |

<a id="KaijuSolutions_Agents_KaijuController_OnSensorDisabled_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnSensorDisabled_KaijuSolutions_Agents_Sensors_KaijuSensor_"></a>

#### OnSensorDisabled(KaijuSensor)

Callback for when a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") has been disabled.

##### Declaration

```csharp
protected virtual void OnSensorDisabled(KaijuSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") | sensor | The [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor"). |

<a id="KaijuSolutions_Agents_KaijuController_OnSensorEnabled_"></a>

<a id="KaijuSolutions_Agents_KaijuController_OnSensorEnabled_KaijuSolutions_Agents_Sensors_KaijuSensor_"></a>

#### OnSensorEnabled(KaijuSensor)

Callback for when a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") has been enabled.

##### Declaration

```csharp
protected virtual void OnSensorEnabled(KaijuSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") | sensor | The [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor"). |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_GameObject__KaijuSolutions_Agents_KaijuController"></a>

#### Implicit(GameObject to KaijuController)

Implicit conversion from a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public static implicit operator KaijuController(GameObject o)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | o | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController") | The controller attached to the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") if there was one. |

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_KaijuSolutions_Agents_KaijuAgent__KaijuSolutions_Agents_KaijuController"></a>

#### Implicit(KaijuAgent to KaijuController)

Implicit conversion from a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static implicit operator KaijuController(KaijuAgent a)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | a | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController") | The controller attached to the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") if there was one. |

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_KaijuSolutions_Agents_KaijuController__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuController to KaijuAgent)

Implicit conversion to a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuController c)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController") | c | The [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") attached to the [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController") if there was one. |

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuController_op_Implicit_Transform__KaijuSolutions_Agents_KaijuController"></a>

#### Implicit(Transform to KaijuController)

Implicit conversion from a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

##### Declaration

```csharp
public static implicit operator KaijuController(Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | t | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController") | The controller attached to the [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") if there was one. |