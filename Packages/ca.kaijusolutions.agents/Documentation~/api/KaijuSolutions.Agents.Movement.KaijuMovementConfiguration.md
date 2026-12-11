<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration"></a>

# Class KaijuMovementConfiguration

Allow for defining [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") settings for [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s to use as default values.

##### Inheritance

System.Object

KaijuMovementConfiguration

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_syntax"></a>

##### Syntax

```csharp
public class KaijuMovementConfiguration : ScriptableObject
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_areaMask"></a>

#### areaMask

The default bitfield mask specifying which navigation mesh areas can be used for the path.

##### Declaration

```csharp
public int areaMask
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_avoidanceAngle"></a>

#### avoidanceAngle

The default angle for rays.

##### Declaration

```csharp
public float avoidanceAngle
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_avoidanceHeight"></a>

#### avoidanceHeight

The default height offset for the rays.

##### Declaration

```csharp
public float avoidanceHeight
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_avoidanceHorizontal"></a>

#### avoidanceHorizontal

The default horizontal shift for the side rays.

##### Declaration

```csharp
public float avoidanceHorizontal
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_clear"></a>

#### clear

The default behaviour for if new [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")s should clear all other current [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")s and become the only one the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") is performing.

##### Declaration

```csharp
public bool clear
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_collisionMask"></a>

#### collisionMask

The default layers to use for [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") string-pulling and [KaijuObstacleAvoidanceMovement](KaijuSolutions.Agents.Movement.KaijuObstacleAvoidanceMovement.md "KaijuObstacleAvoidanceMovement").

##### Declaration

```csharp
public LayerMask collisionMask
```

##### Field Value

| Type | Description |
| --- | --- |
| LayerMask |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_collisionTriggers"></a>

#### collisionTriggers

How string-pulling should consider triggers by default.

##### Declaration

```csharp
public QueryTriggerInteraction collisionTriggers
```

##### Field Value

| Type | Description |
| --- | --- |
| QueryTriggerInteraction |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_DefaultMask"></a>

#### DefaultMask

The default collision layer mask.

##### Declaration

```csharp
public const int DefaultMask = -5
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_ApproachingDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_ApproachingDistance"></a>

#### ApproachingDistance

The default distance at which we can consider [KaijuSeekMovement](KaijuSolutions.Agents.Movement.KaijuSeekMovement.md "KaijuSeekMovement"), [KaijuPursueMovement](KaijuSolutions.Agents.Movement.KaijuPursueMovement.md "KaijuPursueMovement"), and [KaijuPathFollowMovement](KaijuSolutions.Agents.Movement.KaijuPathFollowMovement.md "KaijuPathFollowMovement") behaviours done.

##### Declaration

```csharp
public float ApproachingDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Avoidance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Avoidance"></a>

#### Avoidance

The default distance from a wall the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") should maintain.

##### Declaration

```csharp
public float Avoidance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AvoidanceDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AvoidanceDistance"></a>

#### AvoidanceDistance

The default distance for rays.

##### Declaration

```csharp
public float AvoidanceDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AvoidanceSideDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AvoidanceSideDistance"></a>

#### AvoidanceSideDistance

The default distance of the side rays. Zero or less will use the [AvoidanceDistance](KaijuSolutions.Agents.Movement.KaijuMovementConfiguration.md#KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AvoidanceDistance "KaijuMovementConfiguration.AvoidanceDistance").

##### Declaration

```csharp
public float AvoidanceSideDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Identifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Identifiers"></a>

#### Identifiers

Identifiers for [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s when separating.

##### Declaration

```csharp
public IReadOnlyList<uint> Identifiers { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyList&lt;System.UInt32&gt; |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_LeavingDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_LeavingDistance"></a>

#### LeavingDistance

The default distance at which we can consider [KaijuFleeMovement](KaijuSolutions.Agents.Movement.KaijuFleeMovement.md "KaijuFleeMovement") and [KaijuEvadeMovement](KaijuSolutions.Agents.Movement.KaijuEvadeMovement.md "KaijuEvadeMovement") behaviours done.

##### Declaration

```csharp
public float LeavingDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_PathAutoCalculateDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_PathAutoCalculateDistance"></a>

#### PathAutoCalculateDistance

The default distance to automatically recalculate the path from.

##### Declaration

```csharp
public float PathAutoCalculateDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SeparationCoefficient_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SeparationCoefficient"></a>

#### SeparationCoefficient

The default distance to interact with other [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s from.

##### Declaration

```csharp
public float SeparationCoefficient { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SeparationDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SeparationDistance"></a>

#### SeparationDistance

The default distance to interact with other [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s from.

##### Declaration

```csharp
public float SeparationDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_WanderDistance_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_WanderDistance"></a>

#### WanderDistance

How far out to generate the [KaijuWanderMovement](KaijuSolutions.Agents.Movement.KaijuWanderMovement.md "KaijuWanderMovement") circles by default.

##### Declaration

```csharp
public float WanderDistance { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_WanderRadius_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_WanderRadius"></a>

#### WanderRadius

The radius of the [KaijuWanderMovement](KaijuSolutions.Agents.Movement.KaijuWanderMovement.md "KaijuWanderMovement") circles by default.

##### Declaration

```csharp
public float WanderRadius { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Weight_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_Weight"></a>

#### Weight

The default weight of all [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement")s.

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

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AddIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AddIdentifier_System_UInt32_"></a>

#### AddIdentifier(UInt32)

Add an identifier to this agent.

##### Declaration

```csharp
public bool AddIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to set. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the identifier was added. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AddIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_AddIdentifiers_System_Collections_Generic_IEnumerable_System_UInt32__"></a>

#### AddIdentifiers(IEnumerable&lt;UInt32&gt;)

Add identifiers to this agent.

##### Declaration

```csharp
public bool AddIdentifiers(IEnumerable<uint> collection)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.IEnumerable&lt;System.UInt32&gt; | collection | The identifiers to add. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If any of the identifiers were added. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_ClearIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_ClearIdentifiers"></a>

#### ClearIdentifiers()

Clear all identifiers.

##### Declaration

```csharp
public void ClearIdentifiers()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_HasAnyIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_HasAnyIdentifier_System_Collections_Generic_IEnumerable_System_UInt32__"></a>

#### HasAnyIdentifier(IEnumerable&lt;UInt32&gt;)

If this agent has any one of a set of identifiers.

##### Declaration

```csharp
public bool HasAnyIdentifier(IEnumerable<uint> collection)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.IEnumerable&lt;System.UInt32&gt; | collection | The identifiers to check. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this agent has any one of a set of identifiers. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_HasIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_HasIdentifier_System_UInt32_"></a>

#### HasIdentifier(UInt32)

If this agent has an identifier.

##### Declaration

```csharp
public bool HasIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to check. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this agent has the identifier. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_RemoveIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_RemoveIdentifier_System_UInt32_"></a>

#### RemoveIdentifier(UInt32)

Remove an identifier from this agent.

##### Declaration

```csharp
public bool RemoveIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to remove. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the identifier was removed. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_RemoveIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_RemoveIdentifiers_System_Collections_Generic_IEnumerable_System_UInt32__"></a>

#### RemoveIdentifiers(IEnumerable&lt;UInt32&gt;)

Remove identifiers from this agent.

##### Declaration

```csharp
public bool RemoveIdentifiers(IEnumerable<uint> collection)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.IEnumerable&lt;System.UInt32&gt; | collection | The identifiers to remove. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If any of the identifiers were removed. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SetIdentifier_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SetIdentifier_System_UInt32_"></a>

#### SetIdentifier(UInt32)

Set an identifier to this agent.

##### Declaration

```csharp
public void SetIdentifier(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier to set. |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SetIdentifiers_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementConfiguration_SetIdentifiers_System_Collections_Generic_IEnumerable_System_UInt32__"></a>

#### SetIdentifiers(IEnumerable&lt;UInt32&gt;)

If this agent has any one of a set of identifiers.

##### Declaration

```csharp
public void SetIdentifiers(IEnumerable<uint> collection)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.IEnumerable&lt;System.UInt32&gt; | collection | The identifiers to check. |