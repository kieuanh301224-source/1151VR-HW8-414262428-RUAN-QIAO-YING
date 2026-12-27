using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// One-time project setup. Uses Unity's own asset and scene APIs.
public static class SetupHW8
{
    private const string GamePath = "Assets/Scenes/GameScene.unity";
    private const string ClearPath = "Assets/Scenes/ClearScene.unity";
    private const string Marker = "Assets/Animations/CatController.controller";
    private const string ReadyPath = "Assets/Animations/SetupComplete.txt";

    [InitializeOnLoadMethod]
    static void OpenProject()
    {
        EditorApplication.delayCall += SetupIfNeeded;
    }

    static void SetupIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        // Wait until Unity has finished importing the initial assets.
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += SetupIfNeeded;
            return;
        }

        if (!File.Exists(ReadyPath) || !File.Exists(Marker) || !File.Exists(GamePath) || !File.Exists(ClearPath))
            BuildProject();
    }

    [MenuItem("HW8/Set up project")]
    public static void BuildProject()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Animations");

        // Set PNG import options so each picture is an individual Sprite.
        string[] names = { "cat_walk1", "cat_walk2", "cat_walk3", "cloud", "flag", "background" };
        foreach (string name in names)
        {
            string path = "Assets/Sprites/" + name + ".png";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("Missing texture: " + path);
                return;
            }
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 64;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }

        Sprite cat1 = LoadSprite("cat_walk1");
        Sprite cat2 = LoadSprite("cat_walk2");
        Sprite cat3 = LoadSprite("cat_walk3");
        Sprite cloud = LoadSprite("cloud");
        Sprite flag = LoadSprite("flag");
        Sprite background = LoadSprite("background");

        if (cat1 == null || cat2 == null || cat3 == null || cloud == null || flag == null || background == null)
        {
            Debug.LogError("A Sprite could not be imported. Check the PNG files in Assets/Sprites and try HW8 > Set up project again.");
            return;
        }

        AssetDatabase.DeleteAsset("Assets/Animations/Idle.anim");
        AssetDatabase.DeleteAsset("Assets/Animations/Walk.anim");
        AssetDatabase.DeleteAsset(Marker);

        AnimationClip idle = MakeClip("Idle", cat1);
        AnimationClip walk = MakeClip("Walk", cat1, cat2, cat3);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(Marker);
        controller.AddParameter("Walk", AnimatorControllerParameterType.Bool);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idleState = machine.AddState("Idle", new Vector3(250, 90, 0));
        idleState.motion = idle;
        AnimatorState walkState = machine.AddState("Walk", new Vector3(250, 180, 0));
        walkState.motion = walk;
        machine.defaultState = idleState;

        AnimatorStateTransition startWalk = idleState.AddTransition(walkState);
        startWalk.hasExitTime = false;
        startWalk.duration = 0;
        startWalk.AddCondition(AnimatorConditionMode.If, 0, "Walk");

        AnimatorStateTransition stopWalk = walkState.AddTransition(idleState);
        stopWalk.hasExitTime = false;
        stopWalk.duration = 0;
        stopWalk.AddCondition(AnimatorConditionMode.IfNot, 0, "Walk");

        Scene game = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera cam = MakeCamera(background);
        GameObject player = MakeSprite("Player", cat1, new Vector3(0, -2.04f, 0), 2);
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3;
        body.mass = 1;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        CircleCollider2D circle = player.AddComponent<CircleCollider2D>();
        circle.offset = new Vector2(0, -0.05f);
        circle.radius = 0.36f;
        Animator animator = player.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        player.AddComponent<PlayerController>();
        CameraFollow follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.player = player.transform;
        cam.gameObject.AddComponent<GameHint>();

        Vector2[] positions = {
            new Vector2(0, -2.7f), new Vector2(-2.4f, -0.7f),
            new Vector2(0, 1.3f), new Vector2(2.4f, 3.3f),
            new Vector2(0, 5.3f), new Vector2(-2.4f, 7.3f),
            new Vector2(0, 9.3f), new Vector2(2.4f, 11.3f),
            new Vector2(0, 13.3f)
        };
        GameObject platforms = new GameObject("Clouds");
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject platform = MakeSprite("Cloud " + (i + 1), cloud, positions[i], 0);
            platform.transform.SetParent(platforms.transform);
            Rigidbody2D groundBody = platform.AddComponent<Rigidbody2D>();
            groundBody.bodyType = RigidbodyType2D.Static;
            BoxCollider2D box = platform.AddComponent<BoxCollider2D>();
            box.size = new Vector2(2.4f, 0.25f);
            box.offset = new Vector2(0, 0.08f);
            box.usedByEffector = true;
            PlatformEffector2D effector = platform.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.surfaceArc = 180;
        }

        GameObject finish = MakeSprite("FinishFlag", flag, new Vector3(0.5f, 14.03f, 0), 1);
        finish.tag = "Finish";
        BoxCollider2D trigger = finish.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(0.8f, 1.4f);

        EditorSceneManager.SaveScene(game, GamePath);

        Scene clear = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera clearCam = MakeCamera(background);
        clearCam.gameObject.AddComponent<ClearController>();
        GameObject clearCat = MakeSprite("HappyCat", cat1, new Vector3(-0.8f, 0, 0), 2);
        clearCat.transform.localScale = new Vector3(2.5f, 2.5f, 1);
        GameObject clearFlag = MakeSprite("Flag", flag, new Vector3(1.1f, 0, 0), 1);
        clearFlag.transform.localScale = new Vector3(1.7f, 1.7f, 1);
        EditorSceneManager.SaveScene(clear, ClearPath);

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] {
            new EditorBuildSettingsScene(GamePath, true),
            new EditorBuildSettingsScene(ClearPath, true)
        };

        AssetDatabase.SaveAssets();
        File.WriteAllText(ReadyPath, "HW8 setup done.\n");
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(GamePath);
        Debug.Log("HW8 ready. Press Play in GameScene.");
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/" + name + ".png");
    }

    static AnimationClip MakeClip(string name, params Sprite[] sprites)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = name;
        clip.frameRate = 8;
        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[sprites.Length + 1];

        for (int i = 0; i < sprites.Length; i++)
        {
            keys[i].time = i / 8f;
            keys[i].value = sprites[i];
        }
        keys[sprites.Length].time = sprites.Length / 8f;
        keys[sprites.Length].value = sprites[0];

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, "Assets/Animations/" + name + ".anim");
        return clip;
    }

    static GameObject MakeSprite(string name, Sprite sprite, Vector3 pos, int order)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = pos;
        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        return obj;
    }

    static Camera MakeCamera(Sprite background)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 4.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.72f, 0.87f, 0.96f);
        cameraObject.AddComponent<AudioListener>();

        GameObject sky = MakeSprite("Background", background, new Vector3(0, 0, 0), -10);
        sky.transform.SetParent(cameraObject.transform, false);
        sky.transform.localPosition = new Vector3(0, 0, 10);
        sky.transform.localScale = new Vector3(1.8f, 1.8f, 1);
        return cam;
    }
}
