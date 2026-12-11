<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement"></a>

# Class KaijuPathFollowMovement

Path following steering behaviour.

##### Inheritance

System.Object

[KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")

KaijuPathFollowMovement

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

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_syntax"></a>

##### Syntax

```csharp
public class KaijuPathFollowMovement : KaijuMovement
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Component_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, Component, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, Component target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Component_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, Component, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, Component target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_GameObject_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, GameObject, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, GameObject target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_GameObject_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, GameObject, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, GameObject target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Vector2_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, Vector2, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, Vector2 target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The position to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Vector2_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, Vector2, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, Vector2 target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The position to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Vector3_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, Vector3, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, Vector3 target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The position to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__ctor_KaijuSolutions_Agents_KaijuAgent_Vector3_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### KaijuPathFollowMovement(KaijuAgent, Vector3, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Create a path follow movement.

##### Declaration

```csharp
public KaijuPathFollowMovement(KaijuAgent agent, Vector3 target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The position to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CollisionMask"></a>

#### CollisionMask

The collision mask for string-pulling line-of-sight checks.

##### Declaration

```csharp
public int CollisionMask
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_DefaultAutoCalculateDistance"></a>

#### DefaultAutoCalculateDistance

The default [AutoCalculateDistance](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_AutoCalculateDistance "KaijuPathFollowMovement.AutoCalculateDistance") for path follow movements.

##### Declaration

```csharp
public const float DefaultAutoCalculateDistance = 1F
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_DefaultMask"></a>

#### DefaultMask

The default [Mask](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Mask "KaijuPathFollowMovement.Mask") for path follow movements.

##### Declaration

```csharp
public const int DefaultMask = default(int)
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Previous3"></a>

#### Previous3

The previous position of the [Target3](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target3 "KaijuPathFollowMovement.Target3").

##### Declaration

```csharp
public Vector3 Previous3
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Triggers"></a>

#### Triggers

How line-of-sight checks should handle triggers.

##### Declaration

```csharp
public QueryTriggerInteraction Triggers
```

##### Field Value

| Type | Description |
| --- | --- |
| QueryTriggerInteraction |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_AutoCalculateDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_AutoCalculateDistance"></a>

#### AutoCalculateDistance

The distance to automatically recalculate the path from, with NULL not performing recalculations automatically.

##### Declaration

```csharp
public float? AutoCalculateDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Single&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CurrentDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CurrentDistance"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CurrentDistance3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CurrentDistance3"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Distance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Distance"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Filter_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Filter"></a>

#### Filter

Filter for the navigation calculations.

##### Declaration

```csharp
public NavMeshQueryFilter? Filter { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;NavMeshQueryFilter&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_HasCompleteSurfaceRoute_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_HasCompleteSurfaceRoute"></a>

#### HasCompleteSurfaceRoute

##### Declaration

```csharp
public bool HasCompleteSurfaceRoute { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Mask_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Mask"></a>

#### Mask

A bitfield mask specifying which navigation mesh areas can be used for the path.

##### Declaration

```csharp
public int Mask { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_MaskAssigned_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_MaskAssigned"></a>

#### MaskAssigned

A bitfield mask specifying which navigation mesh areas can be used for the path.

##### Declaration

```csharp
public int? MaskAssigned { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Int32&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Path_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Path"></a>

#### Path

The path of points to follow.

##### Declaration

```csharp
public IReadOnlyList<Vector3> Path { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyList&lt;Vector3&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_PathDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_PathDistance"></a>

#### PathDistance

The total distance from the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") along the [Path](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Path "KaijuPathFollowMovement.Path") to the [Target](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target "KaijuPathFollowMovement.Target") along the X and Z axes.

##### Declaration

```csharp
public float PathDistance { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_PathDistance3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_PathDistance3"></a>

#### PathDistance3

The total distance from the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") along the [Path](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Path "KaijuPathFollowMovement.Path") to the [Target3](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target3 "KaijuPathFollowMovement.Target3") along all three axes.

##### Declaration

```csharp
public float PathDistance3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Previous_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Previous"></a>

#### Previous

The previous position of the [Target3](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md#KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target3 "KaijuPathFollowMovement.Target3").

##### Declaration

```csharp
public Vector2 Previous { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target3_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Target3"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetAgent_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetAgent"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetComponent_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetComponent"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetGameObject_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetGameObject"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetTransform_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_TargetTransform"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CalculatePath_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_CalculatePath"></a>

#### CalculatePath()

Calculate the path to the target.

##### Declaration

```csharp
public void CalculatePath()
```

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Done_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Done"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_EditorRenderVisualizations_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_EditorRenderVisualizations_Vector3_"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_EditorVisualizationColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_EditorVisualizationColor"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_Component_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, Component, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, Component target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The position to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_Component_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, Component, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, Component target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The position to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_GameObject_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, GameObject, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, GameObject target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The position to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_GameObject_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, GameObject, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, GameObject target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The position to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_Vector2_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, Vector2, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, Vector2 target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The position to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_Vector2_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, Vector2, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, Vector2 target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The position to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_Vector3_NavMeshQueryFilter_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, Vector3, NavMeshQueryFilter, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, Vector3 target, NavMeshQueryFilter filter, float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The position to pathfind to. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Get_KaijuSolutions_Agents_KaijuAgent_Vector3_System_Int32_System_Single_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Get(KaijuAgent, Vector3, Int32, Single, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Get a path follow movement.

##### Declaration

```csharp
public static KaijuPathFollowMovement Get(KaijuAgent agent, Vector3 target, int mask = default(int), float distance = 0.1F, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The position to pathfind to. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Single | distance | The distance from the target to consider this movement done. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") |  |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Component_System_Single_NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, Component, Single, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Component target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Component_System_Single_System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, Component, Single, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Component target, float distance, int mask = default(int), float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Component | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_GameObject_System_Single_NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, GameObject, Single, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, GameObject target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_GameObject_System_Single_System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, GameObject, Single, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, GameObject target, float distance, int mask = default(int), float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| GameObject | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Vector2_System_Single_NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, Vector2, Single, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Vector2 target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Vector2_System_Single_System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, Vector2, Single, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Vector2 target, float distance, int mask = default(int), float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector2 | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Vector3_System_Single_NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, Vector3, Single, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Vector3 target, float distance, NavMeshQueryFilter filter, float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| NavMeshQueryFilter | filter | Filter for the navigation calculations. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Initialize_KaijuSolutions_Agents_KaijuAgent_Vector3_System_Single_System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_System_Single_"></a>

#### Initialize(KaijuAgent, Vector3, Single, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction, Single)

Initialize the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement").

##### Declaration

```csharp
public void Initialize(KaijuAgent agent, Vector3 target, float distance, int mask = default(int), float? autoCalculateDistance = 1F, int collisionMask = -5, QueryTriggerInteraction triggers = null, float weight = 1F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") this is assigned to. |
| Vector3 | target | The [component](https://docs.unity3d.com/Manual/Components.html "component") to move in relation to. |
| System.Single | distance | The distance to consider this move done. |
| System.Int32 | mask | A bitfield mask specifying which navigation mesh areas can be used for the path. |
| System.Nullable&lt;System.Single&gt; | autoCalculateDistance | The distance to automatically recalculate the path from, with NULL not performing recalculations automatically. |
| System.Int32 | collisionMask | The collision mask for string-pulling line-of-sight checks. |
| QueryTriggerInteraction | triggers | How line-of-sight checks should handle triggers. |
| System.Single | weight | The weight of this [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Move_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Move_Vector2_System_Single_"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Reset_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_Reset"></a>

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

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__GameObject"></a>

#### Implicit(KaijuPathFollowMovement to GameObject)

Implicit conversion to a [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") from the target.

##### Declaration

```csharp
public static implicit operator GameObject(KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The target [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuPathFollowMovement to KaijuAgent)

Implicit conversion to a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") from the target.

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The target [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") from the target. |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__System_Nullable_Vector2_"></a>

#### Implicit(KaijuPathFollowMovement to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the target.

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The target. |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__System_Nullable_Vector3_"></a>

#### Implicit(KaijuPathFollowMovement to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the target.

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The target. |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__Transform"></a>

#### Implicit(KaijuPathFollowMovement to Transform)

Implicit conversion to a [transform](https://docs.unity3d.com/Manual/class-transform.html "transform") from the target.

##### Declaration

```csharp
public static implicit operator Transform(KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The target [transform](https://docs.unity3d.com/Manual/class-transform.html "transform"). |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__Vector2"></a>

#### Implicit(KaijuPathFollowMovement to Vector2)

Implicit conversion to a [Vector2](https://docs.unity3d.com/ScriptReference/Vector2.html "Vector2") from the target.

##### Declaration

```csharp
public static implicit operator Vector2(KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The target. |

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuPathFollowMovement_op_Implicit_KaijuSolutions_Agents_Movement_KaijuPathFollowMovement__Vector3"></a>

#### Implicit(KaijuPathFollowMovement to Vector3)

Implicit conversion to a [Vector3](https://docs.unity3d.com/ScriptReference/Vector3.html "Vector3") from the target.

##### Declaration

```csharp
public static implicit operator Vector3(KaijuPathFollowMovement t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") | t | The target movement. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The target. |