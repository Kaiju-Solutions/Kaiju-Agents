<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin"></a>

# Class KaijuAgentsWithin

Extension methods to see if points are within a given distance of each other along the X and Z axes. These methods are inclusive of the distance to check. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsWithin

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsWithin
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Component_Component_System_Single_"></a>

#### Within(Component, Component, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Component self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Component_GameObject_System_Single_"></a>

#### Within(Component, GameObject, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Component self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Component_Transform_System_Single_"></a>

#### Within(Component, Transform, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Component self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Component_Vector2_System_Single_"></a>

#### Within(Component, Vector2, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Component self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Component_Vector3_System_Single_"></a>

#### Within(Component, Vector3, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Component self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_GameObject_Component_System_Single_"></a>

#### Within(GameObject, Component, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this GameObject self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_GameObject_GameObject_System_Single_"></a>

#### Within(GameObject, GameObject, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this GameObject self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_GameObject_Transform_System_Single_"></a>

#### Within(GameObject, Transform, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this GameObject self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_GameObject_Vector2_System_Single_"></a>

#### Within(GameObject, Vector2, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this GameObject self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_GameObject_Vector3_System_Single_"></a>

#### Within(GameObject, Vector3, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this GameObject self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Transform_Component_System_Single_"></a>

#### Within(Transform, Component, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Transform self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Transform_GameObject_System_Single_"></a>

#### Within(Transform, GameObject, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Transform self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Transform_Transform_System_Single_"></a>

#### Within(Transform, Transform, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Transform self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Transform_Vector2_System_Single_"></a>

#### Within(Transform, Vector2, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Transform self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Transform_Vector3_System_Single_"></a>

#### Within(Transform, Vector3, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Transform self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector2_Component_System_Single_"></a>

#### Within(Vector2, Component, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector2 self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector2_GameObject_System_Single_"></a>

#### Within(Vector2, GameObject, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector2 self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector2_Transform_System_Single_"></a>

#### Within(Vector2, Transform, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector2 self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector2_Vector2_System_Single_"></a>

#### Within(Vector2, Vector2, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector2 self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector2_Vector3_System_Single_"></a>

#### Within(Vector2, Vector3, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector2 self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector3_Component_System_Single_"></a>

#### Within(Vector3, Component, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector3 self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector3_GameObject_System_Single_"></a>

#### Within(Vector3, GameObject, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector3 self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector3_Transform_System_Single_"></a>

#### Within(Vector3, Transform, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector3 self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector3_Vector2_System_Single_"></a>

#### Within(Vector3, Vector2, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector3 self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsWithin_Within_Vector3_Vector3_System_Single_"></a>

#### Within(Vector3, Vector3, Single)

If this is within a distance to another position.

##### Declaration

```csharp
public static bool Within(this Vector3 self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is within a distance to another position. |