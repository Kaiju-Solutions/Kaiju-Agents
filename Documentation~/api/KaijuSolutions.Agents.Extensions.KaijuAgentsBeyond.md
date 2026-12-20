<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond"></a>

# Class KaijuAgentsBeyond

Extension methods to see if points are beyond a given distance of each other along the X and Z axes. These methods are inclusive of the distance to check. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsBeyond

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsBeyond
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Component_Component_System_Single_"></a>

#### Beyond(Component, Component, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Component self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This object. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Component_GameObject_System_Single_"></a>

#### Beyond(Component, GameObject, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Component self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This object. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Component_Transform_System_Single_"></a>

#### Beyond(Component, Transform, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Component self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This object. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Component_Vector2_System_Single_"></a>

#### Beyond(Component, Vector2, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Component self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This object. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Component_Vector3_System_Single_"></a>

#### Beyond(Component, Vector3, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Component self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This object. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_GameObject_Component_System_Single_"></a>

#### Beyond(GameObject, Component, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this GameObject self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This object. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_GameObject_GameObject_System_Single_"></a>

#### Beyond(GameObject, GameObject, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this GameObject self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This object. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_GameObject_Transform_System_Single_"></a>

#### Beyond(GameObject, Transform, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this GameObject self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This object. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_GameObject_Vector2_System_Single_"></a>

#### Beyond(GameObject, Vector2, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this GameObject self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This object. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_GameObject_Vector3_System_Single_"></a>

#### Beyond(GameObject, Vector3, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this GameObject self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This object. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Transform_Component_System_Single_"></a>

#### Beyond(Transform, Component, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Transform self, Component other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This object. |
| Component | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Transform_GameObject_System_Single_"></a>

#### Beyond(Transform, GameObject, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Transform self, GameObject other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This object. |
| GameObject | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Transform_Transform_System_Single_"></a>

#### Beyond(Transform, Transform, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Transform self, Transform other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This object. |
| Transform | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Transform_Vector2_System_Single_"></a>

#### Beyond(Transform, Vector2, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Transform self, Vector2 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This object. |
| Vector2 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Transform_Vector3_System_Single_"></a>

#### Beyond(Transform, Vector3, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Transform self, Vector3 other, float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This object. |
| Vector3 | other | The other position. |
| System.Single | distance | The distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector2_Component_System_Single_"></a>

#### Beyond(Vector2, Component, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector2 self, Component other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector2_GameObject_System_Single_"></a>

#### Beyond(Vector2, GameObject, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector2 self, GameObject other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector2_Transform_System_Single_"></a>

#### Beyond(Vector2, Transform, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector2 self, Transform other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector2_Vector2_System_Single_"></a>

#### Beyond(Vector2, Vector2, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector2 self, Vector2 other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector2_Vector3_System_Single_"></a>

#### Beyond(Vector2, Vector3, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector2 self, Vector3 other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector3_Component_System_Single_"></a>

#### Beyond(Vector3, Component, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector3 self, Component other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector3_GameObject_System_Single_"></a>

#### Beyond(Vector3, GameObject, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector3 self, GameObject other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector3_Transform_System_Single_"></a>

#### Beyond(Vector3, Transform, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector3 self, Transform other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector3_Vector2_System_Single_"></a>

#### Beyond(Vector3, Vector2, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector3 self, Vector2 other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBeyond_Beyond_Vector3_Vector3_System_Single_"></a>

#### Beyond(Vector3, Vector3, Single)

If this is beyond a distance to another position.

##### Declaration

```csharp
public static bool Beyond(this Vector3 self, Vector3 other, float distance)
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
| System.Boolean | If this is beyond a distance to another position. |