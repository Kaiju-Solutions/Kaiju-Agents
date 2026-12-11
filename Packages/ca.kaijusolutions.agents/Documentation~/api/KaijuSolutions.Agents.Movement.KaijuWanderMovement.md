<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement"></a>

# Class KaijuWanderMovement

Wander steering behaviour.

##### Inheritance

System.Object

[KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")

KaijuWanderMovement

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

[KaijuMovement.Move3(Vector3, Single)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Move3_Vector3_System_Single_ "KaijuMovement.Move3(Vector3, float);")

[KaijuMovement.Started()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Started "KaijuMovement.Started();")

[KaijuMovement.Stopped()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Stopped "KaijuMovement.Stopped();")

[KaijuMovement.Performed()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Performed "KaijuMovement.Performed();")

[KaijuMovement.Done()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Done "KaijuMovement.Done();")

[KaijuMovement.Return()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Return "KaijuMovement.Return();")

[KaijuMovement.EditorVisualize(Vector3)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualize_Vector3_ "KaijuMovement.EditorVisualize(Vector3);")

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_syntax"></a>

##### Syntax

```csharp
public class KaijuWanderMovement : KaijuMovement
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement__ctor_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Single_System_Single_"></a>

#### KaijuWanderMovement(KaijuAgent, Single, Single, Single)

Create a wonder movement.

##### Declaration

```csharp
public KaijuWanderMovement(KaijuAgent agent, float distance = 20F, float radius = 1F, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | distance | How far out to generate the wander circle. |
| System.Single | radius | The radius of the wander circle. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_DefaultDistance"></a>

#### DefaultDistance

The default [Distance](KaijuSolutions.Agents.Movement.KaijuWanderMovement.md#KaijuSolutions_Agents_Movement_KaijuWanderMovement_Distance "KaijuWanderMovement.Distance") for wander movements.

##### Declaration

```csharp
public const float DefaultDistance = 20F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_DefaultRadius"></a>

#### DefaultRadius

The default [Radius](KaijuSolutions.Agents.Movement.KaijuWanderMovement.md#KaijuSolutions_Agents_Movement_KaijuWanderMovement_Radius "KaijuWanderMovement.Radius") for wander movements.

##### Declaration

```csharp
public const float DefaultRadius = 1F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Center_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Center"></a>

#### Center

The center point of the circle.

##### Declaration

```csharp
public Vector2 Center { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Center3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Center3"></a>

#### Center3

The center point of the circle.

##### Declaration

```csharp
public Vector3 Center3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Distance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Distance"></a>

#### Distance

How far out to generate the wander circle.

##### Declaration

```csharp
public float Distance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Radius_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Radius"></a>

#### Radius

The radius of the wander circle.

##### Declaration

```csharp
public float Radius { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Target_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Target"></a>

#### Target

The target calculated along the circle.

##### Declaration

```csharp
public Vector2 Target { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Target3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Target3"></a>

#### Target3

The target calculated along the circle.

##### Declaration

```csharp
public Vector3 Target3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_EditorRenderVisualizations_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_EditorRenderVisualizations_Vector3_"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_EditorVisualizationColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_EditorVisualizationColor"></a>

#### EditorVisualizationColor()

Get the color for visualizations.

##### Declaration

```csharp
protected override Color EditorVisualizationColor()
```

##### Returns

| Type | Description |
| --- | --- |
| Color | The color for visualizations |

##### Overrides

[KaijuMovement.EditorVisualizationColor()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualizationColor "KaijuMovement.EditorVisualizationColor();")

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Get_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Single_System_Single_"></a>

#### Get(KaijuAgent, Single, Single, Single)

Get a wander movement.

##### Declaration

```csharp
public static KaijuWanderMovement Get(KaijuAgent agent, float distance = 20F, float radius = 1F, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this will be assigned to. |
| System.Single | distance | How far out to generate the wander circle. |
| System.Single | radius | The radius of the wander circle. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuWanderMovement](KaijuSolutions.Agents.Movement.KaijuWanderMovement.md "KaijuWanderMovement") | Get a wander movement for the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Move_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Move_Vector2_System_Single_"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Reset_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Reset"></a>

#### Reset()

Perform any needed reset operations.

##### Declaration

```csharp
protected override void Reset()
```

##### Overrides

[KaijuMovement.Reset()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Reset "KaijuMovement.Reset();")

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Setup_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuWanderMovement_Setup"></a>

#### Setup()

Handle any additional setup.

##### Declaration

```csharp
protected override void Setup()
```

##### Overrides

[KaijuMovement.Setup()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Setup "KaijuMovement.Setup();")