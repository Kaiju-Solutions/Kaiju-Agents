<a id="KaijuSolutions_Agents_KaijuAgents"></a>

# Class KaijuAgents

Methods to help with [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") creation.

##### Inheritance

System.Object

KaijuAgents

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuAgents_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgents
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent__1_Component___0__System_Boolean_System_Boolean_System_Boolean_"></a>

#### AssignComponent&lt;T&gt;(Component, ref T, Boolean, Boolean, Boolean)

Assign a [component](https://docs.unity3d.com/Manual/Components.html "component"), validating if it meets requirements.

##### Declaration

```csharp
public static bool AssignComponent<T>(this Component c, ref T current, bool self = true, bool children = false, bool parents = false)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | c | A [component](https://docs.unity3d.com/Manual/Components.html "component") of the [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to assign the [component](https://docs.unity3d.com/Manual/Components.html "component") to. |
| T | current | The currently assigned value of the [component](https://docs.unity3d.com/Manual/Components.html "component") to validate. |
| System.Boolean | self | If the [component](https://docs.unity3d.com/Manual/Components.html "component") can be attached to the calling [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |
| System.Boolean | children | If the [component](https://docs.unity3d.com/Manual/Components.html "component") can be in the children of the calling [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |
| System.Boolean | parents | If the [component](https://docs.unity3d.com/Manual/Components.html "component") can be in the parents of the calling [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If a new assignment was made. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [component](https://docs.unity3d.com/Manual/Components.html "component") to assign. |

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent_"></a>

<a id="KaijuSolutions_Agents_KaijuAgents_AssignComponent__1_GameObject___0__System_Boolean_System_Boolean_System_Boolean_"></a>

#### AssignComponent&lt;T&gt;(GameObject, ref T, Boolean, Boolean, Boolean)

Assign a [component](https://docs.unity3d.com/Manual/Components.html "component"), validating if it meets requirements.

##### Declaration

```csharp
public static bool AssignComponent<T>(this GameObject go, ref T current, bool self = true, bool children = false, bool parents = false)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | go | The [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject") to assign the [component](https://docs.unity3d.com/Manual/Components.html "component") to. |
| T | current | The currently assigned value of the [component](https://docs.unity3d.com/Manual/Components.html "component") to validate. |
| System.Boolean | self | If the [component](https://docs.unity3d.com/Manual/Components.html "component") can be attached to the calling [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |
| System.Boolean | children | If the [component](https://docs.unity3d.com/Manual/Components.html "component") can be in the children of the calling [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |
| System.Boolean | parents | If the [component](https://docs.unity3d.com/Manual/Components.html "component") can be in the parents of the calling [GameObject](https://docs.unity3d.com/Manual/class-GameObject.html "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If a new assignment was made. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [component](https://docs.unity3d.com/Manual/Components.html "component") to assign. |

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