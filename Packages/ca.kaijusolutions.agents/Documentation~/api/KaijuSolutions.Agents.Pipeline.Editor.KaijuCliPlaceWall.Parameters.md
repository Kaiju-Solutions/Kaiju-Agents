<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters"></a>

# Class KaijuCliPlaceWall.Parameters

Placing wall parameters for Pipeline interactions.

##### Inheritance

System.Object

KaijuCliPlaceWall.Parameters

###### **Namespace**: [KaijuSolutions.Agents.Pipeline.Editor](KaijuSolutions.Agents.Pipeline.Editor.md "KaijuSolutions.Agents.Pipeline.Editor")

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_syntax"></a>

##### Syntax

```csharp
public sealed class Parameters
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_color"></a>

#### color

What color to make the wall, defaulting to black.

##### Declaration

```csharp
public Color color
```

##### Field Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_name"></a>

#### name

What to name the wall.

##### Declaration

```csharp
public string name
```

##### Field Value

| Type | Description |
| --- | --- |
| System.String |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_position"></a>

#### position

The position to spawn the wall at, corresponding to X and Z coordinates, as all walls have their base at a Y of zero.

##### Declaration

```csharp
public Vector2 position
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_scale"></a>

#### scale

What size to make the wall. Note that this will automatically ensure the vertical height is representative as starting from zero along the Y axis, meaning for instance a wall with a height of two has its bottom at zero and top at two. Note that agents have a height of two, so ensure at least this if you want to avoid agents seeing over a wall with certain sensor arrangements.

##### Declaration

```csharp
public Vector3 scale
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Pipeline_Editor_KaijuCliPlaceWall_Parameters_worldPosition"></a>

#### worldPosition

##### Declaration

```csharp
public Vector3? worldPosition
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; |  |