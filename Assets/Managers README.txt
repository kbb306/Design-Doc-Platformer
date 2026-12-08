GameManager.cs and FruitManager.cs are both attached to _CoreSystems gameobject. This object must be a root level object.

UIManager.cs is attached to the Main Canvas object. This must be a root level object.

Both objects are set to DontDestroyOnLoad and should persist from level to level.

AudioManager.cs is attached to _CoreSystems and creates three 2D AudioSources at runtime.
Its seven AudioClip references are assigned in the _CoreSystems prefab.
