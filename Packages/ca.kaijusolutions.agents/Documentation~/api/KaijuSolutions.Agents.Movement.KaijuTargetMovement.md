<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement"></a>

# Class KaijuTargetMovement

Base movement class for moving in relation to a single target.

##### Inheritance

System.Object

[KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")

KaijuTargetMovement

[KaijuApproachingMovement](KaijuSolutions.Agents.Movement.KaijuApproachingMovement.md "KaijuApproachingMovement")

[KaijuLeavingMovement](KaijuSolutions.Agents.Movement.KaijuLeavingMovement.md "KaijuLeavingMovement")

##### Inherited Members

[KaijuMovement.DefaultWeight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_DefaultWeight "KaijuMovement.DefaultWeight")

[KaijuMovement.OnStarted](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStarted "KaijuMovement.OnStarted")

[KaijuMovement.OnStartedGlobal](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStartedGlobal "KaijuMovement.OnStartedGlobal")

[KaijuMovement.OnStopped](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStopped "KaijuMovement.OnStopped")

[KaijuMovement.OnStoppedGlobal](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnStoppedGlobal "KaijuMovement.OnStoppedGlobal")

[KaijuMovement.OnPerformed](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnPerformed "KaijuMovement.OnPerformed")

[KaijuMovement.OnPerformedGlobal](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_OnPerformedGlobal "KaijuMovement.OnPerformedGlobal")

[KaijuMovement.Agent](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Agent "KaijuMovement.Agent")

[KaijuMovement.Weight](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Weight "KaijuMovement.Weight")

[KaijuMovement.Initialize(KaijuAgent, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_System_Single_ "KaijuMovement.Initialize(KaijuAgent, float);")

[KaijuMovement.Setup()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Setup "KaijuMovement.Setup();")

[KaijuMovement.Move3(Vector3, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Move3_Vector3_System_Single_ "KaijuMovement.Move3(Vector3, float);")

[KaijuMovement.Started()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Started "KaijuMovement.Started();")

[KaijuMovement.Stopped()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Stopped "KaijuMovement.Stopped();")

[KaijuMovement.Performed()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Performed "KaijuMovement.Performed();")

[KaijuMovement.Return()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Return "KaijuMovement.Return();")

[KaijuMovement.EditorVisualize(Vector3)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualize_Vector3_ "KaijuMovement.EditorVisualize(Vector3);")

[KaijuMovement.EditorVisualizationColor()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualizationColor "KaijuMovement.EditorVisualizationColor();")

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuTargetMovement : KaijuMovement
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Component_System_Single_System_Single_"></a>

#### KaijuTargetMovement(KaijuAgent, Component, Single, Single)

Create the target movement for a [component](https://docs.unity3d.com/Manual/Components.html "component").

##### Declaration

```csharp
protected KaijuTargetMovement(KaijuAgent agent, Component target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_KaijuSolutions_Agents_KaijuAgent_GameObject_System_Single_System_Single_"></a>

#### KaijuTargetMovement(KaijuAgent, GameObject, Single, Single)

Create the target movement for a [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject").

##### Declaration

```csharp
protected KaijuTargetMovement(KaijuAgent agent, GameObject target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Vector2_System_Single_System_Single_"></a>

#### KaijuTargetMovement(KaijuAgent, Vector2, Single, Single)

Create the target movement for a [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2").

##### Declaration

```csharp
protected KaijuTargetMovement(KaijuAgent agent, Vector2 target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The vector to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Vector3_System_Single_System_Single_"></a>

#### KaijuTargetMovement(KaijuAgent, Vector3, Single, Single)

Create the target movement for a [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3").

##### Declaration

```csharp
protected KaijuTargetMovement(KaijuAgent agent, Vector3 target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The vector to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_CurrentDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_CurrentDistance"></a>

#### CurrentDistance

The current distance between the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") and the target.

##### Declaration

```csharp
public float CurrentDistance { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_CurrentDistance3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_CurrentDistance3"></a>

#### CurrentDistance3

The current distance between the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") and the target across all axes.

##### Declaration

```csharp
public float CurrentDistance3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Distance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Distance"></a>

#### Distance

The distance at which we can consider this behaviour done.

##### Declaration

```csharp
public float Distance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Target_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Target"></a>

#### Target

The position to move in relation to.

##### Declaration

```csharp
public Vector2 Target { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Target3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Target3"></a>

#### Target3

The position to move in relation to.

##### Declaration

```csharp
public Vector3 Target3 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetAgent_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetAgent"></a>

#### TargetAgent

The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") to move in relation to.

##### Declaration

```csharp
public KaijuAgent TargetAgent { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetComponent_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetComponent"></a>

#### TargetComponent

The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to.

##### Declaration

```csharp
public Component TargetComponent { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Component |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetGameObject_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetGameObject"></a>

#### TargetGameObject

The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to move in relation to.

##### Declaration

```csharp
public GameObject TargetGameObject { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| GameObject |  |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetTransform_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_TargetTransform"></a>

#### TargetTransform

The [transform](https://docs.unity3d.com/Manual/class-transform.html "transform") to move in relation to.

##### Declaration

```csharp
public Transform TargetTransform { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Calculate_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Calculate_Vector2_System_Single_Vector2_System_Single_"></a>

#### Calculate(Vector2, Single, Vector2, Single)

Calculate the movement.

##### Declaration

```csharp
protected abstract Vector2 Calculate(Vector2 position, float speed, Vector2 target, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s current position. |
| System.Single | speed | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s maximum movement speed. |
| Vector2 | target | The position to move in relation to. |
| System.Single | delta | The time step. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The calculated move vector. |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Done_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Done"></a>

#### Done()

Determine if the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") is done or not.

##### Declaration

```csharp
public override bool Done()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") is done or not. |

##### Overrides

[KaijuMovement.Done()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Done "KaijuMovement.Done();")

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_EditorRenderVisualizations_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_EditorRenderVisualizations_Vector3_"></a>

#### EditorRenderVisualizations(Vector3)

Render the visualization of the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). The position of the [Agent](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Agent "KaijuMovement.Agent").

##### Declaration

```csharp
protected override void EditorRenderVisualizations(Vector3 position)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position |  |

##### Overrides

[KaijuMovement.EditorRenderVisualizations(Vector3)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorRenderVisualizations_Vector3_ "KaijuMovement.EditorRenderVisualizations(Vector3);")

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Component_System_Single_System_Single_"></a>

#### Initialize(KaijuAgent, Component, Single, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Component target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_GameObject_System_Single_System_Single_"></a>

#### Initialize(KaijuAgent, GameObject, Single, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, GameObject target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Vector2_System_Single_System_Single_"></a>

#### Initialize(KaijuAgent, Vector2, Single, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Vector2 target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The vector to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Vector3_System_Single_System_Single_"></a>

#### Initialize(KaijuAgent, Vector3, Single, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Vector3 target, float distance, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The vector to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Move_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Move_Vector2_System_Single_"></a>

#### Move(Vector2, Single)

Get the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public override Vector2 Move(Vector2 position, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position of the [Agent](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Agent "KaijuMovement.Agent"). |
| System.Single | delta | The time step. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The calculated move vector. |

##### Overrides

[KaijuMovement.Move(Vector2, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Move_Vector2_System_Single_ "KaijuMovement.Move(Vector2, float);")

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_RenderDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_RenderDistance_Vector3_"></a>

#### RenderDistance(Vector3)

Render the distance visualization.

##### Declaration

```csharp
protected void RenderDistance(Vector3 target)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | target | The target position. |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Reset_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_Reset"></a>

#### Reset()

Perform any needed reset operations.

##### Declaration

```csharp
protected override void Reset()
```

##### Overrides

[KaijuMovement.Reset()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Reset "KaijuMovement.Reset();")

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__GameObject"></a>

#### Implicit(KaijuTargetMovement to GameObject)

Implicit conversion to a [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") from the target.

##### Declaration

```csharp
public static implicit operator GameObject(KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The target [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuTargetMovement to KaijuAgent)

Implicit conversion to a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") from the target.

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The target [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") from the target. |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__System_Nullable_Vector2_"></a>

#### Implicit(KaijuTargetMovement to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the target.

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The target. |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__System_Nullable_Vector3_"></a>

#### Implicit(KaijuTargetMovement to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the target.

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The target. |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__Transform"></a>

#### Implicit(KaijuTargetMovement to Transform)

Implicit conversion to a [transform](https://docs.unity3d.com/Manual/class-transform.html "transform") from the target.

##### Declaration

```csharp
public static implicit operator Transform(KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The target [transform](https://docs.unity3d.com/Manual/class-transform.html "transform"). |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__Vector2"></a>

#### Implicit(KaijuTargetMovement to Vector2)

Implicit conversion to a [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the target.

##### Declaration

```csharp
public static implicit operator Vector2(KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The target. |

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuTargetMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuTargetMovement__Vector3"></a>

#### Implicit(KaijuTargetMovement to Vector3)

Implicit conversion to a [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the target.

##### Declaration

```csharp
public static implicit operator Vector3(KaijuTargetMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuTargetMovement](KaijuSolutions.Agents.Movement.KaijuTargetMovement.md "KaijuTargetMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The target. |