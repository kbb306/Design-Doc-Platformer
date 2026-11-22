# Design Doc Platformer

This repository is a Unity project, not just a collection of scripts. Clone it
and open the clone in Unity Hub; do not create a separate empty project or copy
the files into another project's `Assets` folder.

## Prerequisites

- [Unity Hub](https://unity.com/download) and Unity Editor **6000.3.23f1**.
  The required version is recorded in
  [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
- [Git](https://git-scm.com/downloads) and
  [Git LFS](https://git-lfs.com/). The repository uses LFS for PNG images and
  other binary assets.
- An internet connection for the initial clone and Unity package downloads.

Install the matching editor through Unity Hub. If it is not shown in the Hub's
install list, use Unity's download archive to find that exact version.

## Get and open the project

1. Install Git LFS, then open a terminal and run:

   ```text
   git lfs install
   git clone https://github.com/kbb306/Design-Doc-Platformer.git
   cd Design-Doc-Platformer
   git lfs pull
   ```

   If you already have a clone, install Git LFS and run `git lfs pull` from
   the repository root. Preserve any local work before pulling.
2. In Unity Hub, choose **Add** or **Add project from disk**, then select the
   cloned `Design-Doc-Platformer` folder. This is the folder containing
   `Assets`, `Packages`, and `ProjectSettings`.
3. Open the project with Unity 6000.3.23f1. Allow Unity to download packages,
   import assets, and compile scripts. The first import can take a while and
   will create local files that are not committed.
4. In Unity's Project window, open
   [Assets/Scenes/SampleScene.unity](Assets/Scenes/SampleScene.unity).

## Set up the sample scene

The sample scene is an early prototype, not a complete playable level. It
already contains a player and camera with their scripts attached, but needs
some Inspector setup before testing:

1. Select **Main Camera** in the Hierarchy. In its **Follow Cam** component,
   drag the scene's **Player** object from the Hierarchy into **Target**.
2. Select **Player**. In the Inspector, use **Add Component** to add a
   **Box Collider 2D**. Adjust it to fit the character. The player already
   has an Animator, Rigidbody 2D, and Platformer Player script.
3. Add a floor beneath the player: create a 2D square sprite in the Hierarchy,
   position and scale it into a platform, and add a **Box Collider 2D** to it.
   Leave the floor without a Rigidbody 2D so it acts as a static collider.
4. The player script sets an Animator float parameter named `speed`, but
   [NinjaFrog.controller](Assets/Main%20Characters/Ninja%20Frog/NinjaFrog.controller)
   does not yet define it. Open the controller in the Animator window and add
   a float parameter named exactly `speed` to prevent parameter warnings.
5. Save the scene with **File > Save**. These changes are local until you
   commit and push them; coordinate with the team before sharing scene changes.

Press **Play**, click the Game view, and use **A** and **D** to move. The
script reads **Space** for jumping, but jumping currently does not work: its
grounded check can never reach the required count. Fixing that script is
necessary for a playable jumping test; Inspector configuration alone cannot
resolve it. The current animator also only has an idle state, so movement
does not yet have a run animation.

## Working together

- Commit project source under `Assets`, `Packages`, and `ProjectSettings`,
  including `.meta` files. Unity uses the metadata to maintain references.
  Save scene and prefab changes so component attachments and Inspector
  settings are shared without repeating manual setup.
- Unity's editor installation, downloaded packages, and generated `Library`
  cache live locally. The repository's [.gitignore](.gitignore) excludes
  caches, build output, and personal settings. Expect local disk usage to be
  much larger than the repository's source files.
- Use Git to commit and push changes; saving in Unity does not upload them
  automatically. Pull teammates' changes before starting work, and coordinate
  edits to the same scene or prefab to reduce merge conflicts.

## Troubleshooting

- **Missing or broken images:** Check that Git LFS is installed and run
  `git lfs pull` from the repository root. Do not overwrite local edits.
- **Package or compiler errors after opening:** Check the editor version,
  internet connection, Unity Console, and Package Manager. The project declares
  its packages in [manifest.json](Packages/manifest.json).
- **Camera errors or player errors:** Check the camera target and player
  collider in the setup steps above. Inspect the Unity Console for details.
