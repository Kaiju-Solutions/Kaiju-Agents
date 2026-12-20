<a id="KaijuSolutions_Agents_KaijuAgents"></a>

# Class KaijuAgents

Spawn, pool, and query agents registered with the default simulation world.

##### Inheritance

System.Object

KaijuAgents

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuAgents_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgents
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_KaijuAgents_Agents_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_Agents"></a>

#### Agents

##### Declaration

```csharp
public static IReadOnlyCollection<KaijuAgent> Agents { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyCollection&lt;[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")&gt; |  |

<a id="KaijuSolutions_Agents_KaijuAgents_AgentsCount_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_AgentsCount"></a>

#### AgentsCount

##### Declaration

```csharp
public static int AgentsCount { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuAgents_AddIdentifier_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_AddIdentifier_KaijuSolutions_Agents_KaijuAgent_System_UInt32_"></a>

#### AddIdentifier(KaijuAgent, UInt32)

Add an identifier to an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). There is no use for manually calling this.

##### Declaration

```csharp
public static void AddIdentifier(KaijuAgent agent, uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |
| System.UInt32 | identifier | The identifier. |

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent__1_Component___0__System_Boolean_System_Boolean_System_Boolean_"></a>

#### AssignComponent&lt;T&gt;(Component, ref T, Boolean, Boolean, Boolean)

Assign a [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component"), validating if it meets requirements.

##### Declaration

```csharp
public static bool AssignComponent<T>(this Component c, ref T current, bool self = true, bool children = false, bool parents = false)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | c | A [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") of the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") to assign the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") to. |
| T | current | The currently assigned value of the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") to validate. |
| System.Boolean | self | If the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") can be attached to the calling [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |
| System.Boolean | children | If the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") can be in the children of the calling [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |
| System.Boolean | parents | If the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") can be in the parents of the calling [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If a new assignment was made. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") to assign. |

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent__1_GameObject___0__System_Boolean_System_Boolean_System_Boolean_"></a>

#### AssignComponent&lt;T&gt;(GameObject, ref T, Boolean, Boolean, Boolean)

Assign a [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component"), validating if it meets requirements.

##### Declaration

```csharp
public static bool AssignComponent<T>(this GameObject go, ref T current, bool self = true, bool children = false, bool parents = false)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | go | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") to assign the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") to. |
| T | current | The currently assigned value of the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") to validate. |
| System.Boolean | self | If the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") can be attached to the calling [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |
| System.Boolean | children | If the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") can be in the children of the calling [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |
| System.Boolean | parents | If the [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") can be in the parents of the calling [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If a new assignment was made. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") to assign. |

<a id="KaijuSolutions_Agents_KaijuAgents_FindNearby_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_FindNearby_Vector3_System_Single_System_Collections_Generic_List_KaijuSolutions_Agents_KaijuAgent__System_Boolean_"></a>

#### FindNearby(Vector3, Single, List&lt;KaijuAgent&gt;, Boolean)

Fill a caller-owned list with registered agents within the XZ or XYZ radius.

##### Declaration

```csharp
public static int FindNearby(Vector3 origin, float radius, List<KaijuAgent> results, bool spherical = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | origin |  |
| System.Single | radius |  |
| System.Collections.Generic.List&lt;[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")&gt; | results |  |
| System.Boolean | spherical |  |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_KaijuAgents_GetCached_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_GetCached__1_System_Collections_Generic_ICollection_System_String__"></a>

#### GetCached&lt;T&gt;(ICollection&lt;String&gt;)

Get a cached [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") to spawn.

##### Declaration

```csharp
public static T GetCached<T>(ICollection<string> components = null)
    where T : KaijuAgent
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.ICollection&lt;System.String&gt; | components | All components which must be found on the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). This will check in children as well. |

##### Returns

| Type | Description |
| --- | --- |
| T | A cached [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") if one is found, otherwise NULL. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuAgents_GetMaterial_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_GetMaterial_Color_"></a>

#### GetMaterial(Color)

Get a material to use.

##### Declaration

```csharp
public static Material GetMaterial(Color color)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Color | color | The color of the material. |

##### Returns

| Type | Description |
| --- | --- |
| Material | The material to use. |

<a id="KaijuSolutions_Agents_KaijuAgents_IdentifiedAgents_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_IdentifiedAgents_System_Collections_Generic_ICollection_KaijuSolutions_Agents_KaijuAgent__System_Collections_Generic_IEnumerable_System_UInt32__"></a>

#### IdentifiedAgents(ICollection&lt;KaijuAgent&gt;, IEnumerable&lt;UInt32&gt;)

Get all [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s which have any of the given identifiers. The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s are added to the identified parameter.

##### Declaration

```csharp
public static void IdentifiedAgents(ICollection<KaijuAgent> identified, IEnumerable<uint> identifiers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.ICollection&lt;[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")&gt; | identified | Updated to contain all [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s which were identified. |
| System.Collections.Generic.IEnumerable&lt;System.UInt32&gt; | identifiers | The identifiers. |

<a id="KaijuSolutions_Agents_KaijuAgents_IdentifiedAgents_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_IdentifiedAgents_System_Collections_Generic_IEnumerable_System_UInt32__"></a>

#### IdentifiedAgents(IEnumerable&lt;UInt32&gt;)

Get all [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s which have any of the given identifiers.

##### Declaration

```csharp
public static HashSet<KaijuAgent> IdentifiedAgents(IEnumerable<uint> identifiers)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Collections.Generic.IEnumerable&lt;System.UInt32&gt; | identifiers | The identifiers. |

##### Returns

| Type | Description |
| --- | --- |
| HashSet&lt;[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")&gt; | All [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s which have any of the given identifier. |

<a id="KaijuSolutions_Agents_KaijuAgents_IdentifiedAgents_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_IdentifiedAgents_System_UInt32_"></a>

#### IdentifiedAgents(UInt32)

Get all [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s with a given identifier.

##### Declaration

```csharp
public static IReadOnlyCollection<KaijuAgent> IdentifiedAgents(uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.UInt32 | identifier | The identifier. |

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IReadOnlyCollection&lt;[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")&gt; | All [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")s with a given identifier. |

<a id="KaijuSolutions_Agents_KaijuAgents_Register_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_Register_KaijuSolutions_Agents_KaijuAgent_"></a>

#### Register(KaijuAgent)

Register an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for movement.

##### Declaration

```csharp
public static void Register(KaijuAgent agent)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") to register. |

<a id="KaijuSolutions_Agents_KaijuAgents_RemoveIdentifier_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_RemoveIdentifier_KaijuSolutions_Agents_KaijuAgent_System_UInt32_"></a>

#### RemoveIdentifier(KaijuAgent, UInt32)

Remove an identifier from an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). There is no use for manually calling this.

##### Declaration

```csharp
public static void RemoveIdentifier(KaijuAgent agent, uint identifier)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |
| System.UInt32 | identifier | The identifier. |

<a id="KaijuSolutions_Agents_KaijuAgents_Spawn_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_Spawn_KaijuSolutions_Agents_KaijuAgentType_System_Nullable_Vector3__System_Nullable_Quaternion__System_Boolean_KaijuSolutions_Agents_KaijuAgent_System_String_System_Nullable_Color__System_Nullable_Color__System_Collections_Generic_ICollection_System_String__"></a>

#### Spawn(KaijuAgentType, Nullable&lt;Vector3&gt;, Nullable&lt;Quaternion&gt;, Boolean, KaijuAgent, String, Nullable&lt;Color&gt;, Nullable&lt;Color&gt;, ICollection&lt;String&gt;)

Spawn an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static KaijuAgent Spawn(KaijuAgentType type = KaijuAgentType.Transform, Vector3? position = null, Quaternion? orientation = null, bool cached = true, KaijuAgent prefab = null, string name = null, Color? body = null, Color? eyes = null, ICollection<string> components = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentType](KaijuSolutions.Agents.KaijuAgentType.md "KaijuAgentType") | type | The type of [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") to spawn. |
| System.Nullable&lt;Vector3&gt; | position | The position to spawn the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") at. |
| System.Nullable&lt;Quaternion&gt; | orientation | The orientation to spawn the [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") at. |
| System.Boolean | cached | If this should try to load a cached [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") or not. |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | prefab | A prefab to spawn in, either if using cached agents is disabled or one cannot be found rather than creating a default agent. |
| System.String | name | The name to give the spawned agent. |
| System.Nullable&lt;Color&gt; | body | The color to assign the body visuals. This only works if there is an immediate child named "Body" like with the default agents. |
| System.Nullable&lt;Color&gt; | eyes | The color to assign the eye visuals. This only works if there is an immediate child named "Eyes" under the "Body" like with the default agents. |
| System.Collections.Generic.ICollection&lt;System.String&gt; | components | All component types to ensure are added to the agent. A cached agent will only be used if it has all of these components, and otherwise will create a new agent with all components instead. This will check in children as well. |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The spawned [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent"). |

<a id="KaijuSolutions_Agents_KaijuAgents_Unregister_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_Unregister_KaijuSolutions_Agents_KaijuAgent_System_Boolean_"></a>

#### Unregister(KaijuAgent, Boolean)

Unregister an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for movement.

##### Declaration

```csharp
public static void Unregister(KaijuAgent agent, bool cache = true)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | agent | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") to unregister. |
| System.Boolean | cache | If this [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") should be cached. |