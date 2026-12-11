<a id="KaijuSolutions_Agents_Movement_KaijuMovement"></a>

# Class KaijuMovement

Base movement class.

##### Inheritance

System.Object

KaijuMovement

[KaijuAreaMovement](KaijuSolutions.Agents.Movement.KaijuAreaMovement.md "KaijuAreaMovement")

[KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")

[KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement")

[KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement")

[KaijuWanderMovement](KaijuSolutions.Agents.Movement.KaijuWanderMovement.md "KaijuWanderMovement")

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuMovement
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Movement_KaijuMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement__ctor_KaijuSolutions_Agents_KaijuAgent_System_Single_"></a>

#### KaijuMovement(KaijuAgent, Single)

Create The movement.

##### Declaration

```csharp
public KaijuMovement(KaijuAgent agent, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | weight | The weight of this movement. |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Agent"></a>

#### Agent

The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") the movement is assigned to.

##### Declaration

```csharp
public KaijuAgent Agent
```

##### Field Value

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_DefaultWeight"></a>

#### DefaultWeight

The default [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight") for movement.

##### Declaration

```csharp
public const float DefaultWeight = 1F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Weight_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Weight"></a>

#### Weight

The weight of this movement.

##### Declaration

```csharp
public float Weight { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Done_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Done"></a>

#### Done()

Determine if the movement is done or not.

##### Declaration

```csharp
public virtual bool Done()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the movement is done or not. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_EditorRenderVisualizations_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_EditorRenderVisualizations_Vector3_"></a>

#### EditorRenderVisualizations(Vector3)

Render the visualization of the movement. The position of the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
protected virtual void EditorRenderVisualizations(Vector3 position)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualizationColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualizationColor"></a>

#### EditorVisualizationColor()

Get the color for visualizations.

##### Declaration

```csharp
protected virtual Color EditorVisualizationColor()
```

##### Returns

| Type | Description |
| --- | --- |
| Color | The color for visualizations |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualize_Vector3_"></a>

#### EditorVisualize(Vector3)

Allow for visualizing in the editor. The position of the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
public void EditorVisualize(Vector3 position)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_System_Single_"></a>

#### Initialize(KaijuAgent, Single)

Initialize The movement.

##### Declaration

```csharp
protected void Initialize(KaijuAgent agent, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | weight | The weight of this movement. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Move_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Move_Vector2_System_Single_"></a>

#### Move(Vector2, Single)

Get the movement.

##### Declaration

```csharp
public abstract Vector2 Move(Vector2 position, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position of the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent"). |
| System.Single | delta | The time step. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The calculated move vector. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Move3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Move3_Vector3_System_Single_"></a>

#### Move3(Vector3, Single)

Spatial steering for flight. Existing planar movements contribute horizontal velocity.

##### Declaration

```csharp
public virtual Vector3 Move3(Vector3 position, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position |  |
| System.Single | delta |  |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Performed_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Performed"></a>

#### Performed()

Invoke performed callbacks.

##### Declaration

```csharp
public void Performed()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Reset_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Reset"></a>

#### Reset()

Perform any needed reset operations.

##### Declaration

```csharp
protected virtual void Reset()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Return_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Return"></a>

#### Return()

Return this movement.

##### Declaration

```csharp
public void Return()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Setup_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Setup"></a>

#### Setup()

Handle any additional setup.

##### Declaration

```csharp
protected virtual void Setup()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Started_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Started"></a>

#### Started()

Invoke started callbacks.

##### Declaration

```csharp
public void Started()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Stopped_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_Stopped"></a>

#### Stopped()

Invoke stopped callbacks.

##### Declaration

```csharp
public void Stopped()
```

<a id="events"></a>

### Events

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_OnPerformed"></a>

#### OnPerformed

Callback for this movement being performed.

##### Declaration

```csharp
public event KaijuAction OnPerformed
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_OnPerformedGlobal"></a>

#### OnPerformedGlobal

Global callback for this movement being performed.

##### Declaration

```csharp
public static event KaijuMovementAction OnPerformedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuMovementAction](KaijuSolutions.Agents.KaijuMovementAction.md "KaijuMovementAction") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_OnStarted"></a>

#### OnStarted

Callback for this movement starting.

##### Declaration

```csharp
public event KaijuAction OnStarted
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_OnStartedGlobal"></a>

#### OnStartedGlobal

Global callback for this movement starting.

##### Declaration

```csharp
public static event KaijuMovementAction OnStartedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuMovementAction](KaijuSolutions.Agents.KaijuMovementAction.md "KaijuMovementAction") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_OnStopped"></a>

#### OnStopped

Callback for this movement stopping.

##### Declaration

```csharp
public event KaijuAction OnStopped
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_OnStoppedGlobal"></a>

#### OnStoppedGlobal

Global callback for this movement stopping.

##### Declaration

```csharp
public static event KaijuMovementAction OnStoppedGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuMovementAction](KaijuSolutions.Agents.KaijuMovementAction.md "KaijuMovementAction") |  |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__GameObject"></a>

#### Implicit(KaijuMovement to GameObject)

Implicit conversion to a [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
public static implicit operator GameObject(KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") of the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuMovement to KaijuAgent)

Implicit conversion to an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Boolean"></a>

#### Implicit(KaijuMovement to Boolean)

Implicit conversion to a Boolean to see if the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") is assigned.

##### Declaration

```csharp
public static implicit operator bool (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") is assigned. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Double"></a>

#### Implicit(KaijuMovement to Double)

Implicit conversion to a double from the [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight").

##### Declaration

```csharp
public static implicit operator double (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Double | The [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Nullable_System_Boolean_"></a>

#### Implicit(KaijuMovement to Nullable&lt;Boolean&gt;)

Implicit conversion to a nullable Boolean to see if the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") is assigned.

##### Declaration

```csharp
public static implicit operator bool? (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Boolean&gt; | If the [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent") is assigned. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Nullable_System_Double_"></a>

#### Implicit(KaijuMovement to Nullable&lt;Double&gt;)

Implicit conversion to a nullable double from the [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight").

##### Declaration

```csharp
public static implicit operator double? (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Double&gt; | The [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Nullable_System_Single_"></a>

#### Implicit(KaijuMovement to Nullable&lt;Single&gt;)

Implicit conversion to a nullable float from the [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight").

##### Declaration

```csharp
public static implicit operator float? (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Single&gt; | The [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Nullable_Vector2_"></a>

#### Implicit(KaijuMovement to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position.

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Nullable_Vector3_"></a>

#### Implicit(KaijuMovement to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position.

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_Single"></a>

#### Implicit(KaijuMovement to Single)

Implicit conversion to a float from the [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight").

##### Declaration

```csharp
public static implicit operator float (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Single | The [Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__System_String"></a>

#### Implicit(KaijuMovement to String)

Implicit conversion to a string.

##### Declaration

```csharp
public static implicit operator string (KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the KaijuSolutions.Agents.Movement.KaijuMovement.ToString method. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__Transform"></a>

#### Implicit(KaijuMovement to Transform)

Implicit conversion to a [transform](https://docs.unity3d.com/Manual/class-transform.html "transform") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent").

##### Declaration

```csharp
public static implicit operator Transform(KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The [transform](https://docs.unity3d.com/Manual/class-transform.html "transform") of the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__Vector2"></a>

#### Implicit(KaijuMovement to Vector2)

Implicit conversion to a [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position.

##### Declaration

```csharp
public static implicit operator Vector2(KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuMovement__Vector3"></a>

#### Implicit(KaijuMovement to Vector3)

Implicit conversion to a [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position.

##### Declaration

```csharp
public static implicit operator Vector3(KaijuMovement m)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") | m | The movement. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the assigned [Agent](KaijuSolutions.Agents.KaijuController.md#KaijuSolutions_Agents_KaijuController_Agent "KaijuController.Agent")'s position. |