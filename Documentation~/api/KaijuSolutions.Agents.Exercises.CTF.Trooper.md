<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper"></a>

# Class Trooper

Troopers who aim to capture the enemy flag and defend their own. They have a [Health](KaijuSolutions.Agents.Exercises.CTF.Trooper.md#KaijuSolutions_Agents_Exercises_CTF_Trooper_Health "Trooper.Health") value and have a blaster to battle the other team with. Walking into either the flag, a [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup") or an [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup") will automatically interact with them.

##### Inheritance

System.Object

[KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")

[KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController")

Trooper

##### Inherited Members

[KaijuController.Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")

[KaijuController.OnAgentPreSetPosition()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAgentPreSetPosition "KaijuController.OnAgentPreSetPosition();")

[KaijuController.OnAgentSetPosition()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAgentSetPosition "KaijuController.OnAgentSetPosition();")

[KaijuController.OnAgentPreSetOrientation()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAgentPreSetOrientation "KaijuController.OnAgentPreSetOrientation();")

[KaijuController.OnAgentSetOrientation()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAgentSetOrientation "KaijuController.OnAgentSetOrientation();")

[KaijuController.OnAgentPreSetScale()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAgentPreSetScale "KaijuController.OnAgentPreSetScale();")

[KaijuController.OnAgentSetScale()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAgentSetScale "KaijuController.OnAgentSetScale();")

[KaijuController.OnMoveSpeed()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnMoveSpeed "KaijuController.OnMoveSpeed();")

[KaijuController.OnMoveAcceleration()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnMoveAcceleration "KaijuController.OnMoveAcceleration();")

[KaijuController.OnLookSpeed()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnLookSpeed "KaijuController.OnLookSpeed();")

[KaijuController.OnAutoRotate()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAutoRotate "KaijuController.OnAutoRotate();")

[KaijuController.OnLookTarget()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnLookTarget "KaijuController.OnLookTarget();")

[KaijuController.OnMove()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnMove "KaijuController.OnMove();")

[KaijuController.OnEnabled()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnEnabled "KaijuController.OnEnabled();")

[KaijuController.OnDisabled()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnDisabled "KaijuController.OnDisabled();")

[KaijuController.OnDestroyed()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnDestroyed "KaijuController.OnDestroyed();")

[KaijuController.OnMovementStarted(KaijuMovement)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnMovementStarted_KaijuSolutions_Agents_Movement_KaijuMovement_ "KaijuController.OnMovementStarted(KaijuMovement);")

[KaijuController.OnMovementStopped(KaijuMovement)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnMovementStopped_KaijuSolutions_Agents_Movement_KaijuMovement_ "KaijuController.OnMovementStopped(KaijuMovement);")

[KaijuController.OnMovementPerformed(KaijuMovement)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnMovementPerformed_KaijuSolutions_Agents_Movement_KaijuMovement_ "KaijuController.OnMovementPerformed(KaijuMovement);")

[KaijuController.OnAutomaticSense()](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnAutomaticSense "KaijuController.OnAutomaticSense();")

[KaijuController.OnSense(KaijuSensor)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnSense_KaijuSolutions_Agents_Sensors_KaijuSensor_ "KaijuController.OnSense(KaijuSensor);")

[KaijuController.OnSensorEnabled(KaijuSensor)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnSensorEnabled_KaijuSolutions_Agents_Sensors_KaijuSensor_ "KaijuController.OnSensorEnabled(KaijuSensor);")

[KaijuController.OnSensorDisabled(KaijuSensor)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnSensorDisabled_KaijuSolutions_Agents_Sensors_KaijuSensor_ "KaijuController.OnSensorDisabled(KaijuSensor);")

[KaijuController.OnActuatorDisabled(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorDisabled_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorDisabled(KaijuActuator);")

[KaijuController.OnActuatorStarted(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorStarted_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorStarted(KaijuActuator);")

[KaijuController.OnActuatorExecuting(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorExecuting_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorExecuting(KaijuActuator);")

[KaijuController.OnActuatorDone(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorDone_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorDone(KaijuActuator);")

[KaijuController.OnActuatorInterrupted(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorInterrupted_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorInterrupted(KaijuActuator);")

[KaijuController.OnActuatorFailed(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorFailed_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorFailed(KaijuActuator);")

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

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_syntax"></a>

##### Syntax

```csharp
public class Trooper : KaijuController
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnTrooperHitGlobal"></a>

#### OnTrooperHitGlobal

Global callback for one agent hitting another.

##### Declaration

```csharp
public static MultiTrooperAction OnTrooperHitGlobal
```

##### Field Value

| Type | Description |
| --- | --- |
| [MultiTrooperAction](KaijuSolutions.Agents.Exercises.CTF.MultiTrooperAction.md "MultiTrooperAction") |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_All_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_All"></a>

#### All

All troopers currently active.

##### Declaration

```csharp
public static IReadOnlyCollection<Trooper> All { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyCollection&lt;[Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")&gt; |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_AllOne_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_AllOne"></a>

#### AllOne

All troopers currently active for team one.

##### Declaration

```csharp
public static IReadOnlyCollection<Trooper> AllOne { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyCollection&lt;[Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")&gt; |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_AllTwo_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_AllTwo"></a>

#### AllTwo

All troopers currently active for team two.

##### Declaration

```csharp
public static IReadOnlyCollection<Trooper> AllTwo { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyCollection&lt;[Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")&gt; |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Ammo_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Ammo"></a>

#### Ammo

The ammo for this [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")'s [BlasterActuator](KaijuSolutions.Agents.Exercises.CTF.BlasterActuator.md "BlasterActuator").

##### Declaration

```csharp
public int Ammo { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_CanAttack_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_CanAttack"></a>

#### CanAttack

If the [BlasterActuator](KaijuSolutions.Agents.Exercises.CTF.BlasterActuator.md "BlasterActuator") has any ammo and is not [OnCooldown](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_OnCooldown "KaijuAttackActuator.OnCooldown").

##### Declaration

```csharp
public bool CanAttack { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceEnemyBase_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceEnemyBase"></a>

#### DistanceEnemyBase

The distance from us to the enemy team's base.

##### Declaration

```csharp
public float DistanceEnemyBase { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceEnemyFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceEnemyFlag"></a>

#### DistanceEnemyFlag

The distance from us to the enemy [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public float DistanceEnemyFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceTeamBase_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceTeamBase"></a>

#### DistanceTeamBase

The distance from us to our team's base.

##### Declaration

```csharp
public float DistanceTeamBase { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceTeamFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_DistanceTeamFlag"></a>

#### DistanceTeamFlag

The distance from us to our [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public float DistanceTeamFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyBase_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyBase"></a>

#### EnemyBase

Get the location of the other team's base.

##### Declaration

```csharp
public Vector2 EnemyBase { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyBase3_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyBase3"></a>

#### EnemyBase3

Get the location of the other team's base.

##### Declaration

```csharp
public Vector3 EnemyBase3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyCarryingFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyCarryingFlag"></a>

#### EnemyCarryingFlag

If someone on the enemy team is carrying our team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public bool EnemyCarryingFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlag"></a>

#### EnemyFlag

Get the enemy team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public Flag EnemyFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlagAtBase_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlagAtBase"></a>

#### EnemyFlagAtBase

If the enemy [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag") is at its base.

##### Declaration

```csharp
public bool EnemyFlagAtBase { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlagPosition_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlagPosition"></a>

#### EnemyFlagPosition

The position of the enemy team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public Vector2 EnemyFlagPosition { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlagPosition3_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_EnemyFlagPosition3"></a>

#### EnemyFlagPosition3

The position of the enemy team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public Vector3 EnemyFlagPosition3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_FlagPosition_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_FlagPosition"></a>

#### FlagPosition

Where to store the flag when picking it up.

##### Declaration

```csharp
public Transform FlagPosition { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_HasAmmo_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_HasAmmo"></a>

#### HasAmmo

If the [BlasterActuator](KaijuSolutions.Agents.Exercises.CTF.BlasterActuator.md "BlasterActuator") has any ammo.

##### Declaration

```csharp
public bool HasAmmo { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_HasFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_HasFlag"></a>

#### HasFlag

If we have the enemy's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public bool HasFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Health_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Health"></a>

#### Health

The current health of this trooper.

##### Declaration

```csharp
public int Health { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OwnBase_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OwnBase"></a>

#### OwnBase

Get the location of this trooper's own base.

##### Declaration

```csharp
public Vector2 OwnBase { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OwnBase3_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OwnBase3"></a>

#### OwnBase3

Get the location of this trooper's own base.

##### Declaration

```csharp
public Vector3 OwnBase3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamCarryingFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamCarryingFlag"></a>

#### TeamCarryingFlag

If someone on our team is carrying the enemy [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public bool TeamCarryingFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlag_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlag"></a>

#### TeamFlag

Get our team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public Flag TeamFlag { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlagAtBase_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlagAtBase"></a>

#### TeamFlagAtBase

If our [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag") is at its base.

##### Declaration

```csharp
public bool TeamFlagAtBase { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlagPosition_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlagPosition"></a>

#### TeamFlagPosition

The position of our team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public Vector2 TeamFlagPosition { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlagPosition3_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamFlagPosition3"></a>

#### TeamFlagPosition3

The position of our team's [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public Vector3 TeamFlagPosition3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamOne_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TeamOne"></a>

#### TeamOne

What team this trooper is on.

##### Declaration

```csharp
public bool TeamOne { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Attack_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Attack"></a>

#### Attack()

Fire the [BlasterActuator](KaijuSolutions.Agents.Exercises.CTF.BlasterActuator.md "BlasterActuator").

##### Declaration

```csharp
public void Attack()
```

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnActuatorEnabled_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnActuatorEnabled_KaijuSolutions_Agents_Actuators_KaijuActuator_"></a>

#### OnActuatorEnabled(KaijuActuator)

Callback for when an [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") has been enabled.

##### Declaration

```csharp
protected override void OnActuatorEnabled(KaijuActuator actuator)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator") | actuator | The [KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator"). |

##### Overrides

[KaijuController.OnActuatorEnabled(KaijuActuator)](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_OnActuatorEnabled_KaijuSolutions_Agents_Actuators_KaijuActuator_ "KaijuController.OnActuatorEnabled(KaijuActuator);")

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Spawn_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_Spawn_KaijuSolutions_Agents_KaijuAgent_KaijuSolutions_Agents_Exercises_CTF_SpawnPoint_"></a>

#### Spawn(KaijuAgent, SpawnPoint)

Spawn a trooper.

##### Declaration

```csharp
public static Trooper Spawn(KaijuAgent trooperPrefab, SpawnPoint spawnPoint)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | trooperPrefab | The trooper prefab to spawn. |
| [SpawnPoint](KaijuSolutions.Agents.Exercises.CTF.SpawnPoint.md "SpawnPoint") | spawnPoint | The [SpawnPoint](KaijuSolutions.Agents.Exercises.CTF.SpawnPoint.md "SpawnPoint") to spawn the trooper at. |

##### Returns

| Type | Description |
| --- | --- |
| [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") | The spawned trooper. |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_StopAttacking_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_StopAttacking"></a>

#### StopAttacking()

Cancel trying to fire the [BlasterActuator](KaijuSolutions.Agents.Exercises.CTF.BlasterActuator.md "BlasterActuator").

##### Declaration

```csharp
public void StopAttacking()
```

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TakeDamage_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_TakeDamage_KaijuSolutions_Agents_Exercises_CTF_Trooper_"></a>

#### TakeDamage(Trooper)

Take damage from another trooper.

##### Declaration

```csharp
public void TakeDamage(Trooper attacker)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") | attacker | The trooper that dealt the damage. |

<a id="events"></a>

### Events

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnAmmo"></a>

#### OnAmmo

Callback for picking up a [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup").

##### Declaration

```csharp
public event AmmoAction OnAmmo
```

##### Event Type

| Type | Description |
| --- | --- |
| [AmmoAction](KaijuSolutions.Agents.Exercises.CTF.AmmoAction.md "AmmoAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnAmmoGlobal"></a>

#### OnAmmoGlobal

Global callback for picking up a [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup").

##### Declaration

```csharp
public event TrooperAmmoAction OnAmmoGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperAmmoAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAmmoAction.md "TrooperAmmoAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnEliminatedByTrooper"></a>

#### OnEliminatedByTrooper

Callback for getting eliminated by another trooper.

##### Declaration

```csharp
public event TrooperAction OnEliminatedByTrooper
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAction.md "TrooperAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnEliminatedTrooper"></a>

#### OnEliminatedTrooper

Callback for eliminated another trooper.

##### Declaration

```csharp
public event TrooperAction OnEliminatedTrooper
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAction.md "TrooperAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagCaptured"></a>

#### OnFlagCaptured

Callback for when this agent captured the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event FlagAction OnFlagCaptured
```

##### Event Type

| Type | Description |
| --- | --- |
| [FlagAction](KaijuSolutions.Agents.Exercises.CTF.FlagAction.md "FlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagCapturedGlobal"></a>

#### OnFlagCapturedGlobal

Global callback for when this agent captured the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event TrooperFlagAction OnFlagCapturedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperFlagAction](KaijuSolutions.Agents.Exercises.CTF.TrooperFlagAction.md "TrooperFlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagDropped"></a>

#### OnFlagDropped

Callback for when this agent dropped the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event FlagAction OnFlagDropped
```

##### Event Type

| Type | Description |
| --- | --- |
| [FlagAction](KaijuSolutions.Agents.Exercises.CTF.FlagAction.md "FlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagDroppedGlobal"></a>

#### OnFlagDroppedGlobal

Global callback for when this agent dropped the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event TrooperFlagAction OnFlagDroppedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperFlagAction](KaijuSolutions.Agents.Exercises.CTF.TrooperFlagAction.md "TrooperFlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagPickedUp"></a>

#### OnFlagPickedUp

Callback for when this agent picking up the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event FlagAction OnFlagPickedUp
```

##### Event Type

| Type | Description |
| --- | --- |
| [FlagAction](KaijuSolutions.Agents.Exercises.CTF.FlagAction.md "FlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagPickedUpGlobal"></a>

#### OnFlagPickedUpGlobal

Global callback for when this agent picking up the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event TrooperFlagAction OnFlagPickedUpGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperFlagAction](KaijuSolutions.Agents.Exercises.CTF.TrooperFlagAction.md "TrooperFlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagReturned"></a>

#### OnFlagReturned

Callback for when this agent returned the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event FlagAction OnFlagReturned
```

##### Event Type

| Type | Description |
| --- | --- |
| [FlagAction](KaijuSolutions.Agents.Exercises.CTF.FlagAction.md "FlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnFlagReturnedGlobal"></a>

#### OnFlagReturnedGlobal

Global callback for when this agent returned the [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag").

##### Declaration

```csharp
public event TrooperFlagAction OnFlagReturnedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperFlagAction](KaijuSolutions.Agents.Exercises.CTF.TrooperFlagAction.md "TrooperFlagAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnHealth"></a>

#### OnHealth

Callback for picking up a [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup").

##### Declaration

```csharp
public event HealthAction OnHealth
```

##### Event Type

| Type | Description |
| --- | --- |
| [HealthAction](KaijuSolutions.Agents.Exercises.CTF.HealthAction.md "HealthAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnHealthGlobal"></a>

#### OnHealthGlobal

Global callback for picking up a [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup").

##### Declaration

```csharp
public event TrooperHealthAction OnHealthGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperHealthAction](KaijuSolutions.Agents.Exercises.CTF.TrooperHealthAction.md "TrooperHealthAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnHitByTrooper"></a>

#### OnHitByTrooper

Callback for getting hit by another trooper.

##### Declaration

```csharp
public event TrooperAction OnHitByTrooper
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAction.md "TrooperAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnHitTrooper"></a>

#### OnHitTrooper

Callback for hitting another trooper.

##### Declaration

```csharp
public event TrooperAction OnHitTrooper
```

##### Event Type

| Type | Description |
| --- | --- |
| [TrooperAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAction.md "TrooperAction") |  |

<a id="KaijuSolutions_Agents_Exercises_CTF_Trooper_OnTrooperEliminatedGlobal"></a>

#### OnTrooperEliminatedGlobal

Global callback for one trooper eliminating another.

##### Declaration

```csharp
public static event MultiTrooperAction OnTrooperEliminatedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [MultiTrooperAction](KaijuSolutions.Agents.Exercises.CTF.MultiTrooperAction.md "MultiTrooperAction") |  |