<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters"></a>

# Class KaijuCliPlaceFloor.Parameters

Placing floor parameters for Pipeline interactions.

##### Inheritance

System.Object

KaijuCliPlaceFloor.Parameters

###### **Namespace**: [KaijuSolutions.Agents.Pipeline.Editor](KaijuSolutions.Agents.Pipeline.Editor.md "KaijuSolutions.Agents.Pipeline.Editor")

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_syntax"></a>

##### Syntax

```csharp
public sealed class Parameters
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_name"></a>

#### name

What to name the floor.

##### Declaration

```csharp
public string name
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_outerWalls"></a>

#### outerWalls

If outer walls surrounding the floor should be added. If enabled, walls of a height of two will automatically be placed at the borders of the floor space. The walls are properly placed outside to not take away from the floor space itself.

##### Declaration

```csharp
public bool outerWalls
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_position"></a>

#### position

The position to spawn the floor at, corresponding to X and Z coordinates, as all floors are placed at Y of zero.

##### Declaration

```csharp
public Vector2 position
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_scale"></a>

#### scale

What size to make the floor. The scale is set uniform across all three axes.

##### Declaration

```csharp
public float scale
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceFloor_Parameters_worldPosition"></a>

#### worldPosition

##### Declaration

```csharp
public Vector3? worldPosition
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; |  |