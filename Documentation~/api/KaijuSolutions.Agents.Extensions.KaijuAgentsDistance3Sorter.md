<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter"></a>

# Class KaijuAgentsDistance3Sorter

Comparer class to sort by distance along all three axes. Used in the extension methods found in [KaijuAgentsSortDistance3](KaijuSolutions.Agents.Extensions.KaijuAgentsSortDistance3.md "KaijuAgentsSortDistance3").

##### Inheritance

System.Object

KaijuAgentsDistance3Sorter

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_syntax"></a>

##### Syntax

```csharp
public sealed class KaijuAgentsDistance3Sorter : IComparer<Vector2>, IComparer<Vector3>, IComparer<Transform>, IComparer<Component>, IComparer<GameObject>
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor"></a>

#### KaijuAgentsDistance3Sorter()

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistance3Sorter()
```

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_Component_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistance3Sorter(Component, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistance3Sorter(Component position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_GameObject_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistance3Sorter(GameObject, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistance3Sorter(GameObject position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_Transform_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistance3Sorter(Transform, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistance3Sorter(Transform position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_Vector2_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistance3Sorter(Vector2, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistance3Sorter(Vector2 position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__ctor_Vector3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### KaijuAgentsDistance3Sorter(Vector3, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsDistance3Sorter(Vector3 position, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Farthest"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Forward"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Mode"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Position"></a>

#### Position

The position to compare against.

##### Declaration

```csharp
public Vector3 Position
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Forward3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Forward3"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_ForwardComponent_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_ForwardComponent"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_ForwardGameObject_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_ForwardGameObject"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_ForwardTransform_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_ForwardTransform"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Position2_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Position2"></a>

#### Position2

The position to compare against.

##### Declaration

```csharp
public Vector2 Position2 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_PositionComponent_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_PositionComponent"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_PositionGameObject_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_PositionGameObject"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_PositionTransform_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_PositionTransform"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_Component_Component_"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_GameObject_GameObject_"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_Transform_Transform_"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_Vector2_Vector2_"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Compare_Vector3_Vector3_"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Component_Component_System_Boolean_"></a>

#### CompareDistance3(Component, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Component x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Component_GameObject_System_Boolean_"></a>

#### CompareDistance3(Component, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Component x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Component_Transform_System_Boolean_"></a>

#### CompareDistance3(Component, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Component x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Component_Vector2_System_Boolean_"></a>

#### CompareDistance3(Component, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Component x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Component_Vector3_System_Boolean_"></a>

#### CompareDistance3(Component, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Component x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_GameObject_Component_System_Boolean_"></a>

#### CompareDistance3(Component, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, GameObject x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance3(Component, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, GameObject x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance3(Component, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, GameObject x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance3(Component, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, GameObject x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance3(Component, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, GameObject x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Transform_Component_System_Boolean_"></a>

#### CompareDistance3(Component, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Transform x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance3(Component, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Transform x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Transform_Transform_System_Boolean_"></a>

#### CompareDistance3(Component, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Transform x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance3(Component, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Transform x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance3(Component, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Transform x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector2_Component_System_Boolean_"></a>

#### CompareDistance3(Component, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector2 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance3(Component, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector2 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance3(Component, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector2 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance3(Component, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector2 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance3(Component, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector2 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector3_Component_System_Boolean_"></a>

#### CompareDistance3(Component, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector3 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance3(Component, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector3 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance3(Component, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector3 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance3(Component, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector3 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Component_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance3(Component, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Component position, Vector3 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Component_Component_System_Boolean_"></a>

#### CompareDistance3(GameObject, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Component x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Component_GameObject_System_Boolean_"></a>

#### CompareDistance3(GameObject, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Component x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Component_Transform_System_Boolean_"></a>

#### CompareDistance3(GameObject, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Component x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Component_Vector2_System_Boolean_"></a>

#### CompareDistance3(GameObject, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Component x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Component_Vector3_System_Boolean_"></a>

#### CompareDistance3(GameObject, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Component x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_GameObject_Component_System_Boolean_"></a>

#### CompareDistance3(GameObject, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, GameObject x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance3(GameObject, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, GameObject x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance3(GameObject, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, GameObject x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance3(GameObject, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, GameObject x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance3(GameObject, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, GameObject x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Transform_Component_System_Boolean_"></a>

#### CompareDistance3(GameObject, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Transform x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance3(GameObject, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Transform x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Transform_Transform_System_Boolean_"></a>

#### CompareDistance3(GameObject, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Transform x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance3(GameObject, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Transform x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance3(GameObject, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Transform x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector2_Component_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector2 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector2 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector2 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector2 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector2 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector3_Component_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector3 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector3 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector3 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector3 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_GameObject_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance3(GameObject, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(GameObject position, Vector3 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Component_Component_System_Boolean_"></a>

#### CompareDistance3(Transform, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Component x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Component_GameObject_System_Boolean_"></a>

#### CompareDistance3(Transform, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Component x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Component_Transform_System_Boolean_"></a>

#### CompareDistance3(Transform, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Component x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Component_Vector2_System_Boolean_"></a>

#### CompareDistance3(Transform, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Component x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Component_Vector3_System_Boolean_"></a>

#### CompareDistance3(Transform, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Component x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_GameObject_Component_System_Boolean_"></a>

#### CompareDistance3(Transform, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, GameObject x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance3(Transform, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, GameObject x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance3(Transform, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, GameObject x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance3(Transform, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, GameObject x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance3(Transform, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, GameObject x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Transform_Component_System_Boolean_"></a>

#### CompareDistance3(Transform, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Transform x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance3(Transform, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Transform x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Transform_Transform_System_Boolean_"></a>

#### CompareDistance3(Transform, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Transform x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance3(Transform, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Transform x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance3(Transform, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Transform x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector2_Component_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector2 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector2 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector2 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector2 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector2 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector3_Component_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector3 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector3 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector3 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector3 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Transform_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance3(Transform, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Transform position, Vector3 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Component_Component_System_Boolean_"></a>

#### CompareDistance3(Vector2, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Component x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Component_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector2, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Component x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Component_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector2, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Component x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Component_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector2, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Component x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_GameObject_Component_System_Boolean_"></a>

#### CompareDistance3(Vector2, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, GameObject x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector2, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, GameObject x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector2, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, GameObject x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector2, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, GameObject x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Transform_Component_System_Boolean_"></a>

#### CompareDistance3(Vector2, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Transform x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector2, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Transform x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Transform_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector2, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Transform x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector2, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Transform x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector2_Component_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector2 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector2 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector2 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector2 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector3_Component_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector3 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector3 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector3 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector2_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector2, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector2 position, Vector3 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Component_Component_System_Boolean_"></a>

#### CompareDistance3(Vector3, Component, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Component x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Component_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector3, Component, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Component x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Component_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector3, Component, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Component x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Component_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector3, Component, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Component x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Component_Vector3_System_Boolean_"></a>

#### CompareDistance3(Vector3, Component, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Component x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_GameObject_Component_System_Boolean_"></a>

#### CompareDistance3(Vector3, GameObject, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, GameObject x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_GameObject_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector3, GameObject, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, GameObject x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_GameObject_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector3, GameObject, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, GameObject x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_GameObject_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector3, GameObject, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, GameObject x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_GameObject_Vector3_System_Boolean_"></a>

#### CompareDistance3(Vector3, GameObject, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, GameObject x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Transform_Component_System_Boolean_"></a>

#### CompareDistance3(Vector3, Transform, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Transform x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Transform_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector3, Transform, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Transform x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Transform_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector3, Transform, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Transform x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Transform_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector3, Transform, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Transform x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Transform_Vector3_System_Boolean_"></a>

#### CompareDistance3(Vector3, Transform, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Transform x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector2_Component_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector2, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector2 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector2_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector2, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector2 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector2_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector2, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector2 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector2_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector2, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector2 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector2_Vector3_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector2, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector2 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector3_Component_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector3, Component, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector3 x, Component y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector3_GameObject_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector3, GameObject, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector3 x, GameObject y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector3_Transform_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector3, Transform, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector3 x, Transform y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector3_Vector2_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector3, Vector2, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector3 x, Vector2 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_CompareDistance3_Vector3_Vector3_Vector3_System_Boolean_"></a>

#### CompareDistance3(Vector3, Vector3, Vector3, Boolean)

Compare the two instances.

##### Declaration

```csharp
public static int CompareDistance3(Vector3 position, Vector3 x, Vector3 y, bool farthest = false)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_Component_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_GameObject_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_Transform_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_Vector2_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_Set_Vector3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__System_Nullable_Vector2_"></a>

#### Implicit(KaijuAgentsDistance3Sorter to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the position.

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuAgentsDistance3Sorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistance3Sorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.md "KaijuAgentsDistance3Sorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__System_Nullable_Vector3_"></a>

#### Implicit(KaijuAgentsDistance3Sorter to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the position.

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuAgentsDistance3Sorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistance3Sorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.md "KaijuAgentsDistance3Sorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__System_String"></a>

#### Implicit(KaijuAgentsDistance3Sorter to String)

Implicit conversion to a string.

##### Declaration

```csharp
public static implicit operator string (KaijuAgentsDistance3Sorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistance3Sorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.md "KaijuAgentsDistance3Sorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__Vector2"></a>

#### Implicit(KaijuAgentsDistance3Sorter to Vector2)

Implicit conversion to a [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the position.

##### Declaration

```csharp
public static implicit operator Vector2(KaijuAgentsDistance3Sorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistance3Sorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.md "KaijuAgentsDistance3Sorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsDistance3Sorter__Vector3"></a>

#### Implicit(KaijuAgentsDistance3Sorter to Vector3)

Implicit conversion to a [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the position.

##### Declaration

```csharp
public static implicit operator Vector3(KaijuAgentsDistance3Sorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsDistance3Sorter](KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.md "KaijuAgentsDistance3Sorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsDistance3Sorter.ToString method. |

<a id="implements"></a>

### Implements

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;