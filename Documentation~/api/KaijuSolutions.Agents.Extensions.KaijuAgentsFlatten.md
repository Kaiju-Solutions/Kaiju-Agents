<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten"></a>

# Class KaijuAgentsFlatten

Extension methods to flatten objects down to their 2D representation as a [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the X and Z axes.

##### Inheritance

System.Object

KaijuAgentsFlatten

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsFlatten
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_Component_"></a>

#### Flatten(Component)

Flatten a [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") down to the X and Z axes positions.

##### Declaration

```csharp
public static Vector2 Flatten(this Component component)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | component | The vector to flatten. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") flattened down to the X and Z axes positions. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_GameObject_"></a>

#### Flatten(GameObject)

Flatten a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") down to the X and Z axes positions.

##### Declaration

```csharp
public static Vector2 Flatten(this GameObject gameObject)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | gameObject | The vector to flatten. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") flattened down to the X and Z axes positions. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_Transform_"></a>

#### Flatten(Transform)

Flatten a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") down to the X and Z axes positions.

##### Declaration

```csharp
public static Vector2 Flatten(this Transform transform)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | transform | The vector to flatten. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") flattened down to the X and Z axes positions. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFlatten_Flatten_Vector3_"></a>

#### Flatten(Vector3)

Flatten an XYZ vector down to the X and Z axes.

##### Declaration

```csharp
public static Vector2 Flatten(this Vector3 vector)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | vector | The vector to flatten. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The XYZ vector flattened down to the X and Z axes. |