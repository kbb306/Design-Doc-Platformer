GameManager.cs and FruitManager.cs are both attached to _CoreSystems gameobject. This object must be a root level object.

UIManager.cs is attached to the Main Canvas object. This must be a root level object.

Both objects are set to DontDestroyOnLoad and should persist from level to level. 