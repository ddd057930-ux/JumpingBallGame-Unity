using UnityEngine;

public class LevelDecorator : MonoBehaviour
{
    private void Start()
    {
        if (GameObject.Find("HandmadeArch") == null)
        {
            CreateArch(new Vector3(0f, 0f, 38f));
            CreateTree("HandmadeTree1", new Vector3(-7f, 0f, 8f));
            CreateTree("HandmadeTree2", new Vector3(7f, 0f, 22f));
            CreateCrystal(new Vector3(-5.5f, 1.4f, 16f));
            CreateFlag(new Vector3(2.2f, 0f, 40f));
        }
    }

    public static Material MakeMaterial(string matName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit")
                        ?? Shader.Find("Standard")
                        ?? Shader.Find("Sprites/Default");
        Material mat = new Material(shader)
        {
            name = matName,
            color = color
        };
        return mat;
    }

    public static void SetMaterial(GameObject obj, Material mat)
    {
        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null) rend.material = mat;
    }

    public GameObject CreateArch(Vector3 pos)
    {
        GameObject root = new GameObject("HandmadeArch");
        root.transform.position = pos;
        Material stone = MakeMaterial("HandmadeStoneMaterial", new Color(0.55f, 0.55f, 0.6f));

        GameObject left = GameObject.CreatePrimitive(PrimitiveType.Cube);
        left.name = "ArchLeftColumn";
        left.transform.SetParent(root.transform, false);
        left.transform.localPosition = new Vector3(-2.2f, 1.75f, 0f);
        left.transform.localScale = new Vector3(0.6f, 3.5f, 0.6f);
        SetMaterial(left, stone);

        GameObject right = GameObject.CreatePrimitive(PrimitiveType.Cube);
        right.name = "ArchRightColumn";
        right.transform.SetParent(root.transform, false);
        right.transform.localPosition = new Vector3(2.2f, 1.75f, 0f);
        right.transform.localScale = new Vector3(0.6f, 3.5f, 0.6f);
        SetMaterial(right, stone);

        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "ArchTopBeam";
        top.transform.SetParent(root.transform, false);
        top.transform.localPosition = new Vector3(0f, 3.6f, 0f);
        top.transform.localScale = new Vector3(5.2f, 0.6f, 0.7f);
        SetMaterial(top, stone);

        return root;
    }

    public GameObject CreateTree(string name, Vector3 pos)
    {
        GameObject root = new GameObject(name);
        root.transform.position = pos;

        Material trunkMat = MakeMaterial("TrunkMaterial", new Color(0.45f, 0.28f, 0.14f));
        Material crownMat = MakeMaterial("CrownMaterial", new Color(0.18f, 0.65f, 0.25f));

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.SetParent(root.transform, false);
        trunk.transform.localPosition = new Vector3(0f, 1.0f, 0f);
        trunk.transform.localScale = new Vector3(0.5f, 1.0f, 0.5f);
        SetMaterial(trunk, trunkMat);

        GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.transform.SetParent(root.transform, false);
        crown.transform.localPosition = new Vector3(0f, 2.5f, 0f);
        crown.transform.localScale = new Vector3(2.0f, 2.0f, 2.0f);
        SetMaterial(crown, crownMat);

        return root;
    }

    public GameObject CreateCrystal(Vector3 pos)
    {
        GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crystal.name = "HandmadeCrystal";
        crystal.transform.position = pos;
        crystal.transform.rotation = Quaternion.Euler(45f, 45f, 0f);
        crystal.transform.localScale = new Vector3(0.8f, 1.3f, 0.8f);
        SetMaterial(crystal, MakeMaterial("CrystalMaterial", Color.magenta));
        crystal.AddComponent<Rotator>();
        return crystal;
    }

    public GameObject CreateFlag(Vector3 pos)
    {
        GameObject root = new GameObject("HandmadeFlag");
        root.transform.position = pos;

        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.transform.SetParent(root.transform, false);
        pole.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        pole.transform.localScale = new Vector3(0.12f, 1.5f, 0.12f);
        SetMaterial(pole, MakeMaterial("PoleMaterial", Color.gray));

        GameObject cloth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cloth.transform.SetParent(root.transform, false);
        cloth.transform.localPosition = new Vector3(0.55f, 2.6f, 0f);
        cloth.transform.localScale = new Vector3(1.0f, 0.6f, 0.08f);
        SetMaterial(cloth, MakeMaterial("ClothMaterial", new Color(0.95f, 0.55f, 0.1f)));

        return root;
    }
}
