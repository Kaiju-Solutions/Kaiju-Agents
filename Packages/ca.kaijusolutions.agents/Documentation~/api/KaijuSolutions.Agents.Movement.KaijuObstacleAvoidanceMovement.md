<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement"></a>

# Class KaijuObstacleAvoidanceMovement

Obstacle avoidance steering behaviour.

##### Inheritance

System.Object

[KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")

KaijuObstacleAvoidanceMovement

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

[KaijuMovement.Done()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Done "KaijuMovement.Done();")

[KaijuMovement.Return()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Return "KaijuMovement.Return();")

[KaijuMovement.EditorVisualize(Vector3)](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_EditorVisualize_Vector3_ "KaijuMovement.EditorVisualize(Vector3);")

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_syntax"></a>

##### Syntax

```csharp
public class KaijuObstacleAvoidanceMovement : KaijuMovement
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement__ctor_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_"></a>

#### KaijuObstacleAvoidanceMovement(KaijuAgent, Single, Single, Single, Single, Single, Single, Single)

Create an obstacle avoidance movement.

##### Declaration

```csharp
public KaijuObstacleAvoidanceMovement(KaijuAgent agent, float avoidance = 2F, float distance = 5F, float sideDistance = 5F, float angle = 15F, float height = 1F, float horizontal = 0F, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | avoidance | The distance from a wall the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") should maintain. |
| System.Single | distance | The distance for rays. |
| System.Single | sideDistance | The distance of the side rays. Zero or less will use the [Distance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance "KaijuObstacleAvoidanceMovement.Distance"). |
| System.Single | angle | The angle for side rays. |
| System.Single | height | The height offset for the rays. |
| System.Single | horizontal | The horizontal shift for the side rays. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Angle"></a>

#### Angle

The angle for rays.

##### Declaration

```csharp
public float Angle
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_DefaultAngle"></a>

#### DefaultAngle

The default [Angle](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Angle "KaijuObstacleAvoidanceMovement.Angle") for [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")s.

##### Declaration

```csharp
public const float DefaultAngle = 15F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_DefaultAvoidance"></a>

#### DefaultAvoidance

The default [Avoidance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Avoidance "KaijuObstacleAvoidanceMovement.Avoidance") for [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")s.

##### Declaration

```csharp
public const float DefaultAvoidance = 2F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_DefaultDistance"></a>

#### DefaultDistance

The default [Distance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance "KaijuObstacleAvoidanceMovement.Distance") for [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")s.

##### Declaration

```csharp
public const float DefaultDistance = 5F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_DefaultHeight"></a>

#### DefaultHeight

The default [Height](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Height "KaijuObstacleAvoidanceMovement.Height") for [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")s.

##### Declaration

```csharp
public const float DefaultHeight = 1F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_DefaultHorizontal"></a>

#### DefaultHorizontal

The default [Horizontal](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Horizontal "KaijuObstacleAvoidanceMovement.Horizontal") for [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")s.

##### Declaration

```csharp
public const float DefaultHorizontal = 0F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_DefaultSideDistance"></a>

#### DefaultSideDistance

The default [SideDistance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_SideDistance "KaijuObstacleAvoidanceMovement.SideDistance") for [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement")s.

##### Declaration

```csharp
public const float DefaultSideDistance = 0F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Height"></a>

#### Height

The height offset for the rays.

##### Declaration

```csharp
public float Height
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Horizontal"></a>

#### Horizontal

The horizontal shift for the side rays.

##### Declaration

```csharp
public float Horizontal
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Mask"></a>

#### Mask

While layers the rays should hit.

##### Declaration

```csharp
public LayerMask Mask
```

##### Field Value

| Type | Description |
| --- | --- |
| LayerMask |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Avoidance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Avoidance"></a>

#### Avoidance

The distance from a wall the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") should maintain.

##### Declaration

```csharp
public float Avoidance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance"></a>

#### Distance

The distance for rays.

##### Declaration

```csharp
public float Distance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Hits_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Hits"></a>

#### Hits

The points hit by the rays.

##### Declaration

```csharp
public IReadOnlyList<RaycastHit> Hits { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyList&lt;RaycastHit&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Misses_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Misses"></a>

#### Misses

All points which were checked to hit but misses.

##### Declaration

```csharp
public IReadOnlyList<Vector3> Misses { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyList&lt;Vector3&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_SideDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_SideDistance"></a>

#### SideDistance

The distance of the side rays. Zero or less will use the [Distance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance "KaijuObstacleAvoidanceMovement.Distance").

##### Declaration

```csharp
public float SideDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_EditorRenderVisualizations_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_EditorRenderVisualizations_Vector3_"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_EditorVisualizationColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_EditorVisualizationColor"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Get_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_"></a>

#### Get(KaijuAgent, Single, Single, Single, Single, Single, Single, Single)

Get an obstacle avoidance movement.

##### Declaration

```csharp
public static KaijuObstacleAvoidanceMovement Get(KaijuAgent agent, float avoidance = 2F, float distance = 5F, float sideDistance = 5F, float angle = 15F, float height = 1F, float horizontal = 0F, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | avoidance | The distance from a wall the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") should maintain. |
| System.Single | distance | The distance for rays. |
| System.Single | sideDistance | The distance of the side rays. Zero or less will use the [Distance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance "KaijuObstacleAvoidanceMovement.Distance"). |
| System.Single | angle | The angle for side rays. |
| System.Single | height | The height offset for the rays. |
| System.Single | horizontal | The horizontal shift for the side rays. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement") | Get an obstacle avoidance movement for the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_System_Single_"></a>

#### Initialize(KaijuAgent, Single, Single, Single, Single, Single, Single, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
protected void Initialize(KaijuAgent agent, float avoidance = 2F, float distance = 5F, float sideDistance = 5F, float angle = 15F, float height = 1F, float horizontal = 0F, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| System.Single | avoidance | The distance from a wall the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") should maintain. |
| System.Single | distance | The distance for rays. |
| System.Single | sideDistance | The distance of the side rays. Zero or less will use the [Distance](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md#KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Distance "KaijuObstacleAvoidanceMovement.Distance"). |
| System.Single | angle | The angle for side rays. |
| System.Single | height | The height offset for the rays. |
| System.Single | horizontal | The horizontal shift for the side rays. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Move_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Move_Vector2_System_Single_"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Reset_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuObstacleAvoidanceMovement_Reset"></a>

#### Reset()

Perform any needed reset operations.

##### Declaration

```csharp
protected override void Reset()
```

##### Overrides

[KaijuMovement.Reset()](KaijuSolutions.Agents.Movement.KaijuMovement.md#KaijuSolutions_Agents_Movement_KaijuMovement_Reset "KaijuMovement.Reset();")