<a id="KaijuSolutions_Agents_KaijuGlobalController"></a>

# Class KaijuGlobalController

Base class to inherit for easy interaction with all [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s in the scene. Simply override the methods you need to use callbacks without needing to worry about binding. If you override either [OnEnable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/onenable "OnEnable") or [OnDisable](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/monobehaviour/ondisable "OnDisable"), you must call their respective base methods for binding and cleanup.

##### Inheritance

System.Object

[KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")

KaijuGlobalController

[CaptureTheFlagManager](KaijuSolutions.Agents.Exercises.CTF.CaptureTheFlagManager.md "CaptureTheFlagManager")

[KaijuDeveloperUI](KaijuSolutions.Agents.KaijuDeveloperUI.md "KaijuDeveloperUI")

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

<a id="KaijuSolutions_Agents_KaijuGlobalController_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuGlobalController : KaijuBehaviour
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorDisabled_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorDisabled_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorDisabled(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has finishing becoming disabled.

##### Declaration

```csharp
protected virtual void OnActuatorDisabled(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorDone_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorDone_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorDone(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has successfully fully completed its action.

##### Declaration

```csharp
protected virtual void OnActuatorDone(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorEnabled_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorEnabled_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorEnabled(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has finishing becoming enabled.

##### Declaration

```csharp
protected virtual void OnActuatorEnabled(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorExecuting_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorExecuting_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorExecuting(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") is continuing to execute.

##### Declaration

```csharp
protected virtual void OnActuatorExecuting(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorFailed_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorFailed_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorFailed(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has failed its execution.

##### Declaration

```csharp
protected virtual void OnActuatorFailed(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorInterrupted_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorInterrupted_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorInterrupted(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has been interrupted during its execution, cancelling the execution.

##### Declaration

```csharp
protected virtual void OnActuatorInterrupted(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorStarted_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnActuatorStarted_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorStarted(KaijuActuator)

Global callback for when a [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has started to execute.

##### Declaration

```csharp
protected virtual void OnActuatorStarted(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentAutomaticSense_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentAutomaticSense_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentAutomaticSense(KaijuAgent)

Global callback for when all automatic [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor")s have finished being executed for a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
protected virtual void OnAgentAutomaticSense(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentAutoRotate_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentAutoRotate_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentAutoRotate(KaijuAgent)

Global autorotation changed callback for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")

##### Declaration

```csharp
protected virtual void OnAgentAutoRotate(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentDestroyed_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentDestroyed_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentDestroyed(KaijuAgent)

Global callback for when a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") has finishing becoming destroyed.

##### Declaration

```csharp
protected virtual void OnAgentDestroyed(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentDisabled_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentDisabled_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentDisabled(KaijuAgent)

Global callback for when a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") has finishing becoming disabled.

##### Declaration

```csharp
protected virtual void OnAgentDisabled(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentEnabled_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentEnabled_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentEnabled(KaijuAgent)

Global callback for when the a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") has finishing becoming enabled.

##### Declaration

```csharp
protected virtual void OnAgentEnabled(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentLookSpeed_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentLookSpeed_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentLookSpeed(KaijuAgent)

Global look speed changed callback for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")

##### Declaration

```csharp
protected virtual void OnAgentLookSpeed(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentLookTarget_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentLookTarget_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentLookTarget(KaijuAgent)

Global callback for when the look target has been set for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
protected virtual void OnAgentLookTarget(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentMove_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentMove_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentMove(KaijuAgent)

Global callback for when an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") has moved.

##### Declaration

```csharp
protected virtual void OnAgentMove(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentMoveAcceleration_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentMoveAcceleration_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentMoveAcceleration(KaijuAgent)

Global movement acceleration changed callback for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")

##### Declaration

```csharp
protected virtual void OnAgentMoveAcceleration(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentMoveSpeed_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAgentMoveSpeed_KaijuSolutions_Agents_KaijuAgent_"></a>

#### OnAgentMoveSpeed(KaijuAgent)

Global movement speed changed callback for an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")

##### Declaration

```csharp
protected virtual void OnAgentMoveSpeed(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllPreSetOrientation_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllPreSetOrientation_KaijuSolutions_Agents_KaijuBehaviour_"></a>

#### OnAllPreSetOrientation(KaijuBehaviour)

Global callback for before the [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")'s orientation has been set.

##### Declaration

```csharp
protected virtual void OnAllPreSetOrientation(KaijuBehaviour behaviour)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | behaviour | The [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllPreSetPosition_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllPreSetPosition_KaijuSolutions_Agents_KaijuBehaviour_"></a>

#### OnAllPreSetPosition(KaijuBehaviour)

Global callback for before a [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")'s position has been set.

##### Declaration

```csharp
protected virtual void OnAllPreSetPosition(KaijuBehaviour behaviour)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | behaviour | The [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllPreSetScale_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllPreSetScale_KaijuSolutions_Agents_KaijuBehaviour_"></a>

#### OnAllPreSetScale(KaijuBehaviour)

Global callback for before the [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")'s scale has been set.

##### Declaration

```csharp
protected virtual void OnAllPreSetScale(KaijuBehaviour behaviour)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | behaviour | The [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllSetOrientation_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllSetOrientation_KaijuSolutions_Agents_KaijuBehaviour_"></a>

#### OnAllSetOrientation(KaijuBehaviour)

Global callback for when the [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")'s orientation has been set.

##### Declaration

```csharp
protected virtual void OnAllSetOrientation(KaijuBehaviour behaviour)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | behaviour | The [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllSetPosition_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllSetPosition_KaijuSolutions_Agents_KaijuBehaviour_"></a>

#### OnAllSetPosition(KaijuBehaviour)

Global callback for when the [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")'s position has been set.

##### Declaration

```csharp
protected virtual void OnAllSetPosition(KaijuBehaviour behaviour)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | behaviour | The [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllSetScale_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnAllSetScale_KaijuSolutions_Agents_KaijuBehaviour_"></a>

#### OnAllSetScale(KaijuBehaviour)

Global callback for when the [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")'s scale has been set.

##### Declaration

```csharp
protected virtual void OnAllSetScale(KaijuBehaviour behaviour)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | behaviour | The [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnMovementPerformed_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnMovementPerformed_KaijuSolutions_Agents_Movement_KaijuMovement_"></a>

#### OnMovementPerformed(KaijuMovement)

Global callback for a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") being performed.

##### Declaration

```csharp
protected virtual void OnMovementPerformed(KaijuMovement movement)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnMovementStarted_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnMovementStarted_KaijuSolutions_Agents_Movement_KaijuMovement_"></a>

#### OnMovementStarted(KaijuMovement)

Global callback for a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") starting.

##### Declaration

```csharp
protected virtual void OnMovementStarted(KaijuMovement movement)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnMovementStopped_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnMovementStopped_KaijuSolutions_Agents_Movement_KaijuMovement_"></a>

#### OnMovementStopped(KaijuMovement)

Global callback for a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") stopping.

##### Declaration

```csharp
protected virtual void OnMovementStopped(KaijuMovement movement)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnSensorDisabled_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnSensorDisabled_KaijuSolutions_Agents_Sensors_KaijuSensor_"></a>

#### OnSensorDisabled(KaijuSensor)

Global callback for when a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") has been disabled.

##### Declaration

```csharp
protected virtual void OnSensorDisabled(KaijuSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") | sensor | The [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnSensorEnabled_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnSensorEnabled_KaijuSolutions_Agents_Sensors_KaijuSensor_"></a>

#### OnSensorEnabled(KaijuSensor)

Global callback for when a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") has been enabled.

##### Declaration

```csharp
protected virtual void OnSensorEnabled(KaijuSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") | sensor | The [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor"). |

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnSensorSense_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_OnSensorSense_KaijuSolutions_Agents_Sensors_KaijuSensor_"></a>

#### OnSensorSense(KaijuSensor)

Global callback for when a [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") has been run.

##### Declaration

```csharp
protected virtual void OnSensorSense(KaijuSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") | sensor | The [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor"). |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_GameObject__KaijuSolutions_Agents_KaijuGlobalController"></a>

#### Implicit(GameObject to KaijuGlobalController)

Implicit conversion from a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public static implicit operator KaijuGlobalController(GameObject o)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | o | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController") | The global controller attached to the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") if there was one. |

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_KaijuSolutions_Agents_KaijuAgent__KaijuSolutions_Agents_KaijuGlobalController"></a>

#### Implicit(KaijuAgent to KaijuGlobalController)

Implicit conversion from a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static implicit operator KaijuGlobalController(KaijuAgent a)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | a | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController") | The global controller attached to the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") if there was one. |

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_KaijuSolutions_Agents_KaijuGlobalController__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuGlobalController to KaijuAgent)

Implicit conversion to a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuGlobalController c)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController") | c | The [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") attached to the [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController") if there was one. |

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuGlobalController_op_Implicit_Transform__KaijuSolutions_Agents_KaijuGlobalController"></a>

#### Implicit(Transform to KaijuGlobalController)

Implicit conversion from a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

##### Declaration

```csharp
public static implicit operator KaijuGlobalController(Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | t | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController") | The global controller attached to the [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") if there was one. |