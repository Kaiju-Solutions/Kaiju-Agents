<a id="KaijuSolutions_Agents_KaijuBehaviour"></a>

# Class KaijuBehaviour

Base extended [MonoBehaviour](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/get-started/fundamental-unity-types/class-mono-behaviour "MonoBehaviour") providing convenient helpers methods, mainly in relation to position and orientation.

##### Inheritance

System.Object

KaijuBehaviour

[KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator")

[Floor](KaijuSolutions.Agents.Exercises.Cleaner.Floor.md "Floor")

[Pickup](KaijuSolutions.Agents.Exercises.CTF.Pickup.md "Pickup")

[SpawnPoint](KaijuSolutions.Agents.Exercises.CTF.SpawnPoint.md "SpawnPoint")

[EnergyPickup](KaijuSolutions.Agents.Exercises.Microbes.EnergyPickup.md "EnergyPickup")

[MicrobeManager](KaijuSolutions.Agents.Exercises.Microbes.MicrobeManager.md "MicrobeManager")

[KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")

[KaijuController](KaijuSolutions.Agents.KaijuController.md "KaijuController")

[KaijuGlobalController](KaijuSolutions.Agents.KaijuGlobalController.md "KaijuGlobalController")

[KaijuMovementTester](KaijuSolutions.Agents.Samples.Movement.KaijuMovementTester.md "KaijuMovementTester")

[KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor")

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuBehaviour_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuBehaviour : MonoBehaviour
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_KaijuBehaviour_ActiveInHierarchy_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_ActiveInHierarchy"></a>

#### ActiveInHierarchy

The active state of the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") in the Scene hierarchy. True if active, false if inactive.

##### Declaration

```csharp
public bool ActiveInHierarchy { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_ActiveSelf_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_ActiveSelf"></a>

#### ActiveSelf

The local active state of the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). True if active, false if inactive.

##### Declaration

```csharp
public bool ActiveSelf { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Backwards_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Backwards"></a>

#### Backwards

A normalized vector representing the negative blue axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space.

##### Declaration

```csharp
public Vector3 Backwards { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_ChildCount_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_ChildCount"></a>

#### ChildCount

The number of children this has.

##### Declaration

```csharp
public int ChildCount { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_ComponentCount_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_ComponentCount"></a>

#### ComponentCount

The number of [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component")s on the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") as an integer value.

##### Declaration

```csharp
public int ComponentCount { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Down_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Down"></a>

#### Down

A normalized vector representing the negative green axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space.

##### Declaration

```csharp
public Vector3 Down { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Forward_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Forward"></a>

#### Forward

A normalized vector representing the blue axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space along the X and Z axes.

##### Declaration

```csharp
public Vector2 Forward { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Forward3_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Forward3"></a>

#### Forward3

A normalized vector representing the blue axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space.

##### Declaration

```csharp
public Vector3 Forward3 { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScale_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScale"></a>

#### GlobalScale

The global or lossy scale.

##### Declaration

```csharp
public Vector3 GlobalScale { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleX"></a>

#### GlobalScaleX

The X global or lossy scale.

##### Declaration

```csharp
public float GlobalScaleX { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleY"></a>

#### GlobalScaleY

The Y global or lossy scale.

##### Declaration

```csharp
public float GlobalScaleY { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleZ"></a>

#### GlobalScaleZ

The Z global or lossy scale.

##### Declaration

```csharp
public float GlobalScaleZ { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_HasChanged_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_HasChanged"></a>

#### HasChanged

Has the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")changed since the last time the flag was set to 'false'?

##### Declaration

```csharp
public bool HasChanged { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_HierarchyCapacity_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_HierarchyCapacity"></a>

#### HierarchyCapacity

The[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")capacity of the transform's hierarchy data structure.

##### Declaration

```csharp
public int HierarchyCapacity { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_HierarchyCount_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_HierarchyCount"></a>

#### HierarchyCount

The number of transforms in the transform's hierarchy data structure.

##### Declaration

```csharp
public int HierarchyCount { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_IsStatic_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_IsStatic"></a>

#### IsStatic

Whether there are any Static Editor Flags set for the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public bool IsStatic { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Layer_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Layer"></a>

#### Layer

Integer identifying the layer the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") is assigned to.

##### Declaration

```csharp
public int Layer { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Left_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Left"></a>

#### Left

A normalized vector representing the negative red axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space.

##### Declaration

```csharp
public Vector3 Left { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientation_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientation"></a>

#### LocalOrientation

The main local orientation around the Y axis. The difference between this and [LocalOrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY "KaijuBehaviour.LocalOrientationY") is that setting this will snap the X and Y angles to zero while [LocalOrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY "KaijuBehaviour.LocalOrientationY") will not change them.

##### Declaration

```csharp
public float LocalOrientation { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationAngles_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationAngles"></a>

#### LocalOrientationAngles

Get the local orientation of this in angles.

##### Declaration

```csharp
public Vector3 LocalOrientationAngles { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternion_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternion"></a>

#### LocalOrientationQuaternion

Get the local orientation of this as a quaternion. In most instances, it is easier to work with [LocalOrientationAngles](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationAngles "KaijuBehaviour.LocalOrientationAngles").

##### Declaration

```csharp
public Quaternion LocalOrientationQuaternion { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Quaternion |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionW_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionW"></a>

#### LocalOrientationQuaternionW

The local W value of the local orientation quaternion. If you are looking to get or The angle, you may be looking for [LocalOrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationX "KaijuBehaviour.LocalOrientationX"), [LocalOrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY "KaijuBehaviour.LocalOrientationY"), or [LocalOrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationZ "KaijuBehaviour.LocalOrientationZ").

##### Declaration

```csharp
public float LocalOrientationQuaternionW { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionX"></a>

#### LocalOrientationQuaternionX

The local X value of the local orientation quaternion. If you are looking to get or The angle, you may be looking for [LocalOrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationX "KaijuBehaviour.LocalOrientationX").

##### Declaration

```csharp
public float LocalOrientationQuaternionX { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionY"></a>

#### LocalOrientationQuaternionY

The local Y value of the local orientation quaternion. If you are looking to get or The angle, you may be looking for [LocalOrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY "KaijuBehaviour.LocalOrientationY").

##### Declaration

```csharp
public float LocalOrientationQuaternionY { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionZ"></a>

#### LocalOrientationQuaternionZ

The local Z value of the local orientation quaternion. If you are looking to get or The angle, you may be looking for [LocalOrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationZ "KaijuBehaviour.LocalOrientationZ").

##### Declaration

```csharp
public float LocalOrientationQuaternionZ { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationX"></a>

#### LocalOrientationX

The local X orientation of this.

##### Declaration

```csharp
public float LocalOrientationX { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY"></a>

#### LocalOrientationY

The local Y orientation of this. The difference between this and [LocalOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientation "KaijuBehaviour.LocalOrientation") is that [LocalOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientation "KaijuBehaviour.LocalOrientation") will snap the X and Z angles to zero while this will keep them the same.

##### Declaration

```csharp
public float LocalOrientationY { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationZ"></a>

#### LocalOrientationZ

The local Z orientation of this.

##### Declaration

```csharp
public float LocalOrientationZ { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalPosition_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalPosition"></a>

#### LocalPosition

The position vector along the main XZ axis.

##### Declaration

```csharp
public Vector2 LocalPosition { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalPosition3_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalPosition3"></a>

#### LocalPosition3

The position along all axes.

##### Declaration

```csharp
public Vector3 LocalPosition3 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScale_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScale"></a>

#### LocalScale

The local scale.

##### Declaration

```csharp
public Vector3 LocalScale { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScaleX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScaleX"></a>

#### LocalScaleX

The X local scale.

##### Declaration

```csharp
public float LocalScaleX { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScaleY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScaleY"></a>

#### LocalScaleY

The Y local scale.

##### Declaration

```csharp
public float LocalScaleY { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScaleZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalScaleZ"></a>

#### LocalScaleZ

The Z local scale.

##### Declaration

```csharp
public float LocalScaleZ { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalToWorld_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalToWorld"></a>

#### LocalToWorld

Matrix that transforms a point from local space into world space.

##### Declaration

```csharp
public Matrix4x4 LocalToWorld { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Matrix4x4 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalX"></a>

#### LocalX

The local X position.

##### Declaration

```csharp
public float LocalX { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalY"></a>

#### LocalY

The local Y position.

##### Declaration

```csharp
public float LocalY { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_LocalZ"></a>

#### LocalZ

The local Y position.

##### Declaration

```csharp
public float LocalZ { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Orientation_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Orientation"></a>

#### Orientation

The main orientation around the Y axis. The difference between this and [OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY") is that setting this will snap the X and Y angles to zero while [OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY") will not change them.

##### Declaration

```csharp
public float Orientation { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationAngles_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationAngles"></a>

#### OrientationAngles

Get the orientation of this in angles.

##### Declaration

```csharp
public Vector3 OrientationAngles { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternion_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternion"></a>

#### OrientationQuaternion

Get the orientation of this as a quaternion. In most instances, it is easier to work with [OrientationAngles](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationAngles "KaijuBehaviour.OrientationAngles").

##### Declaration

```csharp
public Quaternion OrientationQuaternion { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Quaternion |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionW_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionW"></a>

#### OrientationQuaternionW

The local W value of the orientation quaternion. If you are looking to get or The angle, you may be looking for [OrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationX "KaijuBehaviour.OrientationX"), [OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY"), or [OrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationZ "KaijuBehaviour.OrientationZ").

##### Declaration

```csharp
public float OrientationQuaternionW { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionX"></a>

#### OrientationQuaternionX

The local X value of the orientation quaternion. If you are looking to get or The angle, you may be looking for [OrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationX "KaijuBehaviour.OrientationX").

##### Declaration

```csharp
public float OrientationQuaternionX { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionY"></a>

#### OrientationQuaternionY

The local Y value of the orientation quaternion. If you are looking to get or The angle, you may be looking for [OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY").

##### Declaration

```csharp
public float OrientationQuaternionY { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionZ"></a>

#### OrientationQuaternionZ

The local Z value of the orientation quaternion. If you are looking to get or The angle, you may be looking for [OrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationZ "KaijuBehaviour.OrientationZ").

##### Declaration

```csharp
public float OrientationQuaternionZ { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationX_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationX"></a>

#### OrientationX

The X orientation of this.

##### Declaration

```csharp
public float OrientationX { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationY_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationY"></a>

#### OrientationY

The Y orientation of this. The difference between this and [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation") is that [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation") will snap the X and Z angles to zero while this will keep them the same.

##### Declaration

```csharp
public float OrientationY { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationZ_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_OrientationZ"></a>

#### OrientationZ

The Z orientation of this.

##### Declaration

```csharp
public float OrientationZ { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Parent_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Parent"></a>

#### Parent

The parent of this.

##### Declaration

```csharp
public Transform Parent { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Position_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Position"></a>

#### Position

The position vector along the main XZ axis.

##### Declaration

```csharp
public Vector2 Position { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Position3_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Position3"></a>

#### Position3

The position along all axes.

##### Declaration

```csharp
public Vector3 Position3 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Right_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Right"></a>

#### Right

A normalized vector representing the red axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space.

##### Declaration

```csharp
public Vector3 Right { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Root_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Root"></a>

#### Root

The topmost parent of this.

##### Declaration

```csharp
public Transform Root { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Scene_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Scene"></a>

#### Scene

The Scene that contains the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public Scene Scene { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Scene |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Up_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Up"></a>

#### Up

A normalized vector representing the green axis of the[transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform")in world space.

##### Declaration

```csharp
public Vector3 Up { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_WorldToLocal_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_WorldToLocal"></a>

#### WorldToLocal

Matrix that transforms a point from world space into local space.

##### Declaration

```csharp
public Matrix4x4 WorldToLocal { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Matrix4x4 |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_X_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_X"></a>

#### X

The X position.

##### Declaration

```csharp
public float X { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Y_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Y"></a>

#### Y

The Y position.

##### Declaration

```csharp
public float Y { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_Z_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_Z"></a>

#### Z

The Z position.

##### Declaration

```csharp
public float Z { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Single |  |

<a id="events"></a>

### Events

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnPreSetOrientation"></a>

#### OnPreSetOrientation

Callback for before the orientation has been set.

##### Declaration

```csharp
public event KaijuAction OnPreSetOrientation
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnPreSetOrientationGlobal"></a>

#### OnPreSetOrientationGlobal

Global callback for before the orientation has been set.

##### Declaration

```csharp
public static event KaijuBehaviourAction OnPreSetOrientationGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnPreSetPosition"></a>

#### OnPreSetPosition

Callback for before the position has been set.

##### Declaration

```csharp
public event KaijuAction OnPreSetPosition
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnPreSetPositionGlobal"></a>

#### OnPreSetPositionGlobal

Global callback for before the position has been set.

##### Declaration

```csharp
public static event KaijuBehaviourAction OnPreSetPositionGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnPreSetScale"></a>

#### OnPreSetScale

Callback for before the scale has been set.

##### Declaration

```csharp
public event KaijuAction OnPreSetScale
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnPreSetScaleGlobal"></a>

#### OnPreSetScaleGlobal

Global callback for before the scale has been set.

##### Declaration

```csharp
public static event KaijuBehaviourAction OnPreSetScaleGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnSetOrientation"></a>

#### OnSetOrientation

Callback for when the orientation has been set.

##### Declaration

```csharp
public event KaijuAction OnSetOrientation
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnSetOrientationGlobal"></a>

#### OnSetOrientationGlobal

Global callback for when the orientation has been set.

##### Declaration

```csharp
public static event KaijuBehaviourAction OnSetOrientationGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnSetPosition"></a>

#### OnSetPosition

Callback for when the position has been set.

##### Declaration

```csharp
public event KaijuAction OnSetPosition
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnSetPositionGlobal"></a>

#### OnSetPositionGlobal

Global callback for when the position has been set.

##### Declaration

```csharp
public static event KaijuBehaviourAction OnSetPositionGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnSetScale"></a>

#### OnSetScale

Callback for when the scale has been set.

##### Declaration

```csharp
public event KaijuAction OnSetScale
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuAction](KaijuSolutions.Agents.KaijuAction.md "KaijuAction") |  |

<a id="KaijuSolutions_Agents_KaijuBehaviour_OnSetScaleGlobal"></a>

#### OnSetScaleGlobal

Global callback for when the scale has been set.

##### Declaration

```csharp
public static event KaijuBehaviourAction OnSetScaleGlobal
```

##### Event Type

| Type | Description |
| --- | --- |
| [KaijuBehaviourAction](KaijuSolutions.Agents.KaijuBehaviourAction.md "KaijuBehaviourAction") |  |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_GameObject__KaijuSolutions_Agents_KaijuBehaviour"></a>

#### Implicit(GameObject to KaijuBehaviour)

Implicit conversion from a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public static implicit operator KaijuBehaviour(GameObject o)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | o | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | The behaviour attached to the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") if there was one. |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__GameObject"></a>

#### Implicit(KaijuBehaviour to GameObject)

Implicit conversion to a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public static implicit operator GameObject(KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") of the behaviour. |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__Quaternion"></a>

#### Implicit(KaijuBehaviour to Quaternion)

Implicit conversion to a Quaternion from the [OrientationQuaternion](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternion "KaijuBehaviour.OrientationQuaternion").

##### Declaration

```csharp
public static implicit operator Quaternion(KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| Quaternion | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Boolean"></a>

#### Implicit(KaijuBehaviour to Boolean)

Implicit conversion to a Boolean if the behaviour is active.

##### Declaration

```csharp
public static implicit operator bool (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the behaviour is active. |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Double"></a>

#### Implicit(KaijuBehaviour to Double)

Implicit conversion to a double from the [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation").

##### Declaration

```csharp
public static implicit operator double (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Double | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Nullable_Quaternion_"></a>

#### Implicit(KaijuBehaviour to Nullable&lt;Quaternion&gt;)

Implicit conversion to a nullable Quaternion from the [OrientationQuaternion](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternion "KaijuBehaviour.OrientationQuaternion").

##### Declaration

```csharp
public static implicit operator Quaternion? (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Quaternion&gt; | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Position3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position3 "KaijuBehaviour.Position3"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Nullable_System_Boolean_"></a>

#### Implicit(KaijuBehaviour to Nullable&lt;Boolean&gt;)

Implicit conversion to a nullable Boolean if the behaviour is active.

##### Declaration

```csharp
public static implicit operator bool? (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Boolean&gt; | If the behaviour is active. |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Nullable_System_Double_"></a>

#### Implicit(KaijuBehaviour to Nullable&lt;Double&gt;)

Implicit conversion to a nullable double from the [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation").

##### Declaration

```csharp
public static implicit operator double? (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Double&gt; | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Nullable_System_Single_"></a>

#### Implicit(KaijuBehaviour to Nullable&lt;Single&gt;)

Implicit conversion to a nullable float from the [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation").

##### Declaration

```csharp
public static implicit operator float? (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Single&gt; | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Nullable_Vector2_"></a>

#### Implicit(KaijuBehaviour to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the [Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position").

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Nullable_Vector3_"></a>

#### Implicit(KaijuBehaviour to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the [Position3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position3 "KaijuBehaviour.Position3").

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Position3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position3 "KaijuBehaviour.Position3"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_Single"></a>

#### Implicit(KaijuBehaviour to Single)

Implicit conversion to a float from the [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation").

##### Declaration

```csharp
public static implicit operator float (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.Single | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__System_String"></a>

#### Implicit(KaijuBehaviour to String)

Implicit conversion to a string.

##### Declaration

```csharp
public static implicit operator string (KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the KaijuSolutions.Agents.KaijuBehaviour.ToString method. |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__Transform"></a>

#### Implicit(KaijuBehaviour to Transform)

Implicit conversion to a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

##### Declaration

```csharp
public static implicit operator Transform(KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") of the behaviour. |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__Vector2"></a>

#### Implicit(KaijuBehaviour to Vector2)

Implicit conversion to a [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the [Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position").

##### Declaration

```csharp
public static implicit operator Vector2(KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_KaijuSolutions_Agents_KaijuBehaviour__Vector3"></a>

#### Implicit(KaijuBehaviour to Vector3)

Implicit conversion to a [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the [Position3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position3 "KaijuBehaviour.Position3").

##### Declaration

```csharp
public static implicit operator Vector3(KaijuBehaviour b)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | b | The behaviour. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent")'s [Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position"). |

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_KaijuBehaviour_op_Implicit_Transform__KaijuSolutions_Agents_KaijuBehaviour"></a>

#### Implicit(Transform to KaijuBehaviour)

Implicit conversion from a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

##### Declaration

```csharp
public static implicit operator KaijuBehaviour(Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | t | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour") | The behaviour attached to the [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") if there was one. |