<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath"></a>

# Class KaijuAgentsFindPath

Extension methods for finding a path.

##### Inheritance

System.Object

KaijuAgentsFindPath

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsFindPath
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_InitialCacheSize"></a>

#### InitialCacheSize

What size to initially allocate for getting paths.

##### Declaration

```csharp
public const int InitialCacheSize = 100
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_System_Collections_Generic_List_Vector2__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, List&lt;Vector2&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, List<Vector2> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_System_Collections_Generic_List_Vector2__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, List&lt;Vector2&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, List<Vector2> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_System_Collections_Generic_List_Vector3__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, List&lt;Vector3&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, List<Vector3> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector3&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_System_Collections_Generic_List_Vector3__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, List&lt;Vector3&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, List<Vector3> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector3&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_Vector2____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, ref Vector2[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, ref Vector2[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_Vector2____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, ref Vector2[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, ref Vector2[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_Vector3____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, ref Vector3[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, ref Vector3[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| Vector3[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector2_Vector3____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector2, ref Vector3[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector2 goal, ref Vector3[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector2 | goal | The goal position. |
| Vector3[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_System_Collections_Generic_List_Vector2__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, List&lt;Vector2&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, List<Vector2> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_System_Collections_Generic_List_Vector2__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, List&lt;Vector2&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, List<Vector2> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_System_Collections_Generic_List_Vector3__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, List&lt;Vector3&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, List<Vector3> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector3&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_System_Collections_Generic_List_Vector3__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, List&lt;Vector3&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, List<Vector3> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector3&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_Vector2____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, ref Vector2[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, ref Vector2[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_Vector2____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, ref Vector2[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, ref Vector2[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_Vector3____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, ref Vector3[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, ref Vector3[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector3[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector2_Vector3_Vector3____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector2, Vector3, ref Vector3[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector2 start, Vector3 goal, ref Vector3[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector3[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector2_System_Collections_Generic_List_Vector2__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector2, List&lt;Vector2&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector2 goal, List<Vector2> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector2 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector2_System_Collections_Generic_List_Vector2__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector2, List&lt;Vector2&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector2 goal, List<Vector2> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector2 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector2_Vector2____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector2, ref Vector2[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector2 goal, ref Vector2[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector2 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector2_Vector2____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector2, ref Vector2[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector2 goal, ref Vector2[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector2 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_System_Collections_Generic_List_Vector2__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, List&lt;Vector2&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, List<Vector2> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_System_Collections_Generic_List_Vector2__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, List&lt;Vector2&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, List<Vector2> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector2&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_System_Collections_Generic_List_Vector3__NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, List&lt;Vector3&gt;, NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, List<Vector3> path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector3&gt; | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_System_Collections_Generic_List_Vector3__System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, List&lt;Vector3&gt;, Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, List<Vector3> path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| System.Collections.Generic.List&lt;Vector3&gt; | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_Vector2____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, ref Vector2[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, ref Vector2[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_Vector2____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, ref Vector2[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, ref Vector2[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector2[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_Vector3____NavMeshQueryFilter_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, ref Vector3[], NavMeshQueryFilter, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, ref Vector3[] path, NavMeshQueryFilter filter, float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector3[] | path | The path to update. |
| NavMeshQueryFilter | filter | The area filter to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_FindPath_Vector3_Vector3_Vector3____System_Int32_System_Nullable_System_Single__System_Int32_QueryTriggerInteraction_"></a>

#### FindPath(Vector3, Vector3, ref Vector3[], Int32, Nullable&lt;Single&gt;, Int32, QueryTriggerInteraction)

Find a path from the starting to the end position.

##### Declaration

```csharp
public static int FindPath(this Vector3 start, Vector3 goal, ref Vector3[] path, int mask = default(int), float? radius = null, int sightMask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start | The starting position. |
| Vector3 | goal | The goal position. |
| Vector3[] | path | The path to update. |
| System.Int32 | mask | The area mask to consider for pathfinding. |
| System.Nullable&lt;System.Single&gt; | radius | The radius for path string-pulling checks. Setting to NULL means no string pulling. |
| System.Int32 | sightMask | The optional layer mask for path string-pulling checks. |
| QueryTriggerInteraction | triggers | How the path string-pulling checks should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of points along the found path. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_ResizeCache_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_ResizeCache_System_Int32_"></a>

#### ResizeCache(Int32)

Resize the points cache.

##### Declaration

```csharp
public static void ResizeCache(int size = 100)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Int32 | size | The size to set. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_TryFindSurfacePath_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFindPath_TryFindSurfacePath_Vector3_Vector3_NavMeshQueryFilter_System_Single_NavMeshPath_Vector3____System_Int32__KaijuSolutions_Agents_Extensions_KaijuSurfacePathStatus__Vector3__"></a>

#### TryFindSurfacePath(Vector3, Vector3, NavMeshQueryFilter, Single, NavMeshPath, ref Vector3[], out Int32, out KaijuSurfacePathStatus, out Vector3)

Map both endpoints and compute a strict surface path. Only Complete returns true. Reuse the path and corner buffer on the main thread. Partial routes expose their available corners.

##### Declaration

```csharp
public static bool TryFindSurfacePath(this Vector3 start, Vector3 goal, NavMeshQueryFilter filter, float snapDistance, NavMeshPath path, ref Vector3[] corners, out int count, out KaijuSurfacePathStatus status, out Vector3 mappedGoal)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | start |  |
| Vector3 | goal |  |
| NavMeshQueryFilter | filter |  |
| System.Single | snapDistance |  |
| NavMeshPath | path |  |
| Vector3[] | corners |  |
| System.Int32 | count |  |
| [KaijuSurfacePathStatus](KaijuSolutions.Agents.Extensions.KaijuSurfacePathStatus.md "KaijuSurfacePathStatus") | status |  |
| Vector3 | mappedGoal |  |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean |  |