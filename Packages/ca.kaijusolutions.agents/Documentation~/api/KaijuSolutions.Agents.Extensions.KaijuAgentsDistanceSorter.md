<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter"></a>

# Class KaijuAgentsDistanceSorter

Comparer class to sort by distance along the X and Z axes. Used in the extension methods found in [KaijuAgentsSortDistance](KaijuSolutions.Agents.Extensions.KaijuAgentsSortDistance.md "KaijuAgentsSortDistance").

##### Inheritance

System.Object

KaijuAgentsDistanceSorter

##### Implements

System.Collections.Generic.IComparer

&lt;

Vector2

&gt;

System.Collections.Generic.IComparer

&lt;

Vector3

&gt;

System.Collections.Generic.IComparer

&lt;

Transform

&gt;

System.Collections.Generic.IComparer

&lt;

Component

&gt;

System.Collections.Generic.IComparer

&lt;

GameObject

&gt;

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_syntax"></a>

##### Syntax

```csharp
public sealed class KaijuAgentsDistanceSorter : IComparer<Vector2>, IComparer<Vector3>, IComparer<Transform>, IComparer<Component>, IComparer<GameObject>
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor"></a>

#### KaijuAgentsDistanceSorter()

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistanceSorter()
```

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_Component_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistanceSorter(Component, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistanceSorter(Component position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_GameObject_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistanceSorter(GameObject, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistanceSorter(GameObject position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_Transform_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistanceSorter(Transform, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistanceSorter(Transform position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_Vector2_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistanceSorter(Vector2, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistanceSorter(Vector2 position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__ctor_Vector3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistanceSorter(Vector3, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistanceSorter(Vector3 position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Farthest"></a>

#### Farthest

If this should sort by farthest items first.

##### Declaration

```csharp
public bool Farthest
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Forward"></a>

#### Forward

The forward direction to break ties on.

##### Declaration

```csharp
public Vector2? Forward
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Mode"></a>

#### Mode

How to break ties based on angle.

##### Declaration

```csharp
public KaijuAngleSortMode? Mode
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Position"></a>

#### Position

The position to compare against.

##### Declaration

```csharp
public Vector2 Position
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Forward3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Forward3"></a>

#### Forward3

The forward direction to break ties on.

##### Declaration

```csharp
public Vector3? Forward3 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_ForwardComponent_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_ForwardComponent"></a>

#### ForwardComponent

The forward direction to break ties on.

##### Declaration

```csharp
public Component ForwardComponent { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Component |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_ForwardGameObject_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_ForwardGameObject"></a>

#### ForwardGameObject

The forward direction to break ties on.

##### Declaration

```csharp
public Component ForwardGameObject { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Component |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_ForwardTransform_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_ForwardTransform"></a>

#### ForwardTransform

The forward direction to break ties on.

##### Declaration

```csharp
public Transform ForwardTransform { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Position3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Position3"></a>

#### Position3

The position to compare against.

##### Declaration

```csharp
public Vector3 Position3 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_PositionComponent_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_PositionComponent"></a>

#### PositionComponent

The position to compare against. This will also set the forward for angle tie breaking.

##### Declaration

```csharp
public Component PositionComponent { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Component |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_PositionGameObject_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_PositionGameObject"></a>

#### PositionGameObject

The position to compare against. This will also set the forward for angle tie breaking.

##### Declaration

```csharp
public GameObject PositionGameObject { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| GameObject |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_PositionTransform_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_PositionTransform"></a>

#### PositionTransform

The position to compare against. This will also set the forward for angle tie breaking.

##### Declaration

```csharp
public Transform PositionTransform { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_Component_Component_"></a>

#### Compare(Component, Component)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Component x, Component y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | x | The first instance. |
| Component | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_GameObject_GameObject_"></a>

#### Compare(GameObject, GameObject)

Compare the two instances.

##### Declaration

```csharp
public int Compare(GameObject x, GameObject y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_Transform_Transform_"></a>

#### Compare(Transform, Transform)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Transform x, Transform y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | x | The first instance. |
| Transform | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_Vector2_Vector2_"></a>

#### Compare(Vector2, Vector2)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Vector2 x, Vector2 y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Compare_Vector3_Vector3_"></a>

#### Compare(Vector3, Vector3)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Vector3 x, Vector3 y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Component_Component_System_Boolean_"></a>

#### CompareDistance(Component, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Component x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Component_GameObject_System_Boolean_"></a>

#### CompareDistance(Component, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Component x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Component_Transform_System_Boolean_"></a>

#### CompareDistance(Component, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Component x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Component_Vector2_System_Boolean_"></a>

#### CompareDistance(Component, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Component x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Component_Vector3_System_Boolean_"></a>

#### CompareDistance(Component, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Component x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_GameObject_Component_System_Boolean_"></a>

#### CompareDistance(Component, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, GameObject x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance(Component, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, GameObject x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance(Component, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, GameObject x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance(Component, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, GameObject x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance(Component, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, GameObject x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Transform_Component_System_Boolean_"></a>

#### CompareDistance(Component, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Transform x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance(Component, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Transform x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Transform_Transform_System_Boolean_"></a>

#### CompareDistance(Component, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Transform x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance(Component, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Transform x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance(Component, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Transform x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector2_Component_System_Boolean_"></a>

#### CompareDistance(Component, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector2 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance(Component, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector2 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance(Component, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector2 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance(Component, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector2 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance(Component, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector2 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector3_Component_System_Boolean_"></a>

#### CompareDistance(Component, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector3 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance(Component, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector3 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance(Component, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector3 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance(Component, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector3 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Component_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance(Component, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Component position, Vector3 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Component_Component_System_Boolean_"></a>

#### CompareDistance(GameObject, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Component x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Component_GameObject_System_Boolean_"></a>

#### CompareDistance(GameObject, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Component x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Component_Transform_System_Boolean_"></a>

#### CompareDistance(GameObject, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Component x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Component_Vector2_System_Boolean_"></a>

#### CompareDistance(GameObject, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Component x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Component_Vector3_System_Boolean_"></a>

#### CompareDistance(GameObject, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Component x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_GameObject_Component_System_Boolean_"></a>

#### CompareDistance(GameObject, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, GameObject x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance(GameObject, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, GameObject x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance(GameObject, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, GameObject x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance(GameObject, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, GameObject x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance(GameObject, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, GameObject x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Transform_Component_System_Boolean_"></a>

#### CompareDistance(GameObject, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Transform x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance(GameObject, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Transform x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Transform_Transform_System_Boolean_"></a>

#### CompareDistance(GameObject, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Transform x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance(GameObject, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Transform x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance(GameObject, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Transform x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector2_Component_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector2 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector2 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector2 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector2 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector2 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector3_Component_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector3 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector3 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector3 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector3 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_GameObject_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance(GameObject, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(GameObject position, Vector3 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Component_Component_System_Boolean_"></a>

#### CompareDistance(Transform, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Component x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Component_GameObject_System_Boolean_"></a>

#### CompareDistance(Transform, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Component x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Component_Transform_System_Boolean_"></a>

#### CompareDistance(Transform, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Component x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Component_Vector2_System_Boolean_"></a>

#### CompareDistance(Transform, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Component x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Component_Vector3_System_Boolean_"></a>

#### CompareDistance(Transform, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Component x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_GameObject_Component_System_Boolean_"></a>

#### CompareDistance(Transform, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, GameObject x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance(Transform, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, GameObject x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance(Transform, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, GameObject x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance(Transform, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, GameObject x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance(Transform, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, GameObject x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Transform_Component_System_Boolean_"></a>

#### CompareDistance(Transform, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Transform x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance(Transform, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Transform x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Transform_Transform_System_Boolean_"></a>

#### CompareDistance(Transform, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Transform x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance(Transform, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Transform x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance(Transform, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Transform x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector2_Component_System_Boolean_"></a>

#### CompareDistance(Transform, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector2 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance(Transform, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector2 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance(Transform, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector2 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance(Transform, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector2 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance(Transform, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector2 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector3_Component_System_Boolean_"></a>

#### CompareDistance(Transform, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector3 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance(Transform, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector3 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance(Transform, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector3 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance(Transform, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector3 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Transform_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance(Transform, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Transform position, Vector3 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Component_Component_System_Boolean_"></a>

#### CompareDistance(Vector2, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Component x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Component_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector2, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Component x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Component_Transform_System_Boolean_"></a>

#### CompareDistance(Vector2, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Component x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Component_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector2, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Component x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Component_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector2, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Component x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_GameObject_Component_System_Boolean_"></a>

#### CompareDistance(Vector2, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, GameObject x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector2, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, GameObject x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance(Vector2, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, GameObject x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector2, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, GameObject x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector2, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, GameObject x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Transform_Component_System_Boolean_"></a>

#### CompareDistance(Vector2, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Transform x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector2, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Transform x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Transform_Transform_System_Boolean_"></a>

#### CompareDistance(Vector2, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Transform x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector2, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Transform x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector2, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Transform x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector2_Component_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector2 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector2 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector2 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector2 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector2 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector3_Component_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector3 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector3 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector3 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector3 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector2_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector2, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector2 position, Vector3 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Component_Component_System_Boolean_"></a>

#### CompareDistance(Vector3, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Component x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Component_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector3, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Component x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Component_Transform_System_Boolean_"></a>

#### CompareDistance(Vector3, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Component x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Component_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector3, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Component x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Component_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector3, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Component x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_GameObject_Component_System_Boolean_"></a>

#### CompareDistance(Vector3, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, GameObject x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector3, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, GameObject x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance(Vector3, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, GameObject x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector3, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, GameObject x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector3, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, GameObject x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Transform_Component_System_Boolean_"></a>

#### CompareDistance(Vector3, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Transform x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector3, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Transform x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Transform_Transform_System_Boolean_"></a>

#### CompareDistance(Vector3, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Transform x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector3, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Transform x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector3, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Transform x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector2_Component_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector2 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector2 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector2 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector2 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector2 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector3_Component_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector3 x, Component y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Component | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector3 x, GameObject y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| GameObject | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector3 x, Transform y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Transform | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector3 x, Vector2 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector2 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_CompareDistance_Vector3_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance(Vector3, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance(Vector3 position, Vector3 x, Vector3 y, bool farthest = false)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |
| System.Boolean | farthest | If this should sort by farthest items first. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_Component_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### Set(Component, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_GameObject_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### Set(GameObject, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_Transform_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### Set(Transform, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_Vector2_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### Set(Vector2, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector2 position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_Set_Vector3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### Set(Vector3, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector3 position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__System_Nullable_Vector2_"></a>

#### Implicit(KaijuAgentsDistanceSorter to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the position.

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuAgentsDistanceSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistanceSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.md "KaijuAgentsDistanceSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__System_Nullable_Vector3_"></a>

#### Implicit(KaijuAgentsDistanceSorter to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the position.

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuAgentsDistanceSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistanceSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.md "KaijuAgentsDistanceSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__System_String"></a>

#### Implicit(KaijuAgentsDistanceSorter to String)

Implicit conversion to a string.

##### Declaration

```csharp
public static implicit operator string (KaijuAgentsDistanceSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistanceSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.md "KaijuAgentsDistanceSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__Vector2"></a>

#### Implicit(KaijuAgentsDistanceSorter to Vector2)

Implicit conversion to a [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the position.

##### Declaration

```csharp
public static implicit operator Vector2(KaijuAgentsDistanceSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistanceSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.md "KaijuAgentsDistanceSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistanceSorter__Vector3"></a>

#### Implicit(KaijuAgentsDistanceSorter to Vector3)

Implicit conversion to a [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the position.

##### Declaration

```csharp
public static implicit operator Vector3(KaijuAgentsDistanceSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistanceSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.md "KaijuAgentsDistanceSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistanceSorter.ToString method. |

<a id="implements"></a>

### Implements

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;